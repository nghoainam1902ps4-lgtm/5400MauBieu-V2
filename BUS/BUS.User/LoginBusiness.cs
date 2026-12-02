using System;
using System.Collections.Generic;
using System.ComponentModel;
using Ninject;
using Ninject.Parameters;
using Models.Helpers;
using Models.Interfaces.Core;
using Models.Interfaces.User;
using Models.Models.Core;
using Models.Models.User;
using Models.ResourceFiles.User;
using User.Domains.Models;

namespace BUS.User;

public class LoginBusiness : ILoginBusiness
{
	private IFormOwner _owner;

	private ILoginService _loginService;

	public LoginBusiness(ILoginService loginService)
	{
		_loginService = loginService;
	}

	public void Init(IFormOwner owner)
	{
		_owner = owner;
	}

	public List<AppModeItemList> GetAppModes(UserModel user)
	{
		return new List<AppModeItemList>
		{
			new AppModeItemList
			{
				Id = 1,
				Title = UserRes.AppMode_Offline
			},
			new AppModeItemList
			{
				Id = 2,
				Title = UserRes.AppMode_Online
			}
		};
	}

	public void Login(LoginModel loginModel, Action<LoginResponseModel> complete)
	{
		ILoading loading = MauBieuIoc.Kernel.Get<ILoading>(new IParameter[0]).Init(_owner);
		loading.DoWork += delegate(object loadingSender, DoWorkEventArgs eLoading)
		{
			LoginResponseModel result = _loginService.Login(loginModel.UserName, loginModel.Password);
			eLoading.Result = result;
		};
		loading.RunWorkerCompleted += delegate(object loadingSender, RunWorkerCompletedEventArgs eLoading)
		{
			LoginResponseModel obj = eLoading.Result as LoginResponseModel;
			complete?.Invoke(obj);
		};
		loading.RunWorkerAsync();
	}
}
