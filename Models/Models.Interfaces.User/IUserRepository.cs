using System;
using System.Collections.Generic;
using Models.Models.Core;
using Models.Models.User;
using User.Domains.Models;

namespace Models.Interfaces.User;

public interface IUserRepository
{
	bool ValidateToken(int siteId, Guid userId, string token);

	ResponseModel<UserInfoModel> ValidateLogin(LoginModel model);

	void Logout(LogoutModel logoutModel);

	List<UserListItemModel> GetUesrs(UserModel user);

	ResponseModel<byte[]> LoadAvatar(UserChatModel user);

	ResponseModel<byte[]> LoadThumnailAvatar(UserChatModel user);

	ResponseModel<byte[]> UpdateAvatar(UserChatModel user, byte[] dataImage, byte[] thumnailImage);

	List<RoleModel> GetRoles(UserModel user);

	ResponseModel AddUser(UserModel user, User_UserAddModel model);

	ResponseModel DeleteUser(UserModel user, Guid id);

	ResponseModel DeleteRole(UserModel user, Guid id);

	ResponseModel AddRole(UserModel user, User_RoleAddModel model);

	User_RoleEditModel GetUpdateRole(UserModel user, Guid roleId);

	ResponseModel UpdateRole(UserModel user, User_RoleEditModel model);

	User_UserEditModel GetUpdateUser(UserModel user, Guid userId);

	ResponseModel UpdateUser(UserModel user, User_UserEditModel model);

	ResponseModel ChangePassword(UserModel user, User_ChangePassword model);

	List<PermissonTreeItemModel> GetManagePermissions(UserModel user);

	List<User_UserInfoModel> GetRefUserInfo(UserModel user, Guid userId);

	List<User_GeneralInfoModel> GetRefGeneralInfo(UserModel user, Guid userId);

	ResponseModel ResetPassword(UserModel user, User_ResetPassword model);

	bool ShowResetPassword(UserModel user);
}
