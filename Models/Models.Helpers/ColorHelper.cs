using System;
using System.Drawing;

namespace Models.Helpers;

public class ColorHelper
{
	public static void TryApply(string fromArgb, Action<Color> action)
	{
		try
		{
			if (!string.IsNullOrEmpty(fromArgb))
			{
				Color obj = Color.FromArgb(int.Parse(fromArgb));
				action?.Invoke(obj);
			}
		}
		catch
		{
		}
	}

	public static void TryApply(int? argb, Action<Color> action)
	{
		try
		{
			if (argb.HasValue)
			{
				Color obj = Color.FromArgb(argb.Value);
				action?.Invoke(obj);
			}
		}
		catch
		{
		}
	}
}
