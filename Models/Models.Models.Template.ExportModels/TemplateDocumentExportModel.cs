using Newtonsoft.Json;

namespace Models.Models.Template.ExportModels;

public class TemplateDocumentExportModel
{
	[JsonIgnore]
	public string FileId { get; set; }

	public string ButtonName { get; set; }

	public string FileName { get; set; }

	public bool IsPdf { get; set; }

	public bool IsShow { get; set; }

	public string Color { get; set; }

	public string Note { get; set; }

	public int? Position { get; set; }

	public int FromFileType { get; set; }

	public bool IsShowBreakLine { get; set; }

	public string FolderTitle { get; set; }

	public bool IsMultiPrint { get; set; }

	public string MultiPrintAssetCode { get; set; }
}
