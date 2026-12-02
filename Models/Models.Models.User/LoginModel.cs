using Models.Attributes;

namespace Models.Models.User;

public class LoginModel
{
	[MustNotEmpty]
	[Display("Tên đăng nhập")]
	public string UserName { get; set; }

	[MustNotEmpty]
	[Display("Mật khẩu")]
	public string Password { get; set; }

	public int SiteId { get; set; }
}
