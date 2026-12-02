using System;
using Models.Entities;

namespace Models.Models.Template;

public class TemplateFolderEntityExModel : TemplateFolderEntity
{
	public Guid GroupId { get; set; }

	public string SelectedFolderName { get; set; }
}
