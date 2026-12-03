using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using Sunny.UI;

namespace Controls.Controls
{
    /// <summary>
    /// Nút mẫu biểu ở form Tạo hồ sơ: giống Button_5491HS (cùng màu, font, bo góc) nhưng tự vẽ chữ,
    /// đổi màu chữ khi rê chuột.
    /// </summary>
    [DefaultEvent("Click")]
    public class Button_5491MB : Button_5491HS
    {
        private readonly Color hoverTextColor = Color.FromArgb(64, 128, 204); // Màu văn bản khi hover
        private bool isHovered; // Trạng thái hover

        public Button_5491MB()
        {
            Name = "Button_5491MB";
        }

        protected override void OnPaintBackground(PaintEventArgs pevent)
        {
            // Vẽ nền của nút
            base.OnPaintBackground(pevent);
        }

        protected override void OnPaint(PaintEventArgs pevent)
        {
            // Gọi phương thức OnPaint của lớp cơ sở để vẽ viền
            base.OnPaint(pevent);

            // Vẽ nền cho văn bản với góc bo tròn
            Color backgroundColor = this.BackColor; // Sử dụng màu nền của nút
            Color textColor = isHovered ? hoverTextColor : (this.Enabled ? ForeColor : ForeDisableColor); // Màu văn bản dựa trên trạng thái và hover

            // Khoảng cách từ viền
            int padding = 1;
            int radius = 10; // Bán kính bo góc
            Rectangle adjustedTextRect = new Rectangle(padding, padding, Width - padding * 2, Height - padding * 2);

            // Vẽ nền cho văn bản với góc bo tròn
            using (GraphicsPath path = new GraphicsPath())
            {
                path.AddArc(adjustedTextRect.X, adjustedTextRect.Y, radius, radius, 180, 90); // Góc trên bên trái
                path.AddArc(adjustedTextRect.Right - radius, adjustedTextRect.Y, radius, radius, 270, 90); // Góc trên bên phải
                path.AddArc(adjustedTextRect.Right - radius, adjustedTextRect.Bottom - radius, radius, radius, 0, 90); // Góc dưới bên phải
                path.AddArc(adjustedTextRect.X, adjustedTextRect.Bottom - radius, radius, radius, 90, 90); // Góc dưới bên trái
                path.CloseFigure();

                using (SolidBrush backgroundBrush = new SolidBrush(backgroundColor))
                {
                    pevent.Graphics.FillPath(backgroundBrush, path); // Vẽ nền với hình dạng bo tròn
                }
            }

            // Vẽ văn bản
            using (StringFormat sf = new StringFormat())
            {
                sf.Alignment = StringAlignment.Center; // Căn giữa theo chiều ngang
                sf.LineAlignment = StringAlignment.Center; // Căn giữa theo chiều dọc
                sf.Trimming = StringTrimming.None; // Không cắt từ

                using (SolidBrush textBrush = new SolidBrush(textColor))
                {
                    pevent.Graphics.DrawString(Text, Font, textBrush, adjustedTextRect, sf); // Vẽ văn bản
                }
            }
        }

        protected override void OnMouseEnter(EventArgs e)
        {
            base.OnMouseEnter(e);
            isHovered = true; // Đặt trạng thái hover
            Invalidate(); // Yêu cầu vẽ lại
        }

        protected override void OnMouseLeave(EventArgs e)
        {
            base.OnMouseLeave(e);
            isHovered = false; // Đặt trạng thái không hover
            Invalidate(); // Yêu cầu vẽ lại
        }
    }
}