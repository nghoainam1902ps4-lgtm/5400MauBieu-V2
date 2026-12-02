using System;

namespace Models.Models.Template;

public class TemplateAssetUpdateModel
{
	public Guid FolderId { get; set; }

	public Guid CategoryId { get; set; }

	public bool IsShow { get; set; }
}
