namespace Models.Models.Core;

public class FormulaModel
{
	public string Title { get; set; }

	public string Method { get; set; }

	public string Template { get; set; }

	public string MaskRegex { get; set; }

	public string ValidRegex { get; set; }

	public bool IsExtension { get; set; }

	public FormulaModel Clone()
	{
		return (FormulaModel)MemberwiseClone();
	}
}
