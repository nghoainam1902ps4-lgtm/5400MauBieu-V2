using System;
using System.Collections.Generic;
using Models.Models.Core;
using Models.Models.Template;

namespace Models.Interfaces.Template;

public interface ITemplateCategoryRepository
{
	List<TemplateGroupListItemModel> GetGroups(UserModel user);

	TemplateGroupListItemModel GetGroup(UserModel user, Guid groupId);

	List<CategoryListItemModel> GetCategories(UserModel user, Guid id);

	ResponseModel<Guid> CreateCategory(UserModel user, CategoryCreateModel model);

	CategoryEditModel GetUpdateCategory(UserModel user, Guid id);

	ResponseModel UpdateCategory(UserModel user, CategoryEditModel model);

	ResponseModel DeleteCategory(UserModel user, Guid id);
}
