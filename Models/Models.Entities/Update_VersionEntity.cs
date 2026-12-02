using System;
using Dapper.Contrib.Extensions;

namespace Models.Entities;

[Table("Update_Versions")]
public class Update_VersionEntity
{
	[ExplicitKey]
	public Guid Id { get; set; }

	public int SiteId { get; set; }

	public string Version { get; set; }

	public int VerNumber { get; set; }

	public string Content { get; set; }

	public string Note { get; set; }

	public DateTime CreatedTime { get; set; }

	public Guid CreatedBy { get; set; }
}
