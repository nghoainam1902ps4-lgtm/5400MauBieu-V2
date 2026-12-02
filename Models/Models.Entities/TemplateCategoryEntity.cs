using System;
using Dapper.Contrib.Extensions;
using Models.Interfaces.Server;

namespace Models.Entities;

[Table("Template_Categories")]
public class TemplateCategoryEntity : IEntity, IOrder, ISite
{
	[ExplicitKey]
	public Guid Id { get; set; }

	public int SiteId { get; set; }

	public string Title { get; set; }

	public int? Position { get; set; }

	public bool IsShow { get; set; }

	public Guid GroupId { get; set; }

	public DateTime CreatedTime { get; set; }

	public DateTime? UpdatedTime { get; set; }

	public Guid CreatedBy { get; set; }

	public bool? IsShowBreakLine { get; set; }

	public string ImgMenu { get; set; }
}
