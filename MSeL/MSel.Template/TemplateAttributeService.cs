using System;
using System.Collections.Generic;
using System.Linq;
using Models.Enums;
using Models.Helpers;
using Models.Interfaces.Template;
using Models.Models.Core;
using Models.Models.Template;
using Models.Models.Template.ExportModels;
using Models.ResourceFiles.Messages;

namespace MSel.Template;

public class TemplateAttributeService : SecurityService, ITemplateAttributeService
{
	private ITemplateAttributeRepository _templateAttributeRepository;

	public TemplateAttributeService(ITemplateAttributeRepository templateAttributeRepository)
	{
		_templateAttributeRepository = templateAttributeRepository;
	}

	public List<AttributeListItemModel> GetAttributes(UserModel user, Guid folderId)
	{
		return _templateAttributeRepository.GetAttributes(user, folderId);
	}

	public List<AttributeByNameModel> GetAttributesByName(UserModel user, string attributeName)
	{
		return _templateAttributeRepository.GetAttributesByName(user, attributeName);
	}

	public ResponseModel CreateAttribute(UserModel user, AttributeCreateModel model)
	{
		ResponseModel responseModel = new ResponseModel();
		ValidationResult validationResult = ValidateHelper.Validate(model);
		if (validationResult.IsValid)
		{
			responseModel = _templateAttributeRepository.CreateAttribute(user, model);
		}
		else
		{
			responseModel.Status = Status.Fail;
			responseModel.Message = validationResult.ErrorMessage;
		}
		return responseModel;
	}

	public AttributeEditModel GetUpdateAttribute(UserModel user, Guid id)
	{
		return _templateAttributeRepository.GetUpdateAttribute(user, id);
	}

	public ResponseModel UpdateAttribute(UserModel user, AttributeEditModel model)
	{
		ResponseModel responseModel = new ResponseModel();
		ValidationResult validationResult = ValidateHelper.Validate(model);
		if (validationResult.IsValid)
		{
			responseModel = _templateAttributeRepository.UpdateAttribute(user, model);
		}
		else
		{
			responseModel.Status = Status.Fail;
			responseModel.Message = validationResult.ErrorMessage;
		}
		return responseModel;
	}

	public ResponseModel DeleteAttributes(UserModel user, IEnumerable<Guid> ids)
	{
		ResponseModel responseModel = new ResponseModel();
		if (ids == null || ids.Count() == 0)
		{
			responseModel.Status = Status.NotFound;
			responseModel.Message = Res_Messages.NoDataSelected;
		}
		else
		{
			responseModel = _templateAttributeRepository.DeleteAttributes(user, ids);
		}
		return responseModel;
	}

	public ResponseModel CopyAttributeToFolder(UserModel user, Guid forFolderId, List<Guid> attributeIds, int nextPosition)
	{
		ResponseModel responseModel = new ResponseModel();
		if (forFolderId != Guid.Empty && attributeIds != null && attributeIds.Count > 0)
		{
			responseModel = _templateAttributeRepository.CopyAttributeToFolder(user, forFolderId, attributeIds, nextPosition);
		}
		else
		{
			responseModel.Status = Status.Fail;
			responseModel.Message = Res_Messages.NoDataSelected;
		}
		return responseModel;
	}

	public ResponseModel UpdateAttributeColor(UserModel user, FontAndColorUpdateModel model)
	{
		return _templateAttributeRepository.UpdateAttributeColor(user, model);
	}

	public List<AllColumnsExportViewModel> GetAllColumns(UserModel user)
	{
		return _templateAttributeRepository.GetAllColumns(user);
	}

	public ResponseModel SaveCreatedGroup(UserModel user, ExportExcelTemplateModel model)
	{
		return _templateAttributeRepository.SaveCreatedGroup(user, model);
	}

	public List<ExportCreatedGroupModel> GetCreatedGroup(UserModel user)
	{
		return _templateAttributeRepository.GetCreatedGroup(user);
	}

	public ExportUpdateGroupBindModel GetUpdateGroup(UserModel user, Guid Id)
	{
		return _templateAttributeRepository.GetUpdateGroup(user, Id);
	}

	public ResponseModel UpdateGroup(UserModel user, ExportUpdateGroupModel model)
	{
		return _templateAttributeRepository.UpdateGroup(user, model);
	}

	public ResponseModel DeleteGroup(UserModel user, List<Guid> listIds)
	{
		return _templateAttributeRepository.DeleteGroup(user, listIds);
	}

	public List<AttributeMoneyModel> GetMoneyAttributes(UserModel user, Guid folderId)
	{
		return _templateAttributeRepository.GetMoneyAttributes(user, folderId);
	}
}
