using System;
using System.Collections.Generic;
using System.ServiceModel;
using Models.Models.Core;
using Models.Models.Template;

namespace Models.Interfaces.Template;

[ServiceContract]
public interface ITemplateAssetService
{
	[OperationContract]
	ResponseModel DeleteAssetCategory(UserModel user, Guid assetCategoryId);

	[OperationContract]
	List<AssetCategoryListItemModel> GetAssetCategories(UserModel user);

	[OperationContract]
	List<AssetCategoryListItemModel> GetAssetCategoriesByFolderId(UserModel user, Guid folderId);

	[OperationContract]
	ResponseModel CreateAssetCategory(UserModel user, AssetCategoryCreateModel model);

	[OperationContract]
	List<AssetAttributeViewModel> GetAssetAttributeByCatId(UserModel user, Guid assetCategoryId);

	[OperationContract]
	AssetCategoryEditModel GetUpdateAssetCategory(UserModel user, Guid assetCategoryId);

	[OperationContract]
	ResponseModel UpdateAssetCategory(UserModel user, AssetCategoryEditModel model);

	[OperationContract]
	List<TemplateAssetAttributeListItemModel> GetTemplateAssets(UserModel user, Guid folderId, Guid assetCategoryId);

	[OperationContract]
	ResponseModel CreateTemplateAssetAttribute(UserModel user, TemplateAssetAttributeCreateModel model);

	[OperationContract]
	TemplateAssetAttributeEditModel GetUpdateTemplateAssetAttribute(UserModel user, Guid templateAssetId);

	[OperationContract]
	ResponseModel UpdateAssetAttributeColor(UserModel user, FontAndColorUpdateModel model);

	[OperationContract]
	ResponseModel UpdateTemplateAssetAttribute(UserModel user, TemplateAssetAttributeEditModel model);

	[OperationContract]
	ResponseModel DeleteTemplateAssetAttribute(UserModel user, Guid templateAssetId);

	[OperationContract]
	ResponseModel UpdateTemplateAsset(UserModel user, TemplateAssetUpdateModel model);

	[OperationContract]
	TemplateAssetUpdateModel GetTemplateAsset(UserModel user, Guid folderId, Guid assetCategoryId);
}
