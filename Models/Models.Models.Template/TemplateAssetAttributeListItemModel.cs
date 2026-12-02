using System;
using Models.Attributes;
using Models.Interfaces.Core;

namespace Models.Models.Template;

public class TemplateAssetAttributeListItemModel : IListItem
{
	public Guid Id { get; set; }

	[Display("Tên dữ liệu")]
	public string AttributeName { get; set; }

	[Display("Loại dữ liệu")]
	public string DataTypeDesc { get; set; }

	[Display("Công thức")]
	public string Formular { get; set; }

	[Display("Màu")]
	public string Color { get; set; }

	[Display("Hiển thị")]
	public bool Show { get; set; }

	[Display("Vị trí")]
	public int Position { get; set; }

	public bool ShowTotal { get; set; }

	public string TotalExt { get; set; }

	public int DataType { get; set; }

	[Display("Màu chữ")]
	public string FontColor { get; set; }

	public string AutoFormular { get; set; }

	public Guid? AttrReference { get; set; }
}
