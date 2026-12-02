using System.Collections.Generic;

namespace Models.Models.Template.ExportModels;

public class AssetCategory
{
	public string Category { get; set; }

	public string Code { get; set; }

	public bool IsShow { get; set; }

	public List<TemplateAssetExportModel> Attributes { get; set; }
}
