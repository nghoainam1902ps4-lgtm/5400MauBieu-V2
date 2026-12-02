using Models.Enums;

namespace Models.Extensions;

public static class EnumExtension
{
	public static int GetId(this FileFrom enumObj)
	{
		return (int)enumObj;
	}
}
