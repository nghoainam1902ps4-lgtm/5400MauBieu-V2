using System;
using System.Collections.Generic;
using Models.Entities;
using Models.Models.Core;
using Models.Models.Update;

namespace Models.Interfaces.Update;

public interface IUpdateEnterRepository
{
	ResponseModel UpdateSettingEntities(IEnumerable<App_SettingEnity> enumerable);

	ResponseModel UpdateTemplateGroupEntities(IEnumerable<Template_GroupEntity> enumerable);

	ResponseModel UpdateNoteEntities(IEnumerable<Utility_NoteEntity> enumerable);

	ResponseModel UpdateRoleEntities(IEnumerable<User_RoleEntity> enumerable);

	ResponseModel UpdatePermissionEntities(IEnumerable<User_PermissionEntity> enumerable);

	ResponseModel UpdateUserEntities(IEnumerable<User_UserEntity> enumerable);

	ResponseModel UpdateRolePermissionEntities(IEnumerable<User_RolePermissionEntity> enumerable);

	ResponseModel UpdateMenuEntities(IEnumerable<Menu_MenuEntity> enumerable);

	ResponseModel UpdateTemplateCategoryEntities(IEnumerable<TemplateCategoryEntity> enumerable);

	ResponseModel UpdateTemplateFolderEntities(IEnumerable<TemplateFolderEntity> enumerable);

	ResponseModel UpdateTemplateAttributeEntities(IEnumerable<TemplateAttributeEntity> enumerable);

	ResponseModel UpdateTemplateAssetCategoryEntities(IEnumerable<TemplateAssetCategoryEntity> enumerable);

	ResponseModel UpdateTemplateAssetEntities(IEnumerable<Template_AssetEntity> enumerable);

	ResponseModel UpdateTemplateAssetAttributeEntities(IEnumerable<TemplateAssetAttributeEntity> enumerable);

	ResponseModel UpdateTemplateDocumentEntities(IEnumerable<TemplateDocumentEntity> enumerable);

	ResponseModel UpdateInfoRefBranchEntities(IEnumerable<Info_Ref_BranchEntity> enumerable);

	ResponseModel UpdateInfoRefGeneralEntities(IEnumerable<Info_Ref_GeneralEntity> enumerable);

	ResponseModel UpdateInfoRefPersonalEntities(IEnumerable<Info_Ref_PersonalEntity> enumerable);

	ResponseModel UpdateInfoPersonalEntities(IEnumerable<Info_PersonalEntity> enumerable);

	ResponseModel UpdateInfoGeneralEntities(IEnumerable<Info_GeneralEntity> enumerable);

	ResponseModel UpdateInfoBranchEntities(IEnumerable<Info_BranchEntity> enumerable);

	ResponseModel UpdateClientAttributeEntities(IEnumerable<ClientAttributeEntity> enumerable);

	ResponseModel UpdateClientAssetAttributeEntities(IEnumerable<ClientAssetAttributeEntity> enumerable);

	ResponseModel UpdateClientAssetAttributeValueEntities(IEnumerable<ClientAssetAttributeValueEntity> enumerable);

	ResponseModel UpdateClientAssetEntities(IEnumerable<ClientAssetEntity> enumerable);

	ResponseModel UpdateClientAttributeValueEntities(IEnumerable<ClientAttributeValueEntity> enumerable);

	ResponseModel UpdateClientInfoEntities(IEnumerable<ClientInfoEntity> enumerable);

	ResponseModel UpdateFileEntities(IEnumerable<File_FileEntity> enumerable);

	ResponseModel UpdateFolderEntities(IEnumerable<File_FolderEntity> enumerable);

	ResponseModel UpdateExportTemplateEntities(IEnumerable<Export_TemplateEntity> enumerable);

	ResponseModel UpdateImportTemplateEntities(IEnumerable<ClientImportAttributeEntity> enumerable);

	ResponseModel UpdateClientAttributeSearchEntities(IEnumerable<ClientAttributeSearchEntity> enumerable);

	ResponseModel UpdateLetterEntities(IEnumerable<Utility_LetterEntity> enumerable);

	ResponseModel UpdateClipboardGroupOptionEntities(IEnumerable<ClipboardGroupOptionEntity> enumerable);

	ResponseModel UpdateClipboardOptionEntities(IEnumerable<ClipboardOptionEntity> enumerable);

	ResponseModel DeleteAll(UserModel user);

	ResponseModel<UpdateToEnterModel> GetSyncDataToEnter(UserModel user, List<Guid> groupIds);
}
