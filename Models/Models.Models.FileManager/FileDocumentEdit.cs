using System;

namespace Models.Models.FileManager;

public class FileDocumentEdit
{
	public Guid? Id { get; set; }

	public string FileId { get; set; }

	public string FileName { get; set; }

	public byte[] FileData { get; set; }

	public bool IsTemplateDocument { get; set; }
}
