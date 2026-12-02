using System;
using System.Collections.Generic;
using System.ServiceModel;
using Models.Models.Client.Export;
using Models.Models.Core;
using Models.Models.Profile;

namespace Models.Interfaces.Profile;

[ServiceContract]
public interface IProfileService
{
	[OperationContract]
	ProfileShowTypeModel IsTemplateCategoryType(UserModel user, Guid folderTemplateId);

	[OperationContract]
	ProfileFolderTemplateModel GetFolderTemplate(UserModel user, Guid templateId);

	[OperationContract]
	bool IsAutoPrintFolderTemplate(UserModel user, Guid folderTemplateId);

	[OperationContract]
	ResponseModel SaveAutoPrintFolderTemplate(UserModel user, Guid folderTemplateId, bool isAutoPrint);

	[OperationContract]
	FolderInitInfoModel GetFolderInitInfo(UserModel user, Guid folderId);

	[OperationContract]
	List<ProfileAssetAttributeModel> GetAssetAttributes(UserModel user, Guid folderId, Guid assetCategoryId);

	[OperationContract]
	ResponseModel UpdateProfileClient(UserModel user, ProfileClientInfoModel clientInfo);

	[OperationContract]
	List<SearchResultItemModel> Search(UserModel user, IEnumerable<Guid> displayColumns, Guid templateId, Guid attributeId, string text, int searchType, int PageSize);

	[OperationContract]
	List<ProfileClientAssetSearchModel> SearchAsset(UserModel user, string text, Guid categoryId, List<Guid> displayColumns, Guid searchCondition);

	[OperationContract]
	ProfileClientInfoModel GetAsset(UserModel user, List<Guid> AssetIds);

	[OperationContract]
	List<AttributeModel> GetAllAttribute(UserModel user, Guid templateId);

	[OperationContract]
	ProfileClientInfoModel GetProfileClientInfo(UserModel user, Guid folderId, Guid clientId);

	[OperationContract]
	List<SearchConditionItemModel> GetSearchConditions(UserModel user, Guid templateId);

	[OperationContract]
	List<SearchConditionItemModel> GetFullSearchConditions(UserModel user);

	[OperationContract]
	ResponseModel CopyClient(UserModel user, Guid clientId, Guid newClientId);

	[OperationContract]
	List<SelectedProfileModel> GetProfileClient(UserModel user, Guid ClientId);

	[OperationContract]
	ClientInfoModel GetClientExport(UserModel user, Guid clientId);
}
