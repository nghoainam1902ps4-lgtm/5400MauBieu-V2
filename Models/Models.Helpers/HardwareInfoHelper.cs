using System;
using System.Collections.Generic;
using System.Management;
using System.Security.Cryptography;
using System.Text;

namespace Models.Helpers;

public class HardwareInfoHelper
{
	private static string _hardwareId;

	private const string _char = "0123456789ABCDEFGHIJKLMNOPQRSTUVWXYZ";

	private static readonly char[] _charArr = "0123456789ABCDEFGHIJKLMNOPQRSTUVWXYZ".ToCharArray();

	public static string GetId()
	{
		if (string.IsNullOrEmpty(_hardwareId))
		{
			string s = "IronbeeApc" + GetUUID();
			byte[] bytes = Encoding.UTF8.GetBytes(s);
			byte[] value = new MD5CryptoServiceProvider().ComputeHash(bytes);
			string text = Encode(BitConverter.ToUInt32(value, 0));
			if (text != null && text.Length > 0)
			{
				text = "25I" + text[0];
			}
			string text2 = Encode(BitConverter.ToUInt32(value, 4));
			string text3 = Encode(BitConverter.ToUInt32(value, 8));
			string text4 = Encode(BitConverter.ToUInt32(value, 12));
			_hardwareId = $"{text}-{text2}-{text3}-{text4}";
		}
		return _hardwareId.ToUpper();
	}

	private static string info1()
	{
		try
		{
			ManagementObject managementObject = new ManagementObject("Win32_LogicalDisk.deviceid=\"c:\"");
			managementObject.Get();
			return managementObject["VolumeSerialNumber"].ToString();
		}
		catch
		{
			return string.Empty;
		}
	}

	private static string info2()
	{
		try
		{
			ManagementObjectCollection managementObjectCollection = new ManagementObjectSearcher("Select ProcessorId From Win32_processor").Get();
			string result = string.Empty;
			using (ManagementObjectCollection.ManagementObjectEnumerator managementObjectEnumerator = managementObjectCollection.GetEnumerator())
			{
				if (managementObjectEnumerator.MoveNext())
				{
					result = ((ManagementObject)managementObjectEnumerator.Current)["ProcessorId"].ToString();
				}
			}
			return result;
		}
		catch
		{
			return string.Empty;
		}
	}

	private static string info3()
	{
		try
		{
			ManagementObjectCollection managementObjectCollection = new ManagementObjectSearcher("Select SerialNumber From Win32_BaseBoard").Get();
			string result = string.Empty;
			using (ManagementObjectCollection.ManagementObjectEnumerator managementObjectEnumerator = managementObjectCollection.GetEnumerator())
			{
				if (managementObjectEnumerator.MoveNext())
				{
					result = ((ManagementObject)managementObjectEnumerator.Current)["SerialNumber"].ToString();
				}
			}
			return result;
		}
		catch
		{
			return string.Empty;
		}
	}

	private static string GetUUID()
	{
		string result = string.Empty;
		ManagementObjectCollection instances = new ManagementClass("Win32_ComputerSystemProduct").GetInstances();
		Exception ex = null;
		foreach (ManagementObject item in instances)
		{
			try
			{
				result = item.Properties["UUID"].Value.ToString();
			}
			catch (Exception ex2)
			{
				ex = ex2;
				continue;
			}
			break;
		}
		// Chỉ báo lỗi khi không đọc được UUID từ bất kỳ instance nào.
		if (ex != null && string.IsNullOrEmpty(result))
		{
			throw new Exception("get UUID Error:" + ex.Message);
		}
		return result;
	}

	private static IEnumerable<string> SplitInParts(string input, int partLength)
	{
		if (input == null)
		{
			throw new ArgumentNullException("input");
		}
		if (partLength <= 0)
		{
			throw new ArgumentException("Part length has to be positive.", "partLength");
		}
		for (int i = 0; i < input.Length; i += partLength)
		{
			yield return input.Substring(i, Math.Min(partLength, input.Length - i));
		}
	}

	private static string Encode(ulong input)
	{
		StringBuilder stringBuilder = new StringBuilder();
		do
		{
			stringBuilder.Append(_charArr[input % (ulong)"0123456789ABCDEFGHIJKLMNOPQRSTUVWXYZ".Length]);
			input /= (ulong)"0123456789ABCDEFGHIJKLMNOPQRSTUVWXYZ".Length;
		}
		while (input != 0L);
		return Reverse(stringBuilder.ToString());
	}

	private static string Reverse(string s)
	{
		char[] array = s.ToCharArray();
		Array.Reverse(array);
		return new string(array);
	}
}
