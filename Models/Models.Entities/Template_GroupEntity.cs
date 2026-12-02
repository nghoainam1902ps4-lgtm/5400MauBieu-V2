using System;
using Dapper.Contrib.Extensions;
using Models.Interfaces.Server;

namespace Models.Entities;

[Table("Template_Groups")]
public class Template_GroupEntity : IOrder, ISite, IEntity
{
	[ExplicitKey]
	public Guid Id { get; set; }

	public int SiteId { get; set; }

	public string Title { get; set; }
	public string ImgMenu { get; set; }


    public string Code { get; set; }

	public string Permission { get; set; }

	public int? Position { get; set; }

	public bool IsShow { get; set; }

	public DateTime CreatedTime { get; set; }

	public DateTime? UpdatedTime { get; set; }

	public Guid CreatedBy { get; set; }
}
