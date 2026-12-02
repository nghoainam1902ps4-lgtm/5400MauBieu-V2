using System;
using System.Collections.Generic;
using Models.Models.Core;
using Models.Models.Utility;

namespace Models.Interfaces.Utility;

public interface IUtilityMoneyBusiness
{
	ResponseModel NewRecord(UserModel user, ClientMoneyModel model);

	bool UpdateRecord(UserModel user, ClientMoneyModel model);

	bool DelRecord(UserModel user, Guid clientMoneyId);

	List<ClientMoneyModel> Search(UserModel user, bool searchAll);

	List<ClientMoneyModel> SearchKey(UserModel user, DateTime date, string keyword);

	bool CleanData(UserModel user, bool keep30days);
}
