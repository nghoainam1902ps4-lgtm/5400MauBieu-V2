using System.Collections.Generic;

namespace Models.Models.Core;

public class ExcelRowModel
{
	public List<string> Values { get; set; }

	public ExcelRowModel Clone()
	{
		ExcelRowModel excelRowModel = new ExcelRowModel();
		excelRowModel.Values = new List<string>();
		if (Values != null)
		{
			for (int i = 0; i < Values.Count; i++)
			{
				excelRowModel.Values.Add(Values[i]);
			}
		}
		return excelRowModel;
	}
}
