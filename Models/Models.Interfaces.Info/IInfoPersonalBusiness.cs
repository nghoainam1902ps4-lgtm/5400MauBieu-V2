using System;
using System.Collections.Generic;
using Models.Interfaces.Core;
using Models.Models.Core;
using Models.Models.Info;

namespace Models.Interfaces.Info;

public interface IInfoPersonalBusiness
{
	void Init(IFormOwner owner);

	void LoadData(UserModel user, Action<ResponseModel<List<InfoPersonalModel>>> complete);

	void CreateRefPersonal(UserModel user, InfoRefPersonalCreateModel model, Action<ResponseModel> complete);

	void DeleteRefPersonals(UserModel user, IEnumerable<Guid> ids, Action<ResponseModel> complete);

	void LoadUpdateRefPersonal(UserModel user, Guid id, Action<InfoRefPersonalEditModel> complete);

	void UpdateRefPersonal(UserModel user, InfoRefPersonalEditModel model, Action<ResponseModel> complete);

	void UpdatePersonal(UserModel user, InfoPersonalUpdateItemModel model, Action<ResponseModel> complete);

	void ImportRefPersonal(UserModel user, List<InfoPersonalModel> model, Action<ResponseModel<int>> complete);
}
