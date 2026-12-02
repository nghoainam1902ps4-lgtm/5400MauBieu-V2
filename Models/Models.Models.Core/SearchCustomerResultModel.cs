using System.Collections.Generic;

namespace Models.Models.Core;

public class SearchCustomerResultModel
{
	public bool IsQuickSearch { get; set; }

	public int Total { get; set; }

	public List<string> DisplayClientHexIds { get; set; }
}
