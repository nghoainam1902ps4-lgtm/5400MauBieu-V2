using System;
using Models.Enums;
using Models.Models.Core;

namespace Controls.Interfaces;

public interface IDocumentStore
{
	string Download(FolderName folder, Guid guid, string fileName, out string errorMessage);

	ResponseModel DeleteTempDocuments();
}
