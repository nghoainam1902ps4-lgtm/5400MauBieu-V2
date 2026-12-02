using System.Collections.Generic;

namespace Models.Models.Main.ApcFree;

public class AssetItem_Config
{
	public int Id { get; set; }

	public int AssetTypeId { get; set; }

	public List<PiiRow> Properties { get; set; }

	public List<AssetTotalItem> AssetTotalItems { get; set; }

	public bool IsShow { get; set; }

	public AssetItem_Config()
	{
		Properties = new List<PiiRow>();
		AssetTotalItems = new List<AssetTotalItem>();
	}
}
