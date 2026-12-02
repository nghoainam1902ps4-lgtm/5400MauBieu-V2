using System.Collections.Generic;

namespace Models.Models.Core;

public class ValidationError
{
	public string Key { get; set; }

	public List<string> ErrorMessages { get; set; }

	public ValidationError()
	{
	}

	public ValidationError(string error)
	{
		ErrorMessages = new List<string> { error };
	}

	public ValidationError(string key, string error)
	{
		Key = key;
		ErrorMessages = new List<string> { error };
	}
}
