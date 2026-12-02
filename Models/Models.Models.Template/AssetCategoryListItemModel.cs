using System;
using Models.Attributes;
using Models.Interfaces.Core;

namespace Models.Models.Template;

public class AssetCategoryListItemModel : IListItem
{
	public Guid Id { get; set; }

	[Display("Loại danh sách")]
	public string Title { get; set; }

	[Display("Mã danh sách")]
	public string Code { get; set; }

	public string FullTitle { get; set; }

	[Display("Vị trí")]
	public int Position { get; set; }

	public int UsingTotal { get; set; }
}
