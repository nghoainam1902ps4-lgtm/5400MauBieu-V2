using System;
using System.Collections.Generic;

namespace Models.Models.Profile;

public class SearchResultItemModel
{
	public Guid ClientId { get; set; }

	public bool Selected { get; set; }

	public string CreatedName { get; set; }

	public DateTime UpdatedTime { get; set; }

	public List<SearchResultPropertyModel> Properties { get; set; }
}
