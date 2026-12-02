using System.Collections.Generic;

namespace Models.Models.Core;

public class DocxGenerateList
{
	public string FilePath { get; set; }

	public List<DocxGenerateItem> Pages { get; set; }

	public List<DocxKeyValue> GeneralInfo { get; set; }
}
