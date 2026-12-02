using System.Windows.Forms;

namespace GD.KhachHang
{
    partial class gd_KhachHang_searchHS
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }

            // Dispose custom timer
            DisposeSearchTimer();

            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            // Không còn dùng Designer để dựng UI; UI được tạo hoàn toàn trong code ở BuildRuntimeUI()/BuildDesignPreviewUI()
            // Giữ phương thức rỗng để tránh lỗi tham chiếu một phần.
            return;
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle5 = new System.Windows.Forms.DataGridViewCellStyle();
            this.txtSearch = new Controls.Controls.TextBox_MB();
            this.cbbModule = new Controls.Controls.ComboBox_5491();
            this.cbbCategory = new Controls.Controls.ComboBox_5491();
            this.cbbFolder = new Controls.Controls.ComboBox_5491();
            this.dgvResults = new Controls.Controls.Grid5491();
            this.btnSearch = new Controls.Controls.Button_5491();
            this.btnClose = new Controls.Controls.Button_5491();
			this.btnOpenList = new Controls.Controls.Button_5491();
            this.lblSearch = new System.Windows.Forms.Label();
            this.lblModule = new System.Windows.Forms.Label();
            this.lblCategory = new System.Windows.Forms.Label();
            this.lblFolder = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dgvResults)).BeginInit();
            this.SuspendLayout();
            // 
            // txtSearch
            // 
            this.txtSearch.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtSearch.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtSearch.Label = null;
            this.txtSearch.Location = new System.Drawing.Point(500, 35);
            this.txtSearch.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.txtSearch.MinimumSize = new System.Drawing.Size(1, 16);
            this.txtSearch.Name = "txtSearch";
            this.txtSearch.Padding = new System.Windows.Forms.Padding(5);
            this.txtSearch.ShowText = false;
            this.txtSearch.Size = new System.Drawing.Size(250, 30);
            this.txtSearch.TabIndex = 0;
            this.txtSearch.TextAlignment = System.Drawing.ContentAlignment.MiddleLeft;
            this.txtSearch.Watermark = "";
            // 
            // cbbModule
            // 
            this.cbbModule.DataSource = null;
            this.cbbModule.DisplayMember = "";
            this.cbbModule.IsUserChange = false;
            this.cbbModule.Location = new System.Drawing.Point(100, 35);
            this.cbbModule.Name = "cbbModule";
            this.cbbModule.Optional = "-- Tất cả Menu --";
            this.cbbModule.SelectedIndex = -1;
            this.cbbModule.SelectedItem = null;
            this.cbbModule.SelectedValue = null;
            this.cbbModule.Size = new System.Drawing.Size(250, 21);
            this.cbbModule.TabIndex = 1;
            this.cbbModule.ValueMember = "";
            this.cbbModule.Watermark = "Chọn một mục";
            // 
            // cbbCategory
            // 
            this.cbbCategory.DataSource = null;
            this.cbbCategory.DisplayMember = "";
            this.cbbCategory.IsUserChange = false;
            this.cbbCategory.Location = new System.Drawing.Point(100, 60);
            this.cbbCategory.Name = "cbbCategory";
            this.cbbCategory.Optional = "-- Tất cả nhóm hồ sơ --";
            this.cbbCategory.SelectedIndex = -1;
            this.cbbCategory.SelectedItem = null;
            this.cbbCategory.SelectedValue = null;
            this.cbbCategory.Size = new System.Drawing.Size(250, 21);
            this.cbbCategory.TabIndex = 2;
            this.cbbCategory.ValueMember = "";
            this.cbbCategory.Watermark = "Chọn một mục";
            // 
            // cbbFolder
            // 
            this.cbbFolder.DataSource = null;
            this.cbbFolder.DisplayMember = "";
            this.cbbFolder.IsUserChange = false;
            this.cbbFolder.Location = new System.Drawing.Point(100, 85);
            this.cbbFolder.Name = "cbbFolder";
            this.cbbFolder.Optional = "-- Tất cả loại hồ sơ --";
            this.cbbFolder.SelectedIndex = -1;
            this.cbbFolder.SelectedItem = null;
            this.cbbFolder.SelectedValue = null;
            this.cbbFolder.Size = new System.Drawing.Size(250, 21);
            this.cbbFolder.TabIndex = 3;
            this.cbbFolder.ValueMember = "";
            this.cbbFolder.Watermark = "Chọn một mục";
            // 
            // dgvResults
            // 
            this.dgvResults.AllowUserToAddRows = false;
            this.dgvResults.AllowUserToDeleteRows = false;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(243)))), ((int)(((byte)(255)))));
            this.dgvResults.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            this.dgvResults.AutoSizeRowsMode = System.Windows.Forms.DataGridViewAutoSizeRowsMode.AllCells;
            this.dgvResults.BackgroundColor = System.Drawing.Color.White;
            this.dgvResults.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Single;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvResults.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            this.dgvResults.ColumnHeadersHeight = 32;
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            dataGridViewCellStyle3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(48)))), ((int)(((byte)(48)))));
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgvResults.DefaultCellStyle = dataGridViewCellStyle3;
            this.dgvResults.EnableHeadersVisualStyles = false;
            this.dgvResults.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.dgvResults.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(80)))), ((int)(((byte)(160)))), ((int)(((byte)(255)))));
            this.dgvResults.Location = new System.Drawing.Point(12, 110);
            this.dgvResults.Name = "dgvResults";
            this.dgvResults.ReadOnly = true;
            dataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle4.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(243)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle4.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            dataGridViewCellStyle4.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(48)))), ((int)(((byte)(48)))));
            dataGridViewCellStyle4.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(80)))), ((int)(((byte)(160)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle4.SelectionForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle4.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvResults.RowHeadersDefaultCellStyle = dataGridViewCellStyle4;
            dataGridViewCellStyle5.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dgvResults.RowsDefaultCellStyle = dataGridViewCellStyle5;
            this.dgvResults.SelectedIndex = -1;
            this.dgvResults.Size = new System.Drawing.Size(876, 440);
            this.dgvResults.StripeEvenColor = System.Drawing.Color.Empty;
            this.dgvResults.StripeOddColor = System.Drawing.Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(243)))), ((int)(((byte)(255)))));
            this.dgvResults.TabIndex = 6;
            // 
            // btnSearch
            // 
            this.btnSearch.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnSearch.ButtonType = global::Controls.Controls.ButtonType.Search;
            this.btnSearch.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSearch.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSearch.Location = new System.Drawing.Point(770, 35);
            this.btnSearch.MinimumSize = new System.Drawing.Size(1, 1);
            this.btnSearch.Name = "btnSearch";
            this.btnSearch.Padding = new System.Windows.Forms.Padding(0, 0, 5, 0);
            this.btnSearch.Radius = 10;
            this.btnSearch.Size = new System.Drawing.Size(105, 30);
            this.btnSearch.Style = Sunny.UI.UIStyle.Custom;
            this.btnSearch.Symbol = 162443;
            this.btnSearch.SymbolHoverColor = System.Drawing.Color.Brown;
            this.btnSearch.TabIndex = 4;
            this.btnSearch.Text = "Tìm kiếm";
            this.btnSearch.TipsFont = new System.Drawing.Font("Microsoft Sans Serif", 9F);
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
            this.btnClose.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.btnClose.LightColor = System.Drawing.Color.FromArgb(((int)(((byte)(253)))), ((int)(((byte)(243)))), ((int)(((byte)(243)))));
            this.btnClose.Location = new System.Drawing.Point(770, 550);
            this.btnClose.MinimumSize = new System.Drawing.Size(1, 1);
            this.btnClose.Name = "btnClose";
            this.btnClose.Padding = new System.Windows.Forms.Padding(0, 0, 5, 0);
            this.btnClose.Radius = 10;
            this.btnClose.RectColor = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(80)))), ((int)(((byte)(80)))));
            this.btnClose.RectHoverColor = System.Drawing.Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(115)))), ((int)(((byte)(115)))));
            this.btnClose.RectPressColor = System.Drawing.Color.FromArgb(((int)(((byte)(184)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.btnClose.RectSelectedColor = System.Drawing.Color.FromArgb(((int)(((byte)(184)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.btnClose.Size = new System.Drawing.Size(89, 32);
            this.btnClose.Style = Sunny.UI.UIStyle.Custom;
            this.btnClose.Symbol = 361453;
            this.btnClose.TabIndex = 5;
            this.btnClose.Text = "Đóng";
            this.btnClose.TipsFont = new System.Drawing.Font("Microsoft Sans Serif", 9F);
			// 
			// btnOpenList
			// 
			this.btnOpenList.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
			this.btnOpenList.ButtonType = global::Controls.Controls.ButtonType.OpenFolder;
			this.btnOpenList.Cursor = System.Windows.Forms.Cursors.Hand;
			this.btnOpenList.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
			this.btnOpenList.Location = new System.Drawing.Point(655, 550);
			this.btnOpenList.MinimumSize = new System.Drawing.Size(1, 1);
			this.btnOpenList.Name = "btnOpenList";
			this.btnOpenList.Padding = new System.Windows.Forms.Padding(0, 0, 5, 0);
			this.btnOpenList.Radius = 10;
			this.btnOpenList.Size = new System.Drawing.Size(109, 32);
			this.btnOpenList.Style = Sunny.UI.UIStyle.Custom;
			this.btnOpenList.TabIndex = 12;
			this.btnOpenList.Text = "List Hồ sơ";
			this.btnOpenList.TipsFont = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            // 
            // lblSearch
            // 
            this.lblSearch.AutoSize = true;
            this.lblSearch.Location = new System.Drawing.Point(380, 40);
            this.lblSearch.Name = "lblSearch";
            this.lblSearch.Size = new System.Drawing.Size(104, 15);
            this.lblSearch.TabIndex = 7;
            this.lblSearch.Text = "Từ khóa tìm kiếm:";
            // 
            // lblModule
            // 
            this.lblModule.AutoSize = true;
            this.lblModule.Location = new System.Drawing.Point(12, 37);
            this.lblModule.Name = "lblModule";
            this.lblModule.Size = new System.Drawing.Size(75, 15);
            this.lblModule.TabIndex = 8;
            this.lblModule.Text = "Menu hồ sơ:";
            // 
            // lblCategory
            // 
            this.lblCategory.AutoSize = true;
            this.lblCategory.Location = new System.Drawing.Point(12, 61);
            this.lblCategory.Name = "lblCategory";
            this.lblCategory.Size = new System.Drawing.Size(77, 15);
            this.lblCategory.TabIndex = 9;
            this.lblCategory.Text = "Nhóm hồ sơ:";
            // 
            // lblFolder
            // 
            this.lblFolder.AutoSize = true;
            this.lblFolder.Location = new System.Drawing.Point(12, 85);
            this.lblFolder.Name = "lblFolder";
            this.lblFolder.Size = new System.Drawing.Size(67, 15);
            this.lblFolder.TabIndex = 10;
            this.lblFolder.Text = "Loại hồ sơ:";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(23, 559);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(104, 15);
            this.label1.TabIndex = 11;
            this.label1.Text = "Nhập tên mẫu biểu, hồ sơ vào ô tìm kiếm để hệ thống tìm mẫu biểu giúp bạn!";
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular);
            this.label1.Anchor = AnchorStyles.Left | AnchorStyles.Bottom;
            // 
            // gd_client_searchHS
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.ClientSize = new System.Drawing.Size(900, 600);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.lblFolder);
            this.Controls.Add(this.lblCategory);
            this.Controls.Add(this.lblModule);
            this.Controls.Add(this.lblSearch);
            this.Controls.Add(this.dgvResults);
			this.Controls.Add(this.btnOpenList);
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.btnSearch);
            this.Controls.Add(this.cbbFolder);
            this.Controls.Add(this.cbbCategory);
            this.Controls.Add(this.cbbModule);
            this.Controls.Add(this.txtSearch);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "gd_client_searchHS";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Tìm kiếm hồ sơ mẫu biểu";
            this.ZoomScaleRect = new System.Drawing.Rectangle(15, 15, 900, 600);
            ((System.ComponentModel.ISupportInitialize)(this.dgvResults)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private Label label1;
		private Controls.Controls.Button_5491 btnOpenList;
    }
}