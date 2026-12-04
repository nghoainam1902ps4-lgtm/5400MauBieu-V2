using System;
using System.Drawing;
using System.Windows.Forms;

namespace GD.PhuongAn;

// Các màn hình phương án đặt kích thước theo DPI (vd 1320 x 820 nhân tỉ lệ màn hình). Ở 150% trên màn 1920x1080
// kích thước đó lớn hơn màn hình, cửa sổ tràn ra ngoài và mất nút ở đáy. Co lại vừa vùng làm việc khi mở.
internal static class PaWindow
{
    public static void FitToScreen(Form form)
    {
        form.Load += delegate
        {
            Rectangle area = Screen.FromPoint(Cursor.Position).WorkingArea;
            form.MinimumSize = new Size(Math.Min(form.MinimumSize.Width, area.Width), Math.Min(form.MinimumSize.Height, area.Height));
            if (form.Width > area.Width || form.Height > area.Height)
            {
                form.Size = new Size(Math.Min(form.Width, area.Width), Math.Min(form.Height, area.Height));
            }
            form.Location = new Point(
                Math.Max(area.Left, Math.Min(form.Left, area.Right - form.Width)),
                Math.Max(area.Top, Math.Min(form.Top, area.Bottom - form.Height)));
        };
    }
}
