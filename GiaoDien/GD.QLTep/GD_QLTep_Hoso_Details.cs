using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using Controls.Controls;
using Controls.Forms;
using Models.Interfaces.FileManager;
using Models.Models.FileManager;

namespace GD.QLTep;

public class GD_QLTep_Hoso_Details : BaseForm
{
	private string _fileId;

	private int _fromFileType;

	private IFileManagerBusiness _fileManagerBusiness;

	private IContainer components;

	private Button_5491 _btClose;

	private Grid5491 grid;

	private DataGridViewTextBoxColumn col_Module;

	private DataGridViewTextBoxColumn col_Group;

	private DataGridViewTextBoxColumn col_Folder;

	private DataGridViewTextBoxColumn col_ButtonName;

	public GD_QLTep_Hoso_Details(IFileManagerBusiness fileManagerBusiness)
	{
		InitializeComponent();
		_fileManagerBusiness = fileManagerBusiness;
	}

	public void Init(string fileId, int fromFileType)
	{
		_fileId = fileId;
		_fromFileType = fromFileType;
		LoadData();
	}

	private void LoadData()
	{
		_fileManagerBusiness.GetButtonInUses(FormCore.User, _fileId, _fromFileType, delegate(List<FileButtonInUseViewModel> response)
		{
			if (response != null)
			{
				grid.Rows.Clear();
				if (response.Count > 0)
				{
					grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.DisplayedCells;
				}
				else
				{
					grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
				}
				response.ForEach(delegate(FileButtonInUseViewModel m)
				{
					int index = grid.Rows.Add();
					DataGridViewRow dataGridViewRow = grid.Rows[index];
					dataGridViewRow.Cells[col_Module.Index].Value = m.ModuleName;
					dataGridViewRow.Cells[col_Group.Index].Value = m.GroupName;
					dataGridViewRow.Cells[col_Folder.Index].Value = m.FolderName;
					dataGridViewRow.Cells[col_ButtonName.Index].Value = m.ButtonName;
				});
				grid.ClearSelection();
			}
		});
	}

	private void _btClose_Click(object sender, EventArgs e)
	{
		Close();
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
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(GD.QLTep.GD_QLTep_Hoso_Details));
		this._btClose = new Controls.Controls.Button_5491();
        //this.grid = new System.Windows.Forms.DataGridView();
        this.grid = new Controls.Controls.Grid5491();
        this.col_Module = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this.col_Group = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this.col_Folder = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this.col_ButtonName = new System.Windows.Forms.DataGridViewTextBoxColumn();
		((System.ComponentModel.ISupportInitialize)this.grid).BeginInit();
		base.SuspendLayout();
		this._btClose.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
		this._btClose.ButtonType = global::Controls.Controls.ButtonType.Close;
		this._btClose.DialogResult = System.Windows.Forms.DialogResult.Cancel;
		//this._btClose.Image = (System.Drawing.Image)resources.GetObject("_btClose.Image");
		this._btClose.Text = "Đón&g";
		this._btClose.Location = new System.Drawing.Point(621, 245);
		this._btClose.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
		this._btClose.Name = "_btClose";
		this._btClose.Size = new System.Drawing.Size(109, 39);
		this._btClose.TabIndex = 4;
		//this._btClose.UseVisualStyleBackColor = true;
		this._btClose.Click += new System.EventHandler(_btClose_Click);
		this.grid.AllowUserToAddRows = false;
		this.grid.AllowUserToDeleteRows = false;
		this.grid.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.grid.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.DisplayedCells;
		this.grid.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		this.grid.Columns.AddRange(this.col_Module, this.col_Group, this.col_Folder, this.col_ButtonName);
		this.grid.Location = new System.Drawing.Point(13, 13);
		this.grid.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
		this.grid.Name = "grid";
		this.grid.ReadOnly = true;
        //this.grid.ColumnHeadersDefaultCellStyle = Color.FromArgb(235, 243, 255);//dataGridViewCellStyle2;
        this.grid.RowsDefaultCellStyle.BackColor = System.Drawing.Color.White;
        this.grid.AlternatingRowsDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(235, 243, 255);
        this.grid.RowHeadersVisible = false;
		this.grid.Size = new System.Drawing.Size(717, 204);
		this.grid.TabIndex = 6;
		this.col_Module.HeaderText = "Menu";
		this.col_Module.Name = "col_Module";
		this.col_Module.ReadOnly = true;
		this.col_Module.Width = 78;
		this.col_Group.HeaderText = "Nhóm hồ sơ";
		this.col_Group.Name = "col_Group";
		this.col_Group.ReadOnly = true;
		this.col_Group.Width = 105;
		this.col_Folder.HeaderText = "Tên hồ sơ";
		this.col_Folder.Name = "col_Folder";
		this.col_Folder.ReadOnly = true;
		this.col_Folder.Width = 93;
		this.col_ButtonName.HeaderText = "Tên Mẫu biểu";
		this.col_ButtonName.Name = "col_ButtonName";
		this.col_ButtonName.ReadOnly = true;
		this.col_ButtonName.Width = 107;
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
		base.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
		base.ClientSize = new System.Drawing.Size(743, 295);
		base.Controls.Add(this.grid);
		base.Controls.Add(this._btClose);
		this.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		base.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
		base.Name = "F_File_Button_Details";
		this.Text = "Mẫu biểu đang dùng - Mẫu biểu chung";
		((System.ComponentModel.ISupportInitialize)this.grid).EndInit();
		base.ResumeLayout(false);
	}
}
