using System;
using System.Collections.Generic;
using System.IO;
using System.Text.RegularExpressions;
using Models.Enums;
using Models.Helpers;
using Models.Interfaces.FileManager;
using Models.Interfaces.Server;
using Models.Models.Core;
using Models.Models.FileManager;

namespace MSel.QLTep;

public class FileManagerService : SecurityService, IFileManagerService
{
	private IFileStore _fileStore;

	private IFileManagerRepository _fileManagerRepository;

	public FileManagerService(IFileManagerRepository fileManagerRepository, IFileStore fileStore)
	{
		_fileStore = fileStore;
		_fileManagerRepository = fileManagerRepository;
	}

	public byte[] Download(UserModel user, Guid fileId)
	{
		return _fileManagerRepository.Download(user, fileId);
	}

	public List<FolderModel> GetFolders(UserModel user)
	{
		return _fileManagerRepository.GetFolders(user);
	}

	public FileCollectionInfoModel GetFileByFolderId(UserModel user, Guid folderId)
	{
		return _fileManagerRepository.GetFileByFolderId(user, folderId);
	}

	public FileCollectionInfoModel SearchFiles(UserModel user, Guid? folderId, string fileName)
	{
		return _fileManagerRepository.SearchFiles(user, folderId, fileName);
	}

	public ResponseModel<Guid> Upload(UserModel user, Guid folderId, string name, byte[] fileData)
	{
		return _fileManagerRepository.Upload(user, folderId, name, fileData);
	}

	public ResponseModel Replace(UserModel user, Guid fileId, string fileName, byte[] fileData)
	{
		return _fileManagerRepository.Replace(user, fileId, fileName, fileData);
	}

	public int Delete(UserModel user, List<Guid> ids, out string[] errors)
	{
		return _fileManagerRepository.Delete(user, ids, out errors);
	}

	public ResponseModel AddFolder(UserModel user, AddFolderModel model)
	{
		return _fileManagerRepository.AddFolder(user, model);
	}

	public ResponseModel DeleteFolder(UserModel user, Guid id)
	{
		return _fileManagerRepository.DeleteFolder(user, id);
	}

	public UpdateFolderModel GetUpdateModel(UserModel user, Guid id)
	{
		return _fileManagerRepository.GetUpdateModel(user, id);
	}

	public ResponseModel UpdateFolderModel(UserModel user, UpdateFolderModel model)
	{
		ResponseModel responseModel = new ResponseModel();
		ValidationResult validationResult = ValidateHelper.Validate(model);
		if (validationResult.IsValid)
		{
			responseModel = _fileManagerRepository.UpdateFolder(user, model);
		}
		else
		{
			responseModel.Status = Status.Fail;
			responseModel.Message = validationResult.ErrorMessage;
		}
		return responseModel;
	}

	public ResponseModel UpdateDocumentFile(FileDocumentEdit model)
	{
		return _fileManagerRepository.UpdateDocumentFile(model);
	}

	public List<string> GetFileIdInUse(UserModel user)
	{
		return _fileManagerRepository.GetFileIdInUse(user);
	}

	public List<FileButtonInUseViewModel> GetButtonInUses(UserModel user, string fileId, int fromFileType)
	{
		return _fileManagerRepository.GetButtonInUses(user, fileId, fromFileType);
	}

	public List<FileTemplateListViewModel> GetTemplateList(UserModel user, TemplateFilterDto filter)
	{
		return _fileManagerRepository.GetTemplateList(user, filter);
	}

	public DocumentEditModel GetUpdateTemplateDocument(UserModel user, Guid documentId)
	{
		return _fileManagerRepository.GetUpdateTemplateDocument(user, documentId);
	}

	public ResponseModel UpdateTemplateDocument(UserModel user, DocumentEditModel model)
	{
		return _fileManagerRepository.UpdateTemplateDocument(user, model);
	}

	public List<FileInfoModel> CheckingFile(string path = "MauHoSo")
	{
		List<FileInfoModel> list = new List<FileInfoModel>();
		DirectoryInfo directoryInfo = new DirectoryInfo(PathHelper.MapPath(path));
		if (!directoryInfo.Exists)
		{
			return list;
		}
		FileInfo[] files = directoryInfo.GetFiles();
		foreach (FileInfo fileInfo in files)
		{
			if (!string.IsNullOrEmpty(Regex.Match(Path.GetFileName(fileInfo.Name), "^[\\w]{8}-[\\w]{4}-[\\w]{4}-[\\w]{4}-[\\w]{12}$").Value))
			{
				list.Add(new FileInfoModel
				{
					FileId = fileInfo.Name,
					Modified = fileInfo.CreationTime
				});
			}
		}
		return _fileManagerRepository.CheckingFile(list, 10);
	}

	public ResponseModel<int> DeleteFiles(List<Guid> ids)
	{
		ResponseModel<int> responseModel = new ResponseModel<int>
		{
			Data = 0
		};
		foreach (Guid id in ids)
		{
			if (_fileStore.Delete(id))
			{
				responseModel.Data++;
			}
		}
		responseModel.Status = Status.Success;
		return responseModel;
	}

	public List<FolderModel> SearchFolder(UserModel user, string folderName)
	{
		return _fileManagerRepository.SearchFolder(user, folderName);
	}

	public ResponseModel<string> ChangeFileName(FileInfoModel fileInfo)
	{
		return _fileManagerRepository.ChangeFileName(fileInfo);
	}

	public ResponseModel<Guid> ChangeFileFolder(ChangeFileFolderModel changeModel)
	{
		return _fileManagerRepository.ChangeFileFolder(changeModel);
	}
}
