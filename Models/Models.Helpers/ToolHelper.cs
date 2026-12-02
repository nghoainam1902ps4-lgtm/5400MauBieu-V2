using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Reflection;

namespace Models.Helpers;

public class ToolHelper
{
	public static string UppercaseFirst(string s)
	{
		if (string.IsNullOrEmpty(s))
		{
			return string.Empty;
		}
		char[] array = s.ToCharArray();
		array[0] = char.ToUpper(array[0]);
		return new string(array);
	}

	public static List<T> Clone<T>(IEnumerable<T> listToClone) where T : ICloneable
	{
		return listToClone.Select((T item) => (T)item.Clone()).ToList();
	}

	public static object GetValue(object model, string propertyName)
	{
		return model?.GetType().GetProperty(propertyName).GetValue(model, null);
	}

	public static void SetValue(object model, string propertyName, object value)
	{
		if (model != null)
		{
			PropertyInfo property = model.GetType().GetProperty(propertyName);
			if (property == null)
			{
				throw new NullReferenceException("Không tìm thấy " + propertyName);
			}
			Type propertyType = property.PropertyType;
			if (propertyType == typeof(int) || propertyType == typeof(int?))
			{
				property.SetValue(model, int.Parse(value.ToString()), null);
			}
			else if (propertyType == typeof(DateTime) || propertyType == typeof(DateTime?))
			{
				property.SetValue(model, DateTime.Parse(value.ToString()), null);
			}
			else
			{
				property.SetValue(model, value, null);
			}
		}
	}

	public static MemberExpression GetMemberInfo(Expression method)
	{
		if (!(method is LambdaExpression lambdaExpression))
		{
			throw new ArgumentNullException("method");
		}
		MemberExpression memberExpression = null;
		if (lambdaExpression.Body.NodeType == ExpressionType.Convert)
		{
			memberExpression = ((UnaryExpression)lambdaExpression.Body).Operand as MemberExpression;
		}
		else if (lambdaExpression.Body.NodeType == ExpressionType.MemberAccess)
		{
			memberExpression = lambdaExpression.Body as MemberExpression;
		}
		if (memberExpression == null)
		{
			throw new ArgumentException("method");
		}
		return memberExpression;
	}

	public static string RemoveSpecialCharacters(string text)
	{
		string text2 = "~`!@#$%^&*()+=|\\]}[{'\";:/?.>,<";
		for (int i = 0; i < text2.Length; i++)
		{
			text = text.Replace(text2[i].ToString(), "");
		}
		return text;
	}
}
