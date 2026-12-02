using System;

namespace Models.Models.Client;

public class ClientImportAttributeModel
{
	public Guid Id { get; set; }

	public string AttributeTitle { get; set; }

	public string ColumnName { get; set; }

	public int? Position { get; set; }
}
