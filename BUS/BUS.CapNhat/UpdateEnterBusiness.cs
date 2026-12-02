using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using BUS.KhachHang;
using Controls.Services;
using Ninject;
using Ninject.Parameters;
using Models.Entities;
using Models.Enums;
using Models.Helpers;
using Models.Interfaces.Client;
using Models.Interfaces.Core;
using Models.Interfaces.Main;
using Models.Interfaces.Update;
using Models.Interfaces.User;
using Models.Models.Core;
using Models.Models.Update;
using Models.Models.User;
using Models.ResourceFiles.Main;
using Models.ResourceFiles.Messages;
using User.Domains.Models;

namespace BUS.CapNhat;

public class UpdateEnterBusiness : IUpdateEnterBusiness
{
	private class UpdateReport
	{
		private static string _notStart = "Chưa tiến hành";

		private static string _updating = "Đang cập nhật";

		private static string _complete = "Hoàn thành";

		private static List<UpdateEnterItemModel> _needUpdateItems;

		public UpdateEnterItemModel Inprocess { get; set; }

		public UpdateEnterItemModel Complete { get; set; }

		public UpdateEnterItemModel Error { get; set; }

		public static List<UpdateEnterItemModel> NeedUpdateItems
		{
			get
			{
				if (_needUpdateItems == null)
				{
					_needUpdateItems = new List<UpdateEnterItemModel>
					{
						new UpdateEnterItemModel(0, "Cập nhật Modules", _notStart),
						new UpdateEnterItemModel(1, "Cập nhật Loại danh sách", _notStart),
						new UpdateEnterItemModel(2, "Cập nhật Danh sách", _notStart),
						new UpdateEnterItemModel(3, "Cập nhật Nhóm hồ sơ", _notStart),
						new UpdateEnterItemModel(4, "Cập nhật Hồ sơ", _notStart),
						new UpdateEnterItemModel(5, "Cập nhật Thuộc tính hồ sơ", _notStart),
						new UpdateEnterItemModel(6, "Cập nhật Mẫu biểu", _notStart),
						new UpdateEnterItemModel(7, "Cập nhật Thông tin chung", _notStart),
						new UpdateEnterItemModel(8, "Cập nhật Thông tin Thông dụng", _notStart),
						new UpdateEnterItemModel(9, "Cập nhật Thông tin Cá nhân", _notStart),
						new UpdateEnterItemModel(10, "Cập nhật Ghi chú", _notStart),
						new UpdateEnterItemModel(11, "Cập nhật Menu", _notStart),
						new UpdateEnterItemModel(12, "Cập nhật Tất cả mẫu biểu, tài liệu", _notStart),
						new UpdateEnterItemModel(13, "Cập nhật Tất cả dữ liệu khách hàng", _notStart),
						new UpdateEnterItemModel(14, "Cập nhật cấu hình export dữ liệu khách hàng", _notStart),
						new UpdateEnterItemModel(15, "Cập nhật cấu hình import dữ liệu khách hàng", _notStart),
						new UpdateEnterItemModel(16, "Cập nhật thuộc tính tìm kiếm khách hàng", _notStart),
						new UpdateEnterItemModel(17, "Cập nhật cấu hình trộn thư", _notStart),
						new UpdateEnterItemModel(18, "Cập nhật cấu hình Clipboard", _notStart),
						new UpdateEnterItemModel(19, "Kiểm tra ràng buộc dữ liệu", _notStart)
					}.OrderBy((UpdateEnterItemModel m) => m.Index).ToList();
				}
				return _needUpdateItems;
			}
		}

		public static UpdateReport GetProcess(UpdateEnum inprocess)
		{
			UpdateEnterItemModel updateEnterItemModel = NeedUpdateItems.Single((UpdateEnterItemModel m) => m.Index == (int)inprocess);
			updateEnterItemModel.Status = _updating;
			return new UpdateReport
			{
				Inprocess = updateEnterItemModel
			};
		}

		public static UpdateReport GetProcess(UpdateEnum inprocess, UpdateEnum complete)
		{
			UpdateReport process = GetProcess(inprocess);
			if (inprocess == complete)
			{
				process.Inprocess.Status = _complete;
			}
			process.Complete = NeedUpdateItems.Single((UpdateEnterItemModel m) => m.Index == (int)complete);
			process.Complete.Status = _complete;
			return process;
		}

		public static void Reset()
		{
			NeedUpdateItems.ForEach(delegate(UpdateEnterItemModel m)
			{
				m.Status = _notStart;
			});
		}
	}

	private enum UpdateEnum
	{
		Module,
		AssetType,
		Assets,
		Category,
		Folder,
		FolderAttribute,
		Document,
		BranchInfo,
		GeneralInfo,
		PersonalInfo,
		Note,
		Menus,
		Files,
		Clients,
		ExportTemplate,
		ImportTemplate,
		AttributeSearch,
		Letters,
		Clipboard,
		RecheckData
	}

	private string _url;

	private IFormOwner _owner;

	private UserModel _enterUser;

	private IFileService _fileService;

	private IUpdateApcService _service;

	private IClientService _clientService;

	private IMainService _mainService;

	public UpdateEnterBusiness(IUpdateApcService service, IFileService fileService, IClientService clientService, IMainService mainService)
	{
		_service = service;
		_fileService = fileService;
		_clientService = clientService;
		_mainService = mainService;
	}

	public void Init(IFormOwner owner)
	{
		_owner = owner;
	}

	public void Connect(string url, LoginModel loginModel, Action<ResponseModel> complete, Action<IEnumerable<UpdateEnterItemModel>> success)
	{
		ILoading loading = MauBieuIoc.Kernel.Get<ILoading>(new IParameter[0]).Init(_owner);
		loading.DoWork += delegate(object loadingSender, DoWorkEventArgs eLoading)
		{
			ResponseModel responseModel = new ResponseModel();
			try
			{
				if (new WcfService<IConnectService>(url).Channel.TestConnect())
				{
					LoginResponseModel loginResponseModel = new WcfService<ILoginService>(url + "/Login.svc").Channel.Login(loginModel.UserName, loginModel.Password);
					if (string.IsNullOrEmpty(loginResponseModel.Message))
					{
						_url = url;
						_enterUser = new UserModel
						{
							Id = loginResponseModel.User.Id,
							Token = loginResponseModel.User.Token,
							SiteId = loginResponseModel.User.SiteId
						};
						responseModel.Status = Status.Success;
						responseModel.Message = MainRes.ConnectSuccess;
					}
					else
					{
						responseModel.Status = Status.Fail;
						responseModel.Message = loginResponseModel.Message;
					}
				}
				else
				{
					responseModel.Status = Status.Fail;
					responseModel.Message = MainRes.CantConnect;
				}
			}
			catch (Exception ex)
			{
				responseModel.Status = Status.Fail;
				responseModel.Message = ex.Message;
			}
			eLoading.Result = responseModel;
		};
		loading.RunWorkerCompleted += delegate(object loadingSender, RunWorkerCompletedEventArgs eLoading)
		{
			ResponseModel responseModel2 = eLoading.Result as ResponseModel;
			complete?.Invoke(responseModel2);
			if (responseModel2.Status == Status.Success)
			{
				UpdateReport.Reset();
				success?.Invoke(UpdateReport.NeedUpdateItems);
			}
		};
		loading.RunWorkerAsync();
	}

	public void UpdateToEnter(UserModel user, List<Guid> groupIds, Action<ResponseModel> complete)
	{
		ILoading loading = MauBieuIoc.Kernel.Get<ILoading>(new IParameter[0]).Init(_owner);
		loading.DoWork += delegate(object loadingSender, DoWorkEventArgs eLoading)
		{
			ResponseModel responseModel = new ResponseModel();
			try
			{
				ResponseModel<UpdateToEnterModel> syncDataToEnter = _service.GetSyncDataToEnter(_enterUser, groupIds);
				if (syncDataToEnter.IsSuccess)
				{
					IUpdateEnterService channel = new WcfService<IUpdateEnterService>(_url + "/UpdateEnter.svc", _enterUser).Channel;
					foreach (TemplateDocumentModel item in syncDataToEnter.Data.TemplateGroups.SelectMany((TemplateGroupModel q) => q.TemplateCategories.SelectMany((TemplateCategoryModel w) => w.TemplateFolders.Where((TemplateFolderModel e) => !e.IsShowCategoryType).SelectMany((TemplateFolderModel r) => from y in r.TemplateDocuments
						where y.FromFileType != 2
						select y into t
						select (t)))).ToList())
					{
						Guid result = Guid.Empty;
						if (!string.IsNullOrEmpty(item.FileId) && Guid.TryParse(item.FileId, out result))
						{
							byte[] file = _service.GetFile(result);
							if (file != null && file.Length != 0)
							{
								Guid guid = channel.UploadFileToEnter(file, result);
								if (guid != Guid.Empty)
								{
									item.FolderId = guid;
								}
							}
						}
					}
					ResponseModel responseModel2 = channel.PostSyncDataToEnter(_enterUser, syncDataToEnter.Data);
					if (!responseModel2.IsSuccess)
					{
						responseModel.Status = Status.Fail;
						responseModel.Message = responseModel2.Message;
						eLoading.Result = responseModel;
					}
					else
					{
						responseModel.Status = Status.Success;
						eLoading.Result = responseModel;
					}
				}
				else
				{
					responseModel.Status = Status.Fail;
					responseModel.Message = syncDataToEnter.Message;
					eLoading.Result = responseModel;
				}
			}
			catch (Exception ex)
			{
				responseModel.Status = Status.Fail;
				responseModel.Message = ex.Message;
				eLoading.Result = responseModel;
			}
		};
		loading.RunWorkerCompleted += delegate(object loadingSender, RunWorkerCompletedEventArgs eLoading)
		{
			ResponseModel obj = eLoading.Result as ResponseModel;
			complete?.Invoke(obj);
		};
		loading.RunWorkerAsync();
	}

	public void Update(UserModel user, int takeClients, Action<UpdateEnterItemModel, UpdateEnterItemModel, UpdateEnterItemModel> report, Action<string> reportDetails, Action<ResponseModel> complete)
	{
		ILoading loading = MauBieuIoc.Kernel.Get<ILoading>(new IParameter[0]).Init(_owner);
		loading.DoWork += delegate(object loadingSender, DoWorkEventArgs eLoading)
		{
			ResponseModel responseModel = new ResponseModel();
			try
			{
				IUpdateEnterService updateWcf = new WcfService<IUpdateEnterService>(_url + "/UpdateEnter.svc", _enterUser).Channel;
				loading.ReportProgress(0, UpdateReport.GetProcess(UpdateEnum.Module));
				RunUpdate(updateWcf, loading, _enterUser, "Template_Groups", reportDetails, delegate(int pSize, int pIndex)
				{
					_service.UpdateTemplateGroupEntities(updateWcf.GetTemplateGroupEntities(_enterUser, pIndex, pSize));
				});
				loading.ReportProgress(0, UpdateReport.GetProcess(UpdateEnum.AssetType, UpdateEnum.Module));
				RunUpdate(updateWcf, loading, _enterUser, "Template_AssetCategories", reportDetails, delegate(int pSize, int pIndex)
				{
					_service.UpdateTemplateAssetCategoryEntities(updateWcf.GetTemplateAssetCategoryEntities(_enterUser, pIndex, pSize));
				});
				loading.ReportProgress(0, UpdateReport.GetProcess(UpdateEnum.Assets, UpdateEnum.AssetType));
				RunUpdate(updateWcf, loading, _enterUser, "Template_Assets", reportDetails, delegate(int pSize, int pIndex)
				{
					_service.UpdateTemplateAssetEntities(updateWcf.GetTemplateAssetEntities(_enterUser, pIndex, pSize));
				});
				RunUpdate(updateWcf, loading, _enterUser, "Template_AssetAttributes", reportDetails, delegate(int pSize, int pIndex)
				{
					_service.UpdateTemplateAssetAttributeEntities(updateWcf.GetTemplateAssetAttributeEntities(_enterUser, pIndex, pSize));
				});
				RunUpdate(updateWcf, loading, _enterUser, "Client_AssetAttributes", reportDetails, delegate(int pSize, int pIndex)
				{
					_service.UpdateClientAssetAttributeEntities(updateWcf.GetClientAssetAttributeEntities(_enterUser, pIndex, pSize));
				});
				loading.ReportProgress(0, UpdateReport.GetProcess(UpdateEnum.Category, UpdateEnum.Assets));
				RunUpdate(updateWcf, loading, _enterUser, "Template_Categories", reportDetails, delegate(int pSize, int pIndex)
				{
					_service.UpdateTemplateCategoryEntities(updateWcf.GetTemplateCategoryEntities(_enterUser, pIndex, pSize));
				});
				loading.ReportProgress(0, UpdateReport.GetProcess(UpdateEnum.Folder, UpdateEnum.Category));
				RunUpdate(updateWcf, loading, _enterUser, "Template_Folders", reportDetails, delegate(int pageSize, int pageIndex)
				{
					_service.UpdateTemplateFolderEntities(updateWcf.GetTemplateFolderEntities(_enterUser, pageIndex, pageSize));
				});
				loading.ReportProgress(0, UpdateReport.GetProcess(UpdateEnum.FolderAttribute, UpdateEnum.Folder));
				RunUpdate(updateWcf, loading, _enterUser, "Client_Attributes", reportDetails, delegate(int pageSize, int pageIndex)
				{
					_service.UpdateClientAttributeEntities(updateWcf.GetClientAttributeEntities(_enterUser, pageIndex, pageSize));
				});
				RunUpdate(updateWcf, loading, _enterUser, "Template_Attributes", reportDetails, delegate(int pageSize, int pageIndex)
				{
					_service.UpdateTemplateAttributeEntities(updateWcf.GetTemplateAttributeEntities(_enterUser, pageIndex, pageSize));
				});
				loading.ReportProgress(0, UpdateReport.GetProcess(UpdateEnum.Document, UpdateEnum.FolderAttribute));
				RunUpdate(updateWcf, loading, _enterUser, "Template_Documents", reportDetails, delegate(int pageSize, int pageIndex)
				{
					IEnumerable<TemplateDocumentEntity> templateDocumentEntities = updateWcf.GetTemplateDocumentEntities(_enterUser, pageIndex, pageSize);
					_service.UpdateTemplateDocumentEntities(templateDocumentEntities);
					foreach (TemplateDocumentEntity item in templateDocumentEntities)
					{
						Guid result = Guid.Empty;
						if (!string.IsNullOrEmpty(item.FileId) && Guid.TryParse(item.FileId, out result))
						{
							byte[] file = updateWcf.GetFile(result);
							if (file != null && file.Length != 0)
							{
								_service.UploadFile(file, result);
							}
						}
					}
				});
				loading.ReportProgress(0, UpdateReport.GetProcess(UpdateEnum.BranchInfo, UpdateEnum.Document));
				RunUpdate(updateWcf, loading, _enterUser, "Info_Ref_Branches", reportDetails, delegate(int pageSize, int pageIndex)
				{
					IEnumerable<Info_Ref_BranchEntity> infoRefBranchEntities = updateWcf.GetInfoRefBranchEntities(_enterUser, pageIndex, pageSize);
					infoRefBranchEntities = infoRefBranchEntities.Where((Info_Ref_BranchEntity q) => q.SiteId == _enterUser.SiteId).ToList();
					_service.UpdateInfoRefBranchEntities(infoRefBranchEntities);
				});
				RunUpdate(updateWcf, loading, _enterUser, "Info_Branches", reportDetails, delegate(int pageSize, int pageIndex)
				{
					IEnumerable<Info_BranchEntity> infoBranchEntities = updateWcf.GetInfoBranchEntities(_enterUser, pageIndex, pageSize);
					infoBranchEntities = infoBranchEntities.Where((Info_BranchEntity q) => q.SiteId == _enterUser.SiteId && q.CreatedBy == _enterUser.Id).ToList();
					_service.UpdateInfoBranchEntities(infoBranchEntities);
				});
				loading.ReportProgress(0, UpdateReport.GetProcess(UpdateEnum.GeneralInfo, UpdateEnum.BranchInfo));
				RunUpdate(updateWcf, loading, _enterUser, "Info_Ref_Generals", reportDetails, delegate(int pageSize, int pageIndex)
				{
					IEnumerable<Info_Ref_GeneralEntity> infoRefGeneralEntities = updateWcf.GetInfoRefGeneralEntities(_enterUser, pageIndex, pageSize);
					infoRefGeneralEntities = infoRefGeneralEntities.Where((Info_Ref_GeneralEntity q) => q.SiteId == _enterUser.SiteId).ToList();
					_service.UpdateInfoRefGeneralEntities(infoRefGeneralEntities);
				});
				RunUpdate(updateWcf, loading, _enterUser, "Info_Generals", reportDetails, delegate(int pageSize, int pageIndex)
				{
					IEnumerable<Info_GeneralEntity> infoGeneralEntities = updateWcf.GetInfoGeneralEntities(_enterUser, pageIndex, pageSize);
					infoGeneralEntities = infoGeneralEntities.Where((Info_GeneralEntity q) => q.SiteId == _enterUser.SiteId).ToList();
					_service.UpdateInfoGeneralEntities(infoGeneralEntities);
				});
				loading.ReportProgress(0, UpdateReport.GetProcess(UpdateEnum.PersonalInfo, UpdateEnum.GeneralInfo));
				RunUpdate(updateWcf, loading, _enterUser, "Info_Ref_Personals", reportDetails, delegate(int pageSize, int pageIndex)
				{
					IEnumerable<Info_Ref_PersonalEntity> infoRefPersonalEntities = updateWcf.GetInfoRefPersonalEntities(_enterUser, pageIndex, pageSize);
					infoRefPersonalEntities = infoRefPersonalEntities.Where((Info_Ref_PersonalEntity q) => q.SiteId == _enterUser.SiteId && q.CreatedBy == _enterUser.Id).ToList();
					_service.UpdateInfoRefPersonalEntities(infoRefPersonalEntities);
				});
				RunUpdate(updateWcf, loading, _enterUser, "Info_Personals", reportDetails, delegate(int pageSize, int pageIndex)
				{
					IEnumerable<Info_PersonalEntity> infoPersonalEntities = updateWcf.GetInfoPersonalEntities(_enterUser, pageIndex, pageSize);
					infoPersonalEntities = infoPersonalEntities.Where((Info_PersonalEntity q) => q.SiteId == _enterUser.SiteId).ToList();
					_service.UpdateInfoPersonalEntities(infoPersonalEntities);
				});
				loading.ReportProgress(0, UpdateReport.GetProcess(UpdateEnum.Note, UpdateEnum.PersonalInfo));
				RunUpdate(updateWcf, loading, _enterUser, "Utility_Notes", reportDetails, delegate(int pageSize, int pageIndex)
				{
					_service.UpdateNoteEntities(updateWcf.GetNoteEntities(_enterUser, pageIndex, pageSize));
				});
				loading.ReportProgress(0, UpdateReport.GetProcess(UpdateEnum.Menus, UpdateEnum.Note));
				loading.ReportProgress(0, UpdateReport.GetProcess(UpdateEnum.Files, UpdateEnum.Menus));
				RunUpdate(updateWcf, loading, _enterUser, "File_Files", reportDetails, delegate(int pageSize, int pageIndex)
				{
					_service.UpdateFolderEntities(updateWcf.GetFolderEntities(_enterUser, pageIndex, pageSize));
					IEnumerable<File_FileEntity> fileEntities = updateWcf.GetFileEntities(_enterUser, pageIndex, pageSize);
					_service.UpdateFileEntities(fileEntities);
					foreach (File_FileEntity item2 in fileEntities)
					{
						Guid result2 = Guid.Empty;
						if (!string.IsNullOrEmpty(item2.FileId) && Guid.TryParse(item2.FileId, out result2))
						{
							byte[] file2 = updateWcf.GetFile(result2);
							if (file2 != null && file2.Length != 0)
							{
								_service.UploadFile(file2, result2);
							}
						}
					}
				});
				if (takeClients == 0)
				{
					loading.ReportProgress(0, UpdateReport.GetProcess(UpdateEnum.Clients, UpdateEnum.Files));
					RunUpdate(updateWcf, loading, _enterUser, "Client_AssetAttributeValues", reportDetails, delegate(int pageSize, int pageIndex)
					{
						_service.UpdateClientAssetAttributeValueEntities(updateWcf.GetClientAssetAttributeValueEntities(_enterUser, pageIndex, pageSize));
					});
					RunUpdate(updateWcf, loading, _enterUser, "Client_Assets", reportDetails, delegate(int pageSize, int pageIndex)
					{
						_service.UpdateClientAssetEntities(updateWcf.GetClientAssetEntities(_enterUser, pageIndex, pageSize));
					});
					RunUpdate(updateWcf, loading, _enterUser, "Client_AttributeValues", reportDetails, delegate(int pageSize, int pageIndex)
					{
						_service.UpdateClientAttributeValueEntities(updateWcf.GetClientAttributeValueEntities(_enterUser, pageIndex, pageSize));
					});
					RunUpdate(updateWcf, loading, _enterUser, "Client_ClientInfo", reportDetails, delegate(int pageSize, int pageIndex)
					{
						_service.UpdateClientInfoEntities(updateWcf.GetClientInfoEntities(_enterUser, pageIndex, pageSize));
					});
					loading.ReportProgress(0, UpdateReport.GetProcess(UpdateEnum.ExportTemplate, UpdateEnum.Clients));
				}
				else
				{
					try
					{
						loading.ReportProgress(0, UpdateReport.GetProcess(UpdateEnum.Clients, UpdateEnum.Files));
						UpdateClientDataModel data = updateWcf.GetTopClients(_enterUser, takeClients);
						if (data.IsSuccess)
						{
							RunUpdate(null, loading, _enterUser, "Client_AssetAttributeValues", reportDetails, delegate
							{
								_service.UpdateClientAssetAttributeValueEntities(data.Client_AssetAttributeValues);
							});
							RunUpdate(null, loading, _enterUser, "Client_Assets", reportDetails, delegate
							{
								_service.UpdateClientAssetEntities(data.Client_Assets);
							});
							RunUpdate(null, loading, _enterUser, "Client_AttributeValues", reportDetails, delegate
							{
								_service.UpdateClientAttributeValueEntities(data.Client_AttributeValues);
							});
							RunUpdate(null, loading, _enterUser, "Client_ClientInfo", reportDetails, delegate
							{
								_service.UpdateClientInfoEntities(data.Client_ClientInfo);
							});
							loading.ReportProgress(0, UpdateReport.GetProcess(UpdateEnum.ExportTemplate, UpdateEnum.Clients));
						}
						else
						{
							loading.ReportProgress(0, new UpdateReport
							{
								Error = new UpdateEnterItemModel
								{
									Index = 13,
									Status = Res_Messages.APCEnterNeedUpdate
								}
							});
						}
					}
					catch (Exception)
					{
						loading.ReportProgress(0, new UpdateReport
						{
							Error = new UpdateEnterItemModel
							{
								Index = 13,
								Status = Res_Messages.APCEnterNeedUpdate
							}
						});
					}
				}
				try
				{
					RunUpdate(updateWcf, loading, _enterUser, "Export_Templates", reportDetails, delegate(int pageSize, int pageIndex)
					{
						_service.UpdateExportTemplateEntities(updateWcf.GetExportTemplateEntities(_enterUser, pageIndex, pageSize));
					});
					loading.ReportProgress(0, UpdateReport.GetProcess(UpdateEnum.ImportTemplate, UpdateEnum.ExportTemplate));
				}
				catch
				{
					loading.ReportProgress(0, new UpdateReport
					{
						Error = new UpdateEnterItemModel
						{
							Index = 14,
							Status = Res_Messages.APCEnterNeedUpdate
						}
					});
				}
				try
				{
					RunUpdate(updateWcf, loading, _enterUser, "Client_Import_Attributes", reportDetails, delegate(int pageSize, int pageIndex)
					{
						_service.UpdateImportTemplateEntities(updateWcf.GetImportTemplateEntities(_enterUser, pageIndex, pageSize));
					});
					loading.ReportProgress(100, UpdateReport.GetProcess(UpdateEnum.ImportTemplate, UpdateEnum.ImportTemplate));
				}
				catch
				{
					loading.ReportProgress(0, new UpdateReport
					{
						Error = new UpdateEnterItemModel
						{
							Index = 15,
							Status = Res_Messages.APCEnterNeedUpdate
						}
					});
				}
				try
				{
					RunUpdate(updateWcf, loading, _enterUser, "Client_AttributeSearchs", reportDetails, delegate(int pageSize, int pageIndex)
					{
						_service.UpdateClientAttributeSearchEntities(updateWcf.GetClientAttributeSearchEntities(_enterUser, pageIndex, pageSize));
					});
					loading.ReportProgress(100, UpdateReport.GetProcess(UpdateEnum.Letters, UpdateEnum.AttributeSearch));
				}
				catch
				{
					loading.ReportProgress(0, new UpdateReport
					{
						Error = new UpdateEnterItemModel
						{
							Index = 16,
							Status = Res_Messages.APCEnterNeedUpdate
						}
					});
				}
				try
				{
					RunUpdate(updateWcf, loading, _enterUser, "Utility_Letters", reportDetails, delegate(int pageSize, int pageIndex)
					{
						IEnumerable<Utility_LetterEntity> letterEntities = updateWcf.GetLetterEntities(_enterUser, pageIndex, pageSize);
						_service.UpdateLetterEntities(letterEntities);
						foreach (Utility_LetterEntity item3 in letterEntities)
						{
							byte[] file3 = updateWcf.GetFile(new Guid(item3.FileId));
							if (file3 != null && file3.Length != 0)
							{
								_service.UploadFile(file3, new Guid(item3.FileId));
							}
						}
					});
					loading.ReportProgress(0, UpdateReport.GetProcess(UpdateEnum.Clipboard, UpdateEnum.Letters));
				}
				catch
				{
					loading.ReportProgress(0, new UpdateReport
					{
						Error = new UpdateEnterItemModel
						{
							Index = 17,
							Status = Res_Messages.APCEnterNeedUpdate
						}
					});
				}
				try
				{
					IEnumerable<ClipboardGroupOptionEntity> clipboardGroupOptionEntities = updateWcf.GetClipboardGroupOptionEntities(_enterUser, 1, 1000);
					if (_service.UpdateClipboardGroupOptionEntities(clipboardGroupOptionEntities).IsSuccess)
					{
						IEnumerable<ClipboardOptionEntity> clipboardOptionEntities = updateWcf.GetClipboardOptionEntities(_enterUser, 1, 1000);
						if (_service.UpdateClipboardOptionEntities(clipboardOptionEntities).IsSuccess)
						{
							loading.ReportProgress(0, UpdateReport.GetProcess(UpdateEnum.RecheckData, UpdateEnum.Clipboard));
						}
						else
						{
							loading.ReportProgress(0, new UpdateReport
							{
								Error = new UpdateEnterItemModel
								{
									Index = 18,
									Status = Res_Messages.APCEnterNeedUpdate
								}
							});
						}
					}
					else
					{
						loading.ReportProgress(0, new UpdateReport
						{
							Error = new UpdateEnterItemModel
							{
								Index = 18,
								Status = Res_Messages.APCEnterNeedUpdate
							}
						});
					}
				}
				catch
				{
					loading.ReportProgress(0, new UpdateReport
					{
						Error = new UpdateEnterItemModel
						{
							Index = 18,
							Status = Res_Messages.APCEnterNeedUpdate
						}
					});
				}
				try
				{
					_mainService.FixClientAttributes(user);
					_mainService.FixClientAttributesSearch(user);
					_mainService.FixCreateByInfo(user);
					ClientImportBusiness.ClearImportCache();
					loading.ReportProgress(100, UpdateReport.GetProcess(UpdateEnum.RecheckData, UpdateEnum.RecheckData));
				}
				catch
				{
					loading.ReportProgress(0, new UpdateReport
					{
						Error = new UpdateEnterItemModel
						{
							Index = 19,
							Status = Res_Messages.APCEnterNeedUpdate
						}
					});
				}
				responseModel.Status = Status.Success;
				responseModel.Message = "Thực hiện thành công";
			}
			catch (Exception ex2)
			{
				responseModel.Message = ex2.Message;
				if (ex2.InnerException != null)
				{
					responseModel.Message = ex2.InnerException.Message;
					if (ex2.InnerException.InnerException != null)
					{
						responseModel.Message = ex2.InnerException.InnerException.Message;
					}
				}
				responseModel.Status = Status.Fail;
			}
			eLoading.Result = responseModel;
		};
		loading.ProgressChanged += delegate(object loadingSender, ProgressChangedEventArgs eLoading)
		{
			if (eLoading.UserState is string)
			{
				reportDetails?.Invoke(eLoading.UserState.ToString());
			}
			else
			{
				UpdateReport updateReport = eLoading.UserState as UpdateReport;
				report?.Invoke(updateReport.Inprocess, updateReport.Complete, updateReport.Error);
			}
		};
		loading.RunWorkerCompleted += delegate(object loadingSender, RunWorkerCompletedEventArgs eLoading)
		{
			complete?.Invoke(eLoading.Result as ResponseModel);
		};
		loading.RunWorkerAsync();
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

	private void RunUpdate(IUpdateEnterService updateWcf, ILoading loading, UserModel user, string table, Action<string> report, Action<int, int> action)
	{
		int num = 1000;
		int num2 = 1;
		if (updateWcf != null)
		{
			num2 = updateWcf.GetTotalPage(_enterUser, table, num);
		}
		for (int i = 0; i < num2; i++)
		{
			loading.ReportProgress(0, $"{i + 1}/{num2}");
			action(num, i + 1);
		}
	}
}
