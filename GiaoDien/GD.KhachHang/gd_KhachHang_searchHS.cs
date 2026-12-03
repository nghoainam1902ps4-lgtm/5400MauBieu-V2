using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Reflection;
using System.Windows.Forms;
using Controls.Controls;
using Controls.Forms;
using GD.Hoso;
using GD.QLTep;
using GD.Homes;
using Ninject;
using Ninject.Parameters;
using Models.Entities;
using Models.Helpers;
using Models.Interfaces.Menu;
using Models.Interfaces.Profile;
using Models.Models.Core;
using Models.Models.Menu;
using Models.Models.Profile;
using Models.ResourceFiles.Core;
using Models.ResourceFiles.Messages;

namespace GD.KhachHang
{
    public partial class gd_KhachHang_searchHS : BaseForm
    {
        private IMenuService _menuService;
        private UserModel _currentUser;
        private Form _parentForm;
        private new Timer _searchTimer;
        
        // Controls
        private TextBox_MB txtSearch;
        private ComboBox_5491 cbbModule;
        private ComboBox_5491 cbbCategory;
        private ComboBox_5491 cbbFolder;
        private Grid5491 dgvResults;
        private Button_5491 btnSearch;
        private Button_5491 btnClose;
        private Label lblSearch;
        private Label lblModule;
        private Label lblCategory;
        private Label lblFolder;
        
        // Data
        private List<MenuModel> _allMenus;

        public gd_KhachHang_searchHS() : this(null)
        {
        }

        public gd_KhachHang_searchHS(Form parentForm)
        {
            // Không dùng InitializeComponent; tự dựng UI bằng code để tương thích Designer và runtime
            if (IsInDesignMode())
            {
                BuildDesignPreviewUI();
                return;
            }

            BuildRuntimeUI();

            SetupDataGridView();
            _parentForm = parentForm;
            _menuService = MauBieuIoc.Kernel.Get<IMenuService>(new IParameter[0]);
            _currentUser = FormCore.User;
            LoadData();
            SetupEvents();

            // Thiết lập vị trí hiển thị ở giữa màn hình/parent form
            SetupFormPosition();

            // Khởi tạo timer cho real-time search
            SetupSearchTimer();
        }

        private void BuildRuntimeUI()
        {
            this.AutoScaleMode = AutoScaleMode.None;
            this.ClientSize = new Size(900, 600);
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.StartPosition = FormStartPosition.CenterParent;
            this.Text = "Tìm kiếm hồ sơ mẫu biểu";

            // Khởi tạo controls tùy biến
            txtSearch = new TextBox_MB();
            cbbModule = new ComboBox_5491();
            cbbCategory = new ComboBox_5491();
            cbbFolder = new ComboBox_5491();
            dgvResults = new Grid5491();
            btnSearch = new Button_5491();
            btnClose = new Button_5491();
            btnOpenList = new Button_5491();
            lblSearch = new Label();
            lblModule = new Label();
            lblCategory = new Label();
            lblFolder = new Label();
            label1 = new Label();

            // Thuộc tính cơ bản (tương đương Designer)
            txtSearch.Location = new Point(500, 35);
            txtSearch.Size = new Size(250, 30);
            txtSearch.Padding = new Padding(5);
            txtSearch.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Regular);

            cbbModule.Location = new Point(100, 35); cbbModule.Size = new Size(250, 21); cbbModule.Optional = "-- Tất cả Menu --";
            cbbCategory.Location = new Point(100, 60); cbbCategory.Size = new Size(250, 21); cbbCategory.Optional = "-- Tất cả nhóm hồ sơ --";
            cbbFolder.Location = new Point(100, 85); cbbFolder.Size = new Size(250, 21); cbbFolder.Optional = "-- Tất cả loại hồ sơ --";

            dgvResults.Location = new Point(12, 110); dgvResults.Size = new Size(876, 440);
            dgvResults.AllowUserToAddRows = false; dgvResults.AllowUserToDeleteRows = false; dgvResults.ReadOnly = true;

            btnSearch.Text = "Tìm kiếm"; btnSearch.Location = new Point(770, 35); btnSearch.Size = new Size(105, 30); btnSearch.ButtonType = ButtonType.Search;
            btnOpenList.Text = "List Hồ sơ"; btnOpenList.Location = new Point(615, 550); btnOpenList.Size = new Size(109, 32); btnOpenList.ButtonType = ButtonType.OpenFolder; btnOpenList.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;

            btnClose.Text = "Đóng"; btnClose.Location = new Point(770, 550); btnClose.Size = new Size(89, 32); btnClose.ButtonType = ButtonType.Close; btnClose.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;

            lblModule.AutoSize = true; lblModule.Location = new Point(12, 37); lblModule.Text = "Menu hồ sơ:";
            lblCategory.AutoSize = true; lblCategory.Location = new Point(12, 61); lblCategory.Text = "Nhóm hồ sơ:";
            lblFolder.AutoSize = true; lblFolder.Location = new Point(12, 85); lblFolder.Text = "Loại hồ sơ:";
            lblSearch.AutoSize = true; lblSearch.Location = new Point(380, 40); lblSearch.Text = "Từ khóa tìm kiếm:";

            label1.AutoSize = true; label1.Location = new Point(23, 559);
            label1.Text = "Nhập tên mẫu biểu, hồ sơ vào ô tìm kiếm để hệ thống tìm mẫu biểu giúp bạn!";
            label1.Font = new Font("Microsoft Sans Serif", 10F, FontStyle.Regular);

            // Thêm vào form
            this.Controls.Add(label1);
            this.Controls.Add(lblFolder);
            this.Controls.Add(lblCategory);
            this.Controls.Add(lblModule);
            this.Controls.Add(lblSearch);
            this.Controls.Add(dgvResults);
            this.Controls.Add(btnOpenList);
            this.Controls.Add(btnClose);
            this.Controls.Add(btnSearch);
            this.Controls.Add(cbbFolder);
            this.Controls.Add(cbbCategory);
            this.Controls.Add(cbbModule);
            this.Controls.Add(txtSearch);

            // Toạ độ ở trên thiết kế cho 96 DPI: scale một lần theo DPI màn hình (100% => không đổi)
            global::Controls.Helpers.DpiHelper.ScaleControl(this);
        }

        private void BuildDesignPreviewUI()
        {
            // Dựng UI preview bằng control chuẩn để luôn hiển thị trong Designer
            this.AutoScaleMode = AutoScaleMode.None;
            this.ClientSize = new Size(900, 600);
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.StartPosition = FormStartPosition.CenterParent;
            this.Text = "Tìm kiếm hồ sơ mẫu biểu (Design Preview)";

            var txt = new TextBox { Location = new Point(500, 35), Size = new Size(250, 22) };
            var c1 = new ComboBox { Location = new Point(100, 35), Size = new Size(250, 21) };
            var c2 = new ComboBox { Location = new Point(100, 60), Size = new Size(250, 21) };
            var c3 = new ComboBox { Location = new Point(100, 85), Size = new Size(250, 21) };
            var grid = new DataGridView { Location = new Point(12, 110), Size = new Size(876, 440), ReadOnly = true, AllowUserToAddRows = false, AllowUserToDeleteRows = false, RowHeadersVisible = false };
            var bFind = new Button { Text = "Tìm kiếm", Location = new Point(770, 35), Size = new Size(105, 30) };
            var bList = new Button { Text = "List Hồ sơ", Location = new Point(655, 550), Size = new Size(109, 32) };
            var bClose = new Button { Text = "Đóng", Location = new Point(770, 550), Size = new Size(89, 32) };
            var ls = new Label { AutoSize = true, Location = new Point(380, 40), Text = "Từ khóa tìm kiếm:" };
            var lm = new Label { AutoSize = true, Location = new Point(12, 37), Text = "Menu hồ sơ:" };
            var lc = new Label { AutoSize = true, Location = new Point(12, 61), Text = "Nhóm hồ sơ:" };
            var lf = new Label { AutoSize = true, Location = new Point(12, 85), Text = "Loại hồ sơ:" };
            var info = new Label { AutoSize = true, Location = new Point(23, 559), Text = "Nhập tên mẫu biểu, hồ sơ vào ô tìm kiếm để hệ thống tìm giúp bạn!" };

            this.Controls.Add(info);
            this.Controls.Add(lf);
            this.Controls.Add(lc);
            this.Controls.Add(lm);
            this.Controls.Add(ls);
            this.Controls.Add(grid);
            this.Controls.Add(bList);
            this.Controls.Add(bClose);
            this.Controls.Add(bFind);
            this.Controls.Add(c3);
            this.Controls.Add(c2);
            this.Controls.Add(c1);
            this.Controls.Add(txt);
        }

        private bool IsInDesignMode()
        {
            // Kiểm tra nhiều cách để chắc chắn khi ở design-time
            if (LicenseManager.UsageMode == LicenseUsageMode.Designtime)
            {
                return true;
            }

            if (DesignMode)
            {
                return true;
            }

            if (Site != null && Site.DesignMode)
            {
                return true;
            }

            return false;
        }

        private void SetupFormPosition()
        {
            // Thiết lập vị trí form ở giữa màn hình hoặc parent form
            if (_parentForm != null)
            {
                // Tính toán vị trí ở giữa parent form
                this.StartPosition = FormStartPosition.Manual;
                
                // Đợi form load xong rồi mới set vị trí
                this.Load += (s, e) => {
                    CenterToParent();
                };
            }
            else
            {
                this.StartPosition = FormStartPosition.CenterScreen;
            }
        }

        private void CenterToParent()
        {
            if (_parentForm != null)
            {
                // Tính toán vị trí ở giữa parent form
                int x = _parentForm.Location.X + (_parentForm.Width - this.Width) / 2;
                int y = _parentForm.Location.Y + (_parentForm.Height - this.Height) / 2;
                
                // Đảm bảo form không bị ra ngoài màn hình
                var screen = Screen.FromControl(_parentForm);
                x = Math.Max(screen.WorkingArea.X, Math.Min(x, screen.WorkingArea.Right - this.Width));
                y = Math.Max(screen.WorkingArea.Y, Math.Min(y, screen.WorkingArea.Bottom - this.Height));
                
                this.Location = new Point(x, y);
            }
        }

        private void SetupSearchTimer()
        {
            // Khởi tạo timer với delay 500ms để tránh search quá nhiều khi user đang gõ
            _searchTimer = new Timer();
            _searchTimer.Interval = 500; // 500ms delay
            _searchTimer.Tick += SearchTimer_Tick;
        }

        private void SearchTimer_Tick(object sender, EventArgs e)
        {
            // Dừng timer và thực hiện search
            _searchTimer.Stop();
            PerformSearch();
        }

        private void SetupDataGridView()
        {
            dgvResults.Columns.Clear();
            
            // === THIẾT LẬP CƠ BẢN GIỐNG F_Info_Branch ===
            dgvResults.AllowUserToAddRows = false;
            dgvResults.AllowUserToDeleteRows = false;
            dgvResults.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
            dgvResults.BackgroundColor = Color.White;
            dgvResults.RowTemplate.Height = 25;
            
            // === THIẾT LẬP STYLE CHO HEADER ===
            var headerStyle = new DataGridViewCellStyle();
            headerStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
            headerStyle.BackColor = Color.FromArgb(235, 243, 255); // Màu xanh nhạt giống F_Info_Branch
            headerStyle.Font = new Font("Microsoft Sans Serif", 9.75f, FontStyle.Regular);
            headerStyle.ForeColor = SystemColors.WindowText;
            headerStyle.SelectionBackColor = SystemColors.Highlight;
            headerStyle.SelectionForeColor = SystemColors.HighlightText;
            headerStyle.WrapMode = DataGridViewTriState.True;
            dgvResults.ColumnHeadersDefaultCellStyle = headerStyle;
            dgvResults.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            
            // === THIẾT LẬP STYLE CHO ROWS ===
            var rowStyle = new DataGridViewCellStyle();
            rowStyle.Font = new Font("Microsoft Sans Serif", 9.75f, FontStyle.Regular);
            rowStyle.WrapMode = DataGridViewTriState.True;
            rowStyle.BackColor = Color.White;
            dgvResults.RowsDefaultCellStyle = rowStyle;
            
            // === THIẾT LẬP ALTERNATING ROWS ===
            dgvResults.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(235, 243, 255);
            dgvResults.ApplyModernStyle();
            // === THIẾT LẬP DEFAULT CELL STYLE ===
            var defaultCellStyle = new DataGridViewCellStyle();
            defaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
            defaultCellStyle.BackColor = SystemColors.Window;
            defaultCellStyle.Font = new Font("Microsoft Sans Serif", 9.75f, FontStyle.Regular);
            defaultCellStyle.ForeColor = SystemColors.ControlText;
            defaultCellStyle.SelectionBackColor = SystemColors.Highlight;
            defaultCellStyle.SelectionForeColor = SystemColors.HighlightText;
            defaultCellStyle.WrapMode = DataGridViewTriState.False;
            dgvResults.DefaultCellStyle = defaultCellStyle;
            
            // === TẠO COLUMNS (GIỮ NGUYÊN TÍNH NĂNG) ===
            // Cột 1: Số thứ tự
            var colSTT = new DataGridViewTextBoxColumn();
            colSTT.Name = "STT";
            colSTT.HeaderText = "STT";
            colSTT.Width = 50;
            colSTT.ReadOnly = true;
            dgvResults.Columns.Add(colSTT);

            // Cột 2: Tên Menu (Module Title)
            var colMenuName = new DataGridViewTextBoxColumn();
            colMenuName.Name = "MenuName";
            colMenuName.HeaderText = "Tên Menu";
            colMenuName.Width = 120;
            colMenuName.ReadOnly = true;
            dgvResults.Columns.Add(colMenuName);

            // Cột 3: Tên nhóm hồ sơ (Category Title)
            var colCategoryName = new DataGridViewTextBoxColumn();
            colCategoryName.Name = "CategoryName";
            colCategoryName.HeaderText = "Tên nhóm hồ sơ";
            colCategoryName.Width = 220;
            colCategoryName.ReadOnly = true;
            dgvResults.Columns.Add(colCategoryName);

            // Cột 4: Loại hồ sơ (Folder Title)
            var colFolderName = new DataGridViewTextBoxColumn();
            colFolderName.Name = "FolderName";
            colFolderName.HeaderText = "Loại hồ sơ";
            colFolderName.Width = 300;
            colFolderName.ReadOnly = true;
            dgvResults.Columns.Add(colFolderName);

            // Cột 5: Icon (ImgMenu)
            var colIcon = new DataGridViewImageColumn();
            colIcon.Name = "IconImage";
            colIcon.HeaderText = "Icon hồ sơ";
            colIcon.Width = 80;
            colIcon.ReadOnly = true;
            colIcon.ImageLayout = DataGridViewImageCellLayout.Zoom;
            dgvResults.Columns.Add(colIcon);

            // Hidden columns for data
            var colModuleId = new DataGridViewTextBoxColumn();
            colModuleId.Name = "ModuleId";
            colModuleId.Visible = false;
            dgvResults.Columns.Add(colModuleId);

            var colCategoryId = new DataGridViewTextBoxColumn();
            colCategoryId.Name = "CategoryId";
            colCategoryId.Visible = false;
            dgvResults.Columns.Add(colCategoryId);

            var colFolderId = new DataGridViewTextBoxColumn();
            colFolderId.Name = "FolderId";
            colFolderId.Visible = false;
            dgvResults.Columns.Add(colFolderId);
        }

        private void LoadData()
        {
            try
            {
                // Load menu data
                _allMenus = _menuService.GetMenus(_currentUser);
                
                // Load combobox data
                LoadModuleComboBox();
                LoadCategoryComboBox();
                LoadFolderComboBox();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi tải dữ liệu: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);

            }
        }

        private void LoadModuleComboBox()
        {
            cbbModule.DataSource = null;
            var moduleList = new List<ComboBoxItem>();
            moduleList.Add(new ComboBoxItem { Text = "-- Tất cả Menu --", Value = null });
            
            if (_allMenus != null)
            {
                foreach (var module in _allMenus)
                {
                    moduleList.Add(new ComboBoxItem { Text = module.Title, Value = module });
                }
            }
            
            cbbModule.DataSource = moduleList;
            cbbModule.DisplayMember = "Text";
            cbbModule.ValueMember = "Value";
            cbbModule.SelectedIndex = 0;
        }

        private void LoadCategoryComboBox()
        {
            var selectedModule = GetSelectedModule();
            
            cbbCategory.DataSource = null;
            var categoryList = new List<ComboBoxItem>();
            categoryList.Add(new ComboBoxItem { Text = "-- Tất cả nhóm hồ sơ --", Value = null });
            
            if (selectedModule != null && selectedModule.SubMenus != null)
            {
                foreach (var category in selectedModule.SubMenus)
                {
                    categoryList.Add(new ComboBoxItem { Text = category.Title, Value = category });
                }
            }
            else if (selectedModule == null && _allMenus != null)
            {
                // Show all categories from all modules
                foreach (var module in _allMenus)
                {
                    if (module.SubMenus != null)
                    {
                        foreach (var category in module.SubMenus)
                        {
                            categoryList.Add(new ComboBoxItem { Text = category.Title, Value = category });
                        }
                    }
                }
            }
            
            cbbCategory.DataSource = categoryList;
            cbbCategory.DisplayMember = "Text";
            cbbCategory.ValueMember = "Value";
            cbbCategory.SelectedIndex = 0;
        }

        private void LoadFolderComboBox()
        {
            var selectedCategory = GetSelectedCategory();
            
            cbbFolder.DataSource = null;
            var folderList = new List<ComboBoxItem>();
            folderList.Add(new ComboBoxItem { Text = "-- Tất cả loại hồ sơ --", Value = null });
            
            if (selectedCategory != null && selectedCategory.SubMenus != null)
            {
                foreach (var folder in selectedCategory.SubMenus)
                {
                    folderList.Add(new ComboBoxItem { Text = folder.Title, Value = folder });
                }
            }
            else if (selectedCategory == null)
            {
                // Show all folders from all categories
                if (_allMenus != null)
                {
                    foreach (var module in _allMenus)
                    {
                        if (module.SubMenus != null)
                        {
                            foreach (var category in module.SubMenus)
                            {
                                if (category.SubMenus != null)
                                {
                                    foreach (var folder in category.SubMenus)
                                    {
                                        folderList.Add(new ComboBoxItem { Text = folder.Title, Value = folder });
                                    }
                                }
                            }
                        }
                    }
                }
            }
            
            cbbFolder.DataSource = folderList;
            cbbFolder.DisplayMember = "Text";
            cbbFolder.ValueMember = "Value";
            cbbFolder.SelectedIndex = 0;
        }

        private void SetupEvents()
        {
            btnSearch.Click += BtnSearch_Click;
            btnClose.Click += BtnClose_Click;
            if (btnOpenList != null)
            {
                btnOpenList.Click += BtnOpenList_Click;
            }
            cbbModule.SelectedIndexChanged += CbbModule_SelectedIndexChanged;
            cbbCategory.SelectedIndexChanged += CbbCategory_SelectedIndexChanged;
            txtSearch.KeyDown += TxtSearch_KeyDown;
            txtSearch.TextChanged += TxtSearch_TextChanged; // Real-time search
            dgvResults.CellDoubleClick += DgvResults_CellDoubleClick;
        }

        private void BtnOpenList_Click(object sender, EventArgs e)
        {
            try
            {
                var mainForm = _parentForm as GD.Homes.GD_Homes_Main ?? FindMainForm();
                var tab = GetMainTabControl(mainForm);
                if (mainForm != null && tab != null)
                {
                    var listForm = new gd_Homes_list_HoSo(tab, mainForm);
                    listForm.Show(this);
                }
                else
                {
                    MessageBox.Show("Không tìm thấy danh sách hồ sơ đang mở.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi mở danh sách hồ sơ đang mở: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private GD.Homes.GD_Homes_Main FindMainForm()
        {
            return Application.OpenForms.OfType<GD.Homes.GD_Homes_Main>().FirstOrDefault();
        }

        private TabControl GetMainTabControl(GD.Homes.GD_Homes_Main mainForm)
        {
            if (mainForm == null) return null;
            var field = typeof(GD.Homes.GD_Homes_Main).GetField("_tab", BindingFlags.NonPublic | BindingFlags.Instance);
            return field?.GetValue(mainForm) as TabControl;
        }

        private void CbbModule_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadCategoryComboBox();
            LoadFolderComboBox();
            
            // Trigger real-time search khi thay đổi module
            TriggerRealTimeSearch();
        }

        private void CbbCategory_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadFolderComboBox();
            
            // Trigger real-time search khi thay đổi category
            TriggerRealTimeSearch();
        }

        private void TriggerRealTimeSearch()
        {
            // Chỉ search nếu có text hoặc đã chọn filter
            if (!string.IsNullOrWhiteSpace(txtSearch.Text) || 
                GetSelectedModule() != null || 
                GetSelectedCategory() != null)
            {
                _searchTimer.Stop();
                _searchTimer.Start();
            }
        }

        private void TxtSearch_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                // Dừng timer và search ngay lập tức khi nhấn Enter
                _searchTimer.Stop();
                PerformSearch();
            }
        }

        private void TxtSearch_TextChanged(object sender, EventArgs e)
        {
            // Reset timer mỗi khi text thay đổi
            _searchTimer.Stop();
            _searchTimer.Start();
        }

        private void BtnSearch_Click(object sender, EventArgs e)
        {
            PerformSearch();
        }

        private void BtnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void DisposeSearchTimer()
        {
            // Dispose timer khi form đóng
            if (_searchTimer != null)
            {
                _searchTimer.Stop();
                _searchTimer.Dispose();
                _searchTimer = null;
            }
        }

        private void DgvResults_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                try
                {
                    // Lấy thông tin từ row được chọn
                    var row = dgvResults.Rows[e.RowIndex];
                    var folderId = row.Cells["FolderId"].Value?.ToString();
                    var folderTitle = row.Cells["FolderName"].Value?.ToString();
                    
                    if (!string.IsNullOrEmpty(folderId) && Guid.TryParse(folderId, out Guid folderGuid))
                    {
                        // Tạo MenuModel giống như trong sidebar
                        var menuModel = new MenuModel
                        {
                            Tag = folderGuid,
                            Title = folderTitle ?? "Hồ sơ",
                            ShortcutKeyString = "000000" // Default shortcut
                        };

                        // Gọi logic mở tab giống như sidebar (form sẽ không tự động đóng)
                        OpenProfileTab(menuModel);
                    }
                    else
                    {
                        MessageBox.Show("Không thể mở hồ sơ. Thông tin không hợp lệ.", "Lỗi", 
                                      MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Lỗi khi mở hồ sơ: {ex.Message}", "Lỗi", 
                                  MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void OpenProfileTab(MenuModel menuModel)
        {
            try
            {
                bool success = false;
                
                // Ưu tiên gọi logic của main form để mở trong TAB (giống sidebar)
                var mainForm = _parentForm as GD.Homes.GD_Homes_Main ?? FindMainForm();
                if (mainForm != null)
                {
                    var method = typeof(GD.Homes.GD_Homes_Main).GetMethod("HandleDatabaseMenuClick", 
                        System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
                    if (method != null)
                    {
                        method.Invoke(mainForm, new object[] { menuModel });
                        success = true;
                    }
                }

                // Fallback: Tự implement logic mở tab
                if (!success)
                {
                    success = OpenProfileTabDirect(menuModel);
                }

                // Không tự động đóng form - để user tự đóng khi muốn
                if (success)
                {
                    // Form vẫn mở để user có thể tiếp tục tìm kiếm hoặc mở thêm tab khác
                    // Có thể hiển thị thông báo thành công nếu cần
                    // MessageBox.Show("Đã mở hồ sơ thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi mở tab hồ sơ: {ex.Message}", "Lỗi", 
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private bool OpenProfileTabDirect(MenuModel menuModel)
        {
            try
            {
                // Lấy các services cần thiết
                var profileService = MauBieuIoc.Kernel.Get<IProfileService>(new IParameter[0]);
                
                // Kiểm tra asset showing
                string assetShowingTitle = gd_HoSo_TaoHoSo.GetAssetShowingTitle();
                if (assetShowingTitle != null)
                {
                    MessageBox.Show("Vui lòng đóng màn hình " + assetShowingTitle + " trước khi thực hiện thao tác này", 
                                  "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return false;
                }

                // Mở form tạo profile theo logic gốc
                Guid folderTemplateId = (Guid)menuModel.Tag;
                var profileShowTypeModel = profileService.IsTemplateCategoryType(FormCore.User, folderTemplateId);
                
                if (profileShowTypeModel.IsShowCategoryType)
                {
                    var f_File_Profile = MauBieuIoc.Kernel.Get<GD_QLTep_HoSo>(new IParameter[0]);
                    f_File_Profile.Text = menuModel.Title;
                    f_File_Profile.Code = "000000";
                    f_File_Profile.SelectedFolderId = profileShowTypeModel.SelectedFolderId.GetValueOrDefault(Guid.Empty);
                    f_File_Profile.Show();
                }
                else
                {
                    var f_profile_profile_create = MauBieuIoc.Kernel.Get<gd_HoSo_TaoHoSo>(new IParameter[0]);
                    if (f_profile_profile_create.CheckVersion != 10)
                    {
                        throw new Exception("Lỗi chưa xác định (E001)!"); //Loi ban quyen
                    }
                    f_profile_profile_create.Text = menuModel.Title;
                    f_profile_profile_create.FormCode = menuModel.ShortcutKeyString;
                    f_profile_profile_create.Init(folderTemplateId, profileShowTypeModel?.SelectedFolderId, null, null);
                    f_profile_profile_create.Show();
                }
                
                return true; // Thành công
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi mở hồ sơ: {ex.Message}", "Lỗi", 
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false; // Thất bại
            }
        }

        private void PerformSearch()
        {
            try
            {
                var searchText = txtSearch.Text.Trim().ToLower();
                var selectedModule = GetSelectedModule();
                var selectedCategory = GetSelectedCategory();
                var selectedFolder = GetSelectedFolder();

                var results = new List<SearchResultItem>();

                if (_allMenus != null)
                {
                    foreach (var module in _allMenus)
                    {
                        // Filter by module if selected
                        if (selectedModule != null && module != selectedModule)
                            continue;

                        if (module.SubMenus != null)
                        {
                            foreach (var category in module.SubMenus)
                            {
                                // Filter by category if selected
                                if (selectedCategory != null && category != selectedCategory)
                                    continue;

                                if (category.SubMenus != null)
                                {
                                    foreach (var folder in category.SubMenus)
                                    {
                                        // Filter by folder if selected
                                        if (selectedFolder != null && folder != selectedFolder)
                                            continue;

                                        // Apply text search filter
                                        bool matchesSearch = string.IsNullOrEmpty(searchText) ||
                                                           module.Title.ToLower().Contains(searchText) ||
                                                           category.Title.ToLower().Contains(searchText) ||
                                                           folder.Title.ToLower().Contains(searchText);

                                        if (matchesSearch)
                                        {
                                            results.Add(new SearchResultItem
                                            {
                                                ModuleTitle = module.Title,
                                                CategoryTitle = category.Title,
                                                FolderTitle = folder.Title,
                                                IconName = folder.ImgMenu,
                                                FolderId = folder.Tag?.ToString()
                                            });
                                        }
                                    }
                                }
                            }
                        }
                    }
                }

                DisplayResults(results);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi tìm kiếm: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void DisplayResults(List<SearchResultItem> results)
        {
            dgvResults.Rows.Clear();

            for (int i = 0; i < results.Count; i++)
            {
                var result = results[i];
                var rowIndex = dgvResults.Rows.Add();
                var row = dgvResults.Rows[rowIndex];

                row.Cells["STT"].Value = (i + 1).ToString();
                row.Cells["MenuName"].Value = result.ModuleTitle;
                row.Cells["CategoryName"].Value = result.CategoryTitle;
                row.Cells["FolderName"].Value = result.FolderTitle;
                
                // Load icon giống như form Quản lý menu
                Bitmap menuIcon = LoadMenuIcon(result.IconName);
                row.Cells["IconImage"].Value = menuIcon;
                
                row.Cells["FolderId"].Value = result.FolderId;
            }

            // Update status
            this.Text = $"Tìm kiếm hồ sơ, mẫu biểu - Tìm thấy {results.Count} kết quả";
        }

        private Bitmap ResizeIcon(Bitmap originalIcon, int width, int height)
        {
            if (originalIcon == null) return null;
            
            Bitmap resizedIcon = new Bitmap(width, height);
            using (Graphics g = Graphics.FromImage(resizedIcon))
            {
                g.InterpolationMode = System.Drawing.Drawing2D.InterpolationMode.HighQualityBicubic;
                g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.HighQuality;
                g.PixelOffsetMode = System.Drawing.Drawing2D.PixelOffsetMode.HighQuality;
                g.CompositingQuality = System.Drawing.Drawing2D.CompositingQuality.HighQuality;
                g.DrawImage(originalIcon, 0, 0, width, height);
            }
            return resizedIcon;
        }

        private Bitmap LoadMenuIcon(string iconName)
        {
            Bitmap menuIcon = null;
            
            if (string.IsNullOrEmpty(iconName))
            {
                menuIcon = IconsMenu.blank; // Default icon
            }
            else
            {
                var propertyInfo = typeof(IconsMenu).GetProperty(iconName, BindingFlags.Static | BindingFlags.Public);
                if (propertyInfo != null)
                {
                    menuIcon = propertyInfo.GetValue(null, null) as Bitmap;

                    if (menuIcon == null)
                    {
                        menuIcon = IconsMenu.blank; // Fallback to default
                    }
                }
                else
                {
                    menuIcon = IconsMenu.blank; // Fallback to default
                }
            }
            
            return ResizeIcon(menuIcon, 24, 24);
        }

        private MenuModel GetSelectedModule()
        {
            if (cbbModule.SelectedItem is ComboBoxItem item)
                return item.Value as MenuModel;
            return null;
        }

        private MenuModel GetSelectedCategory()
        {
            if (cbbCategory.SelectedItem is ComboBoxItem item)
                return item.Value as MenuModel;
            return null;
        }

        private MenuModel GetSelectedFolder()
        {
            if (cbbFolder.SelectedItem is ComboBoxItem item)
                return item.Value as MenuModel;
            return null;
        }


    }

    // Helper classes
    public class ComboBoxItem
    {
        public string Text { get; set; }
        public object Value { get; set; }

        public override string ToString()
        {
            return Text;
        }
    }

    public class SearchResultItem
    {
        public string ModuleTitle { get; set; }
        public string CategoryTitle { get; set; }
        public string FolderTitle { get; set; }
        public string IconName { get; set; }
        public string FolderId { get; set; }
    }
}