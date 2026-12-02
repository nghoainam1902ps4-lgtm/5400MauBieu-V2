using System;
using System.Collections.Generic;
using Models.Enums;
using Models.Interfaces.Utility;
using Models.Models.Core;
using Models.Models.Utility;

namespace BUS.Tienich;

public class UtilityMoneyBusiness : IUtilityMoneyBusiness
{
	private IUtilityService _service;

	public UtilityMoneyBusiness(IUtilityService utilityService)
	{
		_service = utilityService;
	}

	public bool DelRecord(UserModel user, Guid clientMoneyId)
	{
		return _service.DeleteClientMoney(user, clientMoneyId).Status == Status.Success;
	}

	public ResponseModel NewRecord(UserModel user, ClientMoneyModel model)
	{
		return _service.CreateClientMoney(user, model);
	}

	public bool UpdateRecord(UserModel user, ClientMoneyModel model)
	{
		return _service.UpdateClientMoney(user, model).Status == Status.Success;
	}

	public List<ClientMoneyModel> Search(UserModel user, bool searchAll)
	{
		return _service.SearchClientMoney(user, searchAll);
	}

	public bool CleanData(UserModel user, bool keep30days)
	{
		return _service.ClearData(user, keep30days).Status == Status.Success;
	}

	public List<ClientMoneyModel> SearchKey(UserModel user, DateTime date, string keyword)
	{
		return _service.SearchClientMoneyKey(user, date, keyword);
	}
}
