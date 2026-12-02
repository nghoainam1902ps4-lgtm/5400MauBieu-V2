using System;
using Models.Attributes;

namespace Models.Models.Menu;

public class MenuListItemModel
{
	public Guid Id { get; set; }

	[Display("Tên menu")]
	public string Title { get; set; }

	[Display("Form name")]
	public string FormName { get; set; }
}
