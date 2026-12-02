using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using Controls.Controls;
using Controls.Forms;
using Controls.Interfaces;
using Ninject;
using Ninject.Parameters;
using Models.Helpers;
using Models.Interfaces.Template;
using Models.Models.Template.ExportModels;
using Models.ResourceFiles.Template;

namespace GD.Template;

public class gd_column_export_list : BaseForm, IManageExportColumnForm
{
	private Action _callback;

	private ITemplateExportBusiness _business;

	private IContainer components;

	private Grid5491 _grid;

	private Button_5491 _btAdd;

	private Button_5491 _btEdit;

	private Button_5491 _btDelete;

	private Button_5491 _btClose;

	private DataGridViewTextBoxColumn col_GroupName;

	private DataGridViewTextBoxColumn col_CountColumn;

	public gd_column_export_list(ITemplateExportBusiness business)
	{
		InitializeComponent();
		_business = business;
	}

	public bool? ShowDialog(Action callback)
	{
		_callback = callback;
		return ShowDialog() == DialogResult.OK;
	}

	private void _Load(object sender, EventArgs e)
	{
		_business.Init(this, FormCore.User);
		_business.ShowMessages = ((FormCore)this).ShowMessage;
		LoadData();
	}

	private void LoadData()
	{
		_grid.ClearRows();
		_business.GetCreatedGroup(delegate(List<ExportCreatedGroupViewModel> list)
		{
			foreach (ExportCreatedGroupViewModel item in list)
			{
				DataGridViewRow dataGridViewRow = _grid.AddRow(item);
				dataGridViewRow.Cells[col_GroupName.Index].Value = item.Title;
				dataGridViewRow.Cells[col_CountColumn.Index].Value = item.CountNumber;
			}
		});
	}

	private void _btAdd_Click(object sender, EventArgs e)
	{
		gd_column_export_managemet_add formAdd = MauBieuIoc.Kernel.Get<gd_column_export_managemet_add>(new IParameter[0]);
		formAdd.Init();
		formAdd.UpdateSuccessHanlder = delegate
		{
			LoadData();
			formAdd.Close();
		};
		formAdd.ShowDialog();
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
		Delete();
	}

	private void _btClose_Click(object sender, EventArgs e)
	{
		Close();
	}

	private void _FormClosed(object sender, FormClosedEventArgs e)
	{
		_callback?.Invoke();
	}

	private void Edit()
	{
		ExportCreatedGroupViewModel selectedRow = _grid.GetSelectedRow<ExportCreatedGroupViewModel>();
		if (selectedRow != null)
		{
			gd_column_export_managemet_edit formEdit = MauBieuIoc.Kernel.Get<gd_column_export_managemet_edit>(new IParameter[0]);
			formEdit.Init(selectedRow.Id);
			formEdit.UpdateSuccessHanlder = delegate
			{
				LoadData();
				formEdit.Close();
			};
			formEdit.ShowDialog();
		}
		else
		{
			ShowMessage(TemplateRes.NoItemSelected);
		}
	}

	private void Delete()
	{
		List<ExportCreatedGroupViewModel> selectedRows = _grid.GetSelectedRows<ExportCreatedGroupViewModel>();
		if (selectedRows.Count > 0)
		{
			if (ShowConfirm(TemplateRes.ConfirmDeleteGroupExportExcel) != DialogResult.Yes)
			{
				return;
			}
			List<Guid> list = new List<Guid>();
			foreach (ExportCreatedGroupViewModel item in selectedRows)
			{
				list.Add(item.Id);
			}
			_business.Delete(list, delegate
			{
				LoadData();
			});
		}
		else
		{
			ShowMessage(TemplateRes.NoItemSelected);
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
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(GD.Template.gd_column_export_list));
		this._grid = new Controls.Controls.Grid5491();
		this.col_GroupName = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this.col_CountColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this._btAdd = new Controls.Controls.Button_5491();
		this._btEdit = new Controls.Controls.Button_5491();
		this._btDelete = new Controls.Controls.Button_5491();
		this._btClose = new Controls.Controls.Button_5491();
		((System.ComponentModel.ISupportInitialize)this._grid).BeginInit();
		base.SuspendLayout();
		this._grid.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right |AnchorStyles.Bottom;
        this._grid.AllowUserToAddRows = false;
		this._grid.AllowUserToDeleteRows = false;
		this._grid.AutoSizeRowsMode = System.Windows.Forms.DataGridViewAutoSizeRowsMode.AllCells;
		this._grid.BackgroundColor = System.Drawing.Color.White;
		dataGridViewCellStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle.BackColor = Color.FromArgb(235, 243, 255); //System.Drawing.SystemColors.Control;
		dataGridViewCellStyle.Font = new System.Drawing.Font("Microsoft Sans Serif", 10f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle.ForeColor = System.Drawing.SystemColors.WindowText;
		dataGridViewCellStyle.SelectionBackColor = System.Drawing.SystemColors.Highlight;
		dataGridViewCellStyle.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
		dataGridViewCellStyle.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
		this._grid.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle;
		this._grid.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		this._grid.Columns.AddRange(this.col_GroupName, this.col_CountColumn);
		this._grid.Location = new System.Drawing.Point(13, 36);
		this._grid.Name = "_grid";
		this._grid.ReadOnly = true;
		dataGridViewCellStyle2.Font = new System.Drawing.Font("Microsoft Sans Serif", 10f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle2.BackColor = System.Drawing.Color.White;
        this._grid.RowsDefaultCellStyle = dataGridViewCellStyle2;
        this._grid.AlternatingRowsDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(235, 243, 255);
        this._grid.RowTemplate.Height = 25;
		this._grid.Size = new System.Drawing.Size(527, 272);
		this._grid.TabIndex = 1;
		this._grid.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(_grid_CellDoubleClick);
		this.col_GroupName.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
		this.col_GroupName.HeaderText = "Tên nhóm";
		this.col_GroupName.Name = "col_GroupName";
		this.col_GroupName.ReadOnly = true;
		this.col_CountColumn.HeaderText = "Số lượng cột";
		this.col_CountColumn.Name = "col_CountColumn";
		this.col_CountColumn.ReadOnly = true;
		this.col_CountColumn.Width = 156;
        this._btAdd.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
        this._btAdd.ButtonType = global::Controls.Controls.ButtonType.Add;
		this._btAdd.DialogResult = System.Windows.Forms.DialogResult.None;
		//this._btAdd.Image = (System.Drawing.Image)resources.GetObject("_btAdd.Image");
		this._btAdd.Text = "&Thêm";
		this._btAdd.Location = new System.Drawing.Point(12, 315);
		this._btAdd.Name = "_btAdd";
		this._btAdd.Size = new System.Drawing.Size(87, 32);
		this._btAdd.TabIndex = 2;
		//this._btAdd.UseVisualStyleBackColor = true;
		this._btAdd.Click += new System.EventHandler(_btAdd_Click);
		this._btEdit.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
		this._btEdit.ButtonType = global::Controls.Controls.ButtonType.Edit;
		this._btEdit.DialogResult = System.Windows.Forms.DialogResult.None;
		//this._btEdit.Image = (System.Drawing.Image)resources.GetObject("_btEdit.Image");
		this._btEdit.Text = "&Sửa";
		this._btEdit.Location = new System.Drawing.Point(105, 315);
		this._btEdit.Name = "_btEdit";
		this._btEdit.Size = new System.Drawing.Size(80, 32);
		this._btEdit.TabIndex = 3;
		//this._btEdit.UseVisualStyleBackColor = true;
		this._btEdit.Click += new System.EventHandler(_btEdit_Click);
		this._btDelete.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
        this._btDelete.ButtonType = global::Controls.Controls.ButtonType.Delete;
		this._btDelete.DialogResult = System.Windows.Forms.DialogResult.None;
		//this._btDelete.Image = (System.Drawing.Image)resources.GetObject("_btDelete.Image");
		this._btDelete.Text = "&Xóa";
		this._btDelete.Location = new System.Drawing.Point(191, 315);
		this._btDelete.Name = "_btDelete";
		this._btDelete.Size = new System.Drawing.Size(81, 32);
		this._btDelete.TabIndex = 4;
		//this._btDelete.UseVisualStyleBackColor = true;
		this._btDelete.Click += new System.EventHandler(_btDelete_Click);
		this._btClose.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
        this._btClose.ButtonType = global::Controls.Controls.ButtonType.Close;
		this._btClose.DialogResult = System.Windows.Forms.DialogResult.None;
		//this._btClose.Image = (System.Drawing.Image)resources.GetObject("_btClose.Image");
		this._btClose.Text = "Đón&g";
		this._btClose.Location = new System.Drawing.Point(456, 315);
		this._btClose.Name = "_btClose";
		this._btClose.Size = new System.Drawing.Size(85, 32);
		this._btClose.TabIndex = 5;
		//this._btClose.UseVisualStyleBackColor = true;
		this._btClose.Click += new System.EventHandler(_btClose_Click);
		base.AutoScaleDimensions = new System.Drawing.SizeF(6f, 13f);
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		base.ClientSize = new System.Drawing.Size(556, 358);
		base.Controls.Add(this._btClose);
		base.Controls.Add(this._btDelete);
		base.Controls.Add(this._btEdit);
		base.Controls.Add(this._btAdd);
		base.Controls.Add(this._grid);
		base.Name = "f_column_export_list";
		this.Text = "Quản lý cột xuất dữ liệu";
		base.FormClosed += new System.Windows.Forms.FormClosedEventHandler(_FormClosed);
		base.Load += new System.EventHandler(_Load);
		((System.ComponentModel.ISupportInitialize)this._grid).EndInit();
		base.ResumeLayout(false);
	}
}
