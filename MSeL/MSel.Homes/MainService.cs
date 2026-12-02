using System;
using System.Collections.Generic;
using Models.Enums;
using Models.Helpers;
using Models.Interfaces.Main;
using Models.Interfaces.Server;
using Models.Models.Core;
using Models.Models.Main;

namespace MSel.Homes;

public class MainService : IMainService
{
	private IFileStore _store;

	private IMainRepository _mainRepository;

	public MainService(IMainRepository mainRepository, IFileStore store)
	{
		_mainRepository = mainRepository;
		_store = store;
	}

	public void Welcome()
	{
	}

	public ResponseModel UpdateAppSetting(UserModel user, HanlderSettingModel model)
	{
		ResponseModel responseModel = new ResponseModel();
		ValidationResult validationResult = ValidateHelper.Validate(model);
		if (validationResult.IsValid)
		{
			responseModel = _mainRepository.UpdateAppSetting(user, model);
		}
		else
		{
			responseModel.Status = Status.Fail;
			responseModel.Message = validationResult.ErrorMessage;
		}
		return responseModel;
	}

	public ResponseModel UpdateAppName(UserModel user, string appName)
	{
		return _mainRepository.UpdateAppName(user, appName);
	}

	public ResponseModel<List<ObjectModel>> ExecureQuery(UserModel user, string query)
	{
		return _mainRepository.ExecureQuery(user, query);
	}

	public string GetApptitle(UserModel user)
	{
		string apptitle = _mainRepository.GetApptitle(user);
		if (!string.IsNullOrEmpty(apptitle))
		{
			return apptitle;
		}
		return "Apc Pro";
	}

	public HanlderSettingModel GetAppSetting(UserModel user)
	{
		return _mainRepository.GetAppSetting(user);
	}

	public string GetLinkUpdate(UserModel user)
	{
		return _mainRepository.GetLinkUpdate(user);
	}

	public bool? GetAutoUpdate(UserModel user)
	{
		return _mainRepository.GetAutoUpdate(user);
	}

	public LicenceInfoModel GetKey(UserModel user, string clientId)
	{
		return _mainRepository.GetKey(user, clientId);
	}

	public ResponseModel SetKey(string clientId, string keyData)
	{
		return _mainRepository.SetKey(clientId, keyData);
	}

	public string GetTimeUpdate(UserModel user)
	{
		return _mainRepository.GetTimeUpdate(user);
	}

	public float GetProfileFontSize(UserModel user)
	{
		float? num = _mainRepository.GetProfileFontSize(user);
		if (!num.HasValue)
		{
			num = 10f;
		}
		return num.Value;
	}

	public void UpdateProfileFontSize(UserModel user, float fontSize)
	{
		_mainRepository.UpdateProfileFontSize(user, fontSize);
	}

	public bool GetProfileIsAutoPrint(UserModel user)
	{
		return _mainRepository.GetProfileIsAutoPrint(user);
	}

	public void UpdateProfileIsAutoPrint(UserModel user, bool isAutoPrint)
	{
		_mainRepository.UpdateProfileIsAutoPrint(user, isAutoPrint);
	}

	public List<PrinterConfigModel> GetPrinterListConfig(UserModel user)
	{
		return _mainRepository.GetPrinterListConfig(user);
	}

	public void UpdatePrinterListConfig(UserModel user, List<PrinterConfigModel> models)
	{
		_mainRepository.UpdatePrinterListConfig(user, models);
	}

	public void SetupUpdate(UserModel user, string text, bool autoUpdate)
	{
		_mainRepository.SetupUpdate(user, text, autoUpdate);
	}

	public void UpdateLastAccess(UserModel user, string apcCode)
	{
		_mainRepository.UpdateLastAccess(user, apcCode);
	}

	public ResponseModel ManualUpdateLassAccess(UserModel user, string apcCode, DateTime time)
	{
		return _mainRepository.ManualUpdateLassAccess(user, apcCode, time);
	}

	public ResponseModel CheckLastAccess(UserModel user, string apcCode)
	{
		return _mainRepository.CheckLastAccess(user, apcCode);
	}

	public ResponseModel DeleteData(DeleteDataModel model)
	{
		if (model.DeleteFolder)
		{
			_store.DeleteAll();
		}
		return _mainRepository.DeleteData(model);
	}

	public void CheckTimeAccess(UserModel user)
	{
		throw new NotImplementedException();
	}

	public void UpdateShowType(UserModel user, int showType)
	{
		_mainRepository.UpdateShowType(user, showType);
	}

	public bool GetShowType(UserModel user)
	{
		return _mainRepository.GetShowType(user);
	}

	public bool GetCheckUpdateInternal(UserModel user)
	{
		return _mainRepository.GetCheckUpdateInternal(user);
	}

	public void Clean(UserModel user)
	{
		_mainRepository.Clean(user);
	}

	public void ShowAgreementForm(UserModel user, int value)
	{
		_mainRepository.ShowAgreementForm(user, value);
	}

	public bool GetShowAgreementForm(UserModel user)
	{
		return _mainRepository.GetShowAgreementForm(user);
	}

	public void UpdateCheckTimer(UserModel user, int timer)
	{
		_mainRepository.UpdateCheckTimer(user, timer);
	}

	public int GetCheckUpdateTimer(UserModel user)
	{
		return _mainRepository.GetCheckUpdateTimer(user);
	}

	public int GetTimeForClean(UserModel user)
	{
		return _mainRepository.GetTimeForClean(user);
	}

	public bool GetHideMenuSync(UserModel user)
	{
		return _mainRepository.GetHideMenuSync(user);
	}

	public bool GetReadTextSpecial(UserModel user)
	{
		return _mainRepository.GetReadTextSpecial(user);
	}

	public bool GetReadTextSpecial1(UserModel user)
	{
		return _mainRepository.GetReadTextSpecial1(user);
	}

	public bool GetIsSetupFileName(UserModel user)
	{
		return _mainRepository.GetIsSetupFileName(user);
	}

	public string GetSetupFileName(UserModel user)
	{
		return _mainRepository.GetSetupFileName(user);
	}

	public string GetChatConfig(UserModel user)
	{
		return _mainRepository.GetChatConfig(user);
	}

	public bool SetChatConfig(UserModel user, string jsonConfig)
	{
		return _mainRepository.SetChatConfig(user, jsonConfig);
	}

	public List<ClipboardConfigModel> GetClipboardConfig(UserModel user)
	{
		try
		{
			return _mainRepository.GetClipboardConfig(user);
		}
		catch
		{
			return new List<ClipboardConfigModel>();
		}
	}

	public List<QRCodeConfigModel> GetQRCodeConfig(UserModel user)
	{
		try
		{
			return _mainRepository.GetQRCodeConfig(user);
		}
		catch
		{
			return new List<QRCodeConfigModel>();
		}
	}

	public int GetSiteIdSelected(UserModel user)
	{
		return _mainRepository.GetSiteIdSelected(user);
	}

	public bool SetSiteIdSelected(UserModel user, int siteIdSelected)
	{
		return _mainRepository.SetSiteIdSelected(user, siteIdSelected);
	}

	public ResponseModel FixClientAttributes(UserModel user)
	{
		return _mainRepository.FixClientAttributes(user);
	}

	public ResponseModel FixClientAttributesSearch(UserModel user)
	{
		return _mainRepository.FixClientAttributesSearch(user);
	}

	public ResponseModel FixCreateByInfo(UserModel user)
	{
		return _mainRepository.FixCreateByInfo(user);
	}

	public ResponseModel<int> QueryUpdateAsset(UserModel user, QueryUpdateAssetOptionModel optionModel)
	{
		return _mainRepository.QueryUpdateAsset(user, optionModel);
	}

	public ResponseModel CheckDatahealth(UserModel user)
	{
		return _mainRepository.CheckDatahealth(user);
	}
}
