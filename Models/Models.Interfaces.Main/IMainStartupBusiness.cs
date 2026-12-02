using System;
using System.Collections.Generic;
using Models.Interfaces.Core;
using Models.Models.Core;
using Models.Models.Main;

namespace Models.Interfaces.Main;

public interface IMainStartupBusiness
{
	Action<string> ShowMessage { get; set; }

	void Init(IFormOwner owner);

	void Check(UserModel user, byte[] pro_pub, Action<ResponseModel<ApcInfoModel>> action);

	void Active(UserModel user, byte[] pro_pub, string key, Action<ResponseModel<ApcInfoModel>> action);

	LicenceInfoModel GetKey(UserModel user);

	void UpdateLastAccess(UserModel user);

	ResponseModel ManualUpdateLassAccess(UserModel user, DateTime time);

	ResponseModel<T> ValidateTData<T>(byte[] pro_pub, string key);

	ResponseModel CheckTime(UserModel user);

	void DeleteData(DeleteDataModel model, Action complete);

	void UpdateShowType(UserModel user, bool isShowTab);

	void UpdateAppSetting(UserModel user, SettingModel model, Action<ResponseModel> complete);

	ResponseModel UpdateAppName(UserModel user, string appName);

	ResponseModel<List<ObjectModel>> ExecureQuery(UserModel user, string query);

	void GetAppSetting(UserModel user, Action<SettingModel> complete);

	void BackupAndClean(UserModel user, string backupPath, Action<ResponseModel> complete, bool backup = true, bool clean = true);

	void BackupDataTemp(UserModel user, Action<ResponseModel> complete);

	ResponseModel CheckDatahealth(UserModel user);

	Dictionary<string, DateTime> GetDataNameList(UserModel user);

	ResponseModel RestoreDatabase(UserModel user, string tempName);

	bool FixClientAttributes(UserModel user);

	bool FixClientAttributesSearch(UserModel user);
}
