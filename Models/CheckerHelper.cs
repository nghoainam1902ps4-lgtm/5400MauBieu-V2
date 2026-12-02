public static class CheckerHelper
{
	public class Text
	{
		public static bool HasValue(object obj)
		{
			if (obj != null)
			{
				return !string.IsNullOrEmpty(obj.ToString());
			}
			return false;
		}
	}
}
