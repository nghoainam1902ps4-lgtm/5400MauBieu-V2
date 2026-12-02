using System;
using System.Collections.Generic;

namespace Models.Models.Main.ApcFree;

public class SheetItem
{
	public string Name { get; set; }

	public bool IsHide { get; set; }

	public List<GroupItemInSheet> Groups { get; set; }

	public DateTime? Modified { get; set; }

	public SheetItem()
	{
		Groups = new List<GroupItemInSheet>();
	}
}
