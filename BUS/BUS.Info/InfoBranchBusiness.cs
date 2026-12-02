using System;
using System.Collections.Generic;
using System.ComponentModel;
using Ninject;
using Ninject.Parameters;
using Models.Enums;
using Models.Helpers;
using Models.Interfaces.Core;
using Models.Interfaces.Info;
using Models.Models.Core;
using Models.Models.Info;
using Models.Models.User;

namespace BUS.Info;

public class InfoBranchBusiness : IInfoBranchBusiness
{
	private IFormOwner _owner;

	private IInfoService _service;

	public InfoBranchBusiness(IInfoService service)
	{
		_service = service;
	}

	public void Init(IFormOwner owner)
	{
		_owner = owner;
	}

	public void LoadData(UserModel user, int siteId, Action<ResponseModel<List<InfoBranchModel>>> complete)
	{
		ILoading loading = MauBieuIoc.Kernel.Get<ILoading>(new IParameter[0]).Init(_owner);
		loading.DoWork += delegate(object loadingSender, DoWorkEventArgs eLoading)
		{
			ResponseModel<List<InfoBranchModel>> responseModel = new ResponseModel<List<InfoBranchModel>>
			{
				Data = new List<InfoBranchModel>()
			};
			List<InfoBranchModel> branchInfo = _service.GetBranchInfo(user, siteId);
			if (branchInfo != null)
			{
				responseModel.Status = Status.Success;
				responseModel.Data = branchInfo;
			}
			eLoading.Result = responseModel;
		};
		loading.RunWorkerCompleted += delegate(object loadingSender, RunWorkerCompletedEventArgs eLoading)
		{
			ResponseModel<List<InfoBranchModel>> obj = eLoading.Result as ResponseModel<List<InfoBranchModel>>;
			complete?.Invoke(obj);
		};
		loading.RunWorkerAsync();
	}

	public List<InfoSiteModel> GetSites(UserModel user)
	{
		return _service.GetSites(user);
	}

	public void CreateRefBranch(UserModel user, int siteId, InfoRefBranchCreateModel model, Action<ResponseModel> complete)
	{
		ILoading loading = MauBieuIoc.Kernel.Get<ILoading>(new IParameter[0]).Init(_owner);
		loading.DoWork += delegate(object loadingSender, DoWorkEventArgs eLoading)
		{
			ResponseModel result = _service.CreateRefBranch(user, siteId, model);
			eLoading.Result = result;
		};
		loading.RunWorkerCompleted += delegate(object loadingSender, RunWorkerCompletedEventArgs eLoading)
		{
			ResponseModel obj = eLoading.Result as ResponseModel;
			complete?.Invoke(obj);
		};
		loading.RunWorkerAsync();
	}

	public void DeleteRefBranchs(UserModel user, IEnumerable<Guid> ids, Action<ResponseModel> complete)
	{
		ILoading loading = MauBieuIoc.Kernel.Get<ILoading>(new IParameter[0]).Init(_owner);
		loading.DoWork += delegate(object loadingSender, DoWorkEventArgs eLoading)
		{
			ResponseModel result = new ResponseModel
			{
				Status = Status.Success
			};
			_service.DeleteRefBranch(user, ids);
			eLoading.Result = result;
		};
		loading.RunWorkerCompleted += delegate(object loadingSender, RunWorkerCompletedEventArgs eLoading)
		{
			ResponseModel obj = eLoading.Result as ResponseModel;
			complete?.Invoke(obj);
		};
		loading.RunWorkerAsync();
	}

	public void LoadUpdateRefBranch(UserModel user, Guid id, Action<InfoRefBranchEditModel> complete)
	{
		ILoading loading = MauBieuIoc.Kernel.Get<ILoading>(new IParameter[0]).Init(_owner);
		loading.DoWork += delegate(object loadingSender, DoWorkEventArgs eLoading)
		{
			InfoRefBranchEditModel updateRefBranch = _service.GetUpdateRefBranch(user, id);
			eLoading.Result = updateRefBranch;
		};
		loading.RunWorkerCompleted += delegate(object loadingSender, RunWorkerCompletedEventArgs eLoading)
		{
			InfoRefBranchEditModel obj = eLoading.Result as InfoRefBranchEditModel;
			complete?.Invoke(obj);
		};
		loading.RunWorkerAsync();
	}

	public void UpdateRefBranch(UserModel user, int siteId, InfoRefBranchEditModel model, Action<ResponseModel> complete)
	{
		ILoading loading = MauBieuIoc.Kernel.Get<ILoading>(new IParameter[0]).Init(_owner);
		loading.DoWork += delegate(object loadingSender, DoWorkEventArgs eLoading)
		{
			ResponseModel result = _service.UpdateRefBranch(user, siteId, model);
			eLoading.Result = result;
		};
		loading.RunWorkerCompleted += delegate(object loadingSender, RunWorkerCompletedEventArgs eLoading)
		{
			ResponseModel obj = eLoading.Result as ResponseModel;
			complete?.Invoke(obj);
		};
		loading.RunWorkerAsync();
	}

	public void UpdateBranch(UserModel user, InfoBranchUpdateItemModel model, Action<ResponseModel> complete)
	{
		ILoading loading = MauBieuIoc.Kernel.Get<ILoading>(new IParameter[0]).Init(_owner);
		loading.DoWork += delegate(object loadingSender, DoWorkEventArgs eLoading)
		{
			ResponseModel result = _service.UpdateBranchInfo(user, model);
			eLoading.Result = result;
		};
		loading.RunWorkerCompleted += delegate(object loadingSender, RunWorkerCompletedEventArgs eLoading)
		{
			ResponseModel obj = eLoading.Result as ResponseModel;
			complete?.Invoke(obj);
		};
		loading.RunWorkerAsync();
	}

	public void ImportRefBranch(UserModel user, int siteId, List<InfoRefObjectImportModel> models, Action<ResponseModel<int>> complete)
	{
		ILoading loading = MauBieuIoc.Kernel.Get<ILoading>(new IParameter[0]).Init(_owner);
		loading.DoWork += delegate(object loadingSender, DoWorkEventArgs eLoading)
		{
			eLoading.Result = _service.ImportRefBranch(user, siteId, models);
		};
		loading.RunWorkerCompleted += delegate(object loadingSender, RunWorkerCompletedEventArgs eLoading)
		{
			ResponseModel<int> obj = eLoading.Result as ResponseModel<int>;
			complete?.Invoke(obj);
		};
		loading.RunWorkerAsync();
	}
}
