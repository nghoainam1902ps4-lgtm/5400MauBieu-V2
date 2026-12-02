using System.Collections.Generic;
using Models.Interfaces.Core;

namespace Models.Models.Core;

public class FileTableRowInfo<T> where T : IKeyValue, new()
{
	public List<T> Properties { get; set; }
}
