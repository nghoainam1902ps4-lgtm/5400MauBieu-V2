using System;
using System.Collections.Generic;
using System.Linq;
using Models.Enums;
using Models.Helpers;
using Models.Interfaces.PhuongAn;
using Models.Models.Core;
using Models.PhuongAn;

namespace BUS.PhuongAn;

public class PhuongAnBusiness : IPhuongAnBusiness
{
	private const string NotSheetMessage = "Phần mềm chỉ còn lập phương án bằng bảng tính trong phần mềm.";

	private readonly IPhuongAnService _service;

	public PhuongAnBusiness(IPhuongAnService service)
	{
		_service = service;
	}

	public List<PaTemplateModel> GetTemplates(UserModel user, bool includeHidden)
	{
		return _service.GetTemplates(user, includeHidden);
	}

	public PaTemplateModel GetTemplate(UserModel user, Guid id)
	{
		return _service.GetTemplate(user, id);
	}

	public List<PaTemplateModel> GetTemplatesForFolder(UserModel user, Guid? folderId)
	{
		// Mẫu chưa gán loại hồ sơ nào: dùng cho mọi loại hồ sơ; mẫu đã gán: chỉ hiện ở loại được gán.
		return _service.GetTemplates(user, includeHidden: false).Where(t => t.FolderIds.Count == 0 || (folderId.HasValue && t.FolderIds.Contains(folderId.Value))).ToList();
	}

	public ResponseModel<PaTemplateModel> SaveTemplate(UserModel user, PaTemplateModel model)
	{
		if (!PaSheet.IsSheet(model.Definition))
		{
			return new ResponseModel<PaTemplateModel> { Message = NotSheetMessage };
		}
		return _service.SaveTemplate(user, model);
	}

	public ResponseModel<PaTemplateModel> CopyTemplate(UserModel user, Guid id)
	{
		PaTemplateModel source = _service.GetTemplate(user, id);
		if (source == null)
		{
			return new ResponseModel<PaTemplateModel>(Status.NotFound) { Message = "Không tìm thấy mẫu phương án." };
		}
		PaTemplateModel copy = new PaTemplateModel
		{
			Code = UniqueCode(user, source.Code),
			Title = source.Title + " (bản sao)",
			GroupName = source.GroupName,
			Description = source.Description,
			Definition = source.Definition,
			SchemaVersion = source.SchemaVersion,
			IsShow = true,
			FolderIds = source.FolderIds.ToList()
		};
		return SaveTemplate(user, copy);
	}

	public ResponseModel DeleteTemplate(UserModel user, Guid id)
	{
		return _service.DeleteTemplate(user, id);
	}

	public ResponseModel SetTemplateVisible(UserModel user, Guid id, bool isShow)
	{
		return _service.SetTemplateVisible(user, id, isShow);
	}

	public bool ExistsTemplateCode(UserModel user, string code, Guid exceptId)
	{
		return _service.ExistsTemplateCode(user, (code ?? string.Empty).Trim(), exceptId);
	}

	public PaTemplateModel NewSheetTemplate(UserModel user, PaWorkbook book, string title)
	{
		title = (title ?? string.Empty).Trim();
		string code = new string(title.Normalize(System.Text.NormalizationForm.FormD)
			.Where(c => c < 128 && (char.IsLetterOrDigit(c) || c == '_')).ToArray());
		return new PaTemplateModel
		{
			Code = UniqueCode(user, code.Length == 0 ? "BangTinh" : code),
			Title = title.Length == 0 ? "Phương án bảng tính" : title,
			Definition = PaSheet.Serialize(book ?? PaSheet.NewBook()),
			SchemaVersion = PaSheet.SchemaVersion,
			IsShow = true
		};
	}

	private string UniqueCode(UserModel user, string code)
	{
		string baseCode = string.IsNullOrWhiteSpace(code) ? "PA" : code.Trim();
		if (!_service.ExistsTemplateCode(user, baseCode, Guid.Empty))
		{
			return baseCode;
		}
		for (int i = 2; ; i++)
		{
			string candidate = baseCode + "_" + i;
			if (!_service.ExistsTemplateCode(user, candidate, Guid.Empty))
			{
				return candidate;
			}
		}
	}

	public List<PaFolderOption> GetFolderOptions(UserModel user)
	{
		return _service.GetFolderOptions(user);
	}

	public PaTemplateFile ExportTemplates(UserModel user, IEnumerable<Guid> ids)
	{
		Dictionary<Guid, PaFolderOption> folders = new Dictionary<Guid, PaFolderOption>();
		foreach (PaFolderOption folder in _service.GetFolderOptions(user))
		{
			folders[folder.Id] = folder;
		}
		PaTemplateFile file = new PaTemplateFile { ExportedTime = DateTime.Now };
		foreach (Guid id in (ids ?? Enumerable.Empty<Guid>()).Distinct())
		{
			PaTemplateModel template = _service.GetTemplate(user, id);
			if (template == null)
			{
				continue;
			}
			file.Templates.Add(new PaTemplateFileItem
			{
				Id = template.Id,
				Code = template.Code,
				Title = template.Title,
				GroupName = template.GroupName,
				Description = template.Description,
				Definition = template.Definition,
				SchemaVersion = template.SchemaVersion,
				Revision = template.Revision,
				Folders = template.FolderIds.Select(f => folders.TryGetValue(f, out PaFolderOption o)
					? new PaTemplateFileFolder { Id = f, Title = o.Title, Path = o.Path }
					: new PaTemplateFileFolder { Id = f }).ToList()
			});
		}
		return file;
	}

	public PaImportReport ImportTemplates(UserModel user, IEnumerable<PaTemplateFileItem> items, PaImportDuplicate duplicate)
	{
		PaImportReport report = new PaImportReport();
		List<PaTemplateModel> existing = _service.GetTemplates(user, includeHidden: true);
		List<PaFolderOption> folders = _service.GetFolderOptions(user);
		foreach (PaTemplateFileItem item in items ?? Enumerable.Empty<PaTemplateFileItem>())
		{
			string title = (item.Title ?? string.Empty).Trim();
			if (title.Length == 0)
			{
				title = "Mẫu phương án";
			}
			if (!PaSheet.IsSheet(item.Definition))
			{
				report.Errors.Add("«" + title + "»: " + NotSheetMessage);
				continue;
			}
			PaTemplateModel match = PaTemplateFile.FindMatch(existing, item);
			if (match != null && duplicate == PaImportDuplicate.Skip)
			{
				report.Skipped++;
				continue;
			}
			List<Guid> folderIds = MapFolders(item.Folders, folders, report);
			// Mẫu có gán loại hồ sơ mà máy này không có loại nào trong đó: không để thành mẫu dùng cho mọi loại.
			List<Guid> unknownIds = folderIds.Count > 0 ? new List<Guid>()
				: (item.Folders ?? new List<PaTemplateFileFolder>()).Select(f => f.Id).Where(id => id != Guid.Empty).Distinct().ToList();
			PaTemplateModel model;
			bool overwrite = match != null && duplicate == PaImportDuplicate.Overwrite;
			if (overwrite)
			{
				// Ghi đè nội dung, giữ mã, ẩn / hiện và vị trí của mẫu đang có.
				model = _service.GetTemplate(user, match.Id) ?? match;
				model.Title = title;
				model.GroupName = item.GroupName;
				model.Description = item.Description;
				model.Definition = item.Definition;
				model.SchemaVersion = item.SchemaVersion;
				// Không dò ra loại hồ sơ nào thì giữ loại hồ sơ mẫu đang có ở máy này.
				if (unknownIds.Count == 0)
				{
					model.FolderIds = folderIds;
				}
			}
			else
			{
				// Luôn là mẫu riêng mới (Id mới): mẫu cùng gốc nhận qua đồng bộ sau này vẫn cập nhật bình thường.
				if (existing.Any(t => string.Equals((t.Title ?? string.Empty).Trim(), title, StringComparison.CurrentCultureIgnoreCase)))
				{
					title += " (nhập từ file)";
				}
				model = new PaTemplateModel
				{
					Code = UniqueCode(user, item.Code),
					Title = title,
					GroupName = item.GroupName,
					Description = item.Description,
					Definition = item.Definition,
					SchemaVersion = item.SchemaVersion,
					IsShow = true,
					// Giữ mã loại hồ sơ gốc: mẫu chưa hiện ở loại hồ sơ nào cho tới khi người dùng chọn lại.
					FolderIds = unknownIds.Count > 0 ? unknownIds : folderIds
				};
				if (unknownIds.Count > 0)
				{
					report.UnassignedTemplates++;
				}
			}
			ResponseModel<PaTemplateModel> saved = SaveTemplate(user, model);
			if (!saved.IsSuccess)
			{
				report.Errors.Add("«" + title + "»: " + saved.Message);
				continue;
			}
			if (overwrite)
			{
				report.Overwritten++;
				existing.Remove(match);
			}
			else
			{
				report.Added++;
			}
			existing.Add(saved.Data);
			report.ImportedIds.Add(saved.Data.Id);
		}
		return report;
	}

	// Loại hồ sơ của mẫu trong file ứng với loại hồ sơ của máy này: cùng Id, không thì cùng tên (và nhóm / danh mục).
	private static List<Guid> MapFolders(IEnumerable<PaTemplateFileFolder> source, List<PaFolderOption> folders, PaImportReport report)
	{
		List<Guid> result = new List<Guid>();
		foreach (PaTemplateFileFolder folder in source ?? Enumerable.Empty<PaTemplateFileFolder>())
		{
			PaFolderOption found = folders.FirstOrDefault(f => f.Id == folder.Id);
			if (found == null && !string.IsNullOrWhiteSpace(folder.Title))
			{
				List<PaFolderOption> sameTitle = folders.Where(f => string.Equals((f.Title ?? string.Empty).Trim(), folder.Title.Trim(), StringComparison.CurrentCultureIgnoreCase)).ToList();
				found = sameTitle.FirstOrDefault(f => string.Equals((f.Path ?? string.Empty).Trim(), (folder.Path ?? string.Empty).Trim(), StringComparison.CurrentCultureIgnoreCase))
					?? (sameTitle.Count == 1 ? sameTitle[0] : null);
			}
			if (found == null)
			{
				report.SkippedFolders++;
				continue;
			}
			if (!result.Contains(found.Id))
			{
				result.Add(found.Id);
			}
		}
		return result;
	}

	public List<string> GetDataNames(UserModel user, List<Guid> folderIds)
	{
		return _service.GetDataNames(user, folderIds ?? new List<Guid>());
	}

	public List<PaInstanceModel> GetInstances(UserModel user, Guid clientId, Guid? assetId)
	{
		return _service.GetInstances(user, clientId, assetId);
	}

	public List<PaInstanceSource> GetInstanceSources(UserModel user)
	{
		return _service.GetInstanceSources(user);
	}

	public PaInstanceModel GetInstance(UserModel user, Guid id)
	{
		return _service.GetInstance(user, id);
	}

	public PaInstanceModel GetActiveInstance(UserModel user, Guid clientId, Guid? assetId)
	{
		return _service.GetActiveInstance(user, clientId, assetId);
	}

	public PaInstanceModel CopyInstance(UserModel user, Guid sourceId, Guid clientId, Guid? assetId)
	{
		PaInstanceModel source = _service.GetInstance(user, sourceId);
		if (source == null)
		{
			return null;
		}
		return new PaInstanceModel
		{
			ClientId = clientId,
			AssetId = assetId,
			TemplateId = source.TemplateId,
			Title = source.Title,
			DefinitionSnapshot = source.DefinitionSnapshot,
			// Giữ bản mẫu của phương án nguồn: mẫu đã có bản mới thì khi mở vẫn nhận tên / vùng mới như phương án nguồn.
			TemplateRevision = source.TemplateRevision,
			IsActive = true,
			TemplateTitle = source.TemplateTitle,
			CurrentTemplateRevision = source.CurrentTemplateRevision
		};
	}

	public PaInstanceModel NewInstance(UserModel user, Guid clientId, Guid? assetId, PaTemplateModel template)
	{
		return new PaInstanceModel
		{
			ClientId = clientId,
			AssetId = assetId,
			TemplateId = template.Id,
			Title = template.Title,
			DefinitionSnapshot = template.Definition,
			TemplateRevision = template.Revision,
			IsActive = true,
			TemplateTitle = template.Title,
			CurrentTemplateRevision = template.Revision
		};
	}

	public ResponseModel<PaInstanceModel> SaveInstance(UserModel user, PaInstanceModel model)
	{
		if (!PaSheet.IsSheet(model.DefinitionSnapshot))
		{
			return new ResponseModel<PaInstanceModel> { Message = NotSheetMessage };
		}
		try
		{
			// Tính lại từ công thức rồi cất các ô đã đặt tên (khoá Word -> giá trị).
			model.Result = JsonHelper.Serialize(PaSheetDocx.Outputs(PaSheetDocx.Load(model.DefinitionSnapshot)).ToDictionary(q => "[" + q.Key + "]", q => q.Value));
		}
		catch (PaFormulaException ex)
		{
			return new ResponseModel<PaInstanceModel> { Message = ex.Message };
		}
		return _service.SaveInstance(user, model);
	}

	public ResponseModel DeleteInstance(UserModel user, Guid id)
	{
		return _service.DeleteInstance(user, id);
	}

	public PaDocxData BuildDocxData(UserModel user, Guid clientId, List<Guid> assetIds = null)
	{
		if (clientId == Guid.Empty)
		{
			return null;
		}
		// Phương án của các tab danh sách đang chọn (vd hợp đồng tín dụng đang in) đứng trước phương án của cả hồ sơ:
		// bảng trùng tên thì lấy của tab. Ô một giá trị của tab đã điền vào Dữ liệu của tab khi lưu phương án.
		List<PaInstanceModel> instances = (assetIds ?? new List<Guid>()).Where(id => id != Guid.Empty).Distinct()
			.Select(id => _service.GetActiveInstance(user, clientId, id))
			.Where(i => i != null)
			.ToList();
		PaInstanceModel main = _service.GetActiveInstance(user, clientId, null);
		if (main != null)
		{
			instances.Add(main);
		}
		PaDocxData result = null;
		foreach (PaInstanceModel instance in instances)
		{
			PaDocxData data = BuildDocxData(user, instance);
			if (result == null)
			{
				result = data;
				continue;
			}
			HashSet<string> keys = new HashSet<string>(result.Properties.Select(p => p.Key), StringComparer.OrdinalIgnoreCase);
			result.Properties.AddRange(data.Properties.Where(p => keys.Add(p.Key)));
			HashSet<string> blocks = new HashSet<string>(result.Blocks.Select(b => b.Key), StringComparer.OrdinalIgnoreCase);
			result.Blocks.AddRange(data.Blocks.Where(b => blocks.Add(b.Key)));
			HashSet<string> tables = new HashSet<string>(result.Tables.SelectMany(t => t.Names), StringComparer.Ordinal);
			result.Tables.AddRange(data.Tables.Where(t => !t.Names.Any(tables.Contains)));
		}
		return result;
	}

	private PaDocxData BuildDocxData(UserModel user, PaInstanceModel instance)
	{
		PaWorkbook book = PaSheetDocx.Load(instance.DefinitionSnapshot);
		// Như khi mở phương án: sheet phụ KhoaWord / Bang_... gộp về sheet tính, Word lấy đúng như trên màn hình.
		PaSheetFold.Fold(book);
		// Hồ sơ chưa mở lại phương án sau khi mẫu đặt thêm / sửa tên: Word vẫn theo tên và vùng của mẫu như khi mở.
		SyncTemplateNames(user, instance, book);
		return PaSheetDocx.Build(book, instance.Title);
	}

	public PaNameSync SyncTemplateNames(UserModel user, PaInstanceModel instance, PaWorkbook book)
	{
		if (instance == null || book == null || instance.TemplateId == Guid.Empty)
		{
			return new PaNameSync();
		}
		bool newer = instance.CurrentTemplateRevision > instance.TemplateRevision;
		// Đang đúng bản mẫu mà sổ tính chưa ghi tên của mẫu (hồ sơ mới lập / lập từ bản phần mềm cũ): ghi lại để lần
		// mẫu có bản mới biết tên nào mẫu thật sự đổi. Đã ghi rồi thì không phải đọc mẫu.
		bool stamp = !newer && book.TemplateNames == null && instance.CurrentTemplateRevision == instance.TemplateRevision;
		if (!newer && !stamp)
		{
			return new PaNameSync();
		}
		PaTemplateModel template = _service.GetTemplate(user, instance.TemplateId);
		if (template == null)
		{
			return new PaNameSync();
		}
		try
		{
			PaWorkbook templateBook = PaSheet.Deserialize(template.Definition);
			PaSheetFold.Fold(templateBook);
			if (stamp)
			{
				// Mẫu vừa lưu bản mới sau khi danh sách phương án được đọc thì thôi, để lần mở sau nhận như thường.
				if (template.Revision == instance.TemplateRevision)
				{
					book.TemplateNames = PaSheetEdit.NameBaseline(templateBook);
				}
				return new PaNameSync();
			}
			return PaSheetEdit.SyncNames(book, templateBook);
		}
		catch (PaFormulaException)
		{
			return new PaNameSync();
		}
	}
}
