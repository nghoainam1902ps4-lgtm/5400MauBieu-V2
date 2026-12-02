using System;
using System.Collections.Generic;
using Models.Models.Core;
using Models.Models.Info;
using Models.Models.User;

namespace Models.Interfaces.Info;

public interface IInfoRepository
{
	List<InfoRefBranchListItemModel> GetRefBranches(UserModel user);

	ResponseModel CreateRefBranch(UserModel user, int siteId, InfoRefBranchCreateModel model);

	ResponseModel CopyRefBranch(UserModel user, IEnumerable<Guid> guids, int fromSite, int toSite);

	InfoRefBranchEditModel GetUpdateRefBranch(UserModel user, Guid refBranchId);

	ResponseModel UpdateRefBranch(UserModel user, int siteId, InfoRefBranchEditModel model);

	ResponseModel<int> ImportRefBranch(UserModel user, int siteId, List<InfoRefObjectImportModel> models);

	ResponseModel DeleteRefBranch(UserModel user, IEnumerable<Guid> refBranchIds);

	List<InfoRefGeneralListItemModel> GetRefGenerals(UserModel user);

	ResponseModel CreateRefGeneral(UserModel user, InfoRefGeneralCreateModel model);

	InfoRefGeneralEditModel GetUpdateRefGeneral(UserModel user, Guid refGeneralId);

	ResponseModel UpdateRefGeneral(UserModel user, InfoRefGeneralEditModel model);

	ResponseModel<int> ImportRefGeneral(UserModel user, List<InfoGeneralModel> model);

	ResponseModel DeleteRefGeneral(UserModel user, IEnumerable<Guid> refGeneralIds);

	List<InfoRefPersonalListItemModel> GetRefPersonals(UserModel user);

	ResponseModel CreateRefPersonal(UserModel user, InfoRefPersonalCreateModel model);

	InfoRefPersonalEditModel GetUpdateRefPersonal(UserModel user, Guid refPersonalId);

	ResponseModel UpdateRefPersonal(UserModel user, InfoRefPersonalEditModel model);

	ResponseModel DeleteRefPersonal(UserModel user, IEnumerable<Guid> refPersonalIds);

	ResponseModel<int> ImportRefPersonal(UserModel user, List<InfoPersonalModel> model);

	List<InfoBranchModel> GetBranchInfo(UserModel user, int siteId);

	ResponseModel UpdateBranchInfo(UserModel user, InfoBranchUpdateItemModel model);

	ResponseModel UpdateBranchInfos(UserModel user, List<InfoBranchUpdateItemModel> list);

	List<InfoGeneralModel> GetGeneralInfo(UserModel user);

	ResponseModel UpdateGeneralInfo(UserModel user, List<InfoGeneralUpdateItemModel> list);

	ResponseModel UpdateGeneralInfo(UserModel user, InfoGeneralUpdateItemModel model);

	List<InfoPersonalModel> GetPersonalInfo(UserModel user);

	ResponseModel UpdatePersonalInfo(UserModel user, InfoPersonalUpdateItemModel model);

	ResponseModel UpdatePersonalInfo(UserModel user, List<InfoPersonalUpdateItemModel> list);

	List<InfoSiteModel> GetSites(UserModel user);

	int GetSiteIDX(UserModel user);

	ResponseModel InsertSite(UserModel user, InfoSiteModel model);

	ResponseModel UpdateSite(UserModel user, InfoSiteModel moldel);

	ResponseModel DeleteSite(UserModel user, InfoSiteModel model);
}
