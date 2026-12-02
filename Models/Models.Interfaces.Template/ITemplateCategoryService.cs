using System;
using System.Collections.Generic;
using System.ServiceModel;
using Models.Models.Core;
using Models.Models.Template;

namespace Models.Interfaces.Template;

[ServiceContract]
public interface ITemplateCategoryService
{
	[OperationContract]
	List<TemplateGroupListItemModel> GetGroups(UserModel user);

	[OperationContract]
	List<CategoryListItemModel> GetCategories(UserModel user, Guid id);

	[OperationContract]
	ResponseModel<Guid> CreateCategory(UserModel user, CategoryCreateModel model);

	[OperationContract]
	CategoryEditModel GetUpdateCategory(UserModel user, Guid id);

	[OperationContract]
	ResponseModel UpdateCategory(UserModel user, CategoryEditModel model);

	[OperationContract]
	ResponseModel DeleteCategory(UserModel user, Guid id);

	[OperationContract]
	TemplateGroupListItemModel GetGroup(UserModel user, Guid groupId);
}
