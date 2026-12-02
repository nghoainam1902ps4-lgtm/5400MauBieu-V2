using System.Collections.Generic;

namespace Models.Models.Template.ImportModels.EnterApp;

public class FolderImportModel
{
	public string Title { get; set; }

	public bool IsShowAssetButton { get; set; }

	public bool IsShowProjectButton { get; set; }

	public bool IsShow { get; set; }

	public List<AttributeImportModel> Attributes { get; set; }

	public List<DocumentImportModel> Documents { get; set; }

	public List<AssetImportModel> Assets { get; set; }

	public int? Position { get; set; }

	public bool IsShowBreakLine { get; set; }
}
