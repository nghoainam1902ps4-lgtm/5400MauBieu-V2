using System;
using System.Collections.Generic;

namespace Models.Models.Client;

public class AssetProfileUpdateModel
{
	public Guid AssetId { get; set; }

	public int Position { get; set; }

	public List<AssetAttributeValueUpdateModel> Property { get; set; }
}
