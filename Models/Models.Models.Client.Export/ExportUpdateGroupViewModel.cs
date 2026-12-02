using System;
using System.Collections.Generic;

namespace Models.Models.Client.Export;

public class ExportUpdateGroupViewModel
{
	public Guid Id { get; set; }

	public string Title { get; set; }

	public List<Guid> CheckedColumns { get; set; }

	public List<ColumnExportModel> AllColumns { get; set; }
}
