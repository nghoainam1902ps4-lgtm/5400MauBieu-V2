using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using Sunny.UI;

namespace Controls.Controls
{
    public class DatePicker_5491 : UserControl
    {
        private IContainer components;
        private UIDatePicker _datePicker; // Sử dụng UIDatePicker từ Sunny.UI

        // Thuộc tính để lấy hoặc đặt giá trị của UIDatePicker
        public DateTime Value
        {
            get { return _datePicker.Value; }
            set { _datePicker.Value = value; }
        }

        // Sự kiện để thông báo khi giá trị thay đổi
        public event EventHandler ValueChanged;

        public DatePicker_5491()
        {
            InitializeComponent();
            _datePicker.ValueChanged += _datePicker_ValueChanged;
        }

        // Xử lý sự kiện khi giá trị của UIDatePicker thay đổi
        private void _datePicker_ValueChanged(object sender, DateTime value)
        {
            ValueChanged?.Invoke(this, EventArgs.Empty);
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
            this._datePicker = new UIDatePicker(); // Khởi tạo UIDatePicker
            this.SuspendLayout();

            // Cấu hình UIDatePicker
            this._datePicker.Dock = DockStyle.Fill; // Đặt dock để chiếm toàn bộ không gian
            this._datePicker.Font = new Font("Microsoft Sans Serif", 12f, FontStyle.Regular, GraphicsUnit.Point, 0);
            this._datePicker.Location = new Point(2, 2);
            this._datePicker.Name = "_datePicker";
            this._datePicker.Size = new Size(136, 26);
            this._datePicker.TabIndex = 0;
            this._datePicker.DateFormat = "dd/MM/yyyy";
            this._datePicker.DateYearMonthFormat = "MM/yyyy";
            this.AutoScaleDimensions = new SizeF(6f, 13f);
            this.AutoScaleMode = AutoScaleMode.Font; // Nếu vẫn gặp lỗi, hãy xóa dòng này
            this.Controls.Add(this._datePicker);
            this.Name = "DatePicker_5491";
            this.Size = new Size(138, 30);
            this.ResumeLayout(false);
        }
    }
}