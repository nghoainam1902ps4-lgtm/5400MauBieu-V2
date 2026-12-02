using System;
using System.IO;
using Models.Helpers;
using Models.Interfaces.Server;

namespace MSel.QLTep;

public class ServerFileStore : SecurityService, IFileStore
{
	private string _folderPath;

	public ServerFileStore(string folderPath)
	{
		_folderPath = folderPath;
	}

	public string GetFolderPath()
	{
		return _folderPath;
	}

	public byte[] GetFile(Guid id)
	{
		byte[] result = new byte[0];
		FileInfo fileInfo = new FileInfo($"{_folderPath}\\{id}");
		if (fileInfo.Exists)
		{
			result = FileHelper.ReadFile(fileInfo.FullName, out var _);
		}
		return result;
	}

	public Guid? Save(byte[] file, out string error)
	{
		error = null;
		try
		{
			Guid value = Guid.NewGuid();
			File.WriteAllBytes(GetFileInfo(value.ToString()).FullName, file);
			return value;
		}
		catch (Exception ex)
		{
			error = ex.Message;
			return Guid.Empty;
		}
	}

	public bool CopyTo(Guid fileId, Guid newFileId)
	{
		FileInfo fileInfo = GetFileInfo(fileId.ToString());
		if (fileInfo.Exists)
		{
			fileInfo.CopyTo(fileInfo.DirectoryName + "\\" + newFileId.ToString());
		}
		return false;
	}

	public bool Replace(Guid fileId, byte[] fileData)
	{
		try
		{
			File.WriteAllBytes(GetFileInfo(fileId.ToString()).FullName, fileData);
			return true;
		}
		catch
		{
			return false;
		}
	}

	public bool Delete(Guid fileId)
	{
		FileInfo fileInfo = GetFileInfo(fileId.ToString());
		if (fileInfo.Exists)
		{
			fileInfo.Delete();
		}
		return true;
	}

	public bool Save(byte[] file, Guid id)
	{
		File.WriteAllBytes(GetFileInfo(id.ToString()).FullName, file);
		return true;
	}

	public void DeleteAll()
	{
		DirectoryInfo directoryInfo = new DirectoryInfo(_folderPath);
		if (!directoryInfo.Exists)
		{
			directoryInfo.Create();
		}
		foreach (FileInfo item in directoryInfo.EnumerateFiles())
		{
			item.Delete();
		}
	}

	public string GetFilePath(string fileId)
	{
		FileInfo fileInfo = GetFileInfo(fileId);
		if (fileInfo.Exists)
		{
			return fileInfo.FullName;
		}
		return null;
	}

	private FileInfo GetFileInfo(string fileId)
	{
		return new FileInfo($"{_folderPath}\\{fileId}");
	}
}
