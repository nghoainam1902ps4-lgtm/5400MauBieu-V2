using System;

namespace Models.Models.Client.Export;

public class AssetExportItem
{
	public Guid Id { get; set; }

	public string CategoryCode { get; set; }

	public string CategoryTitle { get; set; }

	public string AttributeTitle { get; set; }

	public Guid CategoryId { get; set; }

	public string Title { get; set; }
}
