using System;
using System.Collections.Generic;

namespace Models.Models.Template.ExportModels;

public class ExportUpdateGroupViewModel
{
	public Guid Id { get; set; }

	public string Title { get; set; }

	public List<Guid> CheckedColumns { get; set; }

	public List<AllColumnsExportViewModel> AllColumns { get; set; }
}
