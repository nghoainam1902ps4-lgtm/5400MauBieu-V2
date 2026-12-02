using System;
using Dapper.Contrib.Extensions;

namespace Models.Entities;

[Table("App_QRCodeOption")]
public class QRCodeOptionEntity
{
	[ExplicitKey]
	public int Id { get; set; }

	public int GroupId { get; set; }

	public string OutSiteCode { get; set; }

	public string InsiteCode { get; set; }

	public DateTime UpdatedTime { get; set; }
}
