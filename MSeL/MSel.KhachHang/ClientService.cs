using System;
using System.Collections.Generic;
using Models.Enums;
using Models.Helpers;
using Models.Interfaces.Client;
using Models.Interfaces.Core;
using Models.Interfaces.Server;
using Models.Models.Client;
using Models.Models.Client.Export;
using Models.Models.Client.Replace;
using Models.Models.Core;
using Models.ResourceFiles.Client;

namespace MSel.KhachHang;

public class ClientService : SecurityService, IClientService
{
	private IFileStore _fileStore;

	private IClientRepository _clientRepository;

	private IClientSearchSetupRepo _clientSearchSetupRepo;

	public ClientService(IClientRepository clientRepository, IClientSearchSetupRepo clientSearchSetupRepo, IFileStore fileStore)
	{
		_fileStore = fileStore;
		_clientRepository = clientRepository;
		_clientSearchSetupRepo = clientSearchSetupRepo;
	}

	public DateTime GetAttributeLastedTime()
	{
		return _clientRepository.GetAttributeLastedTime();
	}

	public DateTime GetAssetAttributeLastedTime()
	{
		return _clientRepository.GetAssetAttributeLastedTime();
	}

	public List<ClientAttributeItemListModel> GetAttributes(UserModel user, string text)
	{
		return _clientRepository.GetAttributes(user, text);
	}

	public List<ClientAttributeItemListModel> GetAttributesWithFolderId(UserModel user, Guid folderId)
	{
		return _clientRepository.GetAttributesWithFolderId(user, folderId);
	}

	public string[] GetSuggestAttributes(UserModel user)
	{
		return _clientRepository.GetSuggestAttributes(user);
	}

	public string[] GetSuggestAssetAttributes(UserModel user, Guid assetCategoryId)
	{
		return _clientRepository.GetSuggestAssetAttributes(user, assetCategoryId);
	}

	public ResponseModel CreateAttribute(UserModel user, ClientAttributeAddModel model)
	{
		ResponseModel responseModel = new ResponseModel();
		ValidationResult validationResult = ValidateHelper.Validate(model);
		if (validationResult.IsValid)
		{
			responseModel = _clientRepository.CreateAttribute(user, model);
		}
		else
		{
			responseModel.Status = Status.Fail;
			responseModel.Message = validationResult.ErrorMessage;
		}
		return responseModel;
	}

	public List<ClientAssetAttributeItemListModel> GetAssetAttributes(UserModel user, Guid assetCategoryId)
	{
		return _clientRepository.GetAssetAttributes(user, assetCategoryId);
	}

	public List<ClientAssetAttributeItemListModel> GetAssetAttributesWithFolderId(UserModel user, Guid assetCategoryId, Guid folderId)
	{
		return _clientRepository.GetAssetAttributesWithFolderId(user, assetCategoryId, folderId);
	}

	public ClientAssetAttributeEditModel GetUpdateClientAssetAttribute(UserModel user, Guid clientAssetAttributeId)
	{
		return _clientRepository.GetUpdateClientAssetAttribute(user, clientAssetAttributeId);
	}

	public ResponseModel UpdateClientAssetAttribute(UserModel user, ClientAssetAttributeEditModel model)
	{
		ResponseModel responseModel = new ResponseModel();
		ValidationResult validationResult = ValidateHelper.Validate(model);
		if (validationResult.IsValid)
		{
			responseModel = _clientRepository.UpdateClientAssetAttribute(user, model);
		}
		else
		{
			responseModel.Status = Status.Fail;
			responseModel.Message = validationResult.ErrorMessage;
		}
		return responseModel;
	}

	public List<ClientAttributeValueListItemModel> GetAttributeClient(UserModel user, Guid Id)
	{
		return _clientRepository.GetAttributeClient(user, Id);
	}

	public List<SearchConditionItemModel> GetSearchConditions(UserModel user)
	{
		return _clientRepository.GetSearchConditions(user);
	}

	public List<ConditionItemModel> GetAllSearchConditions(UserModel user)
	{
		return _clientRepository.GetAllSearchConditions(user);
	}

	public ResponseModel UpdateClientInfo(UserModel user, Guid clientId, List<InfoClientUpdateItemModel> list)
	{
		return _clientRepository.UpdateClientInfo(user, clientId, list);
	}

	public ResponseModel DeleteClientInfo(UserModel user, IEnumerable<Guid> clientIds)
	{
		new ResponseModel();
		return _clientRepository.DeleteClientInfo(user, clientIds);
	}

	public List<ViewConditionItemModel> GetViewConditions(UserModel user, Guid clientId)
	{
		return _clientRepository.GetViewConditions(user, clientId);
	}

	public List<ClientAttributeValueListItemModel> GetAssetAttributeValue(UserModel user, Guid clientId, Guid assetCategoryId)
	{
		return _clientRepository.GetAssetAttributeValue(user, clientId, assetCategoryId);
	}

	public List<ClientAssetItemListModel> GetClientAssets(UserModel user, Guid clientId, Guid assetCategoryId)
	{
		return _clientRepository.GetClientAssets(user, clientId, assetCategoryId);
	}

	public void DeleteAssetAttributeValue(UserModel user, object assetTabId)
	{
		_clientRepository.DeleteAssetAttributeValue(user, assetTabId);
	}

	public ResponseModel ImportClient(UserModel user, ImportClientItemModel importClientModel)
	{
		ResponseModel responseModel = new ResponseModel();
		if (importClientModel != null && importClientModel.AttributeValues != null)
		{
			foreach (ImportClientAttributeValueModel attributeValue in importClientModel.AttributeValues)
			{
				ValidationResult validationResult = ValidateHelper.Validate(attributeValue);
				if (validationResult.IsValid)
				{
					continue;
				}
				responseModel.Status = Status.Fail;
				responseModel.Message = validationResult.ErrorMessage;
				goto IL_0127;
			}
			if (importClientModel.Assets != null)
			{
				foreach (ImportClientAssetModel asset in importClientModel.Assets)
				{
					if (asset.AssetAttributes == null)
					{
						continue;
					}
					foreach (ImportClientAssetAttributeModel assetAttribute in asset.AssetAttributes)
					{
						ValidationResult validationResult2 = ValidateHelper.Validate(assetAttribute);
						if (validationResult2.IsValid)
						{
							continue;
						}
						responseModel.Status = Status.Fail;
						responseModel.Message = validationResult2.ErrorMessage;
						goto IL_0127;
					}
				}
			}
			responseModel = _clientRepository.ImportClient(user, importClientModel);
		}
		else
		{
			responseModel.Status = Status.Fail;
			responseModel.Message = ClientRes.ImportClient_NoData;
		}
		goto IL_0127;
		IL_0127:
		return responseModel;
	}

	public ResponseModel UpadteAssetAttributeValue(UserModel user, Guid _clientId, List<AssetProfileUpdateModel> assets, Guid CategoryId)
	{
		new ResponseModel();
		return _clientRepository.UpadteAssetAttributeValue(user, _clientId, assets, CategoryId);
	}

	public ResponseModel DeleteAttribute(UserModel user, IEnumerable<Guid> ids)
	{
		return _clientRepository.DeleteAttribute(user, ids);
	}

	public ClientAtrributeEditModel GetUpdateModel(UserModel user, Guid id)
	{
		return _clientRepository.GetUpdateModel(user, id);
	}

	public ResponseModel UpdateAttribute(UserModel user, ClientAtrributeEditModel model)
	{
		ResponseModel responseModel = new ResponseModel();
		ValidationResult validationResult = ValidateHelper.Validate(model);
		if (validationResult.IsValid)
		{
			responseModel = _clientRepository.UpdateAttribute(user, model);
		}
		else
		{
			responseModel.Status = Status.Fail;
			responseModel.Message = validationResult.ErrorMessage;
		}
		return responseModel;
	}

	public List<ClientAssetAttributeModel> GetClientAssetAttribute(UserModel user, Guid id)
	{
		return _clientRepository.GetClientAssetAttribute(user, id);
	}

	public ResponseModel<DataPaging<SearchResultModel>> SearchClient(UserModel user, SearchModel searchModel, SearchCustomerResultModel clientIds)
	{
		return _clientRepository.SearchClient(user, searchModel, clientIds);
	}

	public ResponseModel<DataPaging<SearchResultModel>> DoubleClientsSearch(UserModel user, SearchModel searchModel)
	{
		return _clientRepository.DoubleClientsSearch(user, searchModel);
	}

	public ResponseModel<List<string>> DoubleClientsSearchIds(UserModel user, SearchModel searchModel)
	{
		return _clientRepository.DoubleClientsSearchIds(user, searchModel);
	}

	public ResponseModel DeleteDoubleClientsIds(UserModel user, List<string> hexClientIds)
	{
		return _clientRepository.DeleteDoubleClientsIds(user, hexClientIds);
	}

	public ResponseModel<DataPaging<SearchResultModel>> DoubleClientDetailsSearch(UserModel user, SearchModel searchModel)
	{
		return _clientRepository.DoubleClientDetailsSearch(user, searchModel);
	}

	public ClientInfoModel GetClientExport(UserModel user, Guid selectedClientId)
	{
		return _clientRepository.GetClientExport(user, selectedClientId);
	}

	public List<ComboboxAssetTypeModel> GetAssetType(UserModel user)
	{
		return _clientRepository.GetAssetType(user);
	}

	public AttributeAssetEditModel GetUpdateAssetAttributeModel(UserModel user, Guid Id)
	{
		return _clientRepository.GetUpdateAssetAttributeModel(user, Id);
	}

	public ResponseModel UpdateAssetAttribute(UserModel user, AttributeAssetEditModel model)
	{
		return _clientRepository.UpdateAssetAttribute(user, model);
	}

	public void DeleteAssetAttribute(UserModel user, IEnumerable<Guid> ids)
	{
		_clientRepository.DeleteAssetAttribute(user, ids);
	}

	public List<SelectExportAttribute> GetAllAttributes(UserModel user)
	{
		return _clientRepository.GetAllAttributes(user);
	}

	public List<GroupExportExcelModel> GetGroupExport(UserModel user)
	{
		return _clientRepository.GetGroupExport(user);
	}

	public List<ColumnExportModel> GetAllColumnExport(UserModel user)
	{
		return _clientRepository.GetAllColumnExport(user);
	}

	public List<ColumnExportModel> GetColumnInGroup(UserModel user, Guid id)
	{
		return _clientRepository.GetColumnInGroup(user, id);
	}

	public List<ClientExportList> GetAllAttributeValueExport(UserModel user, List<Guid> seletedClient)
	{
		return _clientRepository.GetAllAttributeValueExport(user, seletedClient);
	}

	public ResponseModel CreateAttributeSearch(UserModel user, CreateAttributeSearchModel model)
	{
		return _clientRepository.CreateAttributeSearch(user, model);
	}

	public IEnumerable<ClientAttributeSearchViewModel> GetAttributeSearchs(UserModel user)
	{
		return _clientRepository.GetAttributeSearchs(user);
	}

	public ResponseModel<EditAttributeSearchModel> GetUpdateAttributeSearch(UserModel user, Guid id)
	{
		return _clientRepository.GetUpdateAttributeSearch(user, id);
	}

	public ResponseModel UpdateAttributeSearch(UserModel user, EditAttributeSearchModel attributeUpdate)
	{
		return _clientRepository.UpdateAttributeSearch(user, attributeUpdate);
	}

	public ResponseModel DeleteAttributeSearch(UserModel user, IEnumerable<Guid> ids)
	{
		return _clientRepository.DeleteAttributeSearch(user, ids);
	}

	public List<ClientImportAttributeModel> GetImportAttributes(UserModel user)
	{
		return _clientRepository.GetImportAttributes(user);
	}

	public ResponseModel SaveImportAttribute(UserModel user, List<ClientImportAttributeModel> data)
	{
		return _clientRepository.SaveImportAttribute(user, data);
	}

	public ResponseModel DeleteAttributeImport(UserModel user, IEnumerable<Guid> listId)
	{
		return _clientRepository.DeleteAttributeImport(user, listId);
	}

	public List<SearchResultExportExcel> SearhClientExportExcel(UserModel user, Guid attributeId1, Guid attributeId2, Guid attributeId3, string textSearch1, string textSearch2, string textSearch3)
	{
		return _clientRepository.SearhClientExportExcel(user, attributeId1, attributeId2, attributeId3, textSearch1, textSearch2, textSearch3);
	}

	public List<ExportCreatedGroupModel> GetCreatedGroup(UserModel user)
	{
		return _clientRepository.GetCreatedGroup(user);
	}

	public ResponseModel DeleteGroup(UserModel user, List<Guid> listIds)
	{
		return _clientRepository.DeleteGroup(user, listIds);
	}

	public ResponseModel SaveCreatedGroup(UserModel user, ExportExcelTemplateModel model)
	{
		return _clientRepository.SaveCreatedGroup(user, model);
	}

	public ExportUpdateGroupBindModel GetUpdateGroup(UserModel user, Guid selectedGroupId)
	{
		return _clientRepository.GetUpdateGroup(user, selectedGroupId);
	}

	public ResponseModel UpdateGroup(UserModel user, ExportUpdateGroupModel model)
	{
		return _clientRepository.UpdateGroup(user, model);
	}

	public void AddSearchAttributeIfNotExists(UserModel user)
	{
		_clientSearchSetupRepo.AddSearchAttributeIfNotExists(user);
	}

	public ResponseModel UploadImportExcelFileTemplate(UserModel user, string name, int position, byte[] fileData)
	{
		ResponseModel responseModel = new ResponseModel();
		string error;
		Guid? guid = _fileStore.Save(fileData, out error);
		if (string.IsNullOrEmpty(error))
		{
			responseModel = _clientRepository.UploadImportExcelFileTemplate(user, name, position, guid.ToString());
		}
		else
		{
			responseModel.Message = error;
			responseModel.Status = Status.Fail;
		}
		return responseModel;
	}

	public List<ImportExcelTemplateListItemModel> GetImportExcelTemplates(UserModel user)
	{
		return _clientRepository.GetImportExcelTemplates(user);
	}

	public ResponseModel DeleteImportExcelTemplate(UserModel user, IEnumerable<Guid> fileIds)
	{
		foreach (Guid fileId in fileIds)
		{
			_fileStore.Delete(fileId);
		}
		return _clientRepository.DeleteImportExcelTemplate(user, fileIds);
	}

	public int GetCountCustomer(UserModel user)
	{
		return _clientRepository.GetCountCustomer(user);
	}

	public List<ClientAssetValueItem> GetClientAssetValues(UserModel user, List<AssetExportItem> assetAttributes, List<Guid> clientIds)
	{
		return _clientRepository.GetClientAssetValues(user, assetAttributes, clientIds);
	}

	public List<ClientAttributeEditViewModel> GetAllAttributeEdit(UserModel user, string keyword)
	{
		return _clientRepository.GetAllAttributeEdit(user, keyword);
	}

	public List<ClientAttributeEditViewModel> GetAttributeInFolders(UserModel user, Guid folderId)
	{
		return _clientRepository.GetAttributeInFolders(user, folderId);
	}

	public List<ClientAttributeEditViewModel> GetAttributeInFolders(UserModel user, string keyword)
	{
		throw new NotImplementedException();
	}

	public List<ClientAttributeReplace> GetTemplateAttribute(UserModel user)
	{
		return _clientRepository.GetTemplateAttribute(user);
	}

	public ResponseModel<List<Guid>> ChangeAttribute(UserModel user, List<Guid> ids, PropReplacementModel changeModel, ILoading loading)
	{
		return _clientRepository.ChangeAttribute(user, ids, changeModel, loading);
	}

	public List<DropdownListAssetCategory> GetAssetCategories(UserModel user)
	{
		return _clientRepository.GetAssetCategories(user);
	}

	public List<ClientAssetAttributeReplace> GetAssetAttributeReplace(UserModel user, Guid selectGroup, string keyword)
	{
		return _clientRepository.GetAssetAttributeReplace(user, selectGroup, keyword);
	}

	public ResponseModel<List<Guid>> ChangeAssetAttribute(UserModel user, List<Guid> ids, Guid cbAssetCategory, PropReplacementModel changeModel, Action<ResponseModel<List<Guid>>> complete, ILoading loading)
	{
		return _clientRepository.ChangeAssetAttribute(user, ids, cbAssetCategory, changeModel, loading);
	}

	public List<ClientInfoAttributeReplace> GetAllClientAttributeEdit(UserModel user, string keyword)
	{
		return _clientRepository.GetAllClientAttributeEdit(user, keyword);
	}

	public ResponseModel ChangeClientAttributeForAll(UserModel user, string oldText, string newText)
	{
		return _clientRepository.ChangeClientAttributeForAll(user, oldText, newText);
	}

	public ResponseModel<List<Guid>> ChangeClientAttribute(UserModel user, List<Guid> ids, string oldText, string newText)
	{
		return _clientRepository.ChangeClientAttribute(user, ids, oldText, newText);
	}

	public IEnumerable<Guid> GetAllClientId(UserModel user)
	{
		return _clientRepository.GetAllClientId(user);
	}
}
