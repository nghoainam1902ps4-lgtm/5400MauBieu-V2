using System;
using System.Globalization;
using System.Text.RegularExpressions;
using Models.Enums;

namespace Models.Helpers;

public static class DateHelper
{
	private const string yearReg = "[\\d]{4}";

	private const string monthReg = "(1|01|2|02|3|03|4|04|5|05|6|06|7|07|8|08|9|09|10|11|12)";

	private const string dayReg = "(1|01|2|02|3|03|4|04|5|05|6|06|7|07|8|08|9|09|10|11|12|13|14|15|16|17|18|19|20|21|22|23|24|25|26|27|28|29|30|31)";

	private const string hourReg = "(0|00|1|01|2|02|3|03|4|04|5|05|6|06|7|07|8|08|9|09|10|11|12|13|14|15|16|17|18|19|20|21|22|23)";

	private const string minuteReg = "(0|1|2|3|4|5)[\\d]{1}";

	private const string secondReg = "(0|1|2|3|4|5)[\\d]{1}";

	private static string dateFormatReg = "(1|01|2|02|3|03|4|04|5|05|6|06|7|07|8|08|9|09|10|11|12|13|14|15|16|17|18|19|20|21|22|23|24|25|26|27|28|29|30|31)/(1|01|2|02|3|03|4|04|5|05|6|06|7|07|8|08|9|09|10|11|12)/[\\d]{4}";

	private static string timeFormatReg = "(0|00|1|01|2|02|3|03|4|04|5|05|6|06|7|07|8|08|9|09|10|11|12|13|14|15|16|17|18|19|20|21|22|23):(0|1|2|3|4|5)[\\d]{1}:(0|1|2|3|4|5)[\\d]{1}";

	private static string missingDayReg = "([\\. ]+|[_ ]+)/(1|01|2|02|3|03|4|04|5|05|6|06|7|07|8|08|9|09|10|11|12)/[\\d]{4}";

	private static string missingDayMonthReg = "([\\. ]+|[_ ]+)/([\\. ]+|[_ ]+)/[\\d]{4}";

	private static string missingDatethReg = "([\\. ]+|[_ ]+)/([\\. ]+|[_ ]+)/([\\. ]+|[_ ]+)";

	private const string inputDateFormat = "d/M/yyyy";

	public const string DateFormat = "dd/MM/yyyy";

	public const string TimeFormat = "HH:mm:ss";

	public const string DateTimeFormat = "dd/MM/yyyy HH:mm:ss";

	public const string DateDisplayDefault = "__/ __/ ____";

	public static string ToString(DateTimeType type, DateTime? value)
	{
		return type switch
		{
			DateTimeType.Date => value?.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture) ?? "", 
			DateTimeType.Time => value?.ToString("HH:mm:ss", CultureInfo.InvariantCulture) ?? "", 
			_ => value?.ToString("dd/MM/yyyy HH:mm:ss", CultureInfo.InvariantCulture) ?? "", 
		};
	}

	public static bool IsDate(string expression)
	{
		if (string.IsNullOrWhiteSpace(expression))
		{
			return false;
		}
		expression = expression.Trim();
		DateTime result;
		if (Regex.IsMatch(expression, "^" + dateFormatReg + "$"))
		{
			return DateTime.TryParseExact(expression, "d/M/yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out result);
		}
		return false;
	}

	public static bool IsMissingDate(string expression)
	{
		if (string.IsNullOrWhiteSpace(expression))
		{
			return false;
		}
		expression = expression.Trim();
		if (Regex.IsMatch(expression, "^" + missingDayReg + "$"))
		{
			return true;
		}
		if (Regex.IsMatch(expression, "^" + missingDayMonthReg + "$"))
		{
			return true;
		}
		if (Regex.IsMatch(expression, "^" + missingDatethReg + "$"))
		{
			return true;
		}
		return false;
	}

	public static DateTime? ParseToDate(string expression)
	{
		if (string.IsNullOrWhiteSpace(expression))
		{
			return null;
		}
		expression = expression.Trim();
		if (Regex.IsMatch(expression, "^" + dateFormatReg + "$"))
		{
			if (DateTime.TryParseExact(expression, "d/M/yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out var result))
			{
				return result;
			}
			return null;
		}
		return null;
	}

	public static string ReformatDateString(string expression)
	{
		if (string.IsNullOrWhiteSpace(expression))
		{
			return string.Empty;
		}
		string format = "d/M/yyyy";
		string format2 = "yyyyMMdd";
		string format3 = "dMyyyy";
		string format4 = "ddMMyyyy";
		string format5 = "yyyy-MM-dd";
		DateTime result = DateTime.MinValue;
		bool flag = DateTime.TryParseExact(expression.Trim(), format, CultureInfo.InvariantCulture, DateTimeStyles.None, out result);
		if (!flag)
		{
			flag = DateTime.TryParseExact(expression.Trim(), format2, CultureInfo.InvariantCulture, DateTimeStyles.None, out result);
		}
		if (!flag)
		{
			flag = DateTime.TryParseExact(expression.Trim(), format3, CultureInfo.InvariantCulture, DateTimeStyles.None, out result);
		}
		if (!flag)
		{
			flag = DateTime.TryParseExact(expression.Trim(), format4, CultureInfo.InvariantCulture, DateTimeStyles.None, out result);
		}
		if (!flag)
		{
			flag = DateTime.TryParseExact(expression.Trim(), format5, CultureInfo.InvariantCulture, DateTimeStyles.None, out result);
		}
		if (!flag)
		{
			return string.Empty;
		}
		return result.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture);
	}
}
