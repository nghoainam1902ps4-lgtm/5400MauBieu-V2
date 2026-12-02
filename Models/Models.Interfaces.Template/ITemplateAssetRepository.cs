using System;
using System.Collections.Generic;
using Models.Models.Core;
using Models.Models.Template;

namespace Models.Interfaces.Template;

public interface ITemplateAssetRepository
{
	List<AssetCategoryListItemModel> GetAssetCategories(UserModel user);

	ResponseModel CreateAssetCategory(UserModel user, AssetCategoryCreateModel model);

	AssetCategoryEditModel GetUpdateAssetCategory(UserModel user, Guid assetCategoryId);

	ResponseModel UpdateAssetCategory(UserModel user, AssetCategoryEditModel model);

	ResponseModel DeleteAssetCategory(UserModel user, Guid assetCategoryId);

	ResponseModel DeleteTemplateAssetAttribute(UserModel user, Guid templateAssetId);

	List<TemplateAssetAttributeListItemModel> GetTemplateAssetAttributes(UserModel user, Guid folderId, Guid assetCategoryId);

	ResponseModel CreateTemplateAssetAttribute(UserModel user, TemplateAssetAttributeCreateModel model);

	List<AssetCategoryListItemModel> GetAssetCategoriesByFolderId(UserModel user, Guid folderId);

	TemplateAssetAttributeEditModel GetUpdateTemplateAssetAttribute(UserModel user, Guid templateAssetId);

	ResponseModel UpdateAssetAttributeColor(UserModel user, FontAndColorUpdateModel model);

	ResponseModel UpdateTemplateAssetAttribute(UserModel user, TemplateAssetAttributeEditModel model);

	ResponseModel UpdateTemplateAsset(UserModel user, TemplateAssetUpdateModel model);

	TemplateAssetUpdateModel GetTemplateAsset(UserModel user, Guid folderId, Guid assetCategoryId);

	List<AssetAttributeViewModel> GetAssetAttributeByCatId(UserModel user, Guid assetCategoryId);
}
