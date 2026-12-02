using System;

namespace Models.Models.FileManager;

public class ChangeFileFolderModel
{
	public Guid FileId { get; set; }

	public string FileTitle { get; set; }

	public Guid OldFolderId { get; set; }

	public Guid NewFolderId { get; set; }
}
