using System;
using System.Collections.Generic;

namespace Models.Models.User;

public class PermissonTreeItemModel
{
	public string Title { get; set; }

	public Guid? PermissionId { get; set; }

	public List<PermissonTreeItemModel> SubMenus { get; set; }
}
