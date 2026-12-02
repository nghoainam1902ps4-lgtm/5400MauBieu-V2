using System;
using System.Collections.Generic;
using Models.Enums;
using Models.Helpers;
using Models.Interfaces.Menu;
using Models.Models.Core;
using Models.Models.Menu;

namespace MSel.Menu;

public class MenuService : SecurityService, IMenuService
{
	private IMenuRepository _menuRepository;

	public MenuService(IMenuRepository menuRepository)
	{
		_menuRepository = menuRepository;
	}

	public List<MenuModel> GetMenus(UserModel user)
	{
		return _menuRepository.GetMenus(user);
	}

	public List<MenuListItemModel> GetManageMenus(UserModel user)
	{
		return _menuRepository.GetManageMenus(user);
	}

	public ResponseModel CreateMenu(UserModel user, MenuCreateModel model)
	{
		ResponseModel responseModel = new ResponseModel();
		ValidationResult validationResult = ValidateHelper.Validate(model);
		if (validationResult.IsValid)
		{
			responseModel = _menuRepository.CreateMenu(user, model);
		}
		else
		{
			responseModel.Status = Status.Fail;
			responseModel.Message = validationResult.ErrorMessage;
		}
		return responseModel;
	}

	public MenuEditModel GetUpdateMenu(UserModel user, Guid menuId)
	{
		throw new NotImplementedException();
	}

	public ResponseModel UpdateMenu(UserModel user, MenuEditModel model)
	{
		throw new NotImplementedException();
	}

	public ResponseModel DeleteMenu(UserModel user, Guid id)
	{
		throw new NotImplementedException();
	}

	public List<MenuTreeItemModel> GetMenuWithPermissions(UserModel user)
	{
		return _menuRepository.GetMenuWithPermissions(user);
	}
}
