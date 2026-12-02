using Models.Interfaces.Core;

namespace Models.Models.Core;

public class ExcelKeyValue : IKeyValue
{
	public string Key { get; set; }

	public string Value { get; set; }

	public ExcelKeyValue()
	{
	}

	public ExcelKeyValue(string key, string value)
	{
		Key = key;
		Value = value;
	}
}
