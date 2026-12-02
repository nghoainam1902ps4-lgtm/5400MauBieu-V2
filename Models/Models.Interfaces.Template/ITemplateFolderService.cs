using System;
using System.Collections.Generic;
using System.ServiceModel;
using Models.Models.Core;
using Models.Models.Template;
using Models.Models.Template.ExportModels;
using Models.Models.Template.ImportModels.EnterApp;

namespace Models.Interfaces.Template;

[ServiceContract]
public interface ITemplateFolderService
{
	[OperationContract]
	List<FolderListItemModel> GetFolders(UserModel user, Guid categoryId);

	[OperationContract]
	ResponseModel CreateFolder(UserModel user, FolderCreateModel model);

	[OperationContract]
	FolderEditModel GetUpdateFolder(UserModel user, Guid id);

	[OperationContract]
	ResponseModel UpdateFolder(UserModel user, FolderEditModel model);

	[OperationContract]
	ResponseModel DeleteFolder(UserModel user, Guid id);

	[OperationContract]
	string GetNewNameIfExists(UserModel user, Guid categoryId, string name);

	[OperationContract]
	ResponseModel ImportFolder(UserModel user, Guid categoryId, ImportModel model);

	[OperationContract]
	TemplateProfileExportModel GetTemplateProfileExport(UserModel user, Guid folderId);

	[OperationContract]
	ResponseModel CopyFolders(UserModel user, Guid fromCategoryId, List<Guid> folderIds, int nextPosition);
}
