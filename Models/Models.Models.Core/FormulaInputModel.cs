using Models.Enums;

namespace Models.Models.Core;

public class FormulaInputModel
{
	public string Name { get; set; }

	public int SelectedIndex { get; set; }

	public string SelectedValue { get; set; }

	public DataType DataType { get; set; }

	public string Formula { get; set; }

	public string AutoFormula { get; set; }

	public bool IsFormula { get; set; }

	public bool IsExtFormula { get; set; }

	public string[] RefAttributes { get; set; }
}
