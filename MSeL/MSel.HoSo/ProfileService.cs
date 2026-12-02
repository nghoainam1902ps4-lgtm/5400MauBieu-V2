using System;
using System.Collections.Generic;
using Models.Enums;
using Models.Helpers;
using Models.Interfaces.Client;
using Models.Interfaces.Profile;
using Models.Models.Client.Export;
using Models.Models.Core;
using Models.Models.Profile;
using Models.ResourceFiles.Messages;

namespace MSel.HoSo;

public class ProfileService : SecurityService, IProfileService
{
	private IClientRepository _clientRepository;

	private IProfileRepository _profileRepository;

	public ProfileService(IProfileRepository profileRepository, IClientRepository clientRepository)
	{
		_clientRepository = clientRepository;
		_profileRepository = profileRepository;
	}

	public ProfileShowTypeModel IsTemplateCategoryType(UserModel user, Guid folderTemplateId)
	{
		return _profileRepository.IsTemplateCategoryType(user, folderTemplateId);
	}

	public ProfileFolderTemplateModel GetFolderTemplate(UserModel user, Guid folderTemplateId)
	{
		return _profileRepository.GetFolderTemplate(user, folderTemplateId);
	}

	public bool IsAutoPrintFolderTemplate(UserModel user, Guid folderTemplateId)
	{
		return _profileRepository.IsAutoPrintFolderTemplate(user, folderTemplateId);
	}

	public ResponseModel SaveAutoPrintFolderTemplate(UserModel user, Guid folderTemplateId, bool isAutoPrint)
	{
		return _profileRepository.SaveAutoPrintFolderTemplate(user, folderTemplateId, isAutoPrint);
	}

	public FolderInitInfoModel GetFolderInitInfo(UserModel user, Guid folderId)
	{
		return _profileRepository.GetFolderInitInfo(user, folderId);
	}

	public List<ProfileAssetAttributeModel> GetAssetAttributes(UserModel user, Guid folderId, Guid assetCategoryId)
	{
		return _profileRepository.GetAssetAttributes(user, folderId, assetCategoryId);
	}

	public ResponseModel UpdateProfileClient(UserModel user, ProfileClientInfoModel clientInfo)
	{
		ResponseModel responseModel = new ResponseModel();
		foreach (ProfileClientPropertyModel property in clientInfo.Properties)
		{
			ValidationResult validationResult = ValidateHelper.Validate(property);
			if (!validationResult.IsValid)
			{
				responseModel.Status = Status.Fail;
				responseModel.Message = "[" + property.Key + "]\n" + validationResult.ErrorMessage;
				return responseModel;
			}
		}
		if (clientInfo.AssetCategories.Count > 0)
		{
			foreach (ProfileClientAssetCategoryModel assetCategory in clientInfo.AssetCategories)
			{
				foreach (ProfileClientAssetModel clientAsset in assetCategory.ClientAssets)
				{
					foreach (ProfileClientAssetPropertyModel property2 in clientAsset.Properties)
					{
						ValidationResult validationResult2 = ValidateHelper.Validate(property2);
						if (!validationResult2.IsValid)
						{
							responseModel.Status = Status.Fail;
							responseModel.Message = "[" + property2.Key + "]\n" + validationResult2.ErrorMessage;
							return responseModel;
						}
					}
				}
			}
		}
		responseModel.Status = Status.Success;
		responseModel.Message = Res_Messages.UpdateSuccess;
		responseModel.Data = _profileRepository.UpdateProfileClient(user, clientInfo);
		return responseModel;
	}

	public List<SearchResultItemModel> Search(UserModel user, IEnumerable<Guid> displayColumns, Guid templateId, Guid attributeId, string text, int searchType, int PageSize)
	{
		return _profileRepository.Search(user, displayColumns, templateId, attributeId, text, searchType, PageSize);
	}

	public List<ProfileClientAssetSearchModel> SearchAsset(UserModel user, string text, Guid categoryId, List<Guid> displayColumns, Guid searchCondition)
	{
		return _profileRepository.SearchAsset(user, text, categoryId, displayColumns, searchCondition);
	}

	public ProfileClientInfoModel GetAsset(UserModel user, List<Guid> AssetIds)
	{
		return _profileRepository.GetAsset(user, AssetIds);
	}

	public ProfileClientInfoModel GetProfileClientInfo(UserModel user, Guid folderId, Guid clientId)
	{
		return _profileRepository.GetProfileClientInfo(user, folderId, clientId);
	}

	public List<SearchConditionItemModel> GetSearchConditions(UserModel user, Guid templateId)
	{
		return _profileRepository.GetSearchConditions(user, templateId);
	}

	public List<SearchConditionItemModel> GetFullSearchConditions(UserModel user)
	{
		return _profileRepository.GetFullSearchConditions(user);
	}

	public ResponseModel CopyClient(UserModel user, Guid clientId, Guid newClientId)
	{
		return _profileRepository.CopyClient(user, clientId, newClientId);
	}

	public List<SelectedProfileModel> GetProfileClient(UserModel user, Guid ClientId)
	{
		return _profileRepository.GetProfileClient(user, ClientId);
	}

	public ClientInfoModel GetClientExport(UserModel user, Guid clientId)
	{
		return _clientRepository.GetClientExport(user, clientId);
	}

	public List<AttributeModel> GetAllAttribute(UserModel user, Guid templateId)
	{
		return _profileRepository.GetAllAttribute(user, templateId);
	}
}
