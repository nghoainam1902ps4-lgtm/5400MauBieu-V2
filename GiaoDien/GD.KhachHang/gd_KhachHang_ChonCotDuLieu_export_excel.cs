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
using Models.Helpers;
using Models.Interfaces.Client;
using Models.Models.Client.Export;
using Models.ResourceFiles.Core;
using Sunny.UI;

namespace GD.KhachHang;

public class gd_KhachHang_ChonCotDuLieu_export_excel : BaseForm
{
	private List<Guid> _clients;

	private bool _isCheckall;

	private IClientExportBusiness _business;

	private List<AssetExportItem> _assetAttributes;

	public Action<int, int> ReportProcess;

	private IContainer components;

	private Button_5491 _btCheckAll;

	private Button_5491 _btExportExcel;

	private Button_5491 _btClose;

	private CheckedListBox _chlbColumns;

	private ComboBox_5491 _cbColumnExport;

	private Button_5491 _btSetting;

	private UIContextMenuStrip contextMenuStrip;

	private ToolStripMenuItem menuClientAttributesToolStripMenuItem;

	private ToolStripMenuItem menuClientAssetsToolStripMenuItem;

	private string _ClientIdColumnKey => "ID";

	public gd_KhachHang_ChonCotDuLieu_export_excel(IClientExportBusiness business)
	{
		InitializeComponent();
		_business = business;
		_chlbColumns.DisplayMember = "Title";
	}

	public gd_KhachHang_ChonCotDuLieu_export_excel Init(List<Guid> clientIds)
	{
		_clients = clientIds;
		_business.Init(this, FormCore.User);
		return this;
	}

	private void f_column_export_excel_change_Load(object sender, EventArgs e)
	{
		LoadGroups();
	}

	private void _cbColumnExport_SelectedIndexChanged(object sender, EventArgs e)
	{
		_chlbColumns.Items.Clear();
		GroupExportExcelModel selected = _cbColumnExport.GetSelected<GroupExportExcelModel>();
		if (selected == null)
		{
			return;
		}
		_business.GetColumnInGroup(selected.Id, delegate(List<ColumnExportModel> list)
		{
			_chlbColumns.Items.Add(new ColumnExportModel
			{
				Id = Guid.Empty,
				Title = _ClientIdColumnKey
			}, isChecked: true);
			foreach (ColumnExportModel item in list)
			{
				_chlbColumns.Items.Add(item, isChecked: true);
			}
			_isCheckall = true;
		});
	}

	private void _btCheckAll_Click(object sender, EventArgs e)
	{
		_isCheckall = !_isCheckall;
		for (int i = 0; i < _chlbColumns.Items.Count; i++)
		{
			_chlbColumns.SetItemChecked(i, _isCheckall);
		}
	}

	private void _btExportExcel_Click(object sender, EventArgs e)
	{
		List<ColumnExportModel> list = new List<ColumnExportModel>();
		for (int i = 0; i < _chlbColumns.CheckedItems.Count; i++)
		{
			list.Add(_chlbColumns.CheckedItems[i] as ColumnExportModel);
		}
		if (_clients != null && _clients.Count > 0)
		{
			_business.ExportToExcel(list, _assetAttributes, _clients, ReportProcess, delegate
			{
				Close();
			});
		}
	}

	private void _menuClientAttributesToolStripMenuItem_Click(object sender, EventArgs e)
	{
		MauBieuIoc.Kernel.Get<IManageExportColumnForm>(new IParameter[0]).ShowDialog(delegate
		{
			LoadGroups();
		});
	}

	private void _menuClientAssetsToolStripMenuItem_Click(object sender, EventArgs e)
	{
		GD_KhachHang_Export_DuLieuDanhSach f_Client_Export_Asset = MauBieuIoc.Kernel.Get<GD_KhachHang_Export_DuLieuDanhSach>(new IParameter[0]);
		f_Client_Export_Asset.SelectAssetAttributes = delegate(List<AssetExportItem> attributes)
		{
			_assetAttributes = attributes;
		};
		f_Client_Export_Asset.ShowDialog();
	}

	private void _btClose_Click(object sender, EventArgs e)
	{
		Close();
	}

	private void _btSetting_Click(object sender, EventArgs e)
	{
		contextMenuStrip.Show(_btSetting, new Point(_btSetting.Width, 0));
	}

	private void LoadGroups()
	{
		//_cbColumnExport.Items.Clear();
		_cbColumnExport.ClearItems();

        _business.GetGroupExport(delegate(List<GroupExportExcelModel> groups)
		{
			_cbColumnExport.SetItems(groups, "Title");
            //if (_cbColumnExport.Items.Count > 0)
            if (_cbColumnExport.Count > 0)
            {
				_cbColumnExport.SelectedIndex = 0;
			}
		});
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
		this.components = new System.ComponentModel.Container();
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(GD.KhachHang.gd_KhachHang_ChonCotDuLieu_export_excel));
		this._btSetting = new Controls.Controls.Button_5491();
        //this._cbColumnExport = new CBase.Controls.Combobox_Old();
        this._cbColumnExport = new Controls.Controls.ComboBox_5491();
        this._btCheckAll = new Controls.Controls.Button_5491();
		this._btExportExcel = new Controls.Controls.Button_5491();
		this._btClose = new Controls.Controls.Button_5491();
		this._chlbColumns = new System.Windows.Forms.CheckedListBox();
        //this.contextMenuStrip = new System.Windows.Forms.ContextMenuStrip(this.components);
        this.contextMenuStrip = new Sunny.UI.UIContextMenuStrip();
        this.menuClientAttributesToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
		this.menuClientAssetsToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
		this.contextMenuStrip.SuspendLayout();
		base.SuspendLayout();
		this._btSetting.BackgroundImage = (System.Drawing.Image)resources.GetObject("_btSetting.BackgroundImage");
		this._btSetting.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
		this._btSetting.ButtonType = global::Controls.Controls.ButtonType.Setting;
        this._btSetting.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._btSetting.Location = new System.Drawing.Point(11, 35);
		this._btSetting.Name = "_btSetting";
		this._btSetting.Size = new System.Drawing.Size(108, 26);
		this._btSetting.Text = "Cài đặt";
		this._btSetting.TabIndex = 46;
		//this._btSetting.UseVisualStyleBackColor = true;
		this._btSetting.Click += new System.EventHandler(_btSetting_Click);
		//this._cbColumnExport.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this._cbColumnExport.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
		this._cbColumnExport.Font = new System.Drawing.Font("Microsoft Sans Serif", 10f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		//this._cbColumnExport.FormattingEnabled = true;
		this._cbColumnExport.IsUserChange = false;
		this._cbColumnExport.Location = new System.Drawing.Point(126, 37);
		this._cbColumnExport.Name = "_cbColumnExport";
		this._cbColumnExport.Optional = "-- Cột dữ liệu xuất --";
		this._cbColumnExport.Size = new System.Drawing.Size(548, 24);
		this._cbColumnExport.TabIndex = 31;
		this._cbColumnExport.SelectedIndexChanged += new System.EventHandler(_cbColumnExport_SelectedIndexChanged);
		this._btCheckAll.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
		this._btCheckAll.ButtonType = global::Controls.Controls.ButtonType.List;
		this._btCheckAll.Font = new System.Drawing.Font("Microsoft Sans Serif", 11f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._btCheckAll.Location = new System.Drawing.Point(11, 500);
		this._btCheckAll.Name = "_btCheckAll";
		this._btCheckAll.Padding = new System.Windows.Forms.Padding(0, 0, 5, 0);
		this._btCheckAll.Size = new System.Drawing.Size(129, 32);
		this._btCheckAll.TabIndex = 17;
		this._btCheckAll.Text = "&Chọn tất cả";
		//this._btCheckAll.UseVisualStyleBackColor = true;
		this._btCheckAll.Click += new System.EventHandler(_btCheckAll_Click);
		this._btExportExcel.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
		this._btExportExcel.ButtonType = global::Controls.Controls.ButtonType.Excel;
		this._btExportExcel.Font = new System.Drawing.Font("Microsoft Sans Serif", 11f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._btExportExcel.Location = new System.Drawing.Point(465, 500);
		this._btExportExcel.Name = "_btExportExcel";
		this._btExportExcel.Padding = new System.Windows.Forms.Padding(0, 0, 5, 0);
		this._btExportExcel.Size = new System.Drawing.Size(121, 32);
		this._btExportExcel.TabIndex = 16;
		this._btExportExcel.Text = "Xuất excel";
		//this._btExportExcel.UseVisualStyleBackColor = true;
		this._btExportExcel.Click += new System.EventHandler(_btExportExcel_Click);
		this._btClose.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
		this._btClose.ButtonType = global::Controls.Controls.ButtonType.Close;
		this._btClose.Font = new System.Drawing.Font("Microsoft Sans Serif", 11f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._btClose.Location = new System.Drawing.Point(593, 500);
		this._btClose.Name = "_btClose";
		this._btClose.Padding = new System.Windows.Forms.Padding(0, 0, 5, 0);
		this._btClose.Size = new System.Drawing.Size(82, 32);
		this._btClose.TabIndex = 15;
		this._btClose.Text = "Đóng";
		//this._btClose.UseVisualStyleBackColor = true;
		this._btClose.Click += new System.EventHandler(_btClose_Click);
		this._chlbColumns.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this._chlbColumns.CheckOnClick = true;
		this._chlbColumns.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._chlbColumns.Location = new System.Drawing.Point(12, 70);
		this._chlbColumns.Name = "_chlbColumns";
		this._chlbColumns.Size = new System.Drawing.Size(662, 431);
		this._chlbColumns.TabIndex = 18;
		this.contextMenuStrip.Items.AddRange(new System.Windows.Forms.ToolStripItem[2] { this.menuClientAttributesToolStripMenuItem, this.menuClientAssetsToolStripMenuItem });
		this.contextMenuStrip.Name = "contextMenuStrip";
		this.contextMenuStrip.Size = new System.Drawing.Size(219, 48);
		this.menuClientAttributesToolStripMenuItem.Name = "menuClientAttributesToolStripMenuItem";
		this.menuClientAttributesToolStripMenuItem.Size = new System.Drawing.Size(218, 22);
		this.menuClientAttributesToolStripMenuItem.Text = "Quản lý thông tin xuất dữ liệu";
		this.menuClientAttributesToolStripMenuItem.Image = IconsMenu.ic_work;
        this.menuClientAttributesToolStripMenuItem.Click += new System.EventHandler(_menuClientAttributesToolStripMenuItem_Click);
		this.menuClientAssetsToolStripMenuItem.Name = "menuClientAssetsToolStripMenuItem";
		this.menuClientAssetsToolStripMenuItem.Size = new System.Drawing.Size(218, 22);
		this.menuClientAssetsToolStripMenuItem.Text = "Chọn dữ liệu từ danh sách";
		this.menuClientAssetsToolStripMenuItem.Image = IconsMenu.ic_view_list;
        this.menuClientAssetsToolStripMenuItem.Click += new System.EventHandler(_menuClientAssetsToolStripMenuItem_Click);
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
		base.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
		base.ClientSize = new System.Drawing.Size(686, 542);
		base.Controls.Add(this._btSetting);
		base.Controls.Add(this._cbColumnExport);
		base.Controls.Add(this._btCheckAll);
		base.Controls.Add(this._btExportExcel);
		base.Controls.Add(this._btClose);
		base.Controls.Add(this._chlbColumns);
		base.Name = "f_column_export_excel_change";
		this.Text = "Chọn thông tin khách hàng xuất excel";
		base.Load += new System.EventHandler(f_column_export_excel_change_Load);
		this.contextMenuStrip.ResumeLayout(false);
		base.ResumeLayout(false);
	}
}
