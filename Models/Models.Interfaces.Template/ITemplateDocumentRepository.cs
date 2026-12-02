using System;
using System.Collections.Generic;
using Models.Models.Core;
using Models.Models.Template;

namespace Models.Interfaces.Template;

public interface ITemplateDocumentRepository
{
	List<DocumentListItemModel> GetTemplateDocuments(UserModel user, Guid folderId);

	ResponseModel CreateTemplateDocument(UserModel user, DocumentCreateModel model);

	DocumentEditModel GetUpdateTemplateDocument(UserModel user, Guid documentId);

	ResponseModel UpdateTemplateDocument(UserModel user, DocumentEditModel model);

	ResponseModel RenameTemplateDocument(UserModel user, DocumentEditModel model);

	ResponseModel DeleteTemplateDocument(UserModel user, Guid id);

	ResponseModel CopyDocumentToFolder(UserModel user, Guid forFolderId, List<Guid> documentList, int nextPosition);

	List<AssetCategoryListItemModel> GetAssetCategoryFromFolderId(UserModel user, Guid folderTemplateId);
}
