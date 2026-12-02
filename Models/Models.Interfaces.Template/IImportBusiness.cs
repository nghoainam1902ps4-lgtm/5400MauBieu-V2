using System;
using Models.Interfaces.Core;
using Models.Models.Core;
using Models.Models.Template;
using Models.Models.Template.ImportModels;
using Models.Models.Template.ImportModels.EnterApp;

namespace Models.Interfaces.Template;

public interface IImportBusiness
{
	string FolderName { get; }

	string FolderPath { get; }

	Action<string> ShowMessages { get; set; }

	Action<string> ShowErrors { get; set; }

	ImportResponse ImportDocument(string folderPath);

	ResponseModel<string> CopyToImportFolder(string filePath);

	ResponseModel<TemplateGroupZipModel> GetImportGroupData(string zipFilePath);

	ResponseModel<ImportModel> GetImportData(UserModel user, Guid categoryId, string zipFilePath);

	ResponseModel SaveImportData(UserModel user, Guid categoryId, ImportModel model);

	void ImportModule(UserModel user, ILoading loading, ITemplateModuleService _templateModuleService, ITemplateCategoryService _templateCategoryService, Action successFunc);

	void ImportCategories(UserModel user, ILoading loading, ITemplateCategoryService _templateCategoryService, TemplateGroupListItemModel group, Action successFunc, string apczFilePath = "");
}
