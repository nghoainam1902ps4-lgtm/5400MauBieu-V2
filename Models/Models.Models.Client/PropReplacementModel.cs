namespace Models.Models.Client;

public class PropReplacementModel
{
	public string SearchText { get; set; }

	public bool IsChangeName { get; set; }

	public bool IsChangeDataType { get; set; }

	public bool IsChangeFormular { get; set; }

	public string NewName { get; set; }

	public int NewDataType { get; set; }

	public string NewFormular { get; set; }
}
