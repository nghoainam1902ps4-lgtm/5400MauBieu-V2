namespace Models.Models.Core;

public class Filter
{
	public string Keyword { get; set; }

	public Operator Operator { get; set; }

	public object[] Values { get; set; }

	public Filter()
	{
	}

	public Filter(string keyword, Operator filter, params object[] values)
	{
		Keyword = keyword;
		Operator = filter;
		Values = values;
	}
}
