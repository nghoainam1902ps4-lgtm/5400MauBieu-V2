using System;
using System.Collections.Generic;
using Models.Enums;
using Models.Helpers;
using Models.Interfaces.Template;
using Models.Models.Core;
using Models.Models.Template;

namespace MSel.Template;

public class TemplateAssetService : SecurityService, ITemplateAssetService
{
	private ITemplateAssetRepository _assetRepository;

	public TemplateAssetService(ITemplateAssetRepository assetRepository)
	{
		_assetRepository = assetRepository;
	}

	public List<AssetCategoryListItemModel> GetAssetCategories(UserModel user)
	{
		return _assetRepository.GetAssetCategories(user);
	}

	public List<AssetCategoryListItemModel> GetAssetCategoriesByFolderId(UserModel user, Guid folderId)
	{
		return _assetRepository.GetAssetCategoriesByFolderId(user, folderId);
	}

	public ResponseModel CreateAssetCategory(UserModel user, AssetCategoryCreateModel model)
	{
		ResponseModel responseModel = new ResponseModel(Status.Success);
		ValidationResult validationResult = ValidateHelper.Validate(model);
		if (validationResult.IsValid)
		{
			responseModel = _assetRepository.CreateAssetCategory(user, model);
		}
		else
		{
			responseModel.Status = Status.Fail;
			responseModel.Message = validationResult.ErrorMessage;
		}
		return responseModel;
	}

	public AssetCategoryEditModel GetUpdateAssetCategory(UserModel user, Guid assetCategoryId)
	{
		return _assetRepository.GetUpdateAssetCategory(user, assetCategoryId);
	}

	public ResponseModel UpdateAssetCategory(UserModel user, AssetCategoryEditModel model)
	{
		ResponseModel responseModel = new ResponseModel(Status.Success);
		ValidationResult validationResult = ValidateHelper.Validate(model);
		if (validationResult.IsValid)
		{
			responseModel = _assetRepository.UpdateAssetCategory(user, model);
		}
		else
		{
			responseModel.Status = Status.Fail;
			responseModel.Message = validationResult.ErrorMessage;
		}
		return responseModel;
	}

	public ResponseModel DeleteAssetCategory(UserModel user, Guid assetCategoryId)
	{
		return _assetRepository.DeleteAssetCategory(user, assetCategoryId);
	}

	public List<TemplateAssetAttributeListItemModel> GetTemplateAssets(UserModel user, Guid folderId, Guid assetCategoryId)
	{
		return _assetRepository.GetTemplateAssetAttributes(user, folderId, assetCategoryId);
	}

	public ResponseModel CreateTemplateAssetAttribute(UserModel user, TemplateAssetAttributeCreateModel model)
	{
		ResponseModel responseModel = new ResponseModel(Status.Success);
		ValidationResult validationResult = ValidateHelper.Validate(model);
		if (validationResult.IsValid)
		{
			responseModel = _assetRepository.CreateTemplateAssetAttribute(user, model);
		}
		else
		{
			responseModel.Status = Status.Fail;
			responseModel.Message = validationResult.ErrorMessage;
		}
		return responseModel;
	}

	public TemplateAssetAttributeEditModel GetUpdateTemplateAssetAttribute(UserModel user, Guid templateAssetId)
	{
		return _assetRepository.GetUpdateTemplateAssetAttribute(user, templateAssetId);
	}

	public ResponseModel UpdateAssetAttributeColor(UserModel user, FontAndColorUpdateModel model)
	{
		return _assetRepository.UpdateAssetAttributeColor(user, model);
	}

	public ResponseModel UpdateTemplateAssetAttribute(UserModel user, TemplateAssetAttributeEditModel model)
	{
		ResponseModel responseModel = new ResponseModel(Status.Success);
		ValidationResult validationResult = ValidateHelper.Validate(model);
		if (validationResult.IsValid)
		{
			responseModel = _assetRepository.UpdateTemplateAssetAttribute(user, model);
		}
		else
		{
			responseModel.Status = Status.Fail;
			responseModel.Message = validationResult.ErrorMessage;
		}
		return responseModel;
	}

	public ResponseModel DeleteTemplateAssetAttribute(UserModel user, Guid templateAssetId)
	{
		return _assetRepository.DeleteTemplateAssetAttribute(user, templateAssetId);
	}

	public ResponseModel UpdateTemplateAsset(UserModel user, TemplateAssetUpdateModel model)
	{
		ResponseModel responseModel = new ResponseModel();
		ValidationResult validationResult = ValidateHelper.Validate(model);
		if (validationResult.IsValid)
		{
			return _assetRepository.UpdateTemplateAsset(user, model);
		}
		responseModel.Status = Status.Fail;
		responseModel.Message = validationResult.ErrorMessage;
		return responseModel;
	}

	public TemplateAssetUpdateModel GetTemplateAsset(UserModel user, Guid folderId, Guid assetCategoryId)
	{
		return _assetRepository.GetTemplateAsset(user, folderId, assetCategoryId);
	}

	public List<AssetAttributeViewModel> GetAssetAttributeByCatId(UserModel user, Guid assetCategoryId)
	{
		return _assetRepository.GetAssetAttributeByCatId(user, assetCategoryId);
	}
}
