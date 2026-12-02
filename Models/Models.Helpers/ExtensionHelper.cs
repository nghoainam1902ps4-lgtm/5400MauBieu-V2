namespace Models.Helpers;

public static class ExtensionHelper
{
	public static string StringEmptyIfNull(this object obj)
	{
		if (obj == null)
		{
			return string.Empty;
		}
		return obj.ToString();
	}
}
