namespace Models.Attributes;

public class MaxLengthAttribute : BaseValidationAttribute
{
	private int _maxLength;

	public MaxLengthAttribute(int minLength)
	{
		_maxLength = minLength;
		base.ErrorMessage = "{0} không được lớn hơn {1} ký tự";
	}

	public override bool IsValid(object model, object propertyValue)
	{
		if (model != null && propertyValue != null)
		{
			return propertyValue.ToString().Length <= _maxLength;
		}
		return base.IsValid(model, propertyValue);
	}

	public override string GetErrorMessage(string displayName)
	{
		return string.Format(base.ErrorMessage, displayName, _maxLength);
	}
}
