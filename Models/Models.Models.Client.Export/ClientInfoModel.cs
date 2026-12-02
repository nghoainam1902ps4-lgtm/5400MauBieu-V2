using System;
using System.Collections.Generic;

namespace Models.Models.Client.Export;

public class ClientInfoModel
{
	public Guid? ClientId { get; set; }

	public string Title { get; set; }

	public List<ClientPropertyValue> ClientAttributes { get; set; }

	public List<ClientAsset> ClientAssets { get; set; }
}
