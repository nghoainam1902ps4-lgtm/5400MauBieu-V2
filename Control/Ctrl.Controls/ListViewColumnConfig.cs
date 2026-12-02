using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Windows.Forms;
using Models.Helpers;

namespace Controls.Controls;

public class ListViewColumnConfig
{
	private ListView_MB _listViewMb;

	public List<ListViewColumnItemConfig> Columns;

	public ListViewColumnConfig(ListView_MB listViewMb)
	{
		_listViewMb = listViewMb;
		Columns = new List<ListViewColumnItemConfig>();
	}

	public ListViewColumnConfig Ignore<T>(Expression<Func<T, object>> expression)
	{
		MemberExpression member = ToolHelper.GetMemberInfo(expression);
		Columns.RemoveAll((ListViewColumnItemConfig m) => m.Name == member.Member.Name);
		return this;
	}

	public ListViewColumnConfig Width(string colName, string width)
	{
		ListViewColumnItemConfig listViewColumnItemConfig = Columns.Single((ListViewColumnItemConfig m) => m.Name == colName);
		if (listViewColumnItemConfig != null)
		{
			if (width.EndsWith("%"))
			{
				listViewColumnItemConfig.Width = (int)((double)_listViewMb.Width * ((double)int.Parse(width.Replace("%", "")) * 0.01));
			}
			else
			{
				listViewColumnItemConfig.Width = int.Parse(width);
			}
		}
		return this;
	}

	public void Done()
	{
		foreach (ListViewColumnItemConfig column in Columns)
		{
			ColumnHeader columnHeader = new ColumnHeader();
			columnHeader.Text = column.Text;
			columnHeader.Name = column.Name;
			if (column.Width.HasValue)
			{
				columnHeader.Width = column.Width.Value;
			}
			_listViewMb.Columns.Add(columnHeader);
		}
	}
}
