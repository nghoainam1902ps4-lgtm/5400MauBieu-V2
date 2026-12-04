using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;
using Dapper.Contrib.Extensions;
using Models.Entities;
using Models.Enums;
using Models.Helpers;
using Models.Interfaces.Server;
using Models.Interfaces.Update;
using Models.Models.Core;
using Models.Models.Update;

namespace Daos.CapNhat;

public class UpdateEnterRepository : BaseRepository, IUpdateEnterRepository
{
	public UpdateEnterRepository(IConnection connection)
		: base(connection)
	{
	}

	private ResponseModel insertData<T>(IEnumerable<T> enumerable) where T : class
	{
		ResponseModel responseModel = new ResponseModel
		{
			Status = Status.Success
		};
		try
		{
			using (IDbConnection dbConnection = OpenDb())
			{
				using IDbTransaction dbTransaction = dbConnection.BeginTransaction();
				dbConnection.Insert(enumerable, dbTransaction, null);
				dbTransaction.Commit();
			}
			return responseModel;
		}
		catch (Exception ex)
		{
			responseModel.Status = Status.Fail;
			responseModel.Message = ex.Message;
			return responseModel;
		}
	}

	public ResponseModel UpdateUserEntities(IEnumerable<User_UserEntity> enumerable)
	{
		return insertData(enumerable);
	}

	public ResponseModel UpdateSettingEntities(IEnumerable<App_SettingEnity> enumerable)
	{
		return insertData(enumerable);
	}

	public ResponseModel UpdateTemplateGroupEntities(IEnumerable<Template_GroupEntity> enumerable)
	{
		return insertData(enumerable);
	}

	public ResponseModel UpdateNoteEntities(IEnumerable<Utility_NoteEntity> enumerable)
	{
		return insertData(enumerable);
	}

	public ResponseModel UpdateRoleEntities(IEnumerable<User_RoleEntity> enumerable)
	{
		return insertData(enumerable);
	}

	public ResponseModel UpdatePermissionEntities(IEnumerable<User_PermissionEntity> enumerable)
	{
		return insertData(enumerable);
	}

	public ResponseModel UpdateRolePermissionEntities(IEnumerable<User_RolePermissionEntity> enumerable)
	{
		return insertData(enumerable);
	}

	public ResponseModel UpdateMenuEntities(IEnumerable<Menu_MenuEntity> enumerable)
	{
		return insertData(enumerable);
	}

	public ResponseModel UpdateTemplateCategoryEntities(IEnumerable<TemplateCategoryEntity> enumerable)
	{
		return insertData(enumerable);
	}

	public ResponseModel UpdateTemplateFolderEntities(IEnumerable<TemplateFolderEntity> enumerable)
	{
		return insertData(enumerable);
	}

	public ResponseModel UpdateTemplateAttributeEntities(IEnumerable<TemplateAttributeEntity> enumerable)
	{
		return insertData(enumerable);
	}

	public ResponseModel UpdateTemplateAssetCategoryEntities(IEnumerable<TemplateAssetCategoryEntity> enumerable)
	{
		return insertData(enumerable);
	}

	public ResponseModel UpdateTemplateAssetEntities(IEnumerable<Template_AssetEntity> enumerable)
	{
		return insertData(enumerable);
	}

	public ResponseModel UpdateTemplateAssetAttributeEntities(IEnumerable<TemplateAssetAttributeEntity> enumerable)
	{
		return insertData(enumerable);
	}

	public ResponseModel UpdateTemplateDocumentEntities(IEnumerable<TemplateDocumentEntity> enumerable)
	{
		return insertData(enumerable);
	}

	public ResponseModel UpdateInfoRefBranchEntities(IEnumerable<Info_Ref_BranchEntity> enumerable)
	{
		return insertData(enumerable);
	}

	public ResponseModel UpdateInfoRefGeneralEntities(IEnumerable<Info_Ref_GeneralEntity> enumerable)
	{
		return insertData(enumerable);
	}

	public ResponseModel UpdateInfoRefPersonalEntities(IEnumerable<Info_Ref_PersonalEntity> enumerable)
	{
		return insertData(enumerable);
	}

	public ResponseModel UpdateInfoPersonalEntities(IEnumerable<Info_PersonalEntity> enumerable)
	{
		ResponseModel responseModel = insertData(enumerable);
		if (responseModel.IsSuccess)
		{
			using (IDbConnection dbConnection = OpenDb())
			{
				List<Info_Ref_PersonalEntity> source = dbConnection.Query<Info_Ref_PersonalEntity>("SELECT * FROM Info_Ref_Personals irp", null, null, buffered: true, null, null).ToList();
				foreach (Info_PersonalEntity item in enumerable)
				{
					Info_Ref_PersonalEntity info_Ref_PersonalEntity = source.Where((Info_Ref_PersonalEntity q) => q.Id == item.RefId).FirstOrDefault();
					if (info_Ref_PersonalEntity == null)
					{
						continue;
					}
					string value = item.Value;
					if (value == null || !value.Contains('|'))
					{
						string @default = info_Ref_PersonalEntity.Default;
						if ((@default == null || !@default.Contains('|')) && item.Value != info_Ref_PersonalEntity.Default && !FormulaHelper.IsContainAllFormula(info_Ref_PersonalEntity.Default))
						{
							info_Ref_PersonalEntity.Default = item.Value;
							dbConnection.Update(info_Ref_PersonalEntity, null, null);
						}
					}
				}
			}
			return new ResponseModel
			{
				Status = Status.Success
			};
		}
		return responseModel;
	}

	public ResponseModel UpdateInfoGeneralEntities(IEnumerable<Info_GeneralEntity> enumerable)
	{
		return insertData(enumerable);
	}

	public ResponseModel UpdateInfoBranchEntities(IEnumerable<Info_BranchEntity> enumerable)
	{
		return insertData(enumerable);
	}

	public ResponseModel UpdateClientAttributeEntities(IEnumerable<ClientAttributeEntity> enumerable)
	{
		return insertData(enumerable);
	}

	public ResponseModel UpdateClientAssetAttributeEntities(IEnumerable<ClientAssetAttributeEntity> enumerable)
	{
		return insertData(enumerable);
	}

	public ResponseModel UpdateClientAssetAttributeValueEntities(IEnumerable<ClientAssetAttributeValueEntity> enumerable)
	{
		return insertData(enumerable);
	}

	public ResponseModel UpdateClientAssetEntities(IEnumerable<ClientAssetEntity> enumerable)
	{
		return insertData(enumerable);
	}

	public ResponseModel UpdateClientAttributeValueEntities(IEnumerable<ClientAttributeValueEntity> enumerable)
	{
		return insertData(enumerable);
	}

	public ResponseModel UpdateClientInfoEntities(IEnumerable<ClientInfoEntity> enumerable)
	{
		return insertData(enumerable);
	}

	public ResponseModel UpdateFileEntities(IEnumerable<File_FileEntity> enumerable)
	{
		return insertData(enumerable);
	}

	public ResponseModel UpdateFolderEntities(IEnumerable<File_FolderEntity> enumerable)
	{
		return insertData(enumerable);
	}

	public ResponseModel UpdateExportTemplateEntities(IEnumerable<Export_TemplateEntity> enumerable)
	{
		return insertData(enumerable);
	}

	public ResponseModel UpdateImportTemplateEntities(IEnumerable<ClientImportAttributeEntity> enumerable)
	{
		return insertData(enumerable);
	}

	public ResponseModel UpdateClientAttributeSearchEntities(IEnumerable<ClientAttributeSearchEntity> enumerable)
	{
		return insertData(enumerable);
	}

	public ResponseModel UpdateLetterEntities(IEnumerable<Utility_LetterEntity> enumerable)
	{
		return insertData(enumerable);
	}

	public ResponseModel UpdateClipboardGroupOptionEntities(IEnumerable<ClipboardGroupOptionEntity> enumerable)
	{
		try
		{
			using (IDbConnection dbConnection = OpenDb())
			{
				using IDbTransaction dbTransaction = dbConnection.BeginTransaction();
				dbConnection.Execute("DELETE FROM App_ClipboardGroupOption", null, dbTransaction, null, null);
				dbConnection.Insert(enumerable, dbTransaction, null);
				dbTransaction.Commit();
			}
			return new ResponseModel
			{
				Status = Status.Success
			};
		}
		catch (Exception ex)
		{
			return new ResponseModel
			{
				Status = Status.Fail,
				Message = ex.Message
			};
		}
	}

	public ResponseModel UpdateClipboardOptionEntities(IEnumerable<ClipboardOptionEntity> enumerable)
	{
		try
		{
			using (IDbConnection dbConnection = OpenDb())
			{
				using IDbTransaction dbTransaction = dbConnection.BeginTransaction();
				dbConnection.Execute("DELETE FROM App_ClipboardOption", null, dbTransaction, null, null);
				dbConnection.Insert(enumerable, dbTransaction, null);
				dbTransaction.Commit();
			}
			return new ResponseModel
			{
				Status = Status.Success
			};
		}
		catch (Exception ex)
		{
			return new ResponseModel
			{
				Status = Status.Fail,
				Message = ex.Message
			};
		}
	}

	public ResponseModel DeleteAll(UserModel user)
	{
		ResponseModel responseModel = new ResponseModel();
		try
		{
			using (IDbConnection dbConnection = OpenDb())
			{
				using IDbTransaction dbTransaction = dbConnection.BeginTransaction();
				dbConnection.Execute("Delete from Client_AssetAttributes", null, dbTransaction, null, null);
				dbConnection.Execute("Delete from Client_AssetAttributeValues", null, dbTransaction, null, null);
				dbConnection.Execute("Delete from Client_Assets", null, dbTransaction, null, null);
				dbConnection.Execute("Delete from Client_Attributes", null, dbTransaction, null, null);
				dbConnection.Execute("Delete from Client_AttributeValues", null, dbTransaction, null, null);
				dbConnection.Execute("Delete from Client_ClientInfo", null, dbTransaction, null, null);
				Daos.PhuongAn.PhuongAnSchema.DeleteOrphanInstances(dbConnection, dbTransaction);
				dbConnection.Execute("Delete from Client_AttributeSearchs", null, dbTransaction, null, null);
				dbConnection.Execute("Delete from Client_Import_Attributes", null, dbTransaction, null, null);
				dbConnection.Execute("Delete from File_Files", null, dbTransaction, null, null);
				dbConnection.Execute("Delete from File_Folders", null, dbTransaction, null, null);
				dbConnection.Execute("Delete from Info_Branches", null, dbTransaction, null, null);
				dbConnection.Execute("Delete from Info_Generals", null, dbTransaction, null, null);
				dbConnection.Execute("Delete from Info_Personals", null, dbTransaction, null, null);
				dbConnection.Execute("Delete from Info_Ref_Branches", null, dbTransaction, null, null);
				dbConnection.Execute("Delete from Info_Ref_Generals", null, dbTransaction, null, null);
				dbConnection.Execute("Delete from Info_Ref_Personals", null, dbTransaction, null, null);
				dbConnection.Execute("Delete from Menu_Menus", null, dbTransaction, null, null);
				dbConnection.Execute("Delete from Template_AssetAttributes", null, dbTransaction, null, null);
				dbConnection.Execute("Delete from Export_Templates", null, dbTransaction, null, null);
				dbConnection.Execute("Delete from Template_AssetCategories", null, dbTransaction, null, null);
				dbConnection.Execute("Delete from Template_Assets", null, dbTransaction, null, null);
				dbConnection.Execute("Delete from Template_Attributes", null, dbTransaction, null, null);
				dbConnection.Execute("Delete from Template_Categories", null, dbTransaction, null, null);
				dbConnection.Execute("Delete from Template_Documents", null, dbTransaction, null, null);
				dbConnection.Execute("Delete from Template_Folders", null, dbTransaction, null, null);
				dbConnection.Execute("Delete from Template_Groups", null, dbTransaction, null, null);
				dbConnection.Execute("Delete from Users_Permissions", null, dbTransaction, null, null);
				dbConnection.Execute("Delete from Users_RolePermissions", null, dbTransaction, null, null);
				dbConnection.Execute("Delete from Users_Roles", null, dbTransaction, null, null);
				dbConnection.Execute("Delete from Users_Users", null, dbTransaction, null, null);
				dbConnection.Execute("Delete from Utility_Notes", null, dbTransaction, null, null);
				dbConnection.Execute("Delete from Utility_Letters", null, dbTransaction, null, null);
				dbTransaction.Commit();
				responseModel.Status = Status.Success;
			}
			return responseModel;
		}
		catch (Exception ex)
		{
			return new ResponseModel
			{
				Status = Status.Fail,
				Message = ex.Message
			};
		}
	}

	private TemplateFolderModel GetTemplateProfileData(IDbConnection db, Guid folderId)
	{
		TemplateFolderEntity templateFolderEntity = db.Get<TemplateFolderEntity>(folderId, null, null);
		File_FolderEntity file_FolderEntity = db.Query<File_FolderEntity>("SELECT * FROM File_Folders where Id = @p0", new
		{
			p0 = templateFolderEntity.SelectedFolderId
		}, null, buffered: true, null, null).SingleOrDefault();
		List<TemplateAttributeModel> templateAttributes = (from m in db.Query<TemplateAttributeModel>("\r\n                    SELECT \r\n                        TA.Id\r\n                        , TA.FolderId\r\n                        , TA.DataType\r\n                        , TA.Formular\r\n                        , TA.Color\r\n                        , TA.Position\r\n                        , TA.IsShow\r\n                        , TA.IsPrimary\r\n                        , CA.Title\r\n                        , TA.IsSearch\r\n                        , TA.FontColor\r\n                     FROM Template_Attributes TA\r\n                     INNER JOIN Client_Attributes CA ON TA.AttributeId = CA.Id\r\n                    WHERE \r\n                        TA.FolderId = @p0 AND CA.SiteId = @p1\r\n                    UNION\r\n                    SELECT \r\n                        TA.Id\r\n                        , TA.FolderId\r\n                        , TA.DataType\r\n                        , TA.Formular\r\n                        , TA.Color\r\n                        , TA.Position\r\n                        , TA.IsShow\r\n                        , TA.IsPrimary\r\n                        , TA.Note Title\r\n                        , TA.IsSearch\r\n                        , TA.FontColor\r\n                    FROM Template_Attributes TA\r\n                    WHERE\r\n                        TA.FolderId= @p0 AND TA.DataType = 2 AND TA.SiteId = @p1\r\n            ", new
			{
				p0 = folderId,
				p1 = BaseRepository.User.SiteId
			}, null, buffered: true, null, null)
			orderby m.Position
			select m).ToList();
		List<TemplateAssetAttributeModel> templateAssetEntity = db.Query<TemplateAssetAttributeModel>("\r\n                    SELECT\r\n                        CA.Title\r\n                        , TAC.Id AS CategoryId\r\n                        , TAC.Title AS CategoryTitle\r\n                        , TAC.Code AS CategoryCode\r\n                        , TAC.Position AS CategoryPosition\r\n                        , TA.DataType\r\n                        , TA.Color\r\n                        , TA.Formular\r\n                        , TA.HasTotal AS ShowTotal\r\n                        , TA.Extension AS TotalExt\r\n                        , TA.IsShow\r\n                        , TA.Position\r\n                        , TA.FontColor\r\n                        FROM Template_AssetAttributes TA \r\n                        INNER JOIN Client_AssetAttributes CA ON TA.ClientAssetAttributeId = CA.Id\r\n                        INNER JOIN Template_AssetCategories TAC on TA.CategoryId=TAC.Id\r\n                    WHERE \r\n                        CA.SiteId = @p0 AND TA.FolderId =@p1\r\n                    UNION \r\n                    SELECT\r\n                        TA.Note AS Title\r\n                        , TAC.Id AS CategoryId\r\n                        , TAC.Title AS CategoryTitle\r\n                        , TAC.Code AS CategoryCode\r\n                        , TAC.Position AS CategoryPosition\r\n                        , TA.DataType\r\n                        , TA.Color\r\n                        , TA.Formular\r\n                        , TA.HasTotal AS ShowTotal\r\n                        , TA.Extension AS TotalExt\r\n                        , TA.IsShow\r\n                        , TA.Position\r\n                        , TA.FontColor\r\n                    FROM Template_AssetAttributes TA \r\n                    INNER JOIN Template_AssetCategories TAC ON TA.CategoryId=TAC.Id\r\n                    WHERE\r\n                        TA.SiteId = @p0 AND TA.FolderId =@p1 AND TA.DataType= 2\r\n                       ", new
		{
			p0 = BaseRepository.User.SiteId,
			p1 = folderId
		}, null, buffered: true, null, null).ToList();
		List<TemplateAssetCategoryModel> templateAssetCategories = (from m in templateAssetEntity
			group m by new { m.CategoryTitle, m.CategoryCode, m.CategoryId, m.CategoryPosition } into m
			select new TemplateAssetCategoryModel
			{
				Id = m.Key.CategoryId,
				Code = m.Key.CategoryCode,
				Title = m.Key.CategoryTitle,
				Position = m.Key.CategoryPosition,
				TemplateAssetAttributes = (from p in templateAssetEntity
					where p.CategoryCode == m.Key.CategoryCode
					select new TemplateAssetAttributeModel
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
						CategoryId = p.CategoryId,
						CategoryCode = p.CategoryCode,
						CategoryTitle = p.CategoryTitle,
						CategoryPosition = p.CategoryPosition
					} into p
					orderby p.Position
					select p).ToList()
			}).ToList();
		List<TemplateDocumentModel> templateDocuments = (from m in db.Query<TemplateDocumentEntity>("\r\n                Select * from Template_Documents where FolderId=@p0\r\n                ", new
			{
				p0 = folderId
			}, null, buffered: true, null, null)
			where m.FolderId == folderId
			select new TemplateDocumentModel
			{
				FileId = m.FileId,
				Title = m.Title,
				FileName = m.FileName,
				IsPdf = m.IsPdf,
				IsShow = m.IsShow,
				Color = m.Color,
				Position = (m.Position ?? 1),
				Note = m.Note,
				FolderId = folderId,
				Id = m.Id,
				IsShowBreakLine = (m.IsShowBreakLine == true),
				FromFileType = m.FromFileType.GetValueOrDefault()
			} into m
			orderby m.Position
			select m).ToList();
		return new TemplateFolderModel
		{
			Id = templateFolderEntity.Id,
			CategoryId = templateFolderEntity.CategoryId,
			Title = templateFolderEntity.Title,
			IsShowBreakLine = (templateFolderEntity.IsShowBreakLine == true),
			SelectedFolderId = templateFolderEntity.SelectedFolderId,
			SelectedFolderName = file_FolderEntity?.Title,
			IsHideBranchAttributes = (templateFolderEntity.IsHideBranchAttributes == true),
			IsHideFolderAttributes = (templateFolderEntity.IsHideFolderAttributes == true),
			IsHidePersonalAttributes = (templateFolderEntity.IsHidePersonalAttributes == true),
			IsShowCategoryType = (templateFolderEntity.IsShowCategoryType == true),
			IsShowAssetButton = templateFolderEntity.IsShowAssetButton,
			IsShowProjectButton = templateFolderEntity.IsShowProjectButton,
			IsShow = templateFolderEntity.IsShow,
			Position = templateFolderEntity.Position.GetValueOrDefault(),
			TemplateAttributes = templateAttributes,
			TemplateAssetCategories = templateAssetCategories,
			TemplateDocuments = templateDocuments
		};
	}

	public ResponseModel<UpdateToEnterModel> GetSyncDataToEnter(UserModel user, List<Guid> groupIds)
	{
		ResponseModel<UpdateToEnterModel> responseModel = new ResponseModel<UpdateToEnterModel>();
		try
		{
			using IDbConnection dbConnection = OpenDb();
			UpdateToEnterModel updateToEnterModel = new UpdateToEnterModel
			{
				TemplateGroups = new List<TemplateGroupModel>()
			};
			foreach (Template_GroupEntity item in dbConnection.Query<Template_GroupEntity>("SELECT * FROM Template_Groups WHERE IsShow = 1 AND Id IN @Ids ORDER BY Position", new
			{
				Ids = groupIds
			}, null, buffered: true, null, null).ToList())
			{
				TemplateGroupModel templateGroupModel = new TemplateGroupModel
				{
					Id = item.Id,
					Code = item.Code,
					Title = item.Title,
					Position = (item.Position ?? 1),
					Permission = item.Permission,
					TemplateCategories = new List<TemplateCategoryModel>()
				};
				foreach (TemplateCategoryEntity item2 in dbConnection.Query<TemplateCategoryEntity>("SELECT * FROM Template_Categories WHERE GroupId = @p0 ORDER BY Position", new
				{
					p0 = item.Id
				}, null, buffered: true, null, null).ToList())
				{
					TemplateCategoryModel templateCategoryModel = new TemplateCategoryModel
					{
						Id = item2.Id,
						GroupId = item.Id,
						Title = item2.Title,
						IsShow = item2.IsShow,
						IsShowBreakLine = (item2.IsShowBreakLine == true),
						Position = (item2.Position ?? 1),
						TemplateFolders = new List<TemplateFolderModel>()
					};
					foreach (TemplateCategoryEntity item3 in dbConnection.Query<TemplateCategoryEntity>("SELECT * FROM Template_Folders WHERE CategoryId = @p0 ORDER BY Position", new
					{
						p0 = item2.Id
					}, null, buffered: true, null, null).ToList())
					{
						TemplateFolderModel templateProfileData = GetTemplateProfileData(dbConnection, item3.Id);
						templateCategoryModel.TemplateFolders.Add(templateProfileData);
					}
					templateGroupModel.TemplateCategories.Add(templateCategoryModel);
				}
				updateToEnterModel.TemplateGroups.Add(templateGroupModel);
			}
			responseModel.Data = updateToEnterModel;
			responseModel.Status = Status.Success;
			return responseModel;
		}
		catch (Exception ex)
		{
			responseModel.Status = Status.Fail;
			responseModel.Message = ex.Message;
			return responseModel;
		}
	}
}
