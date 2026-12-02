using System;
using System.Collections.Generic;

namespace Models.Models.Client.Export;

public class SearchResultExportExcel
{
	public Guid ClientId { get; set; }

	public DateTime UpdateTime { get; set; }

	public List<SearchResultPropertyModel> MyProperty { get; set; }
}
