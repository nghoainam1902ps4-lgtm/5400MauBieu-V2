using System;
using System.Collections.Generic;

namespace Models.Models.Template.ExportModels;

public class ExportUpdateGroupBindModel
{
	public Guid Id { get; set; }

	public string Title { get; set; }

	public string Value { get; set; }

	public List<AllColumnsExportViewModel> AllColumns { get; set; }
}
