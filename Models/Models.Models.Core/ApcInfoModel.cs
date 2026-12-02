using System;

namespace Models.Models.Core;

public class ApcInfoModel
{
	public bool IsTrial { get; set; }

	public int Days { get; set; }

	public string ClientInfo { get; set; }

	public int UserNumber { get; set; }

	public DateTime Created { get; set; }
}
