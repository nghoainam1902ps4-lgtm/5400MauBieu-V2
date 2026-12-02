using System;
using System.Collections.Generic;

namespace Models.Models.Menu;

public class MenuTreeItemModel
{
	public string Title { get; set; }

	public Guid? PermissionId { get; set; }

	public List<MenuTreeItemModel> SubMenus { get; set; }
}
