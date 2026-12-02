using System;
using System.Collections.Generic;
using Models.Interfaces.Core;
using Models.Models.Client;
using Models.Models.Client.Export;
using Models.Models.Client.Replace;
using Models.Models.Core;

namespace Models.Interfaces.Client;

public interface IClientRepository
{
	DateTime GetAttributeLastedTime();

	DateTime GetAssetAttributeLastedTime();

	List<ClientAttributeItemListModel> GetAttributes(UserModel user, string text);

	List<ClientAttributeItemListModel> GetAttributesWithFolderId(UserModel user, Guid folderId);

	ResponseModel CreateAttribute(UserModel user, ClientAttributeAddModel model);

	string[] GetSuggestAttributes(UserModel user);

	string[] GetSuggestAssetAttributes(UserModel user, Guid assetCategoryId);

	List<ClientAssetAttributeItemListModel> GetAssetAttributes(UserModel user, Guid assetCategoryId);

	List<ClientAssetAttributeItemListModel> GetAssetAttributesWithFolderId(UserModel user, Guid assetCategoryId, Guid folderId);

	ClientAssetAttributeEditModel GetUpdateClientAssetAttribute(UserModel user, Guid clientAssetAttributeId);

	ResponseModel UpdateClientAssetAttribute(UserModel user, ClientAssetAttributeEditModel model);

	List<ClientAttributeValueListItemModel> GetAttributeClient(UserModel user, Guid Id);

	List<SearchConditionItemModel> GetSearchConditions(UserModel user);

	List<ConditionItemModel> GetAllSearchConditions(UserModel user);

	ResponseModel UpdateClientInfo(UserModel user, Guid clientId, List<InfoClientUpdateItemModel> list);

	ResponseModel DeleteClientInfo(UserModel user, IEnumerable<Guid> clientIds);

	List<ViewConditionItemModel> GetViewConditions(UserModel user, Guid clientId);

	List<ClientAttributeValueListItemModel> GetAssetAttributeValue(UserModel user, Guid clientId, Guid assetCategoryId);

	List<ClientAssetItemListModel> GetClientAssets(UserModel user, Guid clientId, Guid assetCategoryId);

	void DeleteAssetAttributeValue(UserModel user, object assetTabId);

	ResponseModel DeleteAttribute(UserModel user, IEnumerable<Guid> ids);

	ClientAtrributeEditModel GetUpdateModel(UserModel user, Guid id);

	ResponseModel UpdateAttribute(UserModel user, ClientAtrributeEditModel model);

	ResponseModel UpadteAssetAttributeValue(UserModel user, Guid _clientId, List<AssetProfileUpdateModel> assets, Guid CategoryId);

	List<ClientAssetAttributeModel> GetClientAssetAttribute(UserModel user, Guid _categories);

	ResponseModel<DataPaging<SearchResultModel>> SearchClient(UserModel user, SearchModel searchModel, SearchCustomerResultModel clientIds);

	ResponseModel<DataPaging<SearchResultModel>> DoubleClientsSearch(UserModel user, SearchModel searchModel);

	ResponseModel<List<string>> DoubleClientsSearchIds(UserModel user, SearchModel searchModel);

	ResponseModel DeleteDoubleClientsIds(UserModel user, List<string> hexClientIds);

	ResponseModel<DataPaging<SearchResultModel>> DoubleClientDetailsSearch(UserModel user, SearchModel searchModel);

	ResponseModel ImportClient(UserModel user, ImportClientItemModel importModel);

	ClientInfoModel GetClientExport(UserModel user, Guid selectedClientId);

	List<ComboboxAssetTypeModel> GetAssetType(UserModel user);

	AttributeAssetEditModel GetUpdateAssetAttributeModel(UserModel user, Guid Id);

	ResponseModel UpdateAssetAttribute(UserModel user, AttributeAssetEditModel model);

	void DeleteAssetAttribute(UserModel user, IEnumerable<Guid> ids);

	List<SelectExportAttribute> GetAllAttributes(UserModel user);

	List<GroupExportExcelModel> GetGroupExport(UserModel user);

	List<ColumnExportModel> GetAllColumnExport(UserModel user);

	List<ColumnExportModel> GetColumnInGroup(UserModel user, Guid id);

	List<ClientExportList> GetAllAttributeValueExport(UserModel user, List<Guid> seletedClient);

	ResponseModel CreateAttributeSearch(UserModel user, CreateAttributeSearchModel model);

	IEnumerable<ClientAttributeSearchViewModel> GetAttributeSearchs(UserModel user);

	ResponseModel<EditAttributeSearchModel> GetUpdateAttributeSearch(UserModel user, Guid id);

	ResponseModel UpdateAttributeSearch(UserModel user, EditAttributeSearchModel attributeUpdate);

	ResponseModel DeleteAttributeSearch(UserModel user, IEnumerable<Guid> id);

	List<ClientImportAttributeModel> GetImportAttributes(UserModel user);

	ResponseModel SaveImportAttribute(UserModel user, List<ClientImportAttributeModel> data);

	ResponseModel DeleteAttributeImport(UserModel user, IEnumerable<Guid> id);

	List<SearchResultExportExcel> SearhClientExportExcel(UserModel user, Guid attributeId1, Guid attributeId2, Guid attributeId3, string textSearch1, string textSearch2, string textSearch3);

	List<ExportCreatedGroupModel> GetCreatedGroup(UserModel user);

	ResponseModel DeleteGroup(UserModel user, List<Guid> listIds);

	ResponseModel SaveCreatedGroup(UserModel user, ExportExcelTemplateModel model);

	ExportUpdateGroupBindModel GetUpdateGroup(UserModel user, Guid id);

	ResponseModel UpdateGroup(UserModel user, ExportUpdateGroupModel model);

	ResponseModel UploadImportExcelFileTemplate(UserModel user, string name, int position, string fileId);

	List<ImportExcelTemplateListItemModel> GetImportExcelTemplates(UserModel user);

	ResponseModel DeleteImportExcelTemplate(UserModel user, IEnumerable<Guid> ids);

	int GetCountCustomer(UserModel user);

	List<ClientAssetValueItem> GetClientAssetValues(UserModel user, List<AssetExportItem> assetAttributes, List<Guid> clientIds);

	List<ClientAttributeEditViewModel> GetAllAttributeEdit(UserModel user, string keyword);

	List<ClientAttributeEditViewModel> GetAttributeInFolders(UserModel user, Guid folderId);

	List<ClientAttributeReplace> GetTemplateAttribute(UserModel user);

	ResponseModel<List<Guid>> ChangeAttribute(UserModel user, List<Guid> ids, PropReplacementModel changeModel, ILoading loading);

	List<DropdownListAssetCategory> GetAssetCategories(UserModel user);

	List<ClientAssetAttributeReplace> GetAssetAttributeReplace(UserModel user, Guid selectGroup, string keyword);

	ResponseModel<List<Guid>> ChangeAssetAttribute(UserModel user, List<Guid> ids, Guid cbAssetCategory, PropReplacementModel changeModel, ILoading loading);

	List<ClientInfoAttributeReplace> GetAllClientAttributeEdit(UserModel user, string keyword);

	ResponseModel ChangeClientAttributeForAll(UserModel user, string oldText, string newText);

	ResponseModel<List<Guid>> ChangeClientAttribute(UserModel user, List<Guid> ids, string oldText, string newText);

	IEnumerable<Guid> GetAllClientId(UserModel user);
}
