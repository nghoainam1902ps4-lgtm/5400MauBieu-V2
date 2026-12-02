using System;
using System.Collections.Generic;
using System.ServiceModel;
using Models.Models.Core;
using Models.Models.FileManager;

namespace Models.Interfaces.FileManager;

[ServiceContract]
public interface IFileManagerService
{
	[OperationContract]
	byte[] Download(UserModel user, Guid fileId);

	[OperationContract]
	List<FolderModel> GetFolders(UserModel user);

	[OperationContract]
	FileCollectionInfoModel GetFileByFolderId(UserModel user, Guid id);

	[OperationContract]
	FileCollectionInfoModel SearchFiles(UserModel user, Guid? folderId, string fileName);

	[OperationContract]
	ResponseModel<Guid> Upload(UserModel user, Guid folderId, string name, byte[] fileData);

	[OperationContract]
	ResponseModel Replace(UserModel user, Guid fileId, string fileName, byte[] fileData);

	[OperationContract]
	int Delete(UserModel user, List<Guid> ids, out string[] errors);

	[OperationContract]
	UpdateFolderModel GetUpdateModel(UserModel user, Guid id);

	[OperationContract]
	ResponseModel AddFolder(UserModel user, AddFolderModel model);

	[OperationContract]
	ResponseModel DeleteFolder(UserModel user, Guid id);

	[OperationContract]
	ResponseModel UpdateFolderModel(UserModel user, UpdateFolderModel model);

	[OperationContract]
	ResponseModel UpdateDocumentFile(FileDocumentEdit model);

	[OperationContract]
	List<string> GetFileIdInUse(UserModel user);

	[OperationContract]
	List<FileButtonInUseViewModel> GetButtonInUses(UserModel user, string fileId, int fromFileType);

	[OperationContract]
	List<FileTemplateListViewModel> GetTemplateList(UserModel user, TemplateFilterDto filter);

	[OperationContract]
	DocumentEditModel GetUpdateTemplateDocument(UserModel user, Guid documentId);

	[OperationContract]
	ResponseModel UpdateTemplateDocument(UserModel user, DocumentEditModel model);

	[OperationContract]
	List<FileInfoModel> CheckingFile(string path = "MauHoSo");

	[OperationContract]
	ResponseModel<int> DeleteFiles(List<Guid> ids);

	[OperationContract]
	List<FolderModel> SearchFolder(UserModel user, string folderName);

	[OperationContract]
	ResponseModel<string> ChangeFileName(FileInfoModel fileInfo);

	[OperationContract]
	ResponseModel<Guid> ChangeFileFolder(ChangeFileFolderModel changeModel);
}
