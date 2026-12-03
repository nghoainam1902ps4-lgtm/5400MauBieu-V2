using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using Sunny.UI;

namespace Controls.Forms;

/// <summary>
/// Thanh tiêu đề khi cửa sổ UIForm2 (không có nút taskbar) bị thu nhỏ thành mẩu thanh ở góc dưới màn hình.
/// </summary>
/// <remarks>
/// UIForm2 tự vẽ thanh tiêu đề trong vùng client. Khi thu nhỏ, cả cửa sổ chỉ còn một mẩu 160x28:
/// SunnyUI vẫn vẽ nút "—" "×" của nó, nhưng chỗ bấm thật lại là nút gốc của Windows ở vị trí khác
/// (Windows chỉ vẽ chúng, kiểu cũ, khi rê chuột vào). Lớp này, chỉ trong lúc thu nhỏ, tự vẽ cả mẩu thanh
/// theo màu tiêu đề SunnyUI với 3 nút Khôi phục / Phóng to / Đóng và tự xử lý chuột; còn lại để nguyên cho form.
/// </remarks>
public sealed class MinimizedTitleBar : NativeWindow
{
    private const int WM_NCHITTEST = 0x0084;
    private const int WM_PAINT = 0x000F;
    private const int WM_ERASEBKGND = 0x0014;
    private const int WM_MOUSEMOVE = 0x0200;
    private const int WM_LBUTTONDOWN = 0x0201;
    private const int WM_LBUTTONUP = 0x0202;
    private const int WM_LBUTTONDBLCLK = 0x0203;
    private const int WM_RBUTTONDOWN = 0x0204;
    private const int WM_RBUTTONUP = 0x0205;
    private const int WM_MOUSELEAVE = 0x02A3;
    private const int WM_SYSCOMMAND = 0x0112;
    private const int WM_CAPTURECHANGED = 0x0215;
    private const int HTCLIENT = 1;
    private const int SC_MOVE_DRAG = 0xF012;
    private const int SC_CLOSE = 0xF060;
    private const int SC_MAXIMIZE = 0xF030;
    private const int SC_RESTORE = 0xF120;

    private enum Part { None, Title, Restore, Maximize, Close }

    private static readonly ConditionalWeakTable<Form, MinimizedTitleBar> Attached = new ConditionalWeakTable<Form, MinimizedTitleBar>();
    private static readonly Color CloseHover = Color.FromArgb(232, 17, 35);

    private readonly UIForm2 _form;
    private Part _hover;
    private Part _pressed;
    private Point _downPoint;
    private bool _tracking;

    private MinimizedTitleBar(UIForm2 form)
    {
        _form = form;
        _form.HandleCreated += (s, e) => AssignHandle(_form.Handle);
        _form.HandleDestroyed += (s, e) => ReleaseHandle();
        if (_form.IsHandleCreated)
        {
            AssignHandle(_form.Handle);
        }
    }

    /// <summary>Gắn cho form (gọi nhiều lần cũng chỉ gắn một lần).</summary>
    public static void Attach(UIForm2 form)
    {
        if (form != null && !Attached.TryGetValue(form, out _))
        {
            Attached.Add(form, new MinimizedTitleBar(form));
        }
    }

    protected override void WndProc(ref Message m)
    {
        if (Handle == IntPtr.Zero || !IsIconic(Handle))
        {
            _hover = _pressed = Part.None;
            _tracking = false;
            base.WndProc(ref m);
            return;
        }
        switch (m.Msg)
        {
            case WM_NCHITTEST:
                // Cả mẩu thanh là vùng client: Windows không còn vẽ/xử lý nút gốc
                m.Result = (IntPtr)HTCLIENT;
                return;
            // KHÔNG chặn WM_NCPAINT / WM_NCACTIVATE: chặn chúng lúc thu nhỏ làm DWM thôi vẽ khung cửa sổ, và sau khi
            // mở lại cửa sổ bị Windows vẽ thanh tiêu đề xám kiểu cũ đè lên thanh SunnyUI.
            case WM_ERASEBKGND:
                m.Result = (IntPtr)1;
                return;
            case WM_PAINT:
                Paint();
                m.Result = IntPtr.Zero;
                return;
            case WM_MOUSEMOVE:
                OnMouseMove(PointFromLParam(m.LParam));
                m.Result = IntPtr.Zero;
                return;
            case WM_MOUSELEAVE:
                _tracking = false;
                SetHover(Part.None);
                m.Result = IntPtr.Zero;
                return;
            case WM_LBUTTONDOWN:
            case WM_LBUTTONDBLCLK:
                _downPoint = PointFromLParam(m.LParam);
                _pressed = HitTest(_downPoint);
                SetCapture(Handle);
                Invalidate();
                m.Result = IntPtr.Zero;
                return;
            case WM_LBUTTONUP:
                OnMouseUp(PointFromLParam(m.LParam));
                m.Result = IntPtr.Zero;
                return;
            case WM_CAPTURECHANGED:
                if (_pressed != Part.None)
                {
                    _pressed = Part.None;
                    Invalidate();
                }
                m.Result = IntPtr.Zero;
                return;
            case WM_RBUTTONDOWN:
            case WM_RBUTTONUP:
                // Không để SunnyUI xử lý chuột trong lúc thu nhỏ
                m.Result = IntPtr.Zero;
                return;
        }
        base.WndProc(ref m);
    }

    private void OnMouseMove(Point p)
    {
        if (!_tracking)
        {
            TRACKMOUSEEVENT tme = new TRACKMOUSEEVENT { cbSize = Marshal.SizeOf(typeof(TRACKMOUSEEVENT)), dwFlags = 2 /* TME_LEAVE */, hwndTrack = Handle };
            _tracking = TrackMouseEvent(ref tme);
        }
        if (_pressed == Part.Title && (Math.Abs(p.X - _downPoint.X) > SystemInformation.DragSize.Width || Math.Abs(p.Y - _downPoint.Y) > SystemInformation.DragSize.Height))
        {
            // Kéo tiêu đề: để Windows di chuyển mẩu thanh như kéo thanh tiêu đề thường
            _pressed = Part.None;
            ReleaseCapture();
            SendMessage(Handle, WM_SYSCOMMAND, (IntPtr)SC_MOVE_DRAG, IntPtr.Zero);
            return;
        }
        SetHover(HitTest(p));
    }

    private void OnMouseUp(Point p)
    {
        Part pressed = _pressed;
        _pressed = Part.None;
        ReleaseCapture();
        Invalidate();
        if (pressed == Part.None || pressed != HitTest(p))
        {
            return;
        }
        int command = pressed switch
        {
            Part.Maximize => SC_MAXIMIZE,
            Part.Close => SC_CLOSE,
            _ => SC_RESTORE, // nút Khôi phục hoặc bấm vào tiêu đề
        };
        PostMessage(Handle, WM_SYSCOMMAND, (IntPtr)command, IntPtr.Zero);
    }

    private void SetHover(Part part)
    {
        if (_hover != part)
        {
            _hover = part;
            Invalidate();
        }
    }

    private Rectangle Bounds()
    {
        GetClientRect(Handle, out RECT r);
        return new Rectangle(0, 0, r.Right - r.Left, r.Bottom - r.Top);
    }

    /// <summary>Các nút từ trái sang phải; form không cho phóng to (MaximizeBox = false) thì bỏ nút Phóng to.</summary>
    private Part[] Buttons()
    {
        return _form.MaximizeBox ? new[] { Part.Restore, Part.Maximize, Part.Close } : new[] { Part.Restore, Part.Close };
    }

    /// <summary>Nút vuông theo chiều cao thanh, xếp sát phải.</summary>
    private Rectangle ButtonRect(Part part)
    {
        Rectangle b = Bounds();
        Part[] buttons = Buttons();
        int fromRight = buttons.Length - Array.IndexOf(buttons, part);
        return new Rectangle(b.Right - b.Height * fromRight, 0, b.Height, b.Height);
    }

    private Part HitTest(Point p)
    {
        if (!Bounds().Contains(p))
        {
            return Part.None;
        }
        foreach (Part part in Buttons())
        {
            if (ButtonRect(part).Contains(p))
            {
                return part;
            }
        }
        return Part.Title;
    }

    private void Invalidate()
    {
        InvalidateRect(Handle, IntPtr.Zero, false);
    }

    private void Paint()
    {
        PAINTSTRUCT ps;
        IntPtr hdc = BeginPaint(Handle, out ps);
        try
        {
            Rectangle bounds = Bounds();
            if (bounds.Width <= 0 || bounds.Height <= 0)
            {
                return;
            }
            using Bitmap buffer = new Bitmap(bounds.Width, bounds.Height);
            using (Graphics g = Graphics.FromImage(buffer))
            {
                Draw(g, bounds);
            }
            using Graphics target = Graphics.FromHdc(hdc);
            target.DrawImageUnscaled(buffer, 0, 0);
        }
        finally
        {
            EndPaint(Handle, ref ps);
        }
    }

    private void Draw(Graphics g, Rectangle bounds)
    {
        Color back = _form.TitleColor;
        Color fore = _form.TitleForeColor;
        using (SolidBrush brush = new SolidBrush(back))
        {
            g.FillRectangle(brush, bounds);
        }

        Rectangle restore = ButtonRect(Part.Restore);
        int pad = Helpers.DpiHelper.Scale(8);
        Rectangle textRect = new Rectangle(pad, 0, Math.Max(0, restore.Left - pad), bounds.Height);
        TextRenderer.DrawText(g, _form.Text, _form.TitleFont ?? _form.Font, textRect, fore, back,
            TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis | TextFormatFlags.SingleLine | TextFormatFlags.NoPrefix);

        foreach (Part part in Buttons())
        {
            Rectangle r = ButtonRect(part);
            bool hot = _hover == part && (_pressed == Part.None || _pressed == part);
            bool down = _pressed == part && _hover == part;
            Color glyph = fore;
            if (hot)
            {
                Color fill = part == Part.Close ? CloseHover : Blend(back, Color.White, down ? 0.35f : 0.2f);
                using SolidBrush b = new SolidBrush(fill);
                g.FillRectangle(b, r);
                if (part == Part.Close)
                {
                    glyph = Color.White;
                }
            }
            DrawGlyph(g, part, r, glyph);
        }
    }

    private static void DrawGlyph(Graphics g, Part part, Rectangle r, Color color)
    {
        int s = Math.Max(8, r.Height * 10 / 28); // cạnh biểu tượng ~10px ở thanh 28px
        int x = r.X + (r.Width - s) / 2;
        int y = r.Y + (r.Height - s) / 2;
        g.SmoothingMode = part == Part.Close ? SmoothingMode.AntiAlias : SmoothingMode.None;
        using Pen pen = new Pen(color, Math.Max(1f, Helpers.DpiHelper.Factor));
        switch (part)
        {
            case Part.Restore:
            {
                int o = Math.Max(2, s / 5);
                g.DrawRectangle(pen, x, y + o, s - o, s - o);
                g.DrawLine(pen, x + o, y + o, x + o, y);
                g.DrawLine(pen, x + o, y, x + s, y);
                g.DrawLine(pen, x + s, y, x + s, y + s - o);
                g.DrawLine(pen, x + s, y + s - o, x + s - o, y + s - o);
                break;
            }
            case Part.Maximize:
                g.DrawRectangle(pen, x, y, s, s);
                break;
            default:
                g.DrawLine(pen, x, y, x + s, y + s);
                g.DrawLine(pen, x + s, y, x, y + s);
                break;
        }
    }

    private static Color Blend(Color a, Color b, float t)
    {
        return Color.FromArgb((int)(a.R + (b.R - a.R) * t), (int)(a.G + (b.G - a.G) * t), (int)(a.B + (b.B - a.B) * t));
    }

    private static Point PointFromLParam(IntPtr lParam)
    {
        int v = unchecked((int)lParam.ToInt64());
        return new Point((short)(v & 0xFFFF), (short)((v >> 16) & 0xFFFF));
    }

    [StructLayout(LayoutKind.Sequential)]
    private struct RECT
    {
        public int Left, Top, Right, Bottom;
    }

    [StructLayout(LayoutKind.Sequential)]
    private struct PAINTSTRUCT
    {
        public IntPtr hdc;
        public bool fErase;
        public RECT rcPaint;
        public bool fRestore;
        public bool fIncUpdate;
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = 32)]
        public byte[] rgbReserved;
    }

    [StructLayout(LayoutKind.Sequential)]
    private struct TRACKMOUSEEVENT
    {
        public int cbSize;
        public int dwFlags;
        public IntPtr hwndTrack;
        public int dwHoverTime;
    }

    [DllImport("user32.dll")]
    private static extern bool IsIconic(IntPtr hWnd);

    [DllImport("user32.dll")]
    private static extern bool GetClientRect(IntPtr hWnd, out RECT rect);

    [DllImport("user32.dll")]
    private static extern IntPtr BeginPaint(IntPtr hWnd, out PAINTSTRUCT ps);

    [DllImport("user32.dll")]
    private static extern bool EndPaint(IntPtr hWnd, ref PAINTSTRUCT ps);

    [DllImport("user32.dll")]
    private static extern bool InvalidateRect(IntPtr hWnd, IntPtr rect, bool erase);

    [DllImport("user32.dll")]
    private static extern IntPtr SetCapture(IntPtr hWnd);

    [DllImport("user32.dll")]
    private static extern bool ReleaseCapture();

    [DllImport("user32.dll")]
    private static extern bool TrackMouseEvent(ref TRACKMOUSEEVENT tme);

    [DllImport("user32.dll")]
    private static extern IntPtr SendMessage(IntPtr hWnd, int msg, IntPtr wParam, IntPtr lParam);

    [DllImport("user32.dll")]
    private static extern bool PostMessage(IntPtr hWnd, int msg, IntPtr wParam, IntPtr lParam);
}
