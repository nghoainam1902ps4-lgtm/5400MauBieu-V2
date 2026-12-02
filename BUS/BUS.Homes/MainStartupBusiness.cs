using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;
using System.Security.Cryptography.Xml;
using System.Text;
using System.Text.RegularExpressions;
using System.Xml;
using System.Xml.Serialization;
using Controls.Interfaces;
using Ninject;
using Ninject.Parameters;
using Models.Enums;
using Models.Helpers;
using Models.Interfaces.Core;
using Models.Interfaces.FileManager;
using Models.Interfaces.Main;
using Models.Interfaces.Update;
using Models.Models.Core;
using Models.Models.Main;
using Models.ResourceFiles.Main;
using Models.ResourceFiles.Messages;

namespace BUS.Homes;

public class MainStartupBusiness : IMainStartupBusiness
{
	private IFormOwner _owner;

	private IMainService _mainService;

	private IUserSetting _userSetting;

	private IUpdateApcService _updateApcService;

	private IFileManagerBusiness _fileManagerBusiness;

	public Action<string> ShowMessage { get; set; }

	public MainStartupBusiness(IMainService mainService, IUpdateApcService updateApcService, IUserSetting userSetting, IFileManagerBusiness fileManagerBusiness)
	{
		_mainService = mainService;
		_userSetting = userSetting;
		_updateApcService = updateApcService;
		_fileManagerBusiness = fileManagerBusiness;
	}

	public void Init(IFormOwner owner)
	{
		_owner = owner;
	}

	public LicenceInfoModel GetKey(UserModel user)
	{
		return _mainService.GetKey(user, HardwareInfoHelper.GetId());
	}

	public void Check(UserModel user, byte[] pro_pub, Action<ResponseModel<ApcInfoModel>> action)
	{
		ILoading loading = MauBieuIoc.Kernel.Get<ILoading>(new IParameter[0]).Init(_owner);
		loading.DoWork += delegate(object loadingSender, DoWorkEventArgs eLoading)
		{
			ResponseModel<ApcInfoModel> responseModel = new ResponseModel<ApcInfoModel>
			{
				Status = Status.NotFound
			};
			LicenceInfoModel key = _mainService.GetKey(user, HardwareInfoHelper.GetId());
			if (key != null)
			{
				if (key.Key != null && _userSetting.Key != key.Key)
				{
					_userSetting.SaveKey(HardwareInfoHelper.GetId(), key.Key);
				}
				responseModel = Validate(pro_pub, key.Key);
			}
			else if (_userSetting.Key != null)
			{
				responseModel = Validate(pro_pub, _userSetting.Key);
				if (responseModel.IsSuccess && responseModel.Data.Days > 0)
				{
					_mainService.SetKey(HardwareInfoHelper.GetId(), _userSetting.Key);
				}
			}
			eLoading.Result = responseModel;
		};
		loading.RunWorkerCompleted += delegate(object loadingSender, RunWorkerCompletedEventArgs eLoading)
		{
			action?.Invoke(eLoading.Result as ResponseModel<ApcInfoModel>);
		};
		loading.RunWorkerAsync();
	}

	public void Active(UserModel user, byte[] pro_pub, string key, Action<ResponseModel<ApcInfoModel>> action)
	{
		ResponseModel<ApcInfoModel> responseModel = Validate(pro_pub, key);
		if (responseModel.Status == Status.Success)
		{
			_userSetting.SaveKey(HardwareInfoHelper.GetId(), key);
			ResponseModel responseModel2 = _mainService.SetKey(HardwareInfoHelper.GetId(), key);
			if (!responseModel2.IsSuccess)
			{
				responseModel.Status = responseModel2.Status;
				responseModel.Message = responseModel2.Message;
			}
		}
		action?.Invoke(responseModel);
	}

	public ResponseModel<T> ValidateTData<T>(byte[] pro_pub, string key)
	{
		ResponseModel<T> responseModel = new ResponseModel<T>
		{
			Status = Status.NotFound
		};
		if (!string.IsNullOrEmpty(key))
		{
			try
			{
				RSACryptoServiceProvider key2 = (RSACryptoServiceProvider)new X509Certificate2(pro_pub).PublicKey.Key;
				XmlDocument xmlDocument = new XmlDocument
				{
					PreserveWhitespace = true
				};
				string @string = Encoding.UTF8.GetString(Convert.FromBase64String(key));
				xmlDocument.LoadXml(@string);
				XmlNodeList elementsByTagName = xmlDocument.GetElementsByTagName("Signature");
				SignedXml signedXml = new SignedXml(xmlDocument);
				signedXml.LoadXml((XmlElement)elementsByTagName[0]);
				T val = default(T);
				if (signedXml.CheckSignature(key2))
				{
					xmlDocument.DocumentElement.RemoveChild(elementsByTagName[0]);
					string outerXml = xmlDocument.OuterXml;
					XmlSerializer xmlSerializer = new XmlSerializer(typeof(T));
					using StringReader textReader = new StringReader(outerXml);
					val = (T)xmlSerializer.Deserialize(textReader);
				}
				if (val != null)
				{
					responseModel.Status = Status.Success;
					responseModel.Data = val;
				}
				else
				{
					responseModel.Status = Status.Fail;
					responseModel.Message = MainRes.InvalidKey;
				}
			}
			catch
			{
				responseModel.Status = Status.Fail;
				responseModel.Message = MainRes.InvalidKey;
			}
		}
		else
		{
			responseModel.Status = Status.NotFound;
			responseModel.Message = string.Format(Res_ValidationMessage.MustNotEmpty, "KEY");
		}
		return responseModel;
	}

	private ResponseModel<ApcInfoModel> Validate(byte[] pro_pub, string key)
	{
		ResponseModel<ApcInfoModel> responseModel = new ResponseModel<ApcInfoModel>
		{
			Status = Status.NotFound,
			Data = new ApcInfoModel
			{
				ClientInfo = HardwareInfoHelper.GetId(),
				Days = 0
			}
		};
		if (!string.IsNullOrEmpty(key))
		{
			try
			{
				ResponseModel<ApcInfoModel> responseModel2 = ValidateTData<ApcInfoModel>(pro_pub, key);
				if (!responseModel2.IsSuccess)
				{
					responseModel.Status = responseModel2.Status;
					responseModel.Message = responseModel2.Message;
					return responseModel;
				}
				ApcInfoModel data = responseModel2.Data;
				if (data != null && !string.IsNullOrEmpty(data.ClientInfo) && data.ClientInfo.ToUpper() == HardwareInfoHelper.GetId())
				{
					if (data.Created.AddDays(data.Days) < DateTime.Now)
					{
						responseModel.Status = Status.Fail;
						responseModel.Message = MainRes.KeyExpired;
					}
					else if (data.Created > DateTime.Now)
					{
						responseModel.Status = Status.Fail;
						responseModel.Message = MainRes.InvalidKeyTime;
					}
					else
					{
						data.Days -= (DateTime.Now - data.Created).Days;
						data.Days = ((data.Days > 0) ? data.Days : 0);
						responseModel.Data = data;
						responseModel.Status = Status.Success;
					}
				}
				else
				{
					responseModel.Status = Status.Fail;
					responseModel.Message = MainRes.InvalidKey;
				}
			}
			catch
			{
				responseModel.Status = Status.Fail;
				responseModel.Message = MainRes.InvalidKey;
			}
		}
		else
		{
			responseModel.Status = Status.NotFound;
			responseModel.Message = string.Format(Res_ValidationMessage.MustNotEmpty, "KEY");
		}
		return responseModel;
	}

	public void UpdateLastAccess(UserModel user)
	{
		_mainService.UpdateLastAccess(user, HardwareInfoHelper.GetId());
	}

	public ResponseModel ManualUpdateLassAccess(UserModel user, DateTime time)
	{
		return _mainService.ManualUpdateLassAccess(user, HardwareInfoHelper.GetId(), time);
	}

	public ResponseModel CheckTime(UserModel user)
	{
		return _mainService.CheckLastAccess(user, HardwareInfoHelper.GetId());
	}

	public void DeleteData(DeleteDataModel model, Action complete)
	{
		ILoading loading = MauBieuIoc.Kernel.Get<ILoading>(new IParameter[0]).Init(_owner);
		loading.DoWork += delegate(object loadingSender, DoWorkEventArgs eLoading)
		{
			ResponseModel responseModel = new ResponseModel();
			responseModel = ((!model.DeleteAll) ? _mainService.DeleteData(model) : _updateApcService.DeleteAll(new UserModel()));
			eLoading.Result = responseModel;
		};
		loading.RunWorkerCompleted += delegate(object loadingSender, RunWorkerCompletedEventArgs eLoading)
		{
			if ((eLoading.Result as ResponseModel).Status != Status.Success)
			{
				ShowMessage?.Invoke(Res_Warning.SystemError);
			}
			else
			{
				ShowMessage?.Invoke(Res_Messages.UpdateSuccess);
				complete?.Invoke();
			}
		};
		loading.RunWorkerAsync();
	}

	public void UpdateShowType(UserModel user, bool isShowTab)
	{
		ILoading loading = MauBieuIoc.Kernel.Get<ILoading>(new IParameter[0]).Init(_owner);
		loading.DoWork += delegate
		{
			_mainService.UpdateShowType(user, isShowTab ? 1 : 0);
		};
		loading.RunWorkerCompleted += delegate
		{
		};
		loading.RunWorkerAsync();
	}

	public void UpdateAppSetting(UserModel user, SettingModel model, Action<ResponseModel> complete)
	{
		ILoading loading = MauBieuIoc.Kernel.Get<ILoading>(new IParameter[0]).Init(_owner);
		loading.DoWork += delegate(object loadingSender, DoWorkEventArgs eLoading)
		{
			HanlderSettingModel model2 = new HanlderSettingModel
			{
				BranchName = model.BranchName,
				UpdateTime = model.UpdateTime,
				CheckUpdateInternal = (model.AllowUpdate ? "1" : "0"),
				HideMenuSync = model.HideMenuSync,
				ReadTextSpecial = model.ReadTextSpecial,
				ReadTextSpecial1 = model.ReadTextSpecial1,
				IsSetupFileName = model.IsSetupFileName,
				SetupFileName = model.SetupFileName
			};
			ResponseModel result = _mainService.UpdateAppSetting(user, model2);
			eLoading.Result = result;
		};
		loading.RunWorkerCompleted += delegate(object loadingSender, RunWorkerCompletedEventArgs eLoading)
		{
			ResponseModel obj = eLoading.Result as ResponseModel;
			complete?.Invoke(obj);
		};
		loading.RunWorkerAsync();
	}

	public ResponseModel UpdateAppName(UserModel user, string appName)
	{
		return _mainService.UpdateAppName(user, appName);
	}

	public ResponseModel<List<ObjectModel>> ExecureQuery(UserModel user, string query)
	{
		return _mainService.ExecureQuery(user, query);
	}

	public void GetAppSetting(UserModel user, Action<SettingModel> complete)
	{
		ILoading loading = MauBieuIoc.Kernel.Get<ILoading>(new IParameter[0]).Init(_owner);
		loading.DoWork += delegate(object loadingSender, DoWorkEventArgs eLoading)
		{
			HanlderSettingModel appSetting = _mainService.GetAppSetting(user);
			SettingModel settingModel = new SettingModel
			{
				BranchName = appSetting.BranchName,
				UpdateTime = appSetting.CheckUpdateTimer.ToString(),
				HideMenuSync = appSetting.HideMenuSync,
				ReadTextSpecial = appSetting.ReadTextSpecial,
				ReadTextSpecial1 = appSetting.ReadTextSpecial1,
				IsSetupFileName = appSetting.IsSetupFileName,
				SetupFileName = appSetting.SetupFileName
			};
			if (!string.IsNullOrEmpty(appSetting.CheckUpdateInternal))
			{
				if (appSetting.CheckUpdateInternal == "1")
				{
					settingModel.AllowUpdate = true;
				}
				else
				{
					settingModel.AllowUpdate = false;
				}
			}
			eLoading.Result = settingModel;
		};
		loading.RunWorkerCompleted += delegate(object loadingSender, RunWorkerCompletedEventArgs eLoading)
		{
			SettingModel obj = eLoading.Result as SettingModel;
			complete?.Invoke(obj);
		};
		loading.RunWorkerAsync();
	}

	public ResponseModel CheckDatahealth(UserModel user)
	{
		return _mainService.CheckDatahealth(user);
	}

	public Dictionary<string, DateTime> GetDataNameList(UserModel user)
	{
        string path = PathHelper.MapPath("Data\\BackUp");
        if (!Directory.Exists(path))
		{
			Directory.CreateDirectory(path);
		}
		List<string> list = (from q in (from q in (from q in Directory.GetFiles(path).ToList()
					where Regex.IsMatch(q, "DuLieu_[\\d]{14}.db$")
					select q).ToList()
				select Path.GetFileName(q)).ToList()
			orderby q descending
			select q).ToList();
		Dictionary<string, DateTime> dictionary = new Dictionary<string, DateTime>();
		foreach (string item in list)
		{
			DateTime value = DateTime.ParseExact(item.Replace("DuLieu_", "").Replace(".db", ""), "yyyyMMddHHmmss", CultureInfo.InvariantCulture);
			dictionary[item] = value;
		}
		return dictionary;
	}

	private static System.Data.SQLite.SQLiteConnection OpenSqlite(string path, string extra = "")
	{
		// parseViaFramework cho đường dẫn mạng \\server\share (giống phần còn lại của code).
		System.Data.SQLite.SQLiteConnection sQLiteConnection = new System.Data.SQLite.SQLiteConnection("Data Source=" + path + ";Version=3;Pooling=False" + extra, path.StartsWith("\\\\"));
		sQLiteConnection.Open();
		return sQLiteConnection;
	}

	/// <summary>Chép nhất quán một file SQLite (kể cả khi đang mở) vào ĐÍCH ĐANG TỒN TẠI bằng backup API.</summary>
	private static void SqliteCopyInto(string sourcePath, string destPath)
	{
		using System.Data.SQLite.SQLiteConnection sQLiteConnection = OpenSqlite(sourcePath);
		using System.Data.SQLite.SQLiteConnection sQLiteConnection2 = OpenSqlite(destPath);
		sQLiteConnection.BackupDatabase(sQLiteConnection2, "main", "main", -1, null, 0);
	}

	/// <summary>
	/// Sao lưu ra file MỚI: ghi vào file .tmp, kiểm tra hợp lệ rồi mới đổi tên. Nếu lỗi giữa chừng
	/// thì không để lại file DuLieu_xxx.db rỗng/dở (file đó sẽ bị liệt kê là bản dự phòng hợp lệ).
	/// </summary>
	private static void SqliteBackup(string sourcePath, string destPath)
	{
		string text = destPath + ".tmp";
		try
		{
			if (File.Exists(text))
			{
				File.Delete(text);
			}
			SqliteCopyInto(sourcePath, text);
			if (!IsSqliteHealthy(text))
			{
				throw new InvalidDataException("Bản sao lưu dữ liệu không hợp lệ: " + Path.GetFileName(destPath));
			}
			if (File.Exists(destPath))
			{
				File.Delete(destPath);
			}
			File.Move(text, destPath);
		}
		catch
		{
			try
			{
				if (File.Exists(text))
				{
					File.Delete(text);
				}
			}
			catch
			{
			}
			throw;
		}
	}

	private static bool IsSqliteHealthy(string path)
	{
		try
		{
			if (!File.Exists(path) || new FileInfo(path).Length == 0)
			{
				return false;
			}
			using System.Data.SQLite.SQLiteConnection sQLiteConnection = OpenSqlite(path, ";Read Only=True");
			using System.Data.SQLite.SQLiteCommand sQLiteCommand = sQLiteConnection.CreateCommand();
			sQLiteCommand.CommandText = "PRAGMA integrity_check";
			if (!string.Equals(sQLiteCommand.ExecuteScalar() as string, "ok", StringComparison.OrdinalIgnoreCase))
			{
				return false;
			}
			// DB rỗng cũng trả "ok": yêu cầu có các bảng chính của ứng dụng.
			sQLiteCommand.CommandText = "select count(*) from sqlite_master where type='table' and name in ('Client_ClientInfo','Users_Users')";
			return Convert.ToInt32(sQLiteCommand.ExecuteScalar()) == 2;
		}
		catch
		{
			return false;
		}
	}

	public ResponseModel RestoreDatabase(UserModel user, string tempName)
	{
		ResponseModel responseModel = new ResponseModel();
		try
		{
			string destFileName = PathHelper.MapPath("Data\\DuLieu.db");
			string text = PathHelper.MapPath("Data\\BackUp");
			if (!Directory.Exists(text))
			{
				Directory.CreateDirectory(text);
			}
			string fileName = Path.GetFileName(tempName ?? string.Empty);
			if (!Regex.IsMatch(fileName, "^DuLieu_[\\d]{14}\\.db$"))
			{
				responseModel.Status = Status.NotFound;
				responseModel.Message = "Không tìm thấy dữ liệu dự phòng";
				return responseModel;
			}
			FileInfo fileInfo = new FileInfo(Path.Combine(text, fileName));
			if (fileInfo.Exists)
			{
				// Kiểm tra bản dự phòng trước khi ghi đè dữ liệu đang dùng.
				if (!IsSqliteHealthy(fileInfo.FullName))
				{
					responseModel.Status = Status.Fail;
					responseModel.Message = "Bản dữ liệu dự phòng đã bị hỏng, không thể phục hồi!";
					return responseModel;
				}
				// Giữ lại bản hiện tại (nếu còn đọc được) để có thể quay lại.
				if (File.Exists(destFileName))
				{
					try
					{
						SqliteBackup(destFileName, Path.Combine(text, $"DuLieu_{DateTime.Now:yyyyMMddHHmmss}.db"));
					}
					catch (Exception ex2)
					{
						ApcLog.Logger.Error(ex2);
					}
				}
				System.Data.SQLite.SQLiteConnection.ClearAllPools();
				SqliteCopyInto(fileInfo.FullName, destFileName);
				responseModel.Status = Status.Success;
				return responseModel;
			}
			responseModel.Status = Status.NotFound;
			responseModel.Message = "Không tìm thấy dữ liệu dự phòng";
			return responseModel;
		}
		catch (Exception ex)
		{
			responseModel.Status = Status.Fail;
			responseModel.Message = "Đã xảy ra lỗi:\r\n" + ex.Message;
			return responseModel;
		}
	}

	public void BackupDataTemp(UserModel user, Action<ResponseModel> complete)
	{
		ILoading loading = MauBieuIoc.Kernel.Get<ILoading>(new IParameter[0]).Init(_owner);
		loading.DoWork += delegate(object loadingSender, DoWorkEventArgs eLoading)
		{
			ResponseModel responseModel = new ResponseModel();
			string fileName = PathHelper.MapPath("Data\\DuLieu.db");
			string text = PathHelper.MapPath("Data\\BackUp");
			if (!Directory.Exists(text))
			{
				Directory.CreateDirectory(text);
			}
			if (Directory.Exists(text))
			{
				FileInfo fileInfo = new FileInfo(fileName);
				if (CheckDatahealth(user).Status == Status.Fail)
				{
					responseModel.Status = Status.Fail;
					responseModel.Message = "File dữ liệu đã bị hỏng!";
					eLoading.Result = responseModel;
					return;
				}
				if (fileInfo.Exists)
				{
					string destFileName = string.Format("{0}\\DuLieu_{1}.db", text, DateTime.Now.ToString("yyyyMMddHHmmss"));
					// Dùng SQLite backup API: File.Copy trên DB đang mở có thể cho bản sao không nhất quán.
					SqliteBackup(fileInfo.FullName, destFileName);
				}
				List<string> list = (from q in (from q in (from q in Directory.GetFiles(text).ToList()
							where Regex.IsMatch(q, "DuLieu_[\\d]{14}.db$")
							select q).ToList()
						select Path.GetFileName(q)).ToList()
					orderby q descending
					select q).ToList();
				if (list.Count > 10)
				{
					foreach (string item in list.Skip(10).ToList())
					{
						File.Delete(text + "\\" + item);
					}
				}
				responseModel.Status = Status.Success;
			}
			eLoading.Result = responseModel;
		};
		loading.RunWorkerCompleted += delegate(object loadingSender, RunWorkerCompletedEventArgs eLoading)
		{
			ResponseModel obj = eLoading.Result as ResponseModel;
			complete?.Invoke(obj);
		};
		loading.RunWorkerAsync();
	}

	public void BackupAndClean(UserModel user, string backupPath, Action<ResponseModel> complete, bool backup = true, bool clean = true)
	{
		ILoading loading = MauBieuIoc.Kernel.Get<ILoading>(new IParameter[0]).Init(_owner);
		loading.DoWork += delegate(object loadingSender, DoWorkEventArgs eLoading)
		{
			ResponseModel responseModel = new ResponseModel();
			string fileName = PathHelper.MapPath("Data\\DuLieu.db");
			if (Directory.Exists(backupPath))
			{
				FileInfo fileInfo = new FileInfo(fileName);
				if (fileInfo.Exists && backup)
				{
					string destFileName = $"{backupPath}\\DuLieu-{DateTime.Now.ToFileTime()}-{DateTime.Now.Day}-{DateTime.Now.Month}-{DateTime.Now.Year}.db";
					SqliteBackup(fileInfo.FullName, destFileName);
				}
				if (clean)
				{
					string path = PathHelper.MapPath("MauHoSo");
					if (Directory.Exists(path))
					{
						List<string> fileIdInUse = _fileManagerBusiness.GetFileIdInUse(user);
						if (fileIdInUse.Count > 0)
						{
							FileInfo[] files = new DirectoryInfo(path).GetFiles();
							foreach (FileInfo fileInfo2 in files)
							{
								if (!fileIdInUse.Contains(fileInfo2.Name))
								{
									File.Delete(fileInfo2.FullName);
								}
							}
						}
					}
					_mainService.Clean(user);
				}
				responseModel.Status = Status.Success;
			}
			eLoading.Result = responseModel;
		};
		loading.RunWorkerCompleted += delegate(object loadingSender, RunWorkerCompletedEventArgs eLoading)
		{
			ResponseModel obj = eLoading.Result as ResponseModel;
			complete?.Invoke(obj);
		};
		loading.RunWorkerAsync();
	}

	public bool FixClientAttributes(UserModel user)
	{
		return _mainService.FixClientAttributes(user).IsSuccess;
	}

	public bool FixClientAttributesSearch(UserModel user)
	{
		return _mainService.FixClientAttributesSearch(user).IsSuccess;
	}
}
