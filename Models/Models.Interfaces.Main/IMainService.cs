using System;
using System.Collections.Generic;
using System.ServiceModel;
using Models.Models.Core;
using Models.Models.Main;

namespace Models.Interfaces.Main;

[ServiceContract]
public interface IMainService
{
	[OperationContract]
	void Welcome();

	[OperationContract]
	ResponseModel UpdateAppSetting(UserModel user, HanlderSettingModel model);

	[OperationContract]
	ResponseModel UpdateAppName(UserModel user, string appName);

	[OperationContract]
	ResponseModel<List<ObjectModel>> ExecureQuery(UserModel user, string query);

	[OperationContract]
	string GetApptitle(UserModel user);

	[OperationContract]
	HanlderSettingModel GetAppSetting(UserModel user);

	[OperationContract]
	LicenceInfoModel GetKey(UserModel user, string clientId);

	[OperationContract]
	ResponseModel SetKey(string clientId, string keyData);

	[OperationContract]
	string GetLinkUpdate(UserModel user);

	[OperationContract]
	string GetTimeUpdate(UserModel user);

	[OperationContract]
	void SetupUpdate(UserModel user, string text, bool autoUpdate);

	[OperationContract]
	bool? GetAutoUpdate(UserModel user);

	[OperationContract]
	float GetProfileFontSize(UserModel user);

	[OperationContract]
	bool GetProfileIsAutoPrint(UserModel user);

	[OperationContract]
	ResponseModel CheckLastAccess(UserModel user, string apcCode);

	[OperationContract]
	void UpdateLastAccess(UserModel user, string apcCode);

	[OperationContract]
	ResponseModel ManualUpdateLassAccess(UserModel user, string apcCode, DateTime time);

	[OperationContract]
	ResponseModel DeleteData(DeleteDataModel model);

	[OperationContract]
	void UpdateProfileFontSize(UserModel user, float fontSize);

	[OperationContract]
	void UpdateProfileIsAutoPrint(UserModel user, bool isAutoPrint);

	[OperationContract]
	List<PrinterConfigModel> GetPrinterListConfig(UserModel user);

	[OperationContract]
	void UpdatePrinterListConfig(UserModel user, List<PrinterConfigModel> models);

	[OperationContract]
	void UpdateShowType(UserModel user, int showType);

	[OperationContract]
	void ShowAgreementForm(UserModel user, int value);

	[OperationContract]
	bool GetShowAgreementForm(UserModel user);

	[OperationContract]
	bool GetShowType(UserModel user);

	[OperationContract]
	bool GetCheckUpdateInternal(UserModel user);

	[OperationContract]
	void Clean(UserModel user);

	[OperationContract]
	void UpdateCheckTimer(UserModel user, int timer);

	[OperationContract]
	int GetCheckUpdateTimer(UserModel user);

	[OperationContract]
	int GetTimeForClean(UserModel user);

	[OperationContract]
	bool GetHideMenuSync(UserModel user);

	[OperationContract]
	bool GetReadTextSpecial(UserModel user);

	[OperationContract]
	bool GetReadTextSpecial1(UserModel user);

	[OperationContract]
	bool GetIsSetupFileName(UserModel user);

	[OperationContract]
	string GetSetupFileName(UserModel user);

	[OperationContract]
	string GetChatConfig(UserModel user);

	[OperationContract]
	bool SetChatConfig(UserModel user, string jsonConfig);

	[OperationContract]
	List<ClipboardConfigModel> GetClipboardConfig(UserModel user);

	[OperationContract]
	List<QRCodeConfigModel> GetQRCodeConfig(UserModel user);

	[OperationContract]
	int GetSiteIdSelected(UserModel user);

	[OperationContract]
	bool SetSiteIdSelected(UserModel user, int siteIdSelected);

	[OperationContract]
	ResponseModel FixClientAttributes(UserModel user);

	[OperationContract]
	ResponseModel FixClientAttributesSearch(UserModel user);

	[OperationContract]
	ResponseModel FixCreateByInfo(UserModel user);

	[OperationContract]
	ResponseModel<int> QueryUpdateAsset(UserModel user, QueryUpdateAssetOptionModel optionModel);

	[OperationContract]
	ResponseModel CheckDatahealth(UserModel user);
}
