using System;
using Dapper.Contrib.Extensions;

namespace Models.Entities;

// Mẫu phương án nào dùng cho loại hồ sơ (Template_Folders) nào.
[Table("PA_TemplateFolders")]
public class PA_TemplateFolderEntity
{
	[ExplicitKey]
	public Guid Id { get; set; }

	public Guid TemplateId { get; set; }

	public Guid FolderId { get; set; }

	public int? Position { get; set; }
}
