using System.Collections.Generic;

namespace Models.Models.Core;

public class ExcelSheetModel
{
	public string Name { get; set; }

	public List<string> ColumnNames { get; set; }

	public List<ExcelRowModel> Rows { get; set; }

	public ExcelSheetModel()
	{
		ColumnNames = new List<string>();
		Rows = new List<ExcelRowModel>();
	}

	public ExcelSheetModel(string name)
	{
		Name = name;
		ColumnNames = new List<string>();
		Rows = new List<ExcelRowModel>();
	}
}
