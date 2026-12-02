namespace Models.Models.Core;

public class FormulaMatrixRow
{
	public bool IsFormula { get; set; }

	public bool IsExtFormula { get; set; }

	public bool IsProcessing { get; set; }

	public bool IsCompleted { get; set; }

	public string[] RefAttributes { get; set; }

	public string SelectedValue { get; set; }

	public string[] ExecutedValues { get; set; }

	public bool IsIgnore { get; set; }
}
