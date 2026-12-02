using System;
using System.Collections.Generic;
using Models.Enums;
using Models.Helpers;
using Models.Interfaces.User;
using Models.Models.Core;
using Models.Models.User;
using Models.ResourceFiles.User;

namespace MSel.User;

public class UserService : SecurityService, IUserService
{
	private IUserRepository _userRepository;

	public UserService(IUserRepository userRepository)
	{
		_userRepository = userRepository;
	}

	public ResponseModel AddUser(UserModel user, User_UserAddModel model)
	{
		ResponseModel responseModel = new ResponseModel();
		ValidationResult validationResult = ValidateHelper.Validate(model);
		if (validationResult.IsValid)
		{
			responseModel = _userRepository.AddUser(user, model);
		}
		else
		{
			responseModel.Status = Status.Fail;
			responseModel.Message = validationResult.ErrorMessage;
		}
		return responseModel;
	}

	public List<UserListItemModel> GetUsers(UserModel user)
	{
		return _userRepository.GetUesrs(user);
	}

	public bool HasAdmin()
	{
		throw new NotImplementedException();
	}

	public ResponseModel<byte[]> LoadAvatar(UserChatModel user)
	{
		return _userRepository.LoadAvatar(user);
	}

	public ResponseModel<byte[]> LoadThumnailAvatar(UserChatModel user)
	{
		return _userRepository.LoadThumnailAvatar(user);
	}

	public ResponseModel<byte[]> UpdateAvatar(UserChatModel user, byte[] dataImage, byte[] thumnailImage)
	{
		return _userRepository.UpdateAvatar(user, dataImage, thumnailImage);
	}

	public List<RoleModel> GetRoles(UserModel user)
	{
		return _userRepository.GetRoles(user);
	}

	public ResponseModel DeleteUser(UserModel user, Guid id)
	{
		return _userRepository.DeleteUser(user, id);
	}

	public ResponseModel DeleteRole(UserModel user, Guid id)
	{
		return _userRepository.DeleteRole(user, id);
	}

	public ResponseModel AddRole(UserModel user, User_RoleAddModel model)
	{
		return _userRepository.AddRole(user, model);
	}

	public User_RoleEditModel GetUpdateRole(UserModel user, Guid roleId)
	{
		return _userRepository.GetUpdateRole(user, roleId);
	}

	public ResponseModel UpdateRole(UserModel user, User_RoleEditModel model)
	{
		return _userRepository.UpdateRole(user, model);
	}

	public ResponseModel UpdateUser(UserModel user, User_UserEditModel model)
	{
		ResponseModel responseModel = new ResponseModel();
		ValidationResult validationResult = ValidateHelper.Validate(model);
		if (validationResult.IsValid)
		{
			responseModel = _userRepository.UpdateUser(user, model);
		}
		else
		{
			responseModel.Status = Status.Fail;
			responseModel.Message = validationResult.ErrorMessage;
		}
		return responseModel;
	}

	public User_UserEditModel GetUpdateUser(UserModel user, Guid userId)
	{
		return _userRepository.GetUpdateUser(user, userId);
	}

	public ResponseModel ChangePassword(UserModel user, User_ChangePassword model)
	{
		ResponseModel responseModel = new ResponseModel();
		ValidationResult validationResult = ValidateHelper.Validate(model);
		if (validationResult.IsValid)
		{
			responseModel = _userRepository.ChangePassword(user, model);
		}
		else
		{
			responseModel.Status = Status.Fail;
			responseModel.Message = validationResult.ErrorMessage;
		}
		return responseModel;
	}

	public ResponseModel ResetPassword(UserModel user, User_ResetPassword model)
	{
		ResponseModel responseModel = new ResponseModel();
		if (!_userRepository.ShowResetPassword(user))
		{
			responseModel.Status = Status.Fail;
			responseModel.Message = UserRes.ResetPasswordMustAdmin;
		}
		else
		{
			ValidationResult validationResult = ValidateHelper.Validate(model);
			if (validationResult.IsValid)
			{
				responseModel = _userRepository.ResetPassword(user, model);
			}
			else
			{
				responseModel.Status = Status.Fail;
				responseModel.Message = validationResult.ErrorMessage;
			}
		}
		return responseModel;
	}

	public List<PermissonTreeItemModel> GetManagePermissions(UserModel user)
	{
		return _userRepository.GetManagePermissions(user);
	}

	public List<User_UserInfoModel> GetRefUserInfo(UserModel user, Guid userId)
	{
		return _userRepository.GetRefUserInfo(user, userId);
	}

	public List<User_GeneralInfoModel> GetRefGeneralInfo(UserModel user, Guid userId)
	{
		return _userRepository.GetRefGeneralInfo(user, userId);
	}

	public bool ShowResetPassword(UserModel user)
	{
		return _userRepository.ShowResetPassword(user);
	}
}
