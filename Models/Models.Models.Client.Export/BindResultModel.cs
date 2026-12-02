using System;

namespace Models.Models.Client.Export;

public class BindResultModel
{
	public string CategoryCode { get; set; }

	public string CategoryTitle { get; set; }

	public string AssetTitle { get; set; }

	public Guid AssetId { get; set; }

	public int AssetPosition { get; set; }

	public Guid AssetAttributeId { get; set; }

	public string AssetAttribute { get; set; }

	public string AssetAttributeValue { get; set; }
}
