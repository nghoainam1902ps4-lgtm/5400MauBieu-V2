using System.Collections.Generic;

namespace Models.Models.Template.ImportModels.EnterApp;

public class AssetImportModel
{
	public string Code { get; set; }

	public bool IsShow { get; set; }

	public List<AssetAttributeImportModel> Attributes { get; set; }
}
