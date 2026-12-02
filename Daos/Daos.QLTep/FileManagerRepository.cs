using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Threading;
using Dapper;
using Dapper.Contrib.Extensions;
using Models.Entities;
using Models.Enums;
using Models.Interfaces.FileManager;
using Models.Interfaces.Server;
using Models.Models.Core;
using Models.Models.FileManager;
using Models.ResourceFiles.Messages;

namespace Daos.QLTep;

public class FileManagerRepository : BaseRepository, IFileManagerRepository
{
	private IFileStore _fileStore;

	public FileManagerRepository(IFileStore fileStore, IConnection connection)
		: base(connection)
	{
		_fileStore = fileStore;
	}

	public byte[] Download(UserModel user, Guid fileId)
	{
		return _fileStore.GetFile(fileId);
	}

	public List<FolderModel> GetFolders(UserModel user)
	{
		List<FolderModel> list = new List<FolderModel>();
		using IDbConnection cnn = OpenDb();
		List<File_FolderEntity> list2 = cnn.Query<File_FolderEntity>("\r\n            select * from File_Folders where SiteId = @p0\r\n            Order By UPPER(Title)\r\n            ", new
		{
			p0 = user.SiteId
		}, null, buffered: true, null, null).ToList();
		foreach (File_FolderEntity folder in list2)
		{
			FolderModel folderModel = new FolderModel
			{
				Id = folder.Id,
				Title = folder.Title
			};
			IOrderedEnumerable<File_FolderEntity> orderedEnumerable = from m in list2
				where m.ParentId == folder.Id
				orderby m.Position
				select m;
			if (orderedEnumerable != null)
			{
				folderModel.Folders = new List<FolderModel>(orderedEnumerable.Select((File_FolderEntity m) => new FolderModel
				{
					Id = m.Id,
					Title = m.Title
				}));
			}
			list.Add(folderModel);
		}
		return list;
	}

	public FileCollectionInfoModel GetFileByFolderId(UserModel user, Guid folderId)
	{
		FileCollectionInfoModel fileCollectionInfoModel = new FileCollectionInfoModel
		{
			Id = folderId,
			Files = new List<FileInfoModel>()
		};
		using IDbConnection cnn = OpenDb();
		string sql = "select * from File_Files where FolderId = @p0 Order By Title";
		if (folderId == Guid.Empty)
		{
			sql = "select * from File_Files Order By Title";
		}
		List<File_FileEntity> source = cnn.Query<File_FileEntity>(sql, new
		{
			p0 = folderId
		}, null, buffered: true, null, null).ToList();
		fileCollectionInfoModel.Files = source.Select((File_FileEntity m) => new FileInfoModel
		{
			Id = m.Id,
			Title = m.Title,
			FileId = m.FileId,
			Modified = (m.UpdatedTime ?? m.CreatedTime)
		}).ToList();
		return fileCollectionInfoModel;
	}

	public FileCollectionInfoModel SearchFiles(UserModel user, Guid? folderId, string fileName)
	{
		FileCollectionInfoModel fileCollectionInfoModel = new FileCollectionInfoModel
		{
			Id = folderId,
			Files = new List<FileInfoModel>()
		};
		string text = string.Empty;
		string text2 = string.Empty;
		string text3 = string.Empty;
		string text4 = string.Empty;
		if (!string.IsNullOrEmpty(fileName))
		{
			TextInfo textInfo = Thread.CurrentThread.CurrentCulture.TextInfo;
			text3 = "%" + fileName + "%";
			text = "%" + fileName.ToUpper() + "%";
			text2 = "%" + fileName.ToLower() + "%";
			text4 = "%" + textInfo.ToTitleCase(fileName) + "%";
		}
		using (IDbConnection cnn = OpenDb())
		{
			if (folderId.HasValue && folderId.Value != Guid.Empty)
			{
				List<File_FileEntity> source = cnn.Query<File_FileEntity>("\r\n                    select * from File_Files \r\n                    where FolderId = @p0 \r\n                    and (Title like @p1 or Title like @p2 or Title like @p3 or Title like @p4)\r\n                    Order By Title\r\n                ", new
				{
					p0 = folderId,
					p1 = text3,
					p2 = text,
					p3 = text2,
					p4 = text4
				}, null, buffered: true, null, null).ToList();
				fileCollectionInfoModel.Files = source.Select((File_FileEntity m) => new FileInfoModel
				{
					Id = m.Id,
					Title = m.Title,
					FileId = m.FileId,
					Modified = (m.UpdatedTime ?? m.CreatedTime)
				}).ToList();
			}
			else
			{
				List<File_FileEntity> source2 = cnn.Query<File_FileEntity>("\r\n                select * from File_Files \r\n                where Title like @p0 or Title like @p1 or Title like @p2 or Title like @p3\r\n                ", new
				{
					p0 = text3,
					p1 = text,
					p2 = text2,
					p3 = text4
				}, null, buffered: true, null, null).ToList();
				fileCollectionInfoModel.Files = source2.Select((File_FileEntity m) => new FileInfoModel
				{
					Id = m.Id,
					Title = m.Title,
					FileId = m.FileId,
					Modified = (m.UpdatedTime ?? m.CreatedTime)
				}).ToList();
			}
		}
		return fileCollectionInfoModel;
	}

	public int Delete(UserModel user, List<Guid> ids, out string[] errors)
	{
		List<string> list = new List<string>();
		using IDbConnection cnn = OpenDb();
		List<string> list2 = cnn.Query<string>("\r\n                select f.FileId\r\n                from File_Files f\r\n                where f.SiteId = @p0 and f.Id in @ids\r\n                ", new
		{
			p0 = user.SiteId,
			ids = ids
		}, null, buffered: true, null, null).ToList();
		List<TemplateDocumentEntity> list3 = cnn.Query<TemplateDocumentEntity>("SELECT * FROM \r\n                                            Template_Documents td \r\n                                            WHERE td.FromFileType = 1 \r\n                                            AND td.FileId IN @p0", new
		{
			p0 = list2
		}, null, buffered: true, null, null).ToList();
		if (list3 != null && list3.Count > 0)
		{
			foreach (Guid folderId in list3.Select((TemplateDocumentEntity q) => q.FolderId).ToList())
			{
				List<Guid> p = (from q in list3
					where q.FolderId == folderId
					select q.Id).ToList();
				cnn.Execute("DELETE FROM Template_Documents WHERE FromFileType = 1 AND Id IN @p0", new
				{
					p0 = p
				}, null, null, null);
				List<TemplateDocumentEntity> list4 = cnn.Query<TemplateDocumentEntity>("SELECT * FROM \r\n                                            Template_Documents td \r\n                                            WHERE td.FolderId = @p0  \r\n                                            ORDER BY td.\"Position\" ASC, CreatedTime DESC ", new
				{
					p0 = folderId
				}, null, buffered: true, null, null).ToList();
				int num = 1;
				foreach (TemplateDocumentEntity item in list4)
				{
					cnn.Execute("\r\n                            UPDATE Template_Documents SET \"Position\" = @p0\r\n                            WHERE Id = @p1\r\n                            ", new
					{
						p0 = num,
						p1 = item.Id
					}, null, null, null);
					num++;
				}
			}
		}
		foreach (string item2 in list2)
		{
			if (Guid.TryParse(item2, out var result))
			{
				_fileStore.Delete(result);
			}
		}
		int result2 = cnn.Execute("\r\n                DELETE FROM File_Files\r\n                WHERE SiteId = @p0 AND Id IN @ids\r\n                ", new
		{
			p0 = user.SiteId,
			ids = ids
		}, null, null, null);
		errors = list.ToArray();
		return result2;
	}

	public ResponseModel<Guid> Upload(UserModel user, Guid folderId, string name, byte[] fileData)
	{
		string error = string.Empty;
		ResponseModel<Guid> responseModel = new ResponseModel<Guid>();
		Guid? guid = _fileStore.Save(fileData, out error);
		if (guid.HasValue)
		{
			IDbConnection db = OpenDb();
			try
			{
				name = GetNameIfExists(name, (string nameCheck) => db.QueryFirstOrDefault<int?>("\r\n                        select 1 from File_Files \r\n                        where SiteId = @p0 and FolderId = @p1 and Title = @p2\r\n                        limit 1\r\n                    ", new
				{
					p0 = user.SiteId,
					p1 = folderId,
					p2 = nameCheck
				}, null, null, null) != 1);
				responseModel.Data = Guid.NewGuid();
				db.Insert(new File_FileEntity
				{
					Title = name,
					Id = responseModel.Data,
					CreatedBy = user.Id,
					FolderId = folderId,
					SiteId = user.SiteId,
					CreatedTime = DateTime.Now,
					FileId = guid.Value.ToString()
				}, null, null);
				responseModel.Status = Status.Success;
			}
			finally
			{
				if (db != null)
				{
					db.Dispose();
				}
			}
		}
		else
		{
			responseModel.Message = error;
			responseModel.Status = Status.Fail;
		}
		return responseModel;
	}

	public ResponseModel Replace(UserModel user, Guid fileId, string fileName, byte[] fileData)
	{
		ResponseModel responseModel = new ResponseModel();
		using (IDbConnection cnn = OpenDb())
		{
			File_FileEntity file_FileEntity = cnn.Query<File_FileEntity>("\r\n               SELECT * FROM File_Files WHERE Id = @p0\r\n                ", new
			{
				p0 = fileId
			}, null, buffered: true, null, null).FirstOrDefault();
			if (file_FileEntity == null)
			{
				responseModel.Status = Status.NotFound;
				responseModel.Message = "Không tìm thấy thông tin file";
			}
			else if (_fileStore.Replace(Guid.Parse(file_FileEntity.FileId), fileData))
			{
				FileInfoModel fileInfo = new FileInfoModel
				{
					Id = file_FileEntity.Id,
					FileId = file_FileEntity.FileId,
					Title = fileName,
					Modified = DateTime.Now
				};
				ResponseModel<string> responseModel2 = ChangeFileName(fileInfo);
				responseModel.Status = responseModel2.Status;
				responseModel.Message = responseModel2.Message;
			}
			else
			{
				responseModel.Status = Status.Fail;
				responseModel.Message = "Thay thế file thất bại";
			}
		}
		return responseModel;
	}

	private string GetNameIfExists(string name, Func<string, bool> CheckIsNewName)
	{
		int i = 0;
		string extension = Path.GetExtension(name);
		string fileNameWithoutExtension = Path.GetFileNameWithoutExtension(name);
		for (; i < 100; i++)
		{
			string text = ((i == 0) ? name : $"{fileNameWithoutExtension}({i}){extension}");
			if (CheckIsNewName(text))
			{
				return text;
			}
		}
		return $"{fileNameWithoutExtension}{i})_{DateTime.Now.ToFileTime()}{extension}";
	}

	public ResponseModel AddFolder(UserModel user, AddFolderModel model)
	{
		ResponseModel responseModel = new ResponseModel
		{
			Data = default(Guid)
		};
		Guid guid = Guid.NewGuid();
		using IDbConnection dbConnection = OpenDb();
		if (dbConnection.Query<string>("SELECT Title FROM File_Folders WHERE Title = @p0", new
		{
			p0 = model.Title
		}, null, buffered: true, null, null).FirstOrDefault() != null)
		{
			responseModel.Status = Status.Existed;
			responseModel.Message = "Thư mục đã tồn tại!";
		}
		else
		{
			File_FolderEntity entityToInsert = new File_FolderEntity
			{
				Id = guid,
				Title = model.Title,
				CreatedTime = DateTime.Now,
				CreatedBy = user.Id
			};
			dbConnection.Insert(entityToInsert, null, null);
			responseModel.Status = Status.Success;
			responseModel.Message = Res_Messages.UpdateSuccess;
			responseModel.Data = guid;
		}
		return responseModel;
	}

	public ResponseModel DeleteFolder(UserModel user, Guid id)
	{
		ResponseModel responseModel = new ResponseModel();
		using (IDbConnection cnn = OpenDb())
		{
			cnn.Execute(" Delete from File_Files where FolderId=@p0", new
			{
				p0 = id
			}, null, null, null);
			int num = cnn.Execute(" Delete from File_Folders where Id=@p0", new
			{
				p0 = id
			}, null, null, null);
			_fileStore.Delete(id);
			if (num > 0)
			{
				responseModel.Status = Status.Success;
				responseModel.Message = Res_Messages.DeleteSuccess;
			}
			else
			{
				responseModel.Status = Status.Fail;
				responseModel.Message = Res_Warning.SystemError;
			}
		}
		return responseModel;
	}

	public UpdateFolderModel GetUpdateModel(UserModel user, Guid id)
	{
		UpdateFolderModel result = null;
		using (IDbConnection connection = OpenDb())
		{
			File_FolderEntity file_FolderEntity = connection.Get<File_FolderEntity>(id, null, null);
			if (file_FolderEntity != null)
			{
				result = new UpdateFolderModel
				{
					Id = file_FolderEntity.Id,
					Title = file_FolderEntity.Title
				};
			}
		}
		return result;
	}

	public ResponseModel UpdateFolder(UserModel user, UpdateFolderModel model)
	{
		ResponseModel responseModel = new ResponseModel();
		using (IDbConnection dbConnection = OpenDb())
		{
			if (dbConnection.QueryFirstOrDefault<int?>("\r\n                select 1 from File_Folders \r\n                where SiteId = @p0 and Id <> @p1 and Title = @p2\r\n                limit 1 ", new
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
				File_FolderEntity file_FolderEntity = dbConnection.Get<File_FolderEntity>(model.Id, null, null);
				if (file_FolderEntity == null)
				{
					responseModel.Status = Status.NotFound;
					responseModel.Message = Res_ValidationMessage.NotFoundData;
				}
				else
				{
					file_FolderEntity.Title = model.Title;
					dbConnection.Update(file_FolderEntity, null, null);
					dbConnection.Execute("UPDATE Template_Documents SET [FileName] = @p0 WHERE FileId = @p1 AND FromFileType = 2", new
					{
						p0 = file_FolderEntity.Title,
						p1 = file_FolderEntity.Id.ToString()
					}, null, null, null);
					responseModel.Status = Status.Success;
					responseModel.Message = Res_Messages.UpdateSuccess;
				}
			}
		}
		return responseModel;
	}

	public ResponseModel UpdateDocumentFile(FileDocumentEdit model)
	{
		ResponseModel responseModel = new ResponseModel();
		if (model.FileData != null && model.FileData.Length != 0)
		{
			using IDbConnection dbConnection = OpenDb();
			bool flag = false;
			if (model.IsTemplateDocument)
			{
				TemplateDocumentEntity templateDocumentEntity = dbConnection.Get<TemplateDocumentEntity>(model.Id, null, null);
				if (templateDocumentEntity != null)
				{
					flag = true;
					templateDocumentEntity.UpdatedTime = DateTime.Now;
					dbConnection.Update(templateDocumentEntity, null, null);
					if (templateDocumentEntity.FromFileType == 1)
					{
						dbConnection.Execute("UPDATE File_Files SET UpdatedTime = @p0 WHERE FileId = @p1", new DataParam(DateTime.Now, templateDocumentEntity.FileId), null, null, null);
					}
				}
			}
			else
			{
				File_FileEntity file_FileEntity = dbConnection.Get<File_FileEntity>(model.Id, null, null);
				if (file_FileEntity != null)
				{
					flag = true;
					file_FileEntity.UpdatedTime = DateTime.Now;
					dbConnection.Update(file_FileEntity, null, null);
				}
			}
			if (flag)
			{
				if (!_fileStore.Save(model.FileData, Guid.Parse(model.FileId)))
				{
					responseModel.Status = Status.Fail;
				}
				else
				{
					responseModel.Status = Status.Success;
				}
			}
			else
			{
				responseModel.Status = Status.NotFound;
			}
		}
		else
		{
			responseModel.Status = Status.Fail;
		}
		return responseModel;
	}

	public List<string> GetFileIdInUse(UserModel user)
	{
		using IDbConnection cnn = OpenDb();
		List<string> collection = cnn.Query<string>("\r\n                select d.FileId from Template_Documents as d inner join Template_Folders as f on d.FolderId = f.Id\r\n                      inner join Template_Categories as c on f.CategoryId = c.Id\r\n                ", new
		{
			p0 = user.SiteId
		}, null, buffered: true, null, null).ToList();
		List<string> collection2 = cnn.Query<string>("\r\n                select distinct(FileId) from File_Files where SiteId = @p0\r\n                ", new
		{
			p0 = user.SiteId
		}, null, buffered: true, null, null).ToList();
		List<string> collection3 = cnn.Query<string>("\r\n                select distinct(FileId) from Import_Excel_Templates where SiteId = @p0\r\n                ", new
		{
			p0 = user.SiteId
		}, null, buffered: true, null, null).ToList();
		List<string> collection4 = cnn.Query<string>("\r\n                 select distinct(FileId) from Utility_Letters\r\n                ", null, null, buffered: true, null, null).ToList();
		List<string> collection5 = cnn.Query<string>("\r\n                SELECT distinct(FileId) FROM Template_Documents td WHERE td.FolderId = X'00000000000000000000000000000000'\r\n                ", null, null, buffered: true, null, null).ToList();
		List<string> list = new List<string>();
		list.AddRange(collection);
		list.AddRange(collection2);
		list.AddRange(collection3);
		list.AddRange(collection4);
		list.AddRange(collection5);
		return list.Distinct().ToList();
	}

	public List<FileButtonInUseViewModel> GetButtonInUses(UserModel user, string fileId, int fromFileType)
	{
		using IDbConnection cnn = OpenDb();
		List<FileButtonInUseViewModel> result = null;
		switch (fromFileType)
		{
		case 1:
			result = cnn.Query<FileButtonInUseViewModel>("\r\n                   SELECT  \r\n                    TM.Title AS ModuleName, \r\n                    TG.Title AS GroupName,\r\n                    TD.title AS ButtonName,\r\n                    TF.title AS FolderName \r\n                    FROM Template_Documents TD\r\n                    INNER Join File_Files F ON TD.FileId=F.FileId\r\n                    INNER Join Template_Folders TF ON TD.FolderId=TF.id\r\n                    INNER JOIN Template_Categories TG ON TF.CategoryId = TG.ID\r\n                    INNER JOIN Template_Groups TM ON TG.GroupId = TM.ID\r\n                    WHERE TD.FileId = @p0 AND TD.FromFileType = @p1\r\n                    ORDER BY TD.CreatedTime DESC\r\n                     ", new
			{
				p0 = fileId,
				p1 = fromFileType
			}, null, buffered: true, null, null).ToList();
			break;
		case 2:
			result = cnn.Query<FileButtonInUseViewModel>("\r\n                   SELECT  \r\n                    TM.Title AS ModuleName, \r\n                    TG.Title AS GroupName,\r\n                    TD.title AS ButtonName,\r\n                    TF.title AS FolderName \r\n                    FROM Template_Documents TD\r\n                    INNER Join Template_Folders TF ON TD.FolderId=TF.id\r\n                    INNER JOIN Template_Categories TG ON TF.CategoryId = TG.ID\r\n                    INNER JOIN Template_Groups TM ON TG.GroupId = TM.ID\r\n                    WHERE TD.FileId = @p0 AND TD.FromFileType = @p1\r\n                    ORDER BY TD.CreatedTime DESC\r\n                     ", new
			{
				p0 = fileId,
				p1 = fromFileType
			}, null, buffered: true, null, null).ToList();
			break;
		}
		return result;
	}

	public List<FileTemplateListViewModel> GetTemplateList(UserModel user, TemplateFilterDto filter)
	{
		using IDbConnection cnn = OpenDb();
		string p = ((!string.IsNullOrEmpty(filter.Keyword)) ? ("%" + filter.Keyword + "%") : null);
		return cnn.Query<FileTemplateListViewModel>("\r\n                SELECT td.Id \r\n                    ,td.Title as ButtonName\r\n                    ,tg.Title as ModuleName\r\n\t                ,td.FileName as TemplateName\r\n                    ,td.FileId as FileId\r\n\t                ,tf.Title as FolderName\r\n\t                ,tc.Title as GroupName\r\n                    ,td.CreatedTime\r\n\t                ,td.Position\r\n                    ,td.FromFileType\r\n                FROM Template_Documents td\r\n                INNER JOIN Template_Folders tf on td.FolderId = tf.Id\r\n                INNER JOIN Template_Categories tc on tf.CategoryId = tc.Id\r\n                INNER JOIN Template_Groups tg on tc.GroupId = tg.Id\r\n                WHERE td.SiteId = @p0\r\n                    AND (@p1 IS NULL OR td.Title like @p1 OR td.FileName LIKE @p1)\r\n                GROUP BY td.id, td.Position, td.CreatedTime\r\n                ORDER BY td.Position ASC, td.CreatedTime ASC\r\n                LIMIT 100\r\n            ", new
		{
			p0 = user.SiteId,
			p1 = p
		}, null, buffered: true, null, null).ToList();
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
				Note = templateDocumentEntity.Note
			};
		}
		return null;
	}

	public ResponseModel UpdateTemplateDocument(UserModel user, DocumentEditModel model)
	{
		ResponseModel responseModel = new ResponseModel();
		using IDbConnection dbConnection = OpenDb();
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
				else if (!string.IsNullOrEmpty(templateDocumentEntity.FileId) && templateDocumentEntity.FromFileType == 0)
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
			dbConnection.Update(templateDocumentEntity, null, null);
			responseModel.Status = Status.Success;
			responseModel.Message = Res_Messages.UpdateSuccess;
		}
		return responseModel;
	}

	public List<FileInfoModel> CheckingFile(List<FileInfoModel> checkingFiles, int fileTotal)
	{
		using IDbConnection cnn = OpenDb();
		List<FileInfoModel> list = new List<FileInfoModel>();
		List<FileInfoModel> list2 = new List<FileInfoModel>();
		int num = 0;
		foreach (FileInfoModel checkingFile in checkingFiles)
		{
			num++;
			list.Add(new FileInfoModel
			{
				FileId = checkingFile.FileId,
				Modified = checkingFile.Modified
			});
			if (num % fileTotal != 0 && num != checkingFiles.Count)
			{
				continue;
			}
			IEnumerable<string> ids = list.Select((FileInfoModel m) => m.FileId);
			List<string> list3 = cnn.Query<string>("\r\n                        SELECT FileId \r\n                        FROM (\r\n                        SELECT d.FileId FROM Template_Documents AS d \r\n                        INNER JOIN Template_Folders AS f ON d.FolderId = f.Id\r\n                        INNER JOIN Template_Categories AS c ON f.CategoryId = c.Id\r\n                        INNER JOIN Template_Groups g ON c.GroupId = g.Id \r\n                        GROUP BY d.FileId\r\n                        ) AS temp\r\n                        WHERE FileId IN @ids\r\n                        UNION\r\n                        SELECT FileId FROM File_Files\r\n                        WHERE FileId IN @ids\r\n                    ", new { ids }, null, buffered: true, null, null).ToList();
			List<string> collection = cnn.Query<string>("\r\n                          SELECT D.FileId FROM Template_Documents d WHERE FolderId = @p0\r\n                    ", new
			{
				p0 = Guid.Empty
			}, null, buffered: true, null, null).ToList();
			list3.AddRange(collection);
			List<string> collection2 = cnn.Query<string>("select FileId from Utility_Letters", null, null, buffered: true, null, null).ToList();
			list3.AddRange(collection2);
			foreach (FileInfoModel t in list)
			{
				if (!list3.Any((string m) => m == t.FileId))
				{
					list2.Add(new FileInfoModel
					{
						FileId = t.FileId,
						Modified = t.Modified
					});
				}
			}
			list.Clear();
		}
		return list2;
	}

	public List<FolderModel> SearchFolder(UserModel user, string folderName)
	{
		List<FolderModel> list = new List<FolderModel>();
		using IDbConnection cnn = OpenDb();
		List<File_FolderEntity> list2 = (from m in cnn.Query<File_FolderEntity>("SELECT Id, SiteId, Title, ParentId, Position, CreatedTime, UpdatedTime, CreatedBy FROM File_Folders", null, null, buffered: true, null, null)
			where m.Title.Contains(folderName)
			orderby m.Position
			select m).ToList();
		foreach (File_FolderEntity folder in list2)
		{
			FolderModel folderModel = new FolderModel
			{
				Id = folder.Id,
				Title = folder.Title
			};
			IOrderedEnumerable<File_FolderEntity> orderedEnumerable = from m in list2
				where m.ParentId == folder.Id
				orderby m.Position
				select m;
			if (orderedEnumerable != null)
			{
				folderModel.Folders = new List<FolderModel>(orderedEnumerable.Select((File_FolderEntity m) => new FolderModel
				{
					Id = m.Id,
					Title = m.Title
				}));
			}
			list.Add(folderModel);
		}
		return list;
	}

	public ResponseModel<string> ChangeFileName(FileInfoModel fileInfo)
	{
		if (string.IsNullOrEmpty(fileInfo.Title.Trim()))
		{
			return new ResponseModel<string>
			{
				Status = Status.Fail,
				Message = "Tên file không được bỏ trống"
			};
		}
		if (fileInfo.Title.IndexOfAny(Path.GetInvalidFileNameChars()) >= 0)
		{
			return new ResponseModel<string>
			{
				Status = Status.Fail,
				Message = "Tên file chứa ký tự không hợp lệ"
			};
		}
		using IDbConnection dbConnection = OpenDb();
		File_FileEntity file_FileEntity = dbConnection.Query<File_FileEntity>("SELECT * FROM File_Files WHERE Id = @p0 LIMIT 1", new
		{
			p0 = fileInfo.Id
		}, null, buffered: true, null, null).FirstOrDefault();
		if (file_FileEntity != null)
		{
			string extension = Path.GetExtension(file_FileEntity.Title);
			file_FileEntity.Title = fileInfo.Title;
			file_FileEntity.UpdatedTime = DateTime.Now;
			if (Path.GetExtension(fileInfo.Title).ToLower() != extension.ToLower())
			{
				file_FileEntity.Title = fileInfo.Title + extension;
			}
			dbConnection.Update(file_FileEntity, null, null);
			dbConnection.Execute("UPDATE Template_Documents SET [FileName] = @p0 WHERE FileId = @p1 AND FromFileType = 1", new
			{
				p0 = file_FileEntity.Title,
				p1 = file_FileEntity.FileId
			}, null, null, null);
			return new ResponseModel<string>
			{
				Status = Status.Success,
				Data = file_FileEntity.Title
			};
		}
		return new ResponseModel<string>
		{
			Status = Status.NotFound,
			Message = "Không tìm thấy file"
		};
	}

	public ResponseModel<Guid> ChangeFileFolder(ChangeFileFolderModel changeModel)
	{
		using IDbConnection dbConnection = OpenDb();
		File_FileEntity file_FileEntity = dbConnection.Query<File_FileEntity>("SELECT * FROM File_Files WHERE Id = @p0 AND FolderId = @p1 LIMIT 1", new
		{
			p0 = changeModel.FileId,
			p1 = changeModel.OldFolderId
		}, null, buffered: true, null, null).FirstOrDefault();
		if (file_FileEntity != null)
		{
			File_FolderEntity file_FolderEntity = dbConnection.Query<File_FolderEntity>("SELECT * FROM File_Folders WHERE Id = @p0 LIMIT 1", new
			{
				p0 = changeModel.NewFolderId
			}, null, buffered: true, null, null).FirstOrDefault();
			if (file_FolderEntity != null)
			{
				file_FileEntity.FolderId = file_FolderEntity.Id;
				file_FileEntity.UpdatedTime = DateTime.Now;
				dbConnection.Update(file_FileEntity, null, null);
				return new ResponseModel<Guid>
				{
					Status = Status.Success,
					Data = file_FolderEntity.Id
				};
			}
			return new ResponseModel<Guid>
			{
				Status = Status.NotFound,
				Message = "Không tìm thấy thư mục cần chuyển đến"
			};
		}
		return new ResponseModel<Guid>
		{
			Status = Status.NotFound,
			Message = "Không tìm thấy file"
		};
	}
}
