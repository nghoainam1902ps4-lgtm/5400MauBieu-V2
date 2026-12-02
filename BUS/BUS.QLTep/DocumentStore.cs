using System;
using System.IO;
using Controls.Interfaces;
using log4net;
using Models.Enums;
using Models.Helpers;
using Models.Interfaces.Core;
using Models.Models.Core;
using Models.ResourceFiles.FileManager;
using Models.ResourceFiles.Messages;

namespace BUS.QLTep;

public class DocumentStore : IDocumentStore
{
	private ILog _log;

	private string _tempFolder;

	private string _documentFolder;

	private IFileService _fileService;

	public DocumentStore(IFileService fileService, ILog log)
	{
		_log = log;
		_fileService = fileService;
		//string[] array = new string[2] { "Documents", "Temp" };
        string[] array = new string[2] { "HoSoKH", "Temp" };
        foreach (string path in array)
		{
			if (!Directory.Exists(PathHelper.MapPath(path)))
			{
				Directory.CreateDirectory(PathHelper.MapPath(path));
			}
		}
		_tempFolder = PathHelper.MapPath("Temp");
		//_documentFolder = PathHelper.MapPath("Documents");
        _documentFolder = PathHelper.MapPath("HoSoKH");
    }

	public string Download(FolderName folder, Guid guid, string fileName, out string errorMessage)
	{
		errorMessage = null;
		try
		{
			string text = "";
			switch (folder)
			{
			case FolderName.Temp:
				text = _tempFolder;
				// Tên file lấy từ DB (có thể bị ghi đè khi đồng bộ) — không cho phép chứa đường dẫn.
				fileName = FileHelper.SafeFileName(fileName);
				break;
			case FolderName.Documents:
				text = _documentFolder;
				fileName = FileHelper.SafeFileName(fileName);
				break;
			case FolderName.Customize:
				text = Path.GetDirectoryName(fileName);
				fileName = Path.GetFileName(fileName);
				break;
			}
			FileInfo fileInfo = new FileInfo(Path.Combine(text, fileName));
			if (folder != FolderName.Customize)
			{
				string text2 = Path.GetFullPath(text).TrimEnd(Path.DirectorySeparatorChar) + Path.DirectorySeparatorChar;
				if (!fileInfo.FullName.StartsWith(text2, StringComparison.OrdinalIgnoreCase))
				{
					errorMessage = Res_ValidationMessage.NotFoundData;
					_log.Error("Từ chối ghi file ngoài thư mục cho phép: " + fileName);
					return null;
				}
			}
			byte[] array = _fileService.Download(guid);
			if (array != null && array.Length != 0)
			{
				using (FileStream fileStream = new FileStream(fileInfo.FullName, FileMode.Create))
				{
					fileStream.Write(array, 0, array.Length);
				}
				return fileInfo.FullName;
			}
			errorMessage = Res_ValidationMessage.NotFoundData;
		}
		catch (IOException)
		{
			errorMessage = FileManagerRes.CantOverWrite;
		}
		catch (NotSupportedException ex2)
		{
			errorMessage = ex2.Message;
			_log.Error(ex2);
		}
		catch (Exception ex3)
		{
			errorMessage = ex3.Message;
			_log.Error(ex3);
		}
		return null;
	}

	public ResponseModel DeleteTempDocuments()
	{
		ResponseModel responseModel = new ResponseModel
		{
			Status = Status.Success
		};
		string[] files = Directory.GetFiles(_tempFolder);
		foreach (string path in files)
		{
			try
			{
				File.Delete(path);
			}
			catch (Exception ex)
			{
				responseModel.Status = Status.Fail;
				responseModel.Message = Res_Warning.SystemError + Environment.NewLine + ex.Message;
				return responseModel;
			}
		}
		return responseModel;
	}
}
