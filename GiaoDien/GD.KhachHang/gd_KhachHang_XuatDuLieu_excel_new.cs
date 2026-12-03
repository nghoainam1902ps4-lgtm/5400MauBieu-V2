using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using Controls.Controls;
using Controls.Forms;
using Ninject;
using Ninject.Parameters;
using Models.Enums;
using Models.Interfaces.Client;
using Models.Models.Client;
using Models.Models.Core;
using Models.ResourceFiles.Client;
using Models.ResourceFiles.Messages;
using Sunny.UI;
using Models.Helpers;
using Dpi = Controls.Helpers.DpiHelper;

namespace GD.KhachHang;

public class gd_KhachHang_XuatDuLieu_excel_new : BaseForm
{
	private IClientExportBusiness _business;
	private IClientBusiness _clientBusiness;

	// Actions
	private Button_5491 _btClose;
	private Button_5491 _btExportExcel;
	private Button_5491 _btExportBk;
	private Button_5491 _exportAll;
	private ProgressBar progressBarLoad;

	// Grid and search (copied from GD_KhachHang_ThongTinKH_Search_New pattern)
    private Grid5491 _grid;
    private UIPanel _bottomPanel;
	private UIComboBox _cbb_PageSize;
	private UIComboBox _cbb_Paging;
	private Btn_Switch _cbx_SelectAll;
	private LabelMB _lblClientTotal;
	private LabelMB clientTotal;
	private UISymbolButton _bt_Back;
	private UISymbolButton _bt_Next;
	private UIComboBox _cbSearchConditions;
	private UITextBox _txtSearch;
	private UISymbolButton _btSearch;
	private UISymbolButton _btSetting;
	private DataGridViewCheckBoxColumn _col_Checkbox;
	private DataGridViewTextBoxColumn _col_Time_Edit;

	// State (like search form)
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

	public gd_KhachHang_XuatDuLieu_excel_new(IClientExportBusiness business, IClientBusiness clientBusiness)
	{
		_business = business;
		_clientBusiness = clientBusiness;
		InitializeComponent();
	}

	private void form_Load(object sender, EventArgs e)
	{
		_business.Init(this, FormCore.User);
		_clientBusiness.Init(this);
		InitGridArea();
	}

	// ===== Grid logic (mirrors GD_KhachHang_ThongTinKH_Search_New) =====
	private void InitGridArea()
	{
		_user = FormCore.User;
		_cbb_PageSize.DisplayMember = "Key";
		_cbb_PageSize.ValueMember = "Value";
		_cbb_PageSize.DropDownStyle = UIDropDownStyle.DropDownList;
		_cbb_PageSize.DataSource = new List<KeyValue>
		{
			new KeyValue{ Key = "Hiển thị 50", Value = 50 },
			new KeyValue{ Key = "Hiển thị 100", Value = 100 },
			new KeyValue{ Key = "Hiển thị 200", Value = 200 },
			new KeyValue{ Key = "Hiển thị 500", Value = 500 },
			new KeyValue{ Key = "Hiển thị 1000", Value = 1000 },
		};
		_cbb_PageSize.SelectedValue = _pageSize;
		_clientBusiness.LoadConditions(LoadConditions);
		_grid.ApplyModernStyle();
		_grid.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.None;
		_grid.DefaultCellStyle.WrapMode = DataGridViewTriState.False;
		_grid.DefaultCellStyle.Font = new Font("Microsoft Sans Serif", 9F);
		_grid.RowTemplate.DefaultCellStyle.Padding = new Padding(0,1,0,1);
		_grid.RowTemplate.Height = Dpi.Scale(22);
        _grid.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
    }

	private void LoadConditions(List<SearchConditionItemModel> list)
	{
		_grid.ClearRows();
		_grid.Columns.Clear();
		// core columns
		_col_Checkbox = new DataGridViewCheckBoxColumn
		{
			HeaderText = "Chọn",
			Width = 54,
			ValueType = typeof(bool),
			ThreeState = false,
			ReadOnly = false
		};
		_col_Checkbox.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
		_col_Checkbox.DefaultCellStyle.NullValue = false;
		_grid.Columns.Add(_col_Checkbox);
		_col_Time_Edit = new DataGridViewTextBoxColumn { HeaderText = "Ngày chỉnh sửa", ReadOnly = true, Width = 186 };
		_grid.Columns.Add(_col_Time_Edit);

		_cbSearchConditions.DisplayMember = "Title";
		_cbSearchConditions.ValueMember = "Id";
		_cbSearchConditions.DropDownStyle = UIDropDownStyle.DropDownList;
		_cbSearchConditions.Font = new Font("Microsoft Sans Serif", 11.25F);
		_cbSearchConditions.DataSource = list;
		_conditionIds = list.Select(m => m.Id);
		foreach (var item in list)
		{
			var c = new DataGridViewTextBoxColumn
			{
				Width = 200,
				ReadOnly = true,
				HeaderText = item.Title,
				Name = item.Id.ToString()
			};
			_grid.Columns.Add(c);
		}
		_countTotal = _clientBusiness.GetCountCustomer(_user);
		Search(_pageSize, _pageIndex, true);
	}

	private void Search(int pageSize, int pageIndex, bool rePaging)
	{
		try
		{
			if (searching) return;
			searching = true;
			_grid.ClearRows();
			_rePaging = rePaging;
			var model = new SearchModel
			{
				DisplayConditionIds = _conditionIds?.ToList(),
				PageIndex = pageIndex,
				PageSize = pageSize,
				RePaging = rePaging,
				IsSearchLike = true
			};
			Guid id = Guid.Empty;
			if (_cbSearchConditions.Items.Count > 0)
			{
				if (_cbSearchConditions.SelectedValue == null) _cbSearchConditions.SelectedIndex = 0;
				Guid.TryParse(_cbSearchConditions.SelectedValue.ToString(), out id);
			}
			model.Conditions = new List<SearchItemModel> { new SearchItemModel { Id = id, Text = _txtSearch.Text ?? string.Empty } };
			_clientBusiness.SearchClients(_user, model, SearchCompleted);
			_txtSearch.Focus();
			searching = false;
		}
		catch (Exception ex)
		{
			MessageBox.Show(ex.Message, "Lỗi");
		}
	}

	private void SearchCompleted(ResponseModel<DataPaging<SearchResultModel>> response)
	{
		if (!response.IsSuccess)
		{
			MessageBox.Show(response.Message, "Lỗi");
			return;
		}
		var data = response.Data;
    if (data.Data != null)
		{
			_data = data.Data.ToList();
			_grid.RowCount = _data.Count;
			_grid.Columns[_col_Time_Edit.Index].Visible = _data.Count > 0;
			_grid.Columns[_col_Checkbox.Index].Visible = _data.Count > 0;
			if (_rePaging)
			{
				_pageTotal = data.Paging.TotalPage;
				_countTotal = data.Paging.TotalRecord;
				_lblClientTotal.Text = data.Paging.TotalRecord.ToString();
				_cbb_Paging.DataSource = Enumerable.Range(1, Math.Max(1, _pageTotal)).Select(i => new KeyValue { Key = $"Trang {i}/{_pageTotal}", Value = i }).ToList();
				_cbb_Paging.DisplayMember = "Key";
				_cbb_Paging.ValueMember = "Value";
				_cbb_Paging.DropDownStyle = UIDropDownStyle.DropDownList;
				_cbb_Paging.SelectedValue = _pageIndex;
			}
        UpdateNavButtons();
		}
		_loaded = true;
	}

private void UpdateNavButtons()
{
    int totalPages = _pageTotal > 0 ? _pageTotal : (_cbb_Paging.Items?.Count ?? 0);
    if (totalPages <= 0) totalPages = 1;
    _bt_Back.Enabled = _pageIndex > 1;
    _bt_Next.Enabled = _pageIndex < totalPages;
}

	private SearchResultModel GetSelectedClient()
	{
		if (_grid.SelectedCells.Count > 0)
			return _grid.Rows[_grid.SelectedCells[0].RowIndex].Tag as SearchResultModel;
		return null;
	}

	private List<Guid> GetSelectedClients()
	{
		_grid.EndEdit();
		return _data?.Where(m => m.Selected).Select(m => m.ClientId).ToList() ?? new List<Guid>();
	}

	private void _cbx_SelectAll_CheckedChanged(object sender, EventArgs e)
	{
		if (_data == null) return;
		_data.ForEach(m => m.Selected = _cbx_SelectAll.Checked);
		_grid.Invalidate();
	}

	private void _bt_Back_Click(object sender, EventArgs e)
	{
		if (_pageIndex > 1)
		{
			_pageIndex--;
			_cbb_Paging.SelectedValue = _pageIndex;
			Search(_pageSize, _pageIndex, false);
        UpdateNavButtons();
		}
	}

	private void _bt_Next_Click(object sender, EventArgs e)
	{
    int totalPages = _pageTotal > 0 ? _pageTotal : (_cbb_Paging.Items?.Count ?? 0);
    if (totalPages <= 0) totalPages = 1;
    if (_pageIndex < totalPages)
		{
			_pageIndex++;
			_cbb_Paging.SelectedValue = _pageIndex;
			Search(_pageSize, _pageIndex, false);
        UpdateNavButtons();
		}
	}

	private void _cbb_PageSize_SelectedIndexChanged(object sender, EventArgs e)
	{
		if (!_loaded) return;
		if (_cbb_PageSize.SelectedValue is int size)
		{
			_pageSize = size;
			Search(_pageSize, _pageIndex, true);
		}
	}

	private void _cbb_Paging_SelectedIndexChanged(object sender, EventArgs e)
	{
		if (!_loaded) return;
		if (_cbb_Paging.SelectedValue is int page && page != _pageIndex)
		{
			_pageIndex = page;
			Search(_pageSize, _pageIndex, false);
        UpdateNavButtons();
		}
	}

	private void _grid_CellValueNeeded(object sender, DataGridViewCellValueEventArgs e)
	{
		if (_data == null || _data.Count == 0) { _grid.Rows.Clear(); return; }
		if (e.RowIndex >= _data.Count) return;
		var row = _data[e.RowIndex];
		if (e.ColumnIndex == _col_Checkbox.Index)
		{
			e.Value = row.Selected;
			_grid.Rows[e.RowIndex].Tag = row;
			return;
		}
		if (e.ColumnIndex == _col_Time_Edit.Index)
		{
			if (_col_Checkbox.Visible == false) _grid.Rows[e.RowIndex].Tag = row;
			e.Value = row.Updated;
			return;
		}
		string colName = _grid.Columns[e.ColumnIndex].Name.ToLower();
		var prop = row.Properties.FirstOrDefault(q => q.AttributeId.ToString().ToLower() == colName);
		if (prop != null) e.Value = prop.Value;
	}

	private void _grid_CellContentClick(object sender, DataGridViewCellEventArgs e)
	{
		if (e.RowIndex < 0) return;
		if (e.ColumnIndex == _col_Checkbox.Index && _grid.Rows[e.RowIndex].Tag is SearchResultModel model)
		{
			model.Selected = !model.Selected;
			_grid.Rows[e.RowIndex].Cells[_col_Checkbox.Index].Value = model.Selected;
		}
	}

	// ===== Export logic =====
	private void _btExportExcel_Click(object sender, EventArgs e)
	{
		var selectedClients = GetSelectedClients();
		if (selectedClients.Count == 0) { this.ShowErrorTip(Res_Messages.NoDataSelected); return; }
		var chooser = MauBieuIoc.Kernel.Get<gd_KhachHang_ChonCotDuLieu_export_excel>(new IParameter[0]).Init(selectedClients);
		chooser.ReportProcess = (finish, count) => Invoke((MethodInvoker)(() => progressBarLoad.Value = finish * 100 / count));
		chooser.ShowDialog();
	}

	private void _btExportBk_Click(object sender, EventArgs e)
	{
		exportClient(GetSelectedClients());
	}

	private void _exportAll_Click(object sender, EventArgs e)
	{
		_clientBusiness.GetAllClientId(FormCore.User, (finish, count) => Invoke((MethodInvoker)(() => progressBarLoad.Value = finish * 100 / count)), resp =>
		{
			if (resp.Any()) exportClient(resp.ToList()); else this.ShowErrorTip(ClientRes.NoClient);
		});
	}

	private void exportClient(List<Guid> clientIds)
	{
		if (clientIds == null || clientIds.Count == 0) return;
		_business.Export(clientIds, (finish, count) => Invoke((MethodInvoker)(() => progressBarLoad.Value = finish * 100 / count)), response =>
		{
			if (!response.IsSuccess) this.ShowWarningTip(response.Message); else Process.Start(Path.GetDirectoryName(response.Data));
		});
	}

	private void _btSetting_Click(object sender, EventArgs e)
	{
		var manage = MauBieuIoc.Kernel.Get<GD_KhachHang_TenDuLieu_Search_Manage>(new IParameter[0]);
        manage.CallBack = () => { _clientBusiness.LoadConditions(LoadConditions); };
		manage.ShowDialog();
	}

	private void _btSearch_Click(object sender, EventArgs e) => Search(_pageSize, _pageIndex, true);
	private void _txtSearch_KeyDown(object sender, KeyEventArgs e) { if (e.KeyCode == Keys.Return) { e.Handled = true; e.SuppressKeyPress = true; Search(_pageSize, _pageIndex, true); } }

	protected override void Dispose(bool disposing) { base.Dispose(disposing); }

	private void InitializeComponent()
	{
		SuspendLayout();
		_btClose = new Button_5491();
		_btExportExcel = new Button_5491();
		_btExportBk = new Button_5491();
		_exportAll = new Button_5491();
		progressBarLoad = new ProgressBar();
        _grid = new Grid5491();
        _bottomPanel = new UIPanel();
		_cbb_PageSize = new UIComboBox();
		_cbb_Paging = new UIComboBox();
		_cbx_SelectAll = new Btn_Switch();
		_lblClientTotal = new LabelMB();
		clientTotal = new LabelMB();
		_bt_Back = new UISymbolButton();
		_bt_Next = new UISymbolButton();
		_cbSearchConditions = new UIComboBox();
		_txtSearch = new UITextBox();
		_btSearch = new UISymbolButton();
		_btSetting = new UISymbolButton();

		// buttons
		_btClose.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
		_btClose.ButtonType = ButtonType.Close;
		_btClose.Text = "Đóng";
		_btClose.Location = new Point(855, 515);
		_btClose.Size = new Size(88, 32);
		_btClose.Click += new System.EventHandler(this._btClose_Click);
		_btExportExcel.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
		_btExportExcel.ButtonType = ButtonType.Download;
		_btExportExcel.Text = "Xuất excel";
		_btExportExcel.Location = new Point(10,515);
		_btExportExcel.Size = new Size(116,32);
		_btExportExcel.Click += _btExportExcel_Click;
		_btExportBk.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
		_btExportBk.ButtonType = ButtonType.Download;
		_btExportBk.Text = "Xuất file bk";
		_btExportBk.Location = new Point(133,515);
		_btExportBk.Size = new Size(129,32);
		_btExportBk.Click += _btExportBk_Click;
		_exportAll.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
		_exportAll.ButtonType = ButtonType.Download;
		_exportAll.Text = "Xuất tất cả KH ra file bk";
		_exportAll.Location = new Point(268,515);
		_exportAll.Size = new Size(214,32);
		_exportAll.Click += _exportAll_Click;
		progressBarLoad.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
		progressBarLoad.Location = new Point(11,599);
		progressBarLoad.Size = new Size(931,10);
		progressBarLoad.Visible = false;

		// grid
		_grid.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
		_grid.AllowUserToAddRows = false;
		_grid.AllowUserToDeleteRows = false;
		_grid.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.None;
		_grid.BackgroundColor = Color.White;
		_grid.ColumnHeadersHeight = 28;
		_grid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
        _grid.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(235, 243, 255);
        _grid.Location = new Point(11,70);
		_grid.Name = "_grid";
		_grid.RowHeadersVisible = false;
		_grid.RowTemplate.Height = 22;
		_grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
		_grid.Size = new Size(931,395);
		_grid.VirtualMode = true;
		_grid.CellContentClick += _grid_CellContentClick;
		_grid.CellValueNeeded += _grid_CellValueNeeded;

		// top search
		_btSetting.Location = new Point(11,10);
		_btSetting.Size = new Size(28,28);
		_btSetting.Symbol = 559576;
		_btSetting.Click += _btSetting_Click;
		_cbSearchConditions.Location = new Point(45,10);
		_cbSearchConditions.Size = new Size(208,27);
		_cbSearchConditions.DisplayMember = "Title";
		_cbSearchConditions.ValueMember = "Id";
		_cbSearchConditions.Font = new Font("Microsoft Sans Serif", 11.25F);
		_cbSearchConditions.DropDownStyle = UIDropDownStyle.DropDownList;
		_txtSearch.Location = new Point(259,10);
		_txtSearch.Size = new Size(578,27);
		_txtSearch.KeyDown += _txtSearch_KeyDown;
		_btSearch.Location = new Point(843,10);
		_btSearch.Size = new Size(99,28);
		_btSearch.Text = "Tìm kiếm";
		_btSearch.Click += _btSearch_Click;

        // bottom panel like gd_Hoso_TimKiem_KH_New
        _bottomPanel.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        _bottomPanel.Location = new Point(11, 470);
        _bottomPanel.Size = new Size(931, 32);
        _bottomPanel.MinimumSize = new Size(1,1);
        _bottomPanel.Text = null;

        // footer & paging (inside panel)
        _cbx_SelectAll.Anchor = AnchorStyles.Left;
        _cbx_SelectAll.Location = new Point(8, 4);
		_cbx_SelectAll.MinimumSize = new Size(1,1);
        _cbx_SelectAll.Size = new Size(155,15);
		_cbx_SelectAll.Font = new Font("Microsoft Sans Serif", 12.25F);
		_cbx_SelectAll.Label = "Chọn tất cả";
		_cbx_SelectAll.CheckedChanged += _cbx_SelectAll_CheckedChanged;
        _lblClientTotal.Anchor = AnchorStyles.Left;
        _lblClientTotal.Location = new Point(430,6);
		_lblClientTotal.Size = new Size(109,20);
		_lblClientTotal.Text = "0";
        _lblClientTotal.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
        clientTotal.Anchor = AnchorStyles.Left;
        clientTotal.Location = new Point(540,6);
		clientTotal.Size = new Size(70,20);
		clientTotal.Text = "Kết quả";
        _cbb_PageSize.Anchor = AnchorStyles.Right;
        _cbb_PageSize.Location = new Point(612,5);
		_cbb_PageSize.Size = new Size(116,23);
		_cbb_PageSize.Font = new Font("Microsoft Sans Serif", 9.75F);
		_cbb_PageSize.SelectedIndexChanged += _cbb_PageSize_SelectedIndexChanged;
        _bt_Back.Anchor = AnchorStyles.Right;
        _bt_Back.Location = new Point(738,5);
		_bt_Back.Size = new Size(27,23);
		_bt_Back.Symbol = 61513;
		_bt_Back.Click += _bt_Back_Click;
        _cbb_Paging.Anchor = AnchorStyles.Right;
        _cbb_Paging.Location = new Point(770,5);
		_cbb_Paging.Size = new Size(116,23);
		_cbb_Paging.Font = new Font("Microsoft Sans Serif", 9.75F);
		_cbb_Paging.SelectedIndexChanged += _cbb_Paging_SelectedIndexChanged;
        _bt_Next.Anchor = AnchorStyles.Right;
        _bt_Next.Location = new Point(895,5);
		_bt_Next.Size = new Size(27,23);
		_bt_Next.Symbol = 61520;
		_bt_Next.Click += _bt_Next_Click;

        // add controls to bottom panel
        _bottomPanel.Controls.Add(_cbx_SelectAll);
        _bottomPanel.Controls.Add(_lblClientTotal);
        _bottomPanel.Controls.Add(clientTotal);
        _bottomPanel.Controls.Add(_cbb_PageSize);
        _bottomPanel.Controls.Add(_bt_Back);
        _bottomPanel.Controls.Add(_cbb_Paging);
        _bottomPanel.Controls.Add(_bt_Next);

		// form
		BackColor = Color.FromArgb(243, 249, 255);
		ClientSize = new Size(954,557);
		Controls.Add(_btSetting);
		Controls.Add(_btSearch);
		Controls.Add(_txtSearch);
		Controls.Add(_cbSearchConditions);
		Controls.Add(_grid);
        Controls.Add(_bottomPanel);
		Controls.Add(progressBarLoad);
		Controls.Add(_exportAll);
		Controls.Add(_btExportBk);
		Controls.Add(_btClose);
		Controls.Add(_btExportExcel);
		Name = "gd_KhachHang_XuatDuLieu_excel_new";
		Text = "Xuất file dữ liệu khách hàng";
		Load += form_Load;
		AutoScaleMode = AutoScaleMode.Dpi;
		AutoScaleDimensions = new SizeF(96F, 96F);
		ResumeLayout(false);
	}

	private void _btClose_Click(object sender, EventArgs e)
	{
		Close();
	}
}


