using System;
using System.Globalization;
using System.Text.RegularExpressions;
using Models.Enums;
using Models.Extensions;

namespace Models.Helpers;

public static class ConvertHelper
{
	private const int decimalPartDefault = 2;

	private static string groupDecimal(decimal? number, GroupDecimalType groupType = GroupDecimalType.Smallest)
	{
		if (!number.HasValue)
		{
			return string.Empty;
		}
		if (number.Value % 1m != 0m)
		{
			string[] array = NumberHelper.NumberSplits(number.Value);
			int num = array[1].Length;
			switch (groupType)
			{
			case GroupDecimalType.SmallestOrMaxDefault:
				num = Math.Min(array[1].Length, 2);
				break;
			case GroupDecimalType.FixedMaxDefault:
				num = 2;
				break;
			}
			return number.Value.ToString($"N{num}", CultureHelper.Current);
		}
		int num2 = 0;
		if (groupType == GroupDecimalType.FixedMaxDefault)
		{
			num2 = 2;
		}
		return number.Value.ToString($"N{num2}", CultureHelper.Current);
	}

	public static string GroupDecimal(decimal? value, bool isSmallestOrMaxDefault)
	{
		return groupDecimal(value, isSmallestOrMaxDefault ? GroupDecimalType.SmallestOrMaxDefault : GroupDecimalType.Smallest);
	}

	public static string GroupDecimal(double? value, bool isSmallestOrMaxDefault)
	{
		return groupDecimal((decimal?)value, isSmallestOrMaxDefault ? GroupDecimalType.SmallestOrMaxDefault : GroupDecimalType.Smallest);
	}

	public static string GroupDecimalRaw(string valueStr)
	{
		string input = valueStr.Trim();
		input = Regex.Replace(input, "[ ]+", string.Empty);
		char c = '.';
		if (CultureHelper.Current == CultureHelper.Vi)
		{
			c = ',';
			input = input.Replace(".", "").Replace(',', '.');
		}
		if (decimal.TryParse(input, NumberStyles.Number, CultureHelper.En, out var _))
		{
			string[] array = input.Split('.');
			string text = GroupDecimal(decimal.Parse(array[0]), isSmallestOrMaxDefault: false);
			if (array.Length == 1)
			{
				return text;
			}
			return text + c + array[1];
		}
		Tuple<decimal?, bool> tuple = NumberHelper.ParseDecimal(valueStr);
		if (!tuple.HasValue())
		{
			return string.Empty;
		}
		if (tuple.Item2)
		{
			return groupDecimal(tuple.Item1, GroupDecimalType.SmallestOrMaxDefault);
		}
		return groupDecimal(tuple.Item1);
	}

	public static object GetValue(Type outType, string value)
	{
		object result = null;
		if (outType == typeof(string))
		{
			result = value;
		}
		else if (outType == typeof(int))
		{
			if (value == null || string.IsNullOrEmpty(value))
			{
				return 0;
			}
			result = int.Parse(value);
		}
		else if (outType == typeof(int?))
		{
			if (value == null || string.IsNullOrEmpty(value))
			{
				return null;
			}
			result = int.Parse(value);
		}
		else if (outType == typeof(bool))
		{
			if (value == null || string.IsNullOrEmpty(value))
			{
				return false;
			}
			result = bool.Parse(value);
		}
		else if (outType == typeof(bool?))
		{
			if (value == null || string.IsNullOrEmpty(value))
			{
				return null;
			}
			result = bool.Parse(value);
		}
		else if (outType == typeof(double))
		{
			if (value == null || string.IsNullOrEmpty(value))
			{
				return 0.0;
			}
			result = double.Parse(value);
		}
		else if (outType == typeof(double?))
		{
			if (value == null || string.IsNullOrEmpty(value))
			{
				return null;
			}
			result = double.Parse(value);
		}
		else if (outType == typeof(decimal))
		{
			if (value == null || string.IsNullOrEmpty(value))
			{
				return 0.0m;
			}
			result = decimal.Parse(value);
		}
		else if (outType == typeof(decimal?))
		{
			if (value == null || string.IsNullOrEmpty(value))
			{
				return null;
			}
			result = decimal.Parse(value);
		}
		else if (outType == typeof(Guid))
		{
			if (value == null || string.IsNullOrEmpty(value))
			{
				return Guid.Empty;
			}
			result = Guid.Parse(value);
		}
		else if (outType == typeof(Guid?))
		{
			if (value == null || string.IsNullOrEmpty(value))
			{
				return null;
			}
			result = Guid.Parse(value);
		}
		else if (outType == typeof(DateTime))
		{
			if (value == null || string.IsNullOrEmpty(value))
			{
				return DateTime.MinValue;
			}
			result = DateTime.Parse(value);
		}
		else if (outType == typeof(DateTime?))
		{
			if (value == null || string.IsNullOrEmpty(value))
			{
				return null;
			}
			result = DateTime.Parse(value);
		}
		return result;
	}
}
