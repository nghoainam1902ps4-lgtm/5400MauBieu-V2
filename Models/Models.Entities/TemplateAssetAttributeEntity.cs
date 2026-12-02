using System;
using Dapper.Contrib.Extensions;
using Models.Interfaces.Server;

namespace Models.Entities;

[Table("Template_AssetAttributes")]
public class TemplateAssetAttributeEntity : IEntity, IOrder, ISite
{
	[ExplicitKey]
	public Guid Id { get; set; }

	public int SiteId { get; set; }

	public Guid FolderId { get; set; }

	public Guid CategoryId { get; set; }

	public string AttributeName { get; set; }

	public Guid ClientAssetAttributeId { get; set; }

	public int DataType { get; set; }

	public string Formular { get; set; }

	public string Color { get; set; }

	public int? Position { get; set; }

	public bool IsShow { get; set; }

	public bool HasTotal { get; set; }

	public string Extension { get; set; }

	public string Note { get; set; }

	public DateTime CreatedTime { get; set; }

	public DateTime? UpdatedTime { get; set; }

	public Guid CreatedBy { get; set; }

	public string FontColor { get; set; }

	public string AutoFormular { get; set; }

	public Guid? AttrReference { get; set; }

	public TemplateAssetAttributeEntity Clone()
	{
		return (TemplateAssetAttributeEntity)MemberwiseClone();
	}
}
