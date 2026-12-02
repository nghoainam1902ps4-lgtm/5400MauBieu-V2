namespace Models.Models.Core;

public class ValueModel<T> where T : struct
{
	public T Value { get; set; }

	public bool HasValue { get; set; }
}
