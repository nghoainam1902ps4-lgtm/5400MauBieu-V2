using System;
using System.Collections.Generic;
using Models.Enums;
using Models.Helpers;
using Models.Interfaces.Template;
using Models.Models.Core;
using Models.Models.Template;
using Models.ResourceFiles.Messages;

namespace MSel.Template;

public class TemplateDocumentService : SecurityService, ITemplateDocumentService
{
	private ITemplateDocumentRepository _documentRepository;

	public TemplateDocumentService(ITemplateDocumentRepository documentRepository)
	{
		_documentRepository = documentRepository;
	}

	public List<DocumentListItemModel> GetTemplateDocuments(UserModel user, Guid folderId)
	{
		return _documentRepository.GetTemplateDocuments(user, folderId);
	}

	public ResponseModel CreateTemplateDocument(UserModel user, DocumentCreateModel model)
	{
		ResponseModel responseModel = new ResponseModel();
		ValidationResult validationResult = ValidateHelper.Validate(model);
		if (validationResult.IsValid)
		{
			responseModel = _documentRepository.CreateTemplateDocument(user, model);
		}
		else
		{
			responseModel.Status = Status.Fail;
			responseModel.Message = validationResult.ErrorMessage;
		}
		return responseModel;
	}

	public DocumentEditModel GetUpdateTemplateDocument(UserModel user, Guid documentId)
	{
		return _documentRepository.GetUpdateTemplateDocument(user, documentId);
	}

	public ResponseModel UpdateTemplateDocument(UserModel user, DocumentEditModel model)
	{
		ResponseModel responseModel = new ResponseModel();
		ValidationResult validationResult = ValidateHelper.Validate(model);
		if (validationResult.IsValid)
		{
			responseModel = _documentRepository.UpdateTemplateDocument(user, model);
		}
		else
		{
			responseModel.Status = Status.Fail;
			responseModel.Message = validationResult.ErrorMessage;
		}
		return responseModel;
	}

	public ResponseModel RenameTemplateDocument(UserModel user, DocumentEditModel model)
	{
		return _documentRepository.RenameTemplateDocument(user, model);
	}

	public ResponseModel DeleteTemplateDocument(UserModel user, Guid id)
	{
		return _documentRepository.DeleteTemplateDocument(user, id);
	}

	public ResponseModel CopyDocumentToFolder(UserModel user, Guid forFolderId, List<Guid> documentList, int nextPosition)
	{
		ResponseModel responseModel = new ResponseModel();
		if (forFolderId != Guid.Empty && documentList != null && documentList.Count > 0)
		{
			responseModel = _documentRepository.CopyDocumentToFolder(user, forFolderId, documentList, nextPosition);
		}
		else
		{
			responseModel.Status = Status.Fail;
			responseModel.Message = Res_Messages.NoDataSelected;
		}
		return responseModel;
	}

	public List<AssetCategoryListItemModel> GetAssetCategoryFromFolderId(UserModel user, Guid folderTemplateId)
	{
		return _documentRepository.GetAssetCategoryFromFolderId(user, folderTemplateId);
	}
}
