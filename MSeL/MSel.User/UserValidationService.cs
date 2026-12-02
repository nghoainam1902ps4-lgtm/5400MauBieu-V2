using System;
using Controls.Security;
using Models.Enums;
using Models.Interfaces.User;
using Models.Models.Core;
using User.Domains.Models;

namespace MSel.User;

public class UserValidationService : SecurityService, IUserValidation
{
	private IUserRepository _userRepository;

	public UserValidationService(IUserRepository userRepository)
	{
		_userRepository = userRepository;
	}

	public ResponseModel Validate(int siteId, Guid userId, string token)
	{
		ResponseModel responseModel = new ResponseModel
		{
			Status = Status.Fail
		};
		UserInfoModel userInfoModel = base.Cache.Get(userId.ToString());
		if (userInfoModel != null)
		{
			if (userInfoModel.Token == token && userInfoModel.SiteId == siteId)
			{
				responseModel.Status = Status.Success;
			}
			else
			{
				responseModel.Status = Status.Fail;
				responseModel.Message = "Quyền truy cập bị từ chối!";
			}
		}
		else
		{
			responseModel.Status = Status.Fail;
			responseModel.Message = "Quyền truy cập bị từ chối!";
		}
		return responseModel;
	}
}
