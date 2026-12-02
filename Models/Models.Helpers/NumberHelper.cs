using System;
using System.Data;
using System.Globalization;
using System.Linq;
using System.Text.RegularExpressions;
using Models.Enums;

namespace Models.Helpers;

public class NumberHelper
{
	private static DataTable calculator = new DataTable
	{
		Locale = CultureHelper.En
	};

	private static string _specialText { get; set; } = "linh";

	private static string _specialText1 { get; set; } = "nghìn";

	public static void SetReadTextSpecial(bool isSpecial)
	{
		if (isSpecial)
		{
			_specialText = "lẻ";
		}
		else
		{
			_specialText = "linh";
		}
	}

	public static void SetReadTextSpecial1(bool isSpecial)
	{
		if (isSpecial)
		{
			_specialText1 = "ngàn";
		}
		else
		{
			_specialText1 = "nghìn";
		}
	}

	public static string ReadNumber(decimal number, int? decimalPartLength = null)
	{
		if (number < 0m)
		{
			// readLeft("-0") làm mất dấu âm với số trong khoảng (-1, 0); xử lý dấu ở đây.
			string text5 = ReadNumber(-number, decimalPartLength);
			return "Âm " + char.ToLower(text5[0]) + text5.Substring(1);
		}
		// Luôn dùng InvariantCulture: trên máy vi-VN "G29" sinh dấu phẩy thập phân làm readLeft ném FormatException.
		string text = number.ToString("G29", CultureInfo.InvariantCulture);
		string[] array = text.Split('.');
		string text2 = readLeft(array[0]);
		string text3 = string.Empty;
		string text4 = "chấm";
		if (CultureHelper.Current == CultureHelper.Vi)
		{
			text4 = "phẩy";
		}
		if (text.Contains("."))
		{
			text3 = readRight(array[1]);
			text3 = " " + text4 + " " + text3;
		}
		else if (decimalPartLength > 0)
		{
			for (int i = 1; i < decimalPartLength.Value; i++)
			{
				text3 += " không";
			}
			text3 = " " + text4 + text3;
		}
		return text2 + text3;
	}

	public static string ReadNumber(string numberStr)
	{
		numberStr = Regex.Replace(numberStr, "\\s+", string.Empty);
		if (CultureHelper.Current == CultureHelper.Vi)
		{
			numberStr = numberStr.Replace(".", "").Replace(',', '.');
		}
		if (!decimal.TryParse(numberStr, NumberStyles.Number, CultureHelper.En, out var _))
		{
			return string.Empty;
		}
		string[] array = numberStr.Split('.');
		string text = readLeft(array[0]);
		string text2 = string.Empty;
		string text3 = "chấm";
		if (CultureHelper.Current == CultureHelper.Vi)
		{
			text3 = "phẩy";
		}
		if (numberStr.Contains("."))
		{
			text2 = readRight(array[1]);
			text2 = " " + text3 + " " + text2;
		}
		return text + text2;
	}

	private static string readLeft(string numberStr)
	{
		string text = numberStr;
		string[] array = new string[10] { "không", "một", "hai", "ba", "bốn", "năm", "sáu", "bảy", "tám", "chín" };
		string[] array2 = new string[4] { "", _specialText1, "triệu", "tỷ" };
		string text2 = " ";
		bool flag = false;
		decimal num = default(decimal);
		try
		{
			num = Convert.ToDecimal(text.ToString());
		}
		catch
		{
		}
		if (num < 0m)
		{
			num = -num;
			text = num.ToString();
			flag = true;
		}
		int num2 = text.Length;
		if (num2 == 0)
		{
			text2 = array[0] + text2;
		}
		else
		{
			string text3 = ToString(num);
			if (text3.Length < num2)
			{
				num2 = text3.Length;
				text = text3;
			}
			int num3 = 0;
			while (num2 > 0)
			{
				int num4 = Convert.ToInt32(text.Substring(num2 - 1, 1));
				num2--;
				int num5 = ((num2 <= 0) ? (-1) : Convert.ToInt32(text.Substring(num2 - 1, 1)));
				num2--;
				int num6 = ((num2 <= 0) ? (-1) : Convert.ToInt32(text.Substring(num2 - 1, 1)));
				num2--;
				if (num4 > 0 || num5 > 0 || num6 > 0 || num3 == 3)
				{
					text2 = array2[num3] + text2;
				}
				num3++;
				if (num3 > 3)
				{
					num3 = 1;
				}
				if (num4 == 1 && num5 > 1)
				{
					text2 = "một " + text2;
				}
				else if (num4 == 5 && num5 > 0)
				{
					text2 = "lăm " + text2;
				}
				else if (num4 > 0)
				{
					text2 = array[num4] + " " + text2;
				}
				else if (num4 == 0 && num5 == -1)
				{
					text2 = array[num4];
				}
				if (num5 < 0)
				{
					break;
				}
				if (num5 == 0 && num4 > 0)
				{
					text2 = _specialText + " " + text2;
				}
				if (num5 == 1)
				{
					text2 = "mười " + text2;
				}
				if (num5 > 1)
				{
					text2 = array[num5] + " mươi " + text2;
				}
				if (num6 < 0)
				{
					break;
				}
				if (num6 > 0 || num5 > 0 || num4 > 0)
				{
					text2 = array[num6] + " trăm " + text2;
				}
				text2 = " " + text2;
			}
		}
		if (flag)
		{
			text2 = "Âm " + text2;
		}
		text2 = text2.Trim().Replace("   ", " ").Replace("  ", " ")
			.Replace("mươi một", "mươi mốt");
		return text2.Substring(0, 1).ToString().ToUpper() + text2.Substring(1, text2.Length - 1);
	}

	private static string readRight(string numberStr)
	{
		string text = " ";
		if (Regex.IsMatch(numberStr, "^[0]+$"))
		{
			for (int i = 0; i < numberStr.Length; i++)
			{
				text += "không ";
			}
			return text.Trim();
		}
		string[] array = new string[10] { "không", "một", "hai", "ba", "bốn", "năm", "sáu", "bảy", "tám", "chín" };
		string[] array2 = new string[4] { "", _specialText1, "triệu", "tỷ" };
		int num = numberStr.Length;
		if (num == 0)
		{
			text = array[0] + text;
		}
		else
		{
			int num2 = 0;
			while (num > 0)
			{
				int num3 = Convert.ToInt32(numberStr.Substring(num - 1, 1));
				num--;
				int num4 = ((num <= 0) ? (-1) : Convert.ToInt32(numberStr.Substring(num - 1, 1)));
				num--;
				int num5 = ((num <= 0) ? (-1) : Convert.ToInt32(numberStr.Substring(num - 1, 1)));
				num--;
				if (num3 > 0 || num4 > 0 || num5 > 0 || num2 == 3)
				{
					text = array2[num2] + text;
				}
				num2++;
				if (num2 > 3)
				{
					num2 = 1;
				}
				if (num3 == 1 && num4 > 1)
				{
					text = "một " + text;
				}
				else if (num3 == 5 && num4 > 0)
				{
					text = "lăm " + text;
				}
				else if (num3 > 0)
				{
					text = array[num3] + " " + text;
				}
				if (num4 < 0)
				{
					break;
				}
				if (num4 == 0 && num3 > 0)
				{
					text = _specialText + " " + text;
				}
				if (num4 == 1)
				{
					text = "mười " + text;
				}
				if (num4 > 1)
				{
					text = array[num4] + " mươi " + text;
				}
				if (num5 < 0)
				{
					break;
				}
				if (num5 > 0 || num4 > 0 || num3 > 0)
				{
					text = array[num5] + " trăm " + text;
				}
				text = " " + text;
			}
		}
		text = text.Trim().Replace("   ", " ").Replace("  ", " ")
			.Replace("mươi một", "mươi mốt");
		if (text.StartsWith(_specialText ?? ""))
		{
			text = "không" + text.Substring(_specialText.Length);
		}
		return text;
	}

	public static bool IsValidFormat(string expression)
	{
		bool flag = IsCalculate(expression);
		if (flag)
		{
			MatchCollection matchCollection = Regex.Matches(expression, "[\\.,\\d]+", RegexOptions.Singleline);
			string pattern = "^[\\d]{1,3}([\\d]{3})*(\\.[\\d]+){0,1}$";
			string pattern2 = "^[\\d]{1,3}(,[\\d]{3})*(\\.[\\d]+){0,1}$";
			foreach (Match item in matchCollection)
			{
				string value = item.Value;
				bool flag2 = false;
				if (CultureHelper.Current == CultureHelper.Vi)
				{
					pattern = "^[\\d]{1,3}([\\d]{3})*(\\,[\\d]+){0,1}$";
					pattern2 = "^[\\d]{1,3}(\\.[\\d]{3})*(,[\\d]+){0,1}$";
					flag2 = value.Contains(".");
				}
				else
				{
					flag2 = value.Contains(",");
				}
				if (flag2)
				{
					if (!Regex.IsMatch(value, pattern2))
					{
						return false;
					}
				}
				else if (!Regex.IsMatch(value, pattern))
				{
					return false;
				}
			}
		}
		return flag;
	}

	public static bool IsCalculate(string expression)
	{
		if (string.IsNullOrWhiteSpace(expression))
		{
			return false;
		}
		expression = Regex.Replace(expression, "\\s+", string.Empty, RegexOptions.Singleline);
		if (Regex.IsMatch(expression, "^[\\d\\+\\-\\*/,\\.\\(\\)]+$") && !Regex.IsMatch(expression, "[\\*/,\\.]{2,}"))
		{
			return !Regex.IsMatch(expression, "^[\\*/,\\.]{1,}$");
		}
		return false;
	}

	public static string ToString(decimal? number)
	{
		if (number.HasValue)
		{
			return number.Value.ToString("G29", CultureHelper.Current);
		}
		return string.Empty;
	}

	public static string[] NumberSplits(decimal number)
	{
		string text = number.ToString("G29", CultureHelper.En);
		char c = '.';
		return text.Split(c);
	}

	public static string ToString(int? number)
	{
		if (number.HasValue)
		{
			return number.Value.ToString("G29", CultureHelper.Current);
		}
		return string.Empty;
	}

	private static Tuple<decimal?, bool> parseToNumber(string expression)
	{
		try
		{
			if (IsCalculate(expression))
			{
				if (CultureHelper.Current == CultureHelper.Vi)
				{
					expression = expression.Replace(".", "").Replace(',', '.');
				}
				expression = Regex.Replace(expression, "[\\s]+", "");
				expression = Regex.Replace(expression, "[\\d]+[\\.,]{0,1}[\\d]*", (Match m) => (m.Value.Contains('.') || m.Value.Contains(',')) ? m.Value : (m.Value + ".0"));
				if (decimal.TryParse(expression, NumberStyles.Number, CultureHelper.En, out var result))
				{
					return new Tuple<decimal?, bool>(result, item2: false);
				}
				decimal? item = calculator.Compute(expression, null) as decimal?;
				if (item.HasValue)
				{
					return new Tuple<decimal?, bool>(item, item2: true);
				}
				return null;
			}
			return null;
		}
		catch
		{
			return null;
		}
	}

	public static Tuple<decimal?, bool> ParseDecimal(string expression)
	{
		return parseToNumber(expression);
	}

	public static Tuple<int?, bool> ParseToInt32(string expression)
	{
		Tuple<decimal?, bool> tuple = parseToNumber(expression);
		if (tuple == null || !tuple.Item1.HasValue || tuple.Item1.Value > 2147483647m || tuple.Item1.Value < -2147483648m)
		{
			return null;
		}
		if (tuple.Item1.Value % 1m != 0m)
		{
			return null;
		}
		return new Tuple<int?, bool>((int?)tuple.Item1, tuple.Item2);
	}

	public static bool? Compare(decimal left, decimal right, string operatorStr)
	{
		// So sánh trực tiếp bằng decimal; trước đây ghép chuỗi theo culture máy ("9,5>10") rồi DataTable.Compute
		// lỗi trên máy vi-VN và kết quả rơi về so sánh chuỗi (IF(9,5 > 10) có thể ra true).
		return (operatorStr?.Trim()) switch
		{
			">" => left > right,
			"<" => left < right,
			">=" => left >= right,
			"<=" => left <= right,
			"=" => left == right,
			"==" => left == right,
			"!=" => left != right,
			"<>" => left != right,
			_ => null,
		};
	}

	public static decimal RoundValue(decimal value, int roundValue, RoundValueType roundType)
	{
		if (roundValue > 0)
		{
			if (roundValue > 29)
			{
				roundValue = 29;
			}
			string[] array = NumberSplits(value);
			roundValue = ((array.Length > 1) ? Math.Min(array[1].Length, roundValue) : 0);
		}
		else if (roundValue < -28)
		{
			roundValue = -28;
		}
		// Tính hoàn toàn bằng decimal: qua double cho kết quả sai (Ceiling(1.1, 1) = 1.2; Floor(0.29, 2) = 0.28).
		try
		{
			if (roundValue >= 0)
			{
				if (roundType == RoundValueType.Default)
				{
					return decimal.Round(value, Math.Min(roundValue, 28), MidpointRounding.AwayFromZero);
				}
				decimal num = Pow10(Math.Min(roundValue, 28));
				decimal num2 = decimal.Truncate(value);
				decimal num3 = (value - num2) * num;
				num3 = ((roundType == RoundValueType.toUp) ? decimal.Ceiling(num3) : decimal.Floor(num3));
				return num2 + num3 / num;
			}
			decimal num4 = Pow10(-roundValue);
			decimal num5 = value / num4;
			switch (roundType)
			{
			case RoundValueType.toUp:
				num5 = decimal.Ceiling(num5);
				break;
			case RoundValueType.ToDown:
				num5 = decimal.Floor(num5);
				break;
			default:
				num5 = decimal.Round(num5, 0, MidpointRounding.AwayFromZero);
				break;
			}
			return num5 * num4;
		}
		catch (OverflowException)
		{
			throw new Exception("Giá trị số đã vượt ngưỡng có thể tính toán!");
		}
	}

	private static decimal Pow10(int exponent)
	{
		decimal result = 1m;
		for (int i = 0; i < exponent; i++)
		{
			result *= 10m;
		}
		return result;
	}

	public static double RoundValue(double value, int roundValue, RoundValueType roundType)
	{
		return (double)RoundValue((decimal)value, roundValue, roundType);
	}
}
