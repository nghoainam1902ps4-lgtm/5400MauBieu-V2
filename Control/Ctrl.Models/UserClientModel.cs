using System;

namespace Controls.Models;

public class UserClientModel
{
	public Guid Id { get; set; }

	public int SiteId { get; set; }

	public string UserName { get; set; }

	public string FullName { get; set; }

	public string Token { get; set; }

	public string[] Permissions { get; set; }
}
