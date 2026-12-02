namespace Models.Attributes;

public class MinLengthAttribute : BaseValidationAttribute
{
	private int _minLength;

	public MinLengthAttribute(int minLength)
	{
		_minLength = minLength;
		base.ErrorMessage = "{0} phải lớn hơn {1} ký tự";
	}

	public override bool IsValid(object model, object propertyValue)
	{
		if (model != null && propertyValue != null)
		{
			return propertyValue.ToString().Length >= _minLength;
		}
		return base.IsValid(model, propertyValue);
	}

	public override string GetErrorMessage(string displayName)
	{
		return string.Format(base.ErrorMessage, displayName, _minLength);
	}
}
