using System;
using Models.Attributes;
using Models.Interfaces.Core;

namespace Models.Models.Template;

public class DocumentListItemModel : IListItem
{
	public Guid Id { get; set; }

	public string FileId { get; set; }

	[Display("Tên biểu mẫu")]
	public string Title { get; set; }

	[Display("Tên file")]
	public string FileName { get; set; }

	[Display("Hiển thị")]
	public bool? Show { get; set; }

	[Display("Vị trí")]
	public int Position { get; set; }

	[Display("Màu nền")]
	public string Color { get; set; }

	[Display("Lựa chọn từ Server?")]
	public int FromFileType { get; set; }

	public bool? IsPdf { get; set; }

	public string Note { get; set; }

	public string FolderTitle { get; set; }

	public bool IsMultiPrint { get; set; }

	public string MultiPrintAssetCode { get; set; }
}
