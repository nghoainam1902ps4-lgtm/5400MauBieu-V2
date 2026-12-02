using System;
using System.Collections.Generic;

namespace Models.Models.Client;

public class SearchResultModel
{
	public bool Selected { get; set; }

	public Guid ClientId { get; set; }

	public string HexClientId { get; set; }

	public DateTime Updated { get; set; }

	public List<SearchResultPropertyModel> Properties { get; set; }

	public int Count { get; set; }

	public bool IsColor { get; set; }

	public SearchResultModel Clone()
	{
		return (SearchResultModel)MemberwiseClone();
	}
}
