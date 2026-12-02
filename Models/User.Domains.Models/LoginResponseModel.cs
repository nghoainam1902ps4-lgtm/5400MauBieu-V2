namespace User.Domains.Models;

public class LoginResponseModel
{
	public int Status { get; set; }

	public string Message { get; set; }

	public UserInfoModel User { get; set; }
}
