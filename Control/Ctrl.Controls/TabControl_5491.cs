using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using Controls.Helpers;

namespace Controls.Controls;

/// <summary>
/// TabControl vẽ lại theo cùng phong cách với sidebar / menu con (<see cref="SidebarMenu"/>):
/// dải tab nền sáng, tab đang chọn nổi lên liền với vùng nội dung (bo góc trên, vạch nhấn xanh),
/// tab khác sáng nền khi rê chuột, nút × trên mỗi tab, bấm chuột giữa để đóng tab.
///
/// Vẫn là <see cref="TabControl"/> thật (TabPages, SelectedIndex, GetTabRect... như cũ); chỉ thay phần vẽ.
/// Control không tự đóng tab: bấm × hoặc chuột giữa phát sự kiện <see cref="TabCloseRequested"/>.
/// </summary>
public class TabControl_5491 : TabControl
{
	private int _hoverIndex = -1;
	private bool _hoverClose;
	private int _pressedCloseIndex = -1;

	/// <summary>Người dùng bấm × hoặc bấm chuột giữa lên một tab.</summary>
	public event EventHandler<TabCloseRequestedEventArgs> TabCloseRequested;

	public TabControl_5491()
	{
		SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer
			| ControlStyles.ResizeRedraw, true);
		DrawMode = TabDrawMode.Normal;
		SizeMode = TabSizeMode.Normal;
		ItemSize = new Size(S(100), S(36)); // Normal: chỉ dùng chiều cao, chiều rộng theo chữ + Padding
		Padding = new Point(S(20), S(4)); // chừa chỗ cho nút × bên phải chữ
	}

	private static int S(int px) => DpiHelper.Scale(px);

	/// <summary>Màu nền vùng nội dung (trùng nền các form mở trong tab).</summary>
	public static Color ContentBack => AppTheme.Colors.PrimaryBackgroundLight;

	// Dải tab đậm hơn hẳn nền nội dung: tab đang chọn (cùng màu nội dung) nổi lên, tab khác chìm xuống.
	private static readonly Color StripBack = Color.FromArgb(225, 232, 242);
	private static readonly Color StripLine = Color.FromArgb(200, 211, 226);
	private static readonly Color TabHover = Color.FromArgb(237, 242, 249);
	private static readonly Color TabDivider = Color.FromArgb(193, 204, 219);
	private static readonly Color InactiveText = Color.FromArgb(84, 96, 114);
	private static readonly Color CloseHover = Color.FromArgb(212, 222, 237);
	private static readonly Font SelectedFont = new Font("Segoe UI Semibold", 10f, FontStyle.Regular, GraphicsUnit.Point);

	/// <summary>Chiều cao dải tab (tab native bắt đầu ở y = 2).</summary>
	private int StripHeight => ItemSize.Height + 2;

	/// <summary>Trang nội dung phủ hết phần dưới dải tab, không còn viền 3D của TabControl gốc.</summary>
	public override Rectangle DisplayRectangle
	{
		get
		{
			int top = StripHeight;
			return new Rectangle(0, top, Width, Math.Max(0, Height - top));
		}
	}

	#region Vị trí

	/// <summary>Khung vẽ của tab (hẹp hơn ô native một chút để các tab tách nhau).</summary>
	private Rectangle TabBody(int index)
	{
		Rectangle r = GetTabRect(index);
		int top = S(5);
		return new Rectangle(r.X + S(2), top, r.Width - S(4), StripHeight - top);
	}

	/// <summary>Ô nút × của tab.</summary>
	public Rectangle GetCloseButtonRect(int index)
	{
		Rectangle body = TabBody(index);
		int size = S(20);
		return new Rectangle(body.Right - S(8) - size, body.Y + (body.Height - size) / 2, size, size);
	}

	private int TabAt(Point p)
	{
		if (p.Y >= StripHeight)
		{
			return -1;
		}
		for (int i = 0; i < TabCount; i++)
		{
			if (GetTabRect(i).Contains(p))
			{
				return i;
			}
		}
		return -1;
	}

	#endregion

	#region Vẽ

	protected override void OnPaintBackground(PaintEventArgs e)
	{
		// Vẽ hết trong OnPaint
	}

	protected override void OnPaint(PaintEventArgs e)
	{
		Graphics g = e.Graphics;
		g.SmoothingMode = SmoothingMode.AntiAlias;
		int strip = StripHeight;

		using (SolidBrush back = new SolidBrush(StripBack))
		{
			g.FillRectangle(back, 0, 0, Width, strip);
		}
		using (SolidBrush content = new SolidBrush(ContentBack))
		{
			g.FillRectangle(content, 0, strip, Width, Height - strip);
		}
		using (Pen line = new Pen(StripLine))
		{
			g.DrawLine(line, 0, strip - 1, Width, strip - 1);
		}

		int selected = SelectedIndex;
		for (int i = 0; i < TabCount; i++)
		{
			if (i != selected)
			{
				DrawTab(g, i, false);
			}
		}
		if (selected >= 0 && selected < TabCount)
		{
			DrawTab(g, selected, true);
		}
	}

	private void DrawTab(Graphics g, int index, bool selected)
	{
		Rectangle body = TabBody(index);
		if (body.Width <= 0)
		{
			return;
		}
		bool hover = index == _hoverIndex;
		int radius = S(7);

		if (selected)
		{
			// Tab nổi lên, liền với vùng nội dung: bo 2 góc trên, phủ luôn đường kẻ đáy dải tab
			Rectangle shape = new Rectangle(body.X, body.Y, body.Width, body.Height + 1);
			using GraphicsPath path = TopRounded(shape, radius);
			using (SolidBrush fill = new SolidBrush(ContentBack))
			{
				g.FillPath(fill, path);
			}
			Region clip = g.Clip;
			g.SetClip(path, CombineMode.Intersect);
			using (SolidBrush accent = new SolidBrush(SidebarTheme.Accent))
			{
				g.FillRectangle(accent, body.X, body.Y, body.Width, S(3));
			}
			g.Clip = clip;
			using GraphicsPath outline = TopRoundedOutline(shape, radius);
			using Pen border = new Pen(StripLine);
			g.DrawPath(border, outline);
		}
		else if (hover)
		{
			Rectangle shape = new Rectangle(body.X, body.Y, body.Width, body.Height - S(4));
			SidebarTheme.FillRound(g, shape, TabHover, radius);
		}
		else if (index + 1 < TabCount && index + 1 != SelectedIndex && index + 1 != _hoverIndex)
		{
			// Vạch ngăn mảnh giữa hai tab thường
			int x = body.Right + S(2);
			using Pen divider = new Pen(TabDivider);
			g.DrawLine(divider, x, body.Y + S(8), x, body.Bottom - S(10));
		}

		// Chữ
		Rectangle close = GetCloseButtonRect(index);
		int textTop = selected ? body.Y + S(1) : body.Y;
		int textHeight = selected ? body.Height - S(1) : body.Height - S(4);
		Rectangle textRect = new Rectangle(body.X + S(12), textTop, close.Left - S(4) - body.X - S(12), textHeight);
		string text = (TabPages[index].Text ?? string.Empty).Trim();
		Color textColor = selected ? SidebarTheme.AccentText : (hover ? SidebarTheme.Text : InactiveText);
		TextRenderer.DrawText(g, text, selected ? SelectedFont : SidebarTheme.ItemFont, textRect, textColor,
			TextFormatFlags.VerticalCenter | TextFormatFlags.Left | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix
			| TextFormatFlags.SingleLine);

		// Nút ×
		if (!selected)
		{
			close.Offset(0, -S(2));
		}
		bool closeHot = hover && _hoverClose;
		if (closeHot)
		{
			SidebarTheme.FillRound(g, close, selected ? SidebarTheme.Active : CloseHover, S(4));
		}
		DrawCross(g, close, closeHot || selected ? SidebarTheme.Text : InactiveText);
	}

	private static void DrawCross(Graphics g, Rectangle r, Color color)
	{
		float half = S(4);
		float cx = r.X + r.Width / 2f;
		float cy = r.Y + r.Height / 2f;
		using Pen pen = new Pen(color, Math.Max(1.4f, S(2) * 0.75f)) { StartCap = LineCap.Round, EndCap = LineCap.Round };
		g.DrawLine(pen, cx - half, cy - half, cx + half, cy + half);
		g.DrawLine(pen, cx - half, cy + half, cx + half, cy - half);
	}

	private static GraphicsPath TopRounded(Rectangle r, int radius)
	{
		int d = Math.Min(radius * 2, Math.Min(r.Width, r.Height));
		GraphicsPath path = new GraphicsPath();
		path.AddArc(r.X, r.Y, d, d, 180, 90);
		path.AddArc(r.Right - d, r.Y, d, d, 270, 90);
		path.AddLine(r.Right, r.Bottom, r.X, r.Bottom);
		path.CloseFigure();
		return path;
	}

	/// <summary>Viền trái - trên - phải (để hở đáy cho tab liền với nội dung).</summary>
	private static GraphicsPath TopRoundedOutline(Rectangle r, int radius)
	{
		int d = Math.Min(radius * 2, Math.Min(r.Width, r.Height));
		GraphicsPath path = new GraphicsPath();
		path.AddLine(r.X, r.Bottom, r.X, r.Y + d / 2f);
		path.AddArc(r.X, r.Y, d, d, 180, 90);
		path.AddArc(r.Right - d - 1, r.Y, d, d, 270, 90);
		path.AddLine(r.Right - 1, r.Y + d / 2f, r.Right - 1, r.Bottom);
		return path;
	}

	#endregion

	#region Chuột

	protected override void OnMouseMove(MouseEventArgs e)
	{
		base.OnMouseMove(e);
		int index = TabAt(e.Location);
		bool close = index >= 0 && HitClose(index, e.Location);
		if (index != _hoverIndex || close != _hoverClose)
		{
			_hoverIndex = index;
			_hoverClose = close;
			Invalidate(new Rectangle(0, 0, Width, StripHeight));
		}
	}

	protected override void OnMouseLeave(EventArgs e)
	{
		base.OnMouseLeave(e);
		_pressedCloseIndex = -1;
		if (_hoverIndex != -1 || _hoverClose)
		{
			_hoverIndex = -1;
			_hoverClose = false;
			Invalidate(new Rectangle(0, 0, Width, StripHeight));
		}
	}

	protected override void OnMouseDown(MouseEventArgs e)
	{
		base.OnMouseDown(e);
		int index = TabAt(e.Location);
		_pressedCloseIndex = e.Button == MouseButtons.Left && index >= 0 && HitClose(index, e.Location) ? index : -1;
	}

	protected override void OnMouseUp(MouseEventArgs e)
	{
		base.OnMouseUp(e);
		int index = TabAt(e.Location);
		int pressed = _pressedCloseIndex;
		_pressedCloseIndex = -1;
		if (index < 0)
		{
			return;
		}
		// Đóng khi nhả chuột trên đúng nút × đã nhấn (như nút bấm thường), hoặc bấm chuột giữa lên tab
		if ((e.Button == MouseButtons.Left && pressed == index && HitClose(index, e.Location)) || e.Button == MouseButtons.Middle)
		{
			TabCloseRequested?.Invoke(this, new TabCloseRequestedEventArgs(TabPages[index]));
		}
	}

	private bool HitClose(int index, Point p)
	{
		Rectangle close = GetCloseButtonRect(index);
		close.Inflate(S(2), S(2));
		return close.Contains(p);
	}

	#endregion

	#region Vẽ lại khi đổi tab

	protected override void OnSelectedIndexChanged(EventArgs e)
	{
		base.OnSelectedIndexChanged(e);
		Invalidate();
	}

	protected override void OnControlAdded(ControlEventArgs e)
	{
		base.OnControlAdded(e);
		Invalidate();
	}

	protected override void OnControlRemoved(ControlEventArgs e)
	{
		base.OnControlRemoved(e);
		_hoverIndex = -1;
		_hoverClose = false;
		Invalidate();
	}

	#endregion
}

public class TabCloseRequestedEventArgs : EventArgs
{
	public TabCloseRequestedEventArgs(TabPage page)
	{
		Page = page;
	}

	public TabPage Page { get; }
}
