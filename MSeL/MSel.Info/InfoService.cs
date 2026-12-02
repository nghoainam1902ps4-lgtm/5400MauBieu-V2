using System;
using System.Collections.Generic;
using Models.Enums;
using Models.Helpers;
using Models.Interfaces.Info;
using Models.Models.Core;
using Models.Models.Info;
using Models.Models.User;

namespace MSel.Info;

public class InfoService : SecurityService, IInfoService
{
	private IInfoRepository _infoRepository;

	public InfoService(IInfoRepository infoRepository)
	{
		_infoRepository = infoRepository;
	}

	public List<InfoRefBranchListItemModel> GetRefBranches(UserModel user)
	{
		return _infoRepository.GetRefBranches(user);
	}

	public ResponseModel CreateRefBranch(UserModel user, int siteId, InfoRefBranchCreateModel model)
	{
		ResponseModel responseModel = new ResponseModel();
		ValidationResult validationResult = ValidateHelper.Validate(model);
		if (validationResult.IsValid)
		{
			responseModel = _infoRepository.CreateRefBranch(user, siteId, model);
		}
		else
		{
			responseModel.Status = Status.Fail;
			responseModel.Message = validationResult.ErrorMessage;
		}
		return responseModel;
	}

	public ResponseModel CopyRefBranch(UserModel user, IEnumerable<Guid> guids, int fromSite, int toSite)
	{
		return _infoRepository.CopyRefBranch(user, guids, fromSite, toSite);
	}

	public InfoRefBranchEditModel GetUpdateRefBranch(UserModel user, Guid refBranchId)
	{
		return _infoRepository.GetUpdateRefBranch(user, refBranchId);
	}

	public ResponseModel UpdateRefBranch(UserModel user, int siteId, InfoRefBranchEditModel model)
	{
		ResponseModel responseModel = new ResponseModel();
		ValidationResult validationResult = ValidateHelper.Validate(model);
		if (validationResult.IsValid)
		{
			responseModel = _infoRepository.UpdateRefBranch(user, siteId, model);
		}
		else
		{
			responseModel.Status = Status.Fail;
			responseModel.Message = validationResult.ErrorMessage;
		}
		return responseModel;
	}

	public ResponseModel<int> ImportRefBranch(UserModel user, int siteId, List<InfoRefObjectImportModel> models)
	{
		return _infoRepository.ImportRefBranch(user, siteId, models);
	}

	public ResponseModel DeleteRefBranch(UserModel user, IEnumerable<Guid> refBranchIds)
	{
		return _infoRepository.DeleteRefBranch(user, refBranchIds);
	}

	public List<InfoRefGeneralListItemModel> GetRefGenerals(UserModel user)
	{
		return _infoRepository.GetRefGenerals(user);
	}

	public ResponseModel CreateRefGeneral(UserModel user, InfoRefGeneralCreateModel model)
	{
		ResponseModel responseModel = new ResponseModel();
		ValidationResult validationResult = ValidateHelper.Validate(model);
		if (validationResult.IsValid)
		{
			responseModel = _infoRepository.CreateRefGeneral(user, model);
		}
		else
		{
			responseModel.Status = Status.Fail;
			responseModel.Message = validationResult.ErrorMessage;
		}
		return responseModel;
	}

	public InfoRefGeneralEditModel GetUpdateRefGeneral(UserModel user, Guid refGeneralId)
	{
		return _infoRepository.GetUpdateRefGeneral(user, refGeneralId);
	}

	public ResponseModel UpdateRefGeneral(UserModel user, InfoRefGeneralEditModel model)
	{
		ResponseModel responseModel = new ResponseModel();
		ValidationResult validationResult = ValidateHelper.Validate(model);
		if (validationResult.IsValid)
		{
			responseModel = _infoRepository.UpdateRefGeneral(user, model);
		}
		else
		{
			responseModel.Status = Status.Fail;
			responseModel.Message = validationResult.ErrorMessage;
		}
		return responseModel;
	}

	public ResponseModel<int> ImportRefGeneral(UserModel user, List<InfoGeneralModel> model)
	{
		return _infoRepository.ImportRefGeneral(user, model);
	}

	public ResponseModel DeleteRefGeneral(UserModel user, IEnumerable<Guid> refGeneralIds)
	{
		return _infoRepository.DeleteRefGeneral(user, refGeneralIds);
	}

	public List<InfoRefPersonalListItemModel> GetRefPersonals(UserModel user)
	{
		return _infoRepository.GetRefPersonals(user);
	}

	public ResponseModel CreateRefPersonal(UserModel user, InfoRefPersonalCreateModel model)
	{
		ResponseModel responseModel = new ResponseModel();
		ValidationResult validationResult = ValidateHelper.Validate(model);
		if (validationResult.IsValid)
		{
			responseModel = _infoRepository.CreateRefPersonal(user, model);
		}
		else
		{
			responseModel.Status = Status.Fail;
			responseModel.Message = validationResult.ErrorMessage;
		}
		return responseModel;
	}

	public InfoRefPersonalEditModel GetUpdateRefPersonal(UserModel user, Guid refPersonalId)
	{
		return _infoRepository.GetUpdateRefPersonal(user, refPersonalId);
	}

	public ResponseModel<int> ImportRefPersonal(UserModel user, List<InfoPersonalModel> model)
	{
		return _infoRepository.ImportRefPersonal(user, model);
	}

	public ResponseModel UpdateRefPersonal(UserModel user, InfoRefPersonalEditModel model)
	{
		ResponseModel responseModel = new ResponseModel();
		ValidationResult validationResult = ValidateHelper.Validate(model);
		if (validationResult.IsValid)
		{
			responseModel = _infoRepository.UpdateRefPersonal(user, model);
		}
		else
		{
			responseModel.Status = Status.Fail;
			responseModel.Message = validationResult.ErrorMessage;
		}
		return responseModel;
	}

	public ResponseModel DeleteRefPersonal(UserModel user, IEnumerable<Guid> refPersonalIds)
	{
		return _infoRepository.DeleteRefPersonal(user, refPersonalIds);
	}

	public List<InfoBranchModel> GetBranchInfo(UserModel user, int siteId)
	{
		return _infoRepository.GetBranchInfo(user, siteId);
	}

	public ResponseModel UpdateBranchInfos(UserModel user, List<InfoBranchUpdateItemModel> list)
	{
		return _infoRepository.UpdateBranchInfos(user, list);
	}

	public ResponseModel UpdateBranchInfo(UserModel user, InfoBranchUpdateItemModel model)
	{
		return _infoRepository.UpdateBranchInfo(user, model);
	}

	public List<InfoGeneralModel> GetGeneralInfo(UserModel user)
	{
		return _infoRepository.GetGeneralInfo(user);
	}

	public ResponseModel UpdateGeneralInfo(UserModel user, List<InfoGeneralUpdateItemModel> list)
	{
		return _infoRepository.UpdateGeneralInfo(user, list);
	}

	public ResponseModel UpdateGeneralInfo(UserModel user, InfoGeneralUpdateItemModel model)
	{
		return _infoRepository.UpdateGeneralInfo(user, model);
	}

	public List<InfoPersonalModel> GetPersonalInfo(UserModel user)
	{
		return _infoRepository.GetPersonalInfo(user);
	}

	public ResponseModel UpdatePersonalInfo(UserModel user, InfoPersonalUpdateItemModel model)
	{
		return _infoRepository.UpdatePersonalInfo(user, model);
	}

	public ResponseModel UpdatePersonalInfo(UserModel user, List<InfoPersonalUpdateItemModel> list)
	{
		return _infoRepository.UpdatePersonalInfo(user, list);
	}

	public List<InfoSiteModel> GetSites(UserModel user)
	{
		return _infoRepository.GetSites(user);
	}

	public int GetSiteIDX(UserModel user)
	{
		return _infoRepository.GetSiteIDX(user);
	}

	public ResponseModel InsertSite(UserModel user, InfoSiteModel model)
	{
		return _infoRepository.InsertSite(user, model);
	}

	public ResponseModel UpdateSite(UserModel user, InfoSiteModel moldel)
	{
		return _infoRepository.UpdateSite(user, moldel);
	}

	public ResponseModel DeleteSite(UserModel user, InfoSiteModel model)
	{
		return _infoRepository.DeleteSite(user, model);
	}
}
