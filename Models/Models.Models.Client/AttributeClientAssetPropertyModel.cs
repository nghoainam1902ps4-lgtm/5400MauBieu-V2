using System;

namespace Models.Models.Client;

public class AttributeClientAssetPropertyModel
{
	public Guid AssetId { get; set; }

	public Guid? ClientAssetAttributeId { get; set; }

	public int AttributePosition { get; set; }

	public string Property { get; set; }

	public string Value { get; set; }
}
