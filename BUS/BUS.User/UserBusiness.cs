using System;
using System.ComponentModel;
using Ninject;
using Ninject.Parameters;
using Models.Enums;
using Models.Helpers;
using Models.Interfaces.Core;
using Models.Interfaces.User;
using Models.Models.Core;
using Models.Models.User;

namespace BUS.User;

public class UserBusiness : IUserBusiness
{
	private UserModel _user;

	private IFormOwner _owner;

	private IUserService _userService;

	public UserBusiness(IUserService userService)
	{
		_userService = userService;
	}

	public void Init(UserModel user, IFormOwner owner)
	{
		_user = user;
		_owner = owner;
	}

	public void ShowResetPassword(Action<bool> checking)
	{
		ILoading loading = MauBieuIoc.Kernel.Get<ILoading>(new IParameter[0]).Init(_owner);
		loading.DoWork += delegate(object loadingSender, DoWorkEventArgs eLoading)
		{
			bool flag = _userService.ShowResetPassword(_user);
			eLoading.Result = flag;
		};
		loading.RunWorkerCompleted += delegate(object loadingSender, RunWorkerCompletedEventArgs eLoading)
		{
			bool obj = (bool)eLoading.Result;
			checking?.Invoke(obj);
		};
		loading.RunWorkerAsync();
	}

	public void ResetPassword(User_ResetPassword model, Action<ResponseModel> complete)
	{
		ILoading loading = MauBieuIoc.Kernel.Get<ILoading>(new IParameter[0]).Init(_owner);
		loading.DoWork += delegate(object loadingSender, DoWorkEventArgs eLoading)
		{
			ResponseModel responseModel = new ResponseModel();
			ValidationResult validationResult = ValidateHelper.Validate(model);
			if (validationResult.IsValid)
			{
				responseModel = _userService.ResetPassword(_user, model);
			}
			else
			{
				responseModel.Status = Status.Fail;
				responseModel.Message = validationResult.ErrorMessage;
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
}
