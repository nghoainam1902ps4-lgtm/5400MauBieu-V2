using System;

namespace Models.Extensions;

public static class ObjectExtension
{
	public static bool HasValue(this Tuple<decimal?, bool> obj)
	{
		if (obj == null || !obj.Item1.HasValue)
		{
			return false;
		}
		return true;
	}

	public static bool HasValue(this Tuple<int?, bool> obj)
	{
		if (obj == null || !obj.Item1.HasValue)
		{
			return false;
		}
		return true;
	}
}
