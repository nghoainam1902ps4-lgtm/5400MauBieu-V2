using System.Collections.Generic;

namespace Models.Models.Template.ImportModels.EnterApp;

public class ImportModel
{
	public FolderImportModel Folder { get; set; }

	public List<AssetCategoryImportModel> AssetCategories { get; set; }
}
