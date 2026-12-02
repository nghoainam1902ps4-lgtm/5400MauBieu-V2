using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;
using Dapper.Contrib.Extensions;
using Models.Entities;
using Models.Enums;
using Models.Extensions;
using Models.Interfaces.Core;
using Models.Interfaces.Server;
using Models.Interfaces.Template;
using Models.Models.Core;
using Models.Models.Template;
using Models.Models.Template.ExportModels;
using Models.Models.Template.ImportModels.EnterApp;
using Models.ResourceFiles.Messages;
using Models.ResourceFiles.Template;

namespace Daos.Template;

public class TemplateFolderRepository : BaseRepository, ITemplateFolderRepository
{
	private IFileStore _fileStore;

	public TemplateFolderRepository(IFileStore fileStore, IConnection connection)
		: base(connection)
	{
		_fileStore = fileStore;
	}

	public ResponseModel CreateFolder(UserModel user, FolderCreateModel model)
	{
		ResponseModel responseModel = new ResponseModel
		{
			Data = default(Guid)
		};
		using (IDbConnection dbConnection = OpenDb())
		{
			if (dbConnection.QueryFirstOrDefault<int?>("\r\n            select 1 from Template_Folders \r\n            where SiteId = @p0 and CategoryId = @p1 and Title = @p2\r\n            limit 1\r\n            ", new
			{
				p0 = user.SiteId,
				p1 = model.CategoryId,
				p2 = model.Title
			}, null, null, null) == 1)
			{
				responseModel.Status = Status.Existed;
				responseModel.Message = Res_ValidationMessage.MustBeUniqueInfo;
			}
			else
			{
				if (!model.SkipPosition)
				{
					List<Guid> list = dbConnection.Query<Guid>("\r\n                    select tbl.Id \r\n                    from Template_Folders tbl\r\n                    where tbl.SiteId = @p0 and tbl.CategoryId = @p1 and tbl.Position >= @p2 \r\n                    order by tbl.Position asc, tbl.CreatedTime\r\n                ", new
					{
						p0 = user.SiteId,
						p1 = model.CategoryId,
						p2 = model.Position
					}, null, buffered: true, null, null).ToList();
					model.Position = ((model.Position <= 0) ? 1 : model.Position);
					int num = model.Position + 1;
					foreach (Guid item in list)
					{
						dbConnection.Execute("\r\n                        update Template_Folders set Position = @p1\r\n                        where Id = @p0", new
						{
							p0 = item,
							p1 = num
						}, null, null, null);
						num++;
					}
				}
				Guid guid = Guid.NewGuid();
				dbConnection.Insert(new TemplateFolderEntity
				{
					Id = guid,
					CreatedBy = user.Id,
					SiteId = user.SiteId,
					Title = model.Title,
					IsShow = model.IsShow,
					Position = model.Position,
					CreatedTime = DateTime.Now,
					CategoryId = model.CategoryId,
					ImgMenu = model.ImgMenu,
					IsShowAssetButton = true,
					IsShowProjectButton = model.IsShowProjectButton,
					IsHideFolderAttributes = model.IsHideFolderAttributes,
					IsHidePersonalAttributes = model.IsHidePersonalAttributes,
					IsHideBranchAttributes = model.IsHideBranchAttributes,
					IsShowCategoryType = model.IsShowCategoryType,
					SelectedFolderId = model.SelectedFolderId,
					IsShowBreakLine = model.IsShowBreakLine
				}, null, null);
				responseModel.Data = guid;
				responseModel.Status = Status.Success;
				responseModel.Message = Res_Messages.UpdateSuccess;
			}
		}
		return responseModel;
	}

	public FolderEditModel GetUpdateFolder(UserModel user, Guid id)
	{
		using IDbConnection cnn = OpenDb();
        //TemplateFolderEntityExModel templateFolderEntityExModel = cnn.Query<TemplateFolderEntityExModel>("\r\n                Select TF.Id,TF.SiteId,TF.CategoryID,TF.Title,TF.IsShow,TF.IsShowProjectButton,TF.IsHideBranchAttributes, TF.IsShowBreakLine,\r\n                TF.IsHideFolderAttributes,TF.IsHidePersonalAttributes,TC.Groupid, TF.Position, TF.IsShowCategoryType, TF.SelectedFolderId, FF.Title SelectedFolderName\r\n                from Template_Folders TF join Template_Categories TC on TF.Categoryid = Tc.id and TF.id= @p0\r\n                left join File_Folders FF on TF.SelectedFolderId = FF.Id\r\n            ", new
        TemplateFolderEntityExModel templateFolderEntityExModel = cnn.Query<TemplateFolderEntityExModel>(@"
    SELECT 
        TF.Id,
        TF.SiteId,
        TF.CategoryID,
        TF.Title,
        TF.IsShow,
        TF.IsShowProjectButton,
        TF.IsHideBranchAttributes,
        TF.IsShowBreakLine,
        TF.IsHideFolderAttributes,
        TF.IsHidePersonalAttributes,
		TF.ImgMenu,
        TC.GroupId,
        TF.Position,
        TF.IsShowCategoryType,
        TF.SelectedFolderId,
        FF.Title AS SelectedFolderName
    FROM 
        Template_Folders TF
    JOIN 
        Template_Categories TC ON TF.CategoryId = TC.Id
    LEFT JOIN 
        File_Folders FF ON TF.SelectedFolderId = FF.Id
    WHERE 
        TF.Id = @p0
", new
        {
			p0 = id
		}, null, buffered: true, null, null).FirstOrDefault();
		if (templateFolderEntityExModel != null)
		{
			return new FolderEditModel
			{
				Id = templateFolderEntityExModel.Id,
				Categoryid = templateFolderEntityExModel.CategoryId,
				Groupid = templateFolderEntityExModel.GroupId,
				Title = templateFolderEntityExModel.Title,
				IsShow = templateFolderEntityExModel.IsShow,
				Position = templateFolderEntityExModel.Position.GetValueOrDefault(),
				IsShowProjectButton = templateFolderEntityExModel.IsShowProjectButton,
				ImgMenu = templateFolderEntityExModel.ImgMenu,
				IsHideFolderAttributes = (templateFolderEntityExModel.IsHideFolderAttributes == true),
				IsHideBranchAttributes = (templateFolderEntityExModel.IsHideBranchAttributes == true),
				IsHidePersonalAttributes = (templateFolderEntityExModel.IsHidePersonalAttributes == true),
				SelectedFolderId = templateFolderEntityExModel.SelectedFolderId,
				IsShowCategoryType = (templateFolderEntityExModel.IsShowCategoryType == true),
				SelectedFolderName = ((templateFolderEntityExModel.SelectedFolderId.GetValueOrDefault() == Guid.Empty) ? "Tất cả thư mục" : templateFolderEntityExModel.SelectedFolderName),
				IsShowBreakLine = (templateFolderEntityExModel.IsShowBreakLine == true)
			};
		}
		return null;
	}

	public ResponseModel UpdateFolder(UserModel user, FolderEditModel model)
	{
		ResponseModel responseModel = new ResponseModel();
		using (IDbConnection dbConnection = OpenDb())
		{
			TemplateFolderEntity templateFolderEntity = dbConnection.Get<TemplateFolderEntity>(model.Id, null, null);
			if (templateFolderEntity == null)
			{
				responseModel.Status = Status.NotFound;
				responseModel.Message = Res_ValidationMessage.NotFoundData;
			}
			else if (dbConnection.QueryFirstOrDefault<int?>("\r\n                    select 1 from Template_Folders \r\n                    where SiteId = @p0 and Id <> @p1 and CategoryId = @p2 and Title = @p3\r\n                    limit 1\r\n                ", new
			{
				p0 = user.SiteId,
				p1 = model.Id,
				p2 = templateFolderEntity.CategoryId,
				p3 = model.Title
			}, null, null, null) == 1)
			{
				responseModel.Status = Status.Existed;
				responseModel.Message = Res_ValidationMessage.MustBeUniqueInfo;
			}
			else
			{
				List<Guid> list = dbConnection.Query<Guid>("\r\n                        select tbl.Id \r\n                        from Template_Folders tbl\r\n                        where tbl.SiteId = @p0 and tbl.CategoryId = @p1 and tbl.Position >= @p2 \r\n                            and tbl.Id <> @p3\r\n                        order by tbl.Position asc, tbl.CreatedTime\r\n                    ", new
				{
					p0 = user.SiteId,
					p1 = templateFolderEntity.CategoryId,
					p2 = model.Position,
					p3 = templateFolderEntity.Id
				}, null, buffered: true, null, null).ToList();
				model.Position = ((model.Position <= 0) ? 1 : model.Position);
				int num = model.Position + 1;
				foreach (Guid item in list)
				{
					dbConnection.Execute("\r\n                            update Template_Folders set Position = @p1\r\n                            where Id = @p0\r\n                        ", new
					{
						p0 = item,
						p1 = num
					}, null, null, null);
					num++;
				}
				Guid guid = dbConnection.Query<Guid>("\r\n                        Select Groupid from Template_Categories where id = @p0\r\n                    ", new
				{
					p0 = model.Categoryid
				}, null, buffered: true, null, null).FirstOrDefault();
				if (model.Groupid != guid)
				{
					dbConnection.Execute("\r\n                            update Template_Categories set GroupId = @p0 where Id = @p1\r\n                        ", new
					{
						p0 = model.Groupid,
						p1 = model.Categoryid
					}, null, null, null);
				}
				templateFolderEntity.CategoryId = model.Categoryid;
				templateFolderEntity.Title = model.Title;
				templateFolderEntity.IsShow = model.IsShow;
				templateFolderEntity.Position = model.Position;
				templateFolderEntity.UpdatedTime = DateTime.Now;
				templateFolderEntity.IsShowProjectButton = model.IsShowProjectButton;
				templateFolderEntity.IsHideFolderAttributes = model.IsHideFolderAttributes;
				templateFolderEntity.IsHidePersonalAttributes = model.IsHidePersonalAttributes;
				templateFolderEntity.IsHideBranchAttributes = model.IsHideBranchAttributes;
				templateFolderEntity.IsShowCategoryType = model.IsShowCategoryType;
				templateFolderEntity.SelectedFolderId = model.SelectedFolderId;
				templateFolderEntity.IsShowBreakLine = model.IsShowBreakLine;
				templateFolderEntity.ImgMenu = model.ImgMenu;
				dbConnection.Update(templateFolderEntity, null, null);
				responseModel.Status = Status.Success;
				responseModel.Message = Res_Messages.UpdateSuccess;
			}
		}
		return responseModel;
	}

	public ResponseModel DeleteFolder(UserModel user, Guid id)
	{
		ResponseModel responseModel = new ResponseModel();
		using (IDbConnection dbConnection = OpenDb())
		{
			TemplateFolderEntity templateFolderEntity = dbConnection.QuerySingleOrDefault<TemplateFolderEntity>("\r\n                select * from Template_Folders \r\n                where Id = @p0 and SiteId = @p1\r\n                limit 1\r\n            ", new
			{
				p0 = id,
				p1 = user.SiteId
			}, null, null, null);
			if (templateFolderEntity != null)
			{
				dbConnection.Delete(templateFolderEntity, null, null);
				dbConnection.Execute("DELETE FROM Template_FolderRoles WHERE FolderId = @p0", new
				{
					p0 = id
				}, null, null, null);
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

	public List<FolderListItemModel> GetFolders(UserModel user, Guid categoryId)
	{
		new List<FolderListItemModel>();
		using IDbConnection cnn = OpenDb();
        //return cnn.Query<FolderListItemModel>("\r\n                select tf.Id, tf.IsShow as Show, tf.Title, \r\n                    tf.Position, tf.IsShowAssetButton, tf.IsShowProjectButton, tf.IsShowBreakLine, tf.IsShowCategoryType \r\n                from Template_Folders tf\r\n                where tf.SiteId = @p0 and tf.CategoryId = @p1\r\n                order by tf.Position asc, tf.CreatedTime asc\r\n                ", new
        return cnn.Query<FolderListItemModel>(@"
    SELECT 
        tf.Id,
        tf.IsShow AS Show,
        tf.Title,
        tf.Position,
        tf.IsShowAssetButton,
        tf.IsShowProjectButton,
        tf.IsShowBreakLine,
		tf.ImgMenu,
        tf.IsShowCategoryType 
    FROM 
        Template_Folders tf
    WHERE 
        tf.SiteId = @p0 AND 
        tf.CategoryId = @p1
    ORDER BY 
        tf.Position ASC, 
        tf.CreatedTime ASC
", new
        {
			p0 = user.SiteId,
			p1 = categoryId
		}, null, buffered: true, null, null).ToList();
	}

	public string GetNewNameIfExists(UserModel user, Guid categoryId, string name)
	{
		int i = 1;
		string text = name;
		bool flag = true;
		using (IDbConnection cnn = OpenDb())
		{
			for (; i < 10 && flag; i++)
			{
				if (cnn.QueryFirstOrDefault<TemplateFolderEntity>("\r\n                    select * from Template_Folders \r\n                    where SiteId = @p0 and CategoryId = @p1 and Title = @p2\r\n                    limit 1\r\n                     ", new
				{
					p0 = user.SiteId,
					p1 = categoryId,
					p2 = text
				}, null, null, null) != null)
				{
					text = $"{name}({i})";
				}
				else
				{
					flag = false;
				}
			}
		}
		if (flag)
		{
			text = name + DateTime.Now.ToFileTime();
		}
		return text;
	}

	public ResponseModel ImportFolder(UserModel user, Guid categoryId, ImportModel model)
	{
		ResponseModel responseModel = new ResponseModel
		{
			Status = Status.Fail,
			Message = Res_Warning.SystemError
		};
		List<AttributeImportModel> attributes = model.Folder.Attributes;
		if (attributes != null && attributes.Count > 0 && model.Folder.Attributes.Exists((AttributeImportModel q) => q.AttributeName.IsNullOrWhiteSpace()))
		{
			model.Folder.Attributes.RemoveAll((AttributeImportModel q) => q.AttributeName.IsNullOrWhiteSpace());
		}
		List<AssetImportModel> assets = model.Folder.Assets;
		if (assets != null && assets.Count > 0)
		{
			foreach (AssetImportModel asset in model.Folder.Assets)
			{
				if (asset.Attributes.Exists((AssetAttributeImportModel q) => q.Name.IsNullOrWhiteSpace()))
				{
					asset.Attributes.RemoveAll((AssetAttributeImportModel q) => q.Name.IsNullOrWhiteSpace());
				}
			}
		}
		using (IDbConnection dbConnection = OpenDb())
		{
			if (dbConnection.QueryFirstOrDefault<TemplateCategoryEntity>("\r\n                select * from Template_Categories \r\n                where SiteId = @p0 and Id = @p1\r\n                limit 1\r\n            ", new
			{
				p0 = user.SiteId,
				p1 = categoryId
			}, null, null, null) != null && model.Folder != null)
			{
				if (dbConnection.QueryFirstOrDefault<TemplateFolderEntity>("\r\n                    select * from Template_Folders \r\n                    where SiteId = @p0 and Id = @p1 and Title = @p2  \r\n                    limit 1\r\n                ", new
				{
					p0 = user.SiteId,
					p1 = categoryId,
					p2 = model.Folder.Title
				}, null, null, null) == null)
				{
					Guid guid = Guid.NewGuid();
					dbConnection.Insert(new TemplateFolderEntity
					{
						Id = guid,
						CreatedBy = user.Id,
						SiteId = user.SiteId,
						CategoryId = categoryId,
						Title = model.Folder.Title,
						CreatedTime = DateTime.Now,
						IsShow = model.Folder.IsShow,
						Position = model.Folder.Position,
						IsShowAssetButton = model.Folder.IsShowAssetButton,
						IsShowProjectButton = model.Folder.IsShowProjectButton,
						IsShowBreakLine = model.Folder.IsShowBreakLine
					}, null, null);
					if (model.Folder.Attributes != null)
					{
						int num = 1;
						using IDbTransaction dbTransaction = dbConnection.BeginTransaction();
						Dictionary<AttributeImportModel, TemplateAttributeEntity> dictionary = new Dictionary<AttributeImportModel, TemplateAttributeEntity>();
						foreach (AttributeImportModel attribute in model.Folder.Attributes)
						{
							Guid attributeId = Guid.Empty;
							if (attribute.DataType != 2)
							{
								ClientAttributeEntity clientAttributeEntity = dbConnection.QueryFirstOrDefault<ClientAttributeEntity>("\r\n                                        select * from Client_Attributes \r\n                                        where SiteId = @p0 and Title = @p1\r\n                                        limit 1\r\n                                ", new
								{
									p0 = user.SiteId,
									p1 = (attribute.AttributeName ?? string.Empty)
								}, null, null, null);
								if (clientAttributeEntity == null)
								{
									clientAttributeEntity = new ClientAttributeEntity
									{
										CreatedBy = user.Id,
										Id = Guid.NewGuid(),
										SiteId = user.SiteId,
										CreatedTime = DateTime.Now,
										Title = attribute.AttributeName
									};
									dbConnection.Insert(clientAttributeEntity, dbTransaction, null);
								}
								attributeId = clientAttributeEntity.Id;
							}
							TemplateAttributeEntity templateAttributeEntity = new TemplateAttributeEntity
							{
								Id = Guid.NewGuid(),
								CreatedBy = user.Id,
								FolderId = guid,
								Position = num,
								SiteId = user.SiteId,
								Color = attribute.Color,
								IsShow = attribute.IsShow,
								CreatedTime = DateTime.Now,
								Formular = attribute.Formular,
								IsSearch = attribute.IsSearch,
								DataType = attribute.DataType,
								AttributeId = attributeId,
								FontColor = attribute.FontColor,
								AutoFormular = attribute.AutoFormular,
								IsPrimary = attribute.IsPrimary
							};
							if (templateAttributeEntity.DataType == 2)
							{
								templateAttributeEntity.AttributeId = Guid.Empty;
								templateAttributeEntity.Note = attribute.AttributeName;
							}
							else if (templateAttributeEntity.DataType != 1 && templateAttributeEntity.DataType != 3)
							{
								templateAttributeEntity.DataType = 0;
							}
							dictionary[attribute] = templateAttributeEntity;
							num++;
						}
						foreach (KeyValuePair<AttributeImportModel, TemplateAttributeEntity> item in dictionary)
						{
							if (item.Key.AttrReferenceName.IsNotNullAndWhiteSpace())
							{
								AttributeImportModel attributeImportModel = dictionary.Keys.FirstOrDefault((AttributeImportModel q) => q.AttributeName.Trim().ToLower() == item.Key.AttrReferenceName.Trim().ToLower());
								if (attributeImportModel != null)
								{
									item.Value.AttrReference = dictionary[attributeImportModel].Id;
								}
							}
						}
						dbConnection.Insert(dictionary.Values.ToList(), dbTransaction, null);
						dbTransaction.Commit();
					}
					if (model.Folder.Documents != null)
					{
						int num2 = 1;
						using IDbTransaction dbTransaction2 = dbConnection.BeginTransaction();
						foreach (DocumentImportModel document in model.Folder.Documents)
						{
							string fileId = null;
							if (document.FromFileType != 2 && document.FileData != null)
							{
								string error = string.Empty;
								Guid? guid2 = _fileStore.Save(document.FileData, out error);
								// ServerFileStore.Save trả Guid.Empty (không phải null) khi lỗi.
								if (!guid2.HasValue || guid2.Value == Guid.Empty)
								{
									// Không ghi tài liệu mẫu trỏ tới file không tồn tại; huỷ transaction tài liệu.
									throw new InvalidOperationException("Không lưu được file mẫu \"" + document.Title + "\": " + error);
								}
								fileId = guid2.ToString();
							}
							TemplateDocumentEntity templateDocumentEntity = new TemplateDocumentEntity
							{
								CreatedBy = user.Id,
								FolderId = guid,
								Id = Guid.NewGuid(),
								Position = num2,
								SiteId = user.SiteId,
								Title = document.Title,
								IsPdf = document.IsPdf,
								IsShow = document.Show,
								CreatedTime = DateTime.Now,
								Color = document.Color,
								Note = document.Note,
								FromFileType = document.FromFileType,
								IsShowBreakLine = document.IsShowBreakLine,
								FileName = document.FilePath,
								FileId = fileId,
								IsMultiPrint = document.IsMultiPrint,
								MultiPrintAssetCode = document.MultiPrintAssetCode
							};
							if (document.FromFileType == 2)
							{
								File_FolderEntity file_FolderEntity = dbConnection.Query<File_FolderEntity>("SELECT * FROM File_Folders WHERE Title = @p0", new
								{
									p0 = document.FilePath
								}, null, buffered: true, null, null).FirstOrDefault();
								if (file_FolderEntity != null)
								{
									templateDocumentEntity.FileId = file_FolderEntity.Id.ToString();
								}
								else
								{
									file_FolderEntity = new File_FolderEntity
									{
										Id = Guid.NewGuid(),
										Title = document.FilePath,
										CreatedBy = user.Id,
										CreatedTime = DateTime.Now
									};
									dbConnection.Insert(file_FolderEntity, dbTransaction2, null);
									templateDocumentEntity.FileId = file_FolderEntity.Id.ToString();
								}
							}
							if (document.FromFileType == 1)
							{
								templateDocumentEntity.FromFileType = 0;
							}
							dbConnection.Insert(templateDocumentEntity, dbTransaction2, null);
							num2++;
						}
						dbTransaction2.Commit();
					}
					if (model.AssetCategories != null)
					{
						int? num3 = dbConnection.QueryFirstOrDefault<int?>("\r\n                            select MAX(Position) from Template_AssetCategories where SiteId = @p0 \r\n                        ", new
						{
							p0 = user.SiteId
						}, null, null, null);
						using IDbTransaction dbTransaction3 = dbConnection.BeginTransaction();
						foreach (AssetCategoryImportModel assetCategory in model.AssetCategories)
						{
							if (assetCategory.Title.IsNullOrWhiteSpace())
							{
								continue;
							}
							TemplateAssetCategoryEntity templateAssetCategoryEntity = dbConnection.QueryFirstOrDefault<TemplateAssetCategoryEntity>("\r\n                                        select * from Template_AssetCategories \r\n                                        where SiteId = @p0 and Code = @p1\r\n                                        limit 1\r\n                                    ", new
							{
								p0 = user.SiteId,
								p1 = assetCategory.Code
							}, null, null, null);
							if (templateAssetCategoryEntity == null)
							{
								num3++;
								templateAssetCategoryEntity = new TemplateAssetCategoryEntity
								{
									CreatedBy = user.Id,
									Id = Guid.NewGuid(),
									Position = num3,
									SiteId = user.SiteId,
									Code = assetCategory.Code,
									CreatedTime = DateTime.Now,
									Title = assetCategory.Title
								};
								int num4 = 0;
								int num5 = 1;
								while (num5 == 1)
								{
									if (num4 > 0)
									{
										templateAssetCategoryEntity.Title = $"{assetCategory.Title}({num4})";
									}
									num5 = dbConnection.QueryFirstOrDefault<int>("\r\n                                        select 1 from Template_AssetCategories \r\n                                        where SiteId = @p0 and Title = @p1\r\n                                        limit 1\r\n                                        ", new
									{
										p0 = user.SiteId,
										p1 = templateAssetCategoryEntity.Title
									}, null, null, null);
									num4++;
								}
								dbConnection.Insert(templateAssetCategoryEntity, dbTransaction3, null);
							}
							if (model.Folder.Assets == null)
							{
								continue;
							}
							int value = 1;
							foreach (AssetImportModel item3 in model.Folder.Assets.Where((AssetImportModel m) => m.Code == assetCategory.Code))
							{
								Template_AssetEntity entityToInsert = new Template_AssetEntity
								{
									Id = Guid.NewGuid(),
									CreatedBy = user.Id,
									FolderId = guid,
									SiteId = user.SiteId,
									IsShow = item3.IsShow,
									Position = value,
									CreatedTime = DateTime.Now,
									CategoryId = templateAssetCategoryEntity.Id
								};
								dbConnection.Insert(entityToInsert, dbTransaction3, null);
								num3++;
								int num6 = 1;
								Dictionary<AssetAttributeImportModel, TemplateAssetAttributeEntity> dictionary2 = new Dictionary<AssetAttributeImportModel, TemplateAssetAttributeEntity>();
								foreach (AssetAttributeImportModel attribute2 in item3.Attributes)
								{
									Guid clientAssetAttributeId = Guid.Empty;
									if (attribute2.DataType != 2)
									{
										ClientAssetAttributeEntity clientAssetAttributeEntity = dbConnection.QueryFirstOrDefault<ClientAssetAttributeEntity>("\r\n                                                select * from Client_AssetAttributes \r\n                                                where SiteId = @p0 and AssetCategoryId =@p1 and Title = @p2\r\n                                                limit 1\r\n                                                ", new
										{
											p0 = user.SiteId,
											p1 = templateAssetCategoryEntity.Id,
											p2 = attribute2.Name
										}, null, null, null);
										if (clientAssetAttributeEntity == null)
										{
											clientAssetAttributeEntity = new ClientAssetAttributeEntity
											{
												CreatedBy = user.Id,
												Id = Guid.NewGuid(),
												SiteId = user.SiteId,
												Title = attribute2.Name,
												CreatedTime = DateTime.Now,
												AssetCategoryId = templateAssetCategoryEntity.Id
											};
											dbConnection.Insert(clientAssetAttributeEntity, dbTransaction3, null);
										}
										clientAssetAttributeId = clientAssetAttributeEntity.Id;
									}
									TemplateAssetAttributeEntity templateAssetAttributeEntity2 = (dictionary2[attribute2] = new TemplateAssetAttributeEntity
									{
										Id = Guid.NewGuid(),
										CreatedBy = user.Id,
										FolderId = guid,
										SiteId = user.SiteId,
										IsShow = attribute2.IsShow,
										CreatedTime = DateTime.Now,
										DataType = attribute2.DataType,
										Formular = attribute2.Formular,
										Position = num6,
										HasTotal = attribute2.ShowTotal,
										Extension = attribute2.TotalExt,
										CategoryId = templateAssetCategoryEntity.Id,
										ClientAssetAttributeId = clientAssetAttributeId,
										Color = (attribute2.Color.HasValue ? attribute2.Color.ToString() : null),
										FontColor = (attribute2.FontColor.HasValue ? attribute2.FontColor.ToString() : null),
										AutoFormular = attribute2.AutoFormular
									});
									if (attribute2.DataType == 2)
									{
										templateAssetAttributeEntity2.Note = attribute2.Name;
									}
									num6++;
								}
								foreach (KeyValuePair<AssetAttributeImportModel, TemplateAssetAttributeEntity> item2 in dictionary2)
								{
									if (item2.Key.AttrReferenceName.IsNotNullAndWhiteSpace())
									{
										AssetAttributeImportModel assetAttributeImportModel = dictionary2.Keys.FirstOrDefault((AssetAttributeImportModel q) => q.Name.Trim().ToLower() == item2.Key.AttrReferenceName.Trim().ToLower());
										if (assetAttributeImportModel != null)
										{
											item2.Value.AttrReference = dictionary2[assetAttributeImportModel].Id;
										}
									}
								}
								dbConnection.Insert(dictionary2.Values.ToList(), dbTransaction3, null);
							}
						}
						dbTransaction3.Commit();
					}
					responseModel.Status = Status.Success;
					responseModel.Message = Res_Messages.UpdateSuccess;
				}
				else
				{
					responseModel.Status = Status.Existed;
					responseModel.Message = TemplateRes.TemplateFolderExists;
				}
			}
		}
		return responseModel;
	}

	public TemplateProfileExportModel GetTemplateProfileExport(UserModel user, Guid folderId)
	{
		using IDbConnection dbConnection = OpenDb();
		TemplateFolderEntity templateFolderEntity = dbConnection.Get<TemplateFolderEntity>(folderId, null, null);
		List<TemplateAttributeExportModel> attributes = (from m in dbConnection.Query<TemplateAttributeExportModel>("\r\n                    SELECT  \r\n                        ca.Title\r\n                        , ta.Color\r\n                        , ta.DataType\r\n                        , ta.Formular\r\n                        , ta.IsSearch\r\n                        , ta.IsShow\r\n                        , ta.\"Position\"\r\n                        , ta.FontColor\r\n                        , ta.IsPrimary\r\n                        , ta.AutoFormular\r\n                        , ca1.Title AS AttrReferenceName\r\n                    FROM \r\n                        Template_Attributes ta \r\n                        INNER JOIN Client_Attributes ca ON ta.AttributeId = ca.Id\r\n                        LEFT JOIN Template_Attributes ta1 ON ta.AttrReference = ta1.Id AND ta.FolderId = ta1.FolderId \r\n                        LEFT JOIN Client_Attributes ca1 ON ta1.AttributeId = ca1.Id \r\n                    WHERE  \r\n                        ta.FolderId = @p0 \r\n                        AND ca.SiteId = @p1\r\n                    UNION\r\n                    SELECT \r\n                        ta.Note AS Title\r\n                        , ta.Color\r\n                        , ta.DataType\r\n                        , ta.Formular\r\n                        , ta.IsSearch\r\n                        , ta.IsShow\r\n                        , ta.\"Position\" \r\n                        , ta.FontColor\r\n                        , ta.IsPrimary\r\n                        , ta.AutoFormular\r\n                        , NULL AS AttrReferenceName\r\n                    FROM Template_Attributes ta\r\n                    WHERE  \r\n                        ta.FolderId = @p0 \r\n                        AND ta.DataType = 2 \r\n                        AND ta.SiteId = @p1\r\n                        AND ta.AttributeId = @p2\r\n            ", new
			{
				p0 = folderId,
				p1 = user.SiteId,
				p2 = Guid.Empty
			}, null, buffered: true, null, null)
			orderby m.Position
			select m).ToList();
		List<TemplateAssetBindModel> templateAssetEntity = dbConnection.Query<TemplateAssetBindModel>("\r\n                    SELECT \r\n                        ta.Color\r\n                        , tac.Title as Category\r\n                        , tac.Code \r\n                        , ta.DataType\r\n                        , ta.Formular\r\n                        , ta.HasTotal as ShowTotal\r\n                        , ta.Extension as TotalExt\r\n                        , ta.IsShow\r\n                        , ta.\"Position\" \r\n                        , ca.Title\r\n                        , ta.FontColor\r\n                        , ta.AutoFormular \r\n                        , ca1.Title AS AttrReferenceName\r\n                    FROM\r\n                        Template_AssetAttributes ta \r\n                        INNER JOIN Client_AssetAttributes ca on  ta.ClientAssetAttributeId = ca.Id\r\n                        INNER JOIN Template_AssetCategories tac on ta.CategoryId=tac.Id\r\n                        LEFT JOIN Template_AssetAttributes ta1 ON ta.AttrReference = ta1.Id AND ta.FolderId = ta1.FolderId AND ta.CategoryId = ta1.CategoryId \r\n                        LEFT JOIN Client_AssetAttributes ca1 ON  ta1.ClientAssetAttributeId = ca1.Id\r\n                    WHERE \r\n                        ca.SiteId = @p0 \r\n                        AND ta.FolderId = @p1\r\n                    UNION \r\n                    SELECT  \r\n                        ta.Color\r\n                        , tac.Title AS Category\r\n                        , tac.Code \r\n                        , ta.DataType\r\n                        , ta.Formular\r\n                        , ta.HasTotal AS ShowTotal\r\n                        , ta.Extension AS TotalExt\r\n                        , ta.IsShow\r\n                        , ta.\"Position\" \r\n                        , ta.Note AS Title\r\n                        , ta.FontColor\r\n                        , ta.AutoFormular \r\n                        , NULL AS AttrReferenceName\r\n                    FROM Template_AssetAttributes ta \r\n                    INNER JOIN Template_AssetCategories tac on ta.CategoryId=tac.Id\r\n                    WHERE\r\n                        ta.SiteId = @p0 \r\n                        AND ta.FolderId = @p1 \r\n                        AND ta.DataType = 2\r\n                       ", new
		{
			p0 = user.SiteId,
			p1 = folderId
		}, null, buffered: true, null, null).ToList();
		List<AssetCategory> assetCategories = (from m in templateAssetEntity
			group m by new { m.Category, m.Code } into m
			select new AssetCategory
			{
				Category = m.Key.Category,
				Code = m.Key.Code,
				IsShow = m.Any((TemplateAssetBindModel q) => q.IsShow),
				Attributes = (from p in templateAssetEntity
					where p.Code == m.Key.Code
					select new TemplateAssetExportModel
					{
						Title = p.Title,
						DataType = p.DataType,
						Color = p.Color,
						Formular = p.Formular,
						ShowTotal = p.ShowTotal,
						TotalExt = p.TotalExt,
						IsShow = p.IsShow,
						Position = p.Position,
						FontColor = p.FontColor,
						AutoFormular = p.AutoFormular,
						AttrReferenceName = p.AttrReferenceName
					} into p
					orderby p.Position
					select p).ToList()
			}).ToList();
		List<TemplateDocumentExportModel> list = (from m in (from m in dbConnection.Query<TemplateDocumentEntity>("\r\n                Select * from Template_Documents where FolderId=@p0\r\n                ", new
				{
					p0 = folderId
				}, null, buffered: true, null, null)
				where m.FolderId == folderId
				select m).ToList()
			select new TemplateDocumentExportModel
			{
				FileId = m.FileId,
				ButtonName = m.Title,
				FileName = m.FileName,
				IsPdf = m.IsPdf,
				IsShow = m.IsShow,
				Color = m.Color,
				Position = m.Position,
				Note = m.Note,
				IsShowBreakLine = (m.IsShowBreakLine == true),
				FromFileType = m.FromFileType.GetValueOrDefault(),
				IsMultiPrint = (m.IsMultiPrint == true),
				MultiPrintAssetCode = m.MultiPrintAssetCode
			} into m
			orderby m.Position
			select m).ToList();
		List<TemplateDocumentExportModel> list2 = list.Where((TemplateDocumentExportModel q) => q.FromFileType == 1).ToList();
		if (list2.Count > 0)
		{
			foreach (TemplateDocumentExportModel item in list2)
			{
				string folderTitle = dbConnection.Query<string>("SELECT FO.Title FROM File_Files FI\r\n                        INNER JOIN File_Folders FO ON FI.FolderId = FO.Id\r\n                        WHERE FI.FileId = @p0", new
				{
					p0 = item.FileId
				}, null, buffered: true, null, null).FirstOrDefault();
				item.FolderTitle = folderTitle;
			}
		}
		return new TemplateProfileExportModel
		{
			Title = templateFolderEntity.Title,
			IsShowAssetButton = templateFolderEntity.IsShowAssetButton,
			IsShowProjectButton = templateFolderEntity.IsShowProjectButton,
			IsShow = templateFolderEntity.IsShow,
			Position = templateFolderEntity.Position,
			Attributes = attributes,
			AssetCategories = assetCategories,
			Documents = list
		};
	}

	public ResponseModel CopyFolders(UserModel user, Guid fromCategoryId, List<Guid> folderIds, int nextPosition)
	{
		ResponseModel responseModel = new ResponseModel();
		try
		{
			using (IDbConnection dbConnection = OpenDb())
			{
				foreach (Guid folderId in folderIds)
				{
					TemplateFolderEntity templateFolderEntity = dbConnection.QueryFirstOrDefault<TemplateFolderEntity>("SELECT * FROM Template_Folders WHERE Id = @p0", new
					{
						p0 = folderId
					}, null, null, null);
					if (templateFolderEntity == null)
					{
						Guid guid = folderId;
						responseModel.Message = "Không tìm thấy Hồ sơ: " + guid.ToString();
						responseModel.Status = Status.NotFound;
						return responseModel;
					}
					TemplateFolderEntity templateFolderEntity2 = templateFolderEntity.Clone();
					templateFolderEntity2.Id = Guid.NewGuid();
					templateFolderEntity2.CategoryId = fromCategoryId;
					templateFolderEntity2.CreatedBy = user.Id;
					templateFolderEntity2.CreatedTime = DateTime.Now;
					templateFolderEntity2.UpdatedTime = null;
					templateFolderEntity2.Position = nextPosition;
					dbConnection.Insert(templateFolderEntity2, null, null);
					List<TemplateAttributeEntity> list = dbConnection.Query<TemplateAttributeEntity>("SELECT * FROM Template_Attributes WHERE FolderId = @p0", new
					{
						p0 = folderId
					}, null, buffered: true, null, null).ToList();
					Dictionary<Guid, TemplateAttributeEntity> dictionary = new Dictionary<Guid, TemplateAttributeEntity>();
					foreach (TemplateAttributeEntity item in list)
					{
						TemplateAttributeEntity templateAttributeEntity = item.Clone();
						dictionary[templateAttributeEntity.Id] = templateAttributeEntity;
						templateAttributeEntity.Id = Guid.NewGuid();
						templateAttributeEntity.FolderId = templateFolderEntity2.Id;
						templateAttributeEntity.CreatedBy = user.Id;
						templateAttributeEntity.CreatedTime = DateTime.Now;
						templateAttributeEntity.UpdatedTime = DateTime.Now;
					}
					foreach (TemplateAttributeEntity value in dictionary.Values)
					{
						if (value.AttrReference.HasValue)
						{
							if (dictionary.ContainsKey(value.AttrReference.Value))
							{
								value.AttrReference = dictionary[value.AttrReference.Value].Id;
							}
							else
							{
								value.AttrReference = null;
							}
						}
					}
					dbConnection.Insert(dictionary.Values.ToList(), null, null);
					foreach (Template_AssetEntity item2 in dbConnection.Query<Template_AssetEntity>("SELECT * FROM Template_Assets WHERE FolderId = @p0", new
					{
						p0 = templateFolderEntity.Id
					}, null, buffered: true, null, null).ToList())
					{
						Template_AssetEntity template_AssetEntity = item2.Clone();
						template_AssetEntity.Id = Guid.NewGuid();
						template_AssetEntity.FolderId = templateFolderEntity2.Id;
						template_AssetEntity.CreatedBy = user.Id;
						template_AssetEntity.CreatedTime = DateTime.Now;
						dbConnection.Insert(template_AssetEntity, null, null);
					}
					List<TemplateAssetAttributeEntity> list2 = dbConnection.Query<TemplateAssetAttributeEntity>("SELECT * FROM Template_AssetAttributes WHERE FolderId = @p0", new
					{
						p0 = templateFolderEntity.Id
					}, null, buffered: true, null, null).ToList();
					Dictionary<Guid, TemplateAssetAttributeEntity> dictionary2 = new Dictionary<Guid, TemplateAssetAttributeEntity>();
					foreach (TemplateAssetAttributeEntity item3 in list2)
					{
						TemplateAssetAttributeEntity templateAssetAttributeEntity = item3.Clone();
						dictionary2[templateAssetAttributeEntity.Id] = templateAssetAttributeEntity;
						templateAssetAttributeEntity.Id = Guid.NewGuid();
						templateAssetAttributeEntity.FolderId = templateFolderEntity2.Id;
						templateAssetAttributeEntity.CreatedBy = user.Id;
						templateAssetAttributeEntity.CreatedTime = DateTime.Now;
					}
					foreach (TemplateAssetAttributeEntity value2 in dictionary2.Values)
					{
						if (value2.AttrReference.HasValue)
						{
							if (dictionary2.ContainsKey(value2.AttrReference.Value))
							{
								value2.AttrReference = dictionary2[value2.AttrReference.Value].Id;
							}
							else
							{
								value2.AttrReference = null;
							}
						}
					}
					dbConnection.Insert(dictionary2.Values.ToList(), null, null);
					foreach (TemplateDocumentEntity item4 in dbConnection.Query<TemplateDocumentEntity>("SELECT * FROM Template_Documents WHERE FolderId = @p0", new
					{
						p0 = templateFolderEntity.Id
					}, null, buffered: true, null, null).ToList())
					{
						TemplateDocumentEntity templateDocumentEntity = item4.Clone();
						templateDocumentEntity.Id = Guid.NewGuid();
						templateDocumentEntity.FolderId = templateFolderEntity2.Id;
						templateDocumentEntity.CreatedBy = user.Id;
						templateDocumentEntity.CreatedTime = DateTime.Now;
						if (templateDocumentEntity.FromFileType == 0)
						{
							Guid newFileId = Guid.NewGuid();
							_fileStore.CopyTo(Guid.Parse(templateDocumentEntity.FileId), newFileId);
							templateDocumentEntity.FileId = newFileId.ToString();
						}
						dbConnection.Insert(templateDocumentEntity, null, null);
					}
				}
				responseModel.Status = Status.Success;
			}
			return responseModel;
		}
		catch (Exception ex)
		{
			ApcLog.Logger.Error(ex);
			responseModel.Status = Status.Fail;
			responseModel.Message = ex.Message;
			return responseModel;
		}
	}
}
