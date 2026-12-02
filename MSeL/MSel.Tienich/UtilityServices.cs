using System;
using System.Collections.Generic;
using Models.Enums;
using Models.Helpers;
using Models.Interfaces.Server;
using Models.Interfaces.Template;
using Models.Interfaces.Utility;
using Models.Models.Core;
using Models.Models.Template;
using Models.Models.Utility;

namespace MSel.Tienich;

public class UtilityServices : SecurityService, IUtilityService
{
	private IFileStore _fileStore;

	private IUtilityRepository _utilityRepository;

	private ITemplateFolderRepository _templateFolderRepository;

	private ITemplateCategoryRepository _templateCategoryRepository;

	public UtilityServices(IUtilityRepository utilityRepository, ITemplateCategoryRepository templateCategoryRepository, ITemplateFolderRepository templateFolderRepository, IFileStore fileStore)
	{
		_fileStore = fileStore;
		_utilityRepository = utilityRepository;
		_templateFolderRepository = templateFolderRepository;
		_templateCategoryRepository = templateCategoryRepository;
	}

	public ResponseModel UpdateAppUtility(UserModel user, UtilityModel model)
	{
		ResponseModel responseModel = new ResponseModel();
		ValidationResult validationResult = ValidateHelper.Validate(model);
		if (validationResult.IsValid)
		{
			responseModel = _utilityRepository.UpdateAppUtility(user, model);
		}
		else
		{
			responseModel.Status = Status.Fail;
			responseModel.Message = validationResult.ErrorMessage;
		}
		return responseModel;
	}

	public UtilityModel GetContentUtility(UserModel user)
	{
		return _utilityRepository.GetContent(user);
	}

	public List<TemplateGroupListItemModel> GetGroups(UserModel user)
	{
		return _utilityRepository.GetGroups(user);
	}

	public List<CategoryListItemModel> GetCategories(UserModel user, Guid groupId)
	{
		return _utilityRepository.GetCategories(user, groupId);
	}

	public List<FolderListItemModel> GetFolders(UserModel user, Guid groupId, Guid categoryId)
	{
		return _utilityRepository.GetFolders(user, groupId, categoryId);
	}

	public IEnumerable<string> GetReplacementFileIds(UserModel user, Guid? groupId, Guid? categoryId, Guid? folderId)
	{
		return _utilityRepository.GetReplacementFileIds(user, groupId, categoryId, folderId);
	}

	public Replacement_PreviewModel SearchText(UserModel user, Guid? groupId, Guid? categoryId, Guid? folderId, string fileId, string textSearch)
	{
		Replacement_PreviewModel fileInfo = _utilityRepository.GetFileInfo(user, groupId, categoryId, folderId, fileId);
		if (fileInfo != null)
		{
			string filePath = _fileStore.GetFilePath(fileId);
			if (!string.IsNullOrEmpty(filePath))
			{
				fileInfo.Count = DocxHelper.FindText(filePath, textSearch);
			}
		}
		return fileInfo;
	}

	public void ReplaceText(UserModel user, string fileId, string oldText, string newText)
	{
		string filePath = _fileStore.GetFilePath(fileId);
		if (!string.IsNullOrEmpty(filePath))
		{
			DocxHelper.ReplaceText(filePath, oldText, newText);
		}
	}

	public ResponseModel CreateLetter(UserModel user, LetterCreateModel model)
	{
		ResponseModel responseModel = new ResponseModel();
		ValidationResult validationResult = ValidateHelper.Validate(model);
		if (validationResult.IsValid)
		{
			responseModel = _utilityRepository.CreateLetter(user, model);
		}
		else
		{
			responseModel.Status = Status.Fail;
			responseModel.Message = validationResult.ErrorMessage;
		}
		return responseModel;
	}

	public List<LetterListItemModel> GetLetters(UserModel user)
	{
		return _utilityRepository.GetLetter(user);
	}

	public ResponseModel DeleteLetter(UserModel user, Guid id)
	{
		return _utilityRepository.DeleteLetter(user, id);
	}

	public LetterEditModel GetUpdateLetter(UserModel user, Guid letterId)
	{
		return _utilityRepository.GetUpdateLetter(user, letterId);
	}

	public ResponseModel UpdateLetter(UserModel user, LetterEditModel model)
	{
		ResponseModel responseModel = new ResponseModel();
		ValidationResult validationResult = ValidateHelper.Validate(model);
		if (validationResult.IsValid)
		{
			responseModel = _utilityRepository.UpdateLetter(user, model);
		}
		else
		{
			responseModel.Status = Status.Fail;
			responseModel.Message = validationResult.ErrorMessage;
		}
		return responseModel;
	}

	public byte[] Download(UserModel user, Guid remoteFileId)
	{
		return _fileStore.GetFile(remoteFileId);
	}

	public string CreateFileId(UserModel user, byte[] fileData)
	{
		string result = null;
		string error = string.Empty;
		if (fileData != null && fileData.Length != 0)
		{
			Guid? guid = _fileStore.Save(fileData, out error);
			if (guid.HasValue)
			{
				result = guid.ToString();
			}
		}
		return result;
	}

	public ResponseModel CreateClientMoney(UserModel user, ClientMoneyModel model)
	{
		return _utilityRepository.CreateClientMoney(user, model);
	}

	public ResponseModel UpdateClientMoney(UserModel user, ClientMoneyModel model)
	{
		return _utilityRepository.UpdateClientMoney(user, model);
	}

	public ResponseModel DeleteClientMoney(UserModel user, Guid clientMoneyId)
	{
		return _utilityRepository.DeleteClientMoney(user, clientMoneyId);
	}

	public List<ClientMoneyModel> SearchClientMoney(UserModel user, bool searchAll)
	{
		return _utilityRepository.SearchClientMoney(user, searchAll);
	}

	public ResponseModel ClearData(UserModel user, bool keep30days)
	{
		return _utilityRepository.ClearData(user, keep30days);
	}

	public List<ClientMoneyModel> SearchClientMoneyKey(UserModel user, DateTime date, string keyword)
	{
		return _utilityRepository.SearchClientMoneyKey(user, date, keyword);
	}

	public ResponseModel<List<ClipboardGroupConfigModel>> GetClipboardGroups(UserModel user)
	{
		return _utilityRepository.GetClipboardGroups(user);
	}

	public ResponseModel<List<QRCodeGroupConfigModel>> GetQRCodeGroups(UserModel user)
	{
		return _utilityRepository.GetQRCodeGroups(user);
	}

	public ResponseModel<List<ClipboardConfigModel>> GetClipboards(UserModel user, int groupId)
	{
		return _utilityRepository.GetClipboards(user, groupId);
	}

	public ResponseModel<List<QRCodeConfigModel>> GetQRCodes(UserModel user, int groupId)
	{
		return _utilityRepository.GetQRCodes(user, groupId);
	}

	public ResponseModel<List<ClipboardConfigModel>> SaveClipboards(UserModel user, int groupId, List<ClipboardConfigModel> clipboards)
	{
		return _utilityRepository.SaveClipboards(user, groupId, clipboards);
	}

	public ResponseModel<List<QRCodeConfigModel>> SaveQRCodes(UserModel user, int groupId, List<QRCodeConfigModel> qrCodes)
	{
		return _utilityRepository.SaveQRCodes(user, groupId, qrCodes);
	}

	public ResponseModel SaveQRCodeGroup(UserModel user, QRCodeGroupConfigModel model)
	{
		return _utilityRepository.SaveQRCodeGroup(user, model);
	}

	public ResponseModel DeleteQRCodeGroup(UserModel user, int id)
	{
		return _utilityRepository.DeleteQRCodeGroup(user, id);
	}
}
