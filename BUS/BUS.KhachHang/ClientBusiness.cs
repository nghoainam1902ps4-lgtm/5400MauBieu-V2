using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Windows.Forms;
using Ninject;
using Ninject.Parameters;
using Models.Components;
using Models.Enums;
using Models.Helpers;
using Models.Interfaces.Client;
using Models.Interfaces.Core;
using Models.Models.Client;
using Models.Models.Client.Replace;
using Models.Models.Core;
using Models.ResourceFiles.Messages;
using Sunny.UI;



namespace BUS.KhachHang;

public class ClientBusiness : IClientBusiness
{
	private bool _isRuning;

	private ILoading _loading;

	private IFormOwner _owner;

	private IClientService _clientService;

	public Action<string> ShowMessage { get; set; }

	public ClientBusiness(IClientService clientService)
	{
		_clientService = clientService;
	}

	public void Init(IFormOwner owner)
	{
		_owner = owner;
	}

	public void LoadConditions(Action<List<SearchConditionItemModel>> complete)
	{
		ILoading loading = MauBieuIoc.Kernel.Get<ILoading>(new IParameter[0]).Init(_owner);
		loading.DoWork += delegate(object loadingSender, DoWorkEventArgs eLoading)
		{
			List<SearchConditionItemModel> searchConditions = _clientService.GetSearchConditions(null);
			eLoading.Result = searchConditions;
		};
		loading.RunWorkerCompleted += delegate(object loadingSender, RunWorkerCompletedEventArgs eLoading)
		{
			List<SearchConditionItemModel> obj = eLoading.Result as List<SearchConditionItemModel>;
			complete?.Invoke(obj);
		};
		loading.RunWorkerAsync();
	}

	public void SearchClients(UserModel user, SearchModel searchModel, Action<ResponseModel<DataPaging<SearchResultModel>>> complete)
	{
		ILoading loading = MauBieuIoc.Kernel.Get<ILoading>(new IParameter[0]).Init(_owner);
		loading.DoWork += delegate(object loadingSender, DoWorkEventArgs eLoading)
		{
			ResponseModel<DataPaging<SearchResultModel>> result = _clientService.SearchClient(user, searchModel, null);
			eLoading.Result = result;
		};
		loading.RunWorkerCompleted += delegate(object loadingSender, RunWorkerCompletedEventArgs eLoading)
		{
			complete?.Invoke(eLoading.Result as ResponseModel<DataPaging<SearchResultModel>>);
		};
		loading.RunWorkerAsync();
	}

	public void SearchDoubleClients(UserModel user, SearchModel searchModel, Action<ResponseModel<DataPaging<SearchResultModel>>> complete)
	{
		ILoading loading = new Loading().Init(_owner);
		loading.DoWork += delegate(object loadingSender, DoWorkEventArgs eLoading)
		{
			ResponseModel<DataPaging<SearchResultModel>> result = _clientService.DoubleClientsSearch(user, searchModel);
			eLoading.Result = result;
		};
		loading.RunWorkerCompleted += delegate(object loadingSender, RunWorkerCompletedEventArgs eLoading)
		{
			ResponseModel<DataPaging<SearchResultModel>> obj = eLoading.Result as ResponseModel<DataPaging<SearchResultModel>>;
			complete?.Invoke(obj);
		};
		loading.RunWorkerAsync();
	}

	public void GetSuggestAttributes(UserModel user, Action<string[]> complete)
	{
		ILoading loading = MauBieuIoc.Kernel.Get<ILoading>(new IParameter[0]).Init(_owner);
		loading.DoWork += delegate(object loadingSender, DoWorkEventArgs eLoading)
		{
			eLoading.Result = _clientService.GetSuggestAttributes(user);
		};
		loading.RunWorkerCompleted += delegate(object loadingSender, RunWorkerCompletedEventArgs eLoading)
		{
			string[] obj = eLoading.Result as string[];
			complete?.Invoke(obj);
		};
		loading.RunWorkerAsync();
	}

	public void CreateAttributeSearch(UserModel user, CreateAttributeSearchModel model, Action complete)
	{
		ILoading loading = MauBieuIoc.Kernel.Get<ILoading>(new IParameter[0]).Init(_owner);
		loading.DoWork += delegate(object loadingSender, DoWorkEventArgs eLoading)
		{
			ResponseModel responseModel = new ResponseModel();
			responseModel = _clientService.CreateAttributeSearch(user, model);
			eLoading.Result = responseModel;
		};
		loading.RunWorkerCompleted += delegate(object loadingSender, RunWorkerCompletedEventArgs eLoading)
		{
			ResponseModel responseModel2 = eLoading.Result as ResponseModel;
			if (responseModel2.Status == Status.Success)
			{
				complete?.Invoke();
			}
			else
			{
				//ShowMessage?.Invoke(responseModel2.Message);
				//UIMessageBox.Show(responseModel2.Message, Res_Warning.ErrorTitle, UIStyle.Red, UIMessageBoxButtons.OK);
                FormEx.ShowWarningDialog2(_owner as Form, Res_Warning.ErrorTitle, responseModel2.Message);
            }
		};
		loading.RunWorkerAsync();
	}

	public void GetAttributeSearchs(UserModel user, Action<IEnumerable<ClientAttributeSearchViewModel>> complete)
	{
		ILoading loading = MauBieuIoc.Kernel.Get<ILoading>(new IParameter[0]).Init(_owner);
		loading.DoWork += delegate(object loadingSender, DoWorkEventArgs eLoading)
		{
			IEnumerable<ClientAttributeSearchViewModel> attributeSearchs = _clientService.GetAttributeSearchs(user);
			eLoading.Result = attributeSearchs;
		};
		loading.RunWorkerCompleted += delegate(object loadingSender, RunWorkerCompletedEventArgs eLoading)
		{
			if (eLoading.Result is IEnumerable<ClientAttributeSearchViewModel> obj)
			{
				complete?.Invoke(obj);
			}
		};
		loading.RunWorkerAsync();
	}

	public void GetUpdateAttributeSearch(UserModel user, Guid id, Action<ResponseModel<EditAttributeSearchModel>> complete)
	{
		ILoading loading = MauBieuIoc.Kernel.Get<ILoading>(new IParameter[0]).Init(_owner);
		loading.DoWork += delegate(object loadingSender, DoWorkEventArgs eLoading)
		{
			ResponseModel<EditAttributeSearchModel> responseModel = new ResponseModel<EditAttributeSearchModel>();
			responseModel = _clientService.GetUpdateAttributeSearch(user, id);
			eLoading.Result = responseModel;
		};
		loading.RunWorkerCompleted += delegate(object loadingSender, RunWorkerCompletedEventArgs eLoading)
		{
			ResponseModel<EditAttributeSearchModel> responseModel2 = eLoading.Result as ResponseModel<EditAttributeSearchModel>;
			if (responseModel2.Status != Status.Success)
			{
				//ShowMessage?.Invoke(responseModel2.Message);
                FormEx.ShowWarningDialog2(_owner as Form, Res_Warning.ErrorTitle, responseModel2.Message);
            }
			else
			{
				complete?.Invoke(responseModel2);
			}
		};
		loading.RunWorkerAsync();
	}

	public void UpdateAttributeSearch(UserModel user, EditAttributeSearchModel attributeUpdate, Action complete)
	{
		ILoading loading = MauBieuIoc.Kernel.Get<ILoading>(new IParameter[0]).Init(_owner);
		loading.DoWork += delegate(object loadingSender, DoWorkEventArgs eLoading)
		{
			ResponseModel responseModel = new ResponseModel();
			responseModel = _clientService.UpdateAttributeSearch(user, attributeUpdate);
			eLoading.Result = responseModel;
		};
		loading.RunWorkerCompleted += delegate(object loadingSender, RunWorkerCompletedEventArgs eLoading)
		{
			ResponseModel responseModel2 = eLoading.Result as ResponseModel;
			if (responseModel2.Status != Status.Success)
			{
				//ShowMessage?.Invoke(responseModel2.Message);
                FormEx.ShowWarningDialog2(_owner as Form, Res_Warning.ErrorTitle, responseModel2.Message);
            }
			else
			{
				complete?.Invoke();
			}
		};
		loading.RunWorkerAsync();
	}

	public void DeleteAttributeSearch(UserModel user, IEnumerable<Guid> ids, Action complete)
	{
		ILoading loading = MauBieuIoc.Kernel.Get<ILoading>(new IParameter[0]).Init(_owner);
		loading.DoWork += delegate(object loadingSender, DoWorkEventArgs eLoading)
		{
			ResponseModel responseModel = new ResponseModel();
			responseModel = _clientService.DeleteAttributeSearch(user, ids);
			eLoading.Result = responseModel;
		};
		loading.RunWorkerCompleted += delegate(object loadingSender, RunWorkerCompletedEventArgs eLoading)
		{
			ResponseModel responseModel2 = eLoading.Result as ResponseModel;
			if (responseModel2.Status != Status.Success)
			{
				ShowMessage?.Invoke(responseModel2.Message);
			}
			else
			{
				complete?.Invoke();
			}
		};
		loading.RunWorkerAsync();
	}

	public int GetCountCustomer(UserModel user)
	{
		return _clientService.GetCountCustomer(user);
	}

	public void DeleteClients(UserModel user, List<Guid> clientIds, Action<ResponseModel> complete)
	{
		ILoading loading = MauBieuIoc.Kernel.Get<ILoading>(new IParameter[0]).Init(_owner);
		loading.DoWork += delegate(object loadingSender, DoWorkEventArgs eLoading)
		{
			ResponseModel result = _clientService.DeleteClientInfo(user, clientIds);
			eLoading.Result = result;
		};
		loading.RunWorkerCompleted += delegate(object loadingSender, RunWorkerCompletedEventArgs eLoading)
		{
			complete?.Invoke(eLoading.Result as ResponseModel);
		};
		loading.RunWorkerAsync();
	}

	public void GetAllAttributeEdit(UserModel user, string keyword, Action<List<ClientAttributeEditViewModel>> complete)
	{
		ILoading loading = MauBieuIoc.Kernel.Get<ILoading>(new IParameter[0]).Init(_owner);
		loading.DoWork += delegate(object loadingSender, DoWorkEventArgs eLoading)
		{
			List<ClientAttributeEditViewModel> allAttributeEdit = _clientService.GetAllAttributeEdit(user, keyword);
			eLoading.Result = allAttributeEdit;
		};
		loading.RunWorkerCompleted += delegate(object loadingSender, RunWorkerCompletedEventArgs eLoading)
		{
			complete?.Invoke(eLoading.Result as List<ClientAttributeEditViewModel>);
		};
		loading.RunWorkerAsync();
	}

	public void ProcessReplacement(UserModel user, List<Guid> ids, PropReplacementModel changeModel, Action<ResponseModel<List<Guid>>> complete, Action<string> report)
	{
		_isRuning = true;
		_loading = MauBieuIoc.Kernel.Get<ILoading>(new IParameter[0]).Init(_owner);
		ResponseModel<List<Guid>> response = new ResponseModel<List<Guid>>();
		_loading.DoWork += delegate(object loadingSender, DoWorkEventArgs eLoading)
		{
			response = _clientService.ChangeAttribute(user, ids, changeModel, _loading);
			eLoading.Result = response;
		};
		_loading.RunWorkerCompleted += delegate(object loadingSender, RunWorkerCompletedEventArgs eLoading)
		{
			complete?.Invoke(eLoading.Result as ResponseModel<List<Guid>>);
			_isRuning = false;
			_loading.Dispose();
		};
		_loading.ProgressChanged += delegate(object loadingSender, ProgressChangedEventArgs eLoading)
		{
			string obj = eLoading.UserState as string;
			report?.Invoke(obj);
		};
		_loading.RunWorkerAsync();
	}

	public void GetAssetCategories(UserModel user, Action<List<DropdownListAssetCategory>> complete)
	{
		ILoading loading = MauBieuIoc.Kernel.Get<ILoading>(new IParameter[0]).Init(_owner);
		List<DropdownListAssetCategory> response = new List<DropdownListAssetCategory>();
		loading.DoWork += delegate(object loadingSender, DoWorkEventArgs eLoading)
		{
			response = _clientService.GetAssetCategories(user);
			eLoading.Result = response;
		};
		loading.RunWorkerCompleted += delegate(object loadingSender, RunWorkerCompletedEventArgs eLoading)
		{
			complete?.Invoke(eLoading.Result as List<DropdownListAssetCategory>);
		};
		loading.RunWorkerAsync();
	}

	public void ProcessReplacementAsset(UserModel user, List<Guid> ids, Guid cbAssetCategory, PropReplacementModel changeModel, Action<ResponseModel<List<Guid>>> complete, Action<string> report)
	{
		_loading = MauBieuIoc.Kernel.Get<ILoading>(new IParameter[0]).Init(_owner);
		ResponseModel<List<Guid>> response = new ResponseModel<List<Guid>>();
		_loading.DoWork += delegate(object loadingSender, DoWorkEventArgs eLoading)
		{
			response = _clientService.ChangeAssetAttribute(user, ids, cbAssetCategory, changeModel, complete, _loading);
			eLoading.Result = response;
		};
		_loading.RunWorkerCompleted += delegate(object loadingSender, RunWorkerCompletedEventArgs eLoading)
		{
			complete?.Invoke(eLoading.Result as ResponseModel<List<Guid>>);
		};
		_loading.ProgressChanged += delegate(object loadingSender, ProgressChangedEventArgs eLoading)
		{
			string obj = eLoading.UserState as string;
			report?.Invoke(obj);
		};
		_loading.RunWorkerAsync();
	}

	public void GetAllClientAttributeEdit(UserModel user, string keyword, Action<List<ClientInfoAttributeReplace>> complete)
	{
		ILoading loading = MauBieuIoc.Kernel.Get<ILoading>(new IParameter[0]).Init(_owner);
		List<ClientInfoAttributeReplace> response = new List<ClientInfoAttributeReplace>();
		loading.DoWork += delegate(object loadingSender, DoWorkEventArgs eLoading)
		{
			response = _clientService.GetAllClientAttributeEdit(user, keyword);
			eLoading.Result = response;
		};
		loading.RunWorkerCompleted += delegate(object loadingSender, RunWorkerCompletedEventArgs eLoading)
		{
			complete?.Invoke(eLoading.Result as List<ClientInfoAttributeReplace>);
		};
		loading.RunWorkerAsync();
	}

	public void ChangeClientAttributeForAll(UserModel user, string oldText, string newText, Action<ResponseModel> complete, Action<string> report)
	{
		_isRuning = true;
		_loading = MauBieuIoc.Kernel.Get<ILoading>(new IParameter[0]).Init(_owner);
		ResponseModel response = new ResponseModel();
		_loading.DoWork += delegate(object loadingSender, DoWorkEventArgs eLoading)
		{
			response = _clientService.ChangeClientAttributeForAll(user, oldText, newText);
			eLoading.Result = response;
		};
		_loading.RunWorkerCompleted += delegate(object loadingSender, RunWorkerCompletedEventArgs eLoading)
		{
			complete?.Invoke(eLoading.Result as ResponseModel);
			_isRuning = false;
		};
		_loading.ProgressChanged += delegate(object loadingSender, ProgressChangedEventArgs eLoading)
		{
			string obj = eLoading.UserState as string;
			report?.Invoke(obj);
		};
		_loading.RunWorkerAsync();
	}

	public void ChangeClientAttribute(UserModel user, List<Guid> ids, string oldText, string newText, Action<ResponseModel<List<Guid>>> complete, Action<string> report)
	{
		_isRuning = true;
		_loading = MauBieuIoc.Kernel.Get<ILoading>(new IParameter[0]).Init(_owner);
		ResponseModel<List<Guid>> response = new ResponseModel<List<Guid>>();
		_loading.DoWork += delegate(object loadingSender, DoWorkEventArgs eLoading)
		{
			response = _clientService.ChangeClientAttribute(user, ids, oldText, newText);
			eLoading.Result = response;
		};
		_loading.RunWorkerCompleted += delegate(object loadingSender, RunWorkerCompletedEventArgs eLoading)
		{
			complete?.Invoke(eLoading.Result as ResponseModel<List<Guid>>);
			_isRuning = false;
		};
		_loading.ProgressChanged += delegate(object loadingSender, ProgressChangedEventArgs eLoading)
		{
			string obj = eLoading.UserState as string;
			report?.Invoke(obj);
		};
		_loading.RunWorkerAsync();
	}

	public void GetAssetAttributeReplace(UserModel user, Guid selectGroup, string keyword, Action<List<ClientAssetAttributeReplace>> complete)
	{
		_loading = MauBieuIoc.Kernel.Get<ILoading>(new IParameter[0]).Init(_owner);
		List<ClientAssetAttributeReplace> response = new List<ClientAssetAttributeReplace>();
		_loading.DoWork += delegate(object loadingSender, DoWorkEventArgs eLoading)
		{
			response = _clientService.GetAssetAttributeReplace(user, selectGroup, keyword);
			eLoading.Result = response;
		};
		_loading.RunWorkerCompleted += delegate(object loadingSender, RunWorkerCompletedEventArgs eLoading)
		{
			complete?.Invoke(eLoading.Result as List<ClientAssetAttributeReplace>);
		};
		_loading.RunWorkerAsync();
	}

	public void Stop()
	{
		_isRuning = false;
		if (_loading != null)
		{
			_loading.CancelAsync();
		}
	}

	public bool IsRuning()
	{
		return _isRuning;
	}

	public void GetAllClientId(UserModel user, Action<int, int> report, Action<IEnumerable<Guid>> response)
	{
		_loading = MauBieuIoc.Kernel.Get<ILoading>(new IParameter[0]).Init(_owner);
		IEnumerable<Guid> data;
		_loading.DoWork += delegate(object loadingSender, DoWorkEventArgs eLoading)
		{
			data = _clientService.GetAllClientId(user);
			eLoading.Result = data;
		};
		_loading.RunWorkerCompleted += delegate(object loadingSender, RunWorkerCompletedEventArgs eLoading)
		{
			response?.Invoke(eLoading.Result as List<Guid>);
		};
		_loading.RunWorkerAsync();
	}
}
