using System;
using System.Collections.Generic;
using Models.Models.Core;
using Models.Models.Template;

namespace Models.Interfaces.Template;

public interface ITemplateModuleRepository
{
	List<ModuleListItemModel> GetModules(UserModel user);

	ResponseModel<Guid> CreateModule(UserModel user, ModuleCreateModel model);

	ModuleEditModel GetUpdateModule(UserModel user, Guid id);

	ResponseModel UpdateModule(UserModel user, ModuleEditModel model);

	ResponseModel DeleteModule(UserModel user, IEnumerable<Guid> ids);

	List<string> GetCustomMenuIcons(UserModel user);
}
