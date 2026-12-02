using System;

namespace Models.Models.Client;

public class SearchResultItemBind
{
	public Guid ClientId { get; set; }

	public DateTime CreatedTime { get; set; }

	public DateTime? UpdatedTime { get; set; }

	public Guid AttributeId { get; set; }

	public string AttributeTitle { get; set; }

	public string AttributeValue { get; set; }
}
