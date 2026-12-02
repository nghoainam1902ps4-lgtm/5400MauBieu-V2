using System;
using System.ComponentModel;
using Ninject;
using Ninject.Parameters;
using Models.Helpers;
using Models.Interfaces.Core;
using Models.Interfaces.Main;
using Models.Interfaces.Profile;
using Models.Models.Core;
using Models.Models.Profile;

namespace BUS.HoSo;

public class ProfileBusiness : IProfileBusiness
{
	private IFormOwner _owner;

	private IMainService _mainService;

	private IProfileService _profileService;

	public ProfileBusiness(IProfileService profileService, IMainService mainService)
	{
		_mainService = mainService;
		_profileService = profileService;
	}

	public void Init(IFormOwner owner)
	{
		_owner = owner;
	}

	public void FolderRender(UserModel user, Guid folderTemplateId, Action<FolderRenderInfoModel> render)
	{
		FolderRenderInfoModel folderRenderInfoModel = new FolderRenderInfoModel
		{
			FormWidth = 965,
			IsShowGrid = true,
			GroupBoxWidth = 420,
			IsShowSaveButton = true,
			IsShowOnlyButtons = false,
			IsShowSearchButton = true,
			IsShowExportButton = true,
			IsShowNewDataButton = true
		};
		FolderInitInfoModel folderInitInfo = _profileService.GetFolderInitInfo(user, folderTemplateId);
		if (folderInitInfo.ButtonTotal <= 16)
		{
			folderRenderInfoModel.FormWidth = 758;
			folderRenderInfoModel.GroupBoxWidth = 215;
		}
		if (folderInitInfo.IsHideFolderAttributes && folderInitInfo.IsHidePersonalAttributes && folderInitInfo.IsHideBranchAttributes)
		{
			folderRenderInfoModel.IsShowOnlyButtons = true;
			folderRenderInfoModel.IsShowGrid = false;
			folderRenderInfoModel.IsShowNewDataButton = false;
			folderRenderInfoModel.IsShowSearchButton = false;
			folderRenderInfoModel.IsShowSaveButton = false;
			folderRenderInfoModel.IsShowExportButton = false;
		}
		render?.Invoke(folderRenderInfoModel);
	}

	public void ChangeFontSize(UserModel user, float fontSize)
	{
		ILoading loading = MauBieuIoc.Kernel.Get<ILoading>(new IParameter[0]).Init(_owner);
		loading.DoWork += delegate
		{
			_mainService.UpdateProfileFontSize(user, fontSize);
		};
		loading.RunWorkerAsync();
	}

	public void CopyClient(UserModel user, Guid clientId, Guid newClientId, Action<ResponseModel> complete)
	{
		ILoading loading = MauBieuIoc.Kernel.Get<ILoading>(new IParameter[0]).Init(_owner);
		loading.DoWork += delegate(object loadingSender, DoWorkEventArgs eLoading)
		{
			ResponseModel result = _profileService.CopyClient(user, clientId, newClientId);
			eLoading.Result = result;
		};
		loading.RunWorkerCompleted += delegate(object loadingSender, RunWorkerCompletedEventArgs eLoading)
		{
			complete?.Invoke(eLoading.Result as ResponseModel);
		};
		loading.RunWorkerAsync();
	}
}
