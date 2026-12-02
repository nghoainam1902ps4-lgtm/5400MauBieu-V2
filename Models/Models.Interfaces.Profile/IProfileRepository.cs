using System;
using System.Collections.Generic;
using Models.Models.Core;
using Models.Models.Profile;

namespace Models.Interfaces.Profile;

public interface IProfileRepository
{
	ProfileShowTypeModel IsTemplateCategoryType(UserModel user, Guid folderTemplateId);

	ProfileFolderTemplateModel GetFolderTemplate(UserModel user, Guid folderTemplateId);

	bool IsAutoPrintFolderTemplate(UserModel user, Guid folderTemplateId);

	ResponseModel SaveAutoPrintFolderTemplate(UserModel user, Guid folderTemplateId, bool isAutoPrint);

	FolderInitInfoModel GetFolderInitInfo(UserModel user, Guid folderId);

	List<ProfileAssetAttributeModel> GetAssetAttributes(UserModel user, Guid folderId, Guid assetCategoryId);

	List<SearchResultItemModel> Search(UserModel user, IEnumerable<Guid> displayColumns, Guid templateId, Guid attributeId, string text, int searchType, int PageSize);

	List<ProfileClientAssetSearchModel> SearchAsset(UserModel user, string text, Guid categoryId, List<Guid> displayColumns, Guid searchCondition);

	ProfileClientInfoModel GetAsset(UserModel user, List<Guid> AssetIds);

	Guid UpdateProfileClient(UserModel user, ProfileClientInfoModel clientInfo);

	ProfileClientInfoModel GetProfileClientInfo(UserModel user, Guid folderId, Guid clientId);

	List<SearchConditionItemModel> GetSearchConditions(UserModel user, Guid folderId);

	List<SearchConditionItemModel> GetFullSearchConditions(UserModel user);

	ResponseModel CopyClient(UserModel user, Guid clientId, Guid newClientId);

	List<SelectedProfileModel> GetProfileClient(UserModel user, Guid clientId);

	List<AttributeModel> GetAllAttribute(UserModel user, Guid templateId);
}
