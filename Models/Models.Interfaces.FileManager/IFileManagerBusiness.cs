using System;
using System.Collections.Generic;
using Models.Interfaces.Core;
using Models.Models.Core;
using Models.Models.FileManager;

namespace Models.Interfaces.FileManager;

public interface IFileManagerBusiness
{
	Action<string> ShowMessage { get; set; }

	void Init(IFormOwner owner);

	List<FolderModel> GetFolders(UserModel user);

	FileCollectionInfoModel GetFileByFolderId(UserModel user, Guid value);

	FileCollectionInfoModel SearchFiles(UserModel user, Guid? folderId, string fileName);

	int Upload(UserModel user, Guid folderId, string[] filePaths, out string[] errors);

	ResponseModel Replace(UserModel user, Guid fileId, string filePath);

	int Delete(UserModel user, List<Guid> ids, out string[] errors);

	List<string> GetFileIdInUse(UserModel user);

	List<FileButtonInUseViewModel> GetButtonInUses(UserModel user, string fileId, int fromFileType);

	void GetButtonInUses(UserModel user, string fileId, int fromFileType, Action<List<FileButtonInUseViewModel>> complete);

	void GetTemplateList(UserModel user, TemplateFilterDto filter, Action<List<FileTemplateListViewModel>> response);

	void GetUpdateTemplateDocument(UserModel user, Guid documentId, Action<DocumentEditModel> response);

	void UpdateTemplateDocument(UserModel user, DocumentEditModel model, Action<ResponseModel> response);

	List<FolderModel> SearchFolder(UserModel user, string folderName);
}
