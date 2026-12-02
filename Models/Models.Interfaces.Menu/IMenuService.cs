using System;
using System.Collections.Generic;
using System.ServiceModel;
using Models.Models.Core;
using Models.Models.Menu;

namespace Models.Interfaces.Menu;

[ServiceContract]
public interface IMenuService
{
	[OperationContract]
	List<MenuListItemModel> GetManageMenus(UserModel user);

	[OperationContract]
	ResponseModel CreateMenu(UserModel user, MenuCreateModel model);

	[OperationContract]
	MenuEditModel GetUpdateMenu(UserModel user, Guid menuId);

	[OperationContract]
	ResponseModel UpdateMenu(UserModel user, MenuEditModel model);

	[OperationContract]
	ResponseModel DeleteMenu(UserModel user, Guid id);

	[OperationContract]
	List<MenuModel> GetMenus(UserModel user);

	[OperationContract]
	List<MenuTreeItemModel> GetMenuWithPermissions(UserModel user);
}
