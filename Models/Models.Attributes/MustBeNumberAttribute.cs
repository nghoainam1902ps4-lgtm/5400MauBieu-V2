using System.Text.RegularExpressions;
using Models.ResourceFiles.Messages;

namespace Models.Attributes;

public class MustBeNumberAttribute : BaseValidationAttribute
{
	public MustBeNumberAttribute()
	{
		base.ErrorMessage = Res_ValidationMessage.MustBeNumber;
	}

	public override bool IsValid(object model, object propertyValue)
	{
		if (propertyValue != null && !new Regex("^[0-9,\\.]+$").IsMatch(propertyValue.ToString()))
		{
			return false;
		}
		return base.IsValid(model, propertyValue);
	}
}
