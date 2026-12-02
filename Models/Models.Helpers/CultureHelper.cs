using System.Globalization;

namespace Models.Helpers;

public class CultureHelper
{
	private static CultureInfo _en;

	private static CultureInfo _vn;

	private static CultureInfo _current;

	public static CultureInfo Current
	{
		get
		{
			if (_current == null)
			{
				_current = Vi;
			}
			return _current;
		}
		set
		{
			_current = value;
		}
	}

	public static CultureInfo Vi
	{
		get
		{
			if (_vn == null)
			{
				_vn = CultureInfo.GetCultureInfo("vi-VN");
			}
			return _vn;
		}
	}

	public static CultureInfo En
	{
		get
		{
			if (_en == null)
			{
				_en = CultureInfo.GetCultureInfo("en-US");
			}
			return _en;
		}
	}
}
