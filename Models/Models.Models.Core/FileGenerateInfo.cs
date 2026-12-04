using System.Collections.Generic;
using Models.Interfaces.Core;

namespace Models.Models.Core;

public class FileGenerateInfo<T> where T : IKeyValue, new()
{
	public string FilePath { get; set; }

	public List<T> Properties { get; set; }

	public List<FileTableInfo<T>> Tables { get; set; }

	// Bảng chèn nguyên khối tại khoá [Bảng.Tên] (null = không có).
	public List<DocxBlockTable> Blocks { get; set; }
}
