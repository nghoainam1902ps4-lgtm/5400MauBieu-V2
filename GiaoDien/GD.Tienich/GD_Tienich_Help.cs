using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using Controls.Controls;
using Controls.Forms;
using Models.Helpers;
using Models.ResourceFiles.Utility;
using Models.ResourceFiles.Messages;
using Sunny.UI;

namespace GD.Tienich;

public class GD_Tienich_Help : BaseForm
{
	private IContainer components;

	private Button_5491 _btShow;

	private Button_5491 _btClose;

	private Grid5491 _grid;

	private DataGridViewTextBoxColumn _col_FileName;

	public GD_Tienich_Help()
	{
		InitializeComponent();
	}

	private void F_Utility_Help_Load(object sender, EventArgs e)
	{
		DirectoryInfo directoryInfo = new DirectoryInfo(PathHelper.MapPath("HuongDan"));
		if (directoryInfo.Exists)
		{
			string[] source = new string[5] { ".doc", ".docx", ".pdf", ".xlsx", ".xls" };
			FileInfo[] files = directoryInfo.GetFiles();
			foreach (FileInfo fileInfo in files)
			{
				if (source.Contains(fileInfo.Extension))
				{
					_grid.AddRow(fileInfo.FullName).Cells[_col_FileName.Index].Value = fileInfo.Name;
				}
			}
		}
		else
		{
			//ShowMessage();
            this.ShowErrorDialog(Res_Warning.ErrorTitle, UtilityRes.NotFoundFolderHelp, UIStyle.Red, true, 3000);
            Close();
		}
	}

	private void _grid_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
	{
		SelectFile();
	}

	private void _btShow_Click(object sender, EventArgs e)
	{
		SelectFile();
	}

	private void _btClose_Click(object sender, EventArgs e)
	{
		Close();
	}

	private void SelectFile()
	{
		string selectedRow = _grid.GetSelectedRow<string>();
		if (selectedRow == null)
		{
			//ShowMessage();
            this.ShowWarningDialog(Res_Warning.ConfirmTitle, UtilityRes.MustSelectFile, UIStyle.Orange, true, 3000);
        }
		else if (File.Exists(selectedRow))
		{
			Process.Start(selectedRow);
		}
		else
		{
			//ShowMessage();
            this.ShowErrorDialog(Res_Warning.ErrorTitle, UtilityRes.NotFoundFile, UIStyle.Red, true, 3000);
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
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(GD.Tienich.GD_Tienich_Help));
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle = new System.Windows.Forms.DataGridViewCellStyle();
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
		this._btClose = new Controls.Controls.Button_5491();
		this._btShow = new Controls.Controls.Button_5491();
		this._grid = new Controls.Controls.Grid5491();
		this._col_FileName = new System.Windows.Forms.DataGridViewTextBoxColumn();
		((System.ComponentModel.ISupportInitialize)this._grid).BeginInit();
		base.SuspendLayout();
		this._btClose.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
		this._btClose.ButtonType = global::Controls.Controls.ButtonType.Close;
		this._btClose.DialogResult = System.Windows.Forms.DialogResult.None;
		this._btClose.Text = "Đón&g";
		this._btClose.Location = new System.Drawing.Point(446, 349);
		this._btClose.Name = "_btClose";
		this._btClose.Size = new System.Drawing.Size(85, 32);
		this._btClose.TabIndex = 1;
		this._btClose.Click += new System.EventHandler(_btClose_Click);
		this._btShow.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
		this._btShow.ButtonType = global::Controls.Controls.ButtonType.Visibility;
		this._btShow.DialogResult = System.Windows.Forms.DialogResult.None;
		this._btShow.Text = "&Xem";
		this._btShow.Location = new System.Drawing.Point(355, 349);
		this._btShow.Name = "_btShow";
		this._btShow.Size = new System.Drawing.Size(84, 32);
		this._btShow.TabIndex = 1;
		this._btShow.Click += new System.EventHandler(_btShow_Click);
		this._grid.AllowUserToAddRows = false;
		this._grid.AllowUserToDeleteRows = false;
		this._grid.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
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
		this._grid.Columns.AddRange(this._col_FileName);
		this._grid.Location = new System.Drawing.Point(12, 35);
		this._grid.Name = "_grid";
		this._grid.ReadOnly = true;
		this._grid.RowHeadersVisible = false;
		dataGridViewCellStyle2.Font = new System.Drawing.Font("Microsoft Sans Serif", 10f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle2.BackColor = System.Drawing.Color.White;
        this._grid.RowsDefaultCellStyle = dataGridViewCellStyle2;
        this._grid.AlternatingRowsDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(235, 243, 255);
        this._grid.RowTemplate.Height = 25;
		this._grid.Size = new System.Drawing.Size(518, 307);
		this._grid.TabIndex = 2;
		this._grid.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(_grid_CellDoubleClick);
		this._col_FileName.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
		this._col_FileName.HeaderText = "File hướng dẫn ";
		this._col_FileName.Name = "_col_FileName";
		this._col_FileName.ReadOnly = true;
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
		base.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
		base.ClientSize = new System.Drawing.Size(542, 393);
		base.Controls.Add(this._grid);
		base.Controls.Add(this._btClose);
		base.Controls.Add(this._btShow);
		base.Name = "F_Utility_Help";
		this.Text = "Tổng hợp hướng dẫn sử dụng ứng dụng";
		base.Load += new System.EventHandler(F_Utility_Help_Load);
		((System.ComponentModel.ISupportInitialize)this._grid).EndInit();
		base.ResumeLayout(false);
	}
}
