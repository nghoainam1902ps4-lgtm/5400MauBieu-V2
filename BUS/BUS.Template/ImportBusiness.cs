using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using Newtonsoft.Json;
using Models.Enums;
using Models.Helpers;
using Models.Interfaces.Core;
using Models.Interfaces.Template;
using Models.Models.Core;
using Models.Models.Template;
using Models.Models.Template.ExportModels;
using Models.Models.Template.ImportModels;
using Models.Models.Template.ImportModels.EnterApp;
using Models.Models.Template.ImportModels.FreeApp;
using Models.ResourceFiles.Messages;
using Models.ResourceFiles.Template;

namespace BUS.Template;

public class ImportBusiness : IImportBusiness
{
	private string _folderPath;

	private DirectoryInfo _dirInfo;

	private ITemplateFolderService _templateFolderService;

	public Action<string> ShowMessages { get; set; }

	public Action<string> ShowErrors { get; set; }

	public string FolderName => _dirInfo.Name;

	public string FolderPath => new DirectoryInfo(_folderPath).FullName;

	public string TempFolderPath => Directory.GetCurrentDirectory() + "\\TempFolder\\";

	public ImportBusiness(string folderPath, ITemplateFolderService templateFolderService)
	{
		_folderPath = folderPath;
		_dirInfo = new DirectoryInfo(_folderPath);
		_templateFolderService = templateFolderService;
	}

	public ResponseModel<string> CopyToImportFolder(string filePath)
	{
		ResponseModel<string> responseModel = new ResponseModel<string>
		{
			Status = Status.Fail
		};
		if (!_dirInfo.Exists)
		{
			_dirInfo.Create();
		}
		FileInfo fileInfo = new FileInfo(filePath);
		if (fileInfo.Exists)
		{
			try
			{
				FileInfo fileInfo2 = fileInfo.CopyTo(FolderPath + "//" + fileInfo.Name, overwrite: true);
				responseModel.Status = Status.Success;
				responseModel.Data = fileInfo2.FullName;
			}
			catch (Exception ex)
			{
				responseModel.Status = Status.Fail;
				responseModel.Message = TemplateRes.CantCopyToImportFolder + "\n" + ex.Message;
			}
		}
		else
		{
			responseModel.Status = Status.NotFound;
			responseModel.Message = string.Format(TemplateRes.NotFoundTheFile2, filePath);
		}
		return responseModel;
	}

	public ImportResponse ImportDocument(string folderPath)
	{
		return new ImportResponse();
	}

	public ResponseModel<TemplateGroupZipModel> GetImportGroupData(string zipFilePath)
	{
		ResponseModel<TemplateGroupZipModel> responseModel = new ResponseModel<TemplateGroupZipModel>();
		FileInfo fileInfo = new FileInfo(zipFilePath);
		if (fileInfo.Exists)
		{
			DirectoryInfo directoryInfo = new DirectoryInfo(TempFolderPath + fileInfo.Name.Replace(fileInfo.Extension, ""));
			if (directoryInfo.Exists)
			{
				directoryInfo.Delete(recursive: true);
			}
			ZipHelper.UnZip(fileInfo.FullName, directoryInfo.FullName);
			if (new FileInfo(directoryInfo.FullName + "\\export.apc").Exists)
			{
				string text = null;
				using (StreamReader streamReader = new StreamReader(directoryInfo?.ToString() + "/export.apc"))
				{
					text = streamReader.ReadToEnd();
				}
				if (text == null)
				{
					responseModel.Status = Status.Fail;
					responseModel.Message = TemplateRes.ExportApcError;
				}
				else
				{
					TemplateGroupZipModel templateGroupZipModel = JsonConvert.DeserializeObject<TemplateGroupZipModel>(text);
					templateGroupZipModel.ZipFolder = directoryInfo.FullName;
					responseModel.Data = templateGroupZipModel;
					responseModel.Status = Status.Success;
				}
			}
		}
		else
		{
			responseModel.Status = Status.NotFound;
			responseModel.Message = string.Format(TemplateRes.NotFoundTheFile2, zipFilePath);
		}
		return responseModel;
	}

	public ResponseModel<ImportModel> GetImportData(UserModel user, Guid categoryId, string zipFilePath)
	{
		ResponseModel<ImportModel> responseModel = new ResponseModel<ImportModel>();
		FileInfo fileInfo = new FileInfo(zipFilePath);
		if (fileInfo.Exists)
		{
			DirectoryInfo directoryInfo = new DirectoryInfo(FolderPath + "//" + fileInfo.Name.Replace(fileInfo.Extension, ""));
			if (directoryInfo.Exists)
			{
				directoryInfo.Delete(recursive: true);
			}
			ZipHelper.UnZip(fileInfo.FullName, directoryInfo.FullName);
			if (new FileInfo(directoryInfo.FullName + "\\export.dom").Exists)
			{
				responseModel = ImportDomFile(directoryInfo, user, categoryId);
			}
			else
			{
				if (directoryInfo.EnumerateFiles().Any((FileInfo q) => q.Name == "export.apc"))
				{
					TemplateGroupZipModel templateGroupZipModel = JsonHelper.Deserialize<TemplateGroupZipModel>(File.ReadAllText(directoryInfo.FullName + "\\export.apc"));
					if (templateGroupZipModel.IsCategoryZip || templateGroupZipModel.IsGroupZip)
					{
						responseModel.Status = Status.Fail;
						responseModel.Message = "Tập tin này không dành cho import hồ sơ!";
						return responseModel;
					}
				}
				responseModel = ImportApcFile(directoryInfo, user, categoryId);
			}
		}
		else
		{
			responseModel.Status = Status.NotFound;
			responseModel.Message = string.Format(TemplateRes.NotFoundTheFile2, zipFilePath);
		}
		return responseModel;
	}

	public ResponseModel SaveImportData(UserModel user, Guid categoryId, ImportModel model)
	{
		ResponseModel responseModel = new ResponseModel();
		if (model != null)
		{
			if (model.Folder != null && model.Folder.Documents != null)
			{
				foreach (DocumentImportModel document in model.Folder.Documents)
				{
					if (!string.IsNullOrWhiteSpace(document.FilePath))
					{
						FileInfo fileInfo = new FileInfo(document.FilePath);
						document.FileData = FileHelper.ReadFile(fileInfo.FullName, out var status);
						switch (status)
						{
						case FileStatus.Success:
							document.FilePath = fileInfo.Name;
							break;
						case FileStatus.Opening:
							responseModel.Status = Status.Fail;
							responseModel.Message = TemplateRes.FileOpening;
							goto IL_00f7;
						default:
							responseModel.Status = Status.Fail;
							responseModel.Message = string.Format(TemplateRes.FileError2, fileInfo.FullName);
							goto IL_00f7;
						}
					}
				}
			}
			try
			{
				responseModel = _templateFolderService.ImportFolder(user, categoryId, model);
			}
			catch (Exception ex)
			{
				ApcLog.Logger.Error(ex);
				responseModel.Status = Status.Fail;
				responseModel.Message = ex.Message;
			}
		}
		else
		{
			responseModel.Status = Status.Fail;
			responseModel.Message = Res_Warning.SystemError;
		}
		goto IL_00f7;
		IL_00f7:
		return responseModel;
	}

	private ResponseModel<ImportModel> ImportDomFile(DirectoryInfo unzipFolder, UserModel user, Guid categoryId)
	{
		ResponseModel<ImportModel> responseModel = new ResponseModel<ImportModel>
		{
			Data = new ImportModel()
		};
		try
		{
			string text = null;
			using (StreamReader streamReader = new StreamReader(unzipFolder?.ToString() + "/export.dom"))
			{
				text = streamReader.ReadToEnd();
			}
			if (text == null)
			{
				responseModel.Status = Status.Fail;
				responseModel.Message = TemplateRes.ExportDomError;
			}
			else
			{
				Free_ExportGroupModel free_ExportGroupModel = JsonConvert.DeserializeObject<Free_ExportGroupModel>(text);
				if (free_ExportGroupModel == null || free_ExportGroupModel.Group == null)
				{
					responseModel.Status = Status.Fail;
					responseModel.Message = TemplateRes.ExportDomError;
				}
				else
				{
					free_ExportGroupModel.Group.Name = _templateFolderService.GetNewNameIfExists(user, categoryId, free_ExportGroupModel.Group.Name);
					if (free_ExportGroupModel.Group.Docs != null)
					{
						FileInfo[] files = unzipFolder.GetFiles();
						foreach (Free_FileInGroup document in free_ExportGroupModel.Group.Docs)
						{
							if (document != null && !string.IsNullOrEmpty(document.File))
							{
								FileInfo fileInfo = files.SingleOrDefault((FileInfo m) => document.File.EndsWith(m.Name));
								if (fileInfo != null)
								{
									document.File = fileInfo.FullName;
								}
								else
								{
									document.File = null;
								}
							}
						}
					}
					responseModel.Data = new ImportModel
					{
						Folder = new FolderImportModel
						{
							Title = free_ExportGroupModel.Group.Name,
							IsShow = !free_ExportGroupModel.Group.IsHide,
							IsShowAssetButton = free_ExportGroupModel.Group.IsShowListButton,
							IsShowProjectButton = free_ExportGroupModel.Group.IsShowProjectButton
						}
					};
					if (free_ExportGroupModel.Group.Docs != null)
					{
						responseModel.Data.Folder.Documents = new List<DocumentImportModel>();
						foreach (Free_FileInGroup doc in free_ExportGroupModel.Group.Docs)
						{
							responseModel.Data.Folder.Documents.Add(new DocumentImportModel
							{
								IsPdf = false,
								Title = doc.Name,
								Show = !doc.IsHide,
								FilePath = doc.File
							});
						}
					}
					if (free_ExportGroupModel.Group.AttributeClients != null)
					{
						responseModel.Data.Folder.Attributes = new List<AttributeImportModel>();
						foreach (Free_ClientAttribute attributeClient in free_ExportGroupModel.Group.AttributeClients)
						{
							responseModel.Data.Folder.Attributes.Add(new AttributeImportModel
							{
								IsSearch = false,
								IsShow = !attributeClient.IsHideRow,
								Formular = attributeClient.Formula,
								DataType = attributeClient.DataType,
								AttributeName = attributeClient.Name,
								Color = (attributeClient.Color.HasValue ? attributeClient.Color.ToString() : null)
							});
						}
					}
					if (free_ExportGroupModel.AssetTypes != null)
					{
						responseModel.Data.AssetCategories = new List<AssetCategoryImportModel>();
						foreach (Free_AssetType assetType in free_ExportGroupModel.AssetTypes)
						{
							responseModel.Data.AssetCategories.Add(new AssetCategoryImportModel
							{
								Code = assetType.Code,
								Title = assetType.Title
							});
						}
						if (free_ExportGroupModel.Group.Assets != null)
						{
							responseModel.Data.Folder.Assets = new List<AssetImportModel>();
							foreach (Free_AssetItem_Config assetItem in free_ExportGroupModel.Group.Assets)
							{
								Free_AssetType free_AssetType = free_ExportGroupModel.AssetTypes.FirstOrDefault((Free_AssetType m) => m.Id == assetItem.AssetTypeId);
								if (free_AssetType == null || assetItem.Properties == null)
								{
									continue;
								}
								AssetImportModel assetImportModel = new AssetImportModel
								{
									Code = free_AssetType.Code,
									IsShow = assetItem.IsShow,
									Attributes = new List<AssetAttributeImportModel>()
								};
								foreach (Free_PiiRow property in assetItem.Properties)
								{
									assetImportModel.Attributes.Add(new AssetAttributeImportModel
									{
										IsShow = true,
										Name = property.Name,
										Color = property.Color,
										DataType = property.DataType,
										Formular = property.Formula
									});
								}
								responseModel.Data.Folder.Assets.Add(assetImportModel);
							}
						}
					}
					responseModel.Status = Status.Success;
				}
			}
		}
		catch (Exception ex)
		{
			responseModel.Status = Status.Fail;
			responseModel.Message = ex.Message;
		}
		return responseModel;
	}

	private ResponseModel<ImportModel> ImportApcFile(DirectoryInfo unzipFolder, UserModel user, Guid categoryId)
	{
		ResponseModel<ImportModel> responseModel = new ResponseModel<ImportModel>
		{
			Data = new ImportModel()
		};
		try
		{
			string text = null;
			using (StreamReader streamReader = new StreamReader(unzipFolder?.ToString() + "/export.apc"))
			{
				text = streamReader.ReadToEnd();
			}
			if (text == null)
			{
				responseModel.Status = Status.Fail;
				responseModel.Message = TemplateRes.ExportApcError;
			}
			else
			{
				TemplateProfileExportModel templateProfileExportModel = JsonConvert.DeserializeObject<TemplateProfileExportModel>(text);
				string newNameIfExists = _templateFolderService.GetNewNameIfExists(user, categoryId, templateProfileExportModel.Title);
				if (templateProfileExportModel != null)
				{
					responseModel.Data.Folder = new FolderImportModel
					{
						Title = newNameIfExists,
						IsShow = templateProfileExportModel.IsShow,
						IsShowAssetButton = templateProfileExportModel.IsShowAssetButton,
						IsShowProjectButton = templateProfileExportModel.IsShowProjectButton
					};
				}
				if (templateProfileExportModel.Documents != null)
				{
					FileInfo[] files = unzipFolder.GetFiles();
					foreach (TemplateDocumentExportModel document in templateProfileExportModel.Documents)
					{
						if (document == null || string.IsNullOrEmpty(document.FileName))
						{
							continue;
						}
						FileInfo fileInfo = files.FirstOrDefault((FileInfo m) => m.Name == document.FileName);
						if (fileInfo != null || document.FromFileType == 2)
						{
							if (fileInfo != null)
							{
								document.FileName = fileInfo.FullName;
							}
							else
							{
								document.FileName = document.FileName;
							}
						}
						else
						{
							document.FileName = null;
						}
					}
					responseModel.Data.Folder.Documents = templateProfileExportModel.Documents.Select((TemplateDocumentExportModel d) => new DocumentImportModel
					{
						IsPdf = d.IsPdf,
						Title = d.ButtonName,
						Show = d.IsShow,
						FilePath = d.FileName,
						Color = d.Color,
						Note = d.Note,
						FromFileType = d.FromFileType,
						IsShowBreakLine = d.IsShowBreakLine,
						FolderTitle = d.FolderTitle,
						IsMultiPrint = d.IsMultiPrint,
						MultiPrintAssetCode = d.MultiPrintAssetCode
					}).ToList();
				}
				if (templateProfileExportModel.Attributes != null)
				{
					responseModel.Data.Folder.Attributes = templateProfileExportModel.Attributes.Select((TemplateAttributeExportModel a) => new AttributeImportModel
					{
						IsSearch = a.IsSearch,
						IsShow = a.IsShow,
						Formular = a.Formular,
						DataType = a.DataType,
						AttributeName = a.Title,
						Color = a.Color,
						FontColor = a.FontColor,
						IsPrimary = a.IsPrimary,
						AutoFormular = a.AutoFormular,
						AttrReferenceName = a.AttrReferenceName
					}).ToList();
				}
				if (templateProfileExportModel.AssetCategories != null)
				{
					responseModel.Data.Folder.Assets = new List<AssetImportModel>();
					responseModel.Data.AssetCategories = new List<AssetCategoryImportModel>();
					foreach (AssetCategory assetCategory in templateProfileExportModel.AssetCategories)
					{
						responseModel.Data.AssetCategories.Add(new AssetCategoryImportModel
						{
							Code = assetCategory.Code,
							Title = assetCategory.Category
						});
						AssetImportModel assetImportModel = new AssetImportModel
						{
							Code = assetCategory.Code,
							IsShow = assetCategory.IsShow,
							Attributes = new List<AssetAttributeImportModel>()
						};
						if (assetCategory.Attributes != null)
						{
							foreach (TemplateAssetExportModel attribute in assetCategory.Attributes)
							{
								AssetAttributeImportModel assetAttributeImportModel = new AssetAttributeImportModel
								{
									IsShow = attribute.IsShow,
									Name = attribute.Title,
									DataType = attribute.DataType,
									Formular = attribute.Formular,
									ShowTotal = attribute.ShowTotal,
									TotalExt = attribute.TotalExt,
									AutoFormular = attribute.AutoFormular,
									AttrReferenceName = attribute.AttrReferenceName
								};
								if (!string.IsNullOrEmpty(attribute.Color) && int.TryParse(attribute.Color, out var result))
								{
									assetAttributeImportModel.Color = result;
								}
								if (!string.IsNullOrEmpty(attribute.FontColor) && int.TryParse(attribute.FontColor, out var result2))
								{
									assetAttributeImportModel.FontColor = result2;
								}
								assetImportModel.Attributes.Add(assetAttributeImportModel);
							}
						}
						responseModel.Data.Folder.Assets.Add(assetImportModel);
					}
				}
				responseModel.Status = Status.Success;
			}
		}
		catch (Exception ex)
		{
			responseModel.Status = Status.Fail;
			responseModel.Message = ex.Message;
		}
		return responseModel;
	}

	public void ImportModule(UserModel user, ILoading loading, ITemplateModuleService _templateModuleService, ITemplateCategoryService _templateCategoryService, Action successFunc)
	{
		OpenFileDialog openFileDialog = new OpenFileDialog();
		openFileDialog.Filter = "Menu file (*.Menu)|*.Menu";
		if (openFileDialog.ShowDialog() != DialogResult.OK)
		{
			return;
		}
		ResponseModel<string> responseModel = CopyToImportFolder(openFileDialog.FileName);
		if (responseModel.IsSuccess)
		{
			ResponseModel<TemplateGroupZipModel> importGroupData = GetImportGroupData(responseModel.Data);
			if (!importGroupData.IsSuccess)
			{
				return;
			}
			TemplateGroupZipModel importModel = importGroupData.Data;
			if (importModel.IsGroupZip)
			{
				int success = 0;
				int total = 0;
				ModuleCreateModel groupModel = new ModuleCreateModel
				{
					Title = importModel.TemplateGroupName,
					IsShow = importModel.IsShow,
					Position = 1
				};
				List<ModuleListItemModel> modules = _templateModuleService.GetModules(user);
				if (modules.Count > 0)
				{
					int num = 0;
					while (modules.Exists((ModuleListItemModel q) => q.Title.ToLower().Trim() == groupModel.Title.ToLower().Trim()))
					{
						num++;
						groupModel.Title = importModel.TemplateGroupName + $" ({num})";
					}
				}
				ResponseModel<Guid> groupCreateResult = _templateModuleService.CreateModule(user, groupModel);
				if (groupCreateResult.IsSuccess)
				{
					loading.DoWork += delegate
					{
						Guid data = groupCreateResult.Data;
						importModel.TemplateCategories = importModel.TemplateCategories.OrderBy((TemplateCategoryZipModel q) => q.Index).ToList();
						foreach (TemplateCategoryZipModel templateCategory in importModel.TemplateCategories)
						{
							CategoryCreateModel model = new CategoryCreateModel
							{
								GroupId = data,
								IsShow = templateCategory.IsShow,
								Title = templateCategory.TemplateCategoryName,
								IsShowBreakLine = templateCategory.IsShowBreakLine,
								Position = templateCategory.Index
							};
							ResponseModel<Guid> responseModel2 = _templateCategoryService.CreateCategory(user, model);
							if (responseModel2.IsSuccess)
							{
								Guid data2 = responseModel2.Data;
								templateCategory.TemplateFolders = templateCategory.TemplateFolders.OrderBy((TemplateFolderZipModel q) => q.Index).ToList();
								foreach (TemplateFolderZipModel templateFolder in templateCategory.TemplateFolders)
								{
									total++;
									if (ImportData(user, importModel.ZipFolder + "\\" + templateFolder.FilePath, data2, templateFolder.Index, templateFolder.IsShowBreakLine))
									{
										success++;
									}
								}
							}
						}
						Directory.Delete(importModel.ZipFolder, recursive: true);
					};
					loading.RunWorkerCompleted += delegate
					{
						successFunc?.Invoke();
						ShowMessages?.Invoke($"Import nhóm hồ sơ '{groupModel.Title}' thành công với {success}/{total} hồ sơ");
					};
					loading.RunWorkerAsync();
				}
				else
				{
					ShowErrors?.Invoke("Không thể tạo nhóm hồ sơ: " + groupCreateResult.Message);
				}
			}
			else
			{
				ShowErrors?.Invoke("File APCZ này không dành cho import nhóm hồ sơ!");
			}
		}
		else
		{
			ShowErrors?.Invoke(responseModel.Message);
		}
	}

	public void ImportCategories(UserModel user, ILoading loading, ITemplateCategoryService _templateCategoryService, TemplateGroupListItemModel group, Action successFunc, string apczFilePath = "")
	{
		if (group == null)
		{
			ShowMessages?.Invoke("Vui lòng chọn Module");
			return;
		}
		OpenFileDialog openFileDialog = new OpenFileDialog();
		openFileDialog.Filter = "NhomHS file (*.NhomHS)|*.NhomHS";
		openFileDialog.FileName = apczFilePath;
		if (string.IsNullOrWhiteSpace(openFileDialog.FileName) && openFileDialog.ShowDialog() != DialogResult.OK)
		{
			return;
		}
		ResponseModel<string> responseModel = CopyToImportFolder(openFileDialog.FileName);
		if (responseModel.IsSuccess)
		{
			ResponseModel<TemplateGroupZipModel> importGroupData = GetImportGroupData(responseModel.Data);
			if (!importGroupData.IsSuccess)
			{
				return;
			}
			TemplateGroupZipModel importModel = importGroupData.Data;
			if (importModel.IsCategoryZip)
			{
				int success = 0;
				int total = 0;
				loading.DoWork += delegate
				{
					Guid id = group.Id;
					importModel.TemplateCategories = importModel.TemplateCategories.OrderBy((TemplateCategoryZipModel q) => q.Index).ToList();
					int num = 1;
					foreach (TemplateCategoryZipModel templateCategory in importModel.TemplateCategories)
					{
						CategoryCreateModel categoryModel = new CategoryCreateModel
						{
							GroupId = id,
							IsShow = templateCategory.IsShow,
							Title = templateCategory.TemplateCategoryName,
							IsShowBreakLine = templateCategory.IsShowBreakLine,
							Position = num
						};
						List<CategoryListItemModel> categories = _templateCategoryService.GetCategories(user, group.Id);
						int num2 = 0;
						while (categories.Exists((CategoryListItemModel q) => q.Title.ToLower().Trim() == categoryModel.Title.ToLower().Trim()))
						{
							num2++;
							categoryModel.Title = templateCategory.TemplateCategoryName + $" ({num2})";
						}
						ResponseModel<Guid> responseModel2 = _templateCategoryService.CreateCategory(user, categoryModel);
						if (responseModel2.IsSuccess)
						{
							Guid data = responseModel2.Data;
							templateCategory.TemplateFolders = templateCategory.TemplateFolders.OrderBy((TemplateFolderZipModel q) => q.Index).ToList();
							foreach (TemplateFolderZipModel templateFolder in templateCategory.TemplateFolders)
							{
								total++;
								if (ImportData(user, importModel.ZipFolder + "\\" + templateFolder.FilePath, data, templateFolder.Index, templateFolder.IsShowBreakLine))
								{
									success++;
								}
							}
						}
						num++;
					}
					Directory.Delete(importModel.ZipFolder, recursive: true);
				};
				loading.RunWorkerCompleted += delegate
				{
					successFunc?.Invoke();
					ShowMessages?.Invoke($"Import nhóm hồ sơ thành công với {success}/{total} hồ sơ\nVui lòng vào menu {group.Title} để xem!");
				};
				loading.RunWorkerAsync();
			}
			else
			{
				ShowErrors?.Invoke("File APCZ này không dành cho import nhóm hồ sơ!");
			}
		}
		else
		{
			ShowErrors?.Invoke(responseModel.Message);
		}
	}

	private bool ImportData(UserModel user, string filePath, Guid categoryId, int position, bool isShowBreakLine)
	{
		ResponseModel<string> responseModel = CopyToImportFolder(filePath);
		if (responseModel.IsSuccess)
		{
			ResponseModel<ImportModel> importData = GetImportData(user, categoryId, responseModel.Data);
			if (importData.IsSuccess)
			{
				importData.Data.Folder.IsShowBreakLine = isShowBreakLine;
				importData.Data.Folder.Position = position;
				if (SaveImportData(user, categoryId, importData.Data).IsSuccess)
				{
					return true;
				}
				return false;
			}
			return false;
		}
		return false;
	}
}
