using Models.Enums;

namespace Models.Models.Core;

public class FormulaAttributeRow
{
	public GridRowType RowType { get; set; }

	public DataType DataType { get; set; }

	public string Formula { get; set; }

	public string AutoFormula { get; set; }

	public bool IsAllowEditSpecialInfo { get; set; }

	public FormulaAttributeRow Clone()
	{
		return (FormulaAttributeRow)MemberwiseClone();
	}
}
