using System;
using System.ComponentModel;
using System.Reflection;

namespace Models.Helpers;

public class EnumHelper
{
	public static string GetDescription(Enum en)
	{
		MemberInfo[] member = en.GetType().GetMember(en.ToString());
		if (member != null && member.Length != 0)
		{
			object[] customAttributes = member[0].GetCustomAttributes(typeof(DescriptionAttribute), inherit: false);
			if (customAttributes != null && customAttributes.Length != 0)
			{
				return ((DescriptionAttribute)customAttributes[0]).Description;
			}
		}
		return en.ToString();
	}

	public static string GetDescription<T>(int value) where T : struct
	{
		Type typeFromHandle = typeof(T);
		string name = Enum.GetName(typeFromHandle, value);
		MemberInfo[] member = typeFromHandle.GetMember(name);
		if (member != null && member.Length != 0)
		{
			object[] customAttributes = member[0].GetCustomAttributes(typeof(DescriptionAttribute), inherit: false);
			if (customAttributes != null && customAttributes.Length != 0)
			{
				return ((DescriptionAttribute)customAttributes[0]).Description;
			}
		}
		return name;
	}
}
