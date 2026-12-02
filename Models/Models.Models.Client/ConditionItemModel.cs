using System;
using System.ComponentModel;

namespace Models.Models.Client;

public class ConditionItemModel
{
	public bool Checked { get; set; }

	[Browsable(false)]
	public bool IsDisplay { get; set; }

	[Browsable(false)]
	public Guid Id { get; set; }

	public string Title { get; set; }

	[Browsable(false)]
	public int UsedCount { get; set; }
}
