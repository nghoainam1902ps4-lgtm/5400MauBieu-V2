using System;
using System.Collections.Generic;
using Models.Interfaces.Core;
using Models.Models.Core;
using Models.Models.Template;
using Models.Models.Template.ExportModels;

namespace Models.Interfaces.Template;

public interface ITemplateExportBusiness
{
	string TempFolderPath { get; }

	Action<string> ShowMessages { get; set; }

	Action<string> ShowErrors { get; set; }

	void Init(IFormOwner owner, UserModel user);

	void ExportProfile(FolderListItemModel selectedFolder, Action<ResponseModel<string>> complete);

	bool ExportProfileOnly(FolderListItemModel selectedFolder, string tempFolder, string zipName);

	void GetAllColumns(Action<List<AllColumnsExportViewModel>> complete);

	void SaveCreatedGroup(ExportExcelTemplateModel model, Action complete);

	void GetCreatedGroup(Action<List<ExportCreatedGroupViewModel>> complete);

	void GetUpdateGroup(Guid _selectedGroupId, Action<ExportUpdateGroupViewModel> complete);

	void UpdateGroup(ExportUpdateGroupModel model, Action complete);

	void Delete(List<Guid> selectedGroups, Action complete);

	void ExportModule(UserModel user, ILoading loading, ITemplateCategoryService _templateCategoryService, ModuleListItemModel group);

	void ExportCategories(UserModel user, ILoading loading, TemplateGroupListItemModel group, List<CategoryListItemModel> categories);
}
