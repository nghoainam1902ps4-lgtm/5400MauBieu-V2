using System;

namespace Models.Models.Update;

public class TemplateDocumentModel
{
	public Guid Id { get; set; }

	public Guid FolderId { get; set; }

	public string Title { get; set; }

	public string FileName { get; set; }

	public string FileId { get; set; }

	public int Position { get; set; }

	public bool IsShow { get; set; }

	public bool IsPdf { get; set; }

	public string Color { get; set; }

	public string Note { get; set; }

	public bool IsShowBreakLine { get; set; }

	public int FromFileType { get; set; }
}
