namespace Models.Models.Update;

public class CreateUpdateModel
{
	public string UpdateFolderPath { get; set; }

	public bool FolderAndDoc { get; set; }

	public bool FolderAndDocCanEdit { get; set; }

	public bool General { get; set; }

	public bool GeneralCanEdit { get; set; }

	public bool Branch { get; set; }

	public bool BranchCanEdit { get; set; }

	public bool Personal { get; set; }

	public bool PersonalCanEdit { get; set; }

	public bool ImExport { get; set; }

	public bool ImExportCanEdit { get; set; }

	public bool Clipboard { get; set; }

	public bool ClipboardCanEdit { get; set; }

	public bool QRCode { get; set; }

	public bool QRCodeCanEdit { get; set; }

	// Mẫu phương án/dự án (PA_Templates, PA_TemplateFolders).
	public bool PhuongAn { get; set; }

	public bool PhuongAnCanEdit { get; set; }

	public string UpdateVersion { get; set; }

	public string UpdateContent { get; set; }

	public string UpdateReport { get; set; }
}
