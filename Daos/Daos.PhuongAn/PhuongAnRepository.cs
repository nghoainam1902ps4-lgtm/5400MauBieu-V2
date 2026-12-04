using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;
using Dapper.Contrib.Extensions;
using Models.Entities;
using Models.Enums;
using Models.Interfaces.PhuongAn;
using Models.Interfaces.Server;
using Models.Models.Core;
using Models.PhuongAn;

namespace Daos.PhuongAn;

public class PhuongAnRepository : BaseRepository, IPhuongAnRepository
{
	private readonly IConnection _connection;

	public PhuongAnRepository(IConnection connection)
		: base(connection)
	{
		_connection = connection;
	}

	private IDbConnection Open()
	{
		IDbConnection db = OpenDb();
		PhuongAnSchema.Ensure(db, _connection.GetSqliteCon());
		return db;
	}

	public List<PaTemplateModel> GetTemplates(UserModel user, bool includeHidden)
	{
		using IDbConnection db = Open();
		List<PaTemplateModel> list = db.Query<PA_TemplateEntity>("SELECT * FROM PA_Templates" + (includeHidden ? string.Empty : " WHERE IsShow = 1") + " ORDER BY GroupName, IFNULL(Position, 2147483647), Title", null, null, buffered: true, null, null).Where(IsSheet).Select(ToModel).ToList();
		ILookup<Guid, Guid> folders = db.Query<PA_TemplateFolderEntity>("SELECT * FROM PA_TemplateFolders ORDER BY Position", null, null, buffered: true, null, null).ToLookup(q => q.TemplateId, q => q.FolderId);
		foreach (PaTemplateModel item in list)
		{
			item.FolderIds = folders[item.Id].ToList();
		}
		return list;
	}

	public PaTemplateModel GetTemplate(UserModel user, Guid id)
	{
		using IDbConnection db = Open();
		PA_TemplateEntity entity = db.Get<PA_TemplateEntity>(id, null, null);
		if (entity == null || !IsSheet(entity))
		{
			return null;
		}
		PaTemplateModel model = ToModel(entity);
		model.FolderIds = db.Query<Guid>("SELECT FolderId FROM PA_TemplateFolders WHERE TemplateId = @p0 ORDER BY Position", new { p0 = id }, null, buffered: true, null, null).ToList();
		return model;
	}

	public List<PaTemplateModel> GetTemplatesForFolder(UserModel user, Guid folderId)
	{
		using IDbConnection db = Open();
		return db.Query<PA_TemplateEntity>("SELECT t.* FROM PA_Templates t INNER JOIN PA_TemplateFolders f ON f.TemplateId = t.Id WHERE f.FolderId = @p0 AND t.IsShow = 1 ORDER BY IFNULL(f.Position, 2147483647), t.Title", new { p0 = folderId }, null, buffered: true, null, null).Where(IsSheet).Select(ToModel).ToList();
	}

	public bool ExistsTemplateCode(UserModel user, string code, Guid exceptId)
	{
		using IDbConnection db = Open();
		return db.QueryFirstOrDefault<int?>("SELECT 1 FROM PA_Templates WHERE Code = @p0 COLLATE NOCASE AND Id <> @p1 LIMIT 1", new { p0 = code, p1 = exceptId }, null, null, null).HasValue;
	}

	public ResponseModel<PaTemplateModel> SaveTemplate(UserModel user, PaTemplateModel model)
	{
		ResponseModel<PaTemplateModel> response = new ResponseModel<PaTemplateModel>();
		using IDbConnection db = Open();
		using IDbTransaction tran = db.BeginTransaction();
		PA_TemplateEntity entity = model.Id == Guid.Empty ? null : db.Get<PA_TemplateEntity>(model.Id, tran, null);
		DateTime now = DateTime.Now;
		if (entity == null)
		{
			entity = new PA_TemplateEntity
			{
				Id = model.Id == Guid.Empty ? Guid.NewGuid() : model.Id,
				SiteId = user.SiteId,
				Origin = PaOrigin.Local,
				Revision = 1,
				Position = model.Position ?? (db.QueryFirstOrDefault<int?>("SELECT MAX(Position) FROM PA_Templates", null, tran, null, null) ?? 0) + 1,
				CreatedTime = now,
				CreatedBy = user.Id
			};
			Fill(entity, model);
			db.Insert(entity, tran, null);
		}
		else
		{
			// Mẫu nhận đồng bộ vẫn sửa được tại máy này; lần nhận đồng bộ sau ghi đè bằng bản của máy gửi.
			Fill(entity, model);
			entity.Revision++;
			entity.Position = model.Position ?? entity.Position;
			entity.UpdatedTime = now;
			db.Update(entity, tran, null);
		}
		db.Execute("DELETE FROM PA_TemplateFolders WHERE TemplateId = @p0", new { p0 = entity.Id }, tran, null, null);
		int position = 0;
		foreach (Guid folderId in (model.FolderIds ?? new List<Guid>()).Distinct())
		{
			db.Insert(new PA_TemplateFolderEntity
			{
				Id = Guid.NewGuid(),
				TemplateId = entity.Id,
				FolderId = folderId,
				Position = position++
			}, tran, null);
		}
		tran.Commit();
		PaTemplateModel saved = ToModel(entity);
		saved.FolderIds = (model.FolderIds ?? new List<Guid>()).Distinct().ToList();
		response.Status = Status.Success;
		response.Data = saved;
		return response;
	}

	public ResponseModel DeleteTemplate(UserModel user, Guid id)
	{
		ResponseModel response = new ResponseModel();
		using IDbConnection db = Open();
		PA_TemplateEntity entity = db.Get<PA_TemplateEntity>(id, null, null);
		if (entity == null)
		{
			response.Status = Status.NotFound;
			response.Message = "Không tìm thấy mẫu phương án.";
			return response;
		}
		if (entity.Origin == PaOrigin.Synced)
		{
			response.Message = "Mẫu nhận từ đồng bộ không xoá được tại máy này (lần nhận sau sẽ có lại). Hãy ẩn mẫu nếu không dùng.";
			return response;
		}
		using IDbTransaction tran = db.BeginTransaction();
		db.Execute("DELETE FROM PA_TemplateFolders WHERE TemplateId = @p0", new { p0 = id }, tran, null, null);
		db.Execute("DELETE FROM PA_Templates WHERE Id = @p0", new { p0 = id }, tran, null, null);
		// Phương án của hồ sơ đã chụp lại định nghĩa nên vẫn mở và in được sau khi xoá mẫu.
		tran.Commit();
		response.Status = Status.Success;
		return response;
	}

	public ResponseModel SetTemplateVisible(UserModel user, Guid id, bool isShow)
	{
		using IDbConnection db = Open();
		int count = db.Execute("UPDATE PA_Templates SET IsShow = @p1 WHERE Id = @p0", new { p0 = id, p1 = isShow }, null, null, null);
		return new ResponseModel(count > 0 ? Status.Success : Status.NotFound);
	}

	public List<PaFolderOption> GetFolderOptions(UserModel user)
	{
		using IDbConnection db = Open();
		if (db.QueryFirstOrDefault<int?>("SELECT 1 FROM sqlite_master WHERE type='table' AND name='Template_Folders'", null, null, null, null) != 1)
		{
			return new List<PaFolderOption>();
		}
		return db.Query<PaFolderOption>("SELECT f.Id, f.Title, IFNULL(g.Title, '') || ' / ' || IFNULL(c.Title, '') AS Path FROM Template_Folders f LEFT JOIN Template_Categories c ON c.Id = f.CategoryId LEFT JOIN Template_Groups g ON g.Id = c.GroupId ORDER BY g.Title, c.Title, IFNULL(f.Position, 2147483647), f.Title", null, null, buffered: true, null, null).ToList();
	}

	// Chỉ đọc: tên các dòng hồ sơ điền được (không phải dòng ghi chú, không có công thức), theo thứ tự trên form hồ sơ.
	public List<string> GetDataNames(UserModel user, List<Guid> folderIds)
	{
		using IDbConnection db = Open();
		if (db.QueryFirstOrDefault<int?>("SELECT 1 FROM sqlite_master WHERE type='table' AND name='Template_Attributes'", null, null, null, null) != 1)
		{
			return new List<string>();
		}
		List<Guid> ids = (folderIds ?? new List<Guid>()).Distinct().ToList();
		string sql = "SELECT ca.Title FROM Template_Attributes ta INNER JOIN Client_Attributes ca ON ca.Id = ta.AttributeId WHERE ta.DataType <> 2 AND IFNULL(TRIM(ta.Formular), '') = ''"
			+ (ids.Count > 0 ? " AND ta.FolderId IN @ids ORDER BY ta.FolderId, IFNULL(ta.Position, 2147483647)" : " ORDER BY ca.Title");
		return db.Query<string>(sql, new { ids }, null, buffered: true, null, null)
			.Where(t => !string.IsNullOrWhiteSpace(t))
			.Select(t => t.Trim())
			.Distinct(StringComparer.OrdinalIgnoreCase)
			.ToList();
	}

	private const string InstanceSelect = "SELECT c.Id, c.ClientId, c.AssetId, c.TemplateId, c.Title, c.DefinitionSnapshot, c.TemplateRevision, c.Result, c.IsActive, c.CreatedTime, c.UpdatedTime, t.Title AS TemplateTitle, t.Revision AS CurrentTemplateRevision FROM Client_PhuongAn c LEFT JOIN PA_Templates t ON t.Id = c.TemplateId ";

	// Điều kiện phạm vi: phương án của cả hồ sơ (AssetId rỗng) hoặc của một tab danh sách.
	private static string ScopeWhere(Guid? assetId) => assetId.HasValue ? "c.AssetId = @asset" : "c.AssetId IS NULL";

	public List<PaInstanceModel> GetInstances(UserModel user, Guid clientId, Guid? assetId)
	{
		using IDbConnection db = Open();
		return db.Query<PaInstanceModel>(InstanceSelect + "WHERE c.ClientId = @p0 AND " + ScopeWhere(assetId) + " ORDER BY c.IsActive DESC, IFNULL(c.UpdatedTime, c.CreatedTime) DESC", new { p0 = clientId, asset = assetId }, null, buffered: true, null, null).Where(q => PaSheet.IsSheet(q.DefinitionSnapshot)).ToList();
	}

	// Phương án đã lưu của các khách hàng do người dùng này lập (không kèm bảng tính), kèm tên khách hàng và tab danh sách,
	// để chép sang chỗ khác. Như danh sách hồ sơ: không lộ khách hàng của người dùng khác cùng máy.
	public List<PaInstanceSource> GetInstanceSources(UserModel user)
	{
		using IDbConnection db = Open();
		bool hasAssets = db.QueryFirstOrDefault<int?>("SELECT 1 FROM sqlite_master WHERE type='table' AND name='Client_Assets'", null, null, null, null) == 1;
		bool hasCategories = hasAssets && db.QueryFirstOrDefault<int?>("SELECT 1 FROM sqlite_master WHERE type='table' AND name='Template_AssetCategories'", null, null, null, null) == 1;
		string sql = "SELECT c.Id, c.ClientId, ci.Title AS ClientTitle, c.AssetId, c.Title, t.Title AS TemplateTitle, c.CreatedTime, c.UpdatedTime"
			+ (hasAssets ? ", a.Title AS AssetTitle" : string.Empty)
			+ (hasCategories ? ", g.Title AS CategoryTitle" : string.Empty)
			+ " FROM Client_PhuongAn c INNER JOIN Client_ClientInfo ci ON ci.Id = c.ClientId LEFT JOIN PA_Templates t ON t.Id = c.TemplateId"
			+ (hasAssets ? " LEFT JOIN Client_Assets a ON a.Id = c.AssetId" : string.Empty)
			+ (hasCategories ? " LEFT JOIN Template_AssetCategories g ON g.Id = a.CategoryId" : string.Empty)
			+ " WHERE ci.SiteId = @site AND ci.CreatedBy = @user AND instr(substr(c.DefinitionSnapshot, 1, 230), @kind) > 0 ORDER BY IFNULL(c.UpdatedTime, c.CreatedTime) DESC";
		// Chỉ phương án bảng tính (bỏ kiểu cũ 3 bước / file Excel): như PaSheet.IsSheet, JSON lưu không thụt lề.
		return db.Query<PaInstanceSource>(sql, new { kind = "\"kind\":\"" + PaSheet.Kind + "\"", site = user.SiteId, user = user.Id }, null, buffered: true, null, null).ToList();
	}

	public PaInstanceModel GetInstance(UserModel user, Guid id)
	{
		using IDbConnection db = Open();
		PaInstanceModel instance = db.QueryFirstOrDefault<PaInstanceModel>(InstanceSelect + "WHERE c.Id = @p0", new { p0 = id }, null, null, null);
		return instance != null && PaSheet.IsSheet(instance.DefinitionSnapshot) ? instance : null;
	}

	public PaInstanceModel GetActiveInstance(UserModel user, Guid clientId, Guid? assetId)
	{
		using IDbConnection db = Open();
		PaInstanceModel instance = db.QueryFirstOrDefault<PaInstanceModel>(InstanceSelect + "WHERE c.ClientId = @p0 AND " + ScopeWhere(assetId) + " AND c.IsActive = 1 ORDER BY IFNULL(c.UpdatedTime, c.CreatedTime) DESC LIMIT 1", new { p0 = clientId, asset = assetId }, null, null, null);
		return instance != null && PaSheet.IsSheet(instance.DefinitionSnapshot) ? instance : null;
	}

	public ResponseModel<PaInstanceModel> SaveInstance(UserModel user, PaInstanceModel model)
	{
		ResponseModel<PaInstanceModel> response = new ResponseModel<PaInstanceModel>();
		using IDbConnection db = Open();
		using IDbTransaction tran = db.BeginTransaction();
		Client_PhuongAnEntity entity = model.Id == Guid.Empty ? null : db.Get<Client_PhuongAnEntity>(model.Id, tran, null);
		DateTime now = DateTime.Now;
		bool isNew = entity == null;
		if (isNew)
		{
			entity = new Client_PhuongAnEntity
			{
				Id = model.Id == Guid.Empty ? Guid.NewGuid() : model.Id,
				SiteId = user.SiteId,
				CreatedTime = now,
				CreatedBy = user.Id
			};
		}
		else
		{
			entity.UpdatedTime = now;
		}
		entity.ClientId = model.ClientId;
		entity.AssetId = model.AssetId;
		entity.TemplateId = model.TemplateId;
		entity.Title = model.Title;
		entity.DefinitionSnapshot = model.DefinitionSnapshot;
		entity.TemplateRevision = model.TemplateRevision;
		entity.Result = model.Result;
		entity.IsActive = model.IsActive;
		if (isNew)
		{
			db.Insert(entity, tran, null);
		}
		else
		{
			db.Update(entity, tran, null);
		}
		if (entity.IsActive)
		{
			// Mỗi hồ sơ / mỗi tab danh sách chỉ một phương án dùng cho Word.
			db.Execute("UPDATE Client_PhuongAn SET IsActive = 0 WHERE ClientId = @p0 AND Id <> @p1 AND " + (entity.AssetId.HasValue ? "AssetId = @asset" : "AssetId IS NULL"), new { p0 = entity.ClientId, p1 = entity.Id, asset = entity.AssetId }, tran, null, null);
		}
		tran.Commit();
		model.Id = entity.Id;
		model.CreatedTime = entity.CreatedTime;
		model.UpdatedTime = entity.UpdatedTime;
		response.Status = Status.Success;
		response.Data = model;
		return response;
	}

	public ResponseModel DeleteInstance(UserModel user, Guid id)
	{
		using IDbConnection db = Open();
		using IDbTransaction tran = db.BeginTransaction();
		Client_PhuongAnEntity entity = db.QueryFirstOrDefault<Client_PhuongAnEntity>("SELECT Id, ClientId, AssetId, IsActive FROM Client_PhuongAn WHERE Id = @p0", new { p0 = id }, tran, null, null);
		int count = db.Execute("DELETE FROM Client_PhuongAn WHERE Id = @p0", new { p0 = id }, tran, null, null);
		if (entity != null && entity.IsActive)
		{
			// Xoá phương án đang «Dùng cho Word»: chuyển sang phương án sửa gần nhất còn lại của cùng hồ sơ / tab,
			// nếu không thì Word mất hết bảng và ô của phương án dù vẫn còn phương án khác.
			string scope = "ClientId = @p0 AND " + (entity.AssetId.HasValue ? "AssetId = @asset" : "AssetId IS NULL");
			object args = new { p0 = entity.ClientId, asset = entity.AssetId };
			if (db.ExecuteScalar<int>("SELECT COUNT(*) FROM Client_PhuongAn WHERE IsActive = 1 AND " + scope, args, tran, null, null) == 0)
			{
				db.Execute("UPDATE Client_PhuongAn SET IsActive = 1 WHERE Id = (SELECT Id FROM Client_PhuongAn WHERE " + scope + " ORDER BY IFNULL(UpdatedTime, CreatedTime) DESC LIMIT 1)", args, tran, null, null);
			}
		}
		tran.Commit();
		return new ResponseModel(count > 0 ? Status.Success : Status.NotFound);
	}

	public ResponseModel<PaMergeReport> MergeSynced(UserModel user, List<PA_TemplateEntity> templates, List<PA_TemplateFolderEntity> folders)
	{
		ResponseModel<PaMergeReport> response = new ResponseModel<PaMergeReport> { Data = new PaMergeReport() };
		PaMergeReport report = response.Data;
		templates = templates ?? new List<PA_TemplateEntity>();
		folders = folders ?? new List<PA_TemplateFolderEntity>();
		try
		{
			BaseRepository.IsProcessing = true;
			using IDbConnection db = Open();
			using IDbTransaction tran = db.BeginTransaction();
			Dictionary<Guid, PA_TemplateEntity> local = db.Query<PA_TemplateEntity>("SELECT * FROM PA_Templates", null, tran, buffered: true, null, null).ToDictionary(q => q.Id);
			HashSet<Guid> syncedIds = new HashSet<Guid>();
			// Gói tạo từ bản cũ có thể còn mẫu kiểu 3 bước / Excel (đã bỏ): không nhận.
			templates = templates.Where(IsSheet).ToList();
			HashSet<Guid> incomingIds = new HashSet<Guid>(templates.Select(q => q.Id));
			// Mã của mẫu riêng máy này (do máy này tạo / nhập từ file) giữ nguyên; mẫu nhận về trùng mã thì đổi mã
			// (thêm _2, _3...), nếu không hai mẫu cùng mã thì lưu mẫu nào cũng báo "Mã mẫu đã có".
			HashSet<string> takenCodes = new HashSet<string>(local.Values.Where(q => q.Origin == PaOrigin.Local).Select(q => (q.Code ?? string.Empty).Trim()).Where(c => c.Length > 0), StringComparer.OrdinalIgnoreCase);
			foreach (PA_TemplateEntity incoming in templates)
			{
				incoming.Origin = PaOrigin.Synced;
				if (local.TryGetValue(incoming.Id, out PA_TemplateEntity existing) && existing.Origin == PaOrigin.Local)
				{
					// Mẫu do máy này soạn (gửi đi rồi nhận về): không để bản trong gói ghi đè.
					report.KeptLocal++;
					continue;
				}
				string code = (incoming.Code ?? string.Empty).Trim();
				if (code.Length > 0)
				{
					string unique = code;
					for (int i = 2; takenCodes.Contains(unique); i++)
					{
						unique = code + "_" + i;
					}
					if (unique != code)
					{
						incoming.Code = unique;
						report.RenamedCodes++;
					}
					takenCodes.Add(unique);
				}
				if (existing != null)
				{
					// Ẩn/hiện là lựa chọn của người dùng máy này.
					incoming.IsShow = existing.IsShow;
					// Bản của máy gửi ghi đè chỗ đã sửa tại máy này. Revision không lùi (máy này có thể đã sửa nhiều lần),
					// và tăng khi nội dung đổi để hồ sơ lập từ bản cũ biết mẫu đã có bản mới.
					if (incoming.Revision <= existing.Revision)
					{
						incoming.Revision = string.Equals(incoming.Definition, existing.Definition, StringComparison.Ordinal) ? existing.Revision : existing.Revision + 1;
					}
					db.Update(incoming, tran, null);
					report.Updated++;
				}
				else
				{
					db.Insert(incoming, tran, null);
					report.Added++;
				}
				syncedIds.Add(incoming.Id);
			}
			foreach (PA_TemplateEntity gone in local.Values.Where(q => q.Origin == PaOrigin.Synced && !incomingIds.Contains(q.Id)))
			{
				db.Execute("DELETE FROM PA_TemplateFolders WHERE TemplateId = @p0", new { p0 = gone.Id }, tran, null, null);
				db.Execute("DELETE FROM PA_Templates WHERE Id = @p0", new { p0 = gone.Id }, tran, null, null);
				report.Removed++;
			}
			HashSet<Guid> knownFolders = new HashSet<Guid>(db.QueryFirstOrDefault<int?>("SELECT 1 FROM sqlite_master WHERE type='table' AND name='Template_Folders'", null, tran, null, null) == 1
				? db.Query<Guid>("SELECT Id FROM Template_Folders", null, tran, buffered: true, null, null)
				: Enumerable.Empty<Guid>());
			foreach (Guid templateId in syncedIds)
			{
				db.Execute("DELETE FROM PA_TemplateFolders WHERE TemplateId = @p0", new { p0 = templateId }, tran, null, null);
			}
			foreach (IGrouping<Guid, PA_TemplateFolderEntity> group in folders.Where(q => syncedIds.Contains(q.TemplateId)).GroupBy(q => q.TemplateId))
			{
				// Mẫu gán cho các loại hồ sơ mà máy này chưa có loại nào: giữ nguyên gán (mẫu chưa hiện ở loại hồ sơ nào),
				// bỏ đi thì mẫu thành dùng cho mọi loại hồ sơ, trái ý người soạn.
				bool keepUnknown = !group.Any(q => knownFolders.Contains(q.FolderId));
				if (keepUnknown)
				{
					report.UnassignedTemplates++;
				}
				foreach (PA_TemplateFolderEntity folder in group)
				{
					if (!knownFolders.Contains(folder.FolderId))
					{
						report.SkippedFolders++;
						if (!keepUnknown)
						{
							continue;
						}
					}
					db.Execute("DELETE FROM PA_TemplateFolders WHERE Id = @p0", new { p0 = folder.Id }, tran, null, null);
					db.Insert(folder, tran, null);
				}
			}
			tran.Commit();
			response.Status = Status.Success;
		}
		catch (Exception ex)
		{
			response.Status = Status.Fail;
			response.Message = ex.Message;
		}
		finally
		{
			BaseRepository.IsProcessing = false;
		}
		return response;
	}

	private static void Fill(PA_TemplateEntity entity, PaTemplateModel model)
	{
		entity.Code = model.Code?.Trim();
		entity.Title = model.Title?.Trim();
		entity.GroupName = model.GroupName?.Trim();
		entity.Description = model.Description;
		entity.Definition = model.Definition;
		entity.SchemaVersion = model.SchemaVersion > 0 ? model.SchemaVersion : PaSheet.SchemaVersion;
		entity.IsShow = model.IsShow;
	}

	// Chỉ còn kiểu bảng tính trong phần mềm; mẫu / phương án kiểu cũ (3 bước, Excel) còn trong DB thì bỏ qua.
	private static bool IsSheet(PA_TemplateEntity entity)
	{
		return PaSheet.IsSheet(entity.Definition);
	}

	private static PaTemplateModel ToModel(PA_TemplateEntity e)
	{
		return new PaTemplateModel
		{
			Id = e.Id,
			Code = e.Code,
			Title = e.Title,
			GroupName = e.GroupName,
			Description = e.Description,
			Definition = e.Definition,
			SchemaVersion = e.SchemaVersion,
			Revision = e.Revision,
			Origin = e.Origin,
			IsShow = e.IsShow,
			Position = e.Position,
			CreatedTime = e.CreatedTime,
			UpdatedTime = e.UpdatedTime
		};
	}
}
