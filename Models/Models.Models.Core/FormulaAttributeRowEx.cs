namespace Models.Models.Core;

public class FormulaAttributeRowEx : FormulaAttributeRow
{
	public int RowIndex { get; set; }

	public string Key { get; set; }

	public bool IsFormula { get; set; }

	public bool IsExtFormula { get; set; }

	public string[] RefAttributes { get; set; }

	public FormulaAttributeRowEx()
	{
	}

	public FormulaAttributeRowEx(FormulaAttributeRow row)
	{
		base.RowType = row.RowType;
		base.DataType = row.DataType;
		base.Formula = row.Formula;
		base.AutoFormula = row.AutoFormula;
		base.IsAllowEditSpecialInfo = row.IsAllowEditSpecialInfo;
	}
}
