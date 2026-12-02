using System.Collections.Generic;
using System.Linq;

namespace Models.Models.Core;

public class ValidationResult
{
	public bool IsValid => Errors.Count == 0;

	public string ErrorMessage
	{
		get
		{
			ValidationError validationError = Errors?.FirstOrDefault();
			if (validationError != null && validationError.ErrorMessages != null && validationError.ErrorMessages.Count > 0)
			{
				return validationError.ErrorMessages[0];
			}
			return string.Empty;
		}
	}

	public ValidationError First => Errors.FirstOrDefault();

	public List<ValidationError> Errors { get; set; }

	public ValidationResult()
	{
		Errors = new List<ValidationError>();
	}
}
