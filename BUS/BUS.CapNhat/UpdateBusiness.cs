using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data.SQLite;
using System.IO;
using System.Linq;
using System.Net;
using System.Text;
using System.Web;
using Dapper;
using Dapper.Contrib.Extensions;
using Ninject;
using Ninject.Parameters;
using Models.Entities;
using Models.Enums;
using Models.Extensions;
using Models.Helpers;
using Models.Interfaces.Core;
using Models.Interfaces.Main;
using Models.Interfaces.PhuongAn;
using Models.Interfaces.Template;
using Models.Interfaces.Update;
using Models.Models.Core;
using Models.Models.Update;
using Models.PhuongAn;
using Models.ResourceFiles.Messages;
using Models.ResourceFiles.Update;

namespace BUS.CapNhat;

public class UpdateBusiness : IUpdateBusiness
{
	private string _updateFolderPath;

	private string _clientFolderPath;

	private IMainService _mainService;

	private IUpdateConfig _updateConfig;

	private IUpdateService _updateService;

	private ITemplateDocumentService _documentService;

	private IAppSetting _appSetting;

	public UpdateBusiness(IUpdateService updateService, IMainService mainService, IUpdateConfig updateConfig, ITemplateDocumentService documentService, IAppSetting appSetting)
	{
		_mainService = mainService;
		_updateConfig = updateConfig;
		_updateService = updateService;
		_documentService = documentService;
		_appSetting = appSetting;
		_clientFolderPath = PathHelper.AppPath;
		_updateFolderPath = PathHelper.MapPath("Updates");
	}

	public void SetupUpdate(UserModel user, string text, bool autoUpdate)
	{
		_mainService.SetupUpdate(user, text, autoUpdate);
	}

	public void CheckUpdate(IFormOwner owner, UserModel user, string linkUpdate, string client, string currentVersion, Action<ResponseModel<UpdateInfoModel>> complete)
	{
		ILoading loading = MauBieuIoc.Kernel.Get<ILoading>(new IParameter[0]);
		if (owner != null)
		{
			loading.Init(owner);
		}
		loading.DoWork += delegate(object loadingSender, DoWorkEventArgs eLoading)
		{
			ResponseModel<UpdateInfoModel> responseModel = new ResponseModel<UpdateInfoModel>();
			try
			{
				string text = linkUpdate + "/update/check";
				using WebClient webClient = new WebClient();
				webClient.Encoding = Encoding.UTF8;
				string text2 = webClient.DownloadString(text + "?v=" + HttpUtility.UrlEncode(currentVersion) + "&c=" + HttpUtility.UrlEncode(client));
				responseModel.Status = Status.Success;
				responseModel.Data = new UpdateInfoModel
				{
					HasUpdate = false
				};
				if (!string.IsNullOrEmpty(text2))
				{
					UpdateInfoModel updateInfoModel = JsonHelper.Deserialize<UpdateInfoModel>(text2);
					if (updateInfoModel != null)
					{
						responseModel.Data = updateInfoModel;
					}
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
			ResponseModel<UpdateInfoModel> obj = eLoading.Result as ResponseModel<UpdateInfoModel>;
			complete?.Invoke(obj);
		};
		loading.RunWorkerAsync();
	}

	public void GetInfo(UserModel user, string linkUpdate, string client, string currentVersion, Action<PackageInfoModel> complete)
	{
		BackgroundWorker backgroundWorker = new BackgroundWorker();
		backgroundWorker.DoWork += delegate(object loadingSender, DoWorkEventArgs eLoading)
		{
			PackageInfoModel result = Request<PackageInfoModel>(linkUpdate + "/info", client, currentVersion);
			eLoading.Result = result;
		};
		backgroundWorker.RunWorkerCompleted += delegate(object loadingSender, RunWorkerCompletedEventArgs eLoading)
		{
			if (eLoading.Result is PackageInfoModel obj)
			{
				complete?.Invoke(obj);
			}
		};
		backgroundWorker.RunWorkerAsync();
	}

	public void SelectPackage(IFormOwner owner, string packageFilePath, Action<ResponseModel<ZipPackageModel, string>> complete)
	{
		ILoading loading = MauBieuIoc.Kernel.Get<ILoading>(new IParameter[0]).Init(owner);
		loading.DoWork += delegate(object loadingSender, DoWorkEventArgs eLoading)
		{
			bool flag = true;
			string text = null;
			ResponseModel<ZipPackageModel, string> responseModel = new ResponseModel<ZipPackageModel, string>
			{
				Status = Status.Success
			};
			try
			{
				FileInfo fileInfo = new FileInfo(packageFilePath);
				if (!fileInfo.Exists)
				{
					responseModel.Status = Status.NotFound;
					responseModel.Message = "File không tồn tại!";
				}
				else
				{
					DirectoryInfo directoryInfo = new DirectoryInfo(_updateFolderPath);
					if (!directoryInfo.Exists)
					{
						directoryInfo.Create();
					}
					DirectoryInfo directoryInfo2 = directoryInfo.CreateSubdirectory(DateTime.Now.ToFileTime().ToString());
					text = directoryInfo2.FullName;
					ZipHelper.UnZip(fileInfo.FullName, directoryInfo2.FullName);
					if (!UpdatePackageSignature.Verify(directoryInfo2.FullName, out string signatureError))
					{
						// Gói chưa ký / sai chữ ký / bị sửa: từ chối, thư mục giải nén sẽ bị xóa bên dưới (flag = true)
						throw new InvalidDataException(signatureError);
					}
					// Chữ ký hợp lệ: bỏ file chữ ký để nó không bị chép vào thư mục cài đặt
					File.Delete(Path.Combine(directoryInfo2.FullName, UpdatePackageSignature.SignatureFileName));
					ZipPackageModel zipPackageModel = null;
					using (StreamReader streamReader = new StreamReader(directoryInfo2.FullName + "\\info.maubieu"))
					{
						string text2 = streamReader.ReadToEnd();
						if (!string.IsNullOrEmpty(text2))
						{
							text2 = Encoding.UTF8.GetString(Convert.FromBase64String(text2));
							zipPackageModel = JsonHelper.Deserialize<ZipPackageModel>(text2);
						}
					}
					if (zipPackageModel != null)
					{
						if (zipPackageModel.IsPro)
						{
							flag = false;
							responseModel.Data1 = zipPackageModel;
							responseModel.Data2 = directoryInfo2.FullName;
						}
						else
						{
							responseModel.Status = Status.Fail;
							responseModel.Message = "Package cập nhật không sử dụng cho phiên bản này!";
						}
					}
					else
					{
						responseModel.Status = Status.Fail;
						responseModel.Message = "Lỗi! Package bị lỗi file info.maubieu!";
					}
				}
			}
			catch (Exception ex)
			{
				responseModel.Status = Status.Fail;
				responseModel.Message = ex.Message;
			}
			if (flag && text != null && Directory.Exists(text))
			{
				Directory.Delete(text, recursive: true);
			}
			eLoading.Result = responseModel;
		};
		loading.RunWorkerCompleted += delegate(object loadingSender, RunWorkerCompletedEventArgs eLoading)
		{
			ResponseModel<ZipPackageModel, string> obj2 = eLoading.Result as ResponseModel<ZipPackageModel, string>;
			complete?.Invoke(obj2);
		};
		loading.RunWorkerAsync();
	}

	public void UpdateFromZip(IFormOwner owner, UserModel user, string unzipFolderPath, string appVersion, Action<ResponseModel<string>> complete)
	{
		ILoading loading = MauBieuIoc.Kernel.Get<ILoading>(new IParameter[0]).Init(owner);
		loading.DoWork += delegate(object loadingSender, DoWorkEventArgs eLoading)
		{
			ResponseModel<string> responseModel = new ResponseModel<string>();
			DirectoryInfo directoryInfo = new DirectoryInfo(unzipFolderPath);
			if (directoryInfo.Exists)
			{
				responseModel = ProcessPackage(user, appVersion, directoryInfo);
			}
			else
			{
				responseModel.Status = Status.NotFound;
				responseModel.Message = Res_ValidationMessage.NotFoundData;
			}
			eLoading.Result = responseModel;
		};
		loading.RunWorkerCompleted += delegate(object loadingSender, RunWorkerCompletedEventArgs eLoading)
		{
			ResponseModel<string> obj = eLoading.Result as ResponseModel<string>;
			complete?.Invoke(obj);
		};
		loading.RunWorkerAsync();
	}

	public void ProcessUpdate(IFormOwner owner, UserModel user, Action<string> report, Action<ResponseModel<ProcessUpdateModel>> complete)
	{
		report?.Invoke("Đang xử lý dữ liệu cập nhật...");
		ILoading loading = MauBieuIoc.Kernel.Get<ILoading>(new IParameter[0]).Init(owner);
		loading.DoWork += delegate(object loadingSender, DoWorkEventArgs eLoading)
		{
			ResponseModel<ProcessUpdateModel> rep = new ResponseModel<ProcessUpdateModel>
			{
				Status = Status.Success
			};
			// Chạy mỗi lần khởi động (rẻ khi index đã có); lần đầu trên DB ~100MB mất khoảng 0,5 giây.
			_updateService.EnsurePerformanceIndexes();
			if (!File.Exists(_updateConfig.FileUpdateVersion))
			{
				rep = _updateService.ProcessUpdate(user, delegate(string status)
				{
					loading.ReportProgress(0, status);
				});
				using StreamWriter streamWriter = new StreamWriter(_updateConfig.FileUpdateVersion, append: false);
				streamWriter.Write(_appSetting.AppVersion);
			}
			if (!File.Exists(_updateConfig.FileUpdateTime))
			{
				InternalUpdate(owner, user, _mainService.GetLinkUpdate(user), null, delegate(string reportInternal)
				{
					report?.Invoke(reportInternal);
				}, delegate(ResponseModel<ProcessUpdateModel> internalRep)
				{
					// Đồng bộ nội bộ lúc khởi động không được chặn mở app (máy không có/không truy cập được
					// thư mục đồng bộ vẫn phải dùng được). Chỉ khi đồng bộ đã chạy nhưng còn bảng lỗi thì
					// không ghi FileUpdateTime, để lần khởi động sau đồng bộ lại.
					if (internalRep != null && internalRep.Status == Status.Fail)
					{
						ApcLog.Logger?.Error("Đồng bộ nội bộ lúc khởi động không thành công: " + internalRep.Message);
						if (internalRep.Message != null && internalRep.Message.StartsWith(PartialSyncMessage))
						{
							return;
						}
					}
					rep.Message = UpdateRes.UpdateSuccess;
					rep.Status = Status.Success;
					using StreamWriter streamWriter2 = new StreamWriter(_updateConfig.FileUpdateTime, append: false);
					streamWriter2.Write(DateTime.Now);
				}, loading);
			}
			eLoading.Result = rep;
		};
		loading.ProgressChanged += delegate(object loadingSender, ProgressChangedEventArgs eLoading)
		{
			if (eLoading.UserState is string obj)
			{
				report?.Invoke(obj);
			}
		};
		loading.RunWorkerCompleted += delegate(object loadingSender, RunWorkerCompletedEventArgs eLoading)
		{
			ResponseModel<ProcessUpdateModel> obj2 = eLoading.Result as ResponseModel<ProcessUpdateModel>;
			complete?.Invoke(obj2);
		};
		loading.RunWorkerAsync();
	}

	public void LoadRecentUpdateDocument(IFormOwner owner, UserModel user, RecentUpdateTime time, Action<IEnumerable<RecentUpdateDocumentModel>> complete)
	{
		ILoading loading = MauBieuIoc.Kernel.Get<ILoading>(new IParameter[0]).Init(owner);
		loading.DoWork += delegate(object loadingSender, DoWorkEventArgs eLoading)
		{
			DateTime lastTime = DateTime.Now;
			if (time == RecentUpdateTime.Last2day)
			{
				lastTime = DateTime.Now.AddDays(-2.0);
			}
			else if (time == RecentUpdateTime.LastWeek)
			{
				lastTime = DateTime.Now.AddDays(-7.0);
			}
			else if (time == RecentUpdateTime.LastMonth)
			{
				lastTime = DateTime.Now.AddMonths(-1);
			}
			eLoading.Result = _updateService.GetRecentUpdateDocuments(user, lastTime);
		};
		loading.RunWorkerCompleted += delegate(object loadingSender, RunWorkerCompletedEventArgs eLoading)
		{
			IEnumerable<RecentUpdateDocumentModel> obj = eLoading.Result as IEnumerable<RecentUpdateDocumentModel>;
			complete?.Invoke(obj);
		};
		loading.RunWorkerAsync();
	}

	public void CreateUpdatePackage(IFormOwner owner, UserModel user, string currentVersion, CreateUpdateModel createUpdate, Action<ResponseModel<string>> complete, Action<string> reportAction)
	{
		ILoading loading = MauBieuIoc.Kernel.Get<ILoading>(new IParameter[0]).Init(owner);
		loading.DoWork += delegate(object loadingSender, DoWorkEventArgs eLoading)
		{
			ResponseModel<string> responseModel = new ResponseModel<string>();
			if (createUpdate != null)
			{
				if (!string.IsNullOrEmpty(createUpdate.UpdateFolderPath))
				{
					DirectoryInfo directoryInfo = new DirectoryInfo(createUpdate.UpdateFolderPath);
					if (directoryInfo.Exists)
					{
						string text = directoryInfo.FullName + "\\Files";
						if (!Directory.Exists(text))
						{
							Directory.CreateDirectory(text);
						}
						string[] files = Directory.GetFiles(text);
						for (int i = 0; i < files.Length; i++)
						{
							_ = files[i];
							if (File.Exists(text + "\\update.maubieu"))
							{
								File.Delete(text + "\\update.maubieu");
							}
						}
						int num = 1;
						int num2 = Directory.GetFiles(_clientFolderPath).Count();
						files = Directory.GetFiles(_clientFolderPath);
						for (int i = 0; i < files.Length; i++)
						{
							FileInfo fileInfo = new FileInfo(files[i]);
							if (!new List<string> { "update.exe", "update.5491", "updateversion.5491", "updateinternal.5491" }.Contains(fileInfo.Name.ToLower()))
							{
								File.Copy(fileInfo.FullName, text + "\\" + fileInfo.Name, overwrite: true);
								loading.ReportProgress(0, $"Quá trình sao chép hệ thống {num++}/{num2}");
							}
						}
						// DLL đã được post-build dời vào ThuVien\: chép cả thư mục này, giữ nguyên cấu trúc
						string libFolder = Path.GetFullPath(Path.Combine(_clientFolderPath, LibraryFolderName)).TrimEnd('\\');
						if (Directory.Exists(libFolder))
						{
							foreach (string libFile in Directory.GetFiles(libFolder, "*", SearchOption.AllDirectories))
							{
								string destFile = Path.Combine(text, LibraryFolderName + "\\" + libFile.Substring(libFolder.Length + 1));
								Directory.CreateDirectory(Path.GetDirectoryName(destFile));
								File.Copy(libFile, destFile, overwrite: true);
							}
						}
						string text2 = directoryInfo.FullName + "\\Update";
						if (!Directory.Exists(text2))
						{
							Directory.CreateDirectory(text2);
						}
						else
						{
							files = Directory.GetFiles(text2);
							for (int i = 0; i < files.Length; i++)
							{
								File.Delete(files[i]);
							}
						}
						if (createUpdate.Branch || createUpdate.FolderAndDoc || createUpdate.General || createUpdate.Personal || createUpdate.ImExport || createUpdate.Clipboard || createUpdate.QRCode || createUpdate.PhuongAn)
						{
							string filePath = text2 + "\\Update.db";
							byte[] updateDb = _updateService.GetUpdateDb(user, createUpdate);
							FileHelper.WriteFile(filePath, updateDb);
						}
						if (createUpdate.FolderAndDoc)
						{
							string text3 = text2 + "\\MauHoSo";
							if (Directory.Exists(text3))
							{
								files = Directory.GetFiles(text3);
								for (int i = 0; i < files.Length; i++)
								{
									File.Delete(files[i]);
								}
							}
							else
							{
								Directory.CreateDirectory(text3);
							}
							DirectoryInfo directoryInfo2 = new DirectoryInfo(_updateService.GetDocFolderPath());
							if (directoryInfo2.Exists)
							{
								int num3 = 1;
								int num4 = directoryInfo2.EnumerateFiles().Count();
								foreach (FileInfo item in directoryInfo2.EnumerateFiles())
								{
									item.CopyTo(text3 + "\\" + item.Name);
									loading.ReportProgress(0, $"Quá trình sao chép file mẫu gốc {num3++}/{num4}");
								}
							}
						}
						responseModel.Data = createUpdate.UpdateFolderPath;
						string text4 = directoryInfo.FullName + "\\share.db";
						bool parseViaFramework = false;
						if (text4.StartsWith("\\\\"))
						{
							parseViaFramework = true;
						}
						if (!File.Exists(text4))
						{
							SQLiteConnection.CreateFile(text4);
							using SQLiteConnection sQLiteConnection = new SQLiteConnection("Data Source=" + text4 + ";Version=3", parseViaFramework);
							sQLiteConnection.Open();
							sQLiteConnection.Execute("\r\n                                        CREATE TABLE [Update_Versions] (\r\n                                          [Id] uniqueidentifier NOT NULL\r\n                                        , [SiteId] int  NOT NULL\r\n                                        , [Version] nvarchar(4000)  NULL\r\n                                        , [VerNumber] int  NOT NULL\r\n                                        , [Content] nvarchar(4000)  NULL\r\n                                        , [Note] nvarchar(4000)  NULL\r\n                                        , [CreatedTime] datetime NOT NULL\r\n                                        , [CreatedBy] uniqueidentifier NOT NULL\r\n                                        , CONSTRAINT [PK_dbo.Update_Versions] PRIMARY KEY ([Id])\r\n                                        );\r\n                                    ", null, null, null, null);
						}
						using (SQLiteConnection sQLiteConnection2 = new SQLiteConnection("Data Source=" + text4 + ";Version=3", parseViaFramework))
						{
							sQLiteConnection2.Open();
							sQLiteConnection2.Execute("delete from Update_Versions", null, null, null, null);
							Update_VersionEntity update_VersionEntity = new Update_VersionEntity
							{
								Id = Guid.NewGuid(),
								CreatedBy = user.Id,
								CreatedTime = DateTime.Now,
								Note = createUpdate.UpdateContent,
								Version = currentVersion,
								VerNumber = VersionHelper.ToLegacyNumber(currentVersion)
							};
							ContentUpdateVersion contentUpdateVersion = new ContentUpdateVersion
							{
								Content = new CreateUpdateModel
								{
									Branch = createUpdate.Branch,
									FolderAndDoc = createUpdate.FolderAndDoc,
									General = createUpdate.General,
									Personal = createUpdate.Personal,
									ImExport = createUpdate.ImExport,
									UpdateContent = createUpdate.UpdateContent,
									UpdateVersion = createUpdate.UpdateVersion,
									Clipboard = createUpdate.Clipboard,
									QRCode = createUpdate.QRCode,
									PhuongAn = createUpdate.PhuongAn
								},
								UpdateInfo = new List<string>()
							};
							if (createUpdate.FolderAndDoc)
							{
								contentUpdateVersion.UpdateInfo.Add(UpdateRes.UpdateFolderAndDoc);
							}
							if (createUpdate.ImExport)
							{
								contentUpdateVersion.UpdateInfo.Add(UpdateRes.UpdateImExport);
							}
							if (createUpdate.Branch)
							{
								contentUpdateVersion.UpdateInfo.Add(UpdateRes.UpdateBranch);
							}
							if (createUpdate.General)
							{
								contentUpdateVersion.UpdateInfo.Add(UpdateRes.UpdateGeneral);
							}
							if (createUpdate.Personal)
							{
								contentUpdateVersion.UpdateInfo.Add(UpdateRes.UpdatePersonal);
							}
							if (createUpdate.Clipboard)
							{
								contentUpdateVersion.UpdateInfo.Add(UpdateRes.UpdateClipboard);
							}
							if (createUpdate.QRCode)
							{
								contentUpdateVersion.UpdateInfo.Add(UpdateRes.UpdateQRCode);
							}
							if (createUpdate.PhuongAn)
							{
								contentUpdateVersion.UpdateInfo.Add(UpdateRes.UpdatePhuongAn);
							}
							update_VersionEntity.Content = JsonHelper.Serialize(contentUpdateVersion);
							sQLiteConnection2.Insert(update_VersionEntity, null, null);
						}
						responseModel.Status = Status.Success;
						_updateService.ChangeLastUpdate(user, DateTime.Now);
					}
					else
					{
						responseModel.Message = UpdateRes.NeedUpdateFolderPath;
					}
				}
				else
				{
					responseModel.Message = UpdateRes.NeedUpdateFolderPath;
				}
			}
			else
			{
				responseModel.Message = Res_Warning.SystemError;
			}
			eLoading.Result = responseModel;
		};
		loading.ProgressChanged += delegate(object loadingSender, ProgressChangedEventArgs eLoading)
		{
			if (eLoading.UserState is string obj)
			{
				reportAction?.Invoke(obj);
			}
		};
		loading.RunWorkerCompleted += delegate(object loadingSender, RunWorkerCompletedEventArgs eLoading)
		{
			ResponseModel<string> obj2 = eLoading.Result as ResponseModel<string>;
			complete?.Invoke(obj2);
		};
		loading.RunWorkerAsync();
	}

	public void CheckInternalUpdate(IFormOwner owner, UserModel user, string currentVersion, string updateFolderPath, Action<ResponseModel<ContentUpdateVersion>> complete)
	{
		ILoading loading = MauBieuIoc.Kernel.Get<ILoading>(new IParameter[0]).Init(owner);
		loading.DoWork += delegate(object loadingSender, DoWorkEventArgs eLoading)
		{
			DateTime? lastUpdate = _updateService.GetLastUpdate(user);
			eLoading.Result = GetInternalUpdateInfo(currentVersion, updateFolderPath, lastUpdate);
		};
		loading.RunWorkerCompleted += delegate(object loadingSender, RunWorkerCompletedEventArgs eLoading)
		{
			ResponseModel<ContentUpdateVersion> obj = eLoading.Result as ResponseModel<ContentUpdateVersion>;
			complete?.Invoke(obj);
		};
		loading.RunWorkerAsync();
	}

	private const string PartialSyncMessage = "Đồng bộ chưa hoàn tất:";

	public void InternalUpdate(IFormOwner owner, UserModel user, string updateFolderPath, DateTime? lastUpdate, Action<string> report, Action<ResponseModel<ProcessUpdateModel>> complete, ILoading loading)
	{
		ResponseModel<ProcessUpdateModel> responseModel = new ResponseModel<ProcessUpdateModel>();
		ResponseModel<ContentUpdateVersion> internalUpdateInfo = GetInternalUpdateInfo(_appSetting.AppVersion, updateFolderPath, lastUpdate);
		if (internalUpdateInfo.Status == Status.Success)
		{
			CreateUpdateModel content = internalUpdateInfo.Data.Content;
			List<string> list = new List<string>();
			if (content.FolderAndDoc)
			{
				DirectoryInfo directoryInfo = new DirectoryInfo(updateFolderPath + "\\Update\\MauHoSo");
				if (directoryInfo.Exists)
				{
					string docFolderPath = _updateService.GetDocFolderPath();
					int num = 1;
					foreach (FileInfo item in directoryInfo.EnumerateFiles())
					{
						try
						{
							item.CopyTo(Path.Combine(docFolderPath, item.Name), overwrite: true);
						}
						catch (Exception ex)
						{
							list.Add(item.Name + ": " + ex.Message);
						}
						loading.ReportProgress(0, $"Đang sao chép {num} file");
						num++;
					}
				}
			}
			if (content.Branch)
			{
				Collect(list, "Info_Sites", UpdateInternalData<Info_SiteEntity>(user, loading, updateFolderPath, "Info_Sites"));
				Collect(list, "Info_Ref_Branches", UpdateInternalData<Info_Ref_BranchEntity>(user, loading, updateFolderPath, "Info_Ref_Branches"));
				Collect(list, "Info_Branches", UpdateInternalData<Info_BranchEntity>(user, loading, updateFolderPath, "Info_Branches"));
			}
			if (content.General)
			{
				Collect(list, "Info_Ref_Generals", UpdateInternalData<Info_Ref_GeneralEntity>(user, loading, updateFolderPath, "Info_Ref_Generals"));
				Collect(list, "Info_Generals", UpdateInternalData<Info_GeneralEntity>(user, loading, updateFolderPath, "Info_Generals"));
			}
			if (content.Personal)
			{
				Collect(list, "Info_Personals", UpdateInternalDataForPersonal(user, loading, updateFolderPath, "Info_Personals"));
				Collect(list, "Info_Ref_Personals", UpdateInternalDataForPersonalRef(user, loading, updateFolderPath, "Info_Ref_Personals"));
			}
			if (content.ImExport)
			{
				Collect(list, "Export_Templates", UpdateInternalData<Export_TemplateEntity>(user, loading, updateFolderPath, "Export_Templates"));
				Collect(list, "Client_Import_Attributes", UpdateInternalData<ClientImportAttributeEntity>(user, loading, updateFolderPath, "Client_Import_Attributes"));
				Collect(list, "Import_Excel_Templates", UpdateInternalData<ImportExcelTemplateEnitity>(user, loading, updateFolderPath, "Import_Excel_Templates"));
			}
			if (content.FolderAndDoc)
			{
				Collect(list, "Utility_Letters", UpdateInternalData<Utility_LetterEntity>(user, loading, updateFolderPath, "Utility_Letters"));
				Collect(list, "Template_Groups", UpdateInternalData<Template_GroupEntity>(user, loading, updateFolderPath, "Template_Groups"));
				Collect(list, "Template_Folders", UpdateInternalData<TemplateFolderEntity>(user, loading, updateFolderPath, "Template_Folders"));
				Collect(list, "Template_Documents", UpdateInternalData<TemplateDocumentEntity>(user, loading, updateFolderPath, "Template_Documents"));
				Collect(list, "Template_Categories", UpdateInternalData<TemplateCategoryEntity>(user, loading, updateFolderPath, "Template_Categories"));
				Collect(list, "Template_Attributes", UpdateInternalData<TemplateAttributeEntity>(user, loading, updateFolderPath, "Template_Attributes"));
				Collect(list, "Template_Assets", UpdateInternalData<Template_AssetEntity>(user, loading, updateFolderPath, "Template_Assets"));
				Collect(list, "Template_AssetCategories", UpdateInternalData<TemplateAssetCategoryEntity>(user, loading, updateFolderPath, "Template_AssetCategories"));
				Collect(list, "Template_AssetAttributes", UpdateInternalData<TemplateAssetAttributeEntity>(user, loading, updateFolderPath, "Template_AssetAttributes"));
				Collect(list, "File_Folders", UpdateInternalData<File_FolderEntity>(user, loading, updateFolderPath, "File_Folders"));
				Collect(list, "File_Files", UpdateInternalData<File_FileEntity>(user, loading, updateFolderPath, "File_Files"));
				Collect(list, "Client_AttributeSearchs", UpdateInternalData<ClientAttributeSearchEntity>(user, loading, updateFolderPath, "Client_AttributeSearchs"));
				Collect(list, "Client_Attributes", UpdateInternalData<ClientAttributeEntity>(user, loading, updateFolderPath, "Client_Attributes"));
				Collect(list, "Client_AssetAttributes", UpdateInternalData<ClientAssetAttributeEntity>(user, loading, updateFolderPath, "Client_AssetAttributes"));
			}
			// Sau nhóm Hồ sơ mẫu biểu: gán mẫu cho loại hồ sơ cần Template_Folders đã cập nhật.
			if (content.PhuongAn)
			{
				Collect(list, "PA_Templates", UpdateInternalDataForPhuongAn(user, loading, updateFolderPath));
			}
			if (content.Clipboard)
			{
				Collect(list, "App_ClipboardGroupOption", UpdateInternalData<ClipboardGroupOptionEntity>(user, loading, updateFolderPath, "App_ClipboardGroupOption"));
				Collect(list, "App_ClipboardOption", UpdateInternalData<ClipboardOptionEntity>(user, loading, updateFolderPath, "App_ClipboardOption"));
			}
			if (content.QRCode)
			{
				Collect(list, "App_QRCodeGroupOption", UpdateInternalData<QRCodeGroupOptionEntity>(user, loading, updateFolderPath, "App_QRCodeGroupOption"));
				Collect(list, "App_QRCodeOption", UpdateInternalData<QRCodeOptionEntity>(user, loading, updateFolderPath, "App_QRCodeOption"));
			}
			if (list.Count == 0)
			{
				responseModel.Status = Status.Success;
				_updateService.ChangeLastUpdate(user, DateTime.Now);
			}
			else
			{
				// Không đánh dấu đã đồng bộ khi còn bảng lỗi, để lần sau đồng bộ lại.
				responseModel.Status = Status.Fail;
				responseModel.Message = PartialSyncMessage + "\r\n" + string.Join("\r\n", list.ToArray());
			}
		}
		else
		{
			responseModel.Status = internalUpdateInfo.Status;
			responseModel.Message = internalUpdateInfo.Message;
		}
		complete?.Invoke(responseModel);
	}

	public void UpdateFolderPath(IFormOwner owner, UserModel user, string updateFolderPath)
	{
		ILoading loading = MauBieuIoc.Kernel.Get<ILoading>(new IParameter[0]).Init(owner);
		loading.DoWork += delegate
		{
			_updateService.UpdateFolderPath(user, updateFolderPath);
		};
		loading.RunWorkerCompleted += delegate
		{
		};
		loading.RunWorkerAsync();
	}

	private static bool UpdateTableExists(SQLiteConnection connection, string table)
	{
		return connection.ExecuteScalar<long>("select count(*) from sqlite_master where type='table' and name=@table", new
		{
			table
		}, null, null, null) > 0;
	}

	private static void Collect(List<string> errors, string table, ResponseModel result)
	{
		if (result == null || result.Status != Status.Success)
		{
			errors.Add(table + ": " + (result?.Message ?? "lỗi không xác định"));
		}
	}

	private ResponseModel UpdateInternalData<T>(UserModel user, ILoading loading, string updateFolderPath, string table) where T : class
	{
		try
		{
			loading.ReportProgress(0, "Updating " + table + "...");
			bool parseViaFramework = false;
			if (updateFolderPath.StartsWith("\\\\"))
			{
				parseViaFramework = true;
			}
			using SQLiteConnection sQLiteConnection = new SQLiteConnection("Data Source=" + updateFolderPath + "\\Update\\Update.db;Version=3", parseViaFramework);
			sQLiteConnection.Open();
			if (!UpdateTableExists(sQLiteConnection, table))
			{
				// Nhóm dữ liệu này không được chọn khi tạo gói (bảng đã bị loại khỏi Update.db): bỏ qua.
				return new ResponseModel
				{
					Status = Status.Success
				};
			}
			List<T> datas = sQLiteConnection.Query<T>("select * from " + table, null, null, buffered: true, null, null).ToList();
			return _updateService.UpdateData(user, table, datas);
		}
		catch (Exception ex)
		{
			return new ResponseModel
			{
				Status = Status.Fail,
				Message = ex.Message
			};
		}
	}

	private ResponseModel UpdateInternalDataForPersonalRef(UserModel user, ILoading loading, string updateFolderPath, string table)
	{
		try
		{
			loading.ReportProgress(0, "Updating " + table + "...");
			bool parseViaFramework = false;
			if (updateFolderPath.StartsWith("\\\\"))
			{
				parseViaFramework = true;
			}
			using SQLiteConnection sQLiteConnection = new SQLiteConnection("Data Source=" + updateFolderPath + "\\Update\\Update.db;Version=3", parseViaFramework);
			sQLiteConnection.Open();
			if (!UpdateTableExists(sQLiteConnection, table))
			{
				// Nhóm dữ liệu này không được chọn khi tạo gói (bảng đã bị loại khỏi Update.db): bỏ qua.
				return new ResponseModel
				{
					Status = Status.Success
				};
			}
			List<Info_Ref_PersonalEntity> data = sQLiteConnection.Query<Info_Ref_PersonalEntity>("select * from " + table, null, null, buffered: true, null, null).ToList();
			return _updateService.UpdateDataForPersonalRef(user, table, data);
		}
		catch (Exception ex)
		{
			return new ResponseModel
			{
				Status = Status.Fail,
				Message = ex.Message
			};
		}
	}

	// Phương án: trộn theo Id thay cho xoá sạch rồi chèn lại, để mẫu do máy nhận tự tạo không bị mất.
	private ResponseModel UpdateInternalDataForPhuongAn(UserModel user, ILoading loading, string updateFolderPath)
	{
		try
		{
			loading.ReportProgress(0, "Updating PA_Templates...");
			bool parseViaFramework = updateFolderPath.StartsWith("\\\\");
			List<PA_TemplateEntity> templates;
			List<PA_TemplateFolderEntity> folders;
			using (SQLiteConnection sQLiteConnection = new SQLiteConnection("Data Source=" + updateFolderPath + "\\Update\\Update.db;Version=3", parseViaFramework))
			{
				sQLiteConnection.Open();
				if (!UpdateTableExists(sQLiteConnection, "PA_Templates"))
				{
					// Gói tạo từ bản cũ hoặc không chọn nhóm này: không đụng tới mẫu ở máy nhận.
					return new ResponseModel
					{
						Status = Status.Success
					};
				}
				templates = sQLiteConnection.Query<PA_TemplateEntity>("select * from PA_Templates", null, null, buffered: true, null, null).ToList();
				folders = UpdateTableExists(sQLiteConnection, "PA_TemplateFolders") ? sQLiteConnection.Query<PA_TemplateFolderEntity>("select * from PA_TemplateFolders", null, null, buffered: true, null, null).ToList() : new List<PA_TemplateFolderEntity>();
			}
			ResponseModel<PaMergeReport> merged = MauBieuIoc.Kernel.Get<IPhuongAnService>(new IParameter[0]).MergeSynced(user, templates, folders);
			return new ResponseModel
			{
				Status = merged.Status,
				Message = merged.Message
			};
		}
		catch (Exception ex)
		{
			return new ResponseModel
			{
				Status = Status.Fail,
				Message = ex.Message
			};
		}
	}

	private ResponseModel UpdateInternalDataForPersonal(UserModel user, ILoading loading, string updateFolderPath, string table)
	{
		try
		{
			loading.ReportProgress(0, "Updating " + table + "...");
			bool parseViaFramework = false;
			if (updateFolderPath.StartsWith("\\\\"))
			{
				parseViaFramework = true;
			}
			using SQLiteConnection sQLiteConnection = new SQLiteConnection("Data Source=" + updateFolderPath + "\\Update\\Update.db;Version=3", parseViaFramework);
			sQLiteConnection.Open();
			if (!UpdateTableExists(sQLiteConnection, table))
			{
				// Nhóm dữ liệu này không được chọn khi tạo gói (bảng đã bị loại khỏi Update.db): bỏ qua.
				return new ResponseModel
				{
					Status = Status.Success
				};
			}
			IEnumerable<Info_PersonalEntity> data = sQLiteConnection.Query<Info_PersonalEntity>("select * from " + table, null, null, buffered: true, null, null);
			return _updateService.UpdateDataForPersonal(user, table, data);
		}
		catch (Exception ex)
		{
			return new ResponseModel
			{
				Status = Status.Fail,
				Message = ex.Message
			};
		}
	}

	private ResponseModel<ContentUpdateVersion> GetInternalUpdateInfo(string currentVersion, string updateFolderPath, DateTime? lastUpdated)
	{
		ResponseModel<ContentUpdateVersion> responseModel = new ResponseModel<ContentUpdateVersion>(Status.Fail);
		bool parseViaFramework = false;
		if (updateFolderPath.StartsWith("\\\\"))
		{
			parseViaFramework = true;
		}
		if (Directory.Exists(updateFolderPath))
		{
			if (Directory.Exists(updateFolderPath + "\\Update") && File.Exists(updateFolderPath + "\\share.db"))
			{
				if (File.Exists(updateFolderPath + "\\share.db"))
				{
					try
					{
						using SQLiteConnection sQLiteConnection = new SQLiteConnection("Data Source=" + updateFolderPath + "\\share.db;Version=3", parseViaFramework);
						sQLiteConnection.Open();
						sQLiteConnection.Execute("SELECT integrity_check FROM pragma_integrity_check()", null, null, null, null);
						sQLiteConnection.Close();
					}
					catch
					{
						responseModel.Message = "File:\r\n" + updateFolderPath + "\\share.db\r\nbị lỗi, không thể tiếp tục! (Cần tạo đồng bộ lại)";
						return responseModel;
					}
				}
				if (File.Exists(updateFolderPath + "\\Update\\Update.db"))
				{
					try
					{
						using SQLiteConnection sQLiteConnection2 = new SQLiteConnection("Data Source=" + updateFolderPath + "\\Update\\Update.db;Version=3", parseViaFramework);
						sQLiteConnection2.Open();
						sQLiteConnection2.Execute("SELECT integrity_check FROM pragma_integrity_check()", null, null, null, null);
						sQLiteConnection2.Close();
					}
					catch
					{
						responseModel.Message = "File:\r\n" + updateFolderPath + "\\Update\\Update.db\r\nbị lỗi, không thể tiếp tục! (Cần tạo đồng bộ lại)";
						return responseModel;
					}
				}
				Update_VersionEntity update_VersionEntity;
				using (SQLiteConnection sQLiteConnection3 = new SQLiteConnection("Data Source=" + updateFolderPath + "\\share.db;Version=3", parseViaFramework))
				{
					sQLiteConnection3.Open();
					if (!lastUpdated.HasValue)
					{
						update_VersionEntity = sQLiteConnection3.QueryFirstOrDefault<Update_VersionEntity>("\r\n                                    select * from Update_Versions \r\n                                    order by CreatedTime desc\r\n                                    limit 1\r\n                                ", null, null, null, null);
					}
					else
					{
						int p = 1000000000;
						if (currentVersion.IsNotNullAndWhiteSpace())
						{
							p = VersionHelper.ToLegacyNumber(currentVersion);
						}
						update_VersionEntity = sQLiteConnection3.QueryFirstOrDefault<Update_VersionEntity>("\r\n                                    select * from Update_Versions \r\n                                    where CreatedTime > @p0 OR VerNumber > @p1\r\n                                    order by CreatedTime desc\r\n                                    limit 1\r\n                                ", new
						{
							p0 = lastUpdated.Value,
							p1 = p
						}, null, null, null);
					}
				}
				if (update_VersionEntity != null && !string.IsNullOrEmpty(update_VersionEntity.Content))
				{
					responseModel.Data = JsonHelper.Deserialize<ContentUpdateVersion>(update_VersionEntity.Content);
					if (responseModel.Data != null)
					{
						responseModel.Status = Status.Success;
						responseModel.Data.Content.BranchCanEdit = responseModel.Data.Content.Branch;
						responseModel.Data.Content.GeneralCanEdit = responseModel.Data.Content.General;
						responseModel.Data.Content.PersonalCanEdit = responseModel.Data.Content.Personal;
						responseModel.Data.Content.ClipboardCanEdit = responseModel.Data.Content.Clipboard;
						responseModel.Data.Content.QRCodeCanEdit = responseModel.Data.Content.QRCode;
						responseModel.Data.Content.PhuongAnCanEdit = responseModel.Data.Content.PhuongAn;
						responseModel.Data.Content.FolderAndDocCanEdit = responseModel.Data.Content.FolderAndDoc;
						responseModel.Data.Content.ImExportCanEdit = responseModel.Data.Content.ImExport;
						if (File.Exists(_updateConfig.FileUpdateCustom))
						{
							CustomUpdateModel customUpdateModel = JsonHelper.Deserialize<CustomUpdateModel>(File.ReadAllText(_updateConfig.FileUpdateCustom));
							responseModel.Data.Content.Branch = responseModel.Data.Content.Branch && customUpdateModel.Branch;
							responseModel.Data.Content.General = responseModel.Data.Content.General && customUpdateModel.General;
							responseModel.Data.Content.Personal = responseModel.Data.Content.Personal && customUpdateModel.Personal;
							responseModel.Data.Content.Clipboard = responseModel.Data.Content.Clipboard && customUpdateModel.Clipboard;
							responseModel.Data.Content.QRCode = responseModel.Data.Content.QRCode && customUpdateModel.QRCode;
							responseModel.Data.Content.PhuongAn = responseModel.Data.Content.PhuongAn && customUpdateModel.PhuongAn;
							responseModel.Data.Content.FolderAndDoc = responseModel.Data.Content.FolderAndDoc && customUpdateModel.FolderAndDoc;
							responseModel.Data.Content.ImExport = responseModel.Data.Content.ImExport && customUpdateModel.ImExport;
						}
					}
				}
				else
				{
					responseModel.Status = Status.NotFound;
				}
			}
			else
			{
				responseModel.Status = Status.NotFound;
			}
		}
		else
		{
			responseModel.Message = UpdateRes.NotFoundUpdateFolder;
		}
		return responseModel;
	}

	public void ProcessPackage(IFormOwner owner, UserModel user, CustomUpdateModel model, string currentVersion, string updatePath, Action<ResponseModel<string>> complete)
	{
		ILoading loading = MauBieuIoc.Kernel.Get<ILoading>(new IParameter[0]).Init(owner);
		loading.DoWork += delegate(object loadingSender, DoWorkEventArgs eLoading)
		{
			ResponseModel<string> responseModel = new ResponseModel<string>();
			DirectoryInfo directoryInfo = new DirectoryInfo(updatePath);
			string path = _clientFolderPath + "\\Backup";
			if (!Directory.Exists(path))
			{
				directoryInfo.CreateSubdirectory("Backup");
			}
			DirectoryInfo directoryInfo2 = new DirectoryInfo(path);
			string text = null;
			int num = 1;
			// Duyệt đệ quy toàn bộ file trong thư mục cập nhật và giữ nguyên cấu trúc thư mục tương đối
			FileInfo[] files = directoryInfo.GetFiles("*", SearchOption.AllDirectories);
			foreach (FileInfo fileInfo in files)
			{
				string relativePath = fileInfo.FullName.Substring(directoryInfo.FullName.Length + 1);
				relativePath = relativePath.Replace('/', '\\');
				if (IsPackageMetadata(relativePath))
				{
					continue;
				}
				relativePath = ResolveClientRelativePath(relativePath);
				FileInfo fileInfo2 = new FileInfo(Path.Combine(_clientFolderPath, relativePath));
				if (fileInfo2.Exists)
				{
					// Sao lưu file cũ sang thư mục Backup, giữ nguyên cấu trúc thư mục
					text += string.Format("{0}|{1}|{2}|{3}\n", num, 0, fileInfo2.FullName, directoryInfo2.FullName + "\\" + relativePath);
					num++;
				}
				// Chép file từ gói cập nhật sang thư mục cài đặt, giữ nguyên cấu trúc
				text += $"{num}|{0}|{fileInfo.FullName}|{fileInfo2.FullName}\n";
				num++;
			}
			if (!string.IsNullOrEmpty(text))
			{
				text = text.Trim('\n');
				string text2 = _clientFolderPath + "\\update.maubieu";
				using (StreamWriter streamWriter = new StreamWriter(text2, append: false))
				{
					streamWriter.Write(text);
				}
				responseModel.Status = Status.Success;
				responseModel.Data = Uri.EscapeUriString(text2);
			}
			else
			{
				responseModel.Status = Status.Fail;
				responseModel.Message = "update.maubieu empty";
			}
			if (responseModel.Status == Status.Success)
			{
				if (File.Exists(_updateConfig.FileUpdateTime))
				{
					File.Delete(_updateConfig.FileUpdateTime);
				}
				if (File.Exists(_updateConfig.FileUpdateVersion))
				{
					File.Delete(_updateConfig.FileUpdateVersion);
				}
				if (File.Exists(_updateConfig.FileUpdateCustom))
				{
					File.Delete(_updateConfig.FileUpdateCustom);
				}
				if (model != null)
				{
					string contents = JsonHelper.Serialize(model);
					File.WriteAllText(_updateConfig.FileUpdateCustom, contents);
				}
			}
			eLoading.Result = responseModel;
		};
		loading.RunWorkerCompleted += delegate(object loadingSender, RunWorkerCompletedEventArgs eLoading)
		{
			complete?.Invoke(eLoading.Result as ResponseModel<string>);
		};
		loading.RunWorkerAsync();
	}

	private ResponseModel<string> ProcessPackage(UserModel user, string currentVersion, DirectoryInfo updateDir)
	{
		ResponseModel<string> responseModel = new ResponseModel<string>();
		DirectoryInfo directoryInfo = updateDir.CreateSubdirectory("Backup");
		string text = null;
		int num = 1;
		// Duyệt đệ quy toàn bộ file trong thư mục cập nhật và giữ nguyên cấu trúc thư mục tương đối
		FileInfo[] files = updateDir.GetFiles("*", SearchOption.AllDirectories);
		foreach (FileInfo fileInfo in files)
		{
			string relativePath = fileInfo.FullName.Substring(updateDir.FullName.Length + 1);
			relativePath = relativePath.Replace('/', '\\');
			// Bỏ qua file metadata của gói và thư mục Backup do chính hàm này tạo (khi bấm cập nhật lần 2)
			if (IsPackageMetadata(relativePath) || relativePath.StartsWith("Backup\\", StringComparison.OrdinalIgnoreCase))
			{
				continue;
			}
			relativePath = ResolveClientRelativePath(relativePath);
			FileInfo fileInfo2 = new FileInfo(Path.Combine(_clientFolderPath, relativePath));
			if (fileInfo2.Exists)
			{
				// Sao lưu file cũ sang thư mục Backup, giữ nguyên cấu trúc thư mục
				text += string.Format("{0}|{1}|{2}|{3}\n", num, 0, fileInfo2.FullName, directoryInfo.FullName + "\\" + relativePath);
				num++;
			}
			// Chép file từ gói cập nhật sang thư mục cài đặt, giữ nguyên cấu trúc
			text += $"{num}|{0}|{fileInfo.FullName}|{fileInfo2.FullName}\n";
			num++;
		}
		if (!string.IsNullOrEmpty(text))
		{
			text = text.Trim('\n');
			string text2 = updateDir.FullName + "\\update.maubieu";
			using (StreamWriter streamWriter = new StreamWriter(text2))
			{
				streamWriter.Write(text);
			}
			responseModel.Status = Status.Success;
			responseModel.Data = Uri.EscapeUriString(text2);
		}
		else
		{
			responseModel.Status = Status.Fail;
			responseModel.Message = "update.maubieu empty";
		}
		if (responseModel.Status == Status.Success && File.Exists(_updateConfig.FileUpdateVersion))
		{
			File.Delete(_updateConfig.FileUpdateVersion);
		}
		using StreamWriter streamWriter2 = new StreamWriter(_updateConfig.FileUpdateTime, append: false);
		streamWriter2.Write(DateTime.Now);
		return responseModel;
	}

	// Thư mục chứa DLL sau khi post-build ROBOCOPY (khớp <probing privatePath="ThuVien"/> trong app.config)
	private const string LibraryFolderName = "ThuVien";

	private static bool IsPackageMetadata(string relativePath)
	{
		return relativePath.Equals("info.maubieu", StringComparison.OrdinalIgnoreCase)
			|| relativePath.Equals("update.maubieu", StringComparison.OrdinalIgnoreCase)
			|| relativePath.Equals(UpdatePackageSignature.SignatureFileName, StringComparison.OrdinalIgnoreCase);
	}

	// File nằm ở gốc gói nhưng trên máy chỉ có trong ThuVien\ (gói theo cấu trúc cũ) => cập nhật vào ThuVien\,
	// tránh để lại bản cũ trong ThuVien\ và bản mới ở thư mục gốc.
	private string ResolveClientRelativePath(string relativePath)
	{
		if (relativePath.IndexOf('\\') < 0
			&& !File.Exists(Path.Combine(_clientFolderPath, relativePath))
			&& File.Exists(Path.Combine(Path.Combine(_clientFolderPath, LibraryFolderName), relativePath)))
		{
			return LibraryFolderName + "\\" + relativePath;
		}
		return relativePath;
	}

	private T Request<T>(string url, string client, string currentVersion)
	{
		T result = default(T);
		try
		{
			using WebClient webClient = new WebClient();
			webClient.Encoding = Encoding.UTF8;
			result = JsonHelper.Deserialize<T>(webClient.DownloadString(url + "?v=" + HttpUtility.UrlEncode(currentVersion) + "&c=" + HttpUtility.UrlEncode(client)));
			return result;
		}
		catch (Exception)
		{
		}
		return result;
	}
}
