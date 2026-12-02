using System;
using System.Collections.Generic;
using Models.Interfaces.Core;
using Models.Models.Core;
using Models.Models.Info;

namespace Models.Interfaces.Info;

public interface IInfoGeneralBusiness
{
	void Init(IFormOwner owner);

	void LoadData(UserModel user, Action<ResponseModel<List<InfoGeneralModel>>> complete);

	void CreateRefGeneral(UserModel user, InfoRefGeneralCreateModel model, Action<ResponseModel> complete);

	void DeleteRefGenerals(UserModel user, IEnumerable<Guid> ids, Action<ResponseModel> complete);

	void LoadUpdateRefGeneral(UserModel user, Guid id, Action<InfoRefGeneralEditModel> complete);

	void UpdateRefGeneral(UserModel user, InfoRefGeneralEditModel model, Action<ResponseModel> complete);

	void UpdateGeneral(UserModel user, InfoGeneralUpdateItemModel model, Action<ResponseModel> complete);

	void ImportRefGeneral(UserModel user, List<InfoGeneralModel> model, Action<ResponseModel<int>> complete);
}
