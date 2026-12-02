namespace Models.Attributes;

public class NotContainSpaceAttribute : BaseValidationAttribute
{
	public NotContainSpaceAttribute()
	{
		base.ErrorMessage = "{0} không được chứa khoảng trắng.";
	}

	public override bool IsValid(object model, object propertyValue)
	{
		if (model != null && !string.IsNullOrEmpty(propertyValue as string))
		{
			return !propertyValue.ToString().Contains(" ");
		}
		return base.IsValid(model, propertyValue);
	}

	public override string GetErrorMessage(string displayName)
	{
		return string.Format(base.ErrorMessage, displayName);
	}
}
