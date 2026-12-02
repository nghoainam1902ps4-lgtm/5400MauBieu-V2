using System;
using System.ComponentModel;
using System.Dynamic;

namespace Models.Models.Core;

public class ObjectModelPropertyDescriptor<T> : PropertyDescriptor
{
	public override Type ComponentType => typeof(DynamicObject);

	public override bool IsReadOnly => false;

	public override Type PropertyType => typeof(object);

	public ObjectModelPropertyDescriptor(string key)
		: base(key, null)
	{
	}

	public override bool CanResetValue(object component)
	{
		return true;
	}

	public override object GetValue(object component)
	{
		if (component == null)
		{
			return null;
		}
		return ((ObjectModel<T>)component)[base.Name];
	}

	public override void ResetValue(object component)
	{
		if (component != null)
		{
			((ObjectModel<T>)component)[base.Name] = default(T);
		}
	}

	public override void SetValue(object component, object value)
	{
		if (component != null)
		{
			((ObjectModel<T>)component)[base.Name] = (T)value;
		}
	}

	public override bool ShouldSerializeValue(object component)
	{
		return true;
	}
}
