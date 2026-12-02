using System;

namespace User.Domains.Models;

public class UserInfoModel
{
	public Guid Id { get; set; }

	public string FullName { get; set; }

	public string UserName { get; set; }

	public int SiteId { get; set; }

	public string Token { get; set; }

	public string RoleName { get; set; }

	public string BranchName { get; set; }

	public string[] Permissions { get; set; }

	public int BranchSiteId { get; set; }

	public UserInfoModel Clone()
	{
		return (UserInfoModel)MemberwiseClone();
	}
}
