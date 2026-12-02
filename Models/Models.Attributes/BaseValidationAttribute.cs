using System;

namespace Models.Attributes;

public abstract class BaseValidationAttribute : Attribute, IValidationAttribute
{
	public string ErrorMessage { get; set; }

	public virtual bool IsValid(object model, object propertyValue)
	{
		return true;
	}

	public virtual string GetErrorMessage(string displayName)
	{
		return string.Format(ErrorMessage, displayName);
	}
}
