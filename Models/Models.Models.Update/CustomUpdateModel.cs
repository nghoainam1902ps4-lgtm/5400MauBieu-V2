namespace Models.Models.Update;

public class CustomUpdateModel
{
	public bool FolderAndDoc { get; set; }

	public bool General { get; set; }

	public bool Branch { get; set; }

	public bool Personal { get; set; }

	public bool ImExport { get; set; }

	public bool Clipboard { get; set; }

	public bool QRCode { get; set; }

	// Mặc định true: file UpdateCustom.5491 ghi từ bản cũ không có trường này thì vẫn nhận nhóm Phương án.
	public bool PhuongAn { get; set; } = true;
}
