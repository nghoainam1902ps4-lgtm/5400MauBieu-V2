using System;
using System.ComponentModel.DataAnnotations;
using Dapper.Contrib.Extensions;

namespace Models.Entities;

[Table("Info_Sites")]
public class Info_SiteEntity
{
	[ExplicitKey]
	public int Id { get; set; }

	[Required]
	[StringLength(100)]
	public string Title { get; set; }

	public DateTime CreatedTime { get; set; }

	public DateTime? UpdatedTime { get; set; }

	public string CreatedBy { get; set; }
}
