using System;
using System.Collections.Generic;
using System.Drawing;

namespace Controls.Controls;

/// <summary>
/// Một mục trên <see cref="SidebarMenu"/>: nút ở thanh bên, hoặc dòng trong menu con.
/// Mục có con (Children hoặc LoadChildren) mở menu con; mục không có con chạy Click.
/// </summary>
public class SidebarItem
{
	private static readonly IList<SidebarItem> Empty = new List<SidebarItem>();

	public SidebarItem(string text, Image icon = null, Action click = null)
	{
		Text = text;
		Icon = icon;
		Click = click;
	}

	public string Text { get; set; }

	public Image Icon { get; set; }

	/// <summary>Việc cần làm khi bấm (chỉ dùng cho mục không có con).</summary>
	public Action Click { get; set; }

	/// <summary>Kẻ một đường phân cách phía trên mục này.</summary>
	public bool SeparatorBefore { get; set; }

	public List<SidebarItem> Children { get; } = new List<SidebarItem>();

	/// <summary>
	/// Lấy danh sách con lúc mở menu (thay cho Children) - dùng khi nội dung phụ thuộc trạng thái lúc đó,
	/// vd. có hiện "Tạo bản cập nhật" hay không.
	/// </summary>
	public Func<IList<SidebarItem>> LoadChildren { get; set; }

	public object Tag { get; set; }

	public bool HasChildren => LoadChildren != null || Children.Count > 0;

	/// <summary>Thêm mục con, trả về chính mục cha để viết nối tiếp.</summary>
	public SidebarItem Add(SidebarItem child)
	{
		Children.Add(child);
		return this;
	}

	internal IList<SidebarItem> ResolveChildren()
	{
		if (LoadChildren != null)
		{
			return LoadChildren() ?? Empty;
		}
		return Children;
	}
}
