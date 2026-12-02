using System;
using System.Collections.Generic;
using System.ServiceModel;
using Models.Entities;
using Models.Models.Core;
using Models.Models.Update;

namespace Models.Interfaces.Update;

[ServiceContract]
public interface IUpdateApcService
{
	[OperationContract]
	ResponseModel UpdateUserEntities(IEnumerable<User_UserEntity> enumerable);

	[OperationContract]
	ResponseModel UpdateSettingEntities(IEnumerable<App_SettingEnity> enumerable);

	[OperationContract]
	ResponseModel UpdateNoteEntities(IEnumerable<Utility_NoteEntity> enumerable);

	[OperationContract]
	ResponseModel UpdateRoleEntities(IEnumerable<User_RoleEntity> enumerable);

	[OperationContract]
	ResponseModel UpdatePermissionEntities(IEnumerable<User_PermissionEntity> enumerable);

	[OperationContract]
	ResponseModel UpdateRolePermissionEntities(IEnumerable<User_RolePermissionEntity> enumerable);

	[OperationContract]
	ResponseModel UpdateMenuEntities(IEnumerable<Menu_MenuEntity> enumerable);

	[OperationContract]
	ResponseModel UpdateTemplateGroupEntities(IEnumerable<Template_GroupEntity> enumerable);

	[OperationContract]
	ResponseModel UpdateTemplateCategoryEntities(IEnumerable<TemplateCategoryEntity> enumerable);

	[OperationContract]
	ResponseModel UpdateTemplateFolderEntities(IEnumerable<TemplateFolderEntity> enumerable);

	[OperationContract]
	ResponseModel UpdateTemplateAttributeEntities(IEnumerable<TemplateAttributeEntity> enumerable);

	[OperationContract]
	ResponseModel UpdateTemplateAssetCategoryEntities(IEnumerable<TemplateAssetCategoryEntity> enumerable);

	[OperationContract]
	ResponseModel UpdateTemplateAssetEntities(IEnumerable<Template_AssetEntity> enumerable);

	[OperationContract]
	ResponseModel UpdateTemplateAssetAttributeEntities(IEnumerable<TemplateAssetAttributeEntity> enumerable);

	[OperationContract]
	ResponseModel UpdateTemplateDocumentEntities(IEnumerable<TemplateDocumentEntity> enumerable);

	[OperationContract]
	ResponseModel UpdateInfoRefBranchEntities(IEnumerable<Info_Ref_BranchEntity> enumerable);

	[OperationContract]
	ResponseModel UpdateInfoRefGeneralEntities(IEnumerable<Info_Ref_GeneralEntity> enumerable);

	[OperationContract]
	ResponseModel UpdateInfoRefPersonalEntities(IEnumerable<Info_Ref_PersonalEntity> enumerable);

	[OperationContract]
	ResponseModel UpdateInfoPersonalEntities(IEnumerable<Info_PersonalEntity> enumerable);

	[OperationContract]
	ResponseModel UpdateInfoGeneralEntities(IEnumerable<Info_GeneralEntity> enumerable);

	[OperationContract]
	ResponseModel UpdateInfoBranchEntities(IEnumerable<Info_BranchEntity> enumerable);

	[OperationContract]
	ResponseModel UpdateClientAttributeEntities(IEnumerable<ClientAttributeEntity> enumerable);

	[OperationContract]
	ResponseModel UpdateClientAssetAttributeEntities(IEnumerable<ClientAssetAttributeEntity> enumerable);

	[OperationContract]
	ResponseModel UpdateClientAssetAttributeValueEntities(IEnumerable<ClientAssetAttributeValueEntity> enumerable);

	[OperationContract]
	ResponseModel UpdateClientAssetEntities(IEnumerable<ClientAssetEntity> enumerable);

	[OperationContract]
	ResponseModel UpdateClientAttributeValueEntities(IEnumerable<ClientAttributeValueEntity> enumerable);

	[OperationContract]
	ResponseModel UpdateClientInfoEntities(IEnumerable<ClientInfoEntity> enumerable);

	[OperationContract]
	ResponseModel UpdateFileEntities(IEnumerable<File_FileEntity> enumerable);

	[OperationContract]
	ResponseModel UpdateFolderEntities(IEnumerable<File_FolderEntity> enumerable);

	[OperationContract]
	ResponseModel UpdateExportTemplateEntities(IEnumerable<Export_TemplateEntity> enumerable);

	[OperationContract]
	ResponseModel UpdateImportTemplateEntities(IEnumerable<ClientImportAttributeEntity> enumerable);

	[OperationContract]
	ResponseModel UpdateClientAttributeSearchEntities(IEnumerable<ClientAttributeSearchEntity> enumerable);

	[OperationContract]
	ResponseModel UpdateLetterEntities(IEnumerable<Utility_LetterEntity> enumerable);

	[OperationContract]
	ResponseModel UploadFile(byte[] data, Guid fileId);

	[OperationContract]
	ResponseModel DeleteAll(UserModel user);

	[OperationContract]
	ResponseModel<UpdateToEnterModel> GetSyncDataToEnter(UserModel user, List<Guid> groupIds);

	[OperationContract]
	ResponseModel UpdateClipboardGroupOptionEntities(IEnumerable<ClipboardGroupOptionEntity> enumerable);

	[OperationContract]
	ResponseModel UpdateClipboardOptionEntities(IEnumerable<ClipboardOptionEntity> enumerable);

	[OperationContract]
	byte[] GetFile(Guid fileId);
}
