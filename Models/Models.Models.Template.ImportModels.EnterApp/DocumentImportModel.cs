namespace Models.Models.Template.ImportModels.EnterApp;

public class DocumentImportModel
{
	public string Title { get; set; }

	public string FilePath { get; set; }

	public bool Show { get; set; }

	public bool IsPdf { get; set; }

	public string Color { get; set; }

	public string Note { get; set; }

	public byte[] FileData { get; set; }

	public int FromFileType { get; set; }

	public bool IsShowBreakLine { get; set; }

	public string FolderTitle { get; set; }

	public bool IsMultiPrint { get; set; }

	public string MultiPrintAssetCode { get; set; }
}
