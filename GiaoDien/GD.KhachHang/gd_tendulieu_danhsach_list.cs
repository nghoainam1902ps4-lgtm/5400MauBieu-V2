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
using Models.ResourceFiles.Client;
using Models.ResourceFiles.Messages;
using Sunny.UI;

namespace GD.KhachHang;

public class gd_tendulieu_danhsach_list : BaseForm
{
	private IClientService _clientService;

	private Guid _assetCategoryId;

	private IContainer components;

	private ComboBox_5491 _cbAssetList;

	private Grid5491 _grid;

	private Button_5491 _btEdit;

	private Button_5491 _btDelete;

	private Button_5491 _btClose;

	private DataGridViewTextBoxColumn Col_Attribute_Name;

	private DataGridViewTextBoxColumn Col_Count_Profile_Used;

	public gd_tendulieu_danhsach_list(IClientService clientService)
	{
		InitializeComponent();
		_clientService = clientService;
	}

	public void Init(Guid assetCategoryId)
	{
		_assetCategoryId = assetCategoryId;
	}

	private void f_attribute_asset_list_Load(object sender, EventArgs e)
	{
		_cbAssetList.AddOptional();
		_cbAssetList.DataSource = _clientService.GetAssetType(FormCore.User);
		_cbAssetList.SelectedValue = _assetCategoryId;
	}

	private void _cbAssetList_SelectedIndexChanged(object sender, EventArgs e)
	{
		LoadData();
	}

	private void _btEdit_Click(object sender, EventArgs e)
	{
		Edit();
	}

	private void _grid_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
	{
		Edit();
	}

	private void _btDelete_Click(object sender, EventArgs e)
	{
		List<ClientAssetAttributeItemListModel> selectedRows = _grid.GetSelectedRows<ClientAssetAttributeItemListModel>();
		if (selectedRows == null)
		{
            this.ShowErrorDialog(Res_Warning.ErrorTitle, Res_Messages.NoDataSelected, UIStyle.Red, true, 3000);
        }
		//else if (ShowConfirm(ClientRes.ConfirmDeleteAssetAttribute) == DialogResult.Yes)

		 else if (this.ShowAskDialog(Res_Warning.ConfirmTitle, ClientRes.ConfirmDeleteAssetAttribute, UIStyle.Orange, false))
				{
					List<Guid> ids = selectedRows.Select((ClientAssetAttributeItemListModel m) => m.Id).ToList();
					_clientService.DeleteAssetAttribute(FormCore.User, ids);
					this.ShowSuccessTip(Res_Messages.DeleteSuccess);
					LoadData();
				}
	}

	private void _btClose_Click(object sender, EventArgs e)
	{
		Close();
	}

	private void LoadData()
	{
		_grid.ClearRows();
		ComboboxAssetTypeModel selected = _cbAssetList.GetSelected<ComboboxAssetTypeModel>();
		if (selected != null)
		{
			foreach (ClientAssetAttributeItemListModel assetAttribute in _clientService.GetAssetAttributes(FormCore.User, selected.Id))
			{
				DataGridViewRow dataGridViewRow = _grid.AddRow(assetAttribute);
				dataGridViewRow.Cells[Col_Attribute_Name.Index].Value = assetAttribute.Title;
				dataGridViewRow.Cells[Col_Count_Profile_Used.Index].Value = assetAttribute.Total;
			}
		}
		_grid.ClearSelection();
	}

	private void Edit()
	{
		ClientAssetAttributeItemListModel selectedRow = _grid.GetSelectedRow<ClientAssetAttributeItemListModel>();
		if (selectedRow == null)
		{
			this.ShowWarningTip("Bạn chưa chọn Tên Dữ Liệu nào!");
			return;
		}
		gd_tendulieu_danhsach_edit obj = MauBieuIoc.Kernel.Get<gd_tendulieu_danhsach_edit>(new IParameter[0]);
		obj.Init(selectedRow.Id);
		obj.SuccessEventHandler = delegate
		{
			LoadData();
		};
		obj.Show();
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
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle = new System.Windows.Forms.DataGridViewCellStyle();
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(GD.KhachHang.gd_tendulieu_danhsach_list));
		this._cbAssetList = new Controls.Controls.ComboBox_5491();
		this._grid = new Controls.Controls.Grid5491();
		this.Col_Attribute_Name = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this.Col_Count_Profile_Used = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this._btEdit = new Controls.Controls.Button_5491();
		this._btDelete = new Controls.Controls.Button_5491();
		this._btClose = new Controls.Controls.Button_5491();
		((System.ComponentModel.ISupportInitialize)this._grid).BeginInit();
		base.SuspendLayout();
		this._cbAssetList.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
        this._cbAssetList.DisplayMember = "Title";
		//this._cbAssetList.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this._cbAssetList.Enabled = true;
		this._cbAssetList.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		//this._cbAssetList.FormattingEnabled = true;
		this._cbAssetList.IsUserChange = false;
		this._cbAssetList.Location = new System.Drawing.Point(13, 37);
		this._cbAssetList.Name = "_cbAssetList";
		this._cbAssetList.Optional = "-- Loại danh sách --";
		this._cbAssetList.Size = new System.Drawing.Size(824, 28);
		this._cbAssetList.TabIndex = 0;
		this._cbAssetList.ValueMember = "Id";
		this._cbAssetList.SelectedIndexChanged += new System.EventHandler(_cbAssetList_SelectedIndexChanged);
		this._grid.AllowUserToAddRows = false;
		this._grid.AllowUserToDeleteRows = false;
		this._grid.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
        this._grid.AutoSizeRowsMode = System.Windows.Forms.DataGridViewAutoSizeRowsMode.AllCells;
		this._grid.BackgroundColor = System.Drawing.Color.White;
		dataGridViewCellStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle.BackColor = Color.FromArgb(235, 243, 255);
        dataGridViewCellStyle.Font = new System.Drawing.Font("Microsoft Sans Serif", 10f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle.ForeColor = System.Drawing.SystemColors.WindowText;
		dataGridViewCellStyle.SelectionBackColor = System.Drawing.SystemColors.Highlight;
		dataGridViewCellStyle.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
		dataGridViewCellStyle.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
		this._grid.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle;
		this._grid.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		this._grid.Columns.AddRange(this.Col_Attribute_Name, this.Col_Count_Profile_Used);
		this._grid.Location = new System.Drawing.Point(13, 75);
		this._grid.Name = "_grid";
		this._grid.ReadOnly = true;
		dataGridViewCellStyle2.Font = new System.Drawing.Font("Microsoft Sans Serif", 10f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle2.BackColor = System.Drawing.Color.White;
        this._grid.RowsDefaultCellStyle = dataGridViewCellStyle2;
        this._grid.AlternatingRowsDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(235, 243, 255);
        this._grid.RowTemplate.Height = 25;
		this._grid.Size = new System.Drawing.Size(824, 480);
		this._grid.TabIndex = 1;
		this._grid.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(_grid_CellDoubleClick);
		this.Col_Attribute_Name.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
		this.Col_Attribute_Name.FillWeight = 102.4092f;
		this.Col_Attribute_Name.HeaderText = "Tên dữ liệu";
		this.Col_Attribute_Name.Name = "Col_Attribute_Name";
		this.Col_Attribute_Name.ReadOnly = true;
		this.Col_Count_Profile_Used.HeaderText = "Số hồ sơ đang dùng";
		this.Col_Count_Profile_Used.Name = "Col_Count_Profile_Used";
		this.Col_Count_Profile_Used.ReadOnly = true;
		this.Col_Count_Profile_Used.Width = 200;
		this._btEdit.Anchor = System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Bottom;
		this._btEdit.ButtonType = global::Controls.Controls.ButtonType.Edit;
		this._btEdit.Font = new System.Drawing.Font("Microsoft Sans Serif", 11f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._btEdit.Location = new System.Drawing.Point(12, 538);
		this._btEdit.Name = "_btEdit";
		this._btEdit.Padding = new System.Windows.Forms.Padding(0, 0, 5, 0);
		this._btEdit.Size = new System.Drawing.Size(76, 32);
		this._btEdit.TabIndex = 2;
		this._btEdit.Text = "&Sửa";
		this._btEdit.Click += new System.EventHandler(_btEdit_Click);
		this._btDelete.Anchor = System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Bottom;
        this._btDelete.ButtonType = global::Controls.Controls.ButtonType.Delete;
		this._btDelete.Font = new System.Drawing.Font("Microsoft Sans Serif", 11f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._btDelete.Location = new System.Drawing.Point(94, 538);
		this._btDelete.Name = "_btDelete";
		this._btDelete.Padding = new System.Windows.Forms.Padding(0, 0, 5, 0);
		this._btDelete.Size = new System.Drawing.Size(76, 32);
		this._btDelete.TabIndex = 3;
		this._btDelete.Text = "&Xóa";
		this._btDelete.Click += new System.EventHandler(_btDelete_Click);
		this._btClose.Anchor = System.Windows.Forms.AnchorStyles.Right | System.Windows.Forms.AnchorStyles.Bottom;
        this._btClose.ButtonType = global::Controls.Controls.ButtonType.Close;
		this._btClose.Font = new System.Drawing.Font("Microsoft Sans Serif", 11f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._btClose.Location = new System.Drawing.Point(752, 538);
		this._btClose.Name = "_btClose";
		this._btClose.Padding = new System.Windows.Forms.Padding(0, 0, 5, 0);
		this._btClose.Size = new System.Drawing.Size(85, 32);
		this._btClose.TabIndex = 4;
		this._btClose.Text = "Đón&g";
		this._btClose.Click += new System.EventHandler(_btClose_Click);
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
		base.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
		base.ClientSize = new System.Drawing.Size(849, 582);
		base.Controls.Add(this._btClose);
		base.Controls.Add(this._btDelete);
		base.Controls.Add(this._btEdit);
		base.Controls.Add(this._grid);
		base.Controls.Add(this._cbAssetList);
		base.Name = "f_attribute_asset_list";
		this.Text = "Quản lý dữ liệu danh sách";
		base.Load += new System.EventHandler(f_attribute_asset_list_Load);
		((System.ComponentModel.ISupportInitialize)this._grid).EndInit();
		base.ResumeLayout(false);
	}
}
