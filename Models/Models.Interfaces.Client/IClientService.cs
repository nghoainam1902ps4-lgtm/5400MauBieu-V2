using System;
using System.Collections.Generic;
using System.ServiceModel;
using Models.Interfaces.Core;
using Models.Models.Client;
using Models.Models.Client.Export;
using Models.Models.Client.Replace;
using Models.Models.Core;

namespace Models.Interfaces.Client;

[ServiceContract]
public interface IClientService
{
	[OperationContract]
	DateTime GetAttributeLastedTime();

	[OperationContract]
	DateTime GetAssetAttributeLastedTime();

	[OperationContract]
	List<ClientAttributeItemListModel> GetAttributes(UserModel user, string keySearch = null);

	[OperationContract]
	List<ClientAttributeItemListModel> GetAttributesWithFolderId(UserModel user, Guid folderId);

	[OperationContract]
	ResponseModel CreateAttribute(UserModel user, ClientAttributeAddModel model);

	[OperationContract]
	string[] GetSuggestAttributes(UserModel user);

	[OperationContract]
	string[] GetSuggestAssetAttributes(UserModel user, Guid assetCategoryId);

	[OperationContract]
	List<ClientImportAttributeModel> GetImportAttributes(UserModel user);

	[OperationContract]
	ClientAssetAttributeEditModel GetUpdateClientAssetAttribute(UserModel user, Guid clientAssetAttributeId);

	[OperationContract]
	AttributeAssetEditModel GetUpdateAssetAttributeModel(UserModel user, Guid Id);

	[OperationContract]
	List<ClientAssetAttributeItemListModel> GetAssetAttributes(UserModel user, Guid assetCategoryId);

	[OperationContract]
	List<ClientAssetAttributeItemListModel> GetAssetAttributesWithFolderId(UserModel user, Guid assetCategoryId, Guid folderId);

	[OperationContract]
	ResponseModel UpdateClientAssetAttribute(UserModel user, ClientAssetAttributeEditModel model);

	[OperationContract]
	ResponseModel UpdateAssetAttribute(UserModel user, AttributeAssetEditModel model);

	[OperationContract]
	List<ClientAttributeValueListItemModel> GetAttributeClient(UserModel user, Guid Id);

	[OperationContract]
	List<SearchConditionItemModel> GetSearchConditions(UserModel user);

	[OperationContract]
	List<ConditionItemModel> GetAllSearchConditions(UserModel user);

	[OperationContract]
	ResponseModel SaveImportAttribute(UserModel user, List<ClientImportAttributeModel> data);

	[OperationContract]
	ResponseModel UpdateClientInfo(UserModel user, Guid clientId, List<InfoClientUpdateItemModel> list);

	[OperationContract]
	ResponseModel DeleteClientInfo(UserModel user, IEnumerable<Guid> clientIds);

	[OperationContract]
	List<ViewConditionItemModel> GetViewConditions(UserModel user, Guid clientId);

	[OperationContract]
	List<ClientAttributeValueListItemModel> GetAssetAttributeValue(UserModel user, Guid clientId, Guid assetCategoryId);

	[OperationContract]
	List<ClientAssetItemListModel> GetClientAssets(UserModel user, Guid clientId, Guid assetCategoryId);

	[OperationContract]
	ResponseModel CreateAttributeSearch(UserModel user, CreateAttributeSearchModel model);

	[OperationContract]
	void DeleteAssetAttributeValue(UserModel user, object assetTabId);

	[OperationContract]
	ResponseModel DeleteAttribute(UserModel user, IEnumerable<Guid> ids);

	[OperationContract]
	ResponseModel DeleteAttributeImport(UserModel user, IEnumerable<Guid> id);

	[OperationContract]
	ClientAtrributeEditModel GetUpdateModel(UserModel user, Guid id);

	[OperationContract]
	ResponseModel UpdateAttribute(UserModel user, ClientAtrributeEditModel model);

	[OperationContract]
	ResponseModel UpadteAssetAttributeValue(UserModel user, Guid _clientId, List<AssetProfileUpdateModel> assets, Guid CategoryId);

	[OperationContract]
	ResponseModel<DataPaging<SearchResultModel>> SearchClient(UserModel user, SearchModel searchModel, SearchCustomerResultModel clientIds);

	[OperationContract]
	ResponseModel<DataPaging<SearchResultModel>> DoubleClientsSearch(UserModel user, SearchModel searchModel);

	[OperationContract]
	ResponseModel<List<string>> DoubleClientsSearchIds(UserModel user, SearchModel searchModel);

	[OperationContract]
	ResponseModel DeleteDoubleClientsIds(UserModel user, List<string> hexClientIds);

	[OperationContract]
	ResponseModel<DataPaging<SearchResultModel>> DoubleClientDetailsSearch(UserModel user, SearchModel searchModel);

	[OperationContract]
	List<ClientAssetAttributeModel> GetClientAssetAttribute(UserModel user, Guid id);

	[OperationContract]
	IEnumerable<ClientAttributeSearchViewModel> GetAttributeSearchs(UserModel user);

	[OperationContract]
	ResponseModel ImportClient(UserModel user, ImportClientItemModel importClientItemModel);

	[OperationContract]
	ClientInfoModel GetClientExport(UserModel user, Guid selectedClientId);

	[OperationContract]
	List<ComboboxAssetTypeModel> GetAssetType(UserModel user);

	[OperationContract]
	void DeleteAssetAttribute(UserModel user, IEnumerable<Guid> ids);

	[OperationContract]
	List<SelectExportAttribute> GetAllAttributes(UserModel user);

	[OperationContract]
	List<GroupExportExcelModel> GetGroupExport(UserModel user);

	[OperationContract]
	List<ColumnExportModel> GetAllColumnExport(UserModel _user);

	[OperationContract]
	List<ColumnExportModel> GetColumnInGroup(UserModel user, Guid id);

	[OperationContract]
	ResponseModel<EditAttributeSearchModel> GetUpdateAttributeSearch(UserModel user, Guid id);

	[OperationContract]
	List<ClientExportList> GetAllAttributeValueExport(UserModel user, List<Guid> seletedClient);

	[OperationContract]
	ResponseModel UpdateAttributeSearch(UserModel user, EditAttributeSearchModel attributeUpdate);

	[OperationContract]
	ResponseModel DeleteAttributeSearch(UserModel user, IEnumerable<Guid> ids);

	[OperationContract]
	List<SearchResultExportExcel> SearhClientExportExcel(UserModel user, Guid attributeId1, Guid attributeId2, Guid attributeId3, string textSearch1, string textSearch2, string textSearch3);

	[OperationContract]
	List<ExportCreatedGroupModel> GetCreatedGroup(UserModel user);

	[OperationContract]
	ResponseModel DeleteGroup(UserModel user, List<Guid> listIds);

	[OperationContract]
	ResponseModel SaveCreatedGroup(UserModel user, ExportExcelTemplateModel model);

	[OperationContract]
	ExportUpdateGroupBindModel GetUpdateGroup(UserModel user, Guid selectedGroupId);

	[OperationContract]
	ResponseModel UpdateGroup(UserModel user, ExportUpdateGroupModel model);

	[OperationContract]
	void AddSearchAttributeIfNotExists(UserModel user);

	[OperationContract]
	ResponseModel UploadImportExcelFileTemplate(UserModel user, string name, int position, byte[] fileData);

	[OperationContract]
	List<ImportExcelTemplateListItemModel> GetImportExcelTemplates(UserModel user);

	[OperationContract]
	ResponseModel DeleteImportExcelTemplate(UserModel user, IEnumerable<Guid> fileId);

	[OperationContract]
	int GetCountCustomer(UserModel user);

	[OperationContract]
	List<ClientAssetValueItem> GetClientAssetValues(UserModel user, List<AssetExportItem> assetAttributes, List<Guid> clientIds);

	[OperationContract]
	List<ClientAttributeEditViewModel> GetAllAttributeEdit(UserModel user, string keyword);

	[OperationContract]
	List<ClientAttributeEditViewModel> GetAttributeInFolders(UserModel user, string keyword);

	[OperationContract]
	List<ClientAttributeReplace> GetTemplateAttribute(UserModel user);

	[OperationContract]
	ResponseModel<List<Guid>> ChangeAttribute(UserModel user, List<Guid> ids, PropReplacementModel changeModel, ILoading loading);

	[OperationContract]
	List<DropdownListAssetCategory> GetAssetCategories(UserModel user);

	[OperationContract]
	List<ClientAssetAttributeReplace> GetAssetAttributeReplace(UserModel user, Guid selectGroup, string keyword);

	[OperationContract]
	ResponseModel<List<Guid>> ChangeAssetAttribute(UserModel user, List<Guid> ids, Guid cbAssetCategory, PropReplacementModel changeModel, Action<ResponseModel<List<Guid>>> complete, ILoading loading);

	[OperationContract]
	ResponseModel ChangeClientAttributeForAll(UserModel user, string oldText, string newText);

	[OperationContract]
	List<ClientInfoAttributeReplace> GetAllClientAttributeEdit(UserModel user, string keyword);

	[OperationContract]
	ResponseModel<List<Guid>> ChangeClientAttribute(UserModel user, List<Guid> ids, string oldText, string newText);

	[OperationContract]
	IEnumerable<Guid> GetAllClientId(UserModel user);
}
