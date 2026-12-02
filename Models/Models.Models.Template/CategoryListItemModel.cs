using System;
using Models.Attributes;
using Models.Interfaces.Core;

namespace Models.Models.Template;

public class CategoryListItemModel : IListItem
{
	public Guid Id { get; set; }

	[Display("Tên nhóm hồ sơ")]
	public string Title { get; set; }

	[Display("Tên Menu")]
	public string Group { get; set; }

	[Display("Hiển thị")]
	public bool Show { get; set; }

	[Display("Vị trí")]
	public int Position { get; set; }

	public bool IsShowBreakLine { get; set; }
	 public string ImgMenu { get; set; }
}
