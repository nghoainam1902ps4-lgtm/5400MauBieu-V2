using System;
using Dapper.Contrib.Extensions;
using Models.Interfaces.Server;

namespace Models.Entities;

[Table("Template_Assets")]
public class Template_AssetEntity : IEntity, IOrder, ISite
{
	[ExplicitKey]
	public Guid Id { get; set; }

	public int SiteId { get; set; }

	public Guid FolderId { get; set; }

	public Guid CategoryId { get; set; }

	public bool IsShow { get; set; }

	public int? Position { get; set; }

	public DateTime CreatedTime { get; set; }

	public DateTime? UpdatedTime { get; set; }

	public Guid CreatedBy { get; set; }

	public Template_AssetEntity Clone()
	{
		return (Template_AssetEntity)MemberwiseClone();
	}
}
