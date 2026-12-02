using System;
using Models.Attributes;

namespace Models.Models.Client;

public class ImportClientAttributeValueModel
{
	public Guid AttributeId { get; set; }

	[MaxLength(1000)]
	[Display("Dữ liệu")]
	public string AttributeValue { get; set; }

	public int DataType { get; set; }
}
