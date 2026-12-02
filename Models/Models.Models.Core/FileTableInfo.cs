using System.Collections.Generic;
using Models.Interfaces.Core;

namespace Models.Models.Core;

public class FileTableInfo<T> where T : IKeyValue, new()
{
	public List<string> Names { get; set; }

	public List<FileTableRowInfo<T>> Rows { get; set; }

	public bool NeedToKeep { get; set; }
}
