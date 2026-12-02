using System;
using System.ComponentModel.DataAnnotations;
using Dapper.Contrib.Extensions;
using Models.Interfaces.Server;

namespace Models.Entities;

[Table("App_Settings")]
public class App_SettingEnity : IEntity, ISite
{
	[ExplicitKey]
	public Guid Id { get; set; }

	public int SiteId { get; set; }

	[StringLength(500)]
	public string Key { get; set; }

	public string Value { get; set; }

	[StringLength(500)]
	public string Description { get; set; }

	public Guid CreatedBy { get; set; }

	public DateTime CreatedTime { get; set; }

	public DateTime? UpdatedTime { get; set; }
}
