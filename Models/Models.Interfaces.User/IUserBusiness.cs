using System;
using Models.Interfaces.Core;
using Models.Models.Core;
using Models.Models.User;

namespace Models.Interfaces.User;

public interface IUserBusiness
{
	void Init(UserModel user, IFormOwner owner);

	void ShowResetPassword(Action<bool> checking);

	void ResetPassword(User_ResetPassword model, Action<ResponseModel> complete);
}
