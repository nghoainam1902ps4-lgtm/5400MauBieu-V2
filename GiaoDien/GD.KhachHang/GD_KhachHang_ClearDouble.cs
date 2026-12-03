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
using Models.Interfaces.Core;
using Models.Models.Client;
using Models.Models.Core;
using Models.ResourceFiles.Messages;
using Sunny.UI;
using Dpi = Controls.Helpers.DpiHelper;

namespace GD.KhachHang;

public class GD_KhachHang_ClearDouble : BaseForm1
{
	private IClientService _clientService;

	private IClientBusiness _clientBusiness;

	private List<ConditionItemModel> allConditions;

	private List<SearchResultModel> _data;

	private SearchResultModel currentClient;

	private IContainer components;

	private Button_5491 _btDelete;

	private Button_5491 _btClose;

	private Grid5491 gridConditions;

	private TextBox_MB txtConditionFilter;

	private U_Client_Grid _clientGrid;

	private Grid5491 _grid;

	private CheckBox_5491 cbChecked;

	private DataGridViewCheckBoxColumn dataGridViewCheckBoxColumn1;

	private DataGridViewTextBoxColumn dataGridViewTextBoxColumn1;

	private DataGridViewCheckBoxColumn _col_Checkbox;

	private DataGridViewTextBoxColumn _col_Time_Edit;

	private Button_5491 btnDeleteAll;

    private Button_5491 btnHelp;

    private LabelMB lbStatus;

	public GD_KhachHang_ClearDouble(IClientService clientService, IClientBusiness clientBusiness)
	{
		InitializeComponent();
		_clientService = clientService;
		_clientBusiness = clientBusiness;
	}

	private void F_Client_ClearDouble_Load(object sender, EventArgs e)
	{
		base.Location = new Point(base.Location.X, base.Location.Y + Dpi.Scale(20));
		List<ConditionItemModel> allSearchConditions = _clientService.GetAllSearchConditions(FormCore1.User);
		allSearchConditions = (allConditions = (from q in allSearchConditions
			orderby q.Checked descending, q.UsedCount descending
			select q).ToList());
		gridConditions.DataSource = allSearchConditions;
		_clientGrid.GetConditionsFunc = () => allConditions.Where((ConditionItemModel q) => q.Checked).ToList();
		_clientBusiness.Init(this);
		_clientGrid.Init(_clientBusiness, FormCore1.User, searchDoubleClients: true);
		_clientGrid.CellDoubleClick = ViewClientDetail;
	}

	private void txtConditionFilter_TextChanged(object sender, EventArgs e)
	{
		List<ConditionItemModel> source = allConditions.Where((ConditionItemModel q) => q.Title.ToLower().Contains(txtConditionFilter.Text.ToLower().Trim())).ToList();
		source = (from q in source
			orderby q.Checked descending, q.UsedCount descending
			select q).ToList();
		gridConditions.DataSource = source;
	}

	public void ViewClientDetail(SearchResultModel client)
	{
		_grid.ClearRows();
		_grid.Columns.Clear();
		_grid.Columns.Add(_col_Checkbox);
		_grid.Columns.Add(_col_Time_Edit);
		client.Properties.Select((SearchResultPropertyModel q) => q.AttributeId).ToList();
		List<ConditionItemModel> list = allConditions.Where((ConditionItemModel q) => q.IsDisplay).ToList();
		SearchModel searchModel = _clientGrid.searchItem.Clone();
		searchModel.Conditions = new List<SearchItemModel>();
		searchModel.DisplayConditionIds = list.Select((ConditionItemModel q) => q.Id).ToList();
		currentClient = client;
		new List<DataGridViewTextBoxColumn>();
		foreach (SearchResultPropertyModel item in client.Properties)
		{
			if (allConditions.Exists((ConditionItemModel q) => q.Checked && q.Id == item.AttributeId))
			{
				SearchItemModel item2 = new SearchItemModel
				{
					Id = item.AttributeId,
					Text = item.Value
				};
				searchModel.Conditions.Add(item2);
			}
		}
		foreach (ConditionItemModel item3 in list)
		{
			DataGridViewTextBoxColumn dataGridViewColumn = new DataGridViewTextBoxColumn
			{
				Width = 200,
				ReadOnly = true,
				HeaderText = item3.Title,
				Name = item3.Id.ToString()
			};
			_grid.Columns.Add(dataGridViewColumn);
		}
		ILoading loading = MauBieuIoc.Kernel.Get<ILoading>(new IParameter[0]).Init(this);
		loading.DoWork += delegate(object loadingSender, DoWorkEventArgs eLoading)
		{
			ResponseModel<DataPaging<SearchResultModel>> result = _clientService.DoubleClientDetailsSearch(FormCore1.User, searchModel);
			eLoading.Result = result;
		};
		loading.RunWorkerCompleted += delegate(object loadingSender, RunWorkerCompletedEventArgs eLoading)
		{
			if (eLoading.Error != null)
			{
				//ShowError(eLoading.Error.Message);
				this.ShowErrorDialog("Đã xảy ra lỗi", eLoading.Error.Message, UIStyle.Red, true, 3000);

            }
			else
			{
				ResponseModel<DataPaging<SearchResultModel>> responseModel = eLoading.Result as ResponseModel<DataPaging<SearchResultModel>>;
				if (responseModel.IsSuccess)
				{
					DataPaging<SearchResultModel> data = responseModel.Data;
					if (data.Data != null)
					{
						_data = data.Data.ToList();
						_grid.RowCount = _data.Count;
						if (data.Data.Count() == 0)
						{
							_grid.Columns[_col_Time_Edit.Index].Visible = false;
						}
						else
						{
							DateTime maxDatetime = _data.Max((SearchResultModel q) => q.Updated);
							_data.ForEach(delegate(SearchResultModel q)
							{
								q.Selected = q.Updated < maxDatetime;
							});
							_grid.Columns[_col_Time_Edit.Index].Visible = true;
						}
						currentClient.Count = data.Data.Count();
					}
					_clientGrid.RefreshClient(currentClient);
				}
				else
				{
					//ShowMessage(responseModel.Message);
                    this.ShowInfoDialog2("Thông báo", responseModel.Message);
                }
			}
		};
		loading.RunWorkerAsync();
	}

	private void _grid_CellValueNeeded(object sender, DataGridViewCellValueEventArgs e)
	{
		SearchResultModel searchResultModel = _data[e.RowIndex];
		if (e.ColumnIndex == _col_Checkbox.Index)
		{
			e.Value = searchResultModel.Selected;
			_grid.Rows[e.RowIndex].Tag = searchResultModel;
			return;
		}
		if (e.ColumnIndex == _col_Time_Edit.Index)
		{
			if (!_col_Checkbox.Visible)
			{
				_grid.Rows[e.RowIndex].Tag = searchResultModel;
			}
			e.Value = searchResultModel.Updated;
			return;
		}
		string colName = _grid.Columns[e.ColumnIndex].Name.ToLower();
		SearchResultPropertyModel searchResultPropertyModel = searchResultModel.Properties.Where((SearchResultPropertyModel q) => q.AttributeId.ToString().ToLower() == colName).FirstOrDefault();
		if (searchResultPropertyModel != null)
		{
			e.Value = searchResultPropertyModel.Value;
		}
	}
    private void btnHelp_Click(object sender, EventArgs e)
    {
        MauBieuIoc.Kernel.Get<GD_KhachHang_HuongDan_Cleardouble>(new IParameter[0]).Show();
    }

    private void _btDelete_Click(object sender, EventArgs e)
	{
		if (_grid.CurrentRow == null || _grid.CurrentRow.Index < 0 || _grid.RowCount == 0)
		{
			return;
		}
		SearchResultModel searchResultModel = _grid.CurrentRow.Tag as SearchResultModel;
		List<SearchResultModel> list = (from q in (from DataGridViewRow q in _grid.Rows
				where (bool)q.Cells[_col_Checkbox.Index].Value
				select q).ToList()
			select q.Tag as SearchResultModel).ToList();
		if (searchResultModel == null && list.Count == 0)
		{
			return;
		}
		if (list.Count > 0)
		{
			//if (ShowDeleteConfirm($"Chuẩn bị xóa {list.Count} khách hàng, bạn có muốn thực hiện") == DialogResult.No)
                if (!this.ShowAskDialog(Res_Warning.ConfirmTitle, string.Format($"Chuẩn bị xóa {list.Count} khách hàng, bạn có muốn thực hiện?"), UIStyle.Orange, false))
                {
				return;
			}
			ResponseModel responseModel = _clientService.DeleteClientInfo(FormCore1.User, list.Select((SearchResultModel q) => q.ClientId).ToList());
			if (!responseModel.IsSuccess)
			{
				//ShowError(responseModel.Message);
				this.ShowErrorDialog("Đã xảy ra lỗi", responseModel.Message, UIStyle.Red, true, 3000);

            }
		}
		else
		{
            //if (ShowDeleteConfirm("Chuẩn bị xóa 1 khách hàng, bạn có muốn thực hiện") == DialogResult.No)
            if (!this.ShowAskDialog(Res_Warning.ConfirmTitle, "Chuẩn bị xóa 1 khách hàng, bạn có muốn thực hiện", UIStyle.Orange, false))
            {
				return;
			}
			ResponseModel responseModel2 = _clientService.DeleteClientInfo(FormCore1.User, new List<Guid> { searchResultModel.ClientId });
			if (!responseModel2.IsSuccess)
			{
				//ShowError(responseModel2.Message);
                this.ShowErrorDialog("Đã xảy ra lỗi", responseModel2.Message, UIStyle.Red, true, 3000);
            }
		}
		ViewClientDetail(currentClient);
	}

	private void _grid_CellContentClick(object sender, DataGridViewCellEventArgs e)
	{
		if (e.ColumnIndex == _col_Checkbox.Index && _grid.Rows[e.RowIndex].Tag is SearchResultModel searchResultModel)
		{
			searchResultModel.Selected = !searchResultModel.Selected;
		}
	}

	private void cbChecked_CheckedChanged(object sender, EventArgs e)
	{
		_data.ForEach(delegate(SearchResultModel q)
		{
			q.Selected = cbChecked.Checked;
		});
		_grid.Refresh();
	}

	private void F_Client_ClearDouble_Shown(object sender, EventArgs e)
	{
	}

	private void EnableControls(bool enabled)
	{
		txtConditionFilter.Enabled = enabled;
		_clientGrid.Enabled = enabled;
		gridConditions.Enabled = enabled;
		_grid.Enabled = enabled;
		_btDelete.Enabled = enabled;
		btnDeleteAll.Enabled = enabled;
		_btClose.Enabled = enabled;
	}

	private void btnDeleteAll_Click(object sender, EventArgs e)
	{
		EnableControls(enabled: false);
		ILoading loading = MauBieuIoc.Kernel.Get<ILoading>(new IParameter[0]).Init(this);
		loading.DoWork += delegate
		{
			int num = 0;
			while (true)
			{
				List<Guid> source = (from q in allConditions
					where q.Checked
					select q.Id).ToList();
				SearchModel searchModel = new SearchModel
				{
					DisplayConditionIds = source.Take(1).ToList(),
					PageIndex = 1,
					PageSize = 2000,
					RePaging = false,
					Conditions = source.Select((Guid q) => new SearchItemModel
					{
						Id = q
					}).ToList()
				};
				ResponseModel<List<string>> responseModel = _clientService.DoubleClientsSearchIds(FormCore1.User, searchModel);
				if (responseModel.IsSuccess)
				{
					List<string> data = responseModel.Data;
					if (data == null || data.Count <= 0)
					{
						break;
					}
					foreach (string datum in responseModel.Data)
					{
						string[] array = datum.Split(',');
						if (array != null && array.Length != 0 && _clientService.DeleteDoubleClientsIds(FormCore1.User, array.ToList()).IsSuccess)
						{
							num += array.Length;
						}
						loading.ReportProgress(num, $"Đã xóa {num} khách hàng.");
					}
				}
				else
				{
					//ShowMessage(responseModel.Message);
                    this.ShowInfoDialog2("Thông báo", responseModel.Message);

                }
			}
		};
		loading.ProgressChanged += delegate(object loadingSender, ProgressChangedEventArgs eLoading)
		{
			string text = eLoading.UserState as string;
			lbStatus.Text = text;
		};
		loading.RunWorkerCompleted += delegate
		{
			EnableControls(enabled: true);
            //ShowMessage("Thực thi thành công!");
            this.ShowSuccessDialog2("Thực thi thành công", false, 3000);
            _clientGrid.Reload(rePaging: true);
		};
		loading.RunWorkerAsync();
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
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(GD.KhachHang.GD_KhachHang_ClearDouble));
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle = new System.Windows.Forms.DataGridViewCellStyle();
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle5 = new System.Windows.Forms.DataGridViewCellStyle();
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle6 = new System.Windows.Forms.DataGridViewCellStyle();
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle7 = new System.Windows.Forms.DataGridViewCellStyle();
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle8 = new System.Windows.Forms.DataGridViewCellStyle();
		this._btDelete = new Controls.Controls.Button_5491();
		this._btClose = new Controls.Controls.Button_5491();
        this.btnHelp = new Controls.Controls.Button_5491();
        this.gridConditions = new Controls.Controls.Grid5491();
		this.dataGridViewCheckBoxColumn1 = new System.Windows.Forms.DataGridViewCheckBoxColumn();
		this.dataGridViewTextBoxColumn1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this.txtConditionFilter = new Controls.Controls.TextBox_MB();
        this._grid = new Controls.Controls.Grid5491();
		this._col_Checkbox = new System.Windows.Forms.DataGridViewCheckBoxColumn();
		this._col_Time_Edit = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this.cbChecked = new CheckBox_5491();
        this.btnDeleteAll = new Controls.Controls.Button_5491();
		this._clientGrid = new GD.KhachHang.U_Client_Grid();
		this.lbStatus = new Controls.Controls.LabelMB();
		((System.ComponentModel.ISupportInitialize)this.gridConditions).BeginInit();
		((System.ComponentModel.ISupportInitialize)this._grid).BeginInit();
		base.SuspendLayout();
		this._btDelete.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
		this._btDelete.ButtonType = global::Controls.Controls.ButtonType.Delete;
		this._btDelete.Font = new System.Drawing.Font("Microsoft Sans Serif", 11f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._btDelete.Location = new System.Drawing.Point(251, 567);
		this._btDelete.Name = "_btDelete";
		this._btDelete.Padding = new System.Windows.Forms.Padding(0, 0, 5, 0);
		this._btDelete.Size = new System.Drawing.Size(163, 32);
		this._btDelete.TabIndex = 61;
		this._btDelete.Text = "&Xóa KH đã chọn";
		this._btDelete.Click += new System.EventHandler(_btDelete_Click);
		this._btClose.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
		this._btClose.ButtonType = global::Controls.Controls.ButtonType.Close;
		this._btClose.DialogResult = System.Windows.Forms.DialogResult.Cancel;
		this._btClose.Font = new System.Drawing.Font("Microsoft Sans Serif", 11f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._btClose.Location = new System.Drawing.Point(861, 567);
		this._btClose.Name = "_btClose";
		this._btClose.Padding = new System.Windows.Forms.Padding(0, 0, 5, 0);
		this._btClose.Size = new System.Drawing.Size(84, 32);
		this._btClose.TabIndex = 59;
		this._btClose.Text = "&Đóng";
		this.gridConditions.AllowUserToAddRows = false;
		this.gridConditions.AllowUserToDeleteRows = false;
		this.gridConditions.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
		this.gridConditions.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.AllCells;
		this.gridConditions.AutoSizeRowsMode = System.Windows.Forms.DataGridViewAutoSizeRowsMode.AllCells;
		this.gridConditions.BackgroundColor = System.Drawing.Color.White;
		this.gridConditions.ClipboardCopyMode = System.Windows.Forms.DataGridViewClipboardCopyMode.EnableWithoutHeaderText;
		dataGridViewCellStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle.BackColor = Color.FromArgb(235, 243, 255);
        dataGridViewCellStyle.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle.ForeColor = System.Drawing.SystemColors.WindowText;
		dataGridViewCellStyle.SelectionBackColor = System.Drawing.SystemColors.Highlight;
		dataGridViewCellStyle.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
		dataGridViewCellStyle.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
		this.gridConditions.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle;
		this.gridConditions.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		this.gridConditions.Columns.AddRange(this.dataGridViewCheckBoxColumn1, this.dataGridViewTextBoxColumn1);
		dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.Window;
		dataGridViewCellStyle2.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.ControlText;
		dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
		dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
		dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
		this.gridConditions.DefaultCellStyle = dataGridViewCellStyle2;
		this.gridConditions.Location = new System.Drawing.Point(12, 64);
		this.gridConditions.Margin = new System.Windows.Forms.Padding(0);
		this.gridConditions.Name = "gridConditions";
		this.gridConditions.RowHeadersVisible = false;
		this.gridConditions.RowHeadersWidth = 20;
		dataGridViewCellStyle3.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle3.BackColor = System.Drawing.Color.White;
        this.gridConditions.RowsDefaultCellStyle = dataGridViewCellStyle3;
        this.gridConditions.AlternatingRowsDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(235, 243, 255);
        this.gridConditions.RowTemplate.Height = 25;
		this.gridConditions.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.CellSelect;
		this.gridConditions.Size = new System.Drawing.Size(232, 534);
		this.gridConditions.TabIndex = 72;
		this.gridConditions.VirtualMode = true;
		this.dataGridViewCheckBoxColumn1.DataPropertyName = "Checked";
		dataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
		dataGridViewCellStyle4.NullValue = "False";
		this.dataGridViewCheckBoxColumn1.DefaultCellStyle = dataGridViewCellStyle4;
		this.dataGridViewCheckBoxColumn1.HeaderText = "";
		this.dataGridViewCheckBoxColumn1.Name = "dataGridViewCheckBoxColumn1";
		this.dataGridViewCheckBoxColumn1.Width = 5;
		this.dataGridViewTextBoxColumn1.DataPropertyName = "Title";
		this.dataGridViewTextBoxColumn1.HeaderText = "Tên dữ liệu";
		this.dataGridViewTextBoxColumn1.Name = "dataGridViewTextBoxColumn1";
		this.dataGridViewTextBoxColumn1.ReadOnly = true;
		this.dataGridViewTextBoxColumn1.Width = 93;
		this.txtConditionFilter.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.txtConditionFilter.Location = new System.Drawing.Point(12, 35);
		this.txtConditionFilter.Name = "txtConditionFilter";
		this.txtConditionFilter.Size = new System.Drawing.Size(232, 26);
		this.txtConditionFilter.TabIndex = 73;
		this.txtConditionFilter.TextChanged += new System.EventHandler(txtConditionFilter_TextChanged);
		this._grid.AllowUserToAddRows = false;
		this._grid.AllowUserToDeleteRows = false;
		this._grid.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this._grid.AutoSizeRowsMode = System.Windows.Forms.DataGridViewAutoSizeRowsMode.AllCells;
		this._grid.BackgroundColor = System.Drawing.Color.White;
		this._grid.ClipboardCopyMode = System.Windows.Forms.DataGridViewClipboardCopyMode.EnableWithoutHeaderText;
		dataGridViewCellStyle5.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle5.BackColor = Color.FromArgb(235, 243, 255); //System.Drawing.SystemColors.Control;
		dataGridViewCellStyle5.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle5.ForeColor = System.Drawing.SystemColors.WindowText;
		dataGridViewCellStyle5.SelectionBackColor = System.Drawing.SystemColors.Highlight;
		dataGridViewCellStyle5.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
		dataGridViewCellStyle5.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
		this._grid.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle5;
		this._grid.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		this._grid.Columns.AddRange(this._col_Checkbox, this._col_Time_Edit);
		dataGridViewCellStyle6.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle6.BackColor = System.Drawing.SystemColors.Window;
		dataGridViewCellStyle6.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle6.ForeColor = System.Drawing.SystemColors.ControlText;
		dataGridViewCellStyle6.SelectionBackColor = System.Drawing.SystemColors.Highlight;
		dataGridViewCellStyle6.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
		dataGridViewCellStyle6.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
		this._grid.DefaultCellStyle = dataGridViewCellStyle6;
		this._grid.Location = new System.Drawing.Point(251, 385);
		this._grid.Margin = new System.Windows.Forms.Padding(0);
		this._grid.Name = "_grid";
		this._grid.RowHeadersVisible = false;
		this._grid.RowHeadersWidth = 20;
		dataGridViewCellStyle7.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
        dataGridViewCellStyle7.BackColor = System.Drawing.Color.White;
        this._grid.RowsDefaultCellStyle = dataGridViewCellStyle7;
        this._grid.AlternatingRowsDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(235, 243, 255);
        this._grid.RowTemplate.Height = 25;
		this._grid.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.CellSelect;
		this._grid.Size = new System.Drawing.Size(693, 172);
		this._grid.TabIndex = 75;
		this._grid.VirtualMode = true;
		this._grid.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(_grid_CellContentClick);
		this._grid.CellValueNeeded += new System.Windows.Forms.DataGridViewCellValueEventHandler(_grid_CellValueNeeded);
		dataGridViewCellStyle8.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
		dataGridViewCellStyle8.NullValue = "False";
		this._col_Checkbox.DefaultCellStyle = dataGridViewCellStyle8;
		this._col_Checkbox.HeaderText = "Chọn";
		this._col_Checkbox.Name = "_col_Checkbox";
		this._col_Checkbox.Width = 50;
		this._col_Time_Edit.HeaderText = "Ngày chỉnh sửa";
		this._col_Time_Edit.Name = "_col_Time_Edit";
		this._col_Time_Edit.ReadOnly = true;
		this._col_Time_Edit.Width = 150;
		this.cbChecked.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
		//this.cbChecked.BackColor = System.Drawing.SystemColors.ButtonHighlight;
		//this.cbChecked.CheckAlign = System.Drawing.ContentAlignment.MiddleCenter;
		this.cbChecked.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.cbChecked.Location = new System.Drawing.Point(254, 395);
		this.cbChecked.Name = "cbChecked";
		this.cbChecked.Size = new System.Drawing.Size(45, 19);
		this.cbChecked.TabIndex = 77;
		//this.cbChecked.UseVisualStyleBackColor = false;
		this.cbChecked.CheckedChanged += new System.EventHandler(cbChecked_CheckedChanged);
		this.btnDeleteAll.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
		this.btnDeleteAll.ButtonType = global::Controls.Controls.ButtonType.Delete;
		this.btnDeleteAll.Font = new System.Drawing.Font("Microsoft Sans Serif", 11f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.btnDeleteAll.Location = new System.Drawing.Point(420, 567);
		this.btnDeleteAll.Name = "btnDeleteAll";
		this.btnDeleteAll.Padding = new System.Windows.Forms.Padding(0, 0, 5, 0);
		this.btnDeleteAll.Size = new System.Drawing.Size(212, 32);
		this.btnDeleteAll.TabIndex = 78;
		this.btnDeleteAll.Text = "Xóa tất cả dữ liệu bị trùng";
		this.btnDeleteAll.Click += new System.EventHandler(btnDeleteAll_Click);

        this.btnHelp.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
        this.btnHelp.ButtonType = global::Controls.Controls.ButtonType.Help;
        this.btnHelp.Font = new System.Drawing.Font("Microsoft Sans Serif", 11f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
        this.btnHelp.Location = new System.Drawing.Point(637, 567);
        this.btnHelp.Name = "btnDeleteAll";
        this.btnHelp.Padding = new System.Windows.Forms.Padding(0, 0, 5, 0);
        this.btnHelp.Size = new System.Drawing.Size(115, 32);
        this.btnHelp.TabIndex = 78;
        this.btnHelp.Text = "Hướng dẫn";
        this.btnHelp.Click += new System.EventHandler(btnHelp_Click);

        this._clientGrid.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this._clientGrid.CellDoubleClick = null;
		this._clientGrid.Location = new System.Drawing.Point(251, 35);
		this._clientGrid.Name = "_clientGrid";
		this._clientGrid.ShowCheckBox = true;
		this._clientGrid.Size = new System.Drawing.Size(693, 328);
		this._clientGrid.TabIndex = 74;
		this.lbStatus.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.lbStatus.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.lbStatus.ForeColor = System.Drawing.SystemColors.ControlDarkDark;
		this.lbStatus.Location = new System.Drawing.Point(251, 365);
		this.lbStatus.Name = "lbStatus";
		this.lbStatus.Size = new System.Drawing.Size(422, 20);
		this.lbStatus.TabIndex = 79;
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
		base.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
		base.ClientSize = new System.Drawing.Size(957, 611);
		base.BackColor = Color.FromArgb(243, 249, 255);
        base.Controls.Add(this.lbStatus);
		base.Controls.Add(this.btnDeleteAll);
		base.Controls.Add(this.cbChecked);
		base.Controls.Add(this._grid);
		base.Controls.Add(this._clientGrid);
		base.Controls.Add(this.txtConditionFilter);
		base.Controls.Add(this.gridConditions);
		base.Controls.Add(this._btDelete);
		base.Controls.Add(this._btClose);
        base.Controls.Add(this.btnHelp);
        base.Name = "F_Client_ClearDouble";
		this.Text = "Tra cứu thông tin khách hàng trùng lặp thông tin";
		base.Load += new System.EventHandler(F_Client_ClearDouble_Load);
		base.Shown += new System.EventHandler(F_Client_ClearDouble_Shown);
		((System.ComponentModel.ISupportInitialize)this.gridConditions).EndInit();
		((System.ComponentModel.ISupportInitialize)this._grid).EndInit();
		base.ResumeLayout(false);
		base.PerformLayout();
	}
}
