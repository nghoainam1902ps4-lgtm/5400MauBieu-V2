using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using Models.Attributes;
using Models.Models.Core;

namespace Models.Helpers;

public class ValidateHelper
{
	public static ValidationResult Validate(object model)
	{
		ValidationResult validationResult = new ValidationResult();
		if (model != null)
		{
			IEnumerable<PropertyInfo> enumerable = from m in model.GetType().GetProperties()
				where m.IsDefined(typeof(IValidationAttribute), inherit: true)
				select m;
			if (enumerable != null)
			{
				foreach (PropertyInfo item in enumerable)
				{
					ValidationError validationError = new ValidationError
					{
						Key = item.Name,
						ErrorMessages = new List<string>()
					};
					object[] customAttributes = item.GetCustomAttributes(typeof(IValidationAttribute), inherit: true);
					for (int i = 0; i < customAttributes.Length; i++)
					{
						IValidationAttribute validationAttribute = (IValidationAttribute)customAttributes[i];
						if (!validationAttribute.IsValid(model, item.GetValue(model, null)))
						{
							string displayName = item.Name;
							if (item.IsDefined(typeof(DisplayAttribute), inherit: true) && item.GetCustomAttributes(typeof(DisplayAttribute), inherit: true)[0] is DisplayAttribute displayAttribute)
							{
								displayName = displayAttribute.DisplayName;
							}
							validationError.ErrorMessages.Add(validationAttribute.GetErrorMessage(displayName));
						}
					}
					if (validationError.ErrorMessages.Count > 0)
					{
						validationResult.Errors.Add(validationError);
					}
				}
			}
		}
		return validationResult;
	}
}
