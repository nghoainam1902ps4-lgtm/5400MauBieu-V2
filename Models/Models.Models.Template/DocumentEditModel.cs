using System;
using Models.Attributes;

namespace Models.Models.Template;

public class DocumentEditModel
{
	public Guid Id { get; set; }

	public string FileId { get; set; }

	[MustNotEmpty]
	[Display("Tên biểu mẫu")]
	public string Title { get; set; }

	[Display("Tên file")]
	public string FileName { get; set; }

	public byte[] FileData { get; set; }

	[Display("Hiển thị")]
	public bool Show { get; set; }

	[Display("Vị trí hiển thị")]
	public int Position { get; set; }

	[Display("Hiển thị dạng PDF?")]
	public bool IsPdf { get; set; }

	[Display("Lựa chọn từ Server?")]
	public int FromFileType { get; set; }

	[Display("Màu chữ")]
	public string Color { get; set; }

	[Display("Ghi chú")]
	public string Note { get; set; }

	public bool HasChangedFile { get; set; }

	public bool IsShowBreakLine { get; set; }

	public bool IsMultiPrint { get; set; }

	public string MultiPrintAssetCode { get; set; }
}
