namespace Models.Models.Template.ImportModels.EnterApp;

public class AssetAttributeImportModel
{
	public string Name { get; set; }

	public int DataType { get; set; }

	public string Formular { get; set; }

	public int? Color { get; set; }

	public bool IsShow { get; set; }

	public bool ShowTotal { get; set; }

	public string TotalExt { get; set; }

	public string AutoFormular { get; set; }

	public int Position { get; set; }

	public int? FontColor { get; set; }

	public string AttrReferenceName { get; set; }
}
