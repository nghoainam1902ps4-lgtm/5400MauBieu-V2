using System;
using System.Collections.Generic;

namespace Models.Models.Client;

public class ClientAssetItemListModel
{
	public string Title { get; set; }

	public Guid AssetId { get; set; }

	public List<AttributeClientAssetPropertyModel> Attributes { get; set; }
}
