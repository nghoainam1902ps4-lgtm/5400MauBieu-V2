using System;
using System.Collections.Generic;
using Models.Interfaces.Core;
using Models.Models.Client;
using Models.Models.Client.Replace;
using Models.Models.Core;

namespace Models.Interfaces.Client;

public interface IClientBusiness
{
	Action<string> ShowMessage { get; set; }

	void Init(IFormOwner owner);

	void LoadConditions(Action<List<SearchConditionItemModel>> complete);

	void GetSuggestAttributes(UserModel user, Action<string[]> complete);

	void CreateAttributeSearch(UserModel user, CreateAttributeSearchModel model, Action complete);

	void GetAttributeSearchs(UserModel user, Action<IEnumerable<ClientAttributeSearchViewModel>> complete);

	void GetUpdateAttributeSearch(UserModel user, Guid id, Action<ResponseModel<EditAttributeSearchModel>> complete);

	void UpdateAttributeSearch(UserModel user, EditAttributeSearchModel attributeUpdate, Action complete);

	void GetAssetCategories(UserModel user, Action<List<DropdownListAssetCategory>> complete);

	void GetAllAttributeEdit(UserModel user, string keyword, Action<List<ClientAttributeEditViewModel>> complete);

	void DeleteAttributeSearch(UserModel user, IEnumerable<Guid> ids, Action conmplete);

	int GetCountCustomer(UserModel user);

	void DeleteClients(UserModel user, List<Guid> clientIds, Action<ResponseModel> complete);

	void GetAssetAttributeReplace(UserModel user, Guid selectGroup, string keyword, Action<List<ClientAssetAttributeReplace>> complete);

	void SearchClients(UserModel user, SearchModel searchModel, Action<ResponseModel<DataPaging<SearchResultModel>>> complete);

	void SearchDoubleClients(UserModel user, SearchModel searchModel, Action<ResponseModel<DataPaging<SearchResultModel>>> complete);

	void ProcessReplacement(UserModel user, List<Guid> ids, PropReplacementModel changeModel, Action<ResponseModel<List<Guid>>> complete, Action<string> report);

	void ProcessReplacementAsset(UserModel user, List<Guid> ids, Guid cbAssetCategory, PropReplacementModel changeModel, Action<ResponseModel<List<Guid>>> complete, Action<string> report);

	void GetAllClientAttributeEdit(UserModel user, string keyword, Action<List<ClientInfoAttributeReplace>> complete);

	void ChangeClientAttributeForAll(UserModel user, string oldText, string newText, Action<ResponseModel> complete, Action<string> report);

	void ChangeClientAttribute(UserModel user, List<Guid> ids, string oldText, string newText, Action<ResponseModel<List<Guid>>> action, Action<string> report);

	void Stop();

	bool IsRuning();

	void GetAllClientId(UserModel user, Action<int, int> report, Action<IEnumerable<Guid>> response);
}
