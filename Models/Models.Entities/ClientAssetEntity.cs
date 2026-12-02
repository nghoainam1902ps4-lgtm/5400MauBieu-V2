using System;
using Dapper.Contrib.Extensions;
using Models.Interfaces.Server;

namespace Models.Entities;

[Table("Client_Assets")]
public class ClientAssetEntity : IEntity, ISite, IOrder
{
	[ExplicitKey]
	public Guid Id { get; set; }

	public int SiteId { get; set; }

	public Guid CategoryId { get; set; }

	public Guid ClientId { get; set; }

	public string Title { get; set; }

	public int? Position { get; set; }

	public bool IsSelected { get; set; }

	public DateTime CreatedTime { get; set; }

	public DateTime? UpdatedTime { get; set; }

	public Guid CreatedBy { get; set; }
}
