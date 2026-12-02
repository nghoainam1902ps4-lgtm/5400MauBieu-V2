using System;
using Models.Attributes;

namespace Models.Models.Profile;

public class ProfileClientPropertyModel
{
	public int RowIndex { get; set; }

	public Guid PropertyId { get; set; }

	public string Key { get; set; }

	[MaxLength(5000)]
	[Display("Dữ liệu")]
	public string Value { get; set; }
}
