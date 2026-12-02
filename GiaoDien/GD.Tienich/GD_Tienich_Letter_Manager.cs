using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using Controls.Controls;
using Controls.Forms;
using Ninject;
using Ninject.Parameters;
using Models.Helpers;
using Models.Interfaces.Core;
using Models.Interfaces.Utility;
using Models.Models.Utility;
using Models.ResourceFiles.Messages;
using Models.ResourceFiles.Utility;
using Sunny.UI;

namespace GD.Tienich;

public class GD_Tienich_Letter_Manager : BaseForm
{
	private bool _changed;

	private IUtilityLetterBusiness _business;

	private IContainer components;

	private Grid5491 _grid;

	private Button_5491 _btClose;

	private Button_5491 _btDelete;

	private Button_5491 _btEdit;

	private Button_5491 _btAdd;

	private DataGridViewTextBoxColumn _col_Title;

	private DataGridViewTextBoxColumn _col_File;

	private DataGridViewCheckBoxColumn _col_Show;

	private DataGridViewTextBoxColumn _col_Position;

	public Action Callback { get; set; }

	public GD_Tienich_Letter_Manager(IUtilityLetterBusiness business)
	{
		InitializeComponent();
		_business = business;
	}

	private void F_Utility_Letter_Manager_Load(object sender, EventArgs e)
	{
		_business.Init(this);
		LoadData();
	}

	private void _btAdd_Click(object sender, EventArgs e)
	{
		GD_Tienich_Letter_Manager_Add f_Utility_Letter_Manager_Add = MauBieuIoc.Kernel.Get<GD_Tienich_Letter_Manager_Add>(new IParameter[0]);
		f_Utility_Letter_Manager_Add.Init(_grid.GetNextPosition());
		f_Utility_Letter_Manager_Add.SuccessCallBackHanlder = delegate
		{
			LoadData();
			_changed = true;
		};
		f_Utility_Letter_Manager_Add.ShowDialog();
	}

	private void _btDelete_Click(object sender, EventArgs e)
	{
		List<LetterListItemModel> selectedRows = _grid.GetSelectedRows<LetterListItemModel>();
		if (selectedRows != null)
		{
			if (ShowConfirm(Res_Warning.DeleteMessage) == DialogResult.Yes)
			{
				_business.DeleteLetter(FormCore.User, selectedRows, delegate
				{
					LoadData();
					_changed = true;
				});
			}
		}
		else
		{
			ShowMessage(UtilityRes.NoItemSelected);
		}
	}

	private void _btEdit_Click(object sender, EventArgs e)
	{
		EditData();
	}

	private void _grid_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
	{
		EditData();
	}

	private void _btClose_Click(object sender, EventArgs e)
	{
		Close();
	}

	private void F_FormClosed(object sender, FormClosedEventArgs e)
	{
		if (_changed && Callback != null)
		{
			Callback();
		}
	}

	private void LoadData()
	{
		_grid.ClearRows();
		ILoading loading = MauBieuIoc.Kernel.Get<ILoading>(new IParameter[0]).Init(this);
		loading.DoWork += delegate(object loadingSender, DoWorkEventArgs eLoading)
		{
			eLoading.Result = _business.GetLetters(FormCore.User);
		};
		loading.RunWorkerCompleted += delegate(object loadingSender, RunWorkerCompletedEventArgs eLoading)
		{
			foreach (LetterListItemModel item in eLoading.Result as List<LetterListItemModel>)
			{
				DataGridViewRow dataGridViewRow = _grid.AddRow(item);
				dataGridViewRow.Cells[_col_Title.Index].Value = item.Title;
				dataGridViewRow.Cells[_col_File.Index].Value = item.FileName;
				dataGridViewRow.Cells[_col_Show.Index].Value = item.Show;
				dataGridViewRow.Cells[_col_Position.Index].Value = item.Position;
			}
		};
		loading.RunWorkerAsync();
	}

	private void EditData()
	{
		LetterListItemModel selectedRow = _grid.GetSelectedRow<LetterListItemModel>();
		if (selectedRow != null)
		{
			GD_Tienich_Letter_Manager_Edit f_Utility_Letter_Manager_Edit = MauBieuIoc.Kernel.Get<GD_Tienich_Letter_Manager_Edit>(new IParameter[0]);
			f_Utility_Letter_Manager_Edit.Init(selectedRow.Id);
			f_Utility_Letter_Manager_Edit.SuccessCallBackHanlder = delegate
			{
				LoadData();
				_changed = true;
			};
			f_Utility_Letter_Manager_Edit.ShowDialog();
		}
		else
		{
			ShowMessage(UtilityRes.NoItemSelected);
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
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(GD.Tienich.GD_Tienich_Letter_Manager));
		this._grid = new Controls.Controls.Grid5491();
		this._btClose = new Controls.Controls.Button_5491();
		this._btDelete = new Controls.Controls.Button_5491();
		this._btEdit = new Controls.Controls.Button_5491();
		this._btAdd = new Controls.Controls.Button_5491();
		this._col_Title = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this._col_File = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this._col_Show = new System.Windows.Forms.DataGridViewCheckBoxColumn();
		this._col_Position = new System.Windows.Forms.DataGridViewTextBoxColumn();
		((System.ComponentModel.ISupportInitialize)this._grid).BeginInit();
		base.SuspendLayout();
		this._grid.AllowUserToAddRows = false;
		this._grid.AllowUserToDeleteRows = false;
		this._grid.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this._grid.AutoSizeRowsMode = System.Windows.Forms.DataGridViewAutoSizeRowsMode.AllCells;
		this._grid.BackgroundColor = System.Drawing.Color.White;
		dataGridViewCellStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle.BackColor = System.Drawing.SystemColors.Control;
		dataGridViewCellStyle.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle.ForeColor = System.Drawing.SystemColors.WindowText;
		dataGridViewCellStyle.SelectionBackColor = System.Drawing.SystemColors.Highlight;
		dataGridViewCellStyle.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
		dataGridViewCellStyle.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
		this._grid.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle;
		this._grid.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		this._grid.Columns.AddRange(this._col_Title, this._col_File, this._col_Show, this._col_Position);
		dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.Window;
		dataGridViewCellStyle2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.ControlText;
		dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
		dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
		dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
		this._grid.DefaultCellStyle = dataGridViewCellStyle2;
		this._grid.Location = new System.Drawing.Point(11, 40);
		this._grid.Margin = new System.Windows.Forms.Padding(2);
		this._grid.Name = "_grid";
		this._grid.ReadOnly = true;
		dataGridViewCellStyle3.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._grid.RowsDefaultCellStyle = dataGridViewCellStyle3;
		this._grid.RowTemplate.Height = 25;
		this._grid.Size = new System.Drawing.Size(931, 426);
		this._grid.TabIndex = 10;
		this._grid.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(_grid_CellDoubleClick);
		this._btClose.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
		this._btClose.ButtonType = global::Controls.Controls.ButtonType.Close;
		this._btClose.DialogResult = System.Windows.Forms.DialogResult.Cancel;
		this._btClose.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._btClose.Text = "Đón&g";
		this._btClose.Location = new System.Drawing.Point(856, 474);
		this._btClose.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
		this._btClose.Name = "_btClose";
		this._btClose.Size = new System.Drawing.Size(86, 32);
		this._btClose.TabIndex = 6;
		this._btClose.Click += new System.EventHandler(_btClose_Click);
		this._btDelete.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
		this._btDelete.ButtonType = global::Controls.Controls.ButtonType.Delete;
		this._btDelete.DialogResult = System.Windows.Forms.DialogResult.None;
		this._btDelete.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._btDelete.Text = "&Xóa";
		this._btDelete.Location = new System.Drawing.Point(189, 474);
		this._btDelete.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
		this._btDelete.Name = "_btDelete";
		this._btDelete.Size = new System.Drawing.Size(79, 32);
		this._btDelete.TabIndex = 7;
		this._btDelete.Click += new System.EventHandler(_btDelete_Click);
		this._btEdit.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
		this._btEdit.ButtonType = global::Controls.Controls.ButtonType.Edit;
		this._btEdit.DialogResult = System.Windows.Forms.DialogResult.None;
		this._btEdit.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._btEdit.Text = "&Sửa";
		this._btEdit.Location = new System.Drawing.Point(104, 474);
		this._btEdit.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
		this._btEdit.Name = "_btEdit";
		this._btEdit.Size = new System.Drawing.Size(77, 32);
		this._btEdit.TabIndex = 8;
		this._btEdit.Click += new System.EventHandler(_btEdit_Click);
		this._btAdd.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
		this._btAdd.ButtonType = global::Controls.Controls.ButtonType.Add;
		this._btAdd.DialogResult = System.Windows.Forms.DialogResult.None;
		this._btAdd.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._btAdd.Text = "&Thêm";
		this._btAdd.Location = new System.Drawing.Point(11, 474);
		this._btAdd.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
		this._btAdd.Name = "_btAdd";
		this._btAdd.Size = new System.Drawing.Size(85, 32);
		this._btAdd.TabIndex = 9;
		this._btAdd.Click += new System.EventHandler(_btAdd_Click);
		this._col_Title.HeaderText = "Tên mẫu biểu";
		this._col_Title.Name = "_col_Title";
		this._col_Title.ReadOnly = true;
		this._col_Title.Width = 300;
		this._col_File.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
		this._col_File.HeaderText = "Tên biểu mẫu";
		this._col_File.Name = "_col_File";
		this._col_File.ReadOnly = true;
		this._col_Show.HeaderText = "Hiển thị";
		this._col_Show.Name = "_col_Show";
		this._col_Show.ReadOnly = true;
		this._col_Show.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic;
		this._col_Position.HeaderText = "Vị trí";
		this._col_Position.Name = "_col_Position";
		this._col_Position.ReadOnly = true;
		this._col_Position.Width = 88;
		base.AutoScaleDimensions = new System.Drawing.SizeF(6f, 13f);
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		base.ClientSize = new System.Drawing.Size(954, 520);
		base.Controls.Add(this._grid);
		base.Controls.Add(this._btClose);
		base.Controls.Add(this._btDelete);
		base.Controls.Add(this._btEdit);
		base.Controls.Add(this._btAdd);
		base.Name = "F_Utility_Letter_Manager";
		this.Text = "Quản lý Mail Merge";
		base.FormClosed += new System.Windows.Forms.FormClosedEventHandler(F_FormClosed);
		base.Load += new System.EventHandler(F_Utility_Letter_Manager_Load);
		((System.ComponentModel.ISupportInitialize)this._grid).EndInit();
		base.ResumeLayout(false);
	}
}
