using System;
using Dapper.Contrib.Extensions;
using Models.Interfaces.Server;

namespace Models.Entities;

[Table("Message_Messages")]
public class Message_MessageEntity : IEntity, ISite
{
	[ExplicitKey]
	public Guid Id { get; set; }

	public int SiteId { get; set; }

	public Guid? ToId { get; set; }

	public string Message { get; set; }

	public Guid CreatedBy { get; set; }

	public DateTime CreatedTime { get; set; }

	public DateTime? UpdatedTime { get; set; }
}
