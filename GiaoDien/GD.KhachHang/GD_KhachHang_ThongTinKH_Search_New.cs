using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using Controls.Controls;
using Controls.Forms;
using Ninject;
using Ninject.Parameters;
using Models.Helpers;
using Models.Interfaces.Client;
using Models.Models.Client;
using Models.Models.Core;
using Models.ResourceFiles.Client;
using Models.ResourceFiles.Messages;
using Sunny.UI;
using Dpi = Controls.Helpers.DpiHelper;

namespace GD.KhachHang;

public class GD_KhachHang_ThongTinKH_Search_New : BaseForm
{
	private IClientBusiness _clientBusiness;

	private IContainer components;

	private UISymbolButton _btClose;
	private UISymbolButton btnSelect;
	private Button_5491 btnScanDoubleClient;
	private Button_5491 _btDelete;
	private UISymbolButton _btViewDetails;

	// Embedded controls (ported from U_Client_Grid)
	private UIPanel panelPaging;
	private UIComboBox _cbb_PageSize;
	private LabelMB clientTotal;
	private UIComboBox _cbb_Paging;
	private Btn_Switch _cbx_SelectAll;
	private LabelMB _lblClientTotal;
	private UISymbolButton _bt_Back;
	private UISymbolButton _bt_Next;
	private Grid5491 _grid;
	private UISymbolButton _btSetting;
	private UISymbolButton _btSearch;
	private UITextBox _txtSearch;
	private UIComboBox _cbSearchConditions;
	private DataGridViewCheckBoxColumn _col_Checkbox;
	private DataGridViewTextBoxColumn _col_Time_Edit;
	private DataGridViewTextBoxColumn colCount;

	// State copied from U_Client_Grid
	private bool _loaded;
	private bool _rePaging;
	private UserModel _user;
	private List<SearchResultModel> _data;
	private IEnumerable<Guid> _conditionIds;
	private List<SearchConditionItemModel> _conditions;
	private SearchModel searchItem;
	private int _countTotal;
	private int _pageTotal;
	private int _pageSize = 50;
	private int _pageIndex = 1;
	private bool searching;

	public bool IsSearch { get; set; }

	public Action<SearchResultModel> SelectClient { get; set; }

	public GD_KhachHang_ThongTinKH_Search_New(IClientBusiness clientBusiness)
	{
		InitializeComponent();
		_clientBusiness = clientBusiness;
	}

	private void F_Client_Client_Search_Load(object sender, EventArgs e)
	{
		_clientBusiness.Init(this);
		InitGridArea();
		if (IsSearch)
		{
			btnSelect.Visible = true;
		}
	}

	private void _btViewDetails_Click(object sender, EventArgs e)
	{
		ViewClient(null);
	}

	private void _btDelete_Click(object sender, EventArgs e)
	{
		List<Guid> selectedClients = GetSelectedClients();
		if (selectedClients != null && selectedClients.Count > 0)
		{
			if (!this.ShowAskDialog(Res_Warning.ConfirmTitle, string.Format(Res_Warning.DeleteMessageItems, selectedClients.Count), UIStyle.Orange, false))
			{
				return;
			}
			_clientBusiness.DeleteClients(FormCore.User, selectedClients, delegate (ResponseModel rep)
			{
				if (rep.IsSuccess)
				{
					Reload(true);
				}
				else
				{
					this.ShowWarningTip(rep.Message);
				}
			});
		}
		else
		{
			this.ShowErrorTip(ClientRes.NotFoundClient);
		}
	}

	private void _btClose_Click(object sender, EventArgs e)
	{
		Close();
	}

	private void ViewClient(SearchResultModel client)
	{
		SearchResultModel selectedClient = GetSelectedClient();
		if (selectedClient != null)
		{
			client = selectedClient;
			if (IsSearch)
			{
				btnSelect_Click(null, null);
				return;
			}
			GD_KhachHang_CapNhatDuLieu_List detail = MauBieuIoc.Kernel.Get<GD_KhachHang_CapNhatDuLieu_List>(new IParameter[0]);
			detail.LoadData(client.ClientId);
			detail.ShowDialog();
		}
		else if (client == null || client.ClientId == Guid.Empty)
		{
			this.ShowErrorTip(ClientRes.NotFoundClient);
		}
	}

	private void btnSelect_Click(object sender, EventArgs e)
	{
		SearchResultModel selectedClient = GetSelectedClient();
		if (selectedClient != null)
		{
			SelectClient?.Invoke(selectedClient);
			Close();
		}
		else
		{
			this.ShowWarningTip(ClientRes.NotFoundClient);
		}
	}

	private void btnScanDoubleClient_Click(object sender, EventArgs e)
	{
		MauBieuIoc.Kernel.Get<GD_KhachHang_ClearDouble>(new IParameter[0]).ShowDialog();
	}

	// ===== Embedded grid logic =====
	private void InitGridArea()
	{
		_user = FormCore.User;
		_cbb_PageSize.DataSource = GetPageSizes();
		_clientBusiness.LoadConditions(LoadConditions);
		_grid.ApplyModernStyle();
		// enforce fixed row height similar to old grid
		_grid.AutoSizeRowsMode = System.Windows.Forms.DataGridViewAutoSizeRowsMode.None;
		_grid.DefaultCellStyle.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
		_grid.DefaultCellStyle.Padding = new System.Windows.Forms.Padding(0, 1, 0, 1);
		_grid.DefaultCellStyle.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
		_grid.RowTemplate.DefaultCellStyle.Padding = new System.Windows.Forms.Padding(0, 1, 0, 1);
		_grid.RowTemplate.Height = Dpi.Scale(22);
        _grid.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
    }

	public void Reload(bool rePaging)
	{
		Search(_pageSize, _pageIndex, rePaging);
	}

	private SearchResultModel GetSelectedClient()
	{
		if (_grid.SelectedCells.Count > 0)
		{
			return _grid.Rows[_grid.SelectedCells[0].RowIndex].Tag as SearchResultModel;
		}
		return null;
	}

	private List<Guid> GetSelectedClients()
	{
		_grid.EndEdit();
		List<Guid> result = new List<Guid>();
		if (_data != null)
		{
			result = _data.Where(m => m.Selected).Select(m => m.ClientId).ToList();
		}
		return result;
	}

	private void _cbx_SelectAll_CheckedChanged(object sender, EventArgs e)
	{
		if (_data != null)
		{
			_data.ForEach(m => m.Selected = _cbx_SelectAll.Checked);
			_grid.Invalidate();
		}
	}

	private void _bt_Back_Click(object sender, EventArgs e)
	{
		if (_pageIndex > 1)
		{
			_pageIndex--;
			_cbb_Paging.SelectedValue = _pageIndex;
			Search(_pageSize, _pageIndex, false);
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
		if (!_loaded)
		{
			return;
		}
		object selectedValue = _cbb_PageSize.SelectedValue;
		if (selectedValue is int)
		{
			_pageSize = (int)selectedValue;
			if (_pageSize > 2000)
			{
				_pageSize = _countTotal;
			}
			Search(_pageSize, _pageIndex, true);
		}
	}

	private void _cbb_Paging_SelectedIndexChanged(object sender, EventArgs e)
	{
		if (!_loaded)
		{
			return;
		}
		if (_cbb_Paging.SelectedValue is int num && _pageIndex != num)
		{
			_pageIndex = num;
			Search(_pageSize, _pageIndex, false);
			UpdateNavButtons();
		}
	}

	private void _grid_CellContentClick(object sender, DataGridViewCellEventArgs e)
	{
		if (e.ColumnIndex == _col_Checkbox.Index && _grid.Rows[e.RowIndex].Tag is SearchResultModel model)
		{
			model.Selected = !model.Selected;
		}
	}

	private void _grid_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
	{
		if (e.ColumnIndex >= 0 && e.RowIndex >= 0 && _loaded)
		{
			_loaded = false;
			var obj = _grid.Rows[e.RowIndex].Tag as SearchResultModel;
			ViewClient(obj);
			_loaded = true;
		}
	}

	private void _grid_CellValueNeeded(object sender, DataGridViewCellValueEventArgs e)
	{
		if (_data == null || _data.Count == 0)
		{
			_grid.Rows.Clear();
			return;
		}
		if (e.RowIndex >= _data.Count) return;
		SearchResultModel row = _data[e.RowIndex];
		if (e.ColumnIndex == _col_Checkbox.Index && _col_Checkbox.Visible)
		{
			e.Value = row.Selected;
			_grid.Rows[e.RowIndex].Tag = row;
			return;
		}
		if (e.ColumnIndex == _col_Time_Edit.Index)
		{
			if (!_col_Checkbox.Visible)
			{
				_grid.Rows[e.RowIndex].Tag = row;
			}
			e.Value = row.Updated;
			return;
		}
		if (e.ColumnIndex == colCount.Index && colCount.Visible)
		{
			e.Value = row.Count;
			return;
		}
		string colName = _grid.Columns[e.ColumnIndex].Name.ToLower();
		var prop = row.Properties.FirstOrDefault(q => q.AttributeId.ToString().ToLower() == colName);
		if (prop != null)
		{
			e.Value = prop.Value;
		}
	}

	private void _btSearch_Click(object sender, EventArgs e)
	{
		Search(_pageSize, _pageIndex, true);
	}

	private void _txtSearch_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Return)
		{
			e.Handled = true;
			e.SuppressKeyPress = true;
			Search(_pageSize, _pageIndex, true);
		}
	}

	private void _btSetting_Click(object sender, EventArgs e)
	{
		var manage = MauBieuIoc.Kernel.Get<GD_KhachHang_TenDuLieu_Search_Manage>(new IParameter[0]);
		manage.CallBack = () => { _clientBusiness.LoadConditions(LoadConditions); };
		manage.ShowDialog();
	}

	private void Search(int pageSize, int pageIndex, bool rePaging)
	{
		try
		{
			if (searching) return;
			searching = true;
			_grid.ClearRows();
			_rePaging = rePaging;
			searchItem = new SearchModel
			{
				DisplayConditionIds = _conditionIds?.ToList(),
				PageIndex = pageIndex,
				PageSize = pageSize,
				RePaging = rePaging
			};
			string text = _txtSearch.Text ?? string.Empty;
			Guid id = Guid.Empty;
			if (_cbSearchConditions.Items.Count > 0)
			{
				if (_cbSearchConditions.SelectedValue == null && _cbSearchConditions.Items.Count > 0)
				{
					_cbSearchConditions.SelectedIndex = 0;
				}
				if (_cbSearchConditions.SelectedValue != null)
				{
					Guid.TryParse(_cbSearchConditions.SelectedValue.ToString(), out id);
				}
			}
			searchItem.Conditions = new List<SearchItemModel> { new SearchItemModel { Id = id, Text = text } };
			searchItem.IsSearchLike = true;
			_clientBusiness.SearchClients(_user, searchItem, SearchCompleted);
			_txtSearch.Focus();
			searching = false;
		}
		catch (Exception ex)
		{
			MessageBox.Show(ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Hand);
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
				_cbb_Paging.DataSource = GetPageIndexes(data.Paging.TotalPage);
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

	private void LoadConditions(List<SearchConditionItemModel> list)
	{
		_grid.ClearRows();
		_conditions = list;
		_grid.Columns.Clear();
		_grid.Columns.Add(_col_Checkbox);
		_grid.Columns.Add(_col_Time_Edit);
		_cbSearchConditions.DataSource = list;
		if (list != null && list.Count > 0)
		{
			if (_cbSearchConditions.SelectedIndex < 0)
			{
				_cbSearchConditions.SelectedIndex = 0;
			}
		}
		_conditionIds = list.Select(m => m.Id);
		foreach (var item in list)
		{
			var col = new DataGridViewTextBoxColumn
			{
				Width = 250,
				ReadOnly = true,
				HeaderText = item.Title,
				Name = item.Id.ToString()
			};
			_grid.Columns.Add(col);
		}
		_countTotal = _clientBusiness.GetCountCustomer(_user);
		Search(_pageSize, _pageIndex, true);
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
		if (total <= 0) total = 1;
		var list = new List<KeyValue>();
		for (int i = 0; i < total; i++)
		{
			list.Add(new KeyValue { Key = $"Trang {i + 1}/{total}", Value = i + 1 });
		}
		return list;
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
		this._btClose = new Sunny.UI.UISymbolButton();
		this._btDelete = new Controls.Controls.Button_5491();
		this._btViewDetails = new Sunny.UI.UISymbolButton();
		this.btnSelect = new Sunny.UI.UISymbolButton();
		this.btnScanDoubleClient = new Controls.Controls.Button_5491();
		// embedded grid area controls
		this.panelPaging = new Sunny.UI.UIPanel();
		this._cbb_PageSize = new Sunny.UI.UIComboBox();
		this.clientTotal = new Controls.Controls.LabelMB();
		this._cbb_Paging = new Sunny.UI.UIComboBox();
		this._cbx_SelectAll = new Controls.Controls.Btn_Switch();
        this._lblClientTotal = new Controls.Controls.LabelMB();
		this._bt_Back = new Sunny.UI.UISymbolButton();
		this._bt_Next = new Sunny.UI.UISymbolButton();
		this._btSearch = new Sunny.UI.UISymbolButton();
		this._btSetting = new Sunny.UI.UISymbolButton();
		this._txtSearch = new Sunny.UI.UITextBox();
		this._cbSearchConditions = new Sunny.UI.UIComboBox();
		this._grid = new Controls.Controls.Grid5491();
		this._col_Checkbox = new System.Windows.Forms.DataGridViewCheckBoxColumn();
		this._col_Time_Edit = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this.colCount = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this.SuspendLayout();
		// _btClose
		this._btClose.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
		this._btClose.Cursor = System.Windows.Forms.Cursors.Hand;
		this._btClose.DialogResult = System.Windows.Forms.DialogResult.Cancel;
		this._btClose.FillColor = System.Drawing.Color.FromArgb(230, 80, 80);
		this._btClose.FillColor2 = System.Drawing.Color.FromArgb(230, 80, 80);
		this._btClose.FillHoverColor = System.Drawing.Color.FromArgb(235, 115, 115);
		this._btClose.FillPressColor = System.Drawing.Color.FromArgb(184, 64, 64);
		this._btClose.FillSelectedColor = System.Drawing.Color.FromArgb(184, 64, 64);
		this._btClose.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F);
		this._btClose.LightColor = System.Drawing.Color.FromArgb(253, 243, 243);
		this._btClose.Location = new System.Drawing.Point(859, 514);
		this._btClose.MinimumSize = new System.Drawing.Size(1, 1);
		this._btClose.Name = "_btClose";
		this._btClose.Padding = new System.Windows.Forms.Padding(0, 0, 5, 0);
		this._btClose.Radius = 10;
		this._btClose.RectColor = System.Drawing.Color.FromArgb(230, 80, 80);
		this._btClose.RectHoverColor = System.Drawing.Color.FromArgb(235, 115, 115);
		this._btClose.RectPressColor = System.Drawing.Color.FromArgb(184, 64, 64);
		this._btClose.RectSelectedColor = System.Drawing.Color.FromArgb(184, 64, 64);
		this._btClose.Size = new System.Drawing.Size(85, 31);
		this._btClose.Style = Sunny.UI.UIStyle.Custom;
		this._btClose.Symbol = 361453;
		this._btClose.TabIndex = 4;
		this._btClose.Text = "&Đóng";
		this._btClose.TipsFont = new System.Drawing.Font("Microsoft Sans Serif", 9F);
		this._btClose.Click += new System.EventHandler(this._btClose_Click);
		// _btDelete
		this._btDelete.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
		this._btDelete.ButtonType = global::Controls.Controls.ButtonType.Delete;
		this._btDelete.Cursor = System.Windows.Forms.Cursors.Hand;
		this._btDelete.FillColor = System.Drawing.Color.FromArgb(0, 150, 136);
		this._btDelete.FillColor2 = System.Drawing.Color.FromArgb(0, 150, 136);
		this._btDelete.FillHoverColor = System.Drawing.Color.FromArgb(51, 171, 160);
		this._btDelete.FillPressColor = System.Drawing.Color.FromArgb(0, 120, 109);
		this._btDelete.FillSelectedColor = System.Drawing.Color.FromArgb(0, 120, 109);
		this._btDelete.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F);
		this._btDelete.LightColor = System.Drawing.Color.FromArgb(238, 248, 248);
		this._btDelete.Location = new System.Drawing.Point(96, 513);
		this._btDelete.MinimumSize = new System.Drawing.Size(1, 1);
		this._btDelete.Name = "_btDelete";
		this._btDelete.Padding = new System.Windows.Forms.Padding(0, 0, 5, 0);
		this._btDelete.Radius = 10;
		this._btDelete.RectColor = System.Drawing.Color.FromArgb(0, 150, 136);
		this._btDelete.RectHoverColor = System.Drawing.Color.FromArgb(51, 171, 160);
		this._btDelete.RectPressColor = System.Drawing.Color.FromArgb(0, 120, 109);
		this._btDelete.RectSelectedColor = System.Drawing.Color.FromArgb(0, 120, 109);
		this._btDelete.Size = new System.Drawing.Size(75, 32);
		this._btDelete.Style = Sunny.UI.UIStyle.Custom;
		this._btDelete.Symbol = 361944;
		this._btDelete.SymbolColor = System.Drawing.Color.FromArgb(204, 0, 0);
		this._btDelete.TabIndex = 8;
		this._btDelete.Text = "&Xóa";
		this._btDelete.TipsFont = new System.Drawing.Font("Microsoft Sans Serif", 9F);
		this._btDelete.Click += new System.EventHandler(this._btDelete_Click);
		// _btViewDetails
		this._btViewDetails.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
		this._btViewDetails.Cursor = System.Windows.Forms.Cursors.Hand;
		this._btViewDetails.FillColor = System.Drawing.Color.FromArgb(51, 153, 30);
		this._btViewDetails.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F);
		this._btViewDetails.Location = new System.Drawing.Point(10, 513);
		this._btViewDetails.MinimumSize = new System.Drawing.Size(1, 1);
		this._btViewDetails.Name = "_btViewDetails";
		this._btViewDetails.Padding = new System.Windows.Forms.Padding(0, 0, 5, 0);
		this._btViewDetails.Radius = 10;
		this._btViewDetails.Size = new System.Drawing.Size(79, 32);
		this._btViewDetails.Symbol = 561524;
		this._btViewDetails.SymbolHoverColor = System.Drawing.Color.Gray;
		this._btViewDetails.TabIndex = 5;
		this._btViewDetails.Text = "&Xem";
		this._btViewDetails.TipsFont = new System.Drawing.Font("Microsoft Sans Serif", 9F);
		this._btViewDetails.Click += new System.EventHandler(this._btViewDetails_Click);
		// btnSelect
		this.btnSelect.Cursor = System.Windows.Forms.Cursors.Hand;
		this.btnSelect.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F);
		this.btnSelect.Location = new System.Drawing.Point(768, 514);
		this.btnSelect.MinimumSize = new System.Drawing.Size(1, 1);
		this.btnSelect.Name = "btnSelect";
		this.btnSelect.Padding = new System.Windows.Forms.Padding(0, 0, 5, 0);
		this.btnSelect.Radius = 10;
		this.btnSelect.Size = new System.Drawing.Size(85, 31);
		this.btnSelect.TabIndex = 54;
		this.btnSelect.Text = "Chọn";
		this.btnSelect.TipsFont = new System.Drawing.Font("Microsoft Sans Serif", 9F);
		this.btnSelect.Visible = false;
		this.btnSelect.Click += new System.EventHandler(this.btnSelect_Click);
		// btnScanDoubleClient
		this.btnScanDoubleClient.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
		this.btnScanDoubleClient.Cursor = System.Windows.Forms.Cursors.Hand;
		this.btnScanDoubleClient.ButtonType = global::Controls.Controls.ButtonType.Play;
		this.btnScanDoubleClient.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F);
		this.btnScanDoubleClient.Location = new System.Drawing.Point(177, 513);
		this.btnScanDoubleClient.MinimumSize = new System.Drawing.Size(1, 1);
		this.btnScanDoubleClient.Name = "btnScanDoubleClient";
		this.btnScanDoubleClient.Size = new System.Drawing.Size(174, 32);
		this.btnScanDoubleClient.TabIndex = 55;
		this.btnScanDoubleClient.Text = "Quét KH trùng lặp";
		this.btnScanDoubleClient.TipsFont = new System.Drawing.Font("Microsoft Sans Serif", 9F);
		this.btnScanDoubleClient.Click += new System.EventHandler(this.btnScanDoubleClient_Click);
        // panelPaging and top search area
        this.panelPaging.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
        this.panelPaging.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
        this.panelPaging.Location = new System.Drawing.Point(11, 470);
        this.panelPaging.MinimumSize = new System.Drawing.Size(1, 1);
        this.panelPaging.Name = "panelPaging";
        this.panelPaging.Size = new System.Drawing.Size(931, 32);
        this.panelPaging.TabIndex = 200;
        this.panelPaging.Text = null;
        this.panelPaging.TextAlignment = System.Drawing.ContentAlignment.MiddleCenter;
        // _cbb_PageSize (inside panel)
        this._cbb_PageSize.Anchor = System.Windows.Forms.AnchorStyles.Right;
        this._cbb_PageSize.DisplayMember = "Key";
		this._cbb_PageSize.FillColor = System.Drawing.Color.White;
		this._cbb_PageSize.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F);
        this._cbb_PageSize.Location = new System.Drawing.Point(612, 5);
		this._cbb_PageSize.MinimumSize = new System.Drawing.Size(63, 0);
		this._cbb_PageSize.Name = "_cbb_PageSize";
		this._cbb_PageSize.Padding = new System.Windows.Forms.Padding(0, 0, 30, 2);
		this._cbb_PageSize.Size = new System.Drawing.Size(116, 23);
		this._cbb_PageSize.SymbolSize = 24;
		this._cbb_PageSize.TabIndex = 201;
		this._cbb_PageSize.DropDownStyle = Sunny.UI.UIDropDownStyle.DropDownList;
		this._cbb_PageSize.TextAlignment = System.Drawing.ContentAlignment.MiddleLeft;
		this._cbb_PageSize.ValueMember = "Value";
		this._cbb_PageSize.SelectedIndexChanged += new System.EventHandler(this._cbb_PageSize_SelectedIndexChanged);
        // clientTotal (label text) inside panel
        this.clientTotal.Anchor = System.Windows.Forms.AnchorStyles.Left;
        this.clientTotal.BackColor = Color.FromArgb(243, 249, 255);
		this.clientTotal.AutoSize = true;
		this.clientTotal.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
        this.clientTotal.Location = new System.Drawing.Point(540, 6);
		this.clientTotal.Name = "clientTotal";
		this.clientTotal.Size = new System.Drawing.Size(91, 29);
		this.clientTotal.TabIndex = 202;
		this.clientTotal.Text = "Kết quả";
		this.clientTotal.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
        // _cbb_Paging (inside panel)
        this._cbb_Paging.Anchor = System.Windows.Forms.AnchorStyles.Right;
        this._cbb_Paging.DisplayMember = "Key";
		this._cbb_Paging.FillColor = System.Drawing.Color.White;
		this._cbb_Paging.DropDownStyle = Sunny.UI.UIDropDownStyle.DropDownList;
		this._cbb_Paging.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F);
        this._cbb_Paging.Location = new System.Drawing.Point(770, 5);
		this._cbb_Paging.MinimumSize = new System.Drawing.Size(63, 0);
		this._cbb_Paging.Name = "_cbb_Paging";
		this._cbb_Paging.Padding = new System.Windows.Forms.Padding(0, 0, 30, 2);
		this._cbb_Paging.Size = new System.Drawing.Size(116, 23);
		this._cbb_Paging.SymbolSize = 24;
		this._cbb_Paging.TabIndex = 203;
		this._cbb_Paging.TextAlignment = System.Drawing.ContentAlignment.MiddleLeft;
		this._cbb_Paging.ValueMember = "Value";
		this._cbb_Paging.SelectedIndexChanged += new System.EventHandler(this._cbb_Paging_SelectedIndexChanged);
        // _cbx_SelectAll (inside panel)
        this._cbx_SelectAll.Anchor = System.Windows.Forms.AnchorStyles.Left;
        this._cbx_SelectAll.AutoSize = true;
		this._cbx_SelectAll.Cursor = System.Windows.Forms.Cursors.Hand;
		this._cbx_SelectAll.Font = new System.Drawing.Font("Microsoft Sans Serif", 12.25F);
		this._cbx_SelectAll.ForeColor = System.Drawing.Color.FromArgb(48, 48, 48);
        this._cbx_SelectAll.Location = new System.Drawing.Point(8, 4);
		this._cbx_SelectAll.MinimumSize = new System.Drawing.Size(1, 1);
		this._cbx_SelectAll.Name = "_cbx_SelectAll";
		this._cbx_SelectAll.Size = new System.Drawing.Size(155, 25);
		this._cbx_SelectAll.TabIndex = 204;
		this._cbx_SelectAll.Label = "Chọn tất cả";
		//this._cbx_SelectAll.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
		this._cbx_SelectAll.CheckedChanged += new System.EventHandler(this._cbx_SelectAll_CheckedChanged);
        // _lblClientTotal (inside panel)
        this._lblClientTotal.Anchor = System.Windows.Forms.AnchorStyles.Left;
		this._lblClientTotal.BackColor = Color.FromArgb(243, 249, 255);
		this._lblClientTotal.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
        this._lblClientTotal.Location = new System.Drawing.Point(430, 6);
		this._lblClientTotal.Name = "_lblClientTotal";
		this._lblClientTotal.Size = new System.Drawing.Size(109, 20);
		this._lblClientTotal.TabIndex = 205;
		this._lblClientTotal.Text = "0";
		this._lblClientTotal.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
        // _bt_Back (inside panel)
        this._bt_Back.Anchor = System.Windows.Forms.AnchorStyles.Right;
        this._bt_Back.Cursor = System.Windows.Forms.Cursors.Hand;
		this._bt_Back.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F);
        this._bt_Back.Location = new System.Drawing.Point(738, 5);
		this._bt_Back.MinimumSize = new System.Drawing.Size(1, 1);
		this._bt_Back.Name = "_bt_Back";
		this._bt_Back.Size = new System.Drawing.Size(27, 23);
		this._bt_Back.Symbol = 61513;
		//this._bt_Back.SymbolColor = System.Drawing.Color.Purple;
		this._bt_Back.TabIndex = 206;
		this._bt_Back.TipsFont = new System.Drawing.Font("Microsoft Sans Serif", 9F);
		this._bt_Back.Click += new System.EventHandler(this._bt_Back_Click);
        // _bt_Next (inside panel)
        this._bt_Next.Anchor = System.Windows.Forms.AnchorStyles.Right;
        this._bt_Next.Cursor = System.Windows.Forms.Cursors.Hand;
		this._bt_Next.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F);
        this._bt_Next.Location = new System.Drawing.Point(895, 5);
		this._bt_Next.MinimumSize = new System.Drawing.Size(1, 1);
		this._bt_Next.Name = "_bt_Next";
		this._bt_Next.Size = new System.Drawing.Size(27, 23);
		this._bt_Next.Symbol = 61520;
		//this._bt_Next.SymbolColor = System.Drawing.Color.Purple;
		this._bt_Next.TabIndex = 207;
		this._bt_Next.TipsFont = new System.Drawing.Font("Microsoft Sans Serif", 9F);
		this._bt_Next.Click += new System.EventHandler(this._bt_Next_Click);
		// _btSearch
		this._btSearch.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
		this._btSearch.Cursor = System.Windows.Forms.Cursors.Hand;
		this._btSearch.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F);
		this._btSearch.Location = new System.Drawing.Point(843, 10);
		this._btSearch.MinimumSize = new System.Drawing.Size(1, 1);
		this._btSearch.Name = "_btSearch";
		this._btSearch.Radius = 10;
		this._btSearch.Size = new System.Drawing.Size(99, 28);
		this._btSearch.Symbol = 61454;
		this._btSearch.SymbolHoverColor = System.Drawing.Color.IndianRed;
		this._btSearch.TabIndex = 208;
		this._btSearch.Text = "&Tìm kiếm";
		this._btSearch.TipsFont = new System.Drawing.Font("Microsoft Sans Serif", 9F);
		this._btSearch.Click += new System.EventHandler(this._btSearch_Click);
		// _btSetting
		this._btSetting.Cursor = System.Windows.Forms.Cursors.Hand;
		this._btSetting.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
		this._btSetting.Location = new System.Drawing.Point(11, 10);
		this._btSetting.MinimumSize = new System.Drawing.Size(1, 1);
		this._btSetting.Name = "_btSetting";
		this._btSetting.Radius = 10;
		this._btSetting.Size = new System.Drawing.Size(28, 28);
		this._btSetting.Style = Sunny.UI.UIStyle.Custom;
		this._btSetting.Symbol = 559576;
		this._btSetting.SymbolHoverColor = System.Drawing.Color.IndianRed;
		this._btSetting.TabIndex = 209;
		this._btSetting.TipsFont = new System.Drawing.Font("Microsoft Sans Serif", 9F);
		this._btSetting.Click += new System.EventHandler(this._btSetting_Click);
		// _txtSearch
		this._txtSearch.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
			| System.Windows.Forms.AnchorStyles.Right)));
		this._txtSearch.Cursor = System.Windows.Forms.Cursors.IBeam;
		this._txtSearch.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
		this._txtSearch.Location = new System.Drawing.Point(259, 10);
		this._txtSearch.MinimumSize = new System.Drawing.Size(1, 16);
		this._txtSearch.Name = "_txtSearch";
		this._txtSearch.Padding = new System.Windows.Forms.Padding(5);
		this._txtSearch.ShowText = false;
		this._txtSearch.Size = new System.Drawing.Size(578, 27);
		this._txtSearch.TabIndex = 210;
		this._txtSearch.TextAlignment = System.Drawing.ContentAlignment.MiddleLeft;
		this._txtSearch.Watermark = "";
		this._txtSearch.KeyDown += new System.Windows.Forms.KeyEventHandler(this._txtSearch_KeyDown);
		// _cbSearchConditions
		this._cbSearchConditions.DisplayMember = "Title";
		this._cbSearchConditions.FillColor = System.Drawing.Color.White;
		this._cbSearchConditions.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F);
		this._cbSearchConditions.Location = new System.Drawing.Point(45, 10);
		this._cbSearchConditions.MinimumSize = new System.Drawing.Size(63, 0);
		this._cbSearchConditions.Name = "_cbSearchConditions";
		this._cbSearchConditions.Padding = new System.Windows.Forms.Padding(0, 0, 30, 2);
		this._cbSearchConditions.Size = new System.Drawing.Size(208, 27);
		this._cbSearchConditions.TabIndex = 211;
		this._cbSearchConditions.DropDownStyle = Sunny.UI.UIDropDownStyle.DropDownList;
		this._cbSearchConditions.TextAlignment = System.Drawing.ContentAlignment.MiddleLeft;
		this._cbSearchConditions.ValueMember = "Id";
		// _grid
		this._grid.AllowUserToAddRows = false;
		this._grid.AllowUserToDeleteRows = false;
		this._grid.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
		this._grid.AutoSizeRowsMode = System.Windows.Forms.DataGridViewAutoSizeRowsMode.None;
		this._grid.BackgroundColor = System.Drawing.Color.White;
		this._grid.ClipboardCopyMode = System.Windows.Forms.DataGridViewClipboardCopyMode.EnableWithoutHeaderText;
		this._grid.ColumnHeadersHeight = 28;
		this._grid.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
		this._grid.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(235, 243, 255);
        this._grid.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] { this._col_Checkbox, this._col_Time_Edit, this.colCount });
		this._grid.EnableHeadersVisualStyles = false;
		this._grid.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
		this._grid.GridColor = System.Drawing.Color.FromArgb(80, 160, 255);
		this._grid.Location = new System.Drawing.Point(11, 70);
		this._grid.Margin = new System.Windows.Forms.Padding(0);
		this._grid.Name = "_grid";
		this._grid.RowHeadersVisible = false;
		this._grid.RowHeadersWidth = 20;
		this._grid.RowTemplate.Height = 22;
		this._grid.SelectedIndex = -1;
		this._grid.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
		this._grid.Size = new System.Drawing.Size(931, 395);
		this._grid.StripeEvenColor = System.Drawing.Color.Empty;
		this._grid.StripeOddColor = System.Drawing.Color.FromArgb(235, 243, 255);
		this._grid.TabIndex = 212;
		this._grid.VirtualMode = true;
		this._grid.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this._grid_CellContentClick);
		this._grid.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this._grid_CellDoubleClick);
		this._grid.CellValueNeeded += new System.Windows.Forms.DataGridViewCellValueEventHandler(this._grid_CellValueNeeded);
		// _col_Checkbox
		this._col_Checkbox.HeaderText = "Chọn";
		this._col_Checkbox.MinimumWidth = 8;
		this._col_Checkbox.Name = "_col_Checkbox";
		this._col_Checkbox.Width = 54;
		// _col_Time_Edit
		this._col_Time_Edit.HeaderText = "Ngày chỉnh sửa";
		this._col_Time_Edit.MinimumWidth = 8;
		this._col_Time_Edit.Name = "_col_Time_Edit";
		this._col_Time_Edit.ReadOnly = true;
		this._col_Time_Edit.Width = 170;
		// colCount
		this.colCount.HeaderText = "Trùng";
		this.colCount.MinimumWidth = 8;
		this.colCount.Name = "colCount";
		this.colCount.Visible = false;
		this.colCount.Width = 50;
		// Form
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
		this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
		this.BackColor = System.Drawing.Color.FromArgb(243, 249, 255);
		this.CancelButton = this._btClose;
		this.ClientSize = new System.Drawing.Size(954, 557);
		this.Controls.Add(this._cbSearchConditions);
		this.Controls.Add(this._txtSearch);
		this.Controls.Add(this._btSetting);
		this.Controls.Add(this._btSearch);
        // Add panel and grid to form
        this.Controls.Add(this.panelPaging);
        this.panelPaging.Controls.Add(this._cbx_SelectAll);
        this.panelPaging.Controls.Add(this._lblClientTotal);
        this.panelPaging.Controls.Add(this.clientTotal);
        this.panelPaging.Controls.Add(this._cbb_PageSize);
        this.panelPaging.Controls.Add(this._bt_Back);
        this.panelPaging.Controls.Add(this._cbb_Paging);
        this.panelPaging.Controls.Add(this._bt_Next);
        this.Controls.Add(this._grid);
		this.Controls.Add(this.btnScanDoubleClient);
		this.Controls.Add(this.btnSelect);
		this.Controls.Add(this._btDelete);
		this.Controls.Add(this._btViewDetails);
		this.Controls.Add(this._btClose);
		this.Name = "F_Client_Client_Search_New";
		this.Text = "Dữ liệu khách hàng";
		this.Load += new System.EventHandler(this.F_Client_Client_Search_Load);
		this.ResumeLayout(false);
	}
}


