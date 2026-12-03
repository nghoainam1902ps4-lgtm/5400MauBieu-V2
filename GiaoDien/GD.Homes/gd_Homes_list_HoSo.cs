using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using Controls.Controls;
using Controls.Forms;
using Sunny.UI;

namespace GD.Homes
{
    public partial class gd_Homes_list_HoSo : BaseForm
    {
        private Grid5491 gridTabList;
        private TabControl _tabControl;
        private GD_Homes_Main _mainForm;
        private Button_5491 btnOpenProfile;
        private LabelMB _label1;
        private Button_5491 btnClose;

        public gd_Homes_list_HoSo()
        {
            InitializeComponent();
            InitializeGrid();
        }

        public gd_Homes_list_HoSo(TabControl tabControl, GD_Homes_Main mainForm) : this()
        {
            _tabControl = tabControl;
            _mainForm = mainForm;
            LoadTabData();
        }

        private void InitializeComponent()
        {
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle5 = new System.Windows.Forms.DataGridViewCellStyle();
            this.gridTabList = new Controls.Controls.Grid5491();
            this.btnOpenProfile = new Controls.Controls.Button_5491();
            this.btnClose = new Controls.Controls.Button_5491();
            this._label1 = new Controls.Controls.LabelMB();
            ((System.ComponentModel.ISupportInitialize)(this.gridTabList)).BeginInit();
            this.SuspendLayout();
            // 
            // gridTabList
            // 
            this.gridTabList.AllowUserToResizeRows = false;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(250)))), ((int)(((byte)(252)))));
            this.gridTabList.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            this.gridTabList.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.gridTabList.AutoSizeRowsMode = System.Windows.Forms.DataGridViewAutoSizeRowsMode.AllCells;
            this.gridTabList.BackgroundColor = System.Drawing.Color.White;
            this.gridTabList.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.gridTabList.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.None;
            this.gridTabList.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(244)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.gridTabList.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            this.gridTabList.ColumnHeadersHeight = 44;
            this.gridTabList.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            dataGridViewCellStyle3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(48)))), ((int)(((byte)(48)))));
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.gridTabList.DefaultCellStyle = dataGridViewCellStyle3;
            this.gridTabList.EnableHeadersVisualStyles = false;
            this.gridTabList.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.gridTabList.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(80)))), ((int)(((byte)(160)))), ((int)(((byte)(255)))));
            this.gridTabList.Location = new System.Drawing.Point(12, 35);
            this.gridTabList.Name = "gridTabList";
            dataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle4.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(243)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle4.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            dataGridViewCellStyle4.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(48)))), ((int)(((byte)(48)))));
            dataGridViewCellStyle4.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(80)))), ((int)(((byte)(160)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle4.SelectionForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle4.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.gridTabList.RowHeadersDefaultCellStyle = dataGridViewCellStyle4;
            this.gridTabList.RowHeadersVisible = false;
            dataGridViewCellStyle5.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle5.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle5.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            dataGridViewCellStyle5.Padding = new System.Windows.Forms.Padding(12, 8, 12, 8);
            dataGridViewCellStyle5.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(244)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle5.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.gridTabList.RowsDefaultCellStyle = dataGridViewCellStyle5;
            this.gridTabList.SelectedIndex = -1;
            this.gridTabList.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.CellSelect;
            this.gridTabList.Size = new System.Drawing.Size(775, 470);
            this.gridTabList.StripeOddColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(250)))), ((int)(((byte)(252)))));
            this.gridTabList.TabIndex = 0;
            // 
            // btnOpenProfile
            // 
            this.btnOpenProfile.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnOpenProfile.ButtonType = global::Controls.Controls.ButtonType.OpenFolder;
            this.btnOpenProfile.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnOpenProfile.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.btnOpenProfile.Location = new System.Drawing.Point(510, 530);
            this.btnOpenProfile.MinimumSize = new System.Drawing.Size(1, 1);
            this.btnOpenProfile.Name = "btnOpenProfile";
            this.btnOpenProfile.Padding = new System.Windows.Forms.Padding(0, 0, 5, 0);
            this.btnOpenProfile.Radius = 10;
            this.btnOpenProfile.Size = new System.Drawing.Size(120, 35);
            this.btnOpenProfile.Style = Sunny.UI.UIStyle.Custom;
            this.btnOpenProfile.Symbol = 361564;
            this.btnOpenProfile.SymbolColor = System.Drawing.Color.Gold;
            this.btnOpenProfile.TabIndex = 1;
            this.btnOpenProfile.Text = "Mở Hồ sơ";
            this.btnOpenProfile.TipsFont = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.btnOpenProfile.Click += new System.EventHandler(this.btnOpenProfile_Click);
            // 
            // btnClose
            // 
            this.btnClose.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnClose.ButtonType = global::Controls.Controls.ButtonType.Close;
            this.btnClose.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnClose.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(80)))), ((int)(((byte)(80)))));
            this.btnClose.FillColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(80)))), ((int)(((byte)(80)))));
            this.btnClose.FillHoverColor = System.Drawing.Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(115)))), ((int)(((byte)(115)))));
            this.btnClose.FillPressColor = System.Drawing.Color.FromArgb(((int)(((byte)(184)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.btnClose.FillSelectedColor = System.Drawing.Color.FromArgb(((int)(((byte)(184)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.btnClose.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.btnClose.LightColor = System.Drawing.Color.FromArgb(((int)(((byte)(253)))), ((int)(((byte)(243)))), ((int)(((byte)(243)))));
            this.btnClose.Location = new System.Drawing.Point(652, 530);
            this.btnClose.MinimumSize = new System.Drawing.Size(1, 1);
            this.btnClose.Name = "btnClose";
            this.btnClose.Padding = new System.Windows.Forms.Padding(0, 0, 5, 0);
            this.btnClose.Radius = 10;
            this.btnClose.RectColor = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(80)))), ((int)(((byte)(80)))));
            this.btnClose.RectHoverColor = System.Drawing.Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(115)))), ((int)(((byte)(115)))));
            this.btnClose.RectPressColor = System.Drawing.Color.FromArgb(((int)(((byte)(184)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.btnClose.RectSelectedColor = System.Drawing.Color.FromArgb(((int)(((byte)(184)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.btnClose.Size = new System.Drawing.Size(120, 35);
            this.btnClose.Style = Sunny.UI.UIStyle.Custom;
            this.btnClose.Symbol = 361453;
            this.btnClose.TabIndex = 2;
            this.btnClose.Text = "Đóng";
            this.btnClose.TipsFont = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // _label1
            // 
            this._label1.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this._label1.AutoSize = true;
            this._label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this._label1.ForeColor = System.Drawing.Color.Red;
            this._label1.Location = new System.Drawing.Point(29, 547);
            this._label1.Name = "_label1";
            this._label1.Size = new System.Drawing.Size(205, 18);
            this._label1.TabIndex = 20;
            this._label1.Text = "Nhấp 2 lần vào hồ sơ cần mở!";
            // 
            // f_Main_list_tab
            // 
            // Scale theo DPI màn hình (trước đây None: không scale). Ở 100% hệ số = 1, không đổi gì.
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.ClientSize = new System.Drawing.Size(800, 580);
            this.Controls.Add(this._label1);
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.btnOpenProfile);
            this.Controls.Add(this.gridTabList);
            this.MinimumSize = new System.Drawing.Size(600, 400);
            this.Name = "f_Main_list_tab";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Danh sách Hồ sơ đang mở";
            this.ZoomScaleRect = new System.Drawing.Rectangle(15, 15, 800, 580);
            ((System.ComponentModel.ISupportInitialize)(this.gridTabList)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        private void InitializeGrid()
        {
            // Cấu hình Grid5491
            gridTabList.AllowUserToAddRows = false;
            gridTabList.AllowUserToDeleteRows = false;
            gridTabList.ReadOnly = true;
            gridTabList.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            gridTabList.MultiSelect = false;
            gridTabList.RowHeadersVisible = false;
            gridTabList.Font = new Font("Microsoft Sans Serif", 10F);
            gridTabList.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
            gridTabList.DefaultCellStyle.WrapMode = DataGridViewTriState.True;

            // Tạo các cột
            DataGridViewTextBoxColumn colSTT = new DataGridViewTextBoxColumn();
            colSTT.Name = "STT";
            colSTT.HeaderText = "STT";
            colSTT.Width = 50;
            colSTT.MinimumWidth = 50;
            colSTT.ReadOnly = true;
            colSTT.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;

            DataGridViewTextBoxColumn colTemplateName = new DataGridViewTextBoxColumn();
            colTemplateName.Name = "TemplateName";
            colTemplateName.HeaderText = "Tên mẫu biểu hồ sơ";
            colTemplateName.ReadOnly = true;
            colTemplateName.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            colTemplateName.DefaultCellStyle.WrapMode = DataGridViewTriState.True;

            DataGridViewTextBoxColumn colCustomerName = new DataGridViewTextBoxColumn();
            colCustomerName.Name = "CustomerName";
            colCustomerName.HeaderText = "Tên khách hàng";
            colCustomerName.ReadOnly = true;
            colCustomerName.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            colCustomerName.DefaultCellStyle.WrapMode = DataGridViewTriState.True;

            gridTabList.Columns.AddRange(new DataGridViewColumn[] { colSTT, colTemplateName, colCustomerName });

            // Event double click
            gridTabList.CellDoubleClick += GridTabList_CellDoubleClick;
        }

        private void LoadTabData()
        {
            if (_tabControl == null) return;

            gridTabList.Rows.Clear();

            for (int i = 0; i < _tabControl.TabPages.Count; i++)
            {
                TabPage tabPage = _tabControl.TabPages[i];
                BaseForm baseForm = tabPage.Controls.OfType<BaseForm>().FirstOrDefault();
                
                if (baseForm != null)
                {
                    string templateName = tabPage.Text.Trim();
                    string customerName = GetCustomerNameFromForm(baseForm);

                    gridTabList.Rows.Add(i + 1, templateName, customerName);
                }
            }
        }

        private string GetCustomerNameFromForm(BaseForm form)
        {
            try
            {
                // Tìm kiếm trong DataGridView trước
                string customerName = FindCustomerNameInDataGridViews(form.Controls);
                
                if (string.IsNullOrEmpty(customerName))
                {
                    // Tìm kiếm trong TextBox
                    customerName = FindFirstValidTextBoxValue(form.Controls);
                }

                return customerName ?? string.Empty;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error in GetCustomerNameFromForm: {ex.Message}");
                return string.Empty;
            }
        }

        private string FindCustomerNameInDataGridViews(Control.ControlCollection controls)
        {
            foreach (Control control in controls)
            {
                if (control is DataGridView dgv)
                {
                    string customerName = GetValueByRowHeader(dgv, "Tên khách hàng");
                    if (!string.IsNullOrEmpty(customerName))
                    {
                        return customerName.Trim();
                    }
                }
                
                if (control.HasChildren)
                {
                    string result = FindCustomerNameInDataGridViews(control.Controls);
                    if (!string.IsNullOrEmpty(result))
                    {
                        return result;
                    }
                }
            }
            
            return string.Empty;
        }

        private string GetValueByRowHeader(DataGridView dgv, string header)
        {
            try
            {
                foreach (DataGridViewRow r in dgv.Rows)
                {
                    if (r.Cells.Count >= 2)
                    {
                        var left = Convert.ToString(r.Cells[0].Value)?.Trim();
                        if (string.Equals(left, header, StringComparison.CurrentCultureIgnoreCase))
                        {
                            var right = Convert.ToString(r.Cells[1].Value)?.Trim();
                            if (!string.IsNullOrEmpty(right))
                            {
                                return right;
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error in GetValueByRowHeader: {ex.Message}");
            }
            
            return null;
        }

        private string FindFirstValidTextBoxValue(Control.ControlCollection controls)
        {
            foreach (Control control in controls)
            {
                if (control is TextBox textBox && !string.IsNullOrEmpty(textBox.Text))
                {
                    string value = textBox.Text.Trim();
                    if (IsCustomerNameValue(value))
                    {
                        return value;
                    }
                }
                
                if (control.HasChildren)
                {
                    string result = FindFirstValidTextBoxValue(control.Controls);
                    if (!string.IsNullOrEmpty(result))
                    {
                        return result;
                    }
                }
            }
            
            return string.Empty;
        }

        private bool IsCustomerNameValue(string value)
        {
            if (string.IsNullOrEmpty(value)) return false;

            string lowerValue = value.ToLower().Trim();
            
            // Các từ không phải tên người
            string[] excludeWords = {
                "tên khách hàng", "khách hàng", "customer", "client", "người dùng",
                "họ tên", "họ và tên", "full name", "name", "ten", "hoten",
                "cccd", "cmnd", "số điện thoại", "phone", "địa chỉ", "address",
                "ngày", "tháng", "năm", "date", "thời gian", "time"
            };
            
            if (excludeWords.Any(word => lowerValue.Contains(word)))
            {
                return false;
            }

            // Kiểm tra xem giá trị có phải là tên người không
            bool hasLetter = value.Any(char.IsLetter);
            bool notAllDigit = !value.All(char.IsDigit);
            bool hasMinLength = value.Length > 2;
            
            return hasLetter && notAllDigit && hasMinLength;
        }

        private void GridTabList_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            OpenSelectedTab();
        }

        private void btnOpenProfile_Click(object sender, EventArgs e)
        {
            OpenSelectedTab();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void OpenSelectedTab()
        {
            if (gridTabList.SelectedRows.Count > 0 && _tabControl != null)
            {
                try
                {
                    int selectedIndex = gridTabList.SelectedRows[0].Index;
                    int tabIndex = selectedIndex;

                    if (tabIndex >= 0 && tabIndex < _tabControl.TabPages.Count)
                    {
                        // Active tab tương ứng
                        _tabControl.SelectedIndex = tabIndex;
                        
                        // Không đóng form danh sách tab
                        // this.Close(); // Đã xóa dòng này
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Lỗi khi chuyển tab: {ex.Message}", "Lỗi", 
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            else
            {
                MessageBox.Show("Vui lòng chọn một dòng để mở hồ sơ.", "Thông báo", 
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            LoadTabData();
        }
    }
}