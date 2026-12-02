using System;
using System.Drawing;
using System.Windows.Forms;

namespace Controls.Controls
{
    public class FlowLayoutPanel_5491 : FlowLayoutPanel
    {
        private Color _borderColor = Color.Black; // Mặc định màu viền
        private int _borderSize = 1; // Kích thước viền

        // Thuộc tính để lấy và thiết lập màu viền
        public Color BorderColor
        {
            get { return _borderColor; }
            set
            {
                _borderColor = value;
                Invalidate(); // Yêu cầu vẽ lại
            }
        }

        // Thuộc tính để lấy và thiết lập kích thước viền
        public int BorderSize
        {
            get { return _borderSize; }
            set
            {
                _borderSize = value;
                Invalidate(); // Yêu cầu vẽ lại
            }
        }

        // Constructor
        public FlowLayoutPanel_5491()
        {
            this.AutoScroll = true; // Bật cuộn tự động
        }

        // Vẽ viền cho FlowLayoutPanel
        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e); // Gọi phương thức vẽ của lớp cha

            // Vẽ viền
            using (Pen pen = new Pen(BorderColor, BorderSize))
            {
                e.Graphics.DrawRectangle(pen, 0, 0, this.Width - BorderSize, this.Height - BorderSize);
            }
        }
    }
}