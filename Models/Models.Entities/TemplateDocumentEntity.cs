using System;
using Dapper.Contrib.Extensions;
using Models.Interfaces.Server;

namespace Models.Entities;

[Table("Template_Documents")]
public class TemplateDocumentEntity : IEntity, IOrder, ISite
{
	[ExplicitKey]
	public Guid Id { get; set; }

	public int SiteId { get; set; }

	public Guid FolderId { get; set; }

	public string Title { get; set; }

	public string FileName { get; set; }

	public string FileId { get; set; }

	public int? Position { get; set; }

	public string Color { get; set; }

	public bool IsShow { get; set; }

	public int? FromFileType { get; set; }

	public bool IsPdf { get; set; }

	public string Note { get; set; }

	public DateTime CreatedTime { get; set; }

	public DateTime? UpdatedTime { get; set; }

	public Guid CreatedBy { get; set; }

	public bool? IsShowBreakLine { get; set; }

	public bool? IsMultiPrint { get; set; }

	public string MultiPrintAssetCode { get; set; }

	public TemplateDocumentEntity Clone()
	{
		return (TemplateDocumentEntity)MemberwiseClone();
	}
}
