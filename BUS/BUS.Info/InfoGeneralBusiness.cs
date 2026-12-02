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

namespace BUS.Info;

public class InfoGeneralBusiness : IInfoGeneralBusiness
{
	private IFormOwner _owner;

	private IInfoService _service;

	public InfoGeneralBusiness(IInfoService service)
	{
		_service = service;
	}

	public void Init(IFormOwner owner)
	{
		_owner = owner;
	}

	public void LoadData(UserModel user, Action<ResponseModel<List<InfoGeneralModel>>> complete)
	{
		ILoading loading = MauBieuIoc.Kernel.Get<ILoading>(new IParameter[0]).Init(_owner);
		loading.DoWork += delegate(object loadingSender, DoWorkEventArgs eLoading)
		{
			ResponseModel<List<InfoGeneralModel>> responseModel = new ResponseModel<List<InfoGeneralModel>>
			{
				Data = new List<InfoGeneralModel>()
			};
			List<InfoGeneralModel> generalInfo = _service.GetGeneralInfo(user);
			if (generalInfo != null)
			{
				responseModel.Data = generalInfo;
			}
			eLoading.Result = responseModel;
		};
		loading.RunWorkerCompleted += delegate(object loadingSender, RunWorkerCompletedEventArgs eLoading)
		{
			ResponseModel<List<InfoGeneralModel>> obj = eLoading.Result as ResponseModel<List<InfoGeneralModel>>;
			complete?.Invoke(obj);
		};
		loading.RunWorkerAsync();
	}

	public void CreateRefGeneral(UserModel user, InfoRefGeneralCreateModel model, Action<ResponseModel> complete)
	{
		ILoading loading = MauBieuIoc.Kernel.Get<ILoading>(new IParameter[0]).Init(_owner);
		loading.DoWork += delegate(object loadingSender, DoWorkEventArgs eLoading)
		{
			ResponseModel result = _service.CreateRefGeneral(user, model);
			eLoading.Result = result;
		};
		loading.RunWorkerCompleted += delegate(object loadingSender, RunWorkerCompletedEventArgs eLoading)
		{
			ResponseModel obj = eLoading.Result as ResponseModel;
			complete?.Invoke(obj);
		};
		loading.RunWorkerAsync();
	}

	public void DeleteRefGenerals(UserModel user, IEnumerable<Guid> ids, Action<ResponseModel> complete)
	{
		ILoading loading = MauBieuIoc.Kernel.Get<ILoading>(new IParameter[0]).Init(_owner);
		loading.DoWork += delegate(object loadingSender, DoWorkEventArgs eLoading)
		{
			ResponseModel result = new ResponseModel
			{
				Status = Status.Success
			};
			_service.DeleteRefGeneral(user, ids);
			eLoading.Result = result;
		};
		loading.RunWorkerCompleted += delegate(object loadingSender, RunWorkerCompletedEventArgs eLoading)
		{
			ResponseModel obj = eLoading.Result as ResponseModel;
			complete?.Invoke(obj);
		};
		loading.RunWorkerAsync();
	}

	public void LoadUpdateRefGeneral(UserModel user, Guid id, Action<InfoRefGeneralEditModel> complete)
	{
		ILoading loading = MauBieuIoc.Kernel.Get<ILoading>(new IParameter[0]).Init(_owner);
		loading.DoWork += delegate(object loadingSender, DoWorkEventArgs eLoading)
		{
			InfoRefGeneralEditModel updateRefGeneral = _service.GetUpdateRefGeneral(user, id);
			eLoading.Result = updateRefGeneral;
		};
		loading.RunWorkerCompleted += delegate(object loadingSender, RunWorkerCompletedEventArgs eLoading)
		{
			InfoRefGeneralEditModel obj = eLoading.Result as InfoRefGeneralEditModel;
			complete?.Invoke(obj);
		};
		loading.RunWorkerAsync();
	}

	public void UpdateRefGeneral(UserModel user, InfoRefGeneralEditModel model, Action<ResponseModel> complete)
	{
		ILoading loading = MauBieuIoc.Kernel.Get<ILoading>(new IParameter[0]).Init(_owner);
		loading.DoWork += delegate(object loadingSender, DoWorkEventArgs eLoading)
		{
			ResponseModel result = new ResponseModel
			{
				Status = Status.Success
			};
			_service.UpdateRefGeneral(user, model);
			eLoading.Result = result;
		};
		loading.RunWorkerCompleted += delegate(object loadingSender, RunWorkerCompletedEventArgs eLoading)
		{
			ResponseModel obj = eLoading.Result as ResponseModel;
			complete?.Invoke(obj);
		};
		loading.RunWorkerAsync();
	}

	public void UpdateGeneral(UserModel user, InfoGeneralUpdateItemModel model, Action<ResponseModel> complete)
	{
		ILoading loading = MauBieuIoc.Kernel.Get<ILoading>(new IParameter[0]).Init(_owner);
		loading.DoWork += delegate(object loadingSender, DoWorkEventArgs eLoading)
		{
			ResponseModel result = new ResponseModel
			{
				Status = Status.Success
			};
			_service.UpdateGeneralInfo(user, model);
			eLoading.Result = result;
		};
		loading.RunWorkerCompleted += delegate(object loadingSender, RunWorkerCompletedEventArgs eLoading)
		{
			ResponseModel obj = eLoading.Result as ResponseModel;
			complete?.Invoke(obj);
		};
		loading.RunWorkerAsync();
	}

	public void ImportRefGeneral(UserModel user, List<InfoGeneralModel> model, Action<ResponseModel<int>> complete)
	{
		ILoading loading = MauBieuIoc.Kernel.Get<ILoading>(new IParameter[0]).Init(_owner);
		loading.DoWork += delegate(object loadingSender, DoWorkEventArgs eLoading)
		{
			eLoading.Result = _service.ImportRefGeneral(user, model);
		};
		loading.RunWorkerCompleted += delegate(object loadingSender, RunWorkerCompletedEventArgs eLoading)
		{
			ResponseModel<int> obj = eLoading.Result as ResponseModel<int>;
			complete?.Invoke(obj);
		};
		loading.RunWorkerAsync();
	}
}
