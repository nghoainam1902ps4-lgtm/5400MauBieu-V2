using System;
using Dapper.Contrib.Extensions;

namespace Models.Entities;

[Table("Licence_Licences")]
public class Licence_LicenceEntity
{
	[ExplicitKey]
	public Guid Id { get; set; }

	public string Key { get; set; }

	public string ClientId { get; set; }

	public string Checksum { get; set; }

	public DateTime CreatedTime { get; set; }

	public DateTime? UpdatedTime { get; set; }
}
