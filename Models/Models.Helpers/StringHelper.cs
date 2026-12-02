using System;
using System.Text;
using System.Text.RegularExpressions;

namespace Models.Helpers;

public class StringHelper
{
	public static string MakeAlias(string text, bool removeSpecialChar = true, bool KeepUpper = false, bool KeepSpace = false)
	{
		if (string.IsNullOrEmpty(text))
		{
			return text;
		}
		if (removeSpecialChar)
		{
			text = ToolHelper.RemoveSpecialCharacters(text);
		}
		Regex regex = new Regex("\\p{IsCombiningDiacriticalMarks}+");
		text = text.Normalize(NormalizationForm.FormD);
		text = regex.Replace(text, string.Empty).Replace('đ', 'd').Replace('Đ', 'D');
		if (!KeepSpace)
		{
			text = text.Replace(" ", "");
		}
		if (!KeepUpper)
		{
			text = text.ToLower();
		}
		return text;
	}

	public static string StrToBase64(string value)
	{
		if (value != null)
		{
			value = Convert.ToBase64String(Encoding.UTF8.GetBytes(value.ToString()));
		}
		return value;
	}

	public static string Base64ToStr(string str)
	{
		string result = str;
		if (!string.IsNullOrEmpty(str))
		{
			byte[] array = Convert.FromBase64String(str);
			if (array.Length != 0)
			{
				result = Encoding.UTF8.GetString(array);
			}
		}
		return result;
	}
}
