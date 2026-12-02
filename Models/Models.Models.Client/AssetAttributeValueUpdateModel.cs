using System;

namespace Models.Models.Client;

public class AssetAttributeValueUpdateModel
{
	public Guid AttributeId { get; set; }

	public string Key { get; set; }

	public string Value { get; set; }
}
