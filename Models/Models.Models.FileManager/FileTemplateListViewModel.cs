using System;

namespace Models.Models.FileManager;

public class FileTemplateListViewModel
{
	public Guid Id { get; set; }

	public string TemplateName { get; set; }

	public string ModuleName { get; set; }

	public string GroupName { get; set; }

	public string FolderName { get; set; }

	public string ButtonName { get; set; }

	public string FileId { get; set; }

	public int FromFileType { get; set; }
}
