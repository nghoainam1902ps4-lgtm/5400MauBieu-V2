using System;
using Models.Attributes;
using Models.Interfaces.Core;

namespace Models.Models.Utility;

public class LetterListItemModel : IListItem
{
	public Guid Id { get; set; }

	public string FileId { get; set; }

	[Display("Tên mẫu biểu")]
	public string Title { get; set; }

	[Display("Tên biểu mẫu")]
	public string FileName { get; set; }

	[Display("Hiển thị")]
	public bool Show { get; set; }

	[Display("Vị trí")]
	public int Position { get; set; }

	public string Note { get; set; }
}
