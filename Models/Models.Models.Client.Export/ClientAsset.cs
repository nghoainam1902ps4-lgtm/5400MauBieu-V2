using System.Collections.Generic;

namespace Models.Models.Client.Export;

public class ClientAsset
{
	public string Title { get; set; }

	public string Code { get; set; }

	public string ChangedTitle { get; set; }

	public List<ClientPropertyValue> AssetProperties { get; set; }
}
