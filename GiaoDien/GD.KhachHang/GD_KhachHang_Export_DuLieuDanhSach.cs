using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using Controls.Controls;
using Controls.Forms;
using Models.Interfaces.Client;
using Models.Models.Client;
using Models.Models.Client.Export;

namespace GD.KhachHang;

public class GD_KhachHang_Export_DuLieuDanhSach : BaseForm
{
	private IClientService _clientService;

	private IContainer components;

	private Grid5491 _attributes;

	private ComboBox_5491 _cbAssetTypes;

	private Grid5491 _selectedAttributes;

	private Button_5491 _btAdd;

	private Button_5491 _btDelete;

	private Button_5491 _btDone;

	private DataGridViewTextBoxColumn col_GroupName;

	private DataGridViewTextBoxColumn _col_SelectedAttribute;

	public Action<List<AssetExportItem>> SelectAssetAttributes { get; set; }

	public GD_KhachHang_Export_DuLieuDanhSach(IClientService clientService)
	{
		InitializeComponent();
		_clientService = clientService;
	}

	private void F_Client_Export_Asset_Load(object sender, EventArgs e)
	{
	}

	private void F_Client_Export_Asset_Shown(object sender, EventArgs e)
	{
		_cbAssetTypes.AddOptional();
		_cbAssetTypes.SetItems(_clientService.GetAssetType(FormCore.User), "Title");
		_cbAssetTypes.SelectedIndexChanged += _cbAssetTypes_SelectedIndexChanged;
		_cbAssetTypes.SelectedIndex = 0;
	}

	private void _cbAssetTypes_SelectedIndexChanged(object sender, EventArgs e)
	{
		LoadData();
	}

	private void _btAdd_Click(object sender, EventArgs e)
	{
		ComboboxAssetTypeModel selected = _cbAssetTypes.GetSelected<ComboboxAssetTypeModel>();
		foreach (ClientAssetAttributeItemListModel selectedRow in _attributes.GetSelectedRows<ClientAssetAttributeItemListModel>())
		{
			if (selectedRow != null)
			{
				AssetExportItem assetExportItem = new AssetExportItem
				{
					Id = selectedRow.Id,
					CategoryId = selected.Id,
					CategoryCode = selected.Code,
					CategoryTitle = selected.Title,
					AttributeTitle = selectedRow.Title,
					Title = selected.Title + " - " + selectedRow.Title
				};
				_selectedAttributes.AddRow(assetExportItem).Cells[_col_SelectedAttribute.Index].Value = assetExportItem.Title;
			}
		}
	}

	private void _btDelete_Click(object sender, EventArgs e)
	{
		if (_selectedAttributes.SelectedCells == null || _selectedAttributes.SelectedCells.Count <= 0)
		{
			return;
		}
		foreach (int item in (from q in (from DataGridViewCell q in _selectedAttributes.SelectedCells
				select q.RowIndex).Distinct()
			orderby q descending
			select q).ToList())
		{
			_selectedAttributes.Rows.RemoveAt(item);
		}
	}

	private void _btDone_Click(object sender, EventArgs e)
	{
		_selectedAttributes.EndEdit();
		List<AssetExportItem> list = new List<AssetExportItem>();
		foreach (DataGridViewRow item in (IEnumerable)_selectedAttributes.Rows)
		{
			list.Add(item.Tag as AssetExportItem);
		}
		SelectAssetAttributes(list);
		Close();
	}

	private void LoadData()
	{
		_attributes.ClearRows();
		ComboboxAssetTypeModel selected = _cbAssetTypes.GetSelected<ComboboxAssetTypeModel>();
		if (selected != null)
		{
			foreach (ClientAssetAttributeItemListModel assetAttribute in _clientService.GetAssetAttributes(FormCore.User, selected.Id))
			{
				_attributes.AddRow(assetAttribute).Cells[col_GroupName.Index].Value = assetAttribute.Title;
			}
		}
		_attributes.ClearSelection();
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
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(GD.KhachHang.GD_KhachHang_Export_DuLieuDanhSach));
		this._attributes = new Controls.Controls.Grid5491();
		this.col_GroupName = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this._cbAssetTypes = new Controls.Controls.ComboBox_5491();
		this._selectedAttributes = new Controls.Controls.Grid5491();
		this._col_SelectedAttribute = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this._btAdd = new Controls.Controls.Button_5491();
		this._btDelete = new Controls.Controls.Button_5491();
		this._btDone = new Controls.Controls.Button_5491();
		((System.ComponentModel.ISupportInitialize)this._attributes).BeginInit();
		((System.ComponentModel.ISupportInitialize)this._selectedAttributes).BeginInit();
		base.SuspendLayout();
		this._attributes.AllowUserToAddRows = false;
		this._attributes.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
		this._attributes.AllowUserToDeleteRows = false;
		this._attributes.AllowUserToResizeColumns = false;
		this._attributes.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
		this._attributes.AutoSizeRowsMode = System.Windows.Forms.DataGridViewAutoSizeRowsMode.AllCells;
		this._attributes.BackgroundColor = System.Drawing.Color.White;
		dataGridViewCellStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle.BackColor = Color.FromArgb(235, 243, 255); //System.Drawing.SystemColors.Control;
		dataGridViewCellStyle.Font = new System.Drawing.Font("Microsoft Sans Serif", 10f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle.ForeColor = System.Drawing.SystemColors.WindowText;
		dataGridViewCellStyle.SelectionBackColor = System.Drawing.SystemColors.Highlight;
		dataGridViewCellStyle.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
		dataGridViewCellStyle.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
		this._attributes.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle;
		this._attributes.Columns.AddRange(this.col_GroupName);
		this._attributes.Location = new System.Drawing.Point(12, 65);
		this._attributes.Name = "_attributes";
		this._attributes.ReadOnly = true;
		dataGridViewCellStyle2.Font = new System.Drawing.Font("Microsoft Sans Serif", 10f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle2.BackColor = System.Drawing.Color.White;
        this._attributes.RowsDefaultCellStyle = dataGridViewCellStyle2;
        this._attributes.AlternatingRowsDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(235, 243, 255);
        this._attributes.RowTemplate.Height = 25;
		this._attributes.Size = new System.Drawing.Size(518, 190);
		this._attributes.TabIndex = 3;
		this.col_GroupName.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
		this.col_GroupName.HeaderText = "Tên dữ liệu trong danh sách";
		this.col_GroupName.Name = "col_GroupName";
		this.col_GroupName.ReadOnly = true;
		//this._cbAssetTypes.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this._cbAssetTypes.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        this._cbAssetTypes.Font = new System.Drawing.Font("Microsoft Sans Serif", 10f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		//this._cbAssetTypes.FormattingEnabled = true;
		this._cbAssetTypes.IsUserChange = false;
		this._cbAssetTypes.Location = new System.Drawing.Point(12, 35);
		this._cbAssetTypes.Name = "_cbAssetTypes";
		this._cbAssetTypes.Optional = "-- Cột dữ liệu xuất --";
		this._cbAssetTypes.Size = new System.Drawing.Size(518, 24);
		this._cbAssetTypes.TabIndex = 32;
		this._selectedAttributes.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
		this._selectedAttributes.AllowUserToAddRows = false;
		this._selectedAttributes.AllowUserToDeleteRows = false;
		this._selectedAttributes.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
		this._selectedAttributes.AutoSizeRowsMode = System.Windows.Forms.DataGridViewAutoSizeRowsMode.AllCells;
		this._selectedAttributes.BackgroundColor = System.Drawing.Color.White;
		dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle3.BackColor = Color.FromArgb(235, 243, 255);//System.Drawing.SystemColors.Control;
        dataGridViewCellStyle3.Font = new System.Drawing.Font("Microsoft Sans Serif", 10f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle3.ForeColor = System.Drawing.SystemColors.WindowText;
		dataGridViewCellStyle3.SelectionBackColor = System.Drawing.SystemColors.Highlight;
		dataGridViewCellStyle3.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
		dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
		this._selectedAttributes.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle3;
		this._selectedAttributes.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		this._selectedAttributes.Columns.AddRange(this._col_SelectedAttribute);
		this._selectedAttributes.Location = new System.Drawing.Point(12, 298);
		this._selectedAttributes.Name = "_selectedAttributes";
		this._selectedAttributes.ReadOnly = true;
		dataGridViewCellStyle4.Font = new System.Drawing.Font("Microsoft Sans Serif", 10f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle4.BackColor = System.Drawing.Color.White;
        this._selectedAttributes.RowsDefaultCellStyle = dataGridViewCellStyle4;
		this._selectedAttributes.RowTemplate.Height = 25;
        this._selectedAttributes.AlternatingRowsDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(235, 243, 255);
        this._selectedAttributes.Size = new System.Drawing.Size(518, 208);
		this._selectedAttributes.TabIndex = 33;
		this._col_SelectedAttribute.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
		this._col_SelectedAttribute.HeaderText = "Tên dữ liệu đã chọn";
		this._col_SelectedAttribute.Name = "_col_SelectedAttribute";
		this._col_SelectedAttribute.ReadOnly = true;
		this._btAdd.Anchor = AnchorStyles.Top | AnchorStyles.Right;
		this._btAdd.ButtonType = global::Controls.Controls.ButtonType.Download;
		this._btAdd.Font = new System.Drawing.Font("Microsoft Sans Serif", 11f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		//this._btAdd.Image = (System.Drawing.Image)resources.GetObject("_btAdd.Image");
		//this._btAdd.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
		this._btAdd.Location = new System.Drawing.Point(444, 260);
		this._btAdd.Name = "_btAdd";
		this._btAdd.Padding = new System.Windows.Forms.Padding(0, 0, 5, 0);
		this._btAdd.Size = new System.Drawing.Size(87, 32);
		this._btAdd.TabIndex = 34;
		this._btAdd.Text = "&Thêm";
		//this._btAdd.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
		//this._btAdd.UseVisualStyleBackColor = true;
		this._btAdd.Click += new System.EventHandler(_btAdd_Click);
		this._btDelete.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        this._btDelete.ButtonType = global::Controls.Controls.ButtonType.Delete;
		this._btDelete.Font = new System.Drawing.Font("Microsoft Sans Serif", 11f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		///this._btDelete.Image = (System.Drawing.Image)resources.GetObject("_btDelete.Image");
		//this._btDelete.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
		this._btDelete.Location = new System.Drawing.Point(358, 260);
		this._btDelete.Name = "_btDelete";
		this._btDelete.Padding = new System.Windows.Forms.Padding(0, 0, 5, 0);
		this._btDelete.Size = new System.Drawing.Size(81, 32);
		this._btDelete.TabIndex = 35;
		this._btDelete.Text = "&Xóa";
		//this._btDelete.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
		//this._btDelete.UseVisualStyleBackColor = true;
		this._btDelete.Click += new System.EventHandler(_btDelete_Click);
		this._btDone.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
		this._btDone.ButtonType = global::Controls.Controls.ButtonType.Done;
		this._btDone.Font = new System.Drawing.Font("Microsoft Sans Serif", 11f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		//this._btDone.Image = (System.Drawing.Image)resources.GetObject("_btDone.Image");
		//this._btDone.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
		this._btDone.Location = new System.Drawing.Point(451, 512);
		this._btDone.Name = "_btDone";
		this._btDone.Padding = new System.Windows.Forms.Padding(0, 0, 5, 0);
		this._btDone.Size = new System.Drawing.Size(80, 32);
		this._btDone.TabIndex = 37;
		this._btDone.Text = "Xong";
		//this._btDone.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
		//this._btDone.UseVisualStyleBackColor = true;
		this._btDone.Click += new System.EventHandler(_btDone_Click);
		base.AutoScaleDimensions = new System.Drawing.SizeF(6f, 13f);
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		base.ClientSize = new System.Drawing.Size(541, 556);
		base.Controls.Add(this._btDone);
		base.Controls.Add(this._btDelete);
		base.Controls.Add(this._btAdd);
		base.Controls.Add(this._selectedAttributes);
		base.Controls.Add(this._cbAssetTypes);
		base.Controls.Add(this._attributes);
		base.Name = "F_Client_Export_Asset";
		this.Text = "Chọn dữ liệu từ danh sách";
		base.Load += new System.EventHandler(F_Client_Export_Asset_Load);
		base.Shown += new System.EventHandler(F_Client_Export_Asset_Shown);
		((System.ComponentModel.ISupportInitialize)this._attributes).EndInit();
		((System.ComponentModel.ISupportInitialize)this._selectedAttributes).EndInit();
		base.ResumeLayout(false);
	}
}
