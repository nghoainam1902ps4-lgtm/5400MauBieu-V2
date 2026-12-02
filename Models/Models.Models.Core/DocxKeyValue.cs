using Models.Interfaces.Core;

namespace Models.Models.Core;

public class DocxKeyValue : IKeyValue
{
	public string Key { get; set; }

	public string Value { get; set; }

	public DocxKeyValue()
	{
	}

	public DocxKeyValue(string key, string value)
	{
		Key = key;
		Value = value;
	}
}
