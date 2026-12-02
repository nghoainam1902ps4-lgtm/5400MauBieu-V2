using System;
using System.Collections.Generic;
using Models.Enums;
using Models.Helpers;
using Models.Interfaces.Template;
using Models.Models.Core;
using Models.Models.Template;

namespace MSel.Template;

public class TemplateCategoryService : SecurityService, ITemplateCategoryService
{
	private ITemplateCategoryRepository _templateCategoryRepository;

	public TemplateCategoryService(ITemplateCategoryRepository templateCategoryRepository)
	{
		_templateCategoryRepository = templateCategoryRepository;
	}

	public List<TemplateGroupListItemModel> GetGroups(UserModel user)
	{
		return _templateCategoryRepository.GetGroups(user);
	}

	public List<CategoryListItemModel> GetCategories(UserModel user, Guid id)
	{
		return _templateCategoryRepository.GetCategories(user, id);
	}

	public ResponseModel<Guid> CreateCategory(UserModel user, CategoryCreateModel model)
	{
		ResponseModel<Guid> responseModel = new ResponseModel<Guid>();
		ValidationResult validationResult = ValidateHelper.Validate(model);
		if (validationResult.IsValid)
		{
			responseModel = _templateCategoryRepository.CreateCategory(user, model);
		}
		else
		{
			responseModel.Status = Status.Fail;
			responseModel.Message = validationResult.ErrorMessage;
		}
		return responseModel;
	}

	public CategoryEditModel GetUpdateCategory(UserModel user, Guid id)
	{
		return _templateCategoryRepository.GetUpdateCategory(user, id);
	}

	public ResponseModel UpdateCategory(UserModel user, CategoryEditModel model)
	{
		ResponseModel responseModel = new ResponseModel();
		ValidationResult validationResult = ValidateHelper.Validate(model);
		if (validationResult.IsValid)
		{
			responseModel = _templateCategoryRepository.UpdateCategory(user, model);
		}
		else
		{
			responseModel.Status = Status.Fail;
			responseModel.Message = validationResult.ErrorMessage;
		}
		return responseModel;
	}

	public ResponseModel DeleteCategory(UserModel user, Guid id)
	{
		return _templateCategoryRepository.DeleteCategory(user, id);
	}

	public TemplateGroupListItemModel GetGroup(UserModel user, Guid groupId)
	{
		return _templateCategoryRepository.GetGroup(user, groupId);
	}
}
