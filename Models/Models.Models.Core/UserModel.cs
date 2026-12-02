using System;

namespace Models.Models.Core;

public class UserModel
{
	public Guid Id { get; set; }

	public int SiteId { get; set; }

	public int BranchSiteId { get; set; }

	public string Username { get; set; }

	public string Token { get; set; }
}
