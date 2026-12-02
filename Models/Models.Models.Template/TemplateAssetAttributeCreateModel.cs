using System;
using Models.Attributes;

namespace Models.Models.Template;

public class TemplateAssetAttributeCreateModel
{
	public Guid Id { get; set; }

	public Guid FolderId { get; set; }

	public Guid CategoryId { get; set; }

	[Display("Tên dữ liệu")]
	public string AttributeName { get; set; }

	[Display("Loại dữ liệu")]
	public int DataType { get; set; }

	[Display("Công thức")]
	public string Formular { get; set; }

	[Display("Màu nền")]
	public string Color { get; set; }

	[Display("Hiển thị")]
	public bool IsShow { get; set; }

	[Display("Chọn tính tổng cộng")]
	public bool HasTotal { get; set; }

	[Display("Vị trí hiển thị")]
	public int Position { get; set; }

	[Display("Chuỗi mở rộng sau phần đọc chữ")]
	public string Extension { get; set; }

	public bool SkipPosition { get; set; }

	[Display("Màu chữ")]
	public string FontColor { get; set; }

	[Display("Tự động sửa văn bản")]
	public string AutoFormular { get; set; }

	public Guid? AttrReference { get; set; }
}
