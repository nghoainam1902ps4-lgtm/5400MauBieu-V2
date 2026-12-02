using Dapper.Contrib.Extensions;

namespace Models.Entities;

[Table("App_ClipboardGroupOption")]
public class ClipboardGroupOptionEntity
{
	[ExplicitKey]
	public int Id { get; set; }

	public string GroupCode { get; set; }

	public string GroupName { get; set; }
}
