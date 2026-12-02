using System.Collections.Generic;

namespace Models.Models.Template.ExportModels;

public class TemplateProfileExportModel
{
	public bool IsApcEnter { get; set; }

	public string Title { get; set; }

	public bool IsShowAssetButton { get; set; }

	public bool IsShowProjectButton { get; set; }

	public bool IsShow { get; set; }

	public int? Position { get; set; }

	public List<TemplateAttributeExportModel> Attributes { get; set; }

	public List<TemplateDocumentExportModel> Documents { get; set; }

	public List<AssetCategory> AssetCategories { get; set; }
}
