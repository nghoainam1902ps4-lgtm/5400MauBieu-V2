using System;
using Dapper.Contrib.Extensions;
using Models.Interfaces.Server;

namespace Models.Entities;

[Table("Template_Attributes")]
public class TemplateAttributeEntity : IEntity, IOrder, ISite
{
	[ExplicitKey]
	public Guid Id { get; set; }

	public int SiteId { get; set; }

	public Guid FolderId { get; set; }

	public Guid AttributeId { get; set; }

	public int DataType { get; set; }

	public string Formular { get; set; }

	public string Color { get; set; }

	public int? Position { get; set; }

	public bool IsShow { get; set; }

	public bool IsSearch { get; set; }

	public string Note { get; set; }

	public DateTime CreatedTime { get; set; }

	public DateTime? UpdatedTime { get; set; }

	public Guid CreatedBy { get; set; }

	public bool IsPrimary { get; set; }

	public string FontColor { get; set; }

	public string AutoFormular { get; set; }

	public Guid? AttrReference { get; set; }

	public TemplateAttributeEntity Clone()
	{
		return (TemplateAttributeEntity)MemberwiseClone();
	}
}
