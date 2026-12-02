using System.Collections.Generic;
using Models.Models.Core;
using Models.Models.Menu;

namespace Models.Interfaces.Menu;

public interface IMenuRepository
{
	List<MenuListItemModel> GetManageMenus(UserModel user);

	ResponseModel CreateMenu(UserModel user, MenuCreateModel model);

	List<MenuModel> GetMenus(UserModel user);

	List<MenuTreeItemModel> GetMenuWithPermissions(UserModel user);
}
