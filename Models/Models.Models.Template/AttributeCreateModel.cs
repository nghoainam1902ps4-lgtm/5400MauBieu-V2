using System;
using Models.Attributes;

namespace Models.Models.Template;

public class AttributeCreateModel
{
	public Guid FolderId { get; set; }

	[MustNotEmpty]
	[Display("Tên dữ liệu")]
	public string AttributeName { get; set; }

	[Display("Kiểu dữ liệu")]
	public int DataType { get; set; }

	[Display("Công thức")]
	public string Formular { get; set; }

	[Display("Màu nền")]
	public string Color { get; set; }

	[Display("Hiển thị")]
	public bool IsShow { get; set; }

	[Display("Bắt buộc nhập")]
	public bool IsPrimary { get; set; }

	[Display("Cho phép tìm kiếm")]
	public bool IsSearch { get; set; }

	[Display("Vị trí hiển thị")]
	public int Position { get; set; }

	public bool SkipPosition { get; set; }

	[Display("Màu chữ")]
	public string FontColor { get; set; }

	[Display("Tự động sửa văn bản")]
	public string AutoFormular { get; set; }

	[Display("Dữ liệu liên kết")]
	public Guid? AttrReference { get; set; }
}
