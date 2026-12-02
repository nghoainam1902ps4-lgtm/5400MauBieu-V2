using System.Collections.Generic;

namespace Models.Models.Client;

public class ImportPreviewModel
{
	public int ClientCount { get; set; }

	public List<string> ImportGeneralColumns { get; set; }

	public List<ImportAssetCategory> ImportAssetCategories { get; set; }

	public List<string> ImportAssetAttributes { get; set; }
}
