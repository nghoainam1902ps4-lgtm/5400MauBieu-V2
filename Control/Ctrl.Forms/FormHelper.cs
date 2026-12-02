using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Reflection;
using Controls.Interfaces;
using Models.Attributes;
using Models.Helpers;

namespace Controls.Forms;

public class FormHelper<T>
{
	private class MappingItem
	{
		public IApcControl Control { get; set; }

		public string PropertyName { get; set; }
	}

	private T _model;

	private Type _type;

	private List<MappingItem> _mappingList;

	public T Model
	{
		get
		{
			if (_model == null)
			{
				_model = Activator.CreateInstance<T>();
			}
			foreach (MappingItem mapping in _mappingList)
			{
				PropertyInfo property = _type.GetProperty(mapping.PropertyName);
				property.SetValue(value: ConvertHelper.GetValue(property.PropertyType, mapping.Control.Text), obj: _model, index: null);
			}
			return _model;
		}
		set
		{
			_model = value;
			foreach (MappingItem mapping in _mappingList)
			{
				if (_model == null)
				{
					mapping.Control.Text = string.Empty;
				}
				else
				{
					mapping.Control.Text = _type.GetProperty(mapping.PropertyName).GetValue(_model, null)?.ToString();
				}
			}
		}
	}

	public FormHelper()
	{
		_type = typeof(T);
		_mappingList = new List<MappingItem>();
	}

	public FormHelper<T> Map(IApcControl control, Expression<Func<T, object>> model)
	{
		MemberExpression memberInfo = ToolHelper.GetMemberInfo(model);
		return MapProperty(control, memberInfo.Member.Name);
	}

	private FormHelper<T> MapProperty(IApcControl control, string propertyName)
	{
		_mappingList.Add(new MappingItem
		{
			Control = control,
			PropertyName = propertyName
		});
		PropertyInfo property = _type.GetProperty(propertyName);
		DisplayAttribute attribute = AttributeHelper.GetAttribute<DisplayAttribute>(property);
		if (attribute != null)
		{
			control.Label = attribute.DisplayName;
		}
		else
		{
			control.Label = property.Name;
		}
		return this;
	}
}
