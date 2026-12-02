using Models.ResourceFiles.Messages;

namespace Models.Attributes;

public class MustNotEmptyAttribute : BaseValidationAttribute
{
	public MustNotEmptyAttribute()
	{
		base.ErrorMessage = Res_ValidationMessage.MustNotEmpty;
	}

	public override bool IsValid(object model, object propertyValue)
	{
		if (propertyValue == null || string.IsNullOrEmpty(propertyValue.ToString()))
		{
			return false;
		}
		return base.IsValid(model, propertyValue);
	}
}
