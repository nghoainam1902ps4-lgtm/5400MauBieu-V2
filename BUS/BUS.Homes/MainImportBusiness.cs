using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Linq;
using Newtonsoft.Json;
using Ninject;
using Ninject.Parameters;
using Models.Entities;
using Models.Enums;
using Models.Helpers;
using Models.Interfaces.Client;
using Models.Interfaces.Core;
using Models.Interfaces.FileManager;
using Models.Interfaces.Main;
using Models.Interfaces.Server;
using Models.Interfaces.Update;
using Models.Interfaces.Utility;
using Models.Models.Core;
using Models.Models.FileManager;
using Models.Models.Main.ApcFree;
using Models.Models.Update;
using Models.Models.Update.ImportAPCFree;
using Models.Models.Utility;
using Models.ResourceFiles.Main;
using Models.ResourceFiles.Messages;

namespace BUS.Homes;

public class MainImportBusiness : IMainImportBusiness
{
	private UserModel _user;

	private IFormOwner _owner;

	private IFileStore _fileStore;

	private IUpdateApcService _service;

	private IClientService _clientService;

	private IUtilityService _utilityservice;

	private IFileManagerService _fileManagerService;

	private string _extension = "*.dom";

	private string _appExtension = "*.exe";

	private string _folderData = "/data";

	private string _fileNameNote = "note.dom";

	private string _fileNameData = "data.dom";

	private string _folderProject = "/MauHoSo/duan";

	private string _fileNameBranch = "chinhanh.dom";

	private string _fileNameClient = "client.dom";

	public Action<string> ShowMessage { get; set; }

	public MainImportBusiness(IFileStore fileStore, IUpdateApcService service, IUtilityService utilityservice, IFileManagerService fileManagerService, IClientService clientService)
	{
		_fileStore = fileStore;
		_service = service;
		_clientService = clientService;
		_utilityservice = utilityservice;
		_fileManagerService = fileManagerService;
	}

	public void Init(IFormOwner owner, UserModel user)
	{
		_owner = owner;
		_user = user;
	}

	public void CheckFileRequire(string folderApp, Action<IEnumerable<UpdateFreeItemModel>> complete, Action<ResponseModel> success)
	{
		ILoading loading = MauBieuIoc.Kernel.Get<ILoading>(new IParameter[0]).Init(_owner);
		loading.DoWork += delegate(object loadingSender, DoWorkEventArgs eLoading)
		{
			ResponseModel responseModel = new ResponseModel();
			try
			{
				FileInfo[] files = new DirectoryInfo(folderApp).GetFiles(_appExtension);
				if (files == null || files.Count() <= 0)
				{
					responseModel.Status = Status.Fail;
					eLoading.Result = responseModel;
					ShowMessage(MainRes.RequireSelectFolder);
					return;
				}
				if (int.Parse(FileVersionInfo.GetVersionInfo(files.FirstOrDefault().FullName).FileVersion.Replace(".", null)) < 6550)
				{
					ShowMessage?.Invoke(MainRes.RequireVersion);
					responseModel.Status = Status.Fail;
					eLoading.Result = responseModel;
					return;
				}
				bool flag = true;
				string path = folderApp + _folderData;
				if (Directory.Exists(path))
				{
					bool flag2 = true;
					FileInfo[] files2 = new DirectoryInfo(path).GetFiles(_extension);
					string[] array = new string[2] { _fileNameBranch, _fileNameData };
					foreach (string item in array)
					{
						if (files2.FirstOrDefault((FileInfo m) => m.Name.Contains(item)) != null)
						{
							FileInfo fileInfo = files2.FirstOrDefault((FileInfo m) => m.Name.Contains(item));
							if (fileInfo.Exists)
							{
								string value = "";
								using (StreamReader streamReader = new StreamReader(fileInfo.FullName))
								{
									value = streamReader.ReadToEnd();
								}
								flag2 = !string.IsNullOrEmpty(value);
							}
							else
							{
								flag2 = false;
							}
						}
						else
						{
							flag2 = false;
						}
						flag = flag && flag2;
					}
				}
				else
				{
					ShowMessage?.Invoke(MainRes.NotFoundFolder);
					flag = false;
				}
				if (!flag)
				{
					responseModel.Status = Status.Fail;
				}
				else
				{
					responseModel.Status = Status.Success;
				}
			}
			catch
			{
				responseModel.Status = Status.Fail;
				ShowMessage(Res_Warning.SystemError);
			}
			eLoading.Result = responseModel;
		};
		loading.RunWorkerCompleted += delegate(object loadingSender, RunWorkerCompletedEventArgs eLoading)
		{
			if ((eLoading.Result as ResponseModel).Status == Status.Success)
			{
				UpdateFreeReport.Reset();
				success?.Invoke(eLoading.Result as ResponseModel);
				complete?.Invoke(UpdateFreeReport.NeedUpdateItems);
			}
		};
		loading.RunWorkerAsync();
	}

	public void Import(string fileApp, FileInfo[] fileDatas, Action complete, Action<UpdateFreeItemModel, UpdateFreeItemModel> report)
	{
		ILoading _loadingProcess = MauBieuIoc.Kernel.Get<ILoading>(new IParameter[0]).Init(_owner);
		_loadingProcess.DoWork += delegate
		{
			FileInfo file = fileDatas.FirstOrDefault((FileInfo m) => m.Name == _fileNameBranch);
			FileInfo file2 = fileDatas.FirstOrDefault((FileInfo m) => m.Name == _fileNameNote);
			FileInfo fileData = fileDatas.FirstOrDefault((FileInfo m) => m.Name == _fileNameData);
			FileInfo fileClient = fileDatas.FirstOrDefault((FileInfo m) => m.Name == _fileNameClient);
			ImportDataAndClient(fileApp, fileData, fileClient, _loadingProcess.ReportProgress);
			ImportBranch(file, _loadingProcess.ReportProgress);
			ImportNote(file2, _loadingProcess.ReportProgress);
			_clientService.AddSearchAttributeIfNotExists(_user);
			UploadFileDuAn(fileApp + _folderProject, _loadingProcess.ReportProgress);
		};
		_loadingProcess.ProgressChanged += delegate(object loadingSender, ProgressChangedEventArgs eLoading)
		{
			UpdateFreeReport updateFreeReport = eLoading.UserState as UpdateFreeReport;
			report?.Invoke(updateFreeReport.Inprocess, updateFreeReport.Complete);
		};
		_loadingProcess.RunWorkerCompleted += delegate
		{
			ShowMessage?.Invoke(MainRes.ImportSuccess);
			complete?.Invoke();
		};
		_loadingProcess.RunWorkerAsync();
	}

	private void ImportDataAndClient(string fileApp, FileInfo fileData, FileInfo fileClient, Action<int, object> report)
	{
		string value = "";
		using (StreamReader streamReader = new StreamReader(fileData.FullName))
		{
			value = streamReader.ReadToEnd();
		}
		Data data = JsonConvert.DeserializeObject<Data>(value);
		List<Template_GroupEntity> list = new List<Template_GroupEntity>();
		List<TemplateAssetCategoryEntity> list2 = new List<TemplateAssetCategoryEntity>();
		List<TemplateCategoryEntity> list3 = new List<TemplateCategoryEntity>();
		List<TemplateFolderEntity> list4 = new List<TemplateFolderEntity>();
		List<ClientAttributeEntity> list5 = new List<ClientAttributeEntity>();
		List<TemplateAttributeEntity> list6 = new List<TemplateAttributeEntity>();
		List<Template_AssetEntity> list7 = new List<Template_AssetEntity>();
		List<ClientAssetAttributeEntity> list8 = new List<ClientAssetAttributeEntity>();
		List<TemplateAssetAttributeEntity> list9 = new List<TemplateAssetAttributeEntity>();
		List<TemplateDocumentEntity> list10 = new List<TemplateDocumentEntity>();
		List<Info_Ref_GeneralEntity> list11 = new List<Info_Ref_GeneralEntity>();
		List<Info_GeneralEntity> list12 = new List<Info_GeneralEntity>();
		Guid guid = Guid.NewGuid();
		list.Add(new Template_GroupEntity
		{
			Id = guid,
			IsShow = true,
			Position = 1,
			Title = "Hồ sơ",
			SiteId = _user.SiteId,
			CreatedBy = _user.Id,
			CreatedTime = DateTime.Now,
			UpdatedTime = DateTime.Now
		});
		if (data.CommonAttributes != null)
		{
			int num = 1;
			foreach (string[] commonAttribute in data.CommonAttributes)
			{
				Guid guid2 = Guid.NewGuid();
				Info_Ref_GeneralEntity info_Ref_GeneralEntity = new Info_Ref_GeneralEntity
				{
					Id = guid2,
					SiteId = _user.SiteId,
					CreatedBy = _user.Id,
					Position = num,
					CreatedTime = DateTime.Now,
					UpdatedTime = DateTime.Now
				};
				if (commonAttribute.Length != 0)
				{
					info_Ref_GeneralEntity.Title = commonAttribute[0];
				}
				if (commonAttribute.Length > 1)
				{
					info_Ref_GeneralEntity.Default = commonAttribute[1];
				}
				list11.Add(info_Ref_GeneralEntity);
				num++;
				list12.Add(new Info_GeneralEntity
				{
					Id = Guid.NewGuid(),
					RefId = guid2,
					Value = commonAttribute[1],
					SiteId = _user.SiteId,
					CreatedBy = _user.Id,
					CreatedTime = DateTime.Now,
					UpdatedTime = DateTime.Now
				});
			}
		}
		if (data.AssetTypes.AssetTypes != null)
		{
			int num2 = 1;
			foreach (AssetType assetType2 in data.AssetTypes.AssetTypes)
			{
				Guid guid3 = Guid.NewGuid();
				list2.Add(new TemplateAssetCategoryEntity
				{
					Id = guid3,
					SiteId = _user.SiteId,
					CreatedBy = _user.Id,
					Code = assetType2.Code,
					Title = assetType2.Title,
					CreatedTime = DateTime.Now,
					UpdatedTime = DateTime.Now,
					Position = num2
				});
				num2++;
				assetType2.AssetCategoryId = guid3;
			}
		}
		if (data.Sheets != null)
		{
			int num3 = 1;
			foreach (SheetItem sheet in data.Sheets)
			{
				Guid guid4 = Guid.NewGuid();
				list3.Add(new TemplateCategoryEntity
				{
					Id = guid4,
					IsShow = true,
					Title = sheet.Name,
					GroupId = guid,
					SiteId = _user.SiteId,
					CreatedBy = _user.Id,
					CreatedTime = DateTime.Now,
					UpdatedTime = DateTime.Now,
					Position = num3
				});
				if (sheet.Groups != null)
				{
					int num4 = 1;
					foreach (GroupItemInSheet group in sheet.Groups)
					{
						Guid guid5 = Guid.NewGuid();
						list4.Add(new TemplateFolderEntity
						{
							Id = guid5,
							CreatedBy = _user.Id,
							SiteId = _user.SiteId,
							Title = group.Name,
							IsShow = !group.IsHide,
							Position = num4,
							CategoryId = guid4,
							CreatedTime = DateTime.Now,
							UpdatedTime = DateTime.Now,
							IsShowAssetButton = group.IsShowListButton,
							IsShowProjectButton = group.IsShowProjectButton
						});
						if (group.AttributeClients != null)
						{
							int num5 = 1;
							int num6 = 0;
							foreach (ClientAttribute attr in group.AttributeClients)
							{
								Guid guid6;
								if (attr.DataType == 2)
								{
									guid6 = Guid.Empty;
								}
								else
								{
									ClientAttributeEntity clientAttributeEntity = list5.FirstOrDefault((ClientAttributeEntity m) => m.Title == attr.Name);
									if (clientAttributeEntity == null)
									{
										guid6 = Guid.NewGuid();
										list5.Add(new ClientAttributeEntity
										{
											Id = guid6,
											Title = attr.Name,
											SiteId = _user.SiteId,
											CreatedBy = _user.Id,
											CreatedTime = DateTime.Now,
											UpdatedTime = DateTime.Now
										});
									}
									else
									{
										guid6 = clientAttributeEntity.Id;
									}
								}
								TemplateAttributeEntity templateAttributeEntity = new TemplateAttributeEntity
								{
									Id = Guid.NewGuid(),
									FolderId = guid5,
									IsPrimary = false,
									IsShow = !attr.IsHideRow,
									Color = attr.Color.ToString(),
									DataType = attr.DataType,
									Formular = attr.Formula,
									CreatedTime = DateTime.Now,
									UpdatedTime = DateTime.Now,
									CreatedBy = _user.Id,
									SiteId = _user.SiteId,
									AttributeId = guid6,
									Position = num5
								};
								if (attr.DataType == 2)
								{
									templateAttributeEntity.Note = attr.Name;
								}
								if (num6 < 5)
								{
									templateAttributeEntity.IsSearch = true;
								}
								if (attr.Name == "Tên khách hàng" || attr.Name == "Tên khách hàng vay")
								{
									num5++;
									Guid empty = Guid.Empty;
									ClientAttributeEntity clientAttributeEntity2 = list5.FirstOrDefault((ClientAttributeEntity m) => m.Title == attr.Name + " in hoa");
									if (clientAttributeEntity2 == null)
									{
										empty = Guid.NewGuid();
										list5.Add(new ClientAttributeEntity
										{
											Id = empty,
											Title = attr.Name + " in hoa",
											SiteId = 0,
											CreatedTime = DateTime.Now,
											CreatedBy = _user.Id
										});
									}
									else
									{
										empty = clientAttributeEntity2.Id;
									}
									list6.Add(new TemplateAttributeEntity
									{
										Id = Guid.NewGuid(),
										FolderId = guid5,
										IsPrimary = false,
										IsShow = true,
										DataType = 0,
										Formular = "=inhoa[" + attr.Name + "]",
										CreatedTime = DateTime.Now,
										UpdatedTime = DateTime.Now,
										CreatedBy = _user.Id,
										SiteId = _user.SiteId,
										AttributeId = empty,
										Position = num5
									});
								}
								list6.Add(templateAttributeEntity);
								num5++;
								num6++;
							}
						}
						if (group.Assets != null)
						{
							int num7 = 1;
							foreach (AssetItem_Config item in group.Assets)
							{
								AssetType assetType = data.AssetTypes.AssetTypes.FirstOrDefault((AssetType m) => m.Id == item.AssetTypeId);
								if (assetType == null)
								{
									continue;
								}
								Guid assetCategoryId = assetType.AssetCategoryId;
								Guid id = Guid.NewGuid();
								list7.Add(new Template_AssetEntity
								{
									Id = id,
									FolderId = guid5,
									CategoryId = assetCategoryId,
									IsShow = true,
									SiteId = _user.SiteId,
									CreatedBy = _user.Id,
									CreatedTime = DateTime.Now,
									UpdatedTime = DateTime.Now,
									Position = num7
								});
								int num8 = 1;
								foreach (PiiRow assetItem in item.Properties)
								{
									Guid guid7;
									if (assetItem.DataType == 2)
									{
										guid7 = Guid.Empty;
									}
									else
									{
										ClientAssetAttributeEntity clientAssetAttributeEntity = list8.FirstOrDefault((ClientAssetAttributeEntity m) => m.AssetCategoryId == assetCategoryId && m.Title == assetItem.Name);
										if (clientAssetAttributeEntity == null)
										{
											guid7 = Guid.NewGuid();
											list8.Add(new ClientAssetAttributeEntity
											{
												Id = guid7,
												Title = assetItem.Name,
												AssetCategoryId = assetCategoryId,
												SiteId = _user.SiteId,
												CreatedBy = _user.Id,
												CreatedTime = DateTime.Now,
												UpdatedTime = DateTime.Now
											});
										}
										else
										{
											guid7 = clientAssetAttributeEntity.Id;
										}
									}
									TemplateAssetAttributeEntity templateAssetAttributeEntity = new TemplateAssetAttributeEntity
									{
										Id = Guid.NewGuid(),
										FolderId = guid5,
										CategoryId = assetCategoryId,
										ClientAssetAttributeId = guid7,
										Color = assetItem.Color.ToString(),
										IsShow = true,
										SiteId = _user.SiteId,
										CreatedBy = _user.Id,
										CreatedTime = DateTime.Now,
										UpdatedTime = DateTime.Now,
										Formular = assetItem.Formula,
										DataType = assetItem.DataType,
										HasTotal = false,
										Position = num8,
										AttributeName = assetItem.Name
									};
									if (assetItem.DataType == 2)
									{
										templateAssetAttributeEntity.Note = assetItem.Name;
									}
									list9.Add(templateAssetAttributeEntity);
									num8++;
								}
								num7++;
							}
						}
						if (group.Docs != null)
						{
							int num9 = 1;
							string empty2 = string.Empty;
							foreach (FileInGroup doc in group.Docs)
							{
								FileInfo fileInfo = new FileInfo(fileApp + "\\" + doc.File);
								empty2 = fileInfo.Name;
								string fileId = string.Empty;
								if (fileInfo.Exists)
								{
									FileStatus status;
									byte[] array = FileHelper.ReadFile(fileInfo.FullName, out status);
									if (status == FileStatus.Success)
									{
										string error = string.Empty;
										if (array != null && array.Length != 0)
										{
											Guid? guid8 = _fileStore.Save(array, out error);
											if (guid8.HasValue)
											{
												_service.UploadFile(array, guid8.Value);
												fileId = guid8.ToString();
											}
										}
									}
								}
								list10.Add(new TemplateDocumentEntity
								{
									Id = Guid.NewGuid(),
									FolderId = guid5,
									FileName = empty2,
									IsShow = !doc.IsHide,
									Title = doc.Name,
									IsPdf = false,
									Note = doc.Name,
									CreatedBy = _user.Id,
									SiteId = _user.SiteId,
									CreatedTime = DateTime.Now,
									UpdatedTime = DateTime.Now,
									FileId = fileId,
									Position = num9
								});
								num9++;
							}
						}
						num4++;
					}
				}
				num3++;
			}
		}
		report?.Invoke(0, UpdateFreeReport.GetProcess(0));
		_service.UpdateTemplateGroupEntities(list);
		report?.Invoke(0, UpdateFreeReport.GetProcess(1, 0));
		_service.UpdateTemplateAssetCategoryEntities(list2);
		report?.Invoke(0, UpdateFreeReport.GetProcess(2, 1));
		_service.UpdateTemplateAssetEntities(list7);
		_service.UpdateClientAssetAttributeEntities(list8);
		_service.UpdateTemplateAssetAttributeEntities(list9);
		report?.Invoke(0, UpdateFreeReport.GetProcess(3, 2));
		_service.UpdateTemplateCategoryEntities(list3);
		report?.Invoke(0, UpdateFreeReport.GetProcess(4, 3));
		_service.UpdateTemplateFolderEntities(list4);
		report?.Invoke(0, UpdateFreeReport.GetProcess(5, 4));
		_service.UpdateClientAttributeEntities(list5);
		_service.UpdateTemplateAttributeEntities(list6);
		report?.Invoke(0, UpdateFreeReport.GetProcess(6, 5));
		_service.UpdateTemplateDocumentEntities(list10);
		report?.Invoke(0, UpdateFreeReport.GetProcess(7, 6));
		_service.UpdateInfoRefGeneralEntities(list11);
		_service.UpdateInfoGeneralEntities(list12);
		report?.Invoke(0, UpdateFreeReport.GetProcess(7, 7));
		ImportClient(fileClient, list5, list8, list2, report);
	}

	private void ImportClient(FileInfo fileClient, List<ClientAttributeEntity> listAttribute, List<ClientAssetAttributeEntity> listAssetAttribute, List<TemplateAssetCategoryEntity> listTemplateAssetCategory, Action<int, object> report)
	{
		string json = string.Empty;
		using (StreamReader streamReader = new StreamReader(fileClient.FullName))
		{
			json = streamReader.ReadToEnd();
		}
		List<ImportClientFree_Client> list = JsonHelper.Deserialize<List<ImportClientFree_Client>>(json);
		List<ClientInfoEntity> list2 = new List<ClientInfoEntity>();
		List<ClientAssetEntity> list3 = new List<ClientAssetEntity>();
		List<ClientAssetAttributeValueEntity> list4 = new List<ClientAssetAttributeValueEntity>();
		List<ClientAttributeValueEntity> list5 = new List<ClientAttributeValueEntity>();
		if (list != null)
		{
			foreach (ImportClientFree_Client item in list)
			{
				Guid guid = Guid.NewGuid();
				list2.Add(new ClientInfoEntity
				{
					Id = guid,
					SiteId = _user.SiteId,
					CreatedBy = _user.Id,
					CreatedTime = DateTime.Now,
					UpdatedTime = DateTime.Now
				});
				if (item.Properties != null)
				{
					foreach (string[] attributeItem in item.Properties)
					{
						if (attributeItem != null && attributeItem.Length > 1)
						{
							ClientAttributeEntity clientAttributeEntity = listAttribute.FirstOrDefault((ClientAttributeEntity m) => m.Title == attributeItem[0]);
							if (clientAttributeEntity != null)
							{
								list5.Add(new ClientAttributeValueEntity
								{
									Id = Guid.NewGuid(),
									AttributeId = clientAttributeEntity.Id,
									Value = attributeItem[1],
									ClientId = guid,
									SiteId = _user.SiteId,
									CreatedBy = _user.Id,
									CreatedTime = DateTime.Now,
									UpdatedTime = DateTime.Now
								});
							}
						}
					}
				}
				if (item.PayInSlips == null)
				{
					continue;
				}
				int num = 1;
				foreach (ImportClientFree_PayInSlip assetItem in item.PayInSlips)
				{
					TemplateAssetCategoryEntity templateAssetCategory = listTemplateAssetCategory.FirstOrDefault((TemplateAssetCategoryEntity m) => m.Title == assetItem.TypeName);
					if (templateAssetCategory == null)
					{
						continue;
					}
					Guid guid2 = Guid.NewGuid();
					list3.Add(new ClientAssetEntity
					{
						Id = guid2,
						ClientId = guid,
						SiteId = _user.SiteId,
						CreatedBy = _user.Id,
						CreatedTime = DateTime.Now,
						UpdatedTime = DateTime.Now,
						Position = num,
						CategoryId = templateAssetCategory.Id
					});
					foreach (ImportClientFree_KeyValue assetValueItem in assetItem.Properties)
					{
						ClientAssetAttributeEntity clientAssetAttributeEntity = listAssetAttribute.FirstOrDefault((ClientAssetAttributeEntity m) => m.AssetCategoryId == templateAssetCategory.Id && m.Title == assetValueItem.Key);
						if (clientAssetAttributeEntity != null)
						{
							list4.Add(new ClientAssetAttributeValueEntity
							{
								Id = Guid.NewGuid(),
								AssetId = guid2,
								AttributeId = clientAssetAttributeEntity.Id,
								Value = assetValueItem.Value,
								SiteId = _user.SiteId,
								CreatedBy = _user.Id,
								CreatedTime = DateTime.Now,
								UpdatedTime = DateTime.Now
							});
						}
					}
					num++;
				}
			}
		}
		report?.Invoke(0, UpdateFreeReport.GetProcess(8, 7));
		_service.UpdateClientAssetAttributeValueEntities(list4);
		_service.UpdateClientAssetEntities(list3);
		_service.UpdateClientAttributeValueEntities(list5);
		_service.UpdateClientInfoEntities(list2);
		report?.Invoke(0, UpdateFreeReport.GetProcess(8, 8));
	}

	private ResponseModel ImportNote(FileInfo file, Action<int, object> report)
	{
		string text = "";
		ResponseModel result = new ResponseModel
		{
			Data = new string[2]
		};
		using (StreamReader streamReader = new StreamReader(file.FullName))
		{
			text = streamReader.ReadToEnd();
		}
		if (!string.IsNullOrEmpty(text))
		{
			new ResponseModel();
			report?.Invoke(0, UpdateFreeReport.GetProcess(10, 9));
			_utilityservice.UpdateAppUtility(_user, new UtilityModel
			{
				Content = text
			});
		}
		return result;
	}

	private ResponseModel ImportBranch(FileInfo file, Action<int, object> report)
	{
		ResponseModel result = new ResponseModel
		{
			Data = new string[2]
		};
		string value;
		using (StreamReader streamReader = new StreamReader(file.FullName))
		{
			value = streamReader.ReadToEnd();
		}
		if (!string.IsNullOrEmpty(value))
		{
			List<string[]> list = JsonConvert.DeserializeObject<List<string[]>>(value);
			if (list != null)
			{
				List<Info_Ref_BranchEntity> list2 = new List<Info_Ref_BranchEntity>();
				List<Info_BranchEntity> list3 = new List<Info_BranchEntity>();
				int num = 1;
				foreach (string[] item in list)
				{
					Guid guid = Guid.NewGuid();
					Info_Ref_BranchEntity info_Ref_BranchEntity = new Info_Ref_BranchEntity
					{
						Id = guid,
						SiteId = _user.SiteId,
						CreatedBy = _user.Id,
						Position = num,
						CreatedTime = DateTime.Now,
						UpdatedTime = DateTime.Now
					};
					if (item.Length != 0)
					{
						info_Ref_BranchEntity.Title = item[0];
					}
					if (item.Length > 1)
					{
						info_Ref_BranchEntity.Default = item[1];
					}
					list3.Add(new Info_BranchEntity
					{
						Id = Guid.NewGuid(),
						RefId = guid,
						Value = item[1],
						SiteId = _user.SiteId,
						CreatedBy = _user.Id,
						CreatedTime = DateTime.Now,
						UpdatedTime = DateTime.Now
					});
					list2.Add(info_Ref_BranchEntity);
					num++;
				}
				report?.Invoke(0, UpdateFreeReport.GetProcess(9, 8));
				_service.UpdateInfoRefBranchEntities(list2);
				_service.UpdateInfoBranchEntities(list3);
			}
		}
		return result;
	}

	public void UploadFileDuAn(string folderPath, Action<int, object> report)
	{
		ResponseModel responseModel = _fileManagerService.AddFolder(_user, new AddFolderModel
		{
			Title = "Dự án"
		});
		FileInfo[] files = new DirectoryInfo(folderPath).GetFiles();
		if (files.Length == 0)
		{
			return;
		}
		List<File_FileEntity> list = new List<File_FileEntity>();
		FileInfo[] array = files;
		foreach (FileInfo fileInfo in array)
		{
			try
			{
				string empty = string.Empty;
				FileStatus status;
				byte[] array2 = FileHelper.ReadFile(fileInfo.FullName, out status);
				if (status == FileStatus.Success)
				{
					string error = string.Empty;
					Guid? guid = _fileStore.Save(array2, out error);
					if (guid.HasValue)
					{
						_service.UploadFile(array2, guid.Value);
						empty = guid.ToString();
						list.Add(new File_FileEntity
						{
							Id = Guid.NewGuid(),
							FileId = empty,
							FolderId = (Guid)responseModel.Data,
							Title = fileInfo.Name,
							SiteId = _user.SiteId,
							CreatedBy = _user.Id,
							CreatedTime = DateTime.Now,
							UpdatedTime = DateTime.Now
						});
					}
				}
			}
			catch (Exception ex)
			{
				ShowMessage(ex.Message);
			}
		}
		report?.Invoke(0, UpdateFreeReport.GetProcess(11, 10));
		_service.UpdateFileEntities(list);
		report?.Invoke(0, UpdateFreeReport.GetProcess(12, 11));
		report?.Invoke(0, UpdateFreeReport.GetProcess(13, 12));
		report?.Invoke(0, UpdateFreeReport.GetProcess(13, 13));
	}

	public void DeleteAll(UserModel user, Action<ResponseModel> complete)
	{
		ILoading loading = MauBieuIoc.Kernel.Get<ILoading>(new IParameter[0]).Init(_owner);
		loading.DoWork += delegate(object loadingSender, DoWorkEventArgs eLoading)
		{
			ResponseModel result = _service.DeleteAll(user);
			eLoading.Result = result;
		};
		loading.RunWorkerCompleted += delegate(object loadingSender, RunWorkerCompletedEventArgs eLoading)
		{
			complete?.Invoke(eLoading.Result as ResponseModel);
		};
		loading.RunWorkerAsync();
	}
}
