using System;
using Models.Interfaces.Core;
using Models.Models.Core;
using Models.Models.Profile;

namespace Models.Interfaces.Profile;

public interface IProfileBusiness
{
	void Init(IFormOwner owner);

	void FolderRender(UserModel user, Guid folderTemplateId, Action<FolderRenderInfoModel> render);

	void ChangeFontSize(UserModel user, float fontSize);

	void CopyClient(UserModel user, Guid clientId, Guid newClientId, Action<ResponseModel> complete);
}
