using System.Collections.Generic;

namespace Models.Models.Update.ImportAPCFree;

public class ImportClientFree_Client
{
	public int Id { get; set; }

	public List<string[]> Properties { get; set; }

	public List<ImportClientFree_PayInSlip> PayInSlips { get; set; }
}
