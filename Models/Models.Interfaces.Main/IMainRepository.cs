using System;
using System.Collections.Generic;
using Models.Models.Core;
using Models.Models.Main;

namespace Models.Interfaces.Main;

public interface IMainRepository
{
	string GetApptitle(UserModel user);

	ResponseModel UpdateAppSetting(UserModel user, HanlderSettingModel model);

	ResponseModel UpdateAppName(UserModel user, string appName);

	ResponseModel<List<ObjectModel>> ExecureQuery(UserModel user, string query);

	HanlderSettingModel GetAppSetting(UserModel user);

	LicenceInfoModel GetKey(UserModel user, string clientId);

	ResponseModel SetKey(string clientId, string keyData);

	string GetLinkUpdate(UserModel user);

	string GetTimeUpdate(UserModel user);

	void SetupUpdate(UserModel user, string text, bool autoUpdate);

	bool? GetAutoUpdate(UserModel user);

	void UpdateLastAccess(UserModel user, string apcCode);

	ResponseModel ManualUpdateLassAccess(UserModel user, string apcCode, DateTime time);

	ResponseModel DeleteData(DeleteDataModel model);

	ResponseModel CheckLastAccess(UserModel user, string apcCode);

	float? GetProfileFontSize(UserModel user);

	void UpdateProfileFontSize(UserModel user, float fontSize);

	bool GetProfileIsAutoPrint(UserModel user);

	void UpdateProfileIsAutoPrint(UserModel user, bool isAutoPrint);

	List<PrinterConfigModel> GetPrinterListConfig(UserModel user);

	void UpdatePrinterListConfig(UserModel user, List<PrinterConfigModel> models);

	void UpdateShowType(UserModel user, int showType);

	bool GetShowType(UserModel user);

	bool GetCheckUpdateInternal(UserModel user);

	void Clean(UserModel user);

	void ShowAgreementForm(UserModel user, int value);

	bool GetShowAgreementForm(UserModel user);

	void UpdateCheckTimer(UserModel user, int timer);

	int GetCheckUpdateTimer(UserModel user);

	int GetTimeForClean(UserModel user);

	bool GetHideMenuSync(UserModel user);

	bool GetReadTextSpecial(UserModel user);

	bool GetReadTextSpecial1(UserModel user);

	bool GetIsSetupFileName(UserModel user);

	string GetSetupFileName(UserModel user);

	string GetChatConfig(UserModel user);

	bool SetChatConfig(UserModel user, string jsonConfig);

	List<ClipboardConfigModel> GetClipboardConfig(UserModel user);

	List<QRCodeConfigModel> GetQRCodeConfig(UserModel user);

	int GetSiteIdSelected(UserModel user);

	bool SetSiteIdSelected(UserModel user, int siteIdSelected);

	ResponseModel FixClientAttributes(UserModel user);

	ResponseModel FixClientAttributesSearch(UserModel user);

	ResponseModel FixCreateByInfo(UserModel user);

	ResponseModel<int> QueryUpdateAsset(UserModel user, QueryUpdateAssetOptionModel optionModel);

	ResponseModel CheckDatahealth(UserModel user);
}
