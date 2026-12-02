using System;
using Models.Attributes;
using Models.Interfaces.Core;

namespace Models.Models.Template;

public class AttributeListItemModel : IListItem
{
	public Guid Id { get; set; }

	[Display("Tên dữ liệu")]
	public string AttributeName { get; set; }

	[Display("Loại dữ liệu")]
	public string DataType { get; set; }

	public int DataTypeInt { get; set; }

	[Display("Công thức")]
	public string Formular { get; set; }

	[Display("Màu")]
	public string Color { get; set; }

	[Display("Hiển thị")]
	public bool IsShow { get; set; }

	[Display("Là khóa chính?")]
	public bool IsPrimary { get; set; }

	[Display("Vị trí")]
	public int Position { get; set; }

	public bool CanSearch { get; set; }

	[Display("Màu chữ")]
	public string FontColor { get; set; }

	public string AutoFormular { get; set; }

	public Guid? AttrReference { get; set; }
}
