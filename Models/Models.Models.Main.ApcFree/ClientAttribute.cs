namespace Models.Models.Main.ApcFree;

public class ClientAttribute
{
	public string Name { get; set; }

	public int DataType { get; set; }

	public string Formula { get; set; }

	public int? Color { get; set; }

	public bool IsHideRow { get; set; }

	public new DataTypes GetType()
	{
		return (DataTypes)DataType;
	}
}
