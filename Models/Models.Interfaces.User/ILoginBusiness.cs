using System;
using System.Collections.Generic;
using Models.Interfaces.Core;
using Models.Models.Core;
using Models.Models.User;
using User.Domains.Models;

namespace Models.Interfaces.User;

public interface ILoginBusiness
{
	void Init(IFormOwner owner);

	List<AppModeItemList> GetAppModes(UserModel user);

	void Login(LoginModel loginModel, Action<LoginResponseModel> complete);
}
