using System.Collections.Generic;

namespace Models.Models.Main.ApcFree;

public class DatabaseAssetType
{
	public bool IsClientUpdated { get; set; }

	public bool IsConfigUpdated { get; set; }

	public List<AssetType> AssetTypes { get; set; }
}
