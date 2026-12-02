using System;
using System.Collections.Generic;
using Models.Enums;
using Models.Helpers;
using Models.Interfaces.Template;
using Models.Models.Core;
using Models.Models.Template;
using Models.Models.Template.ExportModels;
using Models.Models.Template.ImportModels.EnterApp;

namespace MSel.Template;

public class TemplateFolderService : SecurityService, ITemplateFolderService
{
	private ITemplateFolderRepository _templateFolderRepository;

	public TemplateFolderService(ITemplateFolderRepository templateFolderRepository)
	{
		_templateFolderRepository = templateFolderRepository;
	}

	public List<FolderListItemModel> GetFolders(UserModel user, Guid categoryId)
	{
		return _templateFolderRepository.GetFolders(user, categoryId);
	}

	public ResponseModel CreateFolder(UserModel user, FolderCreateModel model)
	{
		ResponseModel responseModel = new ResponseModel();
		ValidationResult validationResult = ValidateHelper.Validate(model);
		if (validationResult.IsValid)
		{
			responseModel = _templateFolderRepository.CreateFolder(user, model);
		}
		else
		{
			responseModel.Status = Status.Fail;
			responseModel.Message = validationResult.ErrorMessage;
		}
		return responseModel;
	}

	public FolderEditModel GetUpdateFolder(UserModel user, Guid id)
	{
		return _templateFolderRepository.GetUpdateFolder(user, id);
	}

	public ResponseModel UpdateFolder(UserModel user, FolderEditModel model)
	{
		ResponseModel responseModel = new ResponseModel();
		ValidationResult validationResult = ValidateHelper.Validate(model);
		if (validationResult.IsValid)
		{
			responseModel = _templateFolderRepository.UpdateFolder(user, model);
		}
		else
		{
			responseModel.Status = Status.Fail;
			responseModel.Message = validationResult.ErrorMessage;
		}
		return responseModel;
	}

	public ResponseModel DeleteFolder(UserModel user, Guid id)
	{
		return _templateFolderRepository.DeleteFolder(user, id);
	}

	public string GetNewNameIfExists(UserModel user, Guid categoryId, string name)
	{
		if (string.IsNullOrEmpty(name))
		{
			return name;
		}
		return _templateFolderRepository.GetNewNameIfExists(user, categoryId, name);
	}

	public ResponseModel ImportFolder(UserModel user, Guid categoryId, ImportModel model)
	{
		return _templateFolderRepository.ImportFolder(user, categoryId, model);
	}

	public TemplateProfileExportModel GetTemplateProfileExport(UserModel user, Guid folderId)
	{
		return _templateFolderRepository.GetTemplateProfileExport(user, folderId);
	}

	public ResponseModel CopyFolders(UserModel user, Guid fromCategoryId, List<Guid> folderIds, int nextPosition)
	{
		return _templateFolderRepository.CopyFolders(user, fromCategoryId, folderIds, nextPosition);
	}
}
