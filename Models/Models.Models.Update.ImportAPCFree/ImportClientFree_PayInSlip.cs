using System.Collections.Generic;

namespace Models.Models.Update.ImportAPCFree;

public class ImportClientFree_PayInSlip
{
	public string Title { get; set; }

	public string TypeName { get; set; }

	public List<ImportClientFree_KeyValue> Properties { get; set; }
}
