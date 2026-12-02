namespace Models.Models.Template.ExportModels;

public class TemplateAttributeExportModel
{
	public string Title { get; set; }

	public int DataType { get; set; }

	public string Color { get; set; }

	public string Formular { get; set; }

	public bool IsSearch { get; set; }

	public bool IsShow { get; set; }

	public int Position { get; set; }

	public string FontColor { get; set; }

	public bool IsPrimary { get; set; }

	public string AutoFormular { get; set; }

	public string AttrReferenceName { get; set; }
}
