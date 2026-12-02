using System;
using System.ComponentModel;
using System.Reflection;

namespace Models.Helpers;

public class AttributeHelper
{
	public static TAttribute GetAttribute<TAttribute>(Type modelType) where TAttribute : Attribute
	{
		object[] customAttributes = modelType.GetCustomAttributes(typeof(TAttribute), inherit: false);
		if (customAttributes != null && customAttributes.Length != 0 && customAttributes[0] != null)
		{
			return (TAttribute)customAttributes[0];
		}
		return null;
	}

	public static TAttribute GetAttribute<TAttribute>(PropertyInfo property) where TAttribute : Attribute
	{
		object[] customAttributes = property.GetCustomAttributes(typeof(TAttribute), inherit: false);
		if (customAttributes != null && customAttributes.Length != 0 && customAttributes[0] != null)
		{
			return (TAttribute)customAttributes[0];
		}
		return null;
	}

	public static string GetEnumDescription(Type type, object value)
	{
		string text = value.ToString();
		MemberInfo[] member = type.GetMember(text);
		if (member != null && member.Length != 0)
		{
			object[] customAttributes = member[0].GetCustomAttributes(typeof(DescriptionAttribute), inherit: false);
			if (customAttributes != null && customAttributes[0] != null)
			{
				text = ((DescriptionAttribute)customAttributes[0]).Description;
			}
		}
		return text;
	}
}
