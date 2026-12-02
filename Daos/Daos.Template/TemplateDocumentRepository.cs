using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;
using Dapper.Contrib.Extensions;
using Models.Entities;
using Models.Enums;
using Models.Extensions;
using Models.Helpers;
using Models.Interfaces.Server;
using Models.Interfaces.Template;
using Models.Models.Core;
using Models.Models.Template;
using Models.ResourceFiles.Messages;

namespace Daos.Template;

public class TemplateDocumentRepository : BaseRepository, ITemplateDocumentRepository
{
	private IFileStore _fileStore;

	public TemplateDocumentRepository(IFileStore fileStore, IConnection connection)
		: base(connection)
	{
		_fileStore = fileStore;
	}

	public List<DocumentListItemModel> GetTemplateDocuments(UserModel user, Guid folderId)
	{
		using IDbConnection cnn = OpenDb();
		return cnn.Query<DocumentListItemModel>("\r\n                select td.IsShow as Show, td.*, fo.Title FolderTitle\r\n                from Template_Documents td\r\n\t\t\t\tleft join File_Files fi on td.FileId = fi.FileId and td.FromFileType = 1\r\n\t\t\t\tleft join File_Folders fo on fi.FolderId = fo.Id\r\n                where td.FolderId = @p0\r\n                order by td.Position asc, td.CreatedTime asc\r\n            ", new
		{
			p0 = folderId
		}, null, buffered: true, null, null).ToList();
	}

	public ResponseModel CreateTemplateDocument(UserModel user, DocumentCreateModel model)
	{
		ResponseModel responseModel = new ResponseModel();
		if (model.FromFileType == FileFrom.Local.GetId() && (model.FileName.Contains("/") || model.FileName.Contains("\\")))
		{
			responseModel.Status = Status.Fail;
			responseModel.Message = "Tên file không hợp lệ";
			return responseModel;
		}
		using (IDbConnection dbConnection = OpenDb())
		{
			if (dbConnection.QueryFirstOrDefault<int?>("\r\n                select 1 from Template_Documents\r\n                where FolderId=@p0 and Title=@p1\r\n                limit 1\r\n            ", new
			{
				p0 = model.FolderId,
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
				if (!model.SkipPosition)
				{
					List<Guid> list = dbConnection.Query<Guid>("\r\n                        select tbl.Id \r\n                        from Template_Documents tbl\r\n                        where tbl.FolderId = @p0 and tbl.Position >= @p1\r\n                        order by tbl.Position asc, tbl.CreatedTime\r\n                ", new
					{
						p0 = model.FolderId,
						p1 = model.Position
					}, null, buffered: true, null, null).ToList();
					model.Position = ((model.Position <= 0) ? 1 : model.Position);
					int num = model.Position + 1;
					foreach (Guid item in list)
					{
						dbConnection.Execute("\r\n                            update Template_Documents set Position = @p1\r\n                            where Id = @p0", new
						{
							p0 = item,
							p1 = num
						}, null, null, null);
						num++;
					}
				}
				dbConnection.Insert(new TemplateDocumentEntity
				{
					FileId = fileId,
					Id = Guid.NewGuid(),
					IsShow = model.Show,
					CreatedBy = user.Id,
					Title = model.Title,
					IsPdf = model.IsPdf,
					SiteId = user.SiteId,
					Position = model.Position,
					FolderId = model.FolderId,
					FileName = model.FileName,
					CreatedTime = DateTime.Now,
					FromFileType = model.FromFileType,
					Color = model.Color,
					Note = model.Note,
					IsShowBreakLine = model.IsShowBreakLine,
					IsMultiPrint = model.IsMultiPrint,
					MultiPrintAssetCode = model.MultiPrintAssetCode
				}, null, null);
				responseModel.Status = Status.Success;
				responseModel.Message = Res_Messages.UpdateSuccess;
			}
		}
		return responseModel;
	}

	public DocumentEditModel GetUpdateTemplateDocument(UserModel user, Guid documentId)
	{
		using IDbConnection connection = OpenDb();
		TemplateDocumentEntity templateDocumentEntity = connection.Get<TemplateDocumentEntity>(documentId, null, null);
		if (templateDocumentEntity != null)
		{
			return new DocumentEditModel
			{
				Id = templateDocumentEntity.Id,
				Title = templateDocumentEntity.Title,
				Show = templateDocumentEntity.IsShow,
				IsPdf = templateDocumentEntity.IsPdf,
				FileId = templateDocumentEntity.FileId,
				FileName = templateDocumentEntity.FileName,
				Position = templateDocumentEntity.Position.GetValueOrDefault(),
				FromFileType = templateDocumentEntity.FromFileType.GetValueOrDefault(),
				Color = templateDocumentEntity.Color,
				Note = templateDocumentEntity.Note,
				IsShowBreakLine = (templateDocumentEntity.IsShowBreakLine == true),
				IsMultiPrint = (templateDocumentEntity.IsMultiPrint == true),
				MultiPrintAssetCode = templateDocumentEntity.MultiPrintAssetCode
			};
		}
		return null;
	}

	public ResponseModel UpdateTemplateDocument(UserModel user, DocumentEditModel model)
	{
		ResponseModel responseModel = new ResponseModel();
		if (model.FromFileType == FileFrom.Local.GetId() && (model.FileName.Contains("/") || model.FileName.Contains("\\")))
		{
			responseModel.Status = Status.Fail;
			responseModel.Message = "Tên file không hợp lệ";
			return responseModel;
		}
		using (IDbConnection dbConnection = OpenDb())
		{
			TemplateDocumentEntity templateDocumentEntity = dbConnection.Get<TemplateDocumentEntity>(model.Id, null, null);
			if (templateDocumentEntity == null)
			{
				responseModel.Status = Status.NotFound;
				responseModel.Message = Res_ValidationMessage.NotFoundData;
			}
			else if (dbConnection.QueryFirstOrDefault<int?>("\r\n                    select 1 from  Template_Documents\r\n                    where Id <> @p0 and FolderId=@p1 and Title=@p2\r\n                    limit 1\r\n                ", new
			{
				p0 = model.Id,
				p1 = templateDocumentEntity.FolderId,
				p2 = model.Title
			}, null, null, null) == 1)
			{
				responseModel.Status = Status.Existed;
				responseModel.Message = Res_ValidationMessage.MustBeUniqueInfo;
			}
			else
			{
				if (model.HasChangedFile)
				{
					if (model.FromFileType == 0)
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
					}
					else if (!string.IsNullOrEmpty(templateDocumentEntity.FileId) && templateDocumentEntity.FromFileType.GetValueOrDefault() == 0)
					{
						_fileStore.Delete(Guid.Parse(templateDocumentEntity.FileId));
					}
				}
				List<Guid> list = dbConnection.Query<Guid>("\r\n                        select tbl.Id \r\n                        from Template_Documents tbl\r\n                        where tbl.FolderId = @p0 and tbl.Position >= @p1\r\n                            and tbl.Id <> @p2\r\n                        order by tbl.Position asc, tbl.CreatedTime\r\n                    ", new
				{
					p0 = templateDocumentEntity.FolderId,
					p1 = model.Position,
					p2 = templateDocumentEntity.Id
				}, null, buffered: true, null, null).ToList();
				model.Position = ((model.Position <= 0) ? 1 : model.Position);
				int num = model.Position + 1;
				foreach (Guid item in list)
				{
					dbConnection.Execute("\r\n                            update Template_Documents set Position = @p1\r\n                            where Id = @p0\r\n                        ", new
					{
						p0 = item,
						p1 = num
					}, null, null, null);
					num++;
				}
				templateDocumentEntity.FileId = model.FileId;
				templateDocumentEntity.Title = model.Title;
				templateDocumentEntity.IsShow = model.Show;
				templateDocumentEntity.IsPdf = model.IsPdf;
				templateDocumentEntity.Position = model.Position;
				templateDocumentEntity.FileName = model.FileName;
				templateDocumentEntity.UpdatedTime = DateTime.Now;
				templateDocumentEntity.FromFileType = model.FromFileType;
				templateDocumentEntity.Color = model.Color;
				templateDocumentEntity.Note = model.Note;
				templateDocumentEntity.IsShowBreakLine = model.IsShowBreakLine;
				templateDocumentEntity.IsMultiPrint = model.IsMultiPrint;
				templateDocumentEntity.MultiPrintAssetCode = model.MultiPrintAssetCode;
				dbConnection.Update(templateDocumentEntity, null, null);
				responseModel.Status = Status.Success;
				responseModel.Message = Res_Messages.UpdateSuccess;
			}
		}
		return responseModel;
	}

	public ResponseModel RenameTemplateDocument(UserModel user, DocumentEditModel model)
	{
		ResponseModel responseModel = new ResponseModel();
		using (IDbConnection dbConnection = OpenDb())
		{
			TemplateDocumentEntity templateDocumentEntity = dbConnection.Get<TemplateDocumentEntity>(model.Id, null, null);
			if (templateDocumentEntity == null)
			{
				responseModel.Status = Status.NotFound;
				responseModel.Message = Res_ValidationMessage.NotFoundData;
			}
			else if (dbConnection.QueryFirstOrDefault<int?>("\r\n                    select 1 from  Template_Documents\r\n                    where Id <> @p0 and FolderId=@p1 and Title=@p2\r\n                    limit 1\r\n                ", new
			{
				p0 = model.Id,
				p1 = templateDocumentEntity.FolderId,
				p2 = model.Title
			}, null, null, null) == 1)
			{
				responseModel.Status = Status.Existed;
				responseModel.Message = Res_ValidationMessage.MustBeUniqueInfo;
			}
			else
			{
				string fileExtention = FileHelper.GetFileExtention(templateDocumentEntity.FileName);
				if (FileHelper.GetFileExtention(model.FileName).ToLower() != fileExtention.ToLower())
				{
					model.FileName += fileExtention;
				}
				if (!FileHelper.IsValidFilename(model.FileName))
				{
					responseModel.Status = Status.Fail;
					responseModel.Message = "Tên file không thể chứa các kí tự đặc biệt";
					return responseModel;
				}
				templateDocumentEntity.FileName = model.FileName;
				templateDocumentEntity.UpdatedTime = DateTime.Now;
				dbConnection.Update(templateDocumentEntity, null, null);
				responseModel.Status = Status.Success;
				responseModel.Message = Res_Messages.UpdateSuccess;
			}
		}
		return responseModel;
	}

	public ResponseModel DeleteTemplateDocument(UserModel user, Guid id)
	{
		ResponseModel responseModel = new ResponseModel();
		using (IDbConnection connection = OpenDb())
		{
			TemplateDocumentEntity templateDocumentEntity = connection.Get<TemplateDocumentEntity>(id, null, null);
			if (templateDocumentEntity != null)
			{
				if (!string.IsNullOrEmpty(templateDocumentEntity.FileId) && templateDocumentEntity.FromFileType.GetValueOrDefault() == 0)
				{
					_fileStore.Delete(Guid.Parse(templateDocumentEntity.FileId));
				}
				connection.Delete(templateDocumentEntity, null, null);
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

	public ResponseModel CopyDocumentToFolder(UserModel user, Guid forFolderId, List<Guid> documentIds, int nextPosition)
	{
		ResponseModel responseModel = new ResponseModel();
		using (IDbConnection dbConnection = OpenDb())
		{
			if (dbConnection.Query<int?>("\r\n                select 1 from Template_Documents td\r\n                where td.id in @ids and td.Title in (\r\n\t\t\t\t\tselect td2.Title from Template_Documents td2\r\n\t\t\t\t\twhere td2.FolderId = @p0\r\n\t\t\t\t)\r\n            ", new
			{
				p0 = forFolderId,
				ids = documentIds
			}, null, buffered: true, null, null).ToList().Count == 0)
			{
				foreach (TemplateDocumentEntity item in (from q in dbConnection.Query<TemplateDocumentEntity>("\r\n                    select td.*\r\n                    from Template_Documents td\r\n                    where td.Id in @ids\r\n                ", new
					{
						ids = documentIds
					}, null, buffered: true, null, null).ToList()
					orderby q.Position.GetValueOrDefault()
					select q).ToList())
				{
					item.Id = Guid.NewGuid();
					item.Position = nextPosition;
					item.CreatedBy = user.Id;
					item.CreatedTime = DateTime.Now;
					item.FolderId = forFolderId;
					item.UpdatedTime = null;
					if (!string.IsNullOrEmpty(item.FileId) && item.FromFileType.GetValueOrDefault() == 0)
					{
						Guid newFileId = Guid.NewGuid();
						_fileStore.CopyTo(Guid.Parse(item.FileId), newFileId);
						item.FileId = newFileId.ToString();
					}
					nextPosition++;
					dbConnection.Insert(item, null, null);
				}
				responseModel.Status = Status.Success;
				responseModel.Message = Res_Messages.UpdateSuccess;
			}
			else
			{
				responseModel.Status = Status.Fail;
				responseModel.Message = Res_ValidationMessage.MustBeUniqueInfo;
			}
		}
		return responseModel;
	}

	public List<AssetCategoryListItemModel> GetAssetCategoryFromFolderId(UserModel user, Guid folderTemplateId)
	{
		using IDbConnection cnn = OpenDb();
		return cnn.Query<AssetCategoryListItemModel>("\r\n                    select tac.Id, tac.Title, tac.Code, tac.Position\r\n                    from Template_AssetCategories tac\r\n                    where tac.SiteId = @p1 and tac.id in (\r\n\t                    select c.Id \r\n                        from Template_AssetAttributes a inner join Template_AssetCategories c on a.CategoryId = c.Id\r\n\t                        inner join Template_Assets ta on ta.folderid = a.FolderId and ta.categoryid = a.CategoryId\r\n                        where ta.IsShow = 1 and a.IsShow = 1 and a.FolderId = @p0 and a.SiteId = @p1\r\n\t                    group by c.Id\r\n                    )\r\n                    order by tac.Position asc, tac.CreatedTime asc\r\n                ", new
		{
			p0 = folderTemplateId,
			p1 = user.SiteId
		}, null, buffered: true, null, null).ToList();
	}
}
