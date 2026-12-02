namespace Models.Models.Template;

public class CheckInvalidAttribueModel
{
	public int RowIndex { get; set; }

	public bool IsMatched { get; set; }

	public string AttributeTitle { get; set; }

	public string AttributeTitleAlias { get; set; }

	public bool IsInvalid { get; set; }
}
