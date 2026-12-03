using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using Controls.Interfaces;
using Controls.Models;
using Models.Helpers;
using Models.Interfaces.Core;
using Models.Models.Core;
using Models.Models.User;
using Models.ResourceFiles.Messages;

namespace Controls.Forms
{
    public class FormCore1 : Form, IForm, IFormOwner
    {
        private static UserModel _user;
        private static UserChatModel _chatUser;
        private static ApcInfoModel _apcInfo;

        protected static IMainForm MainForm;

        private IContainer components;

        // Màu sắc và chiều cao của title bar
        private Color titleColor = Color.FromArgb(80, 160, 255); // Màu cho title bar
        private int titleHeight = 30; // Chiều cao của title bar

        // Font chữ cho title bar
        private Font titleFont = new Font("Arial", 12, FontStyle.Bold); // Thay đổi font chữ và kích thước

        // Các nút điều khiển
        private Button btnMaximize;
        private Button btnClose;

        private Color btnCloseHoverColor = Color.Red; // Màu hover cho nút đóng
        private Color btnMaximizeHoverColor = Color.FromArgb(100, 200, 255); // Màu hover cho nút phóng to

        public static IAppSetting AppSetting { get; set; }

        protected static UserModel User
        {
            get
            {
                if (_user == null)
                {
                    _user = new UserModel
                    {
                        SiteId = 0,
                        Id = Guid.Parse("B62A28AB-01DB-48B0-A583-F47D1352241C")
                    };
                }
                return _user;
            }
        }

        protected static UserChatModel ChatUser
        {
            get
            {
                if (_chatUser == null)
                {
                    _chatUser = new UserChatModel
                    {
                        Id = HardwareInfoHelper.GetId() + new Random().Next(5)
                    };
                }
                return _chatUser;
            }
        }

        protected static ApcInfoModel ApcInfoModel
        {
            get
            {
                if (_apcInfo == null)
                {
                    _apcInfo = new ApcInfoModel
                    {
                        Days = 0
                    };
                }
                return _apcInfo;
            }
            set
            {
                _apcInfo = value;
            }
        }

        public FormCore1()
        {
            InitializeComponent();
            this.FormBorderStyle = FormBorderStyle.None; // Tắt border mặc định
            this.StartPosition = FormStartPosition.CenterScreen;

            // Thiết lập hình dạng cho form
            SetFormRegion();

            // Tạo các nút
            CreateControlButtons();

            // Đăng ký sự kiện Resize để cập nhật vị trí nút
            this.Resize += FormCore1_Resize;
        }

        private void SetFormRegion()
        {
            // Tạo một hình tròn với bán kính là 20
            int radius = 20;
            System.Drawing.Drawing2D.GraphicsPath path = new System.Drawing.Drawing2D.GraphicsPath();
            path.StartFigure();
            path.AddArc(0, 0, radius, radius, 180, 90); // Góc trên bên trái
            path.AddArc(this.Width - radius, 0, radius, radius, 270, 90); // Góc trên bên phải
            path.AddArc(this.Width - radius, this.Height - radius, radius, radius, 0, 90); // Góc dưới bên phải
            path.AddArc(0, this.Height - radius, radius, radius, 90, 90); // Góc dưới bên trái
            path.CloseFigure();
            this.Region = new Region(path);
        }

        private void CreateControlButtons()
        {
            // Nút phóng to
            btnMaximize = new Button
            {
                Text = "◻", // Ký hiệu phóng to
                Size = new Size(30, titleHeight),
                BackColor = Color.Transparent,
                FlatStyle = FlatStyle.Flat,
                ForeColor = Color.White,
                FlatAppearance = { BorderSize = 0 } // Tắt đường viền
            };
            btnMaximize.Click += (s, e) =>
            {
                if (this.WindowState == FormWindowState.Normal)
                {
                    this.WindowState = FormWindowState.Maximized;
                }
                else
                {
                    this.WindowState = FormWindowState.Normal;
                }
            };

            // Thêm sự kiện hover cho nút phóng to
            btnMaximize.MouseEnter += (s, e) => btnMaximize.BackColor = btnMaximizeHoverColor;
            btnMaximize.MouseLeave += (s, e) => btnMaximize.BackColor = Color.Transparent;

            // Nút đóng
            btnClose = new Button
            {
                Text = "X", // Ký hiệu đóng
                Size = new Size(30, titleHeight),
                BackColor = Color.Transparent,
                FlatStyle = FlatStyle.Flat,
                ForeColor = Color.White,
                FlatAppearance = { BorderSize = 0 } // Tắt đường viền
            };
            btnClose.Click += (s, e) => this.Close();

            // Thêm sự kiện hover cho nút đóng
            btnClose.MouseEnter += (s, e) => btnClose.BackColor = btnCloseHoverColor;
            btnClose.MouseLeave += (s, e) => btnClose.BackColor = Color.Transparent;

            // Thêm các nút vào form
            this.Controls.Add(btnMaximize);
            this.Controls.Add(btnClose);

            // Cập nhật vị trí nút
            UpdateControlButtonPositions();
        }

        private void FormCore1_Resize(object sender, EventArgs e)
        {
            // Cập nhật hình dạng khi form thay đổi kích thước
            SetFormRegion();

            // Cập nhật vị trí nút khi form thay đổi kích thước
            UpdateControlButtonPositions();
        }

        private void UpdateControlButtonPositions()
        {
            // Cập nhật vị trí của các nút
            btnMaximize.Location = new Point(this.ClientSize.Width - 60, 0); // Vị trí nút phóng to
            btnClose.Location = new Point(this.ClientSize.Width - 30, 0); // Vị trí nút đóng
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            // Vẽ title bar
            e.Graphics.FillRectangle(new SolidBrush(titleColor), 0, 0, this.Width, titleHeight);
            e.Graphics.DrawString(this.Text, titleFont, Brushes.White, 10, 5); // Vẽ tiêu đề với font tùy chỉnh
        }

        protected override void WndProc(ref Message m)
        {
            const int WM_NCHITTEST = 0x0084;
            const int HTCAPTION = 0x2;

            // Cho phép di chuyển form khi nhấp vào title bar
            if (m.Msg == WM_NCHITTEST)
            {
                m.Result = (IntPtr)HTCAPTION;
                return;
            }

            base.WndProc(ref m);
        }

        protected static UserClientModel GetUserInfo()
        {
            return null;
        }

        protected void UpdateCurrentUser(UserClientModel userInfo)
        {
        }

        protected bool HasPermissions(params string[] permissions)
        {
            return true;
        }

        // Thêm phương thức GetUser()
        protected static UserModel GetUser()
        {
            return User; // Trả về đối tượng UserModel hiện tại
        }

        public void ShowError(string mess, string title = "")
        {
            MessageBox.Show(mess, (title == "") ? Res_Warning.ErrorTitle : title, MessageBoxButtons.OK, MessageBoxIcon.Hand);
        }

        public void ShowMessage(string message)
        {
            MessageBox.Show(message, Text, MessageBoxButtons.OK);
        }

        // Khi form tự scale theo DPI (125%...): scale bổ sung control nằm trong UIPanel/UIGroupBox
        // (WinForms bỏ qua vì SunnyUI đặt AutoScaleMode = None cho các container này). Ở 100% không chạy.
        // Bỏ qua lần scale lúc form còn trống (UIBaseForm tự scale theo font trong InitializeComponent của nó).
        private bool _sunnyContainersScaled;

        protected override void ScaleControl(SizeF factor, BoundsSpecified specified)
        {
            base.ScaleControl(factor, specified);
            if (!_sunnyContainersScaled && Controls.Count > 0 && (factor.Width != 1f || factor.Height != 1f) && !global::Controls.Helpers.DpiHelper.IsManualScaling)
            {
                _sunnyContainersScaled = true;
                global::Controls.Helpers.DpiHelper.ScaleInsideSunnyContainers(this, factor);
            }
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
            base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            base.ClientSize = new System.Drawing.Size(284, 261);
            base.Name = "FormCore";
            this.Text = "FormCore";
            base.ResumeLayout(false);
        }

        void IForm.Show()
        {
            Show();
        }
    }
}