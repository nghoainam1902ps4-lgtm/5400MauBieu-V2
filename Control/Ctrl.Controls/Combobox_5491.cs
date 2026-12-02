using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using Sunny.UI;

namespace Controls.Controls
{
    public class ComboBox_5491 : UserControl
    {
        private UIComboBox Combobox_Nam;

        public bool IsUserChange { get; set; }

        private string _optional;
        public string Optional
        {
            get => _optional;
            set
            {
                _optional = value;
                AddOptional(); // Gọi phương thức để thêm giá trị vào ComboBox
            }
        }

        public ComboBox_5491()
        {
            InitializeComponent();
            Combobox_Nam.FormattingEnabled = true;
            Combobox_Nam.Size = new System.Drawing.Size(200, 20);
            Combobox_Nam.SelectedIndexChanged += (s, e) => OnSelectedIndexChanged(EventArgs.Empty);
            Combobox_Nam.DropDown += (s, e) => OnDropDown(e);
            
            // Sửa lỗi hiển thị dropdown
            this.SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint | ControlStyles.DoubleBuffer | ControlStyles.ResizeRedraw, true);
            this.UpdateStyles();
        }

        public string Watermark
        {
            get => Combobox_Nam.Watermark;
            set => Combobox_Nam.Watermark = value;
        }

        public void AddRange(IEnumerable<object> items)
        {
            if (items != null)
            {
                foreach (var item in items)
                {
                    Combobox_Nam.Items.Add(item);
                }
            }
        }

        private void InitializeComponent()
        {
            this.Combobox_Nam = new Sunny.UI.UIComboBox();
            this.SuspendLayout();
            // 
            // Combobox_Nam
            // 
            this.Combobox_Nam.DropDownStyle = Sunny.UI.UIDropDownStyle.DropDownList;
            this.Combobox_Nam.Location = new System.Drawing.Point(0, 0);
            this.Combobox_Nam.Size = new System.Drawing.Size(150, 30);
            this.Combobox_Nam.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            this.Combobox_Nam.FillColor = System.Drawing.Color.White;
            this.Combobox_Nam.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Combobox_Nam.ItemHoverColor = System.Drawing.Color.FromArgb(((int)(((byte)(155)))), ((int)(((byte)(200)))), ((int)(((byte)(255)))));
            this.Combobox_Nam.ItemSelectForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(243)))), ((int)(((byte)(255)))));
            this.Combobox_Nam.Name = "Combobox_Nam";
            this.Combobox_Nam.TextAlignment = System.Drawing.ContentAlignment.MiddleLeft;
            this.Combobox_Nam.Watermark = "Chọn một mục";
            // 
            // ComboBox_5491
            // 
            this.Controls.Add(this.Combobox_Nam);
            this.Name = "ComboBox_5491";
            this.Size = new System.Drawing.Size(150, 30);
            this.ResumeLayout(false);
        }

        public int SelectedIndex
        {
            get => Combobox_Nam.SelectedIndex;
            set => Combobox_Nam.SelectedIndex = value;
        }

        public object[] Items
        {
            get => Combobox_Nam.Items.Cast<object>().ToArray();
        }

        public int Count
        {
            get => Combobox_Nam.Items.Count;
        }

        public object SelectedItem
        {
            get => Combobox_Nam.SelectedItem;
            set => Combobox_Nam.SelectedItem = value;
        }

        public object DataSource
        {
            get => Combobox_Nam.DataSource;
            set => Combobox_Nam.DataSource = value;
        }

        public string DisplayMember
        {
            get => Combobox_Nam.DisplayMember;
            set => Combobox_Nam.DisplayMember = value;
        }

        public string ValueMember
        {
            get => Combobox_Nam.ValueMember;
            set => Combobox_Nam.ValueMember = value;
        }

        public object SelectedValue
        {
            get => Combobox_Nam.SelectedValue;
            set => Combobox_Nam.SelectedValue = value;
        }

        public T GetSelected<T>()
        {
            if (Combobox_Nam.SelectedIndex >= 0 && Combobox_Nam.SelectedItem is T)
            {
                return (T)Combobox_Nam.SelectedItem;
            }
            return default(T);
        }

        public void SetDataSource<T>(List<T> list, string displayMember)
        {
            IsUserChange = false;
            Combobox_Nam.DataSource = list;
            Combobox_Nam.DisplayMember = displayMember;
            IsUserChange = true;
        }

        public void SetItems<T>(List<T> list, string displayMember)
        {
            Combobox_Nam.DisplayMember = displayMember;
            Combobox_Nam.Items.Clear(); // Xóa các mục trước đó
            AddOptional(); // Thêm giá trị Optional vào ComboBox
            if (list != null && list.Count > 0)
            {
                foreach (var item in list)
                {
                    Combobox_Nam.Items.Add(item);
                }
            }
        }

        public void TriggerChanged()
        {
            Combobox_Nam.SelectedIndex = Combobox_Nam.SelectedIndex; // Kích hoạt sự kiện SelectedIndexChanged
        }

        public void ClearDataSource()
        {
            Combobox_Nam.DataSource = null;
        }

        public void ClearItems()
        {
            Combobox_Nam.Items.Clear();
        }

        public void AddOptional()
        {
            // Kiểm tra xem Optional có hợp lệ và chưa có trong danh sách
            if (!string.IsNullOrEmpty(Optional) && !Combobox_Nam.Items.Contains(Optional))
            {
                Combobox_Nam.Items.Insert(0, Optional); // Thêm vào đầu danh sách
            }
        }

        public event EventHandler SelectedIndexChanged;
        public event EventHandler DropDown;

        protected virtual void OnSelectedIndexChanged(EventArgs e)
        {
            SelectedIndexChanged?.Invoke(this, e);
        }

        protected virtual void OnDropDown(EventArgs e)
        {
            DropDown?.Invoke(this, e);
        }

        protected override CreateParams CreateParams
        {
            get
            {
                CreateParams cp = base.CreateParams;
                cp.ExStyle |= 0x00010000; // WS_EX_CONTROLPARENT
                return cp;
            }
        }

        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);
            if (Combobox_Nam != null)
            {
                Combobox_Nam.Size = new System.Drawing.Size(this.Width, this.Height);
                Combobox_Nam.Location = new System.Drawing.Point(0, 0);
            }
        }

        protected override void SetBoundsCore(int x, int y, int width, int height, BoundsSpecified specified)
        {
            base.SetBoundsCore(x, y, width, height, specified);
            if (Combobox_Nam != null)
            {
                Combobox_Nam.Size = new System.Drawing.Size(width, height);
                Combobox_Nam.Location = new System.Drawing.Point(0, 0);
            }
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            if (Combobox_Nam != null)
            {
                Combobox_Nam.Size = new System.Drawing.Size(this.Width, this.Height);
                Combobox_Nam.Location = new System.Drawing.Point(0, 0);
            }
        }
    }
}