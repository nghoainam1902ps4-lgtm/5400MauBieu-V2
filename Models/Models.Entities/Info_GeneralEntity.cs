using System;
using Dapper.Contrib.Extensions;
using Models.Interfaces.Server;

namespace Models.Entities;

[Table("Info_Generals")]
public class Info_GeneralEntity : IEntity, ISite
{
	[ExplicitKey]
	public Guid Id { get; set; }

	public int SiteId { get; set; }

	public Guid RefId { get; set; }

	public string Value { get; set; }

	public DateTime CreatedTime { get; set; }

	public DateTime? UpdatedTime { get; set; }

	public Guid CreatedBy { get; set; }
}
