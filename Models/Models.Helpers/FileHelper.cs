using System;
using System.Collections.Generic;
using System.IO;
using System.Text.RegularExpressions;
using Models.Enums;
using Models.Models.Core;

namespace Models.Helpers;

public static class FileHelper
{
	/// <summary>Các loại tập tin được phép mở bằng ứng dụng mặc định (Process.Start).</summary>
	private static readonly HashSet<string> SafeOpenExtensions = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
	{
		".doc", ".docx", ".docm", ".dot", ".dotx", ".dotm", ".rtf", ".odt", ".pdf", ".xls",
		".xlsx", ".xlsm", ".csv", ".txt", ".png", ".jpg", ".jpeg", ".bmp", ".gif"
	};

	public static string GetFileExtention(string fileName)
	{
		if (fileName != null)
		{
			return Path.GetExtension(fileName);
		}
		return string.Empty;
	}

	public static byte[] ReadFile(string filePath, out FileStatus status)
	{
		status = FileStatus.Error;
		if (!File.Exists(filePath))
		{
			status = FileStatus.NotFindPath;
		}
		else
		{
			try
			{
				using FileStream fileStream = new FileStream(filePath, FileMode.Open, FileAccess.Read);
				byte[] result = ReadAll(fileStream);
				status = FileStatus.Success;
				return result;
			}
			catch (IOException)
			{
				status = FileStatus.Opening;
			}
			catch (Exception)
			{
				status = FileStatus.Error;
			}
		}
		return null;
	}

	public static ResponseModel<byte[]> ReadFile(string filePath)
	{
		ResponseModel<byte[]> responseModel = new ResponseModel<byte[]>();
		try
		{
			using FileStream fileStream = new FileStream(filePath, FileMode.Open, FileAccess.Read);
			responseModel.Data = ReadAll(fileStream);
			responseModel.Status = Status.Success;
		}
		catch (Exception ex)
		{
			responseModel.Status = Status.Fail;
			responseModel.Message = ex.Message;
		}
		return responseModel;
	}

	private static byte[] ReadAll(FileStream fileStream)
	{
		int num = (int)fileStream.Length;
		byte[] array = new byte[num];
		int num2 = 0;
		int num3;
		while (num2 < num && (num3 = fileStream.Read(array, num2, num - num2)) > 0)
		{
			num2 += num3;
		}
		return array;
	}

	public static void WriteFile(string filePath, byte[] fileData)
	{
		using FileStream fileStream = new FileStream(filePath, FileMode.Create, FileAccess.Write);
		fileStream.Write(fileData, 0, fileData.Length);
	}

	public static bool IsValidFilename(string fileName)
	{
		if (new Regex("[" + Regex.Escape(new string(Path.GetInvalidFileNameChars())) + "]").IsMatch(fileName))
		{
			return false;
		}
		return true;
	}

	/// <summary>Bỏ mọi thành phần đường dẫn và ký tự không hợp lệ khỏi tên file (chống "..\..\x.bat").</summary>
	public static string SafeFileName(string fileName)
	{
		string text = Path.GetFileName((fileName ?? string.Empty).Replace('/', '\\').Replace(':', '_'));
		char[] invalidFileNameChars = Path.GetInvalidFileNameChars();
		foreach (char oldChar in invalidFileNameChars)
		{
			text = text.Replace(oldChar, '_');
		}
		text = text.Trim().TrimEnd('.');
		if (text.Length == 0 || text == "." || text == "..")
		{
			text = Guid.NewGuid().ToString("N");
		}
		return text;
	}

	/// <summary>Ghép thư mục + tên file đã làm sạch, bảo đảm kết quả nằm trong thư mục đó.</summary>
	public static string CombineSafe(string folder, string fileName)
	{
		string text = Path.GetFullPath(folder).TrimEnd(Path.DirectorySeparatorChar) + Path.DirectorySeparatorChar;
		string fullPath = Path.GetFullPath(Path.Combine(text, SafeFileName(fileName)));
		if (!fullPath.StartsWith(text, StringComparison.OrdinalIgnoreCase))
		{
			throw new UnauthorizedAccessException("Đường dẫn nằm ngoài thư mục cho phép: " + fileName);
		}
		return fullPath;
	}

	/// <summary>Chỉ cho phép mở các loại tài liệu/ảnh; chặn .exe/.bat/.cmd/.js/.vbs/.lnk/.hta...</summary>
	public static bool IsSafeToOpen(string filePath)
	{
		if (string.IsNullOrEmpty(filePath))
		{
			return false;
		}
		return SafeOpenExtensions.Contains(Path.GetExtension(filePath));
	}
}
