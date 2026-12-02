using System;
using System.Collections.Generic;
using Models.Models.Core;
using Models.Models.Template;
using Models.Models.Template.ExportModels;
using Models.Models.Template.ImportModels.EnterApp;

namespace Models.Interfaces.Template;

public interface ITemplateFolderRepository
{
	List<FolderListItemModel> GetFolders(UserModel user, Guid categoryId);

	ResponseModel CreateFolder(UserModel user, FolderCreateModel model);

	FolderEditModel GetUpdateFolder(UserModel user, Guid id);

	ResponseModel UpdateFolder(UserModel user, FolderEditModel model);

	ResponseModel DeleteFolder(UserModel user, Guid id);

	string GetNewNameIfExists(UserModel user, Guid categoryId, string name);

	ResponseModel ImportFolder(UserModel user, Guid categoryId, ImportModel model);

	TemplateProfileExportModel GetTemplateProfileExport(UserModel user, Guid folderId);

	ResponseModel CopyFolders(UserModel user, Guid fromCategoryId, List<Guid> folderIds, int nextPosition);
}
