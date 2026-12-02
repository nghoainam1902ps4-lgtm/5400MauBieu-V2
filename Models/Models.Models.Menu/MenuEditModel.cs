using System;
using Models.Attributes;

namespace Models.Models.Menu;

public class MenuEditModel
{
	public Guid Id { get; set; }

	[MustNotEmpty]
	[Display("Tên menu")]
	public string Title { get; set; }

	[Display("Name")]
	public string Name { get; set; }

	[Display("Form")]
	public bool FormName { get; set; }

	[Display("Menu cha")]
	public Guid? ParentId { get; set; }

	[Display("Sắp xếp")]
	public int Position { get; set; }
}
