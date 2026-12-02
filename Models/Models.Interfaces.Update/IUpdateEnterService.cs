using System;
using System.Collections.Generic;
using System.ServiceModel;
using Models.Entities;
using Models.Models.Core;
using Models.Models.Update;

namespace Models.Interfaces.Update;

[ServiceContract]
public interface IUpdateEnterService
{
	[OperationContract]
	int GetTotalPage(UserModel user, string table, int pageSize);

	[OperationContract]
	IEnumerable<User_UserEntity> GetUserEntities(UserModel user, int page, int pageSize);

	[OperationContract]
	IEnumerable<App_SettingEnity> GetSettingEntities(UserModel user, int page, int pageSize);

	[OperationContract]
	IEnumerable<Utility_NoteEntity> GetNoteEntities(UserModel user, int page, int pageSize);

	[OperationContract]
	IEnumerable<User_RoleEntity> GetRoleEntities(UserModel user, int page, int pageSize);

	[OperationContract]
	IEnumerable<User_PermissionEntity> GetPermissionEntities(UserModel user, int page, int pageSize);

	[OperationContract]
	IEnumerable<User_RolePermissionEntity> GetRolePermissionEntities(UserModel user, int page, int pageSize);

	[OperationContract]
	IEnumerable<Menu_MenuEntity> GetMenuEntities(UserModel user, int page, int pageSize);

	[OperationContract]
	IEnumerable<Template_GroupEntity> GetTemplateGroupEntities(UserModel user, int page, int pageSize);

	[OperationContract]
	IEnumerable<TemplateCategoryEntity> GetTemplateCategoryEntities(UserModel user, int page, int pageSize);

	[OperationContract]
	IEnumerable<TemplateFolderEntity> GetTemplateFolderEntities(UserModel user, int page, int pageSize);

	[OperationContract]
	IEnumerable<TemplateAttributeEntity> GetTemplateAttributeEntities(UserModel user, int page, int pageSize);

	[OperationContract]
	IEnumerable<TemplateAssetCategoryEntity> GetTemplateAssetCategoryEntities(UserModel user, int page, int pageSize);

	[OperationContract]
	IEnumerable<Template_AssetEntity> GetTemplateAssetEntities(UserModel user, int page, int pageSize);

	[OperationContract]
	IEnumerable<TemplateAssetAttributeEntity> GetTemplateAssetAttributeEntities(UserModel user, int page, int pageSize);

	[OperationContract]
	IEnumerable<TemplateDocumentEntity> GetTemplateDocumentEntities(UserModel user, int page, int pageSize);

	[OperationContract]
	IEnumerable<Info_Ref_BranchEntity> GetInfoRefBranchEntities(UserModel user, int page, int pageSize);

	[OperationContract]
	IEnumerable<Info_Ref_GeneralEntity> GetInfoRefGeneralEntities(UserModel user, int page, int pageSize);

	[OperationContract]
	IEnumerable<Info_Ref_PersonalEntity> GetInfoRefPersonalEntities(UserModel user, int page, int pageSize);

	[OperationContract]
	IEnumerable<Info_PersonalEntity> GetInfoPersonalEntities(UserModel user, int page, int pageSize);

	[OperationContract]
	IEnumerable<Info_GeneralEntity> GetInfoGeneralEntities(UserModel user, int page, int pageSize);

	[OperationContract]
	IEnumerable<Info_BranchEntity> GetInfoBranchEntities(UserModel user, int page, int pageSize);

	[OperationContract]
	IEnumerable<ClientAttributeEntity> GetClientAttributeEntities(UserModel user, int page, int pageSize);

	[OperationContract]
	IEnumerable<ClientAssetAttributeEntity> GetClientAssetAttributeEntities(UserModel user, int page, int pageSize);

	[OperationContract]
	IEnumerable<ClientAssetAttributeValueEntity> GetClientAssetAttributeValueEntities(UserModel user, int page, int pageSize);

	[OperationContract]
	IEnumerable<ClientAssetEntity> GetClientAssetEntities(UserModel user, int page, int pageSize);

	[OperationContract]
	IEnumerable<ClientAttributeValueEntity> GetClientAttributeValueEntities(UserModel user, int page, int pageSize);

	[OperationContract]
	IEnumerable<ClientInfoEntity> GetClientInfoEntities(UserModel user, int page, int pageSize);

	[OperationContract]
	IEnumerable<File_FileEntity> GetFileEntities(UserModel user, int page, int pageSize);

	[OperationContract]
	IEnumerable<File_FolderEntity> GetFolderEntities(UserModel user, int page, int pageSize);

	[OperationContract]
	IEnumerable<Export_TemplateEntity> GetExportTemplateEntities(UserModel user, int page, int pageSize);

	[OperationContract]
	IEnumerable<ClientImportAttributeEntity> GetImportTemplateEntities(UserModel user, int page, int pageSize);

	[OperationContract]
	IEnumerable<ClientAttributeSearchEntity> GetClientAttributeSearchEntities(UserModel user, int page, int pageSize);

	[OperationContract]
	IEnumerable<Utility_LetterEntity> GetLetterEntities(UserModel user, int page, int pageSize);

	[OperationContract]
	IEnumerable<ClipboardGroupOptionEntity> GetClipboardGroupOptionEntities(UserModel user, int page, int pageSize);

	[OperationContract]
	IEnumerable<ClipboardOptionEntity> GetClipboardOptionEntities(UserModel user, int page, int pageSize);

	[OperationContract]
	byte[] GetFile(Guid fileId);

	[OperationContract]
	UpdateClientDataModel GetTopClients(UserModel user, int clientCount);

	[OperationContract]
	ResponseModel PostSyncDataToEnter(UserModel user, UpdateToEnterModel model);

	[OperationContract]
	Guid UploadFileToEnter(byte[] fileData, Guid fileId);
}
