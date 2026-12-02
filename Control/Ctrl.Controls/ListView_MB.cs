using System.Collections.Generic;
using System.Reflection;
using System.Windows.Forms;
using Controls.Helpers;
using Models.Attributes;
using Models.Helpers;

namespace Controls.Controls;

public class ListView_MB : ListView
{
	private ListViewColumnConfig _listViewColumnConfig;

	public ListView_MB()
	{
		base.GridLines = true;
		base.MultiSelect = true;
		base.ShowGroups = false;
		base.View = View.Details;
		base.FullRowSelect = true;
		Cursor = Cursors.Hand;
		Font = FontHelper.GetFont(FontType.ListView);
	}

	public ListViewColumnConfig ColumnConfig<T>()
	{
		_listViewColumnConfig = new ListViewColumnConfig(this);
		PropertyInfo[] properties = typeof(T).GetProperties();
		foreach (PropertyInfo obj in properties)
		{
			string name = obj.Name;
			string text = obj.Name;
			DisplayAttribute attribute = AttributeHelper.GetAttribute<DisplayAttribute>(obj);
			if (attribute != null)
			{
				text = attribute.DisplayName;
			}
			_listViewColumnConfig.Columns.Add(new ListViewColumnItemConfig
			{
				Name = name,
				Text = text
			});
		}
		return _listViewColumnConfig;
	}

	public void BindData<T>(List<T> list)
	{
		base.Items.Clear();
		if (list == null)
		{
			return;
		}
		foreach (T item in list)
		{
			ListViewItem listViewItem = new ListViewItem
			{
				Tag = item
			};
			for (int i = 0; i < base.Columns.Count; i++)
			{
				object value = typeof(T).GetProperty(base.Columns[i].Name).GetValue(item, null);
				if (value != null)
				{
					if (i == 0)
					{
						listViewItem.Text = value.ToString();
					}
					else
					{
						listViewItem.SubItems.Add(value.ToString());
					}
				}
			}
			base.Items.Add(listViewItem);
		}
	}

	public T GetSelected<T>()
	{
		if (base.SelectedItems != null && base.SelectedItems.Count > 0 && base.SelectedItems[0].Tag != null)
		{
			return (T)base.SelectedItems[0].Tag;
		}
		return default(T);
	}
}
