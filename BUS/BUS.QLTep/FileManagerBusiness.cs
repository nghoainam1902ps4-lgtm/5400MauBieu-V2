using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using Ninject;
using Ninject.Parameters;
using Models.Enums;
using Models.Helpers;
using Models.Interfaces.Core;
using Models.Interfaces.FileManager;
using Models.Models.Core;
using Models.Models.FileManager;
using Models.ResourceFiles.Messages;

namespace BUS.QLTep;

public class FileManagerBusiness : IFileManagerBusiness
{
	private IFormOwner _owner;

	private IFileManagerService _fileManagerService;

	public Action<string> ShowMessage { get; set; }

	public FileManagerBusiness(IFileManagerService fileManagerService)
	{
		_fileManagerService = fileManagerService;
	}

	public void Init(IFormOwner owner)
	{
		_owner = owner;
	}

	public int Upload(UserModel user, Guid folderId, string[] filePaths, out string[] errors)
	{
		int num = 0;
		List<string> list = new List<string>();
		foreach (string text in filePaths)
		{
			FileInfo fileInfo = new FileInfo(text);
			try
			{
				FileStatus status;
				byte[] fileData = FileHelper.ReadFile(text, out status);
				if (status == FileStatus.Success)
				{
					ResponseModel<Guid> responseModel = _fileManagerService.Upload(user, folderId, fileInfo.Name, fileData);
					if (responseModel.Status == Status.Success)
					{
						num++;
					}
					else
					{
						list.Add(responseModel.Message + ":" + fileInfo.Name);
					}
				}
				else
				{
					list.Add(EnumHelper.GetDescription(status) + ":" + fileInfo.Name);
				}
			}
			catch (Exception)
			{
				list.Add(Res_Warning.SystemError + ":" + fileInfo.FullName);
			}
		}
		errors = list.ToArray();
		return num;
	}

	public ResponseModel Replace(UserModel user, Guid fileId, string filePath)
	{
		FileInfo fileInfo = new FileInfo(filePath);
		FileStatus status;
		byte[] fileData = FileHelper.ReadFile(filePath, out status);
		if (status == FileStatus.Success)
		{
			return _fileManagerService.Replace(user, fileId, fileInfo.Name, fileData);
		}
		string message = EnumHelper.GetDescription(status) + ":" + fileInfo.Name;
		return new ResponseModel
		{
			Status = Status.Fail,
			Message = message
		};
	}

	public List<FolderModel> GetFolders(UserModel user)
	{
		List<FolderModel> list = _fileManagerService.GetFolders(user);
		if (list == null)
		{
			list = new List<FolderModel>();
		}
		return list;
	}

	public FileCollectionInfoModel GetFileByFolderId(UserModel user, Guid folderId)
	{
		FileCollectionInfoModel fileCollectionInfoModel = _fileManagerService.GetFileByFolderId(user, folderId);
		if (fileCollectionInfoModel == null)
		{
			fileCollectionInfoModel = new FileCollectionInfoModel
			{
				Id = folderId,
				Files = new List<FileInfoModel>()
			};
		}
		return fileCollectionInfoModel;
	}

	public FileCollectionInfoModel SearchFiles(UserModel user, Guid? folderId, string fileName)
	{
		FileCollectionInfoModel fileCollectionInfoModel = _fileManagerService.SearchFiles(user, folderId, fileName);
		if (fileCollectionInfoModel == null)
		{
			fileCollectionInfoModel = new FileCollectionInfoModel
			{
				Id = folderId,
				Files = new List<FileInfoModel>()
			};
		}
		return fileCollectionInfoModel;
	}

	public int Delete(UserModel user, List<Guid> ids, out string[] errors)
	{
		return _fileManagerService.Delete(user, ids, out errors);
	}

	public List<string> GetFileIdInUse(UserModel user)
	{
		return _fileManagerService.GetFileIdInUse(user);
	}

	public void GetButtonInUses(UserModel user, string fileId, int fromFileType, Action<List<FileButtonInUseViewModel>> complete)
	{
		ILoading loading = MauBieuIoc.Kernel.Get<ILoading>(new IParameter[0]).Init(_owner);
		loading.DoWork += delegate(object loadingSender, DoWorkEventArgs eLoading)
		{
			List<FileButtonInUseViewModel> buttonInUses = _fileManagerService.GetButtonInUses(user, fileId, fromFileType);
			eLoading.Result = buttonInUses;
		};
		loading.RunWorkerCompleted += delegate(object loadingSender, RunWorkerCompletedEventArgs eLoading)
		{
			List<FileButtonInUseViewModel> obj = eLoading.Result as List<FileButtonInUseViewModel>;
			complete?.Invoke(obj);
		};
		loading.RunWorkerAsync();
	}

	public List<FileButtonInUseViewModel> GetButtonInUses(UserModel user, string fileId, int fromFileType)
	{
		return _fileManagerService.GetButtonInUses(user, fileId, fromFileType);
	}

	public void GetTemplateList(UserModel user, TemplateFilterDto filter, Action<List<FileTemplateListViewModel>> complete)
	{
		ILoading loading = MauBieuIoc.Kernel.Get<ILoading>(new IParameter[0]).Init(_owner);
		loading.DoWork += delegate(object loadingSender, DoWorkEventArgs eLoading)
		{
			List<FileTemplateListViewModel> templateList = _fileManagerService.GetTemplateList(user, filter);
			eLoading.Result = templateList;
		};
		loading.RunWorkerCompleted += delegate(object loadingSender, RunWorkerCompletedEventArgs eLoading)
		{
			List<FileTemplateListViewModel> obj = eLoading.Result as List<FileTemplateListViewModel>;
			complete?.Invoke(obj);
		};
		loading.RunWorkerAsync();
	}

	void IFileManagerBusiness.GetUpdateTemplateDocument(UserModel user, Guid documentId, Action<DocumentEditModel> complete)
	{
		ILoading loading = MauBieuIoc.Kernel.Get<ILoading>(new IParameter[0]).Init(_owner);
		loading.DoWork += delegate(object loadingSender, DoWorkEventArgs eLoading)
		{
			DocumentEditModel updateTemplateDocument = _fileManagerService.GetUpdateTemplateDocument(user, documentId);
			eLoading.Result = updateTemplateDocument;
		};
		loading.RunWorkerCompleted += delegate(object loadingSender, RunWorkerCompletedEventArgs eLoading)
		{
			DocumentEditModel obj = eLoading.Result as DocumentEditModel;
			complete?.Invoke(obj);
		};
		loading.RunWorkerAsync();
	}

	public void UpdateTemplateDocument(UserModel user, DocumentEditModel model, Action<ResponseModel> complete)
	{
		ILoading loading = MauBieuIoc.Kernel.Get<ILoading>(new IParameter[0]).Init(_owner);
		loading.DoWork += delegate(object loadingSender, DoWorkEventArgs eLoading)
		{
			ResponseModel result = _fileManagerService.UpdateTemplateDocument(user, model);
			eLoading.Result = result;
		};
		loading.RunWorkerCompleted += delegate(object loadingSender, RunWorkerCompletedEventArgs eLoading)
		{
			ResponseModel obj = eLoading.Result as ResponseModel;
			complete?.Invoke(obj);
		};
		loading.RunWorkerAsync();
	}

	public List<FolderModel> SearchFolder(UserModel user, string folderName)
	{
		List<FolderModel> list = _fileManagerService.SearchFolder(user, folderName);
		if (list == null)
		{
			list = new List<FolderModel>();
		}
		return list;
	}
}
