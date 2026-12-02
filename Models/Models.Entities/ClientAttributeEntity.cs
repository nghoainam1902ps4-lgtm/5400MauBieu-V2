using System;
using Dapper.Contrib.Extensions;
using Models.Interfaces.Server;

namespace Models.Entities;

[Table("Client_Attributes")]
public class ClientAttributeEntity : IEntity, ISite
{
	[ExplicitKey]
	public Guid Id { get; set; }

	public int SiteId { get; set; }

	public string Title { get; set; }

	public DateTime CreatedTime { get; set; }

	public DateTime? UpdatedTime { get; set; }

	public Guid CreatedBy { get; set; }
}
