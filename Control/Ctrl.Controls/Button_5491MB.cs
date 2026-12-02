using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using Sunny.UI;

namespace Controls.Controls
{
    [DefaultEvent("Click")]
    public class Button_5491MB : UIButton, IButtonControl
    {
        private IContainer components;
        private Color hoverTextColor; // Màu văn bản khi hover
        private bool isHovered; // Trạng thái hover

        public Button_5491MB()
        {
            InitializeComponent();
            hoverTextColor = System.Drawing.Color.FromArgb(64, 128, 204); // Màu văn bản khi hover (có thể thay đổi theo nhu cầu)
            isHovered = false; // Khởi tạo trạng thái không hover
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null)
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            base.SuspendLayout();
            base.Name = "Button_5491MB";
            base.Size = new System.Drawing.Size(149, 32);
            this.Font = new System.Drawing.Font("Microsoft Sans Serif", 11f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
            base.Radius = 10;
            base.Cursor = System.Windows.Forms.Cursors.Hand;
            base.FillColor = System.Drawing.Color.Transparent;
            base.FillHoverColor = System.Drawing.Color.Blue;
            base.FillDisableColor = System.Drawing.Color.FromArgb(64, 128, 204);
            base.ForeDisableColor = System.Drawing.Color.FromArgb(80, 160, 255);
            base.RectDisableColor = System.Drawing.Color.FromArgb(114, 177, 252);
            base.ForeColor = System.Drawing.Color.Black;
            base.ForeHoverColor = System.Drawing.Color.FromArgb(64, 128, 204);
            base.ForePressColor = System.Drawing.Color.FromArgb(64, 128, 204);
            base.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            base.Style = Sunny.UI.UIStyle.Custom;
            base.StyleCustomMode = true;
            base.ResumeLayout(false);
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