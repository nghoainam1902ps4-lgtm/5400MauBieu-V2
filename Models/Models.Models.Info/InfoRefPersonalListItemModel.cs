using System;
using Models.Attributes;
using Models.Interfaces.Core;

namespace Models.Models.Info;

public class InfoRefPersonalListItemModel : IListItem
{
	public Guid Id { get; set; }

	[Display("Tên dữ liệu")]
	public string Title { get; set; }

	[Display("Giá trị mặc định")]
	public string Default { get; set; }

	[Display("Vị trí")]
	public int Position { get; set; }

	public Guid? AttrReference { get; set; }
}
