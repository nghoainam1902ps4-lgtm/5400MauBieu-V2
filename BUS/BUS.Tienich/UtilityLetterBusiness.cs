using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Linq;
using Controls.Interfaces;
using Ninject;
using Ninject.Parameters;
using Models.Enums;
using Models.Helpers;
using Models.Interfaces.Core;
using Models.Interfaces.Info;
using Models.Interfaces.Utility;
using Models.Models.Core;
using Models.Models.Info;
using Models.Models.Utility;
using Models.ResourceFiles.Messages;
using Models.ResourceFiles.Utility;

namespace BUS.Tienich;

public class UtilityLetterBusiness : IUtilityLetterBusiness
{
	private IFormOwner _owner;

	private IUtilityService _service;

	private IInfoService _infoService;

	private IDocumentStore _documentStore;

	private ILoading _loadingGenerater;

	public Action<string> ShowMessage { get; set; }

	public UtilityLetterBusiness(IUtilityService utilityService, IInfoService infoService, IDocumentStore documentStore)
	{
		_service = utilityService;
		_infoService = infoService;
		_documentStore = documentStore;
	}

	public void Init(IFormOwner owner)
	{
		_owner = owner;
	}

	public void CreateLetter(UserModel user, LetterCreateModel model, string filePath, Action complete)
	{
		ILoading loading = MauBieuIoc.Kernel.Get<ILoading>(new IParameter[0]).Init(_owner);
		loading.DoWork += delegate(object loadingSender, DoWorkEventArgs eLoading)
		{
			if (!string.IsNullOrEmpty(filePath) && (filePath.Contains("/") || filePath.Contains("\\")))
			{
				FileInfo fileInfo = new FileInfo(filePath);
				if (fileInfo.Exists)
				{
					model.FileName = fileInfo.Name;
					model.FileData = FileHelper.ReadFile(fileInfo.FullName, out var status);
					switch (status)
					{
					case FileStatus.Opening:
						ShowMessage(UtilityRes.FileOpening);
						break;
					case FileStatus.Error:
						ShowMessage(UtilityRes.FileError);
						break;
					}
				}
				else
				{
					ShowMessage(Res_ValidationMessage.NotFoundData);
				}
			}
			eLoading.Result = _service.CreateLetter(user, model);
		};
		loading.RunWorkerCompleted += delegate(object loadingSender, RunWorkerCompletedEventArgs eLoading)
		{
			ResponseModel responseModel = eLoading.Result as ResponseModel;
			if (responseModel.Status != Status.Success)
			{
				ShowMessage(responseModel.Message);
			}
			complete?.Invoke();
		};
		loading.RunWorkerAsync();
	}

	public void DeleteLetter(UserModel user, List<LetterListItemModel> deleteList, Action complete)
	{
		ILoading loading = MauBieuIoc.Kernel.Get<ILoading>(new IParameter[0]).Init(_owner);
		loading.DoWork += delegate(object loadingSender, DoWorkEventArgs eLoading)
		{
			ResponseModel responseModel = new ResponseModel
			{
				Status = Status.Success
			};
			foreach (LetterListItemModel delete in deleteList)
			{
				responseModel = _service.DeleteLetter(user, delete.Id);
				if (responseModel.Status != Status.Success)
				{
					break;
				}
			}
			eLoading.Result = responseModel;
		};
		loading.RunWorkerCompleted += delegate(object loadingSender, RunWorkerCompletedEventArgs eLoading)
		{
			ResponseModel responseModel2 = eLoading.Result as ResponseModel;
			if (responseModel2.Status != Status.Success)
			{
				ShowMessage(responseModel2.Message);
			}
			complete?.Invoke();
		};
		loading.RunWorkerAsync();
	}

	public void UpdateLetter(UserModel user, LetterEditModel model, string filePath, Action complete)
	{
		ILoading loading = MauBieuIoc.Kernel.Get<ILoading>(new IParameter[0]).Init(_owner);
		loading.DoWork += delegate(object loadingSender, DoWorkEventArgs eLoading)
		{
			if (!string.IsNullOrEmpty(filePath) && (filePath.Contains("/") || filePath.Contains("\\")))
			{
				FileInfo fileInfo = new FileInfo(filePath);
				if (fileInfo.Exists)
				{
					model.FileName = fileInfo.Name;
					model.FileData = FileHelper.ReadFile(fileInfo.FullName, out var status);
					switch (status)
					{
					case FileStatus.Opening:
						ShowMessage(UtilityRes.FileOpening);
						return;
					case FileStatus.Error:
						ShowMessage(UtilityRes.FileError);
						return;
					}
				}
				else
				{
					ShowMessage(Res_ValidationMessage.NotFoundData);
				}
			}
			eLoading.Result = _service.UpdateLetter(user, model);
		};
		loading.RunWorkerCompleted += delegate(object loadingSender, RunWorkerCompletedEventArgs eLoading)
		{
			ResponseModel responseModel = eLoading.Result as ResponseModel;
			if (responseModel.Status != Status.Success)
			{
				ShowMessage(responseModel.Message);
			}
			complete?.Invoke();
		};
		loading.RunWorkerAsync();
	}

	public void DownloadFile(string filePath, LetterEditModel model, Action<string> complete)
	{
		ILoading loading = MauBieuIoc.Kernel.Get<ILoading>(new IParameter[0]).Init(_owner);
		loading.DoWork += delegate(object loadingSender, DoWorkEventArgs eLoading)
		{
			if (string.IsNullOrEmpty(filePath))
			{
				ShowMessage(Res_ValidationMessage.NotFoundData);
			}
			else
			{
				if (!filePath.Contains("/") && !filePath.Contains("\\"))
				{
					if (string.IsNullOrEmpty(model.FileId))
					{
						ShowMessage(Res_ValidationMessage.NotFoundData);
						return;
					}
					filePath = _documentStore.Download(FolderName.Temp, Guid.Parse(model.FileId), model.FileName, out var errorMessage);
					if (!string.IsNullOrEmpty(errorMessage))
					{
						ShowMessage(errorMessage);
						goto IL_00f5;
					}
				}
				if (!File.Exists(filePath))
				{
					ShowMessage(Res_ValidationMessage.NotFoundData);
				}
				else if (!FileHelper.IsSafeToOpen(filePath))
				{
					// Không tự chạy file thực thi (.exe/.bat/.js...) dù tên file đến từ dữ liệu đồng bộ.
					ShowMessage("Không mở loại tập tin này: " + Path.GetFileName(filePath));
				}
				else
				{
					Process.Start(filePath);
				}
			}
			goto IL_00f5;
			IL_00f5:
			eLoading.Result = filePath;
		};
		loading.RunWorkerCompleted += delegate(object loadingSender, RunWorkerCompletedEventArgs eLoading)
		{
			string obj = eLoading.Result as string;
			complete?.Invoke(obj);
		};
		loading.RunWorkerAsync();
	}

	public List<LetterListItemModel> GetLetters(UserModel user)
	{
		return _service.GetLetters(user);
	}

	public LetterEditModel GetUpdateLetter(UserModel user, Guid letterId)
	{
		return _service.GetUpdateLetter(user, letterId);
	}

	public ResponseModel<string[][]> LoadExcelData(string filePath)
	{
		return ExcelHelper.Read(filePath, 1, thousandFormat: false, keepRawText: true);
	}

	public byte[] Download(UserModel user, Guid remoteFileId)
	{
		return _service.Download(user, remoteFileId);
	}

	public List<LetterButtonModel> GetButtonLetters(UserModel user)
	{
		return (from m in GetLetters(user)
			select new LetterButtonModel
			{
				Title = m.Title,
				FileId = m.FileId,
				Note = m.Note,
				RemoteFileName = m.FileName
			}).ToList();
	}

	public List<InfoBranchModel> GetBranchInfos(UserModel user)
	{
		return _infoService.GetBranchInfo(user, user.BranchSiteId);
	}

	public List<InfoPersonalModel> GetPersonalInfos(UserModel user)
	{
		return _infoService.GetPersonalInfo(user);
	}

	public void GenerateDocument(UserModel user, LetterButtonModel letterButton, DocxGenerateList generateList, Action<bool> completeAction, Action<string> reportAction)
	{
		_loadingGenerater = MauBieuIoc.Kernel.Get<ILoading>(new IParameter[0]).Init(_owner);
		Guid remoteFileId = Guid.Parse(letterButton.FileId);
		string title = letterButton.Title;
		string fileName = letterButton.RemoteFileName;
		_loadingGenerater.DoWork += delegate(object loadingSender, DoWorkEventArgs eLoading)
		{
			ResponseModel<string> responseModel = new ResponseModel<string>();
            //string text = PathHelper.MapPath("Documents");
            string text = PathHelper.MapPath("HoSoKH");
            if (!Directory.Exists(text))
			{
				Directory.CreateDirectory(text);
			}
			string text2 = PathHelper.MapPath("Temp");
			string extension = Path.GetExtension(fileName);
			Guid guid = remoteFileId;
			string text3 = text2 + "\\" + guid.ToString() + extension;
			byte[] array = Download(user, remoteFileId);
			if (array.Length != 0)
			{
				if (!Directory.Exists(text2))
				{
					Directory.CreateDirectory(text2);
				}
				File.WriteAllBytes(text3, array);
			}
			else if (array.Length == 0)
			{
				responseModel.Status = Status.NotFound;
				responseModel.Message = UtilityRes.LetterNotFound;
				goto IL_0439;
			}
			FileInfo fileInfo = new FileInfo(text3);
			if (!fileInfo.Exists)
			{
				responseModel.Status = Status.NotFound;
				responseModel.Message = UtilityRes.LetterNotFound;
			}
			else
			{
				int num = 1;
				title = StringHelper.MakeAlias(title);
				string text4 = $"{text}\\{title}{extension}";
				while (File.Exists(text4))
				{
					text4 = $"{text}\\{title}({num++}){extension}";
					if (num == 10000000)
					{
						text4 = $"{text}\\{title}-{DateTime.Now.ToFileTime()}{extension}";
						break;
					}
				}
				FileInfo fileInfo2 = fileInfo.CopyTo(text4, overwrite: true);
				try
				{
					// File tạm Temp\{guid} chỉ dùng để sao chép; xoá ngay để không đọng lại.
					fileInfo.Delete();
				}
				catch (Exception ex)
				{
					ApcLog.Logger.Error(ex);
				}
				string extLower = fileInfo2.Extension.ToLowerInvariant();
				if (extLower != ".doc" && extLower != ".docx" && extLower != ".docm")
				{
					responseModel.Status = Status.Success;
					responseModel.Data = fileInfo2.FullName;
				}
				else
				{
					List<string> attributes = DocxHelper.GetAttributes(fileInfo2.FullName);
					DocxGenerateList docxGenerateList = new DocxGenerateList
					{
						FilePath = fileInfo2.FullName,
						Pages = new List<DocxGenerateItem>(),
						GeneralInfo = new List<DocxKeyValue>()
					};
					if (attributes != null)
					{
						foreach (DocxKeyValue item in generateList.GeneralInfo)
						{
							if (attributes.Contains(item.Key))
							{
								docxGenerateList.GeneralInfo.Add(new DocxKeyValue
								{
									Key = item.Key,
									Value = item.Value
								});
							}
						}
					}
					ResponseModel<string[][]> responseModel2 = ExcelHelper.Read(generateList.FilePath, 1, thousandFormat: false, keepRawText: true);
					if (responseModel2.Status != Status.Success)
					{
						ShowMessage(responseModel2.Message);
					}
					else
					{
						Dictionary<int, string> dictionary = new Dictionary<int, string>();
						if (attributes != null)
						{
							int num2 = responseModel2.Data[0].Length;
							for (int i = 0; i < num2; i++)
							{
								string text5 = responseModel2.Data[0][i]?.Trim();
								if (!dictionary.ContainsKey(i) && attributes.Contains("[" + text5 + "]"))
								{
									dictionary.Add(i, text5);
								}
							}
						}
						for (int j = 1; j < responseModel2.Data.Length; j++)
						{
							string[] array2 = responseModel2.Data[j];
							DocxGenerateItem docxGenerateItem = new DocxGenerateItem
							{
								Properties = new List<DocxKeyValue>()
							};
							foreach (KeyValuePair<int, string> item2 in dictionary)
							{
								docxGenerateItem.Properties.Add(new DocxKeyValue
								{
									Key = "[" + item2.Value + "]",
									Value = array2[item2.Key]
								});
							}
							docxGenerateList.Pages.Add(docxGenerateItem);
						}
						ResponseModel responseModel3 = DocxHelper.Generate(docxGenerateList, _loadingGenerater, delegate(DocxGenerateReport report)
						{
							_loadingGenerater.ReportProgress(0, report);
						});
						responseModel.Status = responseModel3.Status;
						responseModel.Data = fileInfo2.FullName;
						responseModel.Message = responseModel3.Message;
					}
				}
			}
			goto IL_0439;
			IL_0439:
			eLoading.Result = responseModel;
		};
		_loadingGenerater.RunWorkerCompleted += delegate(object loadingSender, RunWorkerCompletedEventArgs eLoading)
		{
			if (!eLoading.Cancelled)
			{
				if (eLoading.Result is ResponseModel<string> responseModel4)
				{
					if (responseModel4.Status != Status.Success)
					{
						ShowMessage?.Invoke(responseModel4.Message);
					}
					else
					{
						FileInfo fileInfo3 = new FileInfo(responseModel4.Data);
						if (fileInfo3.Exists && FileHelper.IsSafeToOpen(fileInfo3.FullName))
						{
							Process.Start(fileInfo3.FullName);
						}
						else
						{
							ShowMessage?.Invoke(Res_ValidationMessage.NotFoundData);
						}
					}
				}
				else
				{
					ShowMessage?.Invoke(Res_Warning.SystemError);
				}
				completeAction?.Invoke(obj: true);
			}
		};
		_loadingGenerater.ProgressChanged += delegate(object loadingSender, ProgressChangedEventArgs eLoading)
		{
			if (eLoading.UserState is DocxGenerateReport docxGenerateReport)
			{
				reportAction?.Invoke(string.Format(UtilityRes.ProcessingDocx, docxGenerateReport.ItemIndex, docxGenerateReport.Total));
			}
		};
		_loadingGenerater.RunWorkerAsync();
	}

	public void CancelLoading()
	{
		_loadingGenerater?.CancelAsync();
	}

	public void CreateButtonTemplate(UserModel user, LetterCreateModel model, Action<LetterButtonModel> result)
	{
		ILoading loading = MauBieuIoc.Kernel.Get<ILoading>(new IParameter[0]).Init(_owner);
		loading.DoWork += delegate(object loadingSender, DoWorkEventArgs eLoading)
		{
			if (!string.IsNullOrEmpty(model.FileName) && (model.FileName.Contains("/") || model.FileName.Contains("\\")))
			{
				FileInfo fileInfo = new FileInfo(model.FileName);
				if (fileInfo.Exists)
				{
					model.FileName = fileInfo.Name;
					model.FileData = FileHelper.ReadFile(fileInfo.FullName, out var status);
					switch (status)
					{
					case FileStatus.Opening:
						ShowMessage(UtilityRes.FileOpening);
						break;
					case FileStatus.Error:
						ShowMessage(UtilityRes.FileError);
						break;
					}
					string fileId = _service.CreateFileId(user, model.FileData);
					LetterButtonModel result2 = new LetterButtonModel
					{
						FileId = fileId,
						Title = model.FileName,
						RemoteFileName = model.FileName
					};
					eLoading.Result = result2;
				}
				else
				{
					ShowMessage?.Invoke(UtilityRes.NotFoundFile);
				}
			}
		};
		loading.RunWorkerCompleted += delegate(object loadingSender, RunWorkerCompletedEventArgs eLoading)
		{
			result?.Invoke(eLoading.Result as LetterButtonModel);
		};
		loading.RunWorkerAsync();
	}
}
