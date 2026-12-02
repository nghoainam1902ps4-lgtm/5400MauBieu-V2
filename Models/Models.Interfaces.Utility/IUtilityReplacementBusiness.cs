using System;
using System.Collections.Generic;
using Models.Interfaces.Core;
using Models.Models.Core;
using Models.Models.Template;
using Models.Models.Utility;

namespace Models.Interfaces.Utility;

public interface IUtilityReplacementBusiness
{
	void Init(IFormOwner owner);

	List<TemplateGroupListItemModel> GetGroups(UserModel user);

	List<CategoryListItemModel> GetCategories(UserModel user, Guid groupId);

	List<FolderListItemModel> GetFolders(UserModel user, Guid groupId, Guid categoryId);

	void Preview(UserModel user, TemplateGroupListItemModel group, CategoryListItemModel category, FolderListItemModel folder, string textSearch, Action<Replacement_PreviewModel> report, Action<ResponseModel> complete);

	void ProcessReplacement(UserModel user, List<string> ids, string oldText, string newText, Action<Replacement_ItemInfoModel> report, Action<ResponseModel> complete);

	bool IsRuning();

	void Stop();
}
