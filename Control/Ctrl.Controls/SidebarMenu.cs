using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Runtime.InteropServices;
using System.Threading;
using System.Windows.Forms;
using Controls.Helpers;
using Timer = System.Windows.Forms.Timer;

namespace Controls.Controls;

/// <summary>
/// Thanh menu bên trái của form chính (vẽ tay, không dùng Button/Panel con).
///
/// - Thu gọn: chỉ hiện icon; nút ☰ mở rộng/thu gọn có hiệu ứng trượt.
/// - Mục có con mở menu con dạng cửa sổ nổi (<see cref="SidebarFlyout"/>) khi rê chuột hoặc bấm;
///   menu con lồng nhau (cấp 3...) mở bên cạnh. Menu tự đóng khi chuột rời khỏi sidebar và menu,
///   khi bấm ra ngoài, khi nhấn Esc hoặc khi form chính di chuyển / mất focus.
/// - Danh sách dài: cuộn bằng con lăn chuột (cả sidebar và menu con).
/// Mọi kích thước tính ở 96 DPI rồi nhân theo DPI màn hình.
/// </summary>
[DefaultEvent("ExpandedChanged")]
public class SidebarMenu : Control, IMessageFilter
{
	private sealed class Row
	{
		public SidebarItem Item;
		public Rectangle Bounds;
		public bool Separator;
	}

	private readonly List<SidebarItem> _items = new List<SidebarItem>();
	private readonly List<Row> _rows = new List<Row>();
	private SidebarItem _actionItem;
	private string _title = string.Empty;
	private string _footerText = string.Empty;
	private bool _expanded;
	private int _scroll;
	private int _contentHeight;

	private Row _hoverRow;
	private bool _hoverToggle;
	private bool _hoverAction;
	private Row _pendingRow;

	private SidebarItem _openItem;
	private SidebarFlyout _flyout;
	private int _outsideMs;

	private readonly Timer _animTimer;
	private readonly Timer _hoverTimer;
	private readonly Timer _watchTimer;
	private int _animFrom;
	private int _animTo;
	private int _animStart;

	private readonly ToolTip _toolTip;
	private string _toolTipText;
	private bool _filterInstalled;
	private Form _hookedForm;

	public event EventHandler ExpandedChanged;

	/// <summary>Lỗi khi chạy Click của một mục (nếu không ai xử lý thì hiện MessageBox).</summary>
	public event EventHandler<ThreadExceptionEventArgs> ItemFailed;

	public SidebarMenu()
	{
		SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer
			| ControlStyles.ResizeRedraw, true);
		SetStyle(ControlStyles.Selectable, false);
		BackColor = SidebarTheme.Back;
		ExpandedWidth = DpiHelper.Scale(244);
		Width = CollapsedWidth;

		_animTimer = new Timer { Interval = 15 };
		_animTimer.Tick += AnimTimer_Tick;
		_hoverTimer = new Timer { Interval = 140 };
		_hoverTimer.Tick += HoverTimer_Tick;
		_watchTimer = new Timer { Interval = 100 };
		_watchTimer.Tick += WatchTimer_Tick;
		_toolTip = new ToolTip { InitialDelay = 350, ReshowDelay = 100, ShowAlways = true };
	}

	#region Thuộc tính

	public int CollapsedWidth => DpiHelper.Scale(58);

	[DefaultValue(244)]
	public int ExpandedWidth { get; set; }

	[DefaultValue("")]
	public string Title
	{
		get => _title;
		set { _title = value ?? string.Empty; Invalidate(); }
	}

	/// <summary>Dòng chữ nhỏ ở đáy (vd. ngày giao dịch), chỉ hiện khi mở rộng.</summary>
	[DefaultValue("")]
	public string FooterText
	{
		get => _footerText;
		set { _footerText = value ?? string.Empty; Invalidate(); }
	}

	/// <summary>Nút nổi bật ở đáy sidebar (vd. "Tìm kiếm mẫu biểu").</summary>
	[Browsable(false)]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
	public SidebarItem ActionItem
	{
		get => _actionItem;
		set { _actionItem = value; LayoutRows(); Invalidate(); }
	}

	[DefaultValue(false)]
	public bool Expanded
	{
		get => _expanded;
		set
		{
			if (_expanded == value)
			{
				return;
			}
			_expanded = value;
			CloseFlyouts();
			int target = value ? ExpandedWidth : CollapsedWidth;
			if (!IsHandleCreated || !Visible)
			{
				Width = target;
				ExpandedChanged?.Invoke(this, EventArgs.Empty);
				return;
			}
			_animFrom = Width;
			_animTo = target;
			_animStart = Environment.TickCount;
			_animTimer.Start();
		}
	}

	[Browsable(false)]
	public IList<SidebarItem> Items => _items.AsReadOnly();

	public void SetItems(IEnumerable<SidebarItem> items)
	{
		CloseFlyouts();
		_items.Clear();
		if (items != null)
		{
			_items.AddRange(items);
		}
		_scroll = 0;
		LayoutRows();
		RefreshHoverRow();
		Invalidate();
	}

	/// <summary>
	/// LayoutRows tạo lại toàn bộ Row: mục đang rê chuột / đang chờ mở menu con phải tính lại theo Row mới,
	/// nếu không sẽ giữ Row cũ (toạ độ cũ): mất tô sáng, menu con mở lệch chỗ.
	/// </summary>
	private void RefreshHoverRow()
	{
		if (!IsHandleCreated)
		{
			// Đang khởi tạo (Width đặt trong constructor, timer chưa có) hoặc chưa hiện: chưa có chuột nào để xét
			_hoverRow = null;
			_pendingRow = null;
			return;
		}
		_hoverTimer.Stop();
		_pendingRow = null;
		Point screen = Cursor.Position;
		_hoverRow = !_hoverToggle && !_hoverAction && IsCursorOverSidebar(screen) ? RowAt(PointToClient(screen)) : null;
		if (_hoverRow != null)
		{
			// Chuột đứng yên trên một mục có menu con: hẹn mở lại theo Row mới (như khi vừa rê tới)
			OnHoverRowChanged(_hoverRow);
		}
	}

	#endregion

	#region Kích thước

	private static int S(int px) => DpiHelper.Scale(px);

	private int Pad => S(8);
	private int HeaderHeight => S(54);
	private int RowHeight => S(42);
	private int SeparatorHeight => S(13);
	private int ActionHeight => S(40);
	private int IconSize => S(20);
	private int FooterHeight => _expanded ? S(30) : S(6);

	/// <summary>0 khi thu gọn, 1 khi mở rộng (dùng để hiện dần chữ trong lúc trượt).</summary>
	private float ExpandFraction
	{
		get
		{
			int range = ExpandedWidth - CollapsedWidth;
			if (range <= 0)
			{
				return 1f;
			}
			return Clamp((Width - CollapsedWidth) / (float)range, 0f, 1f);
		}
	}

	/// <summary>Ô vẽ nút ☰.</summary>
	private Rectangle ToggleRect => new Rectangle(Pad, (HeaderHeight - S(40)) / 2, CollapsedWidth - 2 * Pad, S(40));

	/// <summary>Vùng bấm để thu gọn/mở rộng: nút ☰, và cả dòng tiêu đề khi đang mở rộng.</summary>
	private Rectangle ToggleHitRect
	{
		get
		{
			Rectangle toggle = ToggleRect;
			if (Width > CollapsedWidth)
			{
				toggle.Width = Width - 2 * Pad;
			}
			return toggle;
		}
	}

	private Rectangle ActionRect
	{
		get
		{
			if (_actionItem == null)
			{
				return Rectangle.Empty;
			}
			return new Rectangle(Pad, Height - FooterHeight - S(8) - ActionHeight, Width - 2 * Pad, ActionHeight);
		}
	}

	/// <summary>Vùng chứa danh sách mục (giữa header và nút ở đáy).</summary>
	private Rectangle ListRect
	{
		get
		{
			int top = HeaderHeight + S(6);
			int bottom = _actionItem != null ? ActionRect.Top - S(10) : Height - FooterHeight - S(6);
			return new Rectangle(0, top, Width, Math.Max(0, bottom - top));
		}
	}

	private int MaxScroll => Math.Max(0, _contentHeight - ListRect.Height);

	private void LayoutRows()
	{
		_rows.Clear();
		Rectangle list = ListRect;
		int y = 0;
		foreach (SidebarItem item in _items)
		{
			if (item.SeparatorBefore && _rows.Count > 0)
			{
				_rows.Add(new Row { Separator = true, Bounds = new Rectangle(Pad, list.Top + y - _scroll, Width - 2 * Pad, SeparatorHeight) });
				y += SeparatorHeight;
			}
			_rows.Add(new Row
			{
				Item = item,
				Bounds = new Rectangle(Pad, list.Top + y - _scroll + S(2), Width - 2 * Pad, RowHeight - S(4)),
			});
			y += RowHeight;
		}
		_contentHeight = y;
		int max = MaxScroll;
		if (_scroll > max)
		{
			_scroll = max;
			LayoutRows();
		}
	}

	#endregion

	#region Vẽ

	protected override void OnResize(EventArgs e)
	{
		base.OnResize(e);
		LayoutRows();
		RefreshHoverRow();
	}

	protected override void OnPaint(PaintEventArgs e)
	{
		Graphics g = e.Graphics;
		g.SmoothingMode = SmoothingMode.AntiAlias;
		float f = ExpandFraction;

		// Viền phải
		using (Pen border = new Pen(SidebarTheme.Border))
		{
			g.DrawLine(border, Width - 1, 0, Width - 1, Height);
		}

		// Header: nút ☰ + tiêu đề
		Rectangle toggle = ToggleRect;
		if (_hoverToggle)
		{
			SidebarTheme.FillRound(g, ToggleHitRect, SidebarTheme.Hover, S(8));
		}
		SidebarTheme.DrawHamburger(g, toggle, SidebarTheme.Text);
		if (f > 0.05f && _title.Length > 0)
		{
			Rectangle titleRect = new Rectangle(toggle.Right + S(6), 0, Width - toggle.Right - S(6) - Pad, HeaderHeight);
			TextRenderer.DrawText(g, _title, SidebarTheme.TitleFont, titleRect, SidebarTheme.Fade(SidebarTheme.Text, f, BackColor),
				TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix | TextFormatFlags.SingleLine);
		}
		using (Pen line = new Pen(SidebarTheme.Divider))
		{
			g.DrawLine(line, Pad, HeaderHeight, Width - Pad - 1, HeaderHeight);
		}

		// Danh sách mục
		Rectangle list = ListRect;
		g.SetClip(list);
		foreach (Row row in _rows)
		{
			if (!row.Bounds.IntersectsWith(list))
			{
				continue;
			}
			if (row.Separator)
			{
				int cy = row.Bounds.Top + row.Bounds.Height / 2;
				using Pen sep = new Pen(SidebarTheme.Divider);
				g.DrawLine(sep, row.Bounds.Left + S(6), cy, row.Bounds.Right - S(6), cy);
				continue;
			}
			DrawRow(g, row, f);
		}
		g.ResetClip();

		// Bóng mờ báo còn mục phía trên / dưới
		if (_scroll > 0)
		{
			SidebarTheme.FadeEdge(g, new Rectangle(0, list.Top, Width - 1, S(18)), BackColor, top: true);
		}
		if (_scroll < MaxScroll)
		{
			SidebarTheme.FadeEdge(g, new Rectangle(0, list.Bottom - S(18), Width - 1, S(18)), BackColor, top: false);
		}

		// Nút ở đáy
		if (_actionItem != null)
		{
			Rectangle action = ActionRect;
			SidebarTheme.FillRound(g, action, _hoverAction ? SidebarTheme.AccentHover : SidebarTheme.Accent, S(10));
			int iconX = action.X + (CollapsedWidth - 2 * Pad - IconSize) / 2;
			if (_actionItem.Icon != null)
			{
				SidebarTheme.DrawIcon(g, _actionItem.Icon, new Rectangle(iconX, action.Y + (action.Height - IconSize) / 2, IconSize, IconSize));
			}
			if (f > 0.05f)
			{
				Rectangle textRect = new Rectangle(iconX + IconSize + S(12), action.Y, action.Right - iconX - IconSize - S(16), action.Height);
				TextRenderer.DrawText(g, _actionItem.Text, SidebarTheme.ActionFont, textRect, SidebarTheme.Fade(Color.White, f, SidebarTheme.Accent),
					TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix | TextFormatFlags.SingleLine);
			}
		}

		// Chân: ngày giao dịch...
		if (f > 0.6f && _footerText.Length > 0)
		{
			Rectangle footer = new Rectangle(Pad, Height - FooterHeight, Width - 2 * Pad, FooterHeight);
			TextRenderer.DrawText(g, _footerText, SidebarTheme.FooterFont, footer, SidebarTheme.Fade(SidebarTheme.TextMuted, (f - 0.6f) / 0.4f, BackColor),
				TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix | TextFormatFlags.SingleLine);
		}
	}

	private void DrawRow(Graphics g, Row row, float f)
	{
		Rectangle r = row.Bounds;
		bool open = row.Item == _openItem;
		if (open)
		{
			SidebarTheme.FillRound(g, r, SidebarTheme.Active, S(8));
			// Vạch nhấn bên trái
			Rectangle bar = new Rectangle(r.X + S(2), r.Y + S(9), S(3), r.Height - S(18));
			SidebarTheme.FillRound(g, bar, SidebarTheme.Accent, S(2));
		}
		else if (row == _hoverRow)
		{
			SidebarTheme.FillRound(g, r, SidebarTheme.Hover, S(8));
		}

		int iconX = r.X + (CollapsedWidth - 2 * Pad - IconSize) / 2;
		if (row.Item.Icon != null)
		{
			SidebarTheme.DrawIcon(g, row.Item.Icon, new Rectangle(iconX, r.Y + (r.Height - IconSize) / 2, IconSize, IconSize));
		}
		if (f > 0.05f)
		{
			int textLeft = iconX + IconSize + S(12);
			int chevron = row.Item.HasChildren ? S(18) : 0;
			Rectangle textRect = new Rectangle(textLeft, r.Y, r.Right - textLeft - chevron - S(6), r.Height);
			Color textColor = open ? SidebarTheme.AccentText : SidebarTheme.Text;
			TextRenderer.DrawText(g, row.Item.Text, SidebarTheme.ItemFont, textRect, SidebarTheme.Fade(textColor, f, BackColor),
				TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix | TextFormatFlags.SingleLine);
			if (chevron > 0 && f > 0.5f)
			{
				SidebarTheme.DrawChevron(g, new Rectangle(r.Right - chevron - S(4), r.Y, chevron, r.Height),
					SidebarTheme.Fade(SidebarTheme.TextMuted, (f - 0.5f) * 2f, BackColor));
			}
		}
	}

	#endregion

	#region Chuột

	private Row RowAt(Point p)
	{
		if (!ListRect.Contains(p))
		{
			return null;
		}
		foreach (Row row in _rows)
		{
			if (!row.Separator && row.Bounds.Contains(p))
			{
				return row;
			}
		}
		return null;
	}

	protected override void OnMouseMove(MouseEventArgs e)
	{
		base.OnMouseMove(e);
		bool toggle = ToggleHitRect.Contains(e.Location);
		bool action = _actionItem != null && ActionRect.Contains(e.Location);
		Row row = toggle || action ? null : RowAt(e.Location);

		if (toggle != _hoverToggle || action != _hoverAction || row != _hoverRow)
		{
			_hoverToggle = toggle;
			_hoverAction = action;
			Row previous = _hoverRow;
			_hoverRow = row;
			Invalidate();
			if (row != previous)
			{
				OnHoverRowChanged(row);
			}
		}
		Cursor = toggle || action || row != null ? Cursors.Hand : Cursors.Default;
		UpdateToolTip(toggle, action, row);
	}

	private void OnHoverRowChanged(Row row)
	{
		_hoverTimer.Stop();
		_pendingRow = null;
		if (row == null)
		{
			return;
		}
		if (!row.Item.HasChildren)
		{
			// Rê sang mục không có con: đóng menu con đang mở
			if (_flyout != null)
			{
				CloseFlyouts();
			}
			return;
		}
		if (row.Item == _openItem)
		{
			return;
		}
		if (_flyout != null)
		{
			OpenFlyout(row); // Đang mở menu khác: chuyển ngay
			return;
		}
		_pendingRow = row;
		_hoverTimer.Start();
	}

	private void HoverTimer_Tick(object sender, EventArgs e)
	{
		_hoverTimer.Stop();
		Row row = _pendingRow;
		_pendingRow = null;
		if (row != null && row == _hoverRow && row.Item != _openItem)
		{
			OpenFlyout(row);
		}
	}

	private void UpdateToolTip(bool toggle, bool action, Row row)
	{
		string text = null;
		if (toggle)
		{
			text = _expanded ? "Thu gọn menu" : "Mở rộng menu";
		}
		else if (ExpandFraction < 0.5f)
		{
			if (action)
			{
				text = _actionItem.Text;
			}
			else if (row != null && !row.Item.HasChildren)
			{
				text = row.Item.Text;
			}
		}
		if (text != _toolTipText)
		{
			_toolTipText = text;
			_toolTip.SetToolTip(this, text);
		}
	}

	protected override void OnMouseLeave(EventArgs e)
	{
		base.OnMouseLeave(e);
		_hoverTimer.Stop();
		_pendingRow = null;
		if (_hoverRow != null || _hoverToggle || _hoverAction)
		{
			_hoverRow = null;
			_hoverToggle = false;
			_hoverAction = false;
			Invalidate();
		}
	}

	protected override void OnMouseDown(MouseEventArgs e)
	{
		base.OnMouseDown(e);
		if (e.Button != MouseButtons.Left)
		{
			return;
		}
		if (ToggleHitRect.Contains(e.Location))
		{
			Expanded = !Expanded;
			return;
		}
		if (_actionItem != null && ActionRect.Contains(e.Location))
		{
			InvokeItem(_actionItem);
			return;
		}
		Row row = RowAt(e.Location);
		if (row == null)
		{
			CloseFlyouts();
			return;
		}
		if (row.Item.HasChildren)
		{
			if (row.Item == _openItem)
			{
				CloseFlyouts();
			}
			else
			{
				OpenFlyout(row);
			}
		}
		else
		{
			InvokeItem(row.Item);
		}
	}

	private void ScrollList(int wheelDelta)
	{
		if (MaxScroll == 0)
		{
			return;
		}
		int next = Clamp(_scroll - wheelDelta / 120 * RowHeight, 0, MaxScroll);
		if (next != _scroll)
		{
			CloseFlyouts();
			_scroll = next;
			LayoutRows();
			_hoverRow = RowAt(PointToClient(Cursor.Position));
			Invalidate();
		}
	}

	#endregion

	#region Menu con

	private void OpenFlyout(Row row)
	{
		CloseFlyouts();
		IList<SidebarItem> children;
		try
		{
			children = row.Item.ResolveChildren();
		}
		catch (Exception ex)
		{
			RaiseItemFailed(ex);
			return;
		}
		_openItem = row.Item;
		_flyout = new SidebarFlyout(this, row.Item.Text, children);
		Form form = FindForm();
		if (form != null)
		{
			_flyout.Owner = form;
		}
		Point screen = PointToScreen(new Point(Width + S(6), row.Bounds.Top - S(6)));
		_flyout.ShowAt(screen, PointToScreen(Point.Empty).X);
		_outsideMs = 0;
		_watchTimer.Start();
		Invalidate();
	}

	/// <summary>Đóng mọi menu con đang mở.</summary>
	public void CloseFlyouts()
	{
		_watchTimer.Stop();
		_outsideMs = 0;
		if (_flyout != null)
		{
			SidebarFlyout flyout = _flyout;
			_flyout = null;
			flyout.CloseTree();
		}
		if (_openItem != null)
		{
			_openItem = null;
			Invalidate();
		}
	}

	[DllImport("user32.dll")]
	internal static extern IntPtr WindowFromPoint(Point point);

	/// <summary>
	/// Con trỏ đang thật sự nằm trên sidebar. Chỉ so toạ độ là chưa đủ: một cửa sổ khác (form hồ sơ dạng cửa sổ,
	/// hộp thoại) có thể đang đè lên vùng sidebar, khi đó chuột/con lăn thuộc về cửa sổ đó.
	/// </summary>
	private bool IsCursorOverSidebar(Point screen)
	{
		return IsHandleCreated && Visible && RectangleToScreen(ClientRectangle).Contains(screen) && WindowFromPoint(screen) == Handle;
	}

	private bool IsCursorOverMenus(Point screen)
	{
		if (IsCursorOverSidebar(screen))
		{
			return true;
		}
		return _flyout != null && _flyout.FindAt(screen) != null;
	}

	private void WatchTimer_Tick(object sender, EventArgs e)
	{
		if (_flyout == null)
		{
			_watchTimer.Stop();
			return;
		}
		if (IsCursorOverMenus(Cursor.Position))
		{
			_outsideMs = 0;
			return;
		}
		_outsideMs += _watchTimer.Interval;
		if (_outsideMs >= 450)
		{
			CloseFlyouts();
		}
	}

	/// <summary>
	/// Đóng menu rồi chạy Click của mục. Hoãn bằng BeginInvoke: lệnh thường được gọi từ sự kiện chuột của chính menu con,
	/// không đóng cửa sổ đó ngay giữa lúc nó đang xử lý; menu cũng đóng hẳn trước khi form/hộp thoại mở ra.
	/// </summary>
	internal void InvokeItem(SidebarItem item)
	{
		BeginInvoke((MethodInvoker)delegate
		{
			CloseFlyouts();
			if (item?.Click == null)
			{
				return;
			}
			try
			{
				item.Click();
			}
			catch (Exception ex)
			{
				RaiseItemFailed(ex);
			}
		});
	}

	internal void RaiseItemFailed(Exception ex)
	{
		if (ItemFailed != null)
		{
			ItemFailed(this, new ThreadExceptionEventArgs(ex));
		}
		else
		{
			MessageBox.Show(ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
		}
	}

	#endregion

	#region Animation

	private void AnimTimer_Tick(object sender, EventArgs e)
	{
		const float duration = 170f;
		float t = Clamp((Environment.TickCount - _animStart) / duration, 0f, 1f);
		float eased = 1f - (float)Math.Pow(1f - t, 3); // ease-out
		Width = _animFrom + (int)Math.Round((_animTo - _animFrom) * eased);
		if (t >= 1f)
		{
			_animTimer.Stop();
			Width = _animTo;
			ExpandedChanged?.Invoke(this, EventArgs.Empty);
		}
	}

	#endregion

	#region Bấm ra ngoài / Esc / con lăn / form di chuyển

	private const int WM_KEYDOWN = 0x0100;
	private const int WM_LBUTTONDOWN = 0x0201;
	private const int WM_RBUTTONDOWN = 0x0204;
	private const int WM_MBUTTONDOWN = 0x0207;
	private const int WM_NCLBUTTONDOWN = 0x00A1;
	private const int WM_NCRBUTTONDOWN = 0x00A4;
	private const int WM_MOUSEWHEEL = 0x020A;

	bool IMessageFilter.PreFilterMessage(ref Message m)
	{
		switch (m.Msg)
		{
			case WM_LBUTTONDOWN:
			case WM_RBUTTONDOWN:
			case WM_MBUTTONDOWN:
			case WM_NCLBUTTONDOWN:
			case WM_NCRBUTTONDOWN:
				if (_flyout != null && !IsCursorOverMenus(Cursor.Position))
				{
					CloseFlyouts();
				}
				return false;
			case WM_KEYDOWN:
				if (_flyout != null && (Keys)(int)(long)m.WParam == Keys.Escape)
				{
					CloseFlyouts();
					return true;
				}
				return false;
			case WM_MOUSEWHEEL:
			{
				// Con lăn đi tới control đang có focus, không phải control dưới chuột: tự chuyển cho sidebar / menu con.
				Point p = Cursor.Position;
				int delta = (short)(((long)m.WParam >> 16) & 0xFFFF);
				SidebarFlyout target = _flyout?.FindAt(p);
				if (target != null)
				{
					target.ScrollBy(delta);
					return true;
				}
				if (IsCursorOverSidebar(p))
				{
					ScrollList(delta);
					return true;
				}
				return false;
			}
			default:
				return false;
		}
	}

	protected override void OnHandleCreated(EventArgs e)
	{
		base.OnHandleCreated(e);
		if (!_filterInstalled && !DesignMode)
		{
			Application.AddMessageFilter(this);
			_filterInstalled = true;
		}
		HookForm();
	}

	protected override void OnParentChanged(EventArgs e)
	{
		base.OnParentChanged(e);
		HookForm();
	}

	private void HookForm()
	{
		Form form = FindForm();
		if (form == _hookedForm)
		{
			return;
		}
		if (_hookedForm != null)
		{
			_hookedForm.Deactivate -= Form_Changed;
			_hookedForm.Move -= Form_Changed;
			_hookedForm.Resize -= Form_Changed;
		}
		_hookedForm = form;
		if (form != null)
		{
			form.Deactivate += Form_Changed;
			form.Move += Form_Changed;
			form.Resize += Form_Changed;
		}
	}

	private void Form_Changed(object sender, EventArgs e)
	{
		// Menu con không nhận focus nên form chính vẫn active khi dùng menu; Deactivate = chuyển sang app/cửa sổ khác.
		CloseFlyouts();
	}

	protected override void Dispose(bool disposing)
	{
		if (disposing)
		{
			CloseFlyouts();
			if (_filterInstalled)
			{
				Application.RemoveMessageFilter(this);
				_filterInstalled = false;
			}
			if (_hookedForm != null)
			{
				_hookedForm.Deactivate -= Form_Changed;
				_hookedForm.Move -= Form_Changed;
				_hookedForm.Resize -= Form_Changed;
				_hookedForm = null;
			}
			_animTimer.Dispose();
			_hoverTimer.Dispose();
			_watchTimer.Dispose();
			_toolTip.Dispose();
		}
		base.Dispose(disposing);
	}

	#endregion

	internal static int Clamp(int v, int min, int max) => v < min ? min : (v > max ? max : v);

	internal static float Clamp(float v, float min, float max) => v < min ? min : (v > max ? max : v);
}

/// <summary>
/// Menu con nổi cạnh sidebar: cửa sổ không lấy focus (form chính vẫn active), có bóng đổ, bo góc (Windows 11),
/// tự canh theo mép màn hình, cuộn khi dài, mở menu con lồng nhau bên cạnh.
/// </summary>
internal sealed class SidebarFlyout : Form
{
	private sealed class Row
	{
		public SidebarItem Item;
		public Rectangle Bounds;
		public bool Separator;
	}

	private readonly SidebarMenu _owner;
	private readonly string _header;
	private readonly List<Row> _rows = new List<Row>();
	private readonly IList<SidebarItem> _items;
	private int _scroll;
	private int _contentHeight;
	private Row _hoverRow;
	private Row _pendingRow;
	private SidebarItem _openItem;
	private SidebarFlyout _child;
	private readonly System.Windows.Forms.Timer _hoverTimer;

	public SidebarFlyout(SidebarMenu owner, string header, IList<SidebarItem> items)
	{
		_owner = owner;
		_header = header;
		_items = items ?? new List<SidebarItem>();
		FormBorderStyle = FormBorderStyle.None;
		ShowInTaskbar = false;
		StartPosition = FormStartPosition.Manual;
		AutoScaleMode = AutoScaleMode.None;
		BackColor = SidebarTheme.FlyoutBack;
		Font = SidebarTheme.FlyoutFont;
		SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer
			| ControlStyles.ResizeRedraw, true);
		_hoverTimer = new System.Windows.Forms.Timer { Interval = 120 };
		_hoverTimer.Tick += HoverTimer_Tick;
	}

	private static int S(int px) => DpiHelper.Scale(px);

	private int Pad => S(6);
	private int HeaderHeight => string.IsNullOrEmpty(_header) ? 0 : S(34);
	private int RowHeight => S(34);
	private int SeparatorHeight => S(9);
	private int IconSize => S(18);
	private int ChevronWidth => S(22);

	private Rectangle ListRect => new Rectangle(0, Pad + HeaderHeight, Width, Math.Max(0, Height - 2 * Pad - HeaderHeight));

	private int MaxScroll => Math.Max(0, _contentHeight - ListRect.Height);

	protected override bool ShowWithoutActivation => true;

	protected override CreateParams CreateParams
	{
		get
		{
			CreateParams cp = base.CreateParams;
			cp.ExStyle |= 0x08000000 /* WS_EX_NOACTIVATE */ | 0x00000080 /* WS_EX_TOOLWINDOW */;
			cp.ClassStyle |= 0x00020000; // CS_DROPSHADOW
			return cp;
		}
	}

	protected override void WndProc(ref Message m)
	{
		const int WM_MOUSEACTIVATE = 0x0021;
		const int MA_NOACTIVATE = 3;
		if (m.Msg == WM_MOUSEACTIVATE)
		{
			m.Result = (IntPtr)MA_NOACTIVATE; // bấm vào menu không cướp focus của form chính
			return;
		}
		base.WndProc(ref m);
	}

	/// <summary>Hiện menu tại góc trên-trái <paramref name="screen"/>; tràn phải thì lật sang trái của <paramref name="flipRightEdge"/>.</summary>
	public void ShowAt(Point screen, int flipRightEdge)
	{
		int width = MeasureWidth();
		_contentHeight = 0;
		foreach (SidebarItem item in _items)
		{
			if (item.SeparatorBefore && _contentHeight > 0)
			{
				_contentHeight += SeparatorHeight;
			}
			_contentHeight += RowHeight;
		}
		if (_items.Count == 0)
		{
			_contentHeight = RowHeight; // dòng "Không có mục nào"
		}
		Rectangle wa = Screen.FromPoint(screen).WorkingArea;
		int height = Math.Min(_contentHeight + HeaderHeight + 2 * Pad, wa.Height);
		int x = screen.X;
		if (x + width > wa.Right)
		{
			x = Math.Max(wa.Left, flipRightEdge - width);
		}
		int y = screen.Y;
		if (y + height > wa.Bottom)
		{
			y = wa.Bottom - height;
		}
		if (y < wa.Top)
		{
			y = wa.Top;
		}
		Bounds = new Rectangle(x, y, width, height);
		LayoutRows();
		Show();
		RoundCorners();
	}

	private int MeasureWidth()
	{
		int text = 0;
		foreach (SidebarItem item in _items)
		{
			text = Math.Max(text, TextRenderer.MeasureText(item.Text ?? string.Empty, SidebarTheme.FlyoutFont).Width);
		}
		int header = string.IsNullOrEmpty(_header) ? 0 : TextRenderer.MeasureText(_header, SidebarTheme.FlyoutHeaderFont).Width + S(28);
		int width = Math.Max(text + Pad * 2 + S(44) + ChevronWidth + S(8), header);
		return SidebarMenu.Clamp(width, S(210), S(460));
	}

	private void LayoutRows()
	{
		_rows.Clear();
		Rectangle list = ListRect;
		int y = 0;
		foreach (SidebarItem item in _items)
		{
			if (item.SeparatorBefore && _rows.Count > 0)
			{
				_rows.Add(new Row { Separator = true, Bounds = new Rectangle(Pad, list.Top + y - _scroll, Width - 2 * Pad, SeparatorHeight) });
				y += SeparatorHeight;
			}
			_rows.Add(new Row { Item = item, Bounds = new Rectangle(Pad, list.Top + y - _scroll + S(1), Width - 2 * Pad, RowHeight - S(2)) });
			y += RowHeight;
		}
	}

	[DllImport("dwmapi.dll")]
	private static extern int DwmSetWindowAttribute(IntPtr hwnd, int attribute, ref int value, int size);

	private void RoundCorners()
	{
		try
		{
			int preference = 3; // DWMWCP_ROUNDSMALL (Windows 11); Windows cũ bỏ qua
			DwmSetWindowAttribute(Handle, 33 /* DWMWA_WINDOW_CORNER_PREFERENCE */, ref preference, sizeof(int));
		}
		catch (Exception)
		{
		}
	}

	protected override void OnPaint(PaintEventArgs e)
	{
		Graphics g = e.Graphics;
		g.SmoothingMode = SmoothingMode.AntiAlias;
		using (Pen border = new Pen(SidebarTheme.FlyoutBorder))
		{
			g.DrawRectangle(border, 0, 0, Width - 1, Height - 1);
		}
		if (HeaderHeight > 0)
		{
			Rectangle header = new Rectangle(Pad + S(10), Pad, Width - 2 * Pad - S(20), HeaderHeight);
			TextRenderer.DrawText(g, _header, SidebarTheme.FlyoutHeaderFont, header, SidebarTheme.TextMuted,
				TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix | TextFormatFlags.SingleLine);
			using Pen line = new Pen(SidebarTheme.Divider);
			g.DrawLine(line, Pad + S(6), Pad + HeaderHeight - 1, Width - Pad - S(6), Pad + HeaderHeight - 1);
		}

		Rectangle list = ListRect;
		if (_items.Count == 0)
		{
			TextRenderer.DrawText(g, "Không có mục nào", SidebarTheme.FlyoutFont, new Rectangle(Pad + S(12), list.Top, list.Width - S(24), RowHeight),
				SidebarTheme.TextMuted, TextFormatFlags.VerticalCenter | TextFormatFlags.NoPrefix | TextFormatFlags.SingleLine);
			return;
		}
		g.SetClip(list);
		foreach (Row row in _rows)
		{
			if (!row.Bounds.IntersectsWith(list))
			{
				continue;
			}
			Rectangle r = row.Bounds;
			if (row.Separator)
			{
				int cy = r.Top + r.Height / 2;
				using Pen sep = new Pen(SidebarTheme.Divider);
				g.DrawLine(sep, r.Left + S(8), cy, r.Right - S(8), cy);
				continue;
			}
			bool open = row.Item == _openItem;
			if (open)
			{
				SidebarTheme.FillRound(g, r, SidebarTheme.Active, S(6));
			}
			else if (row == _hoverRow)
			{
				SidebarTheme.FillRound(g, r, SidebarTheme.FlyoutHover, S(6));
			}
			int iconX = r.X + S(10);
			if (row.Item.Icon != null)
			{
				SidebarTheme.DrawIcon(g, row.Item.Icon, new Rectangle(iconX, r.Y + (r.Height - IconSize) / 2, IconSize, IconSize));
			}
			int textLeft = iconX + IconSize + S(12);
			int chevron = row.Item.HasChildren ? ChevronWidth : 0;
			Rectangle textRect = new Rectangle(textLeft, r.Y, r.Right - textLeft - chevron - S(6), r.Height);
			TextRenderer.DrawText(g, row.Item.Text, SidebarTheme.FlyoutFont, textRect, open ? SidebarTheme.AccentText : SidebarTheme.Text,
				TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix | TextFormatFlags.SingleLine);
			if (chevron > 0)
			{
				SidebarTheme.DrawChevron(g, new Rectangle(r.Right - chevron - S(2), r.Y, chevron, r.Height), SidebarTheme.TextMuted);
			}
		}
		g.ResetClip();
		if (_scroll > 0)
		{
			SidebarTheme.FadeEdge(g, new Rectangle(1, list.Top, Width - 2, S(16)), BackColor, top: true);
		}
		if (_scroll < MaxScroll)
		{
			SidebarTheme.FadeEdge(g, new Rectangle(1, list.Bottom - S(16), Width - 2, S(16)), BackColor, top: false);
		}
	}

	private Row RowAt(Point p)
	{
		if (!ListRect.Contains(p))
		{
			return null;
		}
		foreach (Row row in _rows)
		{
			if (!row.Separator && row.Bounds.Contains(p))
			{
				return row;
			}
		}
		return null;
	}

	protected override void OnMouseMove(MouseEventArgs e)
	{
		base.OnMouseMove(e);
		Row row = RowAt(e.Location);
		Cursor = row != null ? Cursors.Hand : Cursors.Default;
		if (row == _hoverRow)
		{
			return;
		}
		_hoverRow = row;
		Invalidate();
		_hoverTimer.Stop();
		_pendingRow = null;
		if (row == null)
		{
			return;
		}
		if (!row.Item.HasChildren)
		{
			CloseChild();
			return;
		}
		if (row.Item == _openItem)
		{
			return;
		}
		if (_child != null)
		{
			OpenChild(row);
			return;
		}
		_pendingRow = row;
		_hoverTimer.Start();
	}

	private void HoverTimer_Tick(object sender, EventArgs e)
	{
		_hoverTimer.Stop();
		Row row = _pendingRow;
		_pendingRow = null;
		if (row != null && row == _hoverRow && row.Item != _openItem)
		{
			OpenChild(row);
		}
	}

	protected override void OnMouseLeave(EventArgs e)
	{
		base.OnMouseLeave(e);
		_hoverTimer.Stop();
		_pendingRow = null;
		if (_hoverRow != null)
		{
			_hoverRow = null;
			Invalidate();
		}
	}

	protected override void OnMouseDown(MouseEventArgs e)
	{
		base.OnMouseDown(e);
		if (e.Button != MouseButtons.Left)
		{
			return;
		}
		Row row = RowAt(e.Location);
		if (row == null)
		{
			return;
		}
		if (row.Item.HasChildren)
		{
			if (row.Item != _openItem)
			{
				OpenChild(row);
			}
			return;
		}
		_owner.InvokeItem(row.Item);
	}

	private void OpenChild(Row row)
	{
		CloseChild();
		IList<SidebarItem> children;
		try
		{
			children = row.Item.ResolveChildren();
		}
		catch (Exception ex)
		{
			_owner.RaiseItemFailed(ex);
			return;
		}
		_openItem = row.Item;
		_child = new SidebarFlyout(_owner, null, children) { Owner = Owner };
		Point screen = PointToScreen(new Point(Width - S(2), row.Bounds.Top - Pad));
		_child.ShowAt(screen, Left + S(2));
		Invalidate();
	}

	private void CloseChild()
	{
		if (_child != null)
		{
			SidebarFlyout child = _child;
			_child = null;
			child.CloseTree();
		}
		if (_openItem != null)
		{
			_openItem = null;
			Invalidate();
		}
	}

	public void CloseTree()
	{
		_hoverTimer.Stop();
		CloseChild();
		Close();
	}

	/// <summary>Menu (trong chuỗi menu con, ưu tiên cấp sâu nhất) chứa điểm màn hình.</summary>
	public SidebarFlyout FindAt(Point screen)
	{
		SidebarFlyout deeper = _child?.FindAt(screen);
		if (deeper != null)
		{
			return deeper;
		}
		return !IsDisposed && Visible && Bounds.Contains(screen) && SidebarMenu.WindowFromPoint(screen) == Handle ? this : null;
	}

	public void ScrollBy(int wheelDelta)
	{
		if (MaxScroll == 0)
		{
			return;
		}
		int next = SidebarMenu.Clamp(_scroll - wheelDelta / 120 * RowHeight, 0, MaxScroll);
		if (next == _scroll)
		{
			return;
		}
		CloseChild();
		_scroll = next;
		LayoutRows();
		_hoverRow = RowAt(PointToClient(Cursor.Position));
		Invalidate();
	}

	protected override void Dispose(bool disposing)
	{
		if (disposing)
		{
			_hoverTimer.Dispose();
		}
		base.Dispose(disposing);
	}
}

/// <summary>Màu, font và hàm vẽ dùng chung cho sidebar và menu con.</summary>
internal static class SidebarTheme
{
	private const string FontName = "Segoe UI";

	public static readonly Font ItemFont = new Font(FontName, 10f, FontStyle.Regular, GraphicsUnit.Point);
	public static readonly Font TitleFont = new Font(FontName, 10.5f, FontStyle.Bold, GraphicsUnit.Point);
	public static readonly Font ActionFont = new Font(FontName, 10f, FontStyle.Bold, GraphicsUnit.Point);
	public static readonly Font FooterFont = new Font(FontName, 8.5f, FontStyle.Regular, GraphicsUnit.Point);
	public static readonly Font FlyoutFont = new Font(FontName, 10f, FontStyle.Regular, GraphicsUnit.Point);
	public static readonly Font FlyoutHeaderFont = new Font(FontName, 9f, FontStyle.Bold, GraphicsUnit.Point);

	public static readonly Color Back = Color.FromArgb(247, 250, 254);
	public static readonly Color Border = Color.FromArgb(221, 229, 240);
	public static readonly Color Divider = Color.FromArgb(228, 234, 243);
	public static readonly Color Text = Color.FromArgb(33, 41, 54);
	public static readonly Color TextMuted = Color.FromArgb(108, 120, 138);
	public static readonly Color Hover = Color.FromArgb(232, 240, 252);
	public static readonly Color Active = Color.FromArgb(219, 234, 254);
	public static readonly Color Accent = AppTheme.Colors.Primary;
	public static readonly Color AccentHover = Color.FromArgb(56, 142, 245);
	public static readonly Color AccentText = Color.FromArgb(24, 92, 186);
	public static readonly Color FlyoutBack = Color.White;
	public static readonly Color FlyoutBorder = Color.FromArgb(214, 223, 235);
	public static readonly Color FlyoutHover = Color.FromArgb(236, 243, 253);

	/// <summary>Trộn màu chữ với nền theo độ hiện <paramref name="alpha"/> (0..1) - TextRenderer không vẽ được chữ trong suốt.</summary>
	public static Color Fade(Color color, float alpha, Color background)
	{
		alpha = SidebarMenu.Clamp(alpha, 0f, 1f);
		return Color.FromArgb(
			(int)(background.R + (color.R - background.R) * alpha),
			(int)(background.G + (color.G - background.G) * alpha),
			(int)(background.B + (color.B - background.B) * alpha));
	}

	public static GraphicsPath RoundRect(Rectangle r, int radius)
	{
		GraphicsPath path = new GraphicsPath();
		int d = Math.Min(radius * 2, Math.Min(r.Width, r.Height));
		if (d <= 1)
		{
			path.AddRectangle(r);
			return path;
		}
		path.AddArc(r.X, r.Y, d, d, 180, 90);
		path.AddArc(r.Right - d, r.Y, d, d, 270, 90);
		path.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
		path.AddArc(r.X, r.Bottom - d, d, d, 90, 90);
		path.CloseFigure();
		return path;
	}

	public static void FillRound(Graphics g, Rectangle r, Color color, int radius)
	{
		using GraphicsPath path = RoundRect(r, radius);
		using SolidBrush brush = new SolidBrush(color);
		g.FillPath(brush, path);
	}

	public static void DrawIcon(Graphics g, Image icon, Rectangle r)
	{
		InterpolationMode mode = g.InterpolationMode;
		PixelOffsetMode offset = g.PixelOffsetMode;
		g.InterpolationMode = InterpolationMode.HighQualityBicubic;
		g.PixelOffsetMode = PixelOffsetMode.HighQuality;
		g.DrawImage(icon, r);
		g.InterpolationMode = mode;
		g.PixelOffsetMode = offset;
	}

	public static void DrawHamburger(Graphics g, Rectangle r, Color color)
	{
		int w = DpiHelper.Scale(18);
		int gap = DpiHelper.Scale(5);
		float x = r.X + (r.Width - w) / 2f;
		float cy = r.Y + r.Height / 2f;
		using Pen pen = new Pen(color, Math.Max(1.5f, DpiHelper.Scale(2) * 0.9f)) { StartCap = LineCap.Round, EndCap = LineCap.Round };
		g.DrawLine(pen, x, cy - gap, x + w, cy - gap);
		g.DrawLine(pen, x, cy, x + w, cy);
		g.DrawLine(pen, x, cy + gap, x + w, cy + gap);
	}

	public static void DrawChevron(Graphics g, Rectangle r, Color color)
	{
		float s = DpiHelper.Scale(4);
		float cx = r.X + r.Width / 2f;
		float cy = r.Y + r.Height / 2f;
		using Pen pen = new Pen(color, Math.Max(1.4f, DpiHelper.Scale(2) * 0.8f)) { StartCap = LineCap.Round, EndCap = LineCap.Round, LineJoin = LineJoin.Round };
		g.DrawLines(pen, new[] { new PointF(cx - s / 2, cy - s), new PointF(cx + s / 2, cy), new PointF(cx - s / 2, cy + s) });
	}

	/// <summary>Dải mờ dần ở mép trên/dưới vùng cuộn, báo còn nội dung.</summary>
	public static void FadeEdge(Graphics g, Rectangle r, Color background, bool top)
	{
		if (r.Width <= 0 || r.Height <= 0)
		{
			return;
		}
		Color solid = Color.FromArgb(230, background);
		Color clear = Color.FromArgb(0, background);
		using LinearGradientBrush brush = new LinearGradientBrush(r, top ? solid : clear, top ? clear : solid, LinearGradientMode.Vertical);
		g.FillRectangle(brush, r);
	}
}
