using System.Collections.Generic;

namespace Models.Models.Core;

public class ExcelGenerateInfo
{
	public string FilePath { get; set; }

	public List<ExcelSheetModel> Sheets { get; set; }
}
