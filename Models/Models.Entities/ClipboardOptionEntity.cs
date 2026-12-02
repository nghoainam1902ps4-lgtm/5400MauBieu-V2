using System;
using Dapper.Contrib.Extensions;

namespace Models.Entities;

[Table("App_ClipboardOption")]
public class ClipboardOptionEntity
{
	[ExplicitKey]
	public int Id { get; set; }

	public int GroupId { get; set; }

	public string OutSiteCode { get; set; }

	public string InsiteCode { get; set; }

	public DateTime UpdatedTime { get; set; }
}
