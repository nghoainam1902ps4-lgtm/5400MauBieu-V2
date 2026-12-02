using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using Ninject;
using Ninject.Parameters;
using Models.Enums;
using Models.Helpers;
using Models.Interfaces.Core;
using Models.Interfaces.Utility;
using Models.Models.Core;
using Models.Models.Template;
using Models.Models.Utility;
using Models.ResourceFiles.Utility;

namespace BUS.Tienich;

public class UtilityReplacementBusiness : IUtilityReplacementBusiness
{
	private bool _isRuning;

	private ILoading _loading;

	private IFormOwner _owner;

	private IUtilityService _service;

	public UtilityReplacementBusiness(IUtilityService utilityService)
	{
		_service = utilityService;
	}

	public void Init(IFormOwner owner)
	{
		_owner = owner;
	}

	public List<TemplateGroupListItemModel> GetGroups(UserModel user)
	{
		return _service.GetGroups(user);
	}

	public List<CategoryListItemModel> GetCategories(UserModel user, Guid groupId)
	{
		return _service.GetCategories(user, groupId);
	}

	public List<FolderListItemModel> GetFolders(UserModel user, Guid groupId, Guid categoryId)
	{
		return _service.GetFolders(user, groupId, categoryId);
	}

	public void Preview(UserModel user, TemplateGroupListItemModel group, CategoryListItemModel category, FolderListItemModel folder, string textSearch, Action<Replacement_PreviewModel> report, Action<ResponseModel> complete)
	{
		_isRuning = true;
		Guid? groupId = group?.Id;
		Guid? categoryId = category?.Id;
		Guid? folderId = folder?.Id;
		_loading = MauBieuIoc.Kernel.Get<ILoading>(new IParameter[0]).Init(_owner);
		_loading.DoWork += delegate(object loadingSender, DoWorkEventArgs eLoading)
		{
			ResponseModel responseModel = new ResponseModel();
			if (!string.IsNullOrEmpty(textSearch))
			{
				IEnumerable<string> replacementFileIds = _service.GetReplacementFileIds(user, groupId, categoryId, folderId);
				int totalCount = replacementFileIds.Count();
				int num = 0;
				int num2 = 0;
				foreach (string item in replacementFileIds)
				{
					if (_loading.CancellationPending)
					{
						break;
					}
					Replacement_PreviewModel replacement_PreviewModel = _service.SearchText(user, groupId, categoryId, folderId, item, textSearch);
					if (replacement_PreviewModel != null && replacement_PreviewModel.Count > 0)
					{
						num++;
					}
					else
					{
						replacement_PreviewModel = new Replacement_PreviewModel();
					}
					replacement_PreviewModel.TotalCount = totalCount;
					replacement_PreviewModel.TotalFindCount = num;
					replacement_PreviewModel.ProgressCount = num2++;
					_loading.ReportProgress(num, replacement_PreviewModel);
				}
				responseModel.Status = Status.Success;
			}
			else
			{
				responseModel.Status = Status.Fail;
				responseModel.Message = UtilityRes.ReplaceAttribute_NoTextSearch;
			}
			eLoading.Result = responseModel;
		};
		_loading.ProgressChanged += delegate(object loadingSender, ProgressChangedEventArgs eLoading)
		{
			Replacement_PreviewModel obj = eLoading.UserState as Replacement_PreviewModel;
			report?.Invoke(obj);
		};
		_loading.RunWorkerCompleted += delegate(object loadingSender, RunWorkerCompletedEventArgs eLoading)
		{
			ResponseModel obj2 = eLoading.Result as ResponseModel;
			_isRuning = false;
			complete?.Invoke(obj2);
			_loading.Dispose();
		};
		_loading.RunWorkerAsync();
	}

	public void ProcessReplacement(UserModel user, List<string> ids, string oldText, string newText, Action<Replacement_ItemInfoModel> report, Action<ResponseModel> complete)
	{
		_isRuning = true;
		_loading = MauBieuIoc.Kernel.Get<ILoading>(new IParameter[0]);
		_loading.DoWork += delegate(object loadingSender, DoWorkEventArgs eLoading)
		{
			ResponseModel responseModel = new ResponseModel();
			if (!string.IsNullOrEmpty(oldText))
			{
				if (ids.Count > 0)
				{
					for (int i = 0; i < ids.Count; i++)
					{
						if (_loading.CancellationPending)
						{
							break;
						}
						_service.ReplaceText(user, ids[i], oldText, newText);
						_loading.ReportProgress(0, new Replacement_ItemInfoModel
						{
							RowIndex = i,
							TotalRows = ids.Count
						});
					}
					responseModel.Status = Status.Success;
				}
				else
				{
					responseModel.Status = Status.Fail;
					responseModel.Message = UtilityRes.NotFileSelected;
				}
			}
			else
			{
				responseModel.Status = Status.Fail;
				responseModel.Message = UtilityRes.ReplaceAttribute_NoTextSearch;
			}
			eLoading.Result = responseModel;
		};
		_loading.ProgressChanged += delegate(object loadingSender, ProgressChangedEventArgs eLoading)
		{
			Replacement_ItemInfoModel obj = eLoading.UserState as Replacement_ItemInfoModel;
			report?.Invoke(obj);
		};
		_loading.RunWorkerCompleted += delegate(object loadingSender, RunWorkerCompletedEventArgs eLoading)
		{
			ResponseModel obj2 = eLoading.Result as ResponseModel;
			_isRuning = false;
			complete?.Invoke(obj2);
			_loading.Dispose();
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
}
