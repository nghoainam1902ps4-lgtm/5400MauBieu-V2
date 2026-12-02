using System;
using System.Collections.Generic;

namespace Models.Models.Client.Export;

public class ExportUpdateGroupBindModel
{
	public Guid Id { get; set; }

	public string Title { get; set; }

	public string Value { get; set; }

	public List<ColumnExportModel> AllColumns { get; set; }
}
