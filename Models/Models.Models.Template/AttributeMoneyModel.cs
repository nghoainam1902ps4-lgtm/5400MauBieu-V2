using System;
using Models.Attributes;

namespace Models.Models.Template;

public class AttributeMoneyModel
{
	public Guid Id { get; set; }

	[Display("Tên dữ liệu")]
	public string AttributeName { get; set; }

	[Display("Ý nghĩa")]
	public string Note { get; set; }

	public int? Position { get; set; }
}
