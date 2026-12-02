using System.Collections.Generic;

namespace Models.Models.Core;

public class DocxTableKeyModel
{
	public string TableCode { get; set; }

	public string TableKey { get; set; }

	public List<string> ExtensionKeys { get; set; }
}
