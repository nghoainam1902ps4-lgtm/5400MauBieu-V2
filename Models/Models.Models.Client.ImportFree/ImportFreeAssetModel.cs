using System.Collections.Generic;

namespace Models.Models.Client.ImportFree;

public class ImportFreeAssetModel
{
	public string Title { get; set; }

	public string TypeName { get; set; }

	public int TypeId { get; set; }

	public bool IsSelect { get; set; }

	public List<ImportFreeAssetValueModel> Properties { get; set; }
}
