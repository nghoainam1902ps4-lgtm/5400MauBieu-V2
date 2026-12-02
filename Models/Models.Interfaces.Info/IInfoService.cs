using System;
using System.Collections.Generic;
using System.ServiceModel;
using Models.Models.Core;
using Models.Models.Info;
using Models.Models.User;

namespace Models.Interfaces.Info;

[ServiceContract]
public interface IInfoService
{
	[OperationContract]
	List<InfoRefBranchListItemModel> GetRefBranches(UserModel user);

	[OperationContract]
	ResponseModel CreateRefBranch(UserModel user, int siteId, InfoRefBranchCreateModel model);

	[OperationContract]
	ResponseModel CopyRefBranch(UserModel user, IEnumerable<Guid> guids, int fromSite, int toSite);

	[OperationContract]
	InfoRefBranchEditModel GetUpdateRefBranch(UserModel user, Guid refBranchId);

	[OperationContract]
	ResponseModel UpdateRefBranch(UserModel user, int siteId, InfoRefBranchEditModel model);

	[OperationContract]
	ResponseModel DeleteRefBranch(UserModel user, IEnumerable<Guid> refBranchIds);

	[OperationContract]
	ResponseModel<int> ImportRefBranch(UserModel user, int siteId, List<InfoRefObjectImportModel> models);

	[OperationContract]
	List<InfoRefGeneralListItemModel> GetRefGenerals(UserModel user);

	[OperationContract]
	ResponseModel CreateRefGeneral(UserModel user, InfoRefGeneralCreateModel model);

	[OperationContract]
	InfoRefGeneralEditModel GetUpdateRefGeneral(UserModel user, Guid refGeneralId);

	[OperationContract]
	ResponseModel<int> ImportRefGeneral(UserModel user, List<InfoGeneralModel> model);

	[OperationContract]
	ResponseModel UpdateRefGeneral(UserModel user, InfoRefGeneralEditModel model);

	[OperationContract]
	ResponseModel DeleteRefGeneral(UserModel user, IEnumerable<Guid> refGeneralIds);

	[OperationContract]
	List<InfoRefPersonalListItemModel> GetRefPersonals(UserModel user);

	[OperationContract]
	ResponseModel CreateRefPersonal(UserModel user, InfoRefPersonalCreateModel model);

	[OperationContract]
	InfoRefPersonalEditModel GetUpdateRefPersonal(UserModel user, Guid refPersonalId);

	[OperationContract]
	ResponseModel UpdateRefPersonal(UserModel user, InfoRefPersonalEditModel model);

	[OperationContract]
	ResponseModel DeleteRefPersonal(UserModel user, IEnumerable<Guid> refPersonalIds);

	[OperationContract]
	ResponseModel<int> ImportRefPersonal(UserModel user, List<InfoPersonalModel> model);

	[OperationContract]
	List<InfoBranchModel> GetBranchInfo(UserModel user, int siteId);

	[OperationContract]
	ResponseModel UpdateBranchInfos(UserModel user, List<InfoBranchUpdateItemModel> list);

	[OperationContract]
	ResponseModel UpdateBranchInfo(UserModel user, InfoBranchUpdateItemModel model);

	[OperationContract]
	List<InfoGeneralModel> GetGeneralInfo(UserModel user);

	[OperationContract]
	ResponseModel UpdateGeneralInfo(UserModel user, List<InfoGeneralUpdateItemModel> list);

	[OperationContract]
	ResponseModel UpdateGeneralInfo(UserModel user, InfoGeneralUpdateItemModel model);

	[OperationContract]
	List<InfoPersonalModel> GetPersonalInfo(UserModel user);

	[OperationContract]
	ResponseModel UpdatePersonalInfo(UserModel user, InfoPersonalUpdateItemModel model);

	[OperationContract]
	ResponseModel UpdatePersonalInfo(UserModel user, List<InfoPersonalUpdateItemModel> list);

	[OperationContract]
	List<InfoSiteModel> GetSites(UserModel user);

	[OperationContract]
	int GetSiteIDX(UserModel user);

	[OperationContract]
	ResponseModel InsertSite(UserModel user, InfoSiteModel model);

	[OperationContract]
	ResponseModel UpdateSite(UserModel user, InfoSiteModel moldel);

	[OperationContract]
	ResponseModel DeleteSite(UserModel user, InfoSiteModel model);
}
