using System;
using System.IO;
using ICSharpCode.SharpZipLib.Core;
using ICSharpCode.SharpZipLib.Zip;

namespace Models.Helpers;

public class ZipHelper
{
	private static void zipFolder(string rootFolder, string currentFolder, ZipOutputStream zStream)
	{
		string[] directories = Directory.GetDirectories(currentFolder);
		foreach (string currentFolder2 in directories)
		{
			zipFolder(rootFolder, currentFolder2, zStream);
		}
		string relativePath = currentFolder.Substring(rootFolder.Length) + "\\";
		addFileToZip(zStream, currentFolder, relativePath);
	}

	private static void addFileToZip(ZipOutputStream zStream, string currentFolder, string relativePath)
	{
		string[] files = Directory.GetFiles(currentFolder);
		if (files.Length == 0)
		{
			return;
		}
		byte[] array = new byte[4096];
		string[] array2 = files;
		foreach (string path in array2)
		{
			ZipEntry entry = new ZipEntry(((relativePath.Length > 1) ? relativePath : string.Empty) + Path.GetFileName(path))
			{
				DateTime = DateTime.Now
			};
			zStream.PutNextEntry(entry);
			using FileStream fileStream = File.OpenRead(path);
			int num;
			do
			{
				num = fileStream.Read(array, 0, array.Length);
				zStream.Write(array, 0, num);
			}
			while (num > 0);
		}
	}

	public static void Zip(string folderPath, string zipFile)
	{
		ZipConstants.DefaultCodePage = 437;
		using ZipOutputStream zipOutputStream = new ZipOutputStream(File.Create(zipFile));
		zipOutputStream.SetLevel(9);
		zipFolder(folderPath, folderPath, zipOutputStream);
		zipOutputStream.Finish();
		zipOutputStream.Close();
	}

	public static void UnZip(string archiveFilenameIn, string outFolder)
	{
		ZipConstants.DefaultCodePage = 437;
		ZipFile zipFile = null;
		try
		{
			zipFile = new ZipFile(File.OpenRead(archiveFilenameIn));
			string rootFolder = Path.GetFullPath(outFolder).TrimEnd('\\', '/') + "\\";
			foreach (ZipEntry item in zipFile)
			{
				if (item.IsFile)
				{
					string name = item.Name;
					// Chặn "zip slip": entry dạng "..\..\x.exe" hoặc đường dẫn tuyệt đối không được ghi ra ngoài outFolder
					string path = Path.GetFullPath(Path.Combine(rootFolder, name.TrimStart('\\', '/')));
					if (!path.StartsWith(rootFolder, StringComparison.OrdinalIgnoreCase))
					{
						throw new InvalidDataException("File nén chứa đường dẫn không hợp lệ: " + name);
					}
					byte[] buffer = new byte[4096];
					Stream inputStream = zipFile.GetInputStream(item);
					string directoryName = Path.GetDirectoryName(path);
					if (directoryName.Length > 0)
					{
						Directory.CreateDirectory(directoryName);
					}
					using FileStream destination = File.Create(path);
					StreamUtils.Copy(inputStream, destination, buffer);
				}
			}
		}
		finally
		{
			if (zipFile != null)
			{
				zipFile.IsStreamOwner = true;
				zipFile.Close();
			}
		}
	}
}
