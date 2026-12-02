using Models.Attributes;

namespace Models.Models.User;

public class User_ChangePassword
{
	[MinLength(5)]
	[MustNotEmpty]
	[Display("Mật khẩu hiện tại")]
	public string CurrentPassword { get; set; }

	[MinLength(5)]
	[MustNotEmpty]
	[NotContainSpace]
	[Display("Mật khẩu mới")]
	public string NewPassword { get; set; }

	[MinLength(5)]
	[MustNotEmpty]
	[NotContainSpace]
	[Compare("NewPassword")]
	[Display("Nhập lại mật khẩu mới")]
	public string ConfirmPassword { get; set; }
}
