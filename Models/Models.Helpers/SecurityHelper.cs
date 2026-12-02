using System;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;

namespace Models.Helpers;

public class SecurityHelper
{
	private const string Pbkdf2Prefix = "pbkdf2$";

	private const int Pbkdf2Iterations = 100000;

	/// <summary>Hash SHA-256 không salt cũ — chỉ còn dùng để kiểm tra mật khẩu đã lưu theo định dạng cũ.</summary>
	public static string GetHashPassword(string text)
	{
		byte[] bytes = Encoding.Unicode.GetBytes(text ?? string.Empty);
		byte[] array;
		using (SHA256Managed sHA256Managed = new SHA256Managed())
		{
			array = sHA256Managed.ComputeHash(bytes);
		}
		StringBuilder stringBuilder = new StringBuilder(array.Length * 2);
		foreach (byte b in array)
		{
			stringBuilder.Append(b.ToString("x2"));
		}
		return stringBuilder.ToString();
	}

	/// <summary>Hash mật khẩu bằng PBKDF2 có salt ngẫu nhiên: "pbkdf2$iterations$salt$hash".</summary>
	public static string HashPassword(string password)
	{
		byte[] array = new byte[16];
		using (RNGCryptoServiceProvider rNGCryptoServiceProvider = new RNGCryptoServiceProvider())
		{
			rNGCryptoServiceProvider.GetBytes(array);
		}
		byte[] inArray;
		using (Rfc2898DeriveBytes rfc2898DeriveBytes = new Rfc2898DeriveBytes(password ?? string.Empty, array, Pbkdf2Iterations))
		{
			inArray = rfc2898DeriveBytes.GetBytes(32);
		}
		return Pbkdf2Prefix + Pbkdf2Iterations + "$" + Convert.ToBase64String(array) + "$" + Convert.ToBase64String(inArray);
	}

	/// <summary>
	/// Kiểm tra mật khẩu với giá trị đã lưu (PBKDF2 hoặc SHA-256 cũ).
	/// needsUpgrade = true khi mật khẩu đúng nhưng đang lưu theo định dạng cũ, cần lưu lại bằng HashPassword.
	/// </summary>
	public static bool VerifyPassword(string password, string storedHash, out bool needsUpgrade)
	{
		needsUpgrade = false;
		if (string.IsNullOrEmpty(storedHash))
		{
			return false;
		}
		if (storedHash.StartsWith(Pbkdf2Prefix, StringComparison.Ordinal))
		{
			string[] array = storedHash.Split('$');
			if (array.Length != 4 || !int.TryParse(array[1], out var result) || result <= 0)
			{
				return false;
			}
			byte[] salt;
			byte[] array2;
			try
			{
				salt = Convert.FromBase64String(array[2]);
				array2 = Convert.FromBase64String(array[3]);
			}
			catch (FormatException)
			{
				return false;
			}
			byte[] b;
			using (Rfc2898DeriveBytes rfc2898DeriveBytes = new Rfc2898DeriveBytes(password ?? string.Empty, salt, result))
			{
				b = rfc2898DeriveBytes.GetBytes(array2.Length);
			}
			return FixedTimeEquals(array2, b);
		}
		bool flag = FixedTimeEquals(Encoding.ASCII.GetBytes(storedHash.ToLowerInvariant()), Encoding.ASCII.GetBytes(GetHashPassword(password)));
		needsUpgrade = flag;
		return flag;
	}

	private static bool FixedTimeEquals(byte[] a, byte[] b)
	{
		if (a == null || b == null || a.Length != b.Length)
		{
			return false;
		}
		int num = 0;
		for (int i = 0; i < a.Length; i++)
		{
			num |= a[i] ^ b[i];
		}
		return num == 0;
	}

	public static string RandomString(int length, bool includeNumber = false, bool includeSpecialChracter = false)
	{
		string text = "abcdefghijklmnopqrstuvwxyz";
		if (includeNumber)
		{
			text += "0123456789";
		}
		if (includeSpecialChracter)
		{
			text += "~!@#$%^&*()_+-=[]{}";
		}
		char[] array = new char[length];
		byte[] array2 = new byte[4];
		using (RNGCryptoServiceProvider rNGCryptoServiceProvider = new RNGCryptoServiceProvider())
		{
			for (int i = 0; i < length; i++)
			{
				rNGCryptoServiceProvider.GetBytes(array2);
				array[i] = text[(int)(BitConverter.ToUInt32(array2, 0) % (uint)text.Length)];
			}
		}
		return new string(array);
	}

	public static string Base64Encode(string plainText)
	{
		return Convert.ToBase64String(Encoding.UTF8.GetBytes(plainText));
	}

	public static string Base64Decode(string base64EncodedData)
	{
		byte[] bytes = Convert.FromBase64String(base64EncodedData);
		return Encoding.UTF8.GetString(bytes);
	}
}
