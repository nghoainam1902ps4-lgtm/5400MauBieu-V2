using System;
using System.Collections.Generic;
using System.ServiceModel;
using Models.Models.Core;
using Models.Models.Template;

namespace Models.Interfaces.Template;

[ServiceContract]
public interface ITemplateDocumentService
{
	[OperationContract]
	List<DocumentListItemModel> GetTemplateDocuments(UserModel user, Guid folderId);

	[OperationContract]
	ResponseModel CreateTemplateDocument(UserModel user, DocumentCreateModel model);

	[OperationContract]
	DocumentEditModel GetUpdateTemplateDocument(UserModel user, Guid documentId);

	[OperationContract]
	ResponseModel UpdateTemplateDocument(UserModel user, DocumentEditModel model);

	[OperationContract]
	ResponseModel RenameTemplateDocument(UserModel user, DocumentEditModel model);

	[OperationContract]
	ResponseModel DeleteTemplateDocument(UserModel user, Guid documentId);

	[OperationContract]
	ResponseModel CopyDocumentToFolder(UserModel user, Guid forFolderId, List<Guid> documentList, int nextPosition);

	[OperationContract]
	List<AssetCategoryListItemModel> GetAssetCategoryFromFolderId(UserModel user, Guid folderTemplateId);
}
