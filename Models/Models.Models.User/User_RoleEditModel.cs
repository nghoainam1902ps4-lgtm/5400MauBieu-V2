using System;
using System.Collections.Generic;
using Models.Attributes;

namespace Models.Models.User;

public class User_RoleEditModel
{
	public Guid Id { get; set; }

	[MustNotEmpty]
	[MinLength(50)]
	[Display("Tên quyền hạn")]
	public string Title { get; set; }

	public List<Guid> PermissionIds { get; set; }
}
