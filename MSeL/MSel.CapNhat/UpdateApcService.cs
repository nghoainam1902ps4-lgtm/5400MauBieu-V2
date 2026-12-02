using System;
using System.Collections.Generic;
using Models.Entities;
using Models.Enums;
using Models.Interfaces.Server;
using Models.Interfaces.Update;
using Models.Models.Core;
using Models.Models.Update;

namespace MSel.CapNhat;

public class UpdateApcService : SecurityService, IUpdateApcService
{
	private IFileStore _store;

	private IUpdateEnterRepository _repository;

	public UpdateApcService(IUpdateEnterRepository repository, IFileStore store)
	{
		_store = store;
		_repository = repository;
	}

	public ResponseModel UpdateUserEntities(IEnumerable<User_UserEntity> enumerable)
	{
		return _repository.UpdateUserEntities(enumerable);
	}

	public ResponseModel UpdateSettingEntities(IEnumerable<App_SettingEnity> enumerable)
	{
		return _repository.UpdateSettingEntities(enumerable);
	}

	public ResponseModel UpdateTemplateGroupEntities(IEnumerable<Template_GroupEntity> enumerable)
	{
		return _repository.UpdateTemplateGroupEntities(enumerable);
	}

	public ResponseModel UpdateNoteEntities(IEnumerable<Utility_NoteEntity> enumerable)
	{
		return _repository.UpdateNoteEntities(enumerable);
	}

	public ResponseModel UpdateRoleEntities(IEnumerable<User_RoleEntity> enumerable)
	{
		return _repository.UpdateRoleEntities(enumerable);
	}

	public ResponseModel UpdatePermissionEntities(IEnumerable<User_PermissionEntity> enumerable)
	{
		return _repository.UpdatePermissionEntities(enumerable);
	}

	public ResponseModel UpdateRolePermissionEntities(IEnumerable<User_RolePermissionEntity> enumerable)
	{
		return _repository.UpdateRolePermissionEntities(enumerable);
	}

	public ResponseModel UpdateMenuEntities(IEnumerable<Menu_MenuEntity> enumerable)
	{
		return _repository.UpdateMenuEntities(enumerable);
	}

	public ResponseModel UpdateTemplateCategoryEntities(IEnumerable<TemplateCategoryEntity> enumerable)
	{
		return _repository.UpdateTemplateCategoryEntities(enumerable);
	}

	public ResponseModel UpdateTemplateFolderEntities(IEnumerable<TemplateFolderEntity> enumerable)
	{
		return _repository.UpdateTemplateFolderEntities(enumerable);
	}

	public ResponseModel UpdateTemplateAttributeEntities(IEnumerable<TemplateAttributeEntity> enumerable)
	{
		return _repository.UpdateTemplateAttributeEntities(enumerable);
	}

	public ResponseModel UpdateTemplateAssetCategoryEntities(IEnumerable<TemplateAssetCategoryEntity> enumerable)
	{
		return _repository.UpdateTemplateAssetCategoryEntities(enumerable);
	}

	public ResponseModel UpdateTemplateAssetEntities(IEnumerable<Template_AssetEntity> enumerable)
	{
		return _repository.UpdateTemplateAssetEntities(enumerable);
	}

	public ResponseModel UpdateTemplateAssetAttributeEntities(IEnumerable<TemplateAssetAttributeEntity> enumerable)
	{
		return _repository.UpdateTemplateAssetAttributeEntities(enumerable);
	}

	public ResponseModel UpdateTemplateDocumentEntities(IEnumerable<TemplateDocumentEntity> enumerable)
	{
		return _repository.UpdateTemplateDocumentEntities(enumerable);
	}

	public ResponseModel UpdateInfoRefBranchEntities(IEnumerable<Info_Ref_BranchEntity> enumerable)
	{
		return _repository.UpdateInfoRefBranchEntities(enumerable);
	}

	public ResponseModel UpdateInfoRefGeneralEntities(IEnumerable<Info_Ref_GeneralEntity> enumerable)
	{
		return _repository.UpdateInfoRefGeneralEntities(enumerable);
	}

	public ResponseModel UpdateInfoRefPersonalEntities(IEnumerable<Info_Ref_PersonalEntity> enumerable)
	{
		return _repository.UpdateInfoRefPersonalEntities(enumerable);
	}

	public ResponseModel UpdateInfoPersonalEntities(IEnumerable<Info_PersonalEntity> enumerable)
	{
		return _repository.UpdateInfoPersonalEntities(enumerable);
	}

	public ResponseModel UpdateInfoGeneralEntities(IEnumerable<Info_GeneralEntity> enumerable)
	{
		return _repository.UpdateInfoGeneralEntities(enumerable);
	}

	public ResponseModel UpdateInfoBranchEntities(IEnumerable<Info_BranchEntity> enumerable)
	{
		return _repository.UpdateInfoBranchEntities(enumerable);
	}

	public ResponseModel UpdateClientAttributeEntities(IEnumerable<ClientAttributeEntity> enumerable)
	{
		return _repository.UpdateClientAttributeEntities(enumerable);
	}

	public ResponseModel UpdateClientAssetAttributeEntities(IEnumerable<ClientAssetAttributeEntity> enumerable)
	{
		return _repository.UpdateClientAssetAttributeEntities(enumerable);
	}

	public ResponseModel UpdateClientAssetAttributeValueEntities(IEnumerable<ClientAssetAttributeValueEntity> enumerable)
	{
		return _repository.UpdateClientAssetAttributeValueEntities(enumerable);
	}

	public ResponseModel UpdateClientAssetEntities(IEnumerable<ClientAssetEntity> enumerable)
	{
		return _repository.UpdateClientAssetEntities(enumerable);
	}

	public ResponseModel UpdateClientAttributeValueEntities(IEnumerable<ClientAttributeValueEntity> enumerable)
	{
		return _repository.UpdateClientAttributeValueEntities(enumerable);
	}

	public ResponseModel UpdateClientInfoEntities(IEnumerable<ClientInfoEntity> enumerable)
	{
		return _repository.UpdateClientInfoEntities(enumerable);
	}

	public ResponseModel UpdateFileEntities(IEnumerable<File_FileEntity> enumerable)
	{
		return _repository.UpdateFileEntities(enumerable);
	}

	public ResponseModel UpdateFolderEntities(IEnumerable<File_FolderEntity> enumerable)
	{
		return _repository.UpdateFolderEntities(enumerable);
	}

	public ResponseModel UpdateExportTemplateEntities(IEnumerable<Export_TemplateEntity> enumerable)
	{
		return _repository.UpdateExportTemplateEntities(enumerable);
	}

	public ResponseModel UpdateImportTemplateEntities(IEnumerable<ClientImportAttributeEntity> enumerable)
	{
		return _repository.UpdateImportTemplateEntities(enumerable);
	}

	public ResponseModel UpdateClientAttributeSearchEntities(IEnumerable<ClientAttributeSearchEntity> enumerable)
	{
		return _repository.UpdateClientAttributeSearchEntities(enumerable);
	}

	public ResponseModel UpdateLetterEntities(IEnumerable<Utility_LetterEntity> enumerable)
	{
		return _repository.UpdateLetterEntities(enumerable);
	}

	public ResponseModel UpdateClipboardGroupOptionEntities(IEnumerable<ClipboardGroupOptionEntity> enumerable)
	{
		return _repository.UpdateClipboardGroupOptionEntities(enumerable);
	}

	public ResponseModel UpdateClipboardOptionEntities(IEnumerable<ClipboardOptionEntity> enumerable)
	{
		return _repository.UpdateClipboardOptionEntities(enumerable);
	}

	public ResponseModel UploadFile(byte[] data, Guid fileId)
	{
		ResponseModel responseModel = new ResponseModel();
		if (_store.Save(data, fileId))
		{
			responseModel.Status = Status.Success;
		}
		else
		{
			responseModel.Status = Status.Fail;
		}
		return responseModel;
	}

	public ResponseModel DeleteAll(UserModel user)
	{
		_repository.DeleteAll(user);
		_store.DeleteAll();
		return new ResponseModel
		{
			Status = Status.Success
		};
	}

	public ResponseModel<UpdateToEnterModel> GetSyncDataToEnter(UserModel user, List<Guid> groupIds)
	{
		return _repository.GetSyncDataToEnter(user, groupIds);
	}

	public byte[] GetFile(Guid fileId)
	{
		return _store.GetFile(fileId);
	}
}
