using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Dynamic;
using System.Linq.Expressions;
using System.Reflection;

namespace Models.Models.Core;

public class ObjectModel : ObjectModel<object>
{
}
public class ObjectModel<T> : Dictionary<string, T>, IDynamicMetaObjectProvider, ICustomTypeDescriptor
{
	private class DynamicDictionaryMetaObject : DynamicMetaObject
	{
		internal DynamicDictionaryMetaObject(Expression parameter, ObjectModel<T> value)
			: base(parameter, BindingRestrictions.Empty, value)
		{
		}

		public override DynamicMetaObject BindSetMember(SetMemberBinder binder, DynamicMetaObject value)
		{
			string text = "SetDictionaryEntry";
			MethodInfo method = typeof(ObjectModel<T>).GetMethod(text);
			if (method == null)
			{
				throw new MethodAccessException(text);
			}
			BindingRestrictions typeRestriction = BindingRestrictions.GetTypeRestriction(base.Expression, base.LimitType);
			Expression[] arguments = new Expression[2]
			{
				Expression.Constant(binder.Name),
				Expression.Convert(value.Expression, typeof(object))
			};
			return new DynamicMetaObject(Expression.Call(Expression.Convert(base.Expression, base.LimitType), method, arguments), typeRestriction);
		}

		public override DynamicMetaObject BindGetMember(GetMemberBinder binder)
		{
			string text = "GetDictionaryEntry";
			MethodInfo method = typeof(ObjectModel<T>).GetMethod(text);
			if (method == null)
			{
				throw new MethodAccessException(text);
			}
			Expression[] arguments = new Expression[1] { Expression.Constant(binder.Name) };
			return new DynamicMetaObject(Expression.Call(Expression.Convert(base.Expression, base.LimitType), method, arguments), BindingRestrictions.GetTypeRestriction(base.Expression, base.LimitType));
		}
	}

	public int Lenght => base.Keys.Count;

	DynamicMetaObject IDynamicMetaObjectProvider.GetMetaObject(Expression parameter)
	{
		return new DynamicDictionaryMetaObject(parameter, this);
	}

	public object SetDictionaryEntry(string key, T value)
	{
		if (ContainsKey(key))
		{
			base[key] = value;
		}
		else
		{
			Add(key, value);
		}
		return value;
	}

	public object GetDictionaryEntry(string key)
	{
		object result = null;
		if (ContainsKey(key))
		{
			result = base[key];
		}
		return result;
	}

	public AttributeCollection GetAttributes()
	{
		return AttributeCollection.Empty;
	}

	public string GetClassName()
	{
		return "ObjectModel";
	}

	public string GetComponentName()
	{
		return "";
	}

	public TypeConverter GetConverter()
	{
		return null;
	}

	public EventDescriptor GetDefaultEvent()
	{
		return null;
	}

	public PropertyDescriptor GetDefaultProperty()
	{
		return null;
	}

	public object GetEditor(Type editorBaseType)
	{
		return null;
	}

	public EventDescriptorCollection GetEvents()
	{
		return EventDescriptorCollection.Empty;
	}

	public EventDescriptorCollection GetEvents(Attribute[] attributes)
	{
		return GetEvents();
	}

	public PropertyDescriptorCollection GetProperties()
	{
		List<PropertyDescriptor> list = new List<PropertyDescriptor>();
		foreach (string key in base.Keys)
		{
			list.Add(new ObjectModelPropertyDescriptor<T>(key));
		}
		return new PropertyDescriptorCollection(list.ToArray());
	}

	public PropertyDescriptorCollection GetProperties(Attribute[] attributes)
	{
		return GetProperties();
	}

	public object GetPropertyOwner(PropertyDescriptor pd)
	{
		return null;
	}
}
