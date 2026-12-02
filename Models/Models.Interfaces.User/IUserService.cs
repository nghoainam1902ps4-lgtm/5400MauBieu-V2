using System;
using System.Collections.Generic;
using System.ServiceModel;
using Models.Models.Core;
using Models.Models.User;

namespace Models.Interfaces.User;

[ServiceContract]
public interface IUserService
{
	[OperationContract]
	bool HasAdmin();

	[OperationContract]
	ResponseModel AddUser(UserModel user, User_UserAddModel model);

	[OperationContract]
	List<UserListItemModel> GetUsers(UserModel user);

	[OperationContract]
	ResponseModel<byte[]> LoadAvatar(UserChatModel user);

	[OperationContract]
	ResponseModel<byte[]> LoadThumnailAvatar(UserChatModel user);

	[OperationContract]
	ResponseModel<byte[]> UpdateAvatar(UserChatModel user, byte[] dataImage, byte[] thumnailImage);

	[OperationContract]
	List<RoleModel> GetRoles(UserModel user);

	[OperationContract]
	ResponseModel DeleteUser(UserModel user, Guid id);

	[OperationContract]
	ResponseModel DeleteRole(UserModel user, Guid id);

	[OperationContract]
	ResponseModel AddRole(UserModel user, User_RoleAddModel model);

	[OperationContract]
	List<PermissonTreeItemModel> GetManagePermissions(UserModel user);

	[OperationContract]
	User_RoleEditModel GetUpdateRole(UserModel user, Guid roleId);

	[OperationContract]
	ResponseModel UpdateRole(UserModel user, User_RoleEditModel model);

	[OperationContract]
	ResponseModel UpdateUser(UserModel user, User_UserEditModel model);

	[OperationContract]
	List<User_UserInfoModel> GetRefUserInfo(UserModel user, Guid userId);

	[OperationContract]
	List<User_GeneralInfoModel> GetRefGeneralInfo(UserModel user, Guid userId);

	[OperationContract]
	User_UserEditModel GetUpdateUser(UserModel user, Guid userId);

	[OperationContract]
	ResponseModel ChangePassword(UserModel user, User_ChangePassword model);

	[OperationContract]
	ResponseModel ResetPassword(UserModel user, User_ResetPassword model);

	[OperationContract]
	bool ShowResetPassword(UserModel _user);
}
