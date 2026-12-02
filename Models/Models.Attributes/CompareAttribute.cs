using System;
using System.Reflection;

namespace Models.Attributes;

public class CompareAttribute : BaseValidationAttribute
{
	private string _otherProperty;

	public CompareAttribute(string otherProperty)
	{
		_otherProperty = otherProperty;
		base.ErrorMessage = "{0} không khớp!";
	}

	public override bool IsValid(object model, object propertyValue)
	{
		if (model != null && !string.IsNullOrEmpty(propertyValue as string))
		{
			PropertyInfo property = model.GetType().GetProperty(_otherProperty);
			if (!(property != null))
			{
				throw new Exception("Không tìm thấy Tên Dữ Liệu " + property);
			}
			object value = property.GetValue(model, null);
			if (value != null && !string.IsNullOrEmpty(value as string))
			{
				return propertyValue.ToString() == value.ToString();
			}
		}
		return base.IsValid(model, propertyValue);
	}

	public override string GetErrorMessage(string displayName)
	{
		return string.Format(base.ErrorMessage, displayName);
	}
}
