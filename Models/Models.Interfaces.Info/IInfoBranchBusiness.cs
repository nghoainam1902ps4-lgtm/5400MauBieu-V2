using System;
using System.Collections.Generic;
using Models.Interfaces.Core;
using Models.Models.Core;
using Models.Models.Info;
using Models.Models.User;

namespace Models.Interfaces.Info;

public interface IInfoBranchBusiness
{
	void Init(IFormOwner owner);

	List<InfoSiteModel> GetSites(UserModel user);

	void LoadData(UserModel user, int siteId, Action<ResponseModel<List<InfoBranchModel>>> complete);

	void CreateRefBranch(UserModel user, int siteId, InfoRefBranchCreateModel model, Action<ResponseModel> complete);

	void DeleteRefBranchs(UserModel user, IEnumerable<Guid> ids, Action<ResponseModel> complete);

	void LoadUpdateRefBranch(UserModel user, Guid id, Action<InfoRefBranchEditModel> complete);

	void UpdateRefBranch(UserModel user, int siteId, InfoRefBranchEditModel model, Action<ResponseModel> complete);

	void UpdateBranch(UserModel user, InfoBranchUpdateItemModel model, Action<ResponseModel> complete);

	void ImportRefBranch(UserModel user, int siteId, List<InfoRefObjectImportModel> models, Action<ResponseModel<int>> complete);
}
