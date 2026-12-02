namespace Models.Enums;

public static class DataTypeExtension
{
	public static int GetId(this DataType dataType)
	{
		return (int)dataType;
	}
}
