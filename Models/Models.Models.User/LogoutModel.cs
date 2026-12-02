using System;

namespace Models.Models.User;

public class LogoutModel
{
	public Guid UserId { get; set; }

	public int SiteId { get; set; }

	public string Token { get; set; }
}
