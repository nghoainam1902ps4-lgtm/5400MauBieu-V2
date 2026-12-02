using System;

namespace Models.Models.Client.Export;

public class ImportAttributeInfo
{
	public string ImportColumnName { get; set; }

	public Guid InAppAttributeId { get; set; }

	public string InAppAttributeName { get; set; }

	public int DataType { get; set; }
}
