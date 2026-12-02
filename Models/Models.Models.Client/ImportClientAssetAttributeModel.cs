using System;
using Models.Attributes;

namespace Models.Models.Client;

public class ImportClientAssetAttributeModel
{
	public Guid AssetAttributeId { get; set; }

	public string Key { get; set; }

	[MustNotEmpty]
	public string Value { get; set; }
}
