using System;

namespace Models.Models.User;

public class UserListItemModel
{
	public Guid Id { get; set; }

	public string FullName { get; set; }

	public string UserName { get; set; }

	public string Role { get; set; }

	public bool? IsLocked { get; set; }
}
