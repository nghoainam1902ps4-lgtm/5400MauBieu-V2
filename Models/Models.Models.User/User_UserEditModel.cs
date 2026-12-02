using System;
using System.Collections.Generic;
using Models.Attributes;

namespace Models.Models.User;

public class User_UserEditModel
{
	public Guid Id { get; set; }

	[MinLength(5)]
	[MustNotEmpty]
	[Display("Tên đăng nhập")]
	public string UserName { get; set; }

	[Display("Quyền hạn")]
	public Guid RoleId { get; set; }

	[Display("Hoạt động")]
	public bool IsActive { get; set; }

	public List<User_UserInfoModel> UserInfo { get; set; }

	public List<User_GeneralInfoModel> GeneralInfo { get; set; }
}
