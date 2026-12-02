namespace Models.Extensions;

public static class StringExtension
{
	public static bool IsNullOrEmpty(this string txt)
	{
		return string.IsNullOrEmpty(txt);
	}

	public static bool IsNullOrWhiteSpace(this string txt)
	{
		return string.IsNullOrWhiteSpace(txt);
	}

	public static bool IsNotNullAndWhiteSpace(this string txt)
	{
		return !string.IsNullOrWhiteSpace(txt);
	}
}
