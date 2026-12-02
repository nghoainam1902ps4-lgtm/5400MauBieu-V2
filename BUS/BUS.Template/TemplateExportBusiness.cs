using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Windows.Forms;
using Controls.Interfaces;
using Newtonsoft.Json;
using Ninject;
using Ninject.Parameters;
using Models.Enums;
using Models.Helpers;
using Models.Interfaces.Core;
using Models.Interfaces.Template;
using Models.Models.Core;
using Models.Models.Template;
using Models.Models.Template.ExportModels;
using Models.ResourceFiles.Messages;
using Models.ResourceFiles.Template;

namespace BUS.Template;

public class TemplateExportBusiness : ITemplateExportBusiness
{
	private UserModel _user;

	private IFormOwner _owner;

	private IDocumentStore _documentStore;

	private ITemplateFolderService _templateFolderService;

	private ITemplateAttributeService _templateAttributeService;

	public Action<string> ShowMessages { get; set; }

	public Action<string> ShowErrors { get; set; }

	public string TempFolderPath => Directory.GetCurrentDirectory() + "\\TempFolder\\";

	public TemplateExportBusiness(ITemplateFolderService templateFolderService, IDocumentStore documentStore, ITemplateAttributeService templateAttributeService)
	{
		_documentStore = documentStore;
		_templateAttributeService = templateAttributeService;
		_templateFolderService = templateFolderService;
	}

	public void Init(IFormOwner owner, UserModel user)
	{
		_user = user;
		_owner = owner;
	}

	public void ExportProfile(FolderListItemModel selectedFolder, Action<ResponseModel<string>> complete)
	{
		if (selectedFolder == null)
		{
			ShowMessages?.Invoke(TemplateRes.NoItemSelected);
			return;
		}
		TemplateProfileExportModel TemplateProfileExport = _templateFolderService.GetTemplateProfileExport(_user, selectedFolder.Id);
		string fileName = "";
		if (TemplateProfileExport != null)
		{
			fileName = ToolHelper.RemoveSpecialCharacters(TemplateProfileExport.Title);
		}
		else
		{
			ShowMessages?.Invoke(TemplateRes.NoItemSelected);
		}
		ISaveFileDialog sfd = MauBieuIoc.Kernel.Get<ISaveFileDialog>(new IParameter[0]).Init("Backup file (*.zip)|*.zip", "zip", true, true);
		sfd.FileName = fileName;
		if (!sfd.ShowDialog())
		{
			return;
		}
		ILoading loading = MauBieuIoc.Kernel.Get<ILoading>(new IParameter[0]).Init(_owner);
		loading.DoWork += delegate(object loadingSender, DoWorkEventArgs eLoading)
		{
			ResponseModel<string> responseModel = new ResponseModel<string>();
			try
			{
				DirectoryInfo directoryInfo = new DirectoryInfo(Path.GetDirectoryName(sfd.FileName) + "\\" + Path.GetFileNameWithoutExtension(sfd.FileName));
				if (!directoryInfo.Exists)
				{
					directoryInfo.Create();
				}
				foreach (TemplateDocumentExportModel document in TemplateProfileExport.Documents)
				{
					string errorMessage = null;
					if (!string.IsNullOrEmpty(document.FileId) && Guid.TryParse(document.FileId, out var result))
					{
						string text = _documentStore.Download(FolderName.Temp, result, document.FileName, out errorMessage);
						if (!string.IsNullOrWhiteSpace(text))
						{
							FileInfo fileInfo = new FileInfo(text);
							if (fileInfo.Exists)
							{
								string path = (document.FileName = StringHelper.MakeAlias(fileInfo.Name, removeSpecialChar: false, KeepUpper: true, KeepSpace: true));
								string fileNameWithoutExtension = Path.GetFileNameWithoutExtension(path);
								string extension = Path.GetExtension(path);
								string text3 = $"{directoryInfo.FullName}\\{fileNameWithoutExtension}{extension}";
								int num = 1;
								while (File.Exists(text3))
								{
									path = fileNameWithoutExtension + "(" + num + ")" + extension;
									text3 = $"{directoryInfo.FullName}\\{path}";
									document.FileName = path;
									num++;
								}
								File.Move(text, text3);
							}
						}
					}
				}
				string value = JsonConvert.SerializeObject(TemplateProfileExport, Formatting.Indented);
				using (StreamWriter streamWriter = new StreamWriter(directoryInfo.FullName + "/export.apc"))
				{
					streamWriter.Write(value);
				}
				ZipHelper.Zip(directoryInfo.FullName, directoryInfo.FullName + ".zip");
				Directory.Delete(directoryInfo.FullName, recursive: true);
				responseModel.Status = Status.Success;
				responseModel.Message = Res_Messages.UpdateSuccess;
				responseModel.Data = sfd.FileName;
			}
			catch (Exception ex)
			{
				responseModel.Status = Status.Fail;
				responseModel.Message = Res_Warning.SystemError + Environment.NewLine + ex.Message;
			}
			eLoading.Result = responseModel;
		};
		loading.RunWorkerCompleted += delegate(object loadingSender, RunWorkerCompletedEventArgs eLoading)
		{
			ResponseModel<string> responseModel2 = eLoading.Result as ResponseModel<string>;
			if (responseModel2.Status != Status.Success)
			{
				ShowMessages?.Invoke(responseModel2.Message);
			}
			else
			{
				complete?.Invoke(responseModel2);
			}
		};
		loading.RunWorkerAsync();
	}

	public bool ExportProfileOnly(FolderListItemModel selectedFolder, string tempFolder, string zipName)
	{
		if (selectedFolder == null)
		{
			return false;
		}
		TemplateProfileExportModel templateProfileExport = _templateFolderService.GetTemplateProfileExport(_user, selectedFolder.Id);
		string text = "";
		if (templateProfileExport != null)
		{
			text = ToolHelper.RemoveSpecialCharacters(templateProfileExport.Title);
		}
		else
		{
			ShowMessages?.Invoke(TemplateRes.NoItemSelected);
		}
		DirectoryInfo directoryInfo = new DirectoryInfo(tempFolder + "\\" + text);
		if (!directoryInfo.Exists)
		{
			directoryInfo.Create();
		}
		foreach (TemplateDocumentExportModel document in templateProfileExport.Documents)
		{
			if (string.IsNullOrEmpty(document.FileId) || !Guid.TryParse(document.FileId, out var result))
			{
				continue;
			}
			string errorMessage;
			string text2 = _documentStore.Download(FolderName.Temp, result, document.FileName, out errorMessage);
			if (string.IsNullOrWhiteSpace(text2))
			{
				continue;
			}
			FileInfo fileInfo = new FileInfo(text2);
			if (fileInfo.Exists)
			{
				string path = (document.FileName = StringHelper.MakeAlias(fileInfo.Name, removeSpecialChar: false, KeepUpper: true, KeepSpace: true));
				string fileNameWithoutExtension = Path.GetFileNameWithoutExtension(path);
				string extension = Path.GetExtension(path);
				string text4 = $"{directoryInfo.FullName}\\{fileNameWithoutExtension}{extension}";
				int num = 1;
				while (File.Exists(text4))
				{
					path = fileNameWithoutExtension + "(" + num + ")" + extension;
					text4 = $"{directoryInfo.FullName}\\{path}";
					document.FileName = path;
					num++;
				}
				File.Move(text2, text4);
			}
		}
		string value = JsonConvert.SerializeObject(templateProfileExport, Formatting.Indented);
		using (StreamWriter streamWriter = new StreamWriter(directoryInfo.FullName + "/export.apc"))
		{
			streamWriter.Write(value);
		}
		ZipHelper.Zip(directoryInfo.FullName, tempFolder + "\\" + zipName);
		Directory.Delete(directoryInfo.FullName, recursive: true);
		return true;
	}

	public void GetAllColumns(Action<List<AllColumnsExportViewModel>> complete)
	{
		ILoading loading = MauBieuIoc.Kernel.Get<ILoading>(new IParameter[0]).Init(_owner);
		loading.DoWork += delegate(object loadingSender, DoWorkEventArgs eLoading)
		{
			List<AllColumnsExportViewModel> allColumns = _templateAttributeService.GetAllColumns(_user);
			eLoading.Result = allColumns;
		};
		loading.RunWorkerCompleted += delegate(object loadingSender, RunWorkerCompletedEventArgs eLoading)
		{
			List<AllColumnsExportViewModel> obj = eLoading.Result as List<AllColumnsExportViewModel>;
			complete?.Invoke(obj);
		};
		loading.RunWorkerAsync();
	}

	public void SaveCreatedGroup(ExportExcelTemplateModel model, Action complete)
	{
		ILoading loading = MauBieuIoc.Kernel.Get<ILoading>(new IParameter[0]).Init(_owner);
		loading.DoWork += delegate(object loadingSender, DoWorkEventArgs eLoading)
		{
			ResponseModel responseModel = new ResponseModel();
			if (model.Value.Length > 4000)
			{
				responseModel.Status = Status.Fail;
				responseModel.Message = TemplateRes.CantSaveMaxLength;
				eLoading.Result = responseModel;
			}
			else
			{
				responseModel = _templateAttributeService.SaveCreatedGroup(_user, model);
				eLoading.Result = responseModel;
			}
		};
		loading.RunWorkerCompleted += delegate(object loadingSender, RunWorkerCompletedEventArgs eLoading)
		{
			ResponseModel responseModel2 = eLoading.Result as ResponseModel;
			if (responseModel2.Status == Status.Success)
			{
				complete?.Invoke();
			}
			else
			{
				ShowMessages?.Invoke(responseModel2.Message);
			}
		};
		loading.RunWorkerAsync();
	}

	public void GetCreatedGroup(Action<List<ExportCreatedGroupViewModel>> complete)
	{
		ILoading loading = MauBieuIoc.Kernel.Get<ILoading>(new IParameter[0]).Init(_owner);
		loading.DoWork += delegate(object loadingSender, DoWorkEventArgs eLoading)
		{
			List<ExportCreatedGroupViewModel> list = new List<ExportCreatedGroupViewModel>();
			foreach (ExportCreatedGroupModel item in _templateAttributeService.GetCreatedGroup(_user))
			{
				List<ColumnsCheckedExportModel> list2 = JsonHelper.Deserialize<List<ColumnsCheckedExportModel>>(item.Value);
				list.Add(new ExportCreatedGroupViewModel
				{
					Id = item.Id,
					Title = item.Title,
					CountNumber = list2.Count
				});
			}
			eLoading.Result = list;
		};
		loading.RunWorkerCompleted += delegate(object loadingSender, RunWorkerCompletedEventArgs eLoading)
		{
			List<ExportCreatedGroupViewModel> obj = eLoading.Result as List<ExportCreatedGroupViewModel>;
			complete?.Invoke(obj);
		};
		loading.RunWorkerAsync();
	}

	public void GetUpdateGroup(Guid _selectedGroupId, Action<ExportUpdateGroupViewModel> complete)
	{
		ILoading loading = MauBieuIoc.Kernel.Get<ILoading>(new IParameter[0]).Init(_owner);
		loading.DoWork += delegate(object loadingSender, DoWorkEventArgs eLoading)
		{
			ResponseModel<ExportUpdateGroupViewModel> responseModel = new ResponseModel<ExportUpdateGroupViewModel>
			{
				Data = new ExportUpdateGroupViewModel()
			};
			ExportUpdateGroupBindModel updateGroup = _templateAttributeService.GetUpdateGroup(_user, _selectedGroupId);
			if (updateGroup != null)
			{
				List<ColumnsCheckedExportModel> list = JsonHelper.Deserialize<List<ColumnsCheckedExportModel>>(updateGroup.Value);
				responseModel.Data = new ExportUpdateGroupViewModel
				{
					Id = updateGroup.Id,
					Title = updateGroup.Title
				};
				responseModel.Data.AllColumns = new List<AllColumnsExportViewModel>();
				if (list != null)
				{
					responseModel.Data.CheckedColumns = new List<Guid>();
					foreach (ColumnsCheckedExportModel item in list)
					{
						if (item != null)
						{
							responseModel.Data.CheckedColumns.Add(item.Id);
						}
					}
				}
				if (updateGroup.AllColumns != null)
				{
					foreach (AllColumnsExportViewModel allColumn in updateGroup.AllColumns)
					{
						if (allColumn != null)
						{
							responseModel.Data.AllColumns.Add(new AllColumnsExportViewModel
							{
								Id = allColumn.Id,
								Title = allColumn.Title
							});
						}
					}
				}
			}
			eLoading.Result = responseModel.Data;
		};
		loading.RunWorkerCompleted += delegate(object loadingSender, RunWorkerCompletedEventArgs eLoading)
		{
			ExportUpdateGroupViewModel obj = eLoading.Result as ExportUpdateGroupViewModel;
			complete?.Invoke(obj);
		};
		loading.RunWorkerAsync();
	}

	public void UpdateGroup(ExportUpdateGroupModel model, Action complete)
	{
		ILoading loading = MauBieuIoc.Kernel.Get<ILoading>(new IParameter[0]).Init(_owner);
		loading.DoWork += delegate(object loadingSender, DoWorkEventArgs eLoading)
		{
			ResponseModel responseModel = new ResponseModel();
			if (model.Value.Length > 4000)
			{
				responseModel.Status = Status.Fail;
				responseModel.Message = TemplateRes.CantSaveMaxLength;
				eLoading.Result = responseModel;
			}
			else
			{
				responseModel = _templateAttributeService.UpdateGroup(_user, model);
				eLoading.Result = responseModel;
			}
		};
		loading.RunWorkerCompleted += delegate(object loadingSender, RunWorkerCompletedEventArgs eLoading)
		{
			ResponseModel responseModel2 = eLoading.Result as ResponseModel;
			if (responseModel2.Status == Status.Success)
			{
				complete?.Invoke();
			}
			else
			{
				ShowMessages?.Invoke(responseModel2.Message);
			}
		};
		loading.RunWorkerAsync();
	}

	public void Delete(List<Guid> listIds, Action complete)
	{
		ILoading loading = MauBieuIoc.Kernel.Get<ILoading>(new IParameter[0]).Init(_owner);
		loading.DoWork += delegate(object loadingSender, DoWorkEventArgs eLoading)
		{
			ResponseModel result = _templateAttributeService.DeleteGroup(_user, listIds);
			eLoading.Result = result;
		};
		loading.RunWorkerCompleted += delegate(object loadingSender, RunWorkerCompletedEventArgs eLoading)
		{
			ResponseModel responseModel = eLoading.Result as ResponseModel;
			if (responseModel.Status == Status.Success)
			{
				complete?.Invoke();
			}
			else
			{
				ShowMessages?.Invoke(responseModel.Message);
			}
		};
		loading.RunWorkerAsync();
	}

	public void ExportModule(UserModel user, ILoading loading, ITemplateCategoryService _templateCategoryService, ModuleListItemModel group)
	{
		if (group != null)
		{
			SaveFileDialog saveFileMain = new SaveFileDialog();
			saveFileMain.Filter = "Backup file (*.Menu)|*.Menu";
			saveFileMain.FileName = ToolHelper.RemoveSpecialCharacters(group.Title);
			if (saveFileMain.ShowDialog() != DialogResult.OK)
			{
				return;
			}
			int success = 0;
			int total = 0;
			loading.DoWork += delegate
			{
				string text = TempFolderPath + ToolHelper.RemoveSpecialCharacters(group.Title);
				if (Directory.Exists(text))
				{
					Directory.Delete(text, recursive: true);
				}
				TemplateGroupZipModel templateGroupZipModel = new TemplateGroupZipModel
				{
					IsGroupZip = true,
					IsCategoryZip = false,
					IsShow = group.Show,
					TemplateGroupName = group.Title,
					TemplateCategories = new List<TemplateCategoryZipModel>()
				};
				List<CategoryListItemModel> categories = _templateCategoryService.GetCategories(user, group.Id);
				int num = 1;
				foreach (CategoryListItemModel item2 in categories)
				{
					TemplateCategoryZipModel templateCategoryZipModel = new TemplateCategoryZipModel
					{
						Index = item2.Position,
						IsShow = item2.Show,
						TemplateCategoryName = item2.Title,
						IsShowBreakLine = item2.IsShowBreakLine,
						TemplateFolders = new List<TemplateFolderZipModel>()
					};
					List<FolderListItemModel> folders = _templateFolderService.GetFolders(user, item2.Id);
					int num2 = 1;
					foreach (FolderListItemModel item3 in folders)
					{
						string tempFolder = text + "\\" + num.ToString("0000") + "\\";
						TemplateFolderZipModel item = new TemplateFolderZipModel
						{
							Index = item3.Position,
							TemplateFolderName = item3.Title,
							IsShowBreakLine = item3.IsShowBreakLine,
							FilePath = num.ToString("0000") + "\\FilleData" + num2.ToString("0000") + ".Menu"
						};
						total++;
						if (ExportProfileOnly(item3, tempFolder, "FilleData" + num2.ToString("0000") + ".Menu"))
						{
							success++;
						}
						num2++;
						templateCategoryZipModel.TemplateFolders.Add(item);
					}
					num++;
					templateGroupZipModel.TemplateCategories.Add(templateCategoryZipModel);
				}
				string value = JsonConvert.SerializeObject(templateGroupZipModel, Formatting.Indented);
				using (StreamWriter streamWriter = new StreamWriter(text + "\\export.apc"))
				{
					streamWriter.Write(value);
				}
				ZipHelper.Zip(text, saveFileMain.FileName);
				Directory.Delete(text, recursive: true);
			};
			loading.RunWorkerCompleted += delegate
			{
				ShowMessages?.Invoke($"Export Module thành công với {success}/{total} hồ sơ");
			};
			loading.RunWorkerAsync();
		}
		else
		{
			ShowMessages?.Invoke("Vui lòng chọn Module");
		}
	}

	public void ExportCategories(UserModel user, ILoading loading, TemplateGroupListItemModel group, List<CategoryListItemModel> categories)
	{
		if (group == null)
		{
			ShowMessages?.Invoke("Vui lòng chọn Menu");
		}
		if (categories == null || categories.Count == 0)
		{
			ShowMessages?.Invoke("Vui lòng chọn nhóm hồ sơ");
			return;
		}
		SaveFileDialog saveFileMain = new SaveFileDialog();
		saveFileMain.Filter = "Backup file (*.NhomHS)|*.NhomHS";
		saveFileMain.FileName = ToolHelper.RemoveSpecialCharacters(categories[0].Title);
		if (saveFileMain.ShowDialog() != DialogResult.OK)
		{
			return;
		}
		int success = 0;
		int total = 0;
		loading.DoWork += delegate
		{
			string text = TempFolderPath + ToolHelper.RemoveSpecialCharacters(group.Title);
			if (Directory.Exists(text))
			{
				Directory.Delete(text, recursive: true);
			}
			TemplateGroupZipModel templateGroupZipModel = new TemplateGroupZipModel
			{
				IsGroupZip = false,
				IsCategoryZip = true,
				TemplateGroupName = group.Title,
				TemplateCategories = new List<TemplateCategoryZipModel>()
			};
			int num = 1;
			foreach (CategoryListItemModel category in categories)
			{
				TemplateCategoryZipModel templateCategoryZipModel = new TemplateCategoryZipModel
				{
					Index = category.Position,
					TemplateCategoryName = category.Title,
					IsShowBreakLine = category.IsShowBreakLine,
					IsShow = category.Show,
					TemplateFolders = new List<TemplateFolderZipModel>()
				};
				List<FolderListItemModel> folders = _templateFolderService.GetFolders(user, category.Id);
				int num2 = 1;
				foreach (FolderListItemModel item2 in folders)
				{
					string tempFolder = text + "\\" + num.ToString("0000") + "\\";
					TemplateFolderZipModel item = new TemplateFolderZipModel
					{
						Index = item2.Position,
						TemplateFolderName = item2.Title,
						IsShowBreakLine = item2.IsShowBreakLine,
						FilePath = num.ToString("0000") + "\\FilleData" + num2.ToString("0000") + ".NhomHS"
					};
					total++;
					if (ExportProfileOnly(item2, tempFolder, "FilleData" + num2.ToString("0000") + ".NhomHS"))
					{
						success++;
					}
					num2++;
					templateCategoryZipModel.TemplateFolders.Add(item);
				}
				num++;
				templateGroupZipModel.TemplateCategories.Add(templateCategoryZipModel);
			}
			string value = JsonConvert.SerializeObject(templateGroupZipModel, Formatting.Indented);
			using (StreamWriter streamWriter = new StreamWriter(text + "\\export.apc"))
			{
				streamWriter.Write(value);
			}
			ZipHelper.Zip(text, saveFileMain.FileName);
			Directory.Delete(text, recursive: true);
		};
		loading.RunWorkerCompleted += delegate
		{
			ShowMessages?.Invoke($"Export nhóm hồ sơ thành công với {success}/{total} hồ sơ");
		};
		loading.RunWorkerAsync();
	}
}
