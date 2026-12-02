using System;
using Dapper.Contrib.Extensions;
using Models.Interfaces.Server;

namespace Models.Entities;

[Table("Info_Ref_Generals")]
public class Info_Ref_GeneralEntity : IEntity, IOrder, ISite
{
	[ExplicitKey]
	public Guid Id { get; set; }

	public int SiteId { get; set; }

	public string Title { get; set; }

	public string Default { get; set; }

	public string Note { get; set; }

	public int? Position { get; set; }

	public DateTime CreatedTime { get; set; }

	public DateTime? UpdatedTime { get; set; }

	public Guid CreatedBy { get; set; }
}
