using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using Controls.Controls;
using Controls.Forms;
using GD.KhachHang;
using Ninject;
using Ninject.Parameters;
using Models.Enums;
using Models.Helpers;
using Models.Interfaces.Core;
using Models.Interfaces.Template;
using Models.Models.Core;
using Models.Models.Main.ApcFree;
using Models.Models.Template;
using Models.ResourceFiles.Messages;
using Models.ResourceFiles.Template;
using Sunny.UI;

namespace GD.Template;

public class gd_Template_DanhSach_LoaiDS_manage : BaseForm
{
	private ITemplateAssetService _assetService;

	private IContainer components;

	private Button_5491 _btAdd;

	private Button_5491 _btDelete;

	private Button_5491 _btClose;

	private Button_5491 _btEdit;

	private Grid5491 _grid;

	private DataGridViewTextBoxColumn _col_Title;

	private DataGridViewTextBoxColumn _col_Code;

	private DataGridViewTextBoxColumn _col_Using;

	private DataGridViewTextBoxColumn _col_Position;

	private Button_5491 _btView;

	public gd_Template_DanhSach_LoaiDS_manage(ITemplateAssetService assetService)
	{
		InitializeComponent();
		_assetService = assetService;
	}

	private void f_template_asset_categories_Load(object sender, EventArgs e)
	{
		LoadData();
	}

	private void _btView_Click(object sender, EventArgs e)
	{
		AssetCategoryListItemModel selectedRow = _grid.GetSelectedRow<AssetCategoryListItemModel>();
		if (selectedRow != null)
		{
			_ = selectedRow.Id;
			gd_tendulieu_danhsach_list f_attribute_asset_list = MauBieuIoc.Kernel.Get<gd_tendulieu_danhsach_list>(new IParameter[0]);
			f_attribute_asset_list.Init(selectedRow.Id);
			f_attribute_asset_list.Show();
		}
	}

	private void _btAdd_Click(object sender, EventArgs e)
	{
		gd_Template_DanhSach_LoaiDS_add obj = MauBieuIoc.Kernel.Get<gd_Template_DanhSach_LoaiDS_add>(new IParameter[0]);
		obj.Init(_grid.GetNextPosition());
		obj.SuccessCallBack = delegate
		{
			LoadData();
		};
		obj.ShowDialog();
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
		List<AssetCategoryListItemModel> selectedRows = _grid.GetSelectedRows<AssetCategoryListItemModel>();
		if (selectedRows != null && selectedRows.Count > 0)
		{
			//if (MessageBox.Show(, Res_Warning.DeleteTitle, MessageBoxButtons.YesNo) != DialogResult.Yes)
                if (!this.ShowAskDialog(Res_Warning.ConfirmTitle, Res_Warning.DeleteMessage, UIStyle.Orange, false))
                {
				return;
			}
			ResponseModel responseModel = new ResponseModel();
			foreach (AssetCategoryListItemModel item in selectedRows)
			{
				responseModel = _assetService.DeleteAssetCategory(FormCore.User, item.Id);
				if (responseModel.Status != Status.Success)
				{
					break;
				}
			}
			if (responseModel.Status != Status.Success)
			{
				this.ShowWarningTip(responseModel.Message);
			}
			this.ShowSuccessTip(Res_Messages.DeleteSuccess);
			LoadData();
		}
		else
		{
            this.ShowErrorDialog(Res_Warning.ErrorTitle, TemplateRes.NoItemSelected, UIStyle.Red, true, 3000);
        }
	}

	private void _btClose_Click(object sender, EventArgs e)
	{
		Close();
	}

	private void LoadData()
	{
		_grid.ClearRows();
		ILoading loading = MauBieuIoc.Kernel.Get<ILoading>(new IParameter[0]).Init(this);
		loading.DoWork += delegate(object loadingSender, DoWorkEventArgs eLoading)
		{
			List<AssetCategoryListItemModel> assetCategories = _assetService.GetAssetCategories(FormCore.User);
			eLoading.Result = assetCategories;
		};
		loading.RunWorkerCompleted += delegate(object loadingSender, RunWorkerCompletedEventArgs eLoading)
		{
			foreach (AssetCategoryListItemModel item in eLoading.Result as List<AssetCategoryListItemModel>)
			{
				DataGridViewRow dataGridViewRow = _grid.AddRow(item);
				dataGridViewRow.Cells[_col_Code.Index].Value = item.Code;
				dataGridViewRow.Cells[_col_Title.Index].Value = item.Title;
				dataGridViewRow.Cells[_col_Using.Index].Value = item.UsingTotal;
				dataGridViewRow.Cells[_col_Position.Index].Value = item.Position;
			}
		};
		loading.RunWorkerAsync();
	}

	private void Edit()
	{
		AssetCategoryListItemModel selectedRow = _grid.GetSelectedRow<AssetCategoryListItemModel>();
		if (selectedRow != null)
		{
			gd_Template_DanhSach_LoaiDS_edit obj = MauBieuIoc.Kernel.Get<gd_Template_DanhSach_LoaiDS_edit>(new IParameter[0]);
			obj.Init(selectedRow.Id);
			obj.SuccessCallBack = delegate
			{
				LoadData();
			};
			obj.ShowDialog();
		}
		else
		{
            this.ShowErrorDialog(Res_Warning.ErrorTitle, TemplateRes.NoItemSelected, UIStyle.Red, true, 3000);
        }
	}

	private void View()
	{
		AssetCategoryListItemModel selectedRow = _grid.GetSelectedRow<AssetCategoryListItemModel>();
		if (selectedRow != null)
		{
			gd_Template_DanhSach_LoaiDS_edit obj = MauBieuIoc.Kernel.Get<gd_Template_DanhSach_LoaiDS_edit>(new IParameter[0]);
			obj.Init(selectedRow.Id);
			obj.SuccessCallBack = delegate
			{
				LoadData();
			};
			obj.ShowDialog();
		}
		else
		{
            this.ShowErrorDialog(Res_Warning.ErrorTitle, TemplateRes.NoItemSelected, UIStyle.Red, true, 3000);
        }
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
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(GD.Template.gd_Template_DanhSach_LoaiDS_manage));
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle = new System.Windows.Forms.DataGridViewCellStyle();
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
		this._btAdd = new Controls.Controls.Button_5491();
		this._btDelete = new Controls.Controls.Button_5491();
		this._btClose = new Controls.Controls.Button_5491();
		this._btEdit = new Controls.Controls.Button_5491();
		this._grid = new Controls.Controls.Grid5491();
		this._col_Title = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this._col_Code = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this._col_Using = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this._col_Position = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this._btView = new Controls.Controls.Button_5491();
		((System.ComponentModel.ISupportInitialize)this._grid).BeginInit();
		base.SuspendLayout();
		this._btAdd.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
		this._btAdd.ButtonType = global::Controls.Controls.ButtonType.Add;
		this._btAdd.DialogResult = System.Windows.Forms.DialogResult.None;
		this._btAdd.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._btAdd.Text = "&Thêm";
		this._btAdd.Location = new System.Drawing.Point(106, 431);
		this._btAdd.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
		this._btAdd.Name = "_btAdd";
		this._btAdd.Size = new System.Drawing.Size(85, 32);
		this._btAdd.TabIndex = 1;
		this._btAdd.Click += new System.EventHandler(_btAdd_Click);
		this._btDelete.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
		this._btDelete.ButtonType = global::Controls.Controls.ButtonType.Delete;
		this._btDelete.DialogResult = System.Windows.Forms.DialogResult.None;
		this._btDelete.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._btDelete.Text = "&Xóa";
		this._btDelete.Location = new System.Drawing.Point(288, 431);
		this._btDelete.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
		this._btDelete.Name = "_btDelete";
		this._btDelete.Size = new System.Drawing.Size(78, 32);
		this._btDelete.TabIndex = 1;
		this._btDelete.Click += new System.EventHandler(_btDelete_Click);
		this._btClose.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
		this._btClose.ButtonType = global::Controls.Controls.ButtonType.Close;
		this._btClose.DialogResult = System.Windows.Forms.DialogResult.Cancel;
		this._btClose.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._btClose.Text = "Đón&g";
		this._btClose.Location = new System.Drawing.Point(574, 431);
		this._btClose.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
		this._btClose.Name = "_btClose";
		this._btClose.Size = new System.Drawing.Size(89, 32);
		this._btClose.TabIndex = 1;
		this._btClose.Click += new System.EventHandler(_btClose_Click);
		this._btEdit.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
		this._btEdit.ButtonType = global::Controls.Controls.ButtonType.Edit;
		this._btEdit.DialogResult = System.Windows.Forms.DialogResult.None;
		this._btEdit.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._btEdit.Text = "&Sửa";
		this._btEdit.Location = new System.Drawing.Point(199, 431);
		this._btEdit.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
		this._btEdit.Name = "_btEdit";
		this._btEdit.Size = new System.Drawing.Size(81, 32);
		this._btEdit.TabIndex = 1;
		this._btEdit.Click += new System.EventHandler(_btEdit_Click);
		this._grid.AllowUserToAddRows = false;
		this._grid.AllowUserToDeleteRows = false;
		this._grid.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this._grid.AutoSizeRowsMode = System.Windows.Forms.DataGridViewAutoSizeRowsMode.AllCells;
		this._grid.BackgroundColor = System.Drawing.Color.White;
		dataGridViewCellStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle.BackColor = Color.FromArgb(235, 243, 255);
        dataGridViewCellStyle.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle.ForeColor = System.Drawing.SystemColors.WindowText;
		dataGridViewCellStyle.SelectionBackColor = System.Drawing.SystemColors.Highlight;
		dataGridViewCellStyle.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
		dataGridViewCellStyle.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
		this._grid.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle;
		this._grid.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		this._grid.Columns.AddRange(this._col_Title, this._col_Code, this._col_Using, this._col_Position);
		this._grid.Location = new System.Drawing.Point(12, 35);
		this._grid.Name = "_grid";
		this._grid.ReadOnly = true;
		dataGridViewCellStyle2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
        dataGridViewCellStyle2.BackColor = System.Drawing.Color.White; //
        this._grid.RowsDefaultCellStyle = dataGridViewCellStyle2;
        this._grid.AlternatingRowsDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(235, 243, 255); 
        this._grid.RowTemplate.Height = 25;
		this._grid.Size = new System.Drawing.Size(650, 385);
		this._grid.TabIndex = 2;
		this._grid.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(_grid_CellDoubleClick);
		this._col_Title.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
		this._col_Title.HeaderText = "Tên loại danh sách";
		this._col_Title.Name = "_col_Title";
		this._col_Title.ReadOnly = true;
		this._col_Code.HeaderText = "Mã danh sách";
		this._col_Code.Name = "_col_Code";
		this._col_Code.ReadOnly = true;
		this._col_Using.HeaderText = "Số hồ sơ đang dùng";
		this._col_Using.Name = "_col_Using";
		this._col_Using.ReadOnly = true;
		this._col_Using.Width = 150;
		this._col_Position.HeaderText = "Vị trí";
		this._col_Position.Name = "_col_Position";
		this._col_Position.ReadOnly = true;
		this._col_Position.Width = 57;
		this._btView.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
		this._btView.ButtonType = global::Controls.Controls.ButtonType.Visibility;
		this._btView.DialogResult = System.Windows.Forms.DialogResult.None;
		this._btView.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._btView.Text = "&Xem";
		this._btView.Location = new System.Drawing.Point(13, 431);
		this._btView.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
		this._btView.Name = "_btView";
		this._btView.Size = new System.Drawing.Size(85, 32);
		this._btView.TabIndex = 3;
		this._btView.Click += new System.EventHandler(_btView_Click);
		base.AcceptButton = this._btAdd;
		base.AutoScaleDimensions = new System.Drawing.SizeF(6f, 13f);
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		base.CancelButton = this._btClose;
		base.ClientSize = new System.Drawing.Size(674, 475);
		base.Controls.Add(this._btView);
		base.Controls.Add(this._grid);
		base.Controls.Add(this._btClose);
		base.Controls.Add(this._btDelete);
		base.Controls.Add(this._btEdit);
		base.Controls.Add(this._btAdd);
		base.Name = "f_template_asset_category_list";
		this.Text = "Cấu hình loại danh sách";
		base.Load += new System.EventHandler(f_template_asset_categories_Load);
		((System.ComponentModel.ISupportInitialize)this._grid).EndInit();
		base.ResumeLayout(false);
	}
}
