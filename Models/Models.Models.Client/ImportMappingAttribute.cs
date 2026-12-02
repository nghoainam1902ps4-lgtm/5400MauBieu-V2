using System;

namespace Models.Models.Client;

public class ImportMappingAttribute
{
	public Guid Id { get; set; }

	public string Name { get; set; }

	public int DataType { get; set; }
}
