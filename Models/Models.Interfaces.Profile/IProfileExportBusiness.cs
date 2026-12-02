using System;
using Models.Interfaces.Core;
using Models.Models.Core;

namespace Models.Interfaces.Profile;

public interface IProfileExportBusiness
{
	void Export(IFormOwner owner, UserModel user, Guid? clientId, Action<ResponseModel<string>> completed);
}
