using System;
using System.Collections.Generic;
using System.ServiceModel;
using Models.Models.Core;
using Models.Models.Template;

namespace Models.Interfaces.Template;

[ServiceContract]
public interface ITemplateModuleService
{
	[OperationContract]
	List<ModuleListItemModel> GetModules(UserModel user);

	[OperationContract]
	ResponseModel<Guid> CreateModule(UserModel user, ModuleCreateModel model);

	[OperationContract]
	ModuleEditModel GetUpdateModule(UserModel user, Guid id);

	[OperationContract]
	ResponseModel UpdateModule(UserModel user, ModuleEditModel model);

	[OperationContract]
	ResponseModel DeleteModule(UserModel user, IEnumerable<Guid> ids);

	/// <summary>Các ảnh riêng ("b64:...") đang dùng làm icon cho Menu / Nhóm hồ sơ / Loại hồ sơ, không trùng.</summary>
	[OperationContract]
	List<string> GetCustomMenuIcons(UserModel user);
}
