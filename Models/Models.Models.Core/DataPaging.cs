using System.Collections.Generic;

namespace Models.Models.Core;

public class DataPaging<T>
{
	public IEnumerable<T> Data { get; set; }

	public Paging Paging { get; set; }
}
