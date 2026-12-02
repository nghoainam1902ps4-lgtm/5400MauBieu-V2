using System;

namespace Models.Models.FileManager;

public class TemplateFilterDto
{
	public Guid GroupId { get; set; }

	public Guid FolderId { get; set; }

	public string Keyword { get; set; }
}
