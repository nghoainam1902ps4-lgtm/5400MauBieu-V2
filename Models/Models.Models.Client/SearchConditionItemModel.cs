using System;

namespace Models.Models.Client;

public class SearchConditionItemModel
{
	public bool Checked { get; set; }

	public Guid Id { get; set; }

	public string Title { get; set; }

	public int UsedCount { get; set; }
}
