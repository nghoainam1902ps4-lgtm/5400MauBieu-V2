using System;

namespace Models.Models.Profile;

public class SearchResultItemBind
{
	public Guid ClientId { get; set; }

	public Guid AttributeId { get; set; }

	public string CreatedName { get; set; }

	public DateTime CreatedTime { get; set; }

	public DateTime? UpdatedTime { get; set; }

	public string AttributeValue { get; set; }
}
