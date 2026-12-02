using System;
using Controls.Attributes;
using Models.Enums;
using Models.Helpers;
using Models.Interfaces.User;
using Models.Models.Core;
using Models.Models.User;
using User.Domains.Models;

namespace MSel.User;

public class LoginService : SecurityService, ILoginService
{
	private IUserRepository _userRepository;

	public LoginService(IUserRepository userRepository)
	{
		_userRepository = userRepository;
	}

	[FreeAccess]
	public LoginResponseModel Login(string userName, string password)
	{
		LoginResponseModel loginResponseModel = new LoginResponseModel();
		LoginModel model = new LoginModel
		{
			UserName = userName,
			Password = password
		};
		ValidationResult validationResult = ValidateHelper.Validate(model);
		if (validationResult.IsValid)
		{
			ResponseModel<UserInfoModel> responseModel = _userRepository.ValidateLogin(model);
			if (responseModel != null)
			{
				if (responseModel.Status == Status.Success)
				{
					loginResponseModel.User = responseModel.Data;
				}
				else
				{
					validationResult.Errors.Add(new ValidationError(responseModel.Message));
				}
			}
			else
			{
				validationResult.Errors.Add(new ValidationError("UserResponse null!"));
			}
		}
		if (validationResult.IsValid)
		{
			base.Cache.Set(loginResponseModel.User.Id.ToString(), loginResponseModel.User.Clone());
		}
		else
		{
			loginResponseModel.Status = 0;
			loginResponseModel.Message = validationResult.ErrorMessage;
		}
		return loginResponseModel;
	}

	public void Logout(int siteId, Guid userId, string token)
	{
		LogoutModel logoutModel = new LogoutModel
		{
			SiteId = siteId,
			Token = token,
			UserId = userId
		};
		_userRepository.Logout(logoutModel);
	}
}
