using System;
using System.Collections.Generic;
using Models.Enums;
using Models.Helpers;
using Models.Interfaces.Template;
using Models.Models.Core;
using Models.Models.Template;

namespace MSel.Template;

public class TemplateModuleService : SecurityService, ITemplateModuleService
{
	private ITemplateModuleRepository _templateModuleRepository;

	public TemplateModuleService(ITemplateModuleRepository templateModuleRepository)
	{
		_templateModuleRepository = templateModuleRepository;
	}

	public List<ModuleListItemModel> GetModules(UserModel user)
	{
		return _templateModuleRepository.GetModules(user);
	}

	public ResponseModel<Guid> CreateModule(UserModel user, ModuleCreateModel model)
	{
		ResponseModel<Guid> responseModel = new ResponseModel<Guid>();
		ValidationResult validationResult = ValidateHelper.Validate(model);
		if (validationResult.IsValid)
		{
			responseModel = _templateModuleRepository.CreateModule(user, model);
		}
		else
		{
			responseModel.Status = Status.Fail;
			responseModel.Message = validationResult.ErrorMessage;
		}
		return responseModel;
	}

	public ModuleEditModel GetUpdateModule(UserModel user, Guid id)
	{
		return _templateModuleRepository.GetUpdateModule(user, id);
	}

	public List<string> GetCustomMenuIcons(UserModel user)
	{
		return _templateModuleRepository.GetCustomMenuIcons(user);
	}

	public ResponseModel UpdateModule(UserModel user, ModuleEditModel model)
	{
		ResponseModel responseModel = new ResponseModel();
		ValidationResult validationResult = ValidateHelper.Validate(model);
		if (validationResult.IsValid)
		{
			responseModel = _templateModuleRepository.UpdateModule(user, model);
		}
		else
		{
			responseModel.Status = Status.Fail;
			responseModel.Message = validationResult.ErrorMessage;
		}
		return responseModel;
	}

	public ResponseModel DeleteModule(UserModel user, IEnumerable<Guid> ids)
	{
		return _templateModuleRepository.DeleteModule(user, ids);
	}
}
