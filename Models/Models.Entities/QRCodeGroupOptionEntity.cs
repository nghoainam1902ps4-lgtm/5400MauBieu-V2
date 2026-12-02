using Dapper.Contrib.Extensions;

namespace Models.Entities;

[Table("App_QRCodeGroupOption")]
public class QRCodeGroupOptionEntity
{
	[ExplicitKey]
	public int Id { get; set; }

	public string GroupName { get; set; }
}
