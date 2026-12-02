using Models.Attributes;

namespace Models.Models.User;

public class User_ResetPassword
{
	[MustNotEmpty]
	[Display("Tên đăng nhập")]
	public string UserName { get; set; }

	[MustNotEmpty]
	[MinLength(5)]
	[NotContainSpace]
	[Display("Mật khẩu")]
	public string Password { get; set; }
}
