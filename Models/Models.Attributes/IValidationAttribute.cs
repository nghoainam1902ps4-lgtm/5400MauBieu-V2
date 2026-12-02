namespace Models.Attributes;

public interface IValidationAttribute
{
	bool IsValid(object model, object propertyValue);

	string GetErrorMessage(string displayName);
}
