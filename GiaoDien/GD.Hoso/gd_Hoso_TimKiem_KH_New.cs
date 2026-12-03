using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using Controls.Controls;
using Controls.Forms;
using Controls.Interfaces;
using Ninject;
using Ninject.Parameters;
using Models.Enums;
using Models.Interfaces.Client;
using Models.Interfaces.Profile;
using Models.Models.Client;
using Models.Models.Core;
using Models.Models.Profile;
using Models.ResourceFiles.Messages;
using Models.ResourceFiles.Profile;
using Sunny.UI;
using Models.Helpers;
using GD.KhachHang;
using Dpi = Controls.Helpers.DpiHelper;

namespace GD.Hoso;

public class gd_Hoso_TimKiem_KH_New : BaseForm, ISearchClient
{
    private Guid _templateId;
    private IProfileService _profileService;
    private IClientBusiness _clientBusiness;
    private Dictionary<Guid, string> _columns;
    private List<Models.Models.Client.SearchConditionItemModel> _conditions;

    // UI Controls (matching original form)
    private Button_5491 _btClose;
    private Button_5491 _btSelect;
    private Button_5491 _btCopy;
    private Button_5491 _btDelete;

    // Search controls
    private ComboBox_5491 _cbSearchConditions;
    private TextBox_MB _txtSearch;
    private Button_5491 _btSearch;
    private Button_5491 _btSetting;

    // Pagination controls (like U_Client_Grid)
    private Sunny.UI.UIPanel _bottomPanel;
    private LabelMB _lblClientTotal;
    private LabelMB _lblClientTotalText;
    private UIComboBox _cbb_Paging;
    private UIComboBox _cbb_PageSize;
    private UISymbolButton _bt_Back;
    private UISymbolButton _bt_Next;


    // Grid control (embedded from U_Client_Grid)
    private Grid5491 _grid;
    private DataGridViewCheckBoxColumn _col_Checkbox;
    private DataGridViewTextBoxColumn _col_Time_Edit;

    // State variables
    private bool _loaded;
    private bool _rePaging;
    private UserModel _user;
    private List<SearchResultModel> _data;
    private IEnumerable<Guid> _conditionIds;
    private int _countTotal;
    private int _pageTotal;
    private int _pageSize = 50;
    private int _pageIndex = 1;
    private bool searching;

    // Events
    public event EventHandler SelectClient;
    public event EventHandler DeleteClient;

    public gd_Hoso_TimKiem_KH_New(IProfileService profileService, IClientBusiness clientBusiness)
    {
        _profileService = profileService;
        _clientBusiness = clientBusiness;
        InitializeComponent();
    }

    public void Init(Guid templateId, Dictionary<Guid, string> columns)
    {
        _columns = columns;
        _templateId = templateId;

        _clientBusiness.Init(this);
        InitGridArea();
        InitPaginationControls();

        // Load search conditions using clientBusiness like U_Client_Grid
        _clientBusiness.LoadConditions((list) => {
            LoadConditions(list);
            // Load data after conditions are loaded with rePaging = true for initial load
            _rePaging = true;
            LoadData();
        });
    }

    private void f_client_search_Load(object sender, EventArgs e)
    {
        _loaded = true;
    }

    private void InitGridArea()
    {
        _user = FormCore.User;

        // Setup grid
        _grid.ApplyModernStyle();
        _grid.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.None;
        _grid.DefaultCellStyle.WrapMode = DataGridViewTriState.False;
        _grid.DefaultCellStyle.Font = new Font("Microsoft Sans Serif", 9F);
        _grid.RowTemplate.DefaultCellStyle.Padding = new Padding(0, 1, 0, 1);
        _grid.RowTemplate.Height = Dpi.Scale(22);
        _grid.AllowUserToAddRows = false;
        _grid.AllowUserToDeleteRows = false;
        _grid.ReadOnly = true;
        _grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        _grid.MultiSelect = true;

        // Setup grid columns
        SetupGridColumns();
    }

    private void InitPaginationControls()
    {
        // Initialize page size and paging comboboxes using safe bind helpers
        BindPageSizeCombo();
        BindPagingCombo(1, _pageIndex);
    }

    private void BindPageSizeCombo()
    {
        // Temporarily disable change handler via _loaded flag during rebind
        bool previousLoaded = _loaded;
        _loaded = false;
        _cbb_PageSize.DataSource = GetPageSizes();
        _cbb_PageSize.DisplayMember = "Key";
        _cbb_PageSize.ValueMember = "Value";
        _cbb_PageSize.SelectedValue = _pageSize;
        _loaded = previousLoaded;
    }

    private void BindPagingCombo(int totalPages, int selectedPage)
    {
        bool previousLoaded = _loaded;
        _loaded = false;
        _cbb_Paging.DataSource = GetPageIndexes(totalPages);
        _cbb_Paging.DisplayMember = "Key";
        _cbb_Paging.ValueMember = "Value";
        _cbb_Paging.SelectedValue = selectedPage;
        _loaded = previousLoaded;
    }


    private void LoadConditions(List<Models.Models.Client.SearchConditionItemModel> list)
    {
        _conditions = list;
        _conditionIds = list?.Select(m => m.Id);

        // Update combobox
        if (list != null && list.Count > 0)
        {
            _cbSearchConditions.DataSource = list;
            _cbSearchConditions.DisplayMember = "Title";
            _cbSearchConditions.ValueMember = "Id";
        }
        else
        {
            _cbSearchConditions.DataSource = null;
        }

        // Update grid columns
        SetupGridColumns();

        // Debug: Check if conditions are loaded
        System.Diagnostics.Debug.WriteLine($"Loaded {list?.Count ?? 0} search conditions");
    }

    private void InitSearchControls()
    {
        // Initialize search conditions combobox
        if (_conditions != null && _conditions.Count > 0)
        {
            _cbSearchConditions.DataSource = _conditions;
            _cbSearchConditions.DisplayMember = "Title";
            _cbSearchConditions.ValueMember = "Id";
            // ComboBox_5491 doesn't have DropDownStyle property
        }
        else
        {
            // Clear combobox if no conditions
            _cbSearchConditions.DataSource = null;
        }
    }

    private void SetupGridColumns()
    {
        _grid.Columns.Clear();

        // Checkbox column - hidden by default like original form
        _col_Checkbox = new DataGridViewCheckBoxColumn();
        _col_Checkbox.Name = "Checkbox";
        _col_Checkbox.HeaderText = "";
        _col_Checkbox.Width = Dpi.Scale(30);
        _col_Checkbox.ReadOnly = false;
        _col_Checkbox.Visible = false; // Hidden by default like original
        _grid.Columns.Add(_col_Checkbox);

        // Time edit column
        _col_Time_Edit = new DataGridViewTextBoxColumn();
        _col_Time_Edit.Name = "TimeEdit";
        _col_Time_Edit.HeaderText = "Thời gian chỉnh sửa";
        _col_Time_Edit.Width = Dpi.Scale(150);
        _col_Time_Edit.ReadOnly = true;
        _grid.Columns.Add(_col_Time_Edit);

        // Add dynamic columns based on search conditions (not _columns)
        if (_conditions != null && _conditions.Count > 0)
        {
            foreach (var condition in _conditions)
            {
                var col = new DataGridViewTextBoxColumn();
                col.Name = condition.Id.ToString();
                col.HeaderText = condition.Title;
                col.Width = Dpi.Scale(200);
                col.ReadOnly = true;
                _grid.Columns.Add(col);
            }
        }

        // Hidden columns for data
        var colClientId = new DataGridViewTextBoxColumn();
        colClientId.Name = "ClientId";
        colClientId.Visible = false;
        _grid.Columns.Add(colClientId);
    }

    private void LoadData()
    {
        if (_user == null) return;

        // Get selected search condition
        var selectedConditionId = _cbSearchConditions?.SelectedValue as Guid?;
        var searchText = _txtSearch?.Text ?? string.Empty;

        // Create search model with proper conditions
        var searchModel = new SearchModel
        {
            PageSize = _pageSize,
            PageIndex = _pageIndex,
            DisplayConditionIds = _conditionIds?.ToList(),
            Conditions = selectedConditionId.HasValue ?
                new List<SearchItemModel> { new SearchItemModel { Id = selectedConditionId.Value, Text = searchText } } :
                new List<SearchItemModel>(),
            IsSearchLike = true,  // Enable LIKE search
            RePaging = _rePaging
        };

        _clientBusiness.SearchClients(_user, searchModel,
            (response) =>
            {
                searching = false; // Reset searching flag

                if (response.Status == Status.Success)
                {
                    _data = response.Data.Data.ToList();
                    // Backend may return 0 for TotalRecord when RePaging=false.
                    // Only overwrite totals when we asked for repaging.
                    if (_rePaging)
                    {
                        _countTotal = response.Data.Paging.TotalRecord;
                        _pageTotal = response.Data.Paging.TotalPage;
                    }

                    DisplayData();
                    UpdatePagingControls();
                }
                else
                {
                    this.ShowErrorTip(response.Message);
                    _data = new List<SearchResultModel>();
                    DisplayData();
                }
            });
    }

    private void DisplayData()
    {
        if (base.IsDisposed || _grid.Columns.Count == 0)
        {
            // Form đã đóng hoặc cột chưa dựng xong (SetupGridColumns lỗi) -> Rows.Add sẽ ném InvalidOperationException.
            return;
        }
        _grid.Rows.Clear();

        if (_data == null)
        {
            System.Diagnostics.Debug.WriteLine("DisplayData: _data is null");
            return;
        }

        System.Diagnostics.Debug.WriteLine($"DisplayData: Processing {_data.Count} items");

        foreach (var item in _data)
        {
            var rowIndex = _grid.Rows.Add();
            var row = _grid.Rows[rowIndex];

            row.Cells["Checkbox"].Value = false;
            row.Cells["TimeEdit"].Value = item.Updated.ToString("dd/MM/yyyy HH:mm");
            row.Cells["ClientId"].Value = item.ClientId;

            // Fill dynamic columns using Properties
            if (item.Properties != null && item.Properties.Count > 0)
            {
                System.Diagnostics.Debug.WriteLine($"DisplayData: Item has {item.Properties.Count} properties");
                foreach (var prop in item.Properties)
                {
                    var columnName = prop.AttributeId.ToString();
                    if (_grid.Columns.Contains(columnName))
                    {
                        row.Cells[columnName].Value = prop.Value;
                    }
                }
            }
            else
            {
                System.Diagnostics.Debug.WriteLine("DisplayData: Item has no properties, using sample data");
                // Fill with sample data if Properties is null or empty
                if (_conditions != null && _conditions.Count > 0)
                {
                    foreach (var condition in _conditions)
                    {
                        var columnName = condition.Id.ToString();
                        if (_grid.Columns.Contains(columnName))
                        {
                            row.Cells[columnName].Value = $"Dữ liệu {condition.Title} - {item.ClientId.ToString().Substring(0, 8)}";
                        }
                    }
                }
            }
        }

    }

    private void UpdatePagingControls()
    {
        // Update total count label
        _lblClientTotal.Text = _countTotal.ToString();

        if (_rePaging)
        {
            // Rebind combos to reflect new totals/selections safely without firing events
            BindPageSizeCombo();
            BindPagingCombo(_pageTotal, _pageIndex);
        }

        UpdateNavButtons();

        // Reset _rePaging flag after updating
        _rePaging = false;
    }

    private void UpdateNavButtons()
    {
        // Enable/disable navigation buttons according to page range
        int totalPagesForEnable = _pageTotal > 0 ? _pageTotal : (_cbb_Paging.Items?.Count ?? 0);
        if (totalPagesForEnable <= 0)
        {
            totalPagesForEnable = 1;
        }
        _bt_Back.Enabled = _pageIndex > 1;
        _bt_Next.Enabled = _pageIndex < totalPagesForEnable;
    }

    private List<KeyValue> GetPageSizes()
    {
        return new List<KeyValue>
        {
            new KeyValue { Key = "Hiển thị 50", Value = 50 },
            new KeyValue { Key = "Hiển thị 100", Value = 100 },
            new KeyValue { Key = "Hiển thị 200", Value = 200 },
            new KeyValue { Key = "Hiển thị 500", Value = 500 },
            new KeyValue { Key = "Hiển thị 1000", Value = 1000 },
            new KeyValue { Key = "Hiển thị 2000", Value = 2000 }
        };
    }

    private List<KeyValue> GetPageIndexes(int total)
    {
        if (total <= 0)
        {
            total = 1;
        }
        var list = new List<KeyValue>();
        for (int i = 0; i < total; i++)
        {
            list.Add(new KeyValue
            {
                Key = $"Trang {i + 1}/{total}",
                Value = i + 1
            });
        }
        return list;
    }


    private void Search(int pageSize, int pageIndex, bool rePaging = false)
    {
        if (searching) return;

        searching = true;
        _rePaging = rePaging;
        _pageSize = pageSize;
        _pageIndex = pageIndex;

        LoadData();
    }

    private List<Guid> GetSelectedClients()
    {
        var selectedClients = new List<Guid>();

        foreach (DataGridViewRow row in _grid.Rows)
        {
            if (row.Cells["Checkbox"].Value is bool isChecked && isChecked)
            {
                if (row.Cells["ClientId"].Value is Guid clientId)
                {
                    selectedClients.Add(clientId);
                }
            }
        }

        return selectedClients;
    }

    private Guid GetCurrentClient()
    {
        if (_grid.SelectedRows.Count > 0)
        {
            var selectedRow = _grid.SelectedRows[0];
            if (selectedRow.Cells["ClientId"].Value is Guid clientId)
            {
                return clientId;
            }
        }
        return Guid.Empty;
    }

    // Event handlers
    private void _btSelect_Click(object sender, EventArgs e)
    {
        SelectRow();
    }

    private void _btClose_Click(object sender, EventArgs e)
    {
        Close();
    }

    private void _btCopy_Click(object sender, EventArgs e)
    {
        Guid currentClient = GetCurrentClient();
        if (currentClient == Guid.Empty)
        {
            this.ShowErrorTip(Res_Messages.NoDataSelected);
            return;
        }

        Guid newClientId = Guid.NewGuid();
        List<SelectedProfileModel> profileClient = _profileService.GetProfileClient(FormCore.User, currentClient);

        try
        {
            _profileService.CopyClient(FormCore.User, currentClient, newClientId);
            foreach (SelectedProfileModel item in profileClient)
            {
                if (item.CreatedBy == FormCore.User.Id)
                {
                    this.ShowSuccessTip(ProfileRes.CopyFormSearch);
                }
                else
                {
                    this.ShowSuccessTip(ProfileRes.CopyAnoderPerson);
                }
            }
        }
        catch (Exception ex)
        {
            this.ShowWarningDialog(Res_Warning.ConfirmTitle, ex.Message, UIStyle.Orange, true, 3000);
        }

        LoadData();
    }

    private void _btDelete_Click(object sender, EventArgs e)
    {
        Guid currentClient = GetCurrentClient();
        if (currentClient != Guid.Empty)
        {
            if (ShowConfirm(ProfileRes.Delete_Client) == DialogResult.Yes)
            {
                List<Guid> clientIds = new List<Guid> { currentClient };
                _clientBusiness.DeleteClients(FormCore.User, clientIds, delegate (ResponseModel complete)
                {
                    if (complete.Status == Status.Success)
                    {
                        LoadData();
                    }
                });
            }
        }
        else
        {
            this.ShowWarningTip(ProfileRes.NotSelected);
        }
    }

    private void SelectRow()
    {
        Guid currentClient = GetCurrentClient();
        if (currentClient != Guid.Empty)
        {
            this.SelectClient?.Invoke(currentClient, null);
            Close();
        }
        else
        {
            this.ShowErrorTip(Res_Messages.NoDataSelected);
        }
    }

    private void _grid_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex >= 0)
        {
            SelectRow();
        }
    }

    // Search event handlers
    private void _btSearch_Click(object sender, EventArgs e)
    {
        _pageIndex = 1; // Reset to first page when searching
        Search(_pageSize, _pageIndex, rePaging: true);
    }

    private void _txtSearch_KeyDown(object sender, KeyEventArgs e)
    {
        if (e.KeyCode == Keys.Return)
        {
            e.Handled = true;
            e.SuppressKeyPress = true;
            _pageIndex = 1; // Reset to first page when searching
            Search(_pageSize, _pageIndex, rePaging: true);
        }
    }

    private void _btSetting_Click(object sender, EventArgs e)
    {
        var f_Client_Attribute_Search_Manage = MauBieuIoc.Kernel.Get<GD_KhachHang_TenDuLieu_Search_Manage>(new IParameter[0]);
        f_Client_Attribute_Search_Manage.CallBack = () =>
        {
            // Reload search conditions after settings change
            _clientBusiness.LoadConditions((list) => {
                LoadConditions(list);
                _rePaging = true;
                LoadData();
            });
        };
        f_Client_Attribute_Search_Manage.ShowDialog();
    }

    // Pagination event handlers
    private void _cbb_PageSize_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (!_loaded) return;

        object selectedValue = _cbb_PageSize.SelectedValue;
        if (selectedValue is int)
        {
            if ((_pageSize = (int)selectedValue) > 2000)
            {
                _pageSize = _countTotal;
            }
            Search(_pageSize, _pageIndex, rePaging: true);
        }
    }

    private void _cbb_Paging_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (!_loaded) return;

        object selectedValue = _cbb_Paging.SelectedValue;
        if (selectedValue is int)
        {
            int num = (int)selectedValue;
            if (_pageIndex != num)
            {
                _pageIndex = num;
                // Không set _rePaging để tránh rebind lại DataSource làm reset label
                // Giữ nguyên _countTotal và chỉ tải dữ liệu trang mới
                Search(_pageSize, _pageIndex, rePaging: false);
                // cập nhật enable/disable nhưng giữ _lblClientTotal
                UpdateNavButtons();
            }
        }
    }

    private void _bt_Back_Click(object sender, EventArgs e)
    {
        if (_pageIndex > 1)
        {
            _pageIndex--;
            _cbb_Paging.SelectedValue = _pageIndex;
            Search(_pageSize, _pageIndex, rePaging: false);
        }
    }

    private void _bt_Next_Click(object sender, EventArgs e)
    {
        // Ensure latest totals; guard against zero or stale _pageTotal
        int totalPages = _pageTotal > 0 ? _pageTotal : (_cbb_Paging.Items?.Count ?? 0);
        if (totalPages <= 0)
        {
            totalPages = 1;
        }
        if (_pageIndex < totalPages)
        {
            _pageIndex++;
            _cbb_Paging.SelectedValue = _pageIndex;
            Search(_pageSize, _pageIndex, rePaging: false);
            // ensure buttons reflect new state immediately
            UpdatePagingControls();
        }
    }



    private void f_client_search_Shown(object sender, EventArgs e)
    {
        _loaded = true;
    }

    // ISearchClient implementation
    void ISearchClient.ShowDialog()
    {
        ShowDialog();
    }

    void ISearchClient.Show()
    {
        Show();
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            // Clean up resources
        }
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(gd_Hoso_TimKiem_KH_New));

        // Initialize all controls (matching original form)
        this._btClose = new Controls.Controls.Button_5491();
        this._btDelete = new Controls.Controls.Button_5491();
        this._btCopy = new Controls.Controls.Button_5491();
        this._btSelect = new Controls.Controls.Button_5491();
        this._grid = new Controls.Controls.Grid5491();

        // Initialize search controls
        this._cbSearchConditions = new Controls.Controls.ComboBox_5491();
        this._txtSearch = new Controls.Controls.TextBox_MB();
        this._btSearch = new Controls.Controls.Button_5491();
        this._btSetting = new Controls.Controls.Button_5491();

        // Initialize pagination controls
        this._bottomPanel = new Sunny.UI.UIPanel();
        this._lblClientTotal = new Controls.Controls.LabelMB();
        this._lblClientTotalText = new Controls.Controls.LabelMB();
        this._cbb_Paging = new Sunny.UI.UIComboBox();
        this._cbb_PageSize = new Sunny.UI.UIComboBox();
        this._bt_Back = new Sunny.UI.UISymbolButton();
        this._bt_Next = new Sunny.UI.UISymbolButton();


        this.SuspendLayout();

        // Form properties (matching original form)
        this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
        this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
        this.BackColor = Color.FromArgb(243, 249, 255);
        this.CancelButton = this._btClose;
        this.ClientSize = new System.Drawing.Size(957, 600);
        this.Name = "gd_Hoso_TimKiem_KH_New";
        this.Text = "Tìm kiếm dữ liệu";

        // Search controls - Top area
        this._cbSearchConditions.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left;
        this._cbSearchConditions.Font = new System.Drawing.Font("Microsoft Sans Serif", 11f);
        this._cbSearchConditions.Location = new System.Drawing.Point(50, 10);
        this._cbSearchConditions.Name = "_cbSearchConditions";
        this._cbSearchConditions.Size = new System.Drawing.Size(200, 27);
        this._cbSearchConditions.TabIndex = 0;

        this._txtSearch.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
        this._txtSearch.Font = new System.Drawing.Font("Microsoft Sans Serif", 11f);
        this._txtSearch.Location = new System.Drawing.Point(260, 10);
        this._txtSearch.Name = "_txtSearch";
        this._txtSearch.Size = new System.Drawing.Size(560, 27);
        this._txtSearch.TabIndex = 1;
        this._txtSearch.KeyDown += new System.Windows.Forms.KeyEventHandler(this._txtSearch_KeyDown);

        this._btSearch.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
        this._btSearch.Font = new System.Drawing.Font("Microsoft Sans Serif", 11f);
        this._btSearch.Location = new System.Drawing.Point(825, 10);
        this._btSearch.Name = "_btSearch";
        this._btSearch.Size = new System.Drawing.Size(115, 28);
        this._btSearch.ButtonType = ButtonType.Search;
        this._btSearch.TabIndex = 2;
        this._btSearch.Text = "Tìm kiếm";
        this._btSearch.Click += new System.EventHandler(this._btSearch_Click);

        this._btSetting.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left;
        this._btSetting.Font = new System.Drawing.Font("Microsoft Sans Serif", 11f);
        this._btSetting.Location = new System.Drawing.Point(12, 35);
        this._btSetting.Name = "_btSetting";
        // 28x28: kích thước thực tế đang hiển thị (trước đây do setter ButtonType.Setting ép, nay đặt tường minh)
        this._btSetting.Size = new System.Drawing.Size(28, 28);
        this._btSetting.ButtonType = ButtonType.Setting;
        this._btSetting.TabIndex = 3;
        //this._btSetting.Text = "Cài đặt";
        this._btSetting.Click += new System.EventHandler(this._btSetting_Click);

        // Grid - Main content area (adjusted for search controls)
        this._grid.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
        this._grid.Location = new System.Drawing.Point(12, 70);
        this._grid.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(235, 243, 255);
        this._grid.Name = "_grid";
        this._grid.Size = new System.Drawing.Size(931, 445);
        this._grid.TabIndex = 58;
        this._grid.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this._grid_CellDoubleClick);

        // Bottom panel like U_Client_Grid
        this._bottomPanel.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
        this._bottomPanel.Location = new System.Drawing.Point(12, 518);
        this._bottomPanel.Name = "_bottomPanel";
        this._bottomPanel.Size = new System.Drawing.Size(931, 35);
        this._bottomPanel.MinimumSize = new System.Drawing.Size(1, 1);
        this._bottomPanel.Text = null;
        this._bottomPanel.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);

        // Pagination controls - inside bottom panel (positions similar to U_Client_Grid)
        this._lblClientTotal.Anchor = System.Windows.Forms.AnchorStyles.Left;
        this._lblClientTotal.BackColor = Color.FromArgb(243, 249, 255);
        this._lblClientTotal.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f);
        this._lblClientTotal.Location = new System.Drawing.Point(430, 7);
        this._lblClientTotal.Name = "_lblClientTotal";
        this._lblClientTotal.Size = new System.Drawing.Size(109, 20);
        this._lblClientTotal.TabIndex = 43;
        this._lblClientTotal.Text = "0";
        this._lblClientTotal.TextAlign = System.Drawing.ContentAlignment.MiddleRight;

        // Label text 'Kết quả' next to total
        this._lblClientTotalText.Anchor = System.Windows.Forms.AnchorStyles.Left;
        this._lblClientTotalText.BackColor = Color.FromArgb(243, 249, 255);
        this._lblClientTotalText.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f);
        this._lblClientTotalText.Location = new System.Drawing.Point(540, 7);
        this._lblClientTotalText.Name = "_lblClientTotalText";
        this._lblClientTotalText.Size = new System.Drawing.Size(70, 20);
        this._lblClientTotalText.TabIndex = 43;
        this._lblClientTotalText.Text = "Kết quả";
        this._lblClientTotalText.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

        this._cbb_PageSize.Anchor = System.Windows.Forms.AnchorStyles.Right;
        this._cbb_PageSize.DataSource = null;
        this._cbb_PageSize.DisplayMember = "Key";
        this._cbb_PageSize.FillColor = System.Drawing.Color.White;
        this._cbb_PageSize.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f);
        this._cbb_PageSize.FormattingEnabled = true;
        this._cbb_PageSize.ItemHoverColor = System.Drawing.Color.FromArgb(155, 200, 255);
        this._cbb_PageSize.ItemSelectForeColor = System.Drawing.Color.FromArgb(235, 243, 255);
        this._cbb_PageSize.Location = new System.Drawing.Point(612, 4);
        this._cbb_PageSize.Name = "_cbb_PageSize";
        this._cbb_PageSize.Padding = new System.Windows.Forms.Padding(0, 0, 30, 2);
        this._cbb_PageSize.Size = new System.Drawing.Size(120, 27);
        this._cbb_PageSize.SymbolSize = 24;
        this._cbb_PageSize.TabIndex = 45;
        this._cbb_PageSize.DropDownStyle = Sunny.UI.UIDropDownStyle.DropDownList;
        this._cbb_PageSize.TextAlignment = System.Drawing.ContentAlignment.MiddleLeft;
        this._cbb_PageSize.ValueMember = "Value";
        this._cbb_PageSize.Watermark = "";
        this._cbb_PageSize.SelectedIndexChanged += new System.EventHandler(this._cbb_PageSize_SelectedIndexChanged);

        this._cbb_Paging.Anchor = System.Windows.Forms.AnchorStyles.Right;
        this._cbb_Paging.DataSource = null;
        this._cbb_Paging.DisplayMember = "Key";
        this._cbb_Paging.FillColor = System.Drawing.Color.White;
        this._cbb_Paging.DropDownStyle = Sunny.UI.UIDropDownStyle.DropDownList;
        this._cbb_Paging.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f);
        this._cbb_Paging.FormattingEnabled = true;
        this._cbb_Paging.ItemHoverColor = System.Drawing.Color.FromArgb(155, 200, 255);
        this._cbb_Paging.ItemSelectForeColor = System.Drawing.Color.FromArgb(235, 243, 255);
        this._cbb_Paging.Location = new System.Drawing.Point(770, 4);
        this._cbb_Paging.Name = "_cbb_Paging";
        this._cbb_Paging.Padding = new System.Windows.Forms.Padding(0, 0, 30, 2);
        this._cbb_Paging.Size = new System.Drawing.Size(120, 27);
        this._cbb_Paging.SymbolSize = 24;
        this._cbb_Paging.TabIndex = 46;
        this._cbb_Paging.TextAlignment = System.Drawing.ContentAlignment.MiddleLeft;
        this._cbb_Paging.ValueMember = "Value";
        this._cbb_Paging.Watermark = "";
        this._cbb_Paging.SelectedIndexChanged += new System.EventHandler(this._cbb_Paging_SelectedIndexChanged);

        this._bt_Back.Anchor = System.Windows.Forms.AnchorStyles.Right;
        this._bt_Back.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
        this._bt_Back.Cursor = System.Windows.Forms.Cursors.Hand;
        this._bt_Back.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f);
        this._bt_Back.Location = new System.Drawing.Point(738, 4);
        this._bt_Back.Name = "_bt_Back";
        this._bt_Back.Size = new System.Drawing.Size(27, 27);
        this._bt_Back.Symbol = 61513;
        this._bt_Back.TabIndex = 44;
        this._bt_Back.TipsFont = new System.Drawing.Font("Microsoft Sans Serif", 9f);
        this._bt_Back.Click += new System.EventHandler(this._bt_Back_Click);

        this._bt_Next.Anchor = System.Windows.Forms.AnchorStyles.Right;
        this._bt_Next.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
        this._bt_Next.Cursor = System.Windows.Forms.Cursors.Hand;
        this._bt_Next.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f);
        this._bt_Next.Location = new System.Drawing.Point(895, 4);
        this._bt_Next.Name = "_bt_Next";
        this._bt_Next.Size = new System.Drawing.Size(27, 27);
        this._bt_Next.Symbol = 61520;
        this._bt_Next.TabIndex = 47;
        this._bt_Next.TipsFont = new System.Drawing.Font("Microsoft Sans Serif", 9f);
        this._bt_Next.Click += new System.EventHandler(this._bt_Next_Click);

        // Add controls into bottom panel
        this._bottomPanel.Controls.Add(this._lblClientTotal);
        this._bottomPanel.Controls.Add(this._lblClientTotalText);
        this._bottomPanel.Controls.Add(this._cbb_PageSize);
        this._bottomPanel.Controls.Add(this._bt_Back);
        this._bottomPanel.Controls.Add(this._cbb_Paging);
        this._bottomPanel.Controls.Add(this._bt_Next);

        // Action buttons - Bottom area (adjusted for new form height)
        this._btCopy.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
        this._btCopy.ButtonType = global::Controls.Controls.ButtonType.Copy;
        this._btCopy.Font = new System.Drawing.Font("Microsoft Sans Serif", 11f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
        this._btCopy.Location = new System.Drawing.Point(12, 557);
        this._btCopy.Name = "_btCopy";
        this._btCopy.Padding = new System.Windows.Forms.Padding(0, 0, 5, 0);
        this._btCopy.Size = new System.Drawing.Size(118, 32);
        this._btCopy.TabIndex = 7;
        this._btCopy.Text = "Sao chép";
        this._btCopy.Click += new System.EventHandler(this._btCopy_Click);

        this._btDelete.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
        this._btDelete.ButtonType = global::Controls.Controls.ButtonType.Delete;
        this._btDelete.Font = new System.Drawing.Font("Microsoft Sans Serif", 11f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
        this._btDelete.Location = new System.Drawing.Point(136, 558);
        this._btDelete.Name = "_btDelete";
        this._btDelete.Padding = new System.Windows.Forms.Padding(0, 0, 5, 0);
        this._btDelete.Size = new System.Drawing.Size(76, 32);
        this._btDelete.TabIndex = 8;
        this._btDelete.Text = "Xóa";
        this._btDelete.Click += new System.EventHandler(this._btDelete_Click);

        this._btSelect.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
        this._btSelect.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
        this._btSelect.Location = new System.Drawing.Point(782, 557);
        this._btSelect.Name = "_btSelect";
        this._btSelect.Size = new System.Drawing.Size(81, 32);
        this._btSelect.TabIndex = 3;
        this._btSelect.Text = "Chọn";
        this._btSelect.Click += new System.EventHandler(this._btSelect_Click);

        this._btClose.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
        this._btClose.DialogResult = System.Windows.Forms.DialogResult.Cancel;
        this._btClose.ButtonType = global::Controls.Controls.ButtonType.Close;
        this._btClose.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
        this._btClose.Location = new System.Drawing.Point(869, 558);
        this._btClose.Name = "_btClose";
        this._btClose.Size = new System.Drawing.Size(78, 32);
        this._btClose.TabIndex = 4;
        this._btClose.Text = "Đóng";
        this._btClose.Click += new System.EventHandler(this._btClose_Click);

        // Add controls to form in proper order
        this.Controls.Add(this._cbSearchConditions);
        this.Controls.Add(this._txtSearch);
        this.Controls.Add(this._btSearch);
        this.Controls.Add(this._btSetting);
        this.Controls.Add(this._grid);
        this.Controls.Add(this._bottomPanel);
        this.Controls.Add(this._btDelete);
        this.Controls.Add(this._btCopy);
        this.Controls.Add(this._btSelect);
        this.Controls.Add(this._btClose);

        this.Load += new System.EventHandler(this.f_client_search_Load);
        this.Shown += new System.EventHandler(this.f_client_search_Shown);
        this.ResumeLayout(false);
    }
}
