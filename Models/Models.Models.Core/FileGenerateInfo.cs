using System.Collections.Generic;
using Models.Interfaces.Core;

namespace Models.Models.Core;

public class FileGenerateInfo<T> where T : IKeyValue, new()
{
	public string FilePath { get; set; }

	public List<T> Properties { get; set; }

	public List<FileTableInfo<T>> Tables { get; set; }
}
