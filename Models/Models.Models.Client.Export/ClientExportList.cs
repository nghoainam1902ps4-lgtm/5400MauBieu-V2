using System;
using System.Collections.Generic;

namespace Models.Models.Client.Export;

public class ClientExportList
{
	public Guid ClientId { get; set; }

	public List<AttributeExport> Values { get; set; }
}
