using System;

namespace Models.Models.Client.Export;

public class ImportRowAssetInfo
{
	public ImportRowAssetCategoryInfo Category { get; set; }

	public string ImportAssetName { get; set; }

	public Guid InAppAssetId { get; set; }

	public string InAppAssetName { get; set; }

	public int InAppAssetDataType { get; set; }
}
