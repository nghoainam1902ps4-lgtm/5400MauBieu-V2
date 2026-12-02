using System;
using System.Collections.Generic;
using Models.Models.Core;
using Models.Models.FileManager;

namespace Models.Interfaces.FileManager;

public interface IFileManagerRepository
{
	byte[] Download(UserModel user, Guid fileId);

	List<FolderModel> GetFolders(UserModel user);

	FileCollectionInfoModel GetFileByFolderId(UserModel user, Guid folderId);

	FileCollectionInfoModel SearchFiles(UserModel user, Guid? folderId, string fileName);

	int Delete(UserModel user, List<Guid> ids, out string[] errors);

	ResponseModel<Guid> Upload(UserModel user, Guid folderId, string name, byte[] fileData);

	ResponseModel Replace(UserModel user, Guid fileId, string fileName, byte[] fileData);

	ResponseModel AddFolder(UserModel user, AddFolderModel model);

	ResponseModel DeleteFolder(UserModel user, Guid id);

	UpdateFolderModel GetUpdateModel(UserModel user, Guid id);

	ResponseModel UpdateFolder(UserModel user, UpdateFolderModel model);

	ResponseModel UpdateDocumentFile(FileDocumentEdit model);

	List<string> GetFileIdInUse(UserModel user);

	List<FileButtonInUseViewModel> GetButtonInUses(UserModel user, string fileId, int fromFileType);

	List<FileTemplateListViewModel> GetTemplateList(UserModel user, TemplateFilterDto filter);

	DocumentEditModel GetUpdateTemplateDocument(UserModel user, Guid documentId);

	ResponseModel UpdateTemplateDocument(UserModel user, DocumentEditModel model);

	List<FileInfoModel> CheckingFile(List<FileInfoModel> files, int unitCheck);

	List<FolderModel> SearchFolder(UserModel user, string folderName);

	ResponseModel<string> ChangeFileName(FileInfoModel fileInfo);

	ResponseModel<Guid> ChangeFileFolder(ChangeFileFolderModel changeModel);
}
