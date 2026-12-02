using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using Controls.Controls;
using Controls.Forms;
using Ninject;
using Ninject.Parameters;
using Models.Enums;
using Models.Helpers;
using Models.Interfaces.Info;
using Models.Models.Core;
using Models.Models.User;
using Models.ResourceFiles.Messages;
using Sunny.UI;

namespace GD.Template;

public class gd_Template_Info_ThongtinCN_list : BaseForm
{
	private IInfoService _infoService;

	private IContainer components;

	private Grid5491 _grid;

	private Button_5491 _btClose;

	private Button_5491 btnDelete;

	private Button_5491 btnEdit;

	private Button_5491 btnAdd;

	private DataGridViewTextBoxColumn col_IDX;

	private DataGridViewTextBoxColumn col_Name;

	public Action UpdatedDataFunc { get; set; }

	public Action<int> DeletedDataFunc { get; set; }

	public gd_Template_Info_ThongtinCN_list(IInfoService infoService)
	{
		InitializeComponent();
		_infoService = infoService;
		LoadData();
	}

	private void LoadData()
	{
		List<InfoSiteModel> sites = _infoService.GetSites(FormCore.User);
		_grid.ClearRows();
		foreach (InfoSiteModel item in sites)
		{
			DataGridViewRow dataGridViewRow = _grid.AddRow();
			dataGridViewRow.Cells[col_IDX.Index].Value = item.Id;
			dataGridViewRow.Cells[col_Name.Index].Value = item.Title;
		}
	}

	private void btnAdd_Click(object sender, EventArgs e)
	{
		gd_Template_Info_ThongtinCN_add obj = MauBieuIoc.Kernel.Get<gd_Template_Info_ThongtinCN_add>(new IParameter[0]);
		obj.SuccessCallBack = delegate
		{
			LoadData();
			UpdatedDataFunc?.Invoke();
		};
		obj.Show();
	}

	private void _btClose_Click(object sender, EventArgs e)
	{
		Close();
	}

	private void btnEdit_Click(object sender, EventArgs e)
	{
		DataGridViewCell currentCell = _grid.CurrentCell;
		if (currentCell.RowIndex >= 0 && currentCell.ColumnIndex >= 0)
		{
			int idx = (int)_grid.Rows[currentCell.RowIndex].Cells[col_IDX.Index].Value;
			string title = _grid.Rows[currentCell.RowIndex].Cells[col_Name.Index].Value.ToString();
			gd_Template_Info_ThongtinCN_edit obj = MauBieuIoc.Kernel.Get<gd_Template_Info_ThongtinCN_edit>(new IParameter[0]);
			obj.LoadData(idx, title);
			obj.SuccessCallBack = delegate
			{
				LoadData();
				UpdatedDataFunc?.Invoke();
			};
			obj.Show();
		}
	}

	private void _grid_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
	{
		btnEdit_Click(null, null);
	}

	private void btnDelete_Click(object sender, EventArgs e)
	{
		DataGridViewCell currentCell = _grid.CurrentCell;
		if (currentCell.RowIndex < 0 || currentCell.ColumnIndex < 0)
		{
			return;
		}
		string text = _grid.Rows[currentCell.RowIndex].Cells[col_Name.Index].Value.ToString();
        //if (ShowDeleteConfirm("'" + text + "'") == DialogResult.Yes)
        if (this.ShowAskDialog(Res_Warning.ConfirmTitle, string.Format(Res_Warning.DeleteMessageTheField, "'" + text + "'"), UIStyle.Orange, false))

        {
            int num = (int)_grid.Rows[currentCell.RowIndex].Cells[col_IDX.Index].Value;
			ResponseModel responseModel = _infoService.DeleteSite(FormCore.User, new InfoSiteModel
			{
				Id = num,
				Title = text
			});
			if (responseModel.Status == Status.Success)
			{
				this.ShowSuccessTip(Res_Messages.UpdateSuccess);
                LoadData();
				DeletedDataFunc?.Invoke(num);
			}
			else
			{
				this.ShowErrorDialog(Res_Warning.ErrorTitle, responseModel.Message, UIStyle.Red, true, 3000);

            }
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
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle = new System.Windows.Forms.DataGridViewCellStyle();
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(GD.Template.gd_Template_Info_ThongtinCN_list));
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
		this._grid = new Controls.Controls.Grid5491();
		this._btClose = new Controls.Controls.Button_5491();
		this.btnDelete = new Controls.Controls.Button_5491();
		this.btnEdit = new Controls.Controls.Button_5491();
		this.btnAdd = new Controls.Controls.Button_5491();
		this.col_IDX = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this.col_Name = new System.Windows.Forms.DataGridViewTextBoxColumn();
		((System.ComponentModel.ISupportInitialize)this._grid).BeginInit();
		base.SuspendLayout();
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
		dataGridViewCellStyle.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
		this._grid.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle;
		this._grid.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		this._grid.Columns.AddRange(this.col_IDX, this.col_Name);
		dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.Window;
		dataGridViewCellStyle2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.ControlText;
		dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
		dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
		dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
		this._grid.DefaultCellStyle = dataGridViewCellStyle2;
		this._grid.Location = new System.Drawing.Point(12, 37);
		this._grid.Name = "_grid";
		this._grid.ReadOnly = true;
		dataGridViewCellStyle3.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
		dataGridViewCellStyle3.BackColor = System.Drawing.Color.White;
        this._grid.RowsDefaultCellStyle = dataGridViewCellStyle3;
        this._grid.AlternatingRowsDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(235, 243, 255);
        this._grid.RowTemplate.DefaultCellStyle.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._grid.RowTemplate.Height = 25;
		this._grid.Size = new System.Drawing.Size(691, 357);
		this._grid.TabIndex = 5;
		this._grid.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(_grid_CellDoubleClick);
		this._btClose.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
		this._btClose.ButtonType = global::Controls.Controls.ButtonType.Close;
		this._btClose.DialogResult = System.Windows.Forms.DialogResult.Cancel;
		this._btClose.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._btClose.Location = new System.Drawing.Point(612, 404);
		this._btClose.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
		this._btClose.Name = "_btClose";
		this._btClose.Padding = new System.Windows.Forms.Padding(0, 0, 5, 0);
		this._btClose.Size = new System.Drawing.Size(91, 32);
		this._btClose.TabIndex = 9;
		this._btClose.Text = "Đóng";
		this._btClose.Click += new System.EventHandler(_btClose_Click);
		this.btnDelete.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
		this.btnDelete.ButtonType = global::Controls.Controls.ButtonType.Delete;
		this.btnDelete.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.btnDelete.Location = new System.Drawing.Point(190, 404);
		this.btnDelete.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
		this.btnDelete.Name = "btnDelete";
		this.btnDelete.Padding = new System.Windows.Forms.Padding(0, 0, 5, 0);
		this.btnDelete.Size = new System.Drawing.Size(80, 32);
		this.btnDelete.TabIndex = 8;
		this.btnDelete.Text = "Xóa";
		this.btnDelete.Click += new System.EventHandler(btnDelete_Click);
		this.btnEdit.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
		this.btnEdit.ButtonType = global::Controls.Controls.ButtonType.Edit;
		this.btnEdit.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.btnEdit.Location = new System.Drawing.Point(105, 404);
		this.btnEdit.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
		this.btnEdit.Name = "btnEdit";
		this.btnEdit.Padding = new System.Windows.Forms.Padding(0, 0, 5, 0);
		this.btnEdit.Size = new System.Drawing.Size(77, 32);
		this.btnEdit.TabIndex = 7;
		this.btnEdit.Text = "Sửa";
		this.btnEdit.Click += new System.EventHandler(btnEdit_Click);
		this.btnAdd.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
		this.btnAdd.ButtonType = global::Controls.Controls.ButtonType.Add;
		this.btnAdd.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.btnAdd.Location = new System.Drawing.Point(12, 404);
		this.btnAdd.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
		this.btnAdd.Name = "btnAdd";
		this.btnAdd.Padding = new System.Windows.Forms.Padding(0, 0, 5, 0);
		this.btnAdd.Size = new System.Drawing.Size(85, 32);
		this.btnAdd.TabIndex = 6;
		this.btnAdd.Text = "Thêm";
		this.btnAdd.Click += new System.EventHandler(btnAdd_Click);
		dataGridViewCellStyle4.BackColor = System.Drawing.Color.FromArgb(224, 224, 224);
		this.col_IDX.DefaultCellStyle = dataGridViewCellStyle4;
		this.col_IDX.HeaderText = "ID";
		this.col_IDX.Name = "col_IDX";
		this.col_IDX.ReadOnly = true;
		this.col_IDX.Width = 150;
		this.col_Name.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
		this.col_Name.HeaderText = "Tên chi nhánh, PGD";
		this.col_Name.MinimumWidth = 300;
		this.col_Name.Name = "col_Name";
		this.col_Name.ReadOnly = true;
		base.AutoScaleDimensions = new System.Drawing.SizeF(6f, 13f);
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		base.ClientSize = new System.Drawing.Size(715, 450);
		base.Controls.Add(this._btClose);
		base.Controls.Add(this.btnDelete);
		base.Controls.Add(this.btnEdit);
		base.Controls.Add(this.btnAdd);
		base.Controls.Add(this._grid);
		base.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
		base.MaximizeBox = false;
		base.Name = "f_info_site_list";
		this.Text = "Nhập thông tin chi nhánh - Phòng giao dịch";
		((System.ComponentModel.ISupportInitialize)this._grid).EndInit();
		base.ResumeLayout(false);
	}
}
