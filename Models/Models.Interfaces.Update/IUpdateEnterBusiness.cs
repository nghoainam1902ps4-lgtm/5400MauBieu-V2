using System;
using System.Collections.Generic;
using Models.Interfaces.Core;
using Models.Models.Core;
using Models.Models.Update;
using Models.Models.User;

namespace Models.Interfaces.Update;

public interface IUpdateEnterBusiness
{
	void Init(IFormOwner owner);

	void Connect(string url, LoginModel loginModel, Action<ResponseModel> complete, Action<IEnumerable<UpdateEnterItemModel>> success);

	void Update(UserModel user, int takeClients, Action<UpdateEnterItemModel, UpdateEnterItemModel, UpdateEnterItemModel> report, Action<string> reportDetails, Action<ResponseModel> complete);

	void DeleteAll(UserModel user, Action<ResponseModel> complete);

	void UpdateToEnter(UserModel user, List<Guid> groupIds, Action<ResponseModel> complete);
}
