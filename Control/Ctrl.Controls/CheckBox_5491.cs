using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using Controls.Interfaces;
using Sunny.UI;

namespace Controls.Controls
{
    public class CheckBox_5491 : UserControl, IApcControl
    {
        private IContainer components;
        private UICheckBox _checkBox; // Sử dụng UICheckBox từ Sunny.UI

        public string Label
        {
            get { return _checkBox.Text; }
            set { _checkBox.Text = value; }
        }

        public override string Text
        {
            get { return _checkBox.Checked.ToString(); }
            set { _checkBox.Checked = bool.TryParse(value, out var result) && result; }
        }

        public bool Checked
        {
            get { return _checkBox.Checked; }
            set { _checkBox.Checked = value; }
        }

        public event EventHandler CheckedChanged;

        public CheckBox_5491()
        {
            InitializeComponent();
            _checkBox.CheckedChanged += _checkBox_CheckedChanged;
        }

        private void _checkBox_CheckedChanged(object sender, EventArgs e)
        {
            CheckedChanged?.Invoke(this, e);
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
            this._checkBox = new UICheckBox(); // Khởi tạo UICheckBox
            base.SuspendLayout();

            // Cấu hình UICheckBox
            this._checkBox.Dock = DockStyle.Fill; // Đặt dock để chiếm toàn bộ không gian
            this._checkBox.Font = new Font("Microsoft Sans Serif", 12f, FontStyle.Regular, GraphicsUnit.Point, 0);
            this._checkBox.Location = new Point(2, 2);
            this._checkBox.Margin = new Padding(0);
            this._checkBox.Name = "_checkBox";
            this._checkBox.Size = new Size(136, 22);
            this._checkBox.TabIndex = 0;
            //this._checkBox.UseVisualStyleBackColor = true;

            // Inherit: chỉ scale cùng form cha một lần (Font => scale thêm lần nữa khi màn hình phóng to).
            base.AutoScaleMode = AutoScaleMode.Inherit;
            base.Controls.Add(this._checkBox);
            base.Name = "CheckBox_5491";
            base.Size = new Size(138, 24);
            base.ResumeLayout(false);
        }
    }
}