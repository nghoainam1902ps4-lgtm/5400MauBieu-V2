using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;
using Dapper.Contrib.Extensions;
using Models.Entities;
using Models.Enums;
using Models.Extensions;
using Models.Interfaces.Server;
using Models.Interfaces.Utility;
using Models.Models.Core;
using Models.Models.Template;
using Models.Models.Utility;
using Models.ResourceFiles.Messages;
using Models.ResourceFiles.Utility;

namespace Daos.Tienich;

public class UtilityRepository : BaseRepository, IUtilityRepository
{
	private class ConditionSearch
	{
		public string FolderCondition { get; set; }

		public string CategoryCondition { get; set; }

		public string GroupCondition { get; set; }

		public ConditionSearch()
		{
			FolderCondition = "1=1";
			CategoryCondition = "1=1";
			GroupCondition = "1=1";
		}
	}

	private IFileStore _fileStore;

	private int SiteDefaultId => 0;

	public UtilityRepository(IFileStore fileStore, IConnection connection)
		: base(connection)
	{
		_fileStore = fileStore;
	}

	public ResponseModel UpdateAppUtility(UserModel user, UtilityModel model)
	{
		ResponseModel responseModel = new ResponseModel();
		using IDbConnection dbConnection = OpenDb();
		Utility_NoteEntity utility_NoteEntity = dbConnection.QueryFirstOrDefault<Utility_NoteEntity>("\r\n                select * from Utility_Notes where CreatedBy = @p0 limit 1\r\n            ", new
		{
			p0 = user.Id
		}, null, null, null);
		if (utility_NoteEntity == null)
		{
			utility_NoteEntity = new Utility_NoteEntity
			{
				Id = Guid.NewGuid(),
				SiteId = user.SiteId,
				Content = model.Content,
				CreatedBy = user.Id,
				CreatedTime = DateTime.Now
			};
			dbConnection.Insert(utility_NoteEntity, null, null);
		}
		else
		{
			utility_NoteEntity.Content = model.Content;
			utility_NoteEntity.CreatedTime = DateTime.Now;
			dbConnection.Update(utility_NoteEntity, null, null);
		}
		responseModel.Status = Status.Success;
		responseModel.Message = Res_Messages.UpdateSuccess;
		return responseModel;
	}

	public UtilityModel GetContent(UserModel user)
	{
		UtilityModel result = null;
		using (IDbConnection cnn = OpenDb())
		{
			Utility_NoteEntity utility_NoteEntity = cnn.QueryFirstOrDefault<Utility_NoteEntity>("\r\n                select * from Utility_Notes where CreatedBy = @p0 limit 1\r\n            ", new
			{
				p0 = user.Id
			}, null, null, null);
			if (utility_NoteEntity != null)
			{
				result = new UtilityModel
				{
					Content = utility_NoteEntity.Content
				};
			}
		}
		return result;
	}

	public IEnumerable<string> GetReplacementFileIds(UserModel user, Guid? groupId, Guid? categoryId, Guid? folderId)
	{
		ConditionSearch conditionSearch = new ConditionSearch();
		if (folderId.HasValue)
		{
			conditionSearch.FolderCondition = "1!=1";
		}
		if (categoryId.HasValue)
		{
			conditionSearch.CategoryCondition = "1!=1";
		}
		if (groupId.HasValue)
		{
			conditionSearch.GroupCondition = "1!=1";
		}
		using IDbConnection cnn = OpenDb();
		List<string> list = cnn.Query<string>("select td.FileId\r\n                from Template_Groups tg\r\n                    inner join Template_Categories tc on tc.GroupId = tg.Id\r\n                    inner join Template_Folders tf on tf.CategoryId = tc.Id\r\n                    inner join Template_Documents td on td.FolderId = tf.Id\r\n                where td.FileName like '%.docx' \r\n                    and(" + conditionSearch.FolderCondition + " or  tf.Id = @p0)\r\n                    and(" + conditionSearch.CategoryCondition + " or tc.id = @p1) \r\n                    and(" + conditionSearch.GroupCondition + " or tg.Id = @p2)\r\n                ", new
		{
			c1 = conditionSearch.FolderCondition,
			c2 = conditionSearch.CategoryCondition,
			c3 = conditionSearch.GroupCondition,
			p0 = folderId,
			p1 = categoryId,
			p2 = groupId
		}, null, buffered: true, null, null).ToList();
		if (!groupId.HasValue || groupId == Guid.Empty)
		{
			string text = "SELECT ff.FileId FROM File_Files ff WHERE Title LIKE '%.docx'";
			if (categoryId.HasValue)
			{
				text += " AND ff.FolderId = @p0";
			}
			List<string> collection = cnn.Query<string>(text, new
			{
				p0 = categoryId
			}, null, buffered: true, null, null).ToList();
			list.AddRange(collection);
		}
		return list;
	}

	public Replacement_PreviewModel GetFileInfo(UserModel user, Guid? groupId, Guid? categoryId, Guid? folderId, string fileId)
	{
		ConditionSearch conditionSearch = new ConditionSearch();
		if (folderId.HasValue)
		{
			conditionSearch.FolderCondition = "1!=1";
		}
		if (categoryId.HasValue)
		{
			conditionSearch.CategoryCondition = "1!=1";
		}
		if (groupId.HasValue)
		{
			conditionSearch.GroupCondition = "1!=1";
		}
		using IDbConnection cnn = OpenDb();
		Replacement_PreviewModel replacement_PreviewModel = cnn.QueryFirstOrDefault<Replacement_PreviewModel>("\r\n                            select td.FileId as Id, tg.Title as Module, tc.Title as Category, \r\n                                tf.Title as Folder, td.Title as Document\r\n                            from Template_Groups tg \r\n\t                            inner join Template_Categories tc on tc.GroupId = tg.Id\r\n\t                            inner join Template_Folders tf on tf.CategoryId = tc.Id\r\n\t                            inner join Template_Documents td on td.FolderId = tf.Id\r\n                            where td.FileId = @p0\r\n                                and(" + conditionSearch.FolderCondition + " or  tf.Id = @p1)\r\n                                and(" + conditionSearch.CategoryCondition + " or tc.id = @p2) \r\n                                and(" + conditionSearch.GroupCondition + " or tg.Id = @p3)\r\n                            limit 1\r\n                        ", new
		{
			p0 = fileId,
			p1 = folderId,
			p2 = categoryId,
			p3 = groupId
		}, null, null, null);
		if ((!groupId.HasValue || groupId == Guid.Empty) && replacement_PreviewModel == null)
		{
			string text = "SELECT \r\n                        ff.FileId as Id\r\n                        , 'Mẫu biểu chung' as Module\r\n                        , ff2.Title as Category\r\n                        , '' Folder\r\n                        , ff.Title  as Document\r\n                        FROM File_Files ff \r\n                        INNER JOIN File_Folders ff2 ON ff.FolderId = ff2.Id \r\n                        WHERE ff.FileId = @p0";
			if (categoryId.HasValue)
			{
				text += " and ff.FolderId = @p1";
			}
			return cnn.QueryFirstOrDefault<Replacement_PreviewModel>(text, new
			{
				p0 = fileId,
				p1 = categoryId
			}, null, null, null);
		}
		return replacement_PreviewModel;
	}

	public ResponseModel CreateLetter(UserModel user, LetterCreateModel model)
	{
		ResponseModel responseModel = new ResponseModel();
		using (IDbConnection dbConnection = OpenDb())
		{
			if (dbConnection.QueryFirstOrDefault<int?>("\r\n                select 1 from Utility_Letters\r\n                where SiteId = @p0 and Title = @p1\r\n                limit 1\r\n            ", new
			{
				p0 = user.SiteId,
				p1 = model.Title
			}, null, null, null) == 1)
			{
				responseModel.Status = Status.Existed;
				responseModel.Message = Res_ValidationMessage.MustBeUniqueInfo;
			}
			else
			{
				string fileId = null;
				string error = string.Empty;
				if (model.FileData != null && model.FileData.Length != 0)
				{
					Guid? guid = _fileStore.Save(model.FileData, out error);
					if (guid.HasValue)
					{
						fileId = guid.ToString();
					}
				}
				else
				{
					fileId = model.FileId.ToString();
				}
				IEnumerable<Guid> enumerable = dbConnection.Query<Guid>("\r\n                    select ul.Id \r\n                    from Utility_Letters ul\r\n                    where  ul.Position >= @p0\r\n                    order by ul.Position asc, ul.CreatedTime\r\n                ", new
				{
					p0 = model.Position
				}, null, buffered: true, null, null);
				model.Position = ((model.Position <= 0) ? 1 : model.Position);
				int num = model.Position + 1;
				foreach (Guid item in enumerable)
				{
					dbConnection.Execute("\r\n                        update Utility_Letters set Position = @p1\r\n                        where Id = @p0\r\n                    ", new
					{
						p0 = item,
						p1 = num
					}, null, null, null);
					num++;
				}
				dbConnection.Insert(new Utility_LetterEntity
				{
					FileId = fileId,
					Id = Guid.NewGuid(),
					IsShow = model.Show,
					CreatedBy = user.Id,
					Title = model.Title,
					SiteId = user.SiteId,
					Position = model.Position,
					FileName = model.FileName,
					CreatedTime = DateTime.Now,
					Note = model.Note
				}, null, null);
				responseModel.Status = Status.Success;
			}
		}
		return responseModel;
	}

	public List<LetterListItemModel> GetLetter(UserModel user)
	{
		using IDbConnection cnn = OpenDb();
		return cnn.Query<LetterListItemModel>("\r\n                select Id,FileId,IsShow as Show,Title,FileName,Position,Note \r\n                from Utility_Letters u\r\n                order by u.Position,u.CreatedTime", null, null, buffered: true, null, null).ToList();
	}

	public ResponseModel DeleteLetter(UserModel user, Guid id)
	{
		ResponseModel responseModel = new ResponseModel();
		using (IDbConnection connection = OpenDb())
		{
			Utility_LetterEntity utility_LetterEntity = connection.Get<Utility_LetterEntity>(id, null, null);
			if (utility_LetterEntity != null)
			{
				_fileStore.Delete(Guid.Parse(utility_LetterEntity.FileId));
				connection.Delete(utility_LetterEntity, null, null);
				responseModel.Status = Status.Success;
				responseModel.Message = Res_Messages.DeleteSuccess;
			}
			else
			{
				responseModel.Status = Status.NotFound;
				responseModel.Message = Res_ValidationMessage.NotFoundData;
			}
		}
		return responseModel;
	}

	public LetterEditModel GetUpdateLetter(UserModel user, Guid letterId)
	{
		using IDbConnection connection = OpenDb();
		Utility_LetterEntity utility_LetterEntity = connection.Get<Utility_LetterEntity>(letterId, null, null);
		if (utility_LetterEntity != null)
		{
			return new LetterEditModel
			{
				Id = utility_LetterEntity.Id,
				Title = utility_LetterEntity.Title,
				Show = utility_LetterEntity.IsShow,
				FileId = utility_LetterEntity.FileId.ToString(),
				FileName = utility_LetterEntity.FileName,
				Position = utility_LetterEntity.Position.GetValueOrDefault(),
				Note = utility_LetterEntity.Note
			};
		}
		return null;
	}

	public ResponseModel UpdateLetter(UserModel user, LetterEditModel model)
	{
		ResponseModel responseModel = new ResponseModel();
		using (IDbConnection dbConnection = OpenDb())
		{
			Utility_LetterEntity utility_LetterEntity = dbConnection.Get<Utility_LetterEntity>(model.Id, null, null);
			if (utility_LetterEntity == null)
			{
				responseModel.Status = Status.NotFound;
				responseModel.Message = Res_ValidationMessage.NotFoundData;
			}
			else
			{
				if (dbConnection.QueryFirstOrDefault<int?>("\r\n                    select 1 from Utility_Letters\r\n                    where SiteId = @p0 and Id <> @p1 and Title = @p2\r\n                ", new
				{
					p0 = user.SiteId,
					p1 = model.Id,
					p2 = model.Title
				}, null, null, null) == 1)
				{
					responseModel.Status = Status.Existed;
					responseModel.Message = Res_ValidationMessage.MustBeUniqueInfo;
				}
				else
				{
					string error = string.Empty;
					if (model.FileData != null && model.FileData.Length != 0)
					{
						Guid? guid = _fileStore.Save(model.FileData, out error);
						if (guid.HasValue)
						{
							guid.ToString();
						}
						model.FileId = guid.ToString();
					}
					else
					{
						model.FileId = utility_LetterEntity.FileId;
					}
				}
				List<Guid> list = dbConnection.Query<Guid>("\r\n                    select ul.Id \r\n                    from Utility_Letters ul\r\n                    where ul.Position >= @p0 and ul.Id <> @p1\r\n                    order by ul.Position asc, ul.CreatedTime\r\n                ", new
				{
					p0 = model.Position,
					p1 = utility_LetterEntity.Id
				}, null, buffered: true, null, null).ToList();
				model.Position = ((model.Position <= 0) ? 1 : model.Position);
				int num = model.Position + 1;
				foreach (Guid item in list)
				{
					dbConnection.Execute("\r\n                        update Utility_Letters set Position = @p1\r\n                        where Id = @p0\r\n                    ", new
					{
						p0 = item,
						p1 = num
					}, null, null, null);
					num++;
				}
				utility_LetterEntity.FileId = model.FileId;
				utility_LetterEntity.Title = model.Title;
				utility_LetterEntity.IsShow = model.Show;
				utility_LetterEntity.Position = model.Position;
				utility_LetterEntity.FileName = model.FileName;
				utility_LetterEntity.UpdatedTime = DateTime.Now;
				utility_LetterEntity.Note = model.Note;
				dbConnection.Update(utility_LetterEntity, null, null);
				responseModel.Status = Status.Success;
				responseModel.Message = Res_Messages.UpdateSuccess;
			}
		}
		return responseModel;
	}

	public ResponseModel CreateClientMoney(UserModel user, ClientMoneyModel model)
	{
		ResponseModel responseModel = new ResponseModel();
		using IDbConnection connection = OpenDb();
		ClientMoneyEntity clientMoneyEntity = new ClientMoneyEntity
		{
			Id = Guid.NewGuid(),
			SiteId = SiteDefaultId,
			ClientName = model.ClientName,
			IdentityNumber = model.IdentityNumber,
			IdentityDate = model.IdentityDate,
			IdentityPlace = model.IdentityPlace,
			Phone = model.Phone,
			Address = model.Address,
			ContentText = model.ContentText,
			IsInput = model.IsInput,
			T_500_000 = model.T_500_000,
			T_200_000 = model.T_200_000,
			T_100_000 = model.T_100_000,
			T_50_000 = model.T_50_000,
			T_20_000 = model.T_20_000,
			T_10_000 = model.T_10_000,
			T_5_000 = model.T_5_000,
			T_2_000 = model.T_2_000,
			T_1_000 = model.T_1_000,
			T_500 = model.T_500,
			T_200 = model.T_200,
			T_100 = model.T_100,
			CreatedTime = DateTime.Now,
			UpdatedTime = null,
			CreatedBy = user.Id
		};
		long num = connection.Insert(clientMoneyEntity, null, null);
		responseModel.Status = ((num > 0) ? Status.Success : Status.Fail);
		responseModel.Data = clientMoneyEntity.Id;
		return responseModel;
	}

	public ResponseModel UpdateClientMoney(UserModel user, ClientMoneyModel model)
	{
		ResponseModel responseModel = new ResponseModel();
		using IDbConnection dbConnection = OpenDb();
		ClientMoneyEntity clientMoneyEntity = dbConnection.QuerySingleOrDefault<ClientMoneyEntity>("select * from [Client_Money] where Id = @p0 and CreatedBy = @p1", new
		{
			p0 = model.Id,
			p1 = user.Id
		}, null, null, null);
		if (clientMoneyEntity != null)
		{
			clientMoneyEntity.ClientName = model.ClientName;
			clientMoneyEntity.IdentityNumber = model.IdentityNumber;
			clientMoneyEntity.IdentityDate = model.IdentityDate;
			clientMoneyEntity.IdentityPlace = model.IdentityPlace;
			clientMoneyEntity.Phone = model.Phone;
			clientMoneyEntity.Address = model.Address;
			clientMoneyEntity.ContentText = model.ContentText;
			clientMoneyEntity.IsInput = model.IsInput;
			clientMoneyEntity.T_500_000 = model.T_500_000;
			clientMoneyEntity.T_200_000 = model.T_200_000;
			clientMoneyEntity.T_100_000 = model.T_100_000;
			clientMoneyEntity.T_50_000 = model.T_50_000;
			clientMoneyEntity.T_20_000 = model.T_20_000;
			clientMoneyEntity.T_10_000 = model.T_10_000;
			clientMoneyEntity.T_5_000 = model.T_5_000;
			clientMoneyEntity.T_2_000 = model.T_2_000;
			clientMoneyEntity.T_1_000 = model.T_1_000;
			clientMoneyEntity.T_500 = model.T_500;
			clientMoneyEntity.T_200 = model.T_200;
			clientMoneyEntity.T_100 = model.T_100;
			clientMoneyEntity.UpdatedTime = DateTime.Now;
			bool flag = dbConnection.Update(clientMoneyEntity, null, null);
			responseModel.Status = (flag ? Status.Success : Status.Fail);
			return responseModel;
		}
		responseModel.Status = Status.NotFound;
		return responseModel;
	}

	public ResponseModel DeleteClientMoney(UserModel user, Guid clientMoneyId)
	{
		using IDbConnection dbConnection = OpenDb();
		ClientMoneyEntity clientMoneyEntity = dbConnection.QuerySingleOrDefault<ClientMoneyEntity>("select * from [Client_Money] where Id = @p0 and CreatedBy = @p1", new
		{
			p0 = clientMoneyId,
			p1 = user.Id
		}, null, null, null);
		ResponseModel responseModel = new ResponseModel();
		if (clientMoneyEntity == null)
		{
			responseModel.Status = Status.NotFound;
			return responseModel;
		}
		dbConnection.Delete(clientMoneyEntity, null, null);
		return responseModel;
	}

	public List<ClientMoneyModel> SearchClientMoney(UserModel user, bool searchAll)
	{
		using IDbConnection connection = OpenDb();
		if (searchAll)
		{
			return connection.Query<ClientMoneyEntity>("select * from [Client_Money] where CreatedBy = @userId", new
			{
				userId = user.Id
			}, null, buffered: true, null, null).Select(ToClientMoneyModel).ToList();
		}
		return connection.Query<ClientMoneyEntity>("select * from [Client_Money] where CreatedBy = @userId and CreatedTime >= @start and CreatedTime < @stop", new
		{
			userId = user.Id,
			start = DateTime.Today,
			stop = DateTime.Today.AddDays(1.0)
		}, null, buffered: true, null, null).Select(ToClientMoneyModel).ToList();
	}

	public ResponseModel ClearData(UserModel user, bool keep30days)
	{
		using IDbConnection cnn = OpenDb();
		ResponseModel responseModel = new ResponseModel();
		// Chỉ xoá dữ liệu kê tiền của chính user đang đăng nhập.
		int num = (keep30days ? cnn.Execute("delete from [Client_Money] where CreatedBy = @userId and ifnull(UpdatedTime, CreatedTime) < @before", new
		{
			userId = user.Id,
			before = DateTime.Today.AddDays(-30.0)
		}, null, null, null) : cnn.Execute("delete from [Client_Money] where CreatedBy = @userId", new
		{
			userId = user.Id
		}, null, null, null));
		responseModel.Status = ((num > 0) ? Status.Success : Status.Fail);
		return responseModel;
	}

	public List<ClientMoneyModel> SearchClientMoneyKey(UserModel user, DateTime date, string keyword)
	{
		using IDbConnection connection = OpenDb();
		IEnumerable<ClientMoneyEntity> source = connection.Query<ClientMoneyEntity>("select * from [Client_Money] where CreatedBy = @userId and CreatedTime >= @start and CreatedTime < @stop", new
		{
			userId = user.Id,
			start = date.Date,
			stop = date.Date.AddDays(1.0)
		}, null, buffered: true, null, null);
		if (!string.IsNullOrWhiteSpace(keyword))
		{
			string[] array = keyword.Trim().Split(new char[1] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
			foreach (string item in array)
			{
				string word = item;
				source = source.Where((ClientMoneyEntity q) => ContainsIgnoreCase(q.ClientName, word) || ContainsIgnoreCase(q.IdentityNumber, word) || ContainsIgnoreCase(q.Phone, word) || ContainsIgnoreCase(q.Address, word));
			}
		}
		return (from q in source.Select(ToClientMoneyModel)
			orderby q.CreatedTime descending
			select q).ToList();
	}

	private static bool ContainsIgnoreCase(string value, string word)
	{
		return value != null && value.IndexOf(word, StringComparison.CurrentCultureIgnoreCase) >= 0;
	}

	private static ClientMoneyModel ToClientMoneyModel(ClientMoneyEntity model)
	{
		return new ClientMoneyModel
		{
			Id = model.Id,
			ClientName = model.ClientName,
			IdentityNumber = model.IdentityNumber,
			IdentityDate = model.IdentityDate,
			IdentityPlace = model.IdentityPlace,
			Phone = model.Phone,
			Address = model.Address,
			ContentText = model.ContentText,
			IsInput = model.IsInput,
			T_500_000 = model.T_500_000,
			T_200_000 = model.T_200_000,
			T_100_000 = model.T_100_000,
			T_50_000 = model.T_50_000,
			T_20_000 = model.T_20_000,
			T_10_000 = model.T_10_000,
			T_5_000 = model.T_5_000,
			T_2_000 = model.T_2_000,
			T_1_000 = model.T_1_000,
			T_500 = model.T_500,
			T_200 = model.T_200,
			T_100 = model.T_100,
			CreatedTime = model.CreatedTime,
			UpdatedTime = model.UpdatedTime,
			CreatedBy = model.CreatedBy
		};
	}

	public ResponseModel<List<ClipboardGroupConfigModel>> GetClipboardGroups(UserModel user)
	{
		ResponseModel<List<ClipboardGroupConfigModel>> responseModel = new ResponseModel<List<ClipboardGroupConfigModel>>();
		try
		{
			using IDbConnection cnn = OpenDb();
			List<ClipboardGroupConfigModel> data = cnn.Query<ClipboardGroupConfigModel>("SELECT Id, GroupCode, GroupName FROM App_ClipboardGroupOption", null, null, buffered: true, null, null).ToList();
			responseModel.Data = data;
			responseModel.Status = Status.Success;
			return responseModel;
		}
		catch (Exception ex)
		{
			responseModel.Message = ex.Message;
			responseModel.Status = Status.Fail;
			return responseModel;
		}
	}

	public ResponseModel<List<QRCodeGroupConfigModel>> GetQRCodeGroups(UserModel user)
	{
		ResponseModel<List<QRCodeGroupConfigModel>> responseModel = new ResponseModel<List<QRCodeGroupConfigModel>>();
		try
		{
			using IDbConnection cnn = OpenDb();
			List<QRCodeGroupConfigModel> data = cnn.Query<QRCodeGroupConfigModel>("SELECT Id, GroupName FROM App_QRCodeGroupOption", null, null, buffered: true, null, null).ToList();
			responseModel.Data = data;
			responseModel.Status = Status.Success;
			return responseModel;
		}
		catch (Exception ex)
		{
			responseModel.Message = ex.Message;
			responseModel.Status = Status.Fail;
			return responseModel;
		}
	}

	public ResponseModel<List<ClipboardConfigModel>> GetClipboards(UserModel user, int groupId)
	{
		ResponseModel<List<ClipboardConfigModel>> responseModel = new ResponseModel<List<ClipboardConfigModel>>();
		try
		{
			using IDbConnection cnn = OpenDb();
			if ((from q in cnn.Query<ClipboardGroupConfigModel>("SELECT Id, GroupCode, GroupName FROM App_ClipboardGroupOption", null, null, buffered: true, null, null)
				where q.Id == groupId
				select q).FirstOrDefault() == null)
			{
				responseModel.Message = UtilityRes.DataNotFound;
				responseModel.Status = Status.Fail;
				return responseModel;
			}
			List<ClipboardConfigModel> data = (from q in cnn.Query<ClipboardConfigModel>("SELECT Id, GroupId, OutSiteCode, InsiteCode FROM App_ClipboardOption", null, null, buffered: true, null, null)
				where q.GroupId == groupId
				select q).ToList();
			responseModel.Data = data;
			responseModel.Status = Status.Success;
			return responseModel;
		}
		catch (Exception ex)
		{
			responseModel.Message = ex.Message;
			responseModel.Status = Status.Fail;
			return responseModel;
		}
	}

	public ResponseModel<List<QRCodeConfigModel>> GetQRCodes(UserModel user, int groupId)
	{
		ResponseModel<List<QRCodeConfigModel>> responseModel = new ResponseModel<List<QRCodeConfigModel>>();
		try
		{
			using IDbConnection cnn = OpenDb();
			if ((from q in cnn.Query<QRCodeGroupConfigModel>("SELECT * FROM App_QRCodeGroupOption", null, null, buffered: true, null, null)
				where q.Id == groupId
				select q).FirstOrDefault() == null)
			{
				responseModel.Message = UtilityRes.DataNotFound;
				responseModel.Status = Status.Fail;
				return responseModel;
			}
			List<QRCodeConfigModel> source = (from q in cnn.Query<QRCodeConfigModel>("SELECT Id, GroupId, OutSiteCode, InsiteCode FROM App_QRCodeOption", null, null, buffered: true, null, null)
				where q.GroupId == groupId
				select q).ToList();
			source = source.OrderBy((QRCodeConfigModel q) => q.Id).ToList();
			int num = 0;
			foreach (QRCodeConfigModel item in source)
			{
				item.Index = num;
				num++;
			}
			responseModel.Data = source;
			responseModel.Status = Status.Success;
			return responseModel;
		}
		catch (Exception ex)
		{
			responseModel.Message = ex.Message;
			responseModel.Status = Status.Fail;
			return responseModel;
		}
	}

	public ResponseModel<List<ClipboardConfigModel>> SaveClipboards(UserModel user, int groupId, List<ClipboardConfigModel> clipboards)
	{
		ResponseModel<List<ClipboardConfigModel>> responseModel = new ResponseModel<List<ClipboardConfigModel>>();
		try
		{
			using (IDbConnection dbConnection = OpenDb())
			{
				int num = dbConnection.Query<int>("SELECT MAX(Id) FROM App_ClipboardOption", null, null, buffered: true, null, null).FirstOrDefault();
				ClipboardGroupConfigModel group = (from q in dbConnection.Query<ClipboardGroupConfigModel>("SELECT Id, GroupCode, GroupName FROM App_ClipboardGroupOption", null, null, buffered: true, null, null)
					where q.Id == groupId
					select q).FirstOrDefault();
				if (group == null)
				{
					responseModel.Message = UtilityRes.DataNotFound;
					responseModel.Status = Status.Fail;
					return responseModel;
				}
				List<ClipboardOptionEntity> source = (from q in dbConnection.Query<ClipboardOptionEntity>("SELECT Id, GroupId, OutSiteCode, InsiteCode FROM App_ClipboardOption", null, null, buffered: true, null, null)
					where q.GroupId == groupId
					select q).ToList();
				List<int> submitIds = (from q in clipboards
					where q.Id > 0
					select q.Id).Distinct().ToList();
				List<ClipboardConfigModel> list = clipboards.Where((ClipboardConfigModel q) => q.Id > 0).ToList();
				List<ClipboardOptionEntity> list2 = (from q in clipboards
					where q.Id <= 0
					select new ClipboardOptionEntity
					{
						GroupId = @group.Id,
						InsiteCode = q.InsiteCode.Trim(),
						OutSiteCode = q.OutSiteCode.Trim(),
						UpdatedTime = DateTime.Now
					}).ToList();
				foreach (ClipboardOptionEntity item in source.Where((ClipboardOptionEntity q) => !submitIds.Contains(q.Id)).ToList())
				{
					dbConnection.Execute("DELETE FROM App_ClipboardOption WHERE Id = @p0", new
					{
						p0 = item.Id
					}, null, null, null);
				}
				foreach (ClipboardConfigModel item2 in list)
				{
					dbConnection.Execute("UPDATE App_ClipboardOption SET\r\n                                GroupId = @p1,\r\n                                InsiteCode = @p2,\r\n                                OutSiteCode = @p3,\r\n                                UpdatedTime = @p4\r\n                                WHERE Id = @p0", new
					{
						p0 = item2.Id,
						p1 = group.Id,
						p2 = item2.InsiteCode.Trim(),
						p3 = item2.OutSiteCode.Trim(),
						p4 = DateTime.Now
					}, null, null, null);
				}
				foreach (ClipboardOptionEntity item3 in list2)
				{
					num = (item3.Id = num + 1);
					dbConnection.Insert(item3, null, null);
				}
				responseModel.Status = Status.Success;
			}
			return GetClipboards(user, groupId);
		}
		catch (Exception ex)
		{
			responseModel.Message = ex.Message;
			responseModel.Status = Status.Fail;
			return responseModel;
		}
	}

	public ResponseModel<List<QRCodeConfigModel>> SaveQRCodes(UserModel user, int groupId, List<QRCodeConfigModel> qrCodes)
	{
		ResponseModel<List<QRCodeConfigModel>> responseModel = new ResponseModel<List<QRCodeConfigModel>>();
		try
		{
			using (IDbConnection cnn = OpenDb())
			{
				QRCodeGroupConfigModel qRCodeGroupConfigModel = (from q in cnn.Query<QRCodeGroupConfigModel>("SELECT * FROM App_QRCodeGroupOption", null, null, buffered: true, null, null)
					where q.Id == groupId
					select q).FirstOrDefault();
				if (qRCodeGroupConfigModel == null)
				{
					responseModel.Message = UtilityRes.DataNotFound;
					responseModel.Status = Status.Fail;
					return responseModel;
				}
				foreach (QRCodeConfigModel qrCode in qrCodes)
				{
					cnn.Execute("UPDATE App_QRCodeOption SET\r\n                                GroupId = @p1,\r\n                                InsiteCode = @p2,\r\n                                UpdatedTime = @p4\r\n                                WHERE Id = @p0", new
					{
						p0 = qrCode.Id,
						p1 = qRCodeGroupConfigModel.Id,
						p2 = qrCode.InsiteCode.Trim(),
						p4 = DateTime.Now
					}, null, null, null);
				}
				responseModel.Status = Status.Success;
			}
			return GetQRCodes(user, groupId);
		}
		catch (Exception ex)
		{
			responseModel.Message = ex.Message;
			responseModel.Status = Status.Fail;
			return responseModel;
		}
	}

	public ResponseModel SaveQRCodeGroup(UserModel user, QRCodeGroupConfigModel model)
	{
		ResponseModel responseModel = new ResponseModel
		{
			Status = Status.Success
		};
		if (model.GroupName.IsNullOrWhiteSpace())
		{
			responseModel.Status = Status.Fail;
			responseModel.Message = "Tên không được để trống!";
			return responseModel;
		}
		using IDbConnection dbConnection = OpenDb();
		QRCodeGroupOptionEntity qRCodeGroupOptionEntity = new QRCodeGroupOptionEntity
		{
			Id = model.Id,
			GroupName = model.GroupName
		};
		if (dbConnection.QueryFirstOrDefault<int?>("SELECT 1 \r\n                        FROM App_QRCodeGroupOption aqgo \r\n                        WHERE \r\n                        LOWER(aqgo.GroupName) = @p0\r\n                        AND aqgo.Id != @p1", new
		{
			p0 = qRCodeGroupOptionEntity.GroupName?.ToLower(),
			p1 = qRCodeGroupOptionEntity.Id
		}, null, null, null).HasValue)
		{
			responseModel.Status = Status.Fail;
			responseModel.Message = "Tên không được trùng!";
			return responseModel;
		}
		if (qRCodeGroupOptionEntity.Id > 0)
		{
			dbConnection.Update(qRCodeGroupOptionEntity, null, null);
		}
		else
		{
			qRCodeGroupOptionEntity.Id = dbConnection.QueryFirstOrDefault<int?>("SELECT MAX(Id) FROM App_QRCodeGroupOption", null, null, null, null).GetValueOrDefault() + 1;
			dbConnection.Insert(qRCodeGroupOptionEntity, null, null);
			dbConnection.Execute("DELETE FROM App_QRCodeOption WHERE GroupId = @p0", new
			{
				p0 = qRCodeGroupOptionEntity.Id
			}, null, null, null);
			DateTime now = DateTime.Now;
			int valueOrDefault = dbConnection.QueryFirstOrDefault<int?>("SELECT MAX(Id) FROM App_QRCodeOption", null, null, null, null).GetValueOrDefault();
			QRCodeOptionEntity entityToInsert = new QRCodeOptionEntity
			{
				Id = valueOrDefault + 1,
				GroupId = qRCodeGroupOptionEntity.Id,
				OutSiteCode = "Căn cước công dân",
				InsiteCode = "CMND",
				UpdatedTime = now
			};
			QRCodeOptionEntity entityToInsert2 = new QRCodeOptionEntity
			{
				Id = valueOrDefault + 2,
				GroupId = qRCodeGroupOptionEntity.Id,
				OutSiteCode = "Chứng minh nhân dân",
				InsiteCode = "",
				UpdatedTime = now
			};
			QRCodeOptionEntity entityToInsert3 = new QRCodeOptionEntity
			{
				Id = valueOrDefault + 3,
				GroupId = qRCodeGroupOptionEntity.Id,
				OutSiteCode = "Họ và tên",
				InsiteCode = "Tên khách hàng",
				UpdatedTime = now
			};
			QRCodeOptionEntity entityToInsert4 = new QRCodeOptionEntity
			{
				Id = valueOrDefault + 4,
				GroupId = qRCodeGroupOptionEntity.Id,
				OutSiteCode = "Ngày sinh",
				InsiteCode = "Năm sinh",
				UpdatedTime = now
			};
			QRCodeOptionEntity entityToInsert5 = new QRCodeOptionEntity
			{
				Id = valueOrDefault + 5,
				GroupId = qRCodeGroupOptionEntity.Id,
				OutSiteCode = "Giới tính",
				InsiteCode = "Giới tính",
				UpdatedTime = now
			};
			QRCodeOptionEntity entityToInsert6 = new QRCodeOptionEntity
			{
				Id = valueOrDefault + 6,
				GroupId = qRCodeGroupOptionEntity.Id,
				OutSiteCode = "Nơi thường trú",
				InsiteCode = "Địa chỉ",
				UpdatedTime = now
			};
			QRCodeOptionEntity entityToInsert7 = new QRCodeOptionEntity
			{
				Id = valueOrDefault + 7,
				GroupId = qRCodeGroupOptionEntity.Id,
				OutSiteCode = "Ngày cấp",
				InsiteCode = "Ngày cấp",
				UpdatedTime = now
			};
			dbConnection.Insert(entityToInsert, null, null);
			dbConnection.Insert(entityToInsert2, null, null);
			dbConnection.Insert(entityToInsert3, null, null);
			dbConnection.Insert(entityToInsert4, null, null);
			dbConnection.Insert(entityToInsert5, null, null);
			dbConnection.Insert(entityToInsert6, null, null);
			dbConnection.Insert(entityToInsert7, null, null);
		}
		return responseModel;
	}

	public ResponseModel DeleteQRCodeGroup(UserModel user, int id)
	{
		ResponseModel responseModel = new ResponseModel
		{
			Status = Status.Success
		};
		using IDbConnection dbConnection = OpenDb();
		QRCodeGroupOptionEntity qRCodeGroupOptionEntity = dbConnection.QueryFirstOrDefault<QRCodeGroupOptionEntity>("SELECT * FROM App_QRCodeGroupOption WHERE Id = @p0", new
		{
			p0 = id
		}, null, null, null);
		if (qRCodeGroupOptionEntity == null)
		{
			responseModel.Status = Status.Fail;
			responseModel.Message = "Không tìm thấy dữ liệu cần xóa!";
			return responseModel;
		}
		dbConnection.Delete(qRCodeGroupOptionEntity, null, null);
		dbConnection.Execute("DELETE FROM App_QRCodeOption WHERE GroupId = @p0", new
		{
			p0 = qRCodeGroupOptionEntity.Id
		}, null, null, null);
		return responseModel;
	}

	public List<TemplateGroupListItemModel> GetGroups(UserModel user)
	{
		using IDbConnection cnn = OpenDb();
		List<TemplateGroupListItemModel> list = cnn.Query<TemplateGroupListItemModel>("\r\n                select Id,Title from Template_Groups  \r\n                order by Position asc\r\n                ", null, null, buffered: true, null, null).ToList();
		list.Add(new TemplateGroupListItemModel
		{
			Id = Guid.Empty,
			Title = "Mẫu biểu chung"
		});
		return list;
	}

	public List<CategoryListItemModel> GetCategories(UserModel user, Guid groupId)
	{
		using IDbConnection cnn = OpenDb();
		string sql = "\r\n                select \r\n                c.Id \r\n                , c.IsShow AS Show\r\n                , g.Title as \"Group\"\r\n                , c.Title \r\n                , c.\"Position\" \r\n                from Template_Categories c inner join Template_Groups g on c.GroupId = g.Id\r\n                where g.Id = @p0\r\n                order by c.Position asc, c.CreatedTime asc\r\n                ";
		if (groupId == Guid.Empty)
		{
			sql = "SELECT \r\n                    ff.Id \r\n                    , 1 AS Show\r\n                    , \"Mẫu biểu chung\" AS \"Group\"\r\n                    , ff.Title \r\n                    , ROW_NUMBER() OVER(ORDER BY ff.Title ASC) AS \"Position\"\r\n                    FROM File_Folders ff\r\n                    ORDER BY ff.Title ASC";
		}
		return cnn.Query<CategoryListItemModel>(sql, new
		{
			p0 = groupId
		}, null, buffered: true, null, null).ToList();
	}

	public List<FolderListItemModel> GetFolders(UserModel user, Guid groupId, Guid categoryId)
	{
		new List<FolderListItemModel>();
		using IDbConnection cnn = OpenDb();
		string sql = "\r\n                select tf.Id, tf.IsShow as Show, tf.Title, \r\n                    tf.\"Position\", tf.IsShowAssetButton, tf.IsShowProjectButton, tf.IsShowBreakLine, tf.IsShowCategoryType \r\n                from Template_Folders tf\r\n                where tf.SiteId = @p0 and tf.CategoryId = @p1\r\n                order by tf.Position asc, tf.CreatedTime asc\r\n                ";
		if (groupId == Guid.Empty)
		{
			sql = "SELECT \r\n                    ff.Id \r\n                    , 1 AS Show\r\n                    , ff.Title \r\n                    , ROW_NUMBER() OVER(ORDER BY ff.Title ASC) AS \"Position\"\r\n                    FROM File_Files ff \r\n                    INNER JOIN File_Folders ff2 ON ff.FolderId = ff2.Id";
		}
		return cnn.Query<FolderListItemModel>(sql, new
		{
			p0 = user.SiteId,
			p1 = categoryId
		}, null, buffered: true, null, null).ToList();
	}
}
