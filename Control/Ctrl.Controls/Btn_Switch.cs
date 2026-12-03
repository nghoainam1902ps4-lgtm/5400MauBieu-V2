using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using Controls.Helpers;
using Controls.Interfaces;
using Sunny.UI;

namespace Controls.Controls
{
    [DefaultEvent("CheckedChanged")]
    public class Btn_Switch : UserControl, IApcControl
    {
        private IContainer components;
        private UISwitch _switch;
        private UILabel _label;
        private int _spacing = 8;

        [Browsable(true)]
        [DefaultValue(8)]
        public int Spacing
        {
            get { return _spacing; }
            set { _spacing = Math.Max(0, value); LayoutChildren(); }
        }

        public string Label
        {
            get { return _label.Text; }
            set
            {
                _label.Text = value;
                // Không hiển thị chữ bên trong công tắc
                _switch.ActiveText = string.Empty;
                _switch.InActiveText = string.Empty;
                LayoutChildren();
            }
        }

        public override string Text
        {
            get { return Checked.ToString(); }
            set { Checked = bool.TryParse(value, out var result) && result; }
        }

        public bool Checked
        {
            get { return _switch.Active; }
            set { _switch.Active = value; }
        }

        public event EventHandler CheckedChanged;

        public Btn_Switch()
        {
            InitializeComponent();
            _switch.ValueChanged += _switch_ValueChanged;
            _label.Click += _label_Click;
            Resize += (_, __) => LayoutChildren();
            Load += (_, __) => LayoutChildren();
            LayoutChildren();
        }

        private void _switch_ValueChanged(object sender, bool value)
        {
            CheckedChanged?.Invoke(this, EventArgs.Empty);
        }

        private void _label_Click(object sender, EventArgs e)
        {
            // Toggle switch khi click vào label
            Checked = !Checked;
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
            components = new Container();
            _switch = new UISwitch();
            _label = new UILabel();
            SuspendLayout();

            // _switch
            _switch.Anchor = AnchorStyles.Left | AnchorStyles.Top;
            _switch.Location = new Point(2, 2);
            _switch.Margin = new Padding(0);
            _switch.MinimumSize = new Size(1, 1);
            _switch.Cursor = Cursors.Hand;
            _switch.Name = "_switch";
            _switch.Size = new Size(36, 18);
            _switch.ActiveText = string.Empty;
            _switch.InActiveText = string.Empty;
            _switch.Style = UIStyle.Custom;

            // _label
            _label.AutoSize = true;
            _label.Cursor = Cursors.Hand;
            _label.Font = new Font("Microsoft Sans Serif", 12f, FontStyle.Regular, GraphicsUnit.Point, 0);
            _label.Location = new Point(_switch.Right + _spacing, 3);
            _label.Name = "_label";
            _label.Size = new Size(0, 16);
            _label.Text = string.Empty;

            // Btn_Switch (UserControl)
            // Inherit: chỉ scale cùng form cha (một lần). Trước đây Font => khi màn hình phóng to (150%)
            // control tự scale thêm theo font lần nữa, to gấp đôi và đè lên viền khung chứa.
            AutoScaleMode = AutoScaleMode.Inherit;
            // Khi form đặt AutoSize = true: ôm sát công tắc + nhãn. Mặc định GrowOnly chỉ to ra, nên kích thước
            // thiết kế bị nhân theo DPI cộng phần nở theo chữ => cao hơn khung chứa, che mất viền dưới.
            AutoSizeMode = AutoSizeMode.GrowAndShrink;
            Controls.Add(_label);
            Controls.Add(_switch);
            Name = "Btn_Switch";
            Size = new Size(200, 22);
            ResumeLayout(false);
            PerformLayout();
        }

        private void LayoutChildren()
        {
            try
            {
                // Giữ kích thước switch nhỏ và cố định (36x18 ở 100%, phóng theo DPI màn hình)
                _switch.Size = DpiHelper.Scale(36, 18);
                _switch.Location = new Point(DpiHelper.Scale(2), Math.Max(0, (Height - _switch.Height) / 2));

                // Căn giữa nhãn theo chiều dọc và đặt sau công tắc với khoảng cách lớn hơn
                int labelY = Math.Max(0, (Height - _label.Height) / 2);
                _label.Location = new Point(_switch.Right + DpiHelper.Scale(_spacing), labelY);

                // Nhãn dài hơn bề rộng đặt trong designer (vd. "Hiển thị form ở dạng thư mục"): nới control cho vừa nhãn.
                // Trước đây nhãn bị thu lại nên chữ bị cắt cụt. Đổi Width sẽ gọi lại hàm này qua Resize.
                int needed = _label.Left + _label.PreferredWidth + DpiHelper.Scale(2);
                if (!AutoSize && _label.Text.Length > 0 && needed > Width)
                {
                    Width = needed;
                }
            }
            catch { }
        }
    }
}