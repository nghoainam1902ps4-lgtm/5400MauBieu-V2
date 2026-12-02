using Models.Attributes;

namespace Models.Models.Main;

public class SetupAdminUserModel
{
	[MustNotEmpty]
	[MinLength(5)]
	[Display("Tên đăng nhập")]
	public string UserName { get; set; }

	[MustNotEmpty]
	[MinLength(5)]
	[Display("Mật khẩu")]
	public string Password { get; set; }

	[MustNotEmpty]
	[MinLength(5)]
	[NotContainSpace]
	[Compare("Password")]
	[Display("Nhập lại mật khẩu")]
	public string ConfirmPassword { get; set; }
}
