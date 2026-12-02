using System.Collections.Generic;

namespace Models.Models.Main.ApcFree;

public class Data
{
	public List<ClientAttribute> ClienAttributes { get; set; }

	public List<string[]> CommonAttributes { get; set; }

	public List<SheetItem> Sheets { get; set; }

	public List<PiiRow> PayInSlipProperties { get; set; }

	public string PayInSlipTotalColumnName { get; set; }

	public DatabaseAssetType AssetTypes { get; set; }

	public FindingManage FindingManager { get; set; }
}
