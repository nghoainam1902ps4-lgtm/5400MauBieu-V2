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

public class InfoPersonalBusiness : IInfoPersonalBusiness
{
	private IFormOwner _owner;

	private IInfoService _service;

	public InfoPersonalBusiness(IInfoService service)
	{
		_service = service;
	}

	public void Init(IFormOwner owner)
	{
		_owner = owner;
	}

	public void LoadData(UserModel user, Action<ResponseModel<List<InfoPersonalModel>>> complete)
	{
		ILoading loading = MauBieuIoc.Kernel.Get<ILoading>(new IParameter[0]).Init(_owner);
		loading.DoWork += delegate(object loadingSender, DoWorkEventArgs eLoading)
		{
			ResponseModel<List<InfoPersonalModel>> responseModel = new ResponseModel<List<InfoPersonalModel>>
			{
				Data = new List<InfoPersonalModel>()
			};
			List<InfoPersonalModel> personalInfo = _service.GetPersonalInfo(user);
			if (personalInfo != null)
			{
				responseModel.Data = personalInfo;
			}
			eLoading.Result = responseModel;
		};
		loading.RunWorkerCompleted += delegate(object loadingSender, RunWorkerCompletedEventArgs eLoading)
		{
			ResponseModel<List<InfoPersonalModel>> obj = eLoading.Result as ResponseModel<List<InfoPersonalModel>>;
			complete?.Invoke(obj);
		};
		loading.RunWorkerAsync();
	}

	public void CreateRefPersonal(UserModel user, InfoRefPersonalCreateModel model, Action<ResponseModel> complete)
	{
		ILoading loading = MauBieuIoc.Kernel.Get<ILoading>(new IParameter[0]).Init(_owner);
		loading.DoWork += delegate(object loadingSender, DoWorkEventArgs eLoading)
		{
			ResponseModel result = _service.CreateRefPersonal(user, model);
			eLoading.Result = result;
		};
		loading.RunWorkerCompleted += delegate(object loadingSender, RunWorkerCompletedEventArgs eLoading)
		{
			ResponseModel obj = eLoading.Result as ResponseModel;
			complete?.Invoke(obj);
		};
		loading.RunWorkerAsync();
	}

	public void DeleteRefPersonals(UserModel user, IEnumerable<Guid> ids, Action<ResponseModel> complete)
	{
		ILoading loading = MauBieuIoc.Kernel.Get<ILoading>(new IParameter[0]).Init(_owner);
		loading.DoWork += delegate(object loadingSender, DoWorkEventArgs eLoading)
		{
			ResponseModel result = new ResponseModel
			{
				Status = Status.Success
			};
			_service.DeleteRefPersonal(user, ids);
			eLoading.Result = result;
		};
		loading.RunWorkerCompleted += delegate(object loadingSender, RunWorkerCompletedEventArgs eLoading)
		{
			ResponseModel obj = eLoading.Result as ResponseModel;
			complete?.Invoke(obj);
		};
		loading.RunWorkerAsync();
	}

	public void LoadUpdateRefPersonal(UserModel user, Guid id, Action<InfoRefPersonalEditModel> complete)
	{
		ILoading loading = MauBieuIoc.Kernel.Get<ILoading>(new IParameter[0]).Init(_owner);
		loading.DoWork += delegate(object loadingSender, DoWorkEventArgs eLoading)
		{
			InfoRefPersonalEditModel updateRefPersonal = _service.GetUpdateRefPersonal(user, id);
			eLoading.Result = updateRefPersonal;
		};
		loading.RunWorkerCompleted += delegate(object loadingSender, RunWorkerCompletedEventArgs eLoading)
		{
			InfoRefPersonalEditModel obj = eLoading.Result as InfoRefPersonalEditModel;
			complete?.Invoke(obj);
		};
		loading.RunWorkerAsync();
	}

	public void UpdateRefPersonal(UserModel user, InfoRefPersonalEditModel model, Action<ResponseModel> complete)
	{
		ILoading loading = MauBieuIoc.Kernel.Get<ILoading>(new IParameter[0]).Init(_owner);
		loading.DoWork += delegate(object loadingSender, DoWorkEventArgs eLoading)
		{
			ResponseModel result = new ResponseModel
			{
				Status = Status.Success
			};
			_service.UpdateRefPersonal(user, model);
			eLoading.Result = result;
		};
		loading.RunWorkerCompleted += delegate(object loadingSender, RunWorkerCompletedEventArgs eLoading)
		{
			ResponseModel obj = eLoading.Result as ResponseModel;
			complete?.Invoke(obj);
		};
		loading.RunWorkerAsync();
	}

	public void UpdatePersonal(UserModel user, InfoPersonalUpdateItemModel model, Action<ResponseModel> complete)
	{
		ILoading loading = MauBieuIoc.Kernel.Get<ILoading>(new IParameter[0]).Init(_owner);
		loading.DoWork += delegate(object loadingSender, DoWorkEventArgs eLoading)
		{
			ResponseModel result = new ResponseModel
			{
				Status = Status.Success
			};
			_service.UpdatePersonalInfo(user, model);
			eLoading.Result = result;
		};
		loading.RunWorkerCompleted += delegate(object loadingSender, RunWorkerCompletedEventArgs eLoading)
		{
			ResponseModel obj = eLoading.Result as ResponseModel;
			complete?.Invoke(obj);
		};
		loading.RunWorkerAsync();
	}

	public void ImportRefPersonal(UserModel user, List<InfoPersonalModel> model, Action<ResponseModel<int>> complete)
	{
		ILoading loading = MauBieuIoc.Kernel.Get<ILoading>(new IParameter[0]).Init(_owner);
		loading.DoWork += delegate(object loadingSender, DoWorkEventArgs eLoading)
		{
			eLoading.Result = _service.ImportRefPersonal(user, model);
		};
		loading.RunWorkerCompleted += delegate(object loadingSender, RunWorkerCompletedEventArgs eLoading)
		{
			ResponseModel<int> obj = eLoading.Result as ResponseModel<int>;
			complete?.Invoke(obj);
		};
		loading.RunWorkerAsync();
	}
}
