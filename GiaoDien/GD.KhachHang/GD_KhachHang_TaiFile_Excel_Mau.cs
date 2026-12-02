using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using Controls.Controls;
using Controls.Forms;
using Models.Interfaces.Client;
using Models.Interfaces.Core;
using Models.Models.Client;
using Models.ResourceFiles.Messages;
using Sunny.UI;

namespace GD.KhachHang;

public class GD_KhachHang_TaiFile_Excel_Mau : BaseForm
{
	private IClientImportBusiness _clientBusiness;

	private IFileService _fileService;

	private IContainer components;

	private Grid5491 _grid;

	private Button_5491 _btClose;

	private Button_5491 _btUpload;

	private Button_5491 _btDownload;

	private Button_5491 _btDelete;

	private DataGridViewTextBoxColumn _colNameFile;

	private DataGridViewTextBoxColumn _colCreateTime;

	public GD_KhachHang_TaiFile_Excel_Mau(IClientImportBusiness clientImportBusiness, IFileService fileService)
	{
		InitializeComponent();
		_clientBusiness = clientImportBusiness;
		_fileService = fileService;
	}

	private void F_Client_File_Excel_Load(object sender, EventArgs e)
	{
		_clientBusiness.Init(this);
		LoadData();
	}

	private void _btUpload_Click(object sender, EventArgs e)
	{
		OpenFileDialog openFileDialog = new OpenFileDialog
		{
			Multiselect = true,
			RestoreDirectory = true,
			Filter = "Excel file|*.xlsx"
		};
		if (openFileDialog.ShowDialog() == DialogResult.OK)
		{
			_clientBusiness.UploadImportExcelTemplate(FormCore.User, _grid.GetNextPosition(), openFileDialog.FileNames, delegate
			{
				LoadData();
			});
		}
	}

	private void _btDownload_Click(object sender, EventArgs e)
	{
		ImportExcelTemplateListItemModel selectedRow = _grid.GetSelectedRow<ImportExcelTemplateListItemModel>();
		if (selectedRow != null)
		{
			SaveFileDialog saveFileDialog = new SaveFileDialog
			{
				RestoreDirectory = true,
				FileName = selectedRow.Title,
				Filter = "Excel file|*.xlsx"
			};
			if (saveFileDialog.ShowDialog() != DialogResult.OK)
			{
				return;
			}
			byte[] array = _fileService.Download(Guid.Parse(selectedRow.FileId));
			if (array != null && array.Length != 0)
			{
				using FileStream fileStream = new FileStream(saveFileDialog.FileName, FileMode.Create);
				fileStream.Write(array, 0, array.Length);
			}
			Process.Start(saveFileDialog.FileName);
		}
		else
		{
			//ShowMessage(Res_Messages.NoDataSelected);
			this.ShowErrorDialog("Lỗi", Res_Messages.NoDataSelected, UIStyle.Red, true, 3000);

        }
	}

	private void _btDelete_Click(object sender, EventArgs e)
	{
		List<ImportExcelTemplateListItemModel> selectedRows = _grid.GetSelectedRows<ImportExcelTemplateListItemModel>();
		if (selectedRows != null && selectedRows.Count > 0)
		{
            //if (MessageBox.Show(Res_Warning.DeleteMessage, Res_Warning.DeleteTitle, MessageBoxButtons.YesNo) == DialogResult.Yes)
            if (this.ShowAskDialog(Res_Warning.DeleteTitle, Res_Warning.DeleteMessage, UIStyle.Orange, false))
            {
				_clientBusiness.DeleteImportExcelTemplate(FormCore.User, selectedRows.Select((ImportExcelTemplateListItemModel m) => m.Id), delegate
				{
					LoadData();
				});
			}
		}
		else
		{
			//ShowMessage(Res_Messages.NoDataSelected);
            this.ShowErrorDialog("Lỗi", Res_Messages.NoDataSelected, UIStyle.Red, true, 3000);
        }
	}

	private void _btClose_Click(object sender, EventArgs e)
	{
		Close();
	}

	private void LoadData()
	{
		_grid.ClearRows();
		_clientBusiness.LoadImportExcelTemplates(FormCore.User, delegate(List<ImportExcelTemplateListItemModel> list)
		{
			foreach (ImportExcelTemplateListItemModel item in list)
			{
				DataGridViewRow dataGridViewRow = _grid.AddRow(item);
				dataGridViewRow.Cells[_colNameFile.Index].Value = item.Title;
				dataGridViewRow.Cells[_colCreateTime.Index].Value = item.CreatedTime;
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
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(GD.KhachHang.GD_KhachHang_TaiFile_Excel_Mau));
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle = new System.Windows.Forms.DataGridViewCellStyle();
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
		this._btDelete = new Controls.Controls.Button_5491();
		this._btDownload = new Controls.Controls.Button_5491();
		this._btUpload = new Controls.Controls.Button_5491();
		this._btClose = new Controls.Controls.Button_5491();
		this._grid = new Controls.Controls.Grid5491();
		this._colNameFile = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this._colCreateTime = new System.Windows.Forms.DataGridViewTextBoxColumn();
		((System.ComponentModel.ISupportInitialize)this._grid).BeginInit();
		base.SuspendLayout();
		this._btDelete.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
		this._btDelete.ButtonType = global::Controls.Controls.ButtonType.Delete;
		this._btDelete.DialogResult = System.Windows.Forms.DialogResult.None;
		this._btDelete.Text = "Xóa file";
		this._btDelete.Location = new System.Drawing.Point(287, 361);
		this._btDelete.Name = "_btDelete";
		this._btDelete.Radius = 10;
		this._btDelete.Size = new System.Drawing.Size(120, 32);
		this._btDelete.TabIndex = 1;
		//this._btDelete.UseVisualStyleBackColor = true;
		this._btDelete.Click += new System.EventHandler(_btDelete_Click);
		this._btDownload.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
		this._btDownload.ButtonType = global::Controls.Controls.ButtonType.Download;
		this._btDownload.DialogResult = System.Windows.Forms.DialogResult.None;
		
        this._btDownload.Text = "Tải file xuống";
		this._btDownload.Location = new System.Drawing.Point(131, 361);
		this._btDownload.Name = "_btDownload";
		this._btDownload.Size = new System.Drawing.Size(150, 32);
		this._btDownload.TabIndex = 1;

		//this._btDownload.UseVisualStyleBackColor = true;
		this._btDownload.Click += new System.EventHandler(_btDownload_Click);
		this._btUpload.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
		this._btUpload.ButtonType = global::Controls.Controls.ButtonType.Upload;
		this._btUpload.DialogResult = System.Windows.Forms.DialogResult.None;
		//this._btUpload.Image = (System.Drawing.Image)resources.GetObject("_btUpload.Image");
		this._btUpload.Text = "Tải file lên";
		this._btUpload.Location = new System.Drawing.Point(11, 361);
		this._btUpload.Name = "_btUpload";
		this._btUpload.Size = new System.Drawing.Size(114, 32);
		this._btUpload.TabIndex = 1;
		//this._btUpload.UseVisualStyleBackColor = true;
		this._btUpload.Click += new System.EventHandler(_btUpload_Click);
		this._btClose.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
		this._btClose.ButtonType = global::Controls.Controls.ButtonType.Close;
		this._btClose.DialogResult = System.Windows.Forms.DialogResult.None;
		this._btClose.Text = "Đóng";
		this._btClose.Location = new System.Drawing.Point(574, 361);
		this._btClose.Name = "_btClose";
		this._btClose.Size = new System.Drawing.Size(106, 32);
		this._btClose.TabIndex = 1;
		//this._btClose.UseVisualStyleBackColor = true;
		this._btClose.Click += new System.EventHandler(_btClose_Click);
		this._grid.AllowUserToAddRows = false;
		this._grid.AllowUserToDeleteRows = false;
		this._grid.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this._grid.AutoSizeRowsMode = System.Windows.Forms.DataGridViewAutoSizeRowsMode.AllCells;
		this._grid.BackgroundColor = System.Drawing.Color.White;
		dataGridViewCellStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle.BackColor = System.Drawing.SystemColors.Control;
		dataGridViewCellStyle.Font = new System.Drawing.Font("Microsoft Sans Serif", 10f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle.ForeColor = System.Drawing.SystemColors.WindowText;
		dataGridViewCellStyle.SelectionBackColor = System.Drawing.SystemColors.Highlight;
		dataGridViewCellStyle.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
		dataGridViewCellStyle.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
		this._grid.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle;
		this._grid.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		this._grid.Columns.AddRange(this._colNameFile, this._colCreateTime);
		this._grid.Location = new System.Drawing.Point(12, 12);
		this._grid.Name = "_grid";
		this._grid.ReadOnly = true;
		dataGridViewCellStyle2.Font = new System.Drawing.Font("Microsoft Sans Serif", 10f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._grid.RowsDefaultCellStyle = dataGridViewCellStyle2;
		this._grid.RowTemplate.Height = 25;
		this._grid.Size = new System.Drawing.Size(677, 320);
		this._grid.TabIndex = 0;
		this._colNameFile.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
		this._colNameFile.HeaderText = "Tên file";
		this._colNameFile.Name = "_colNameFile";
		this._colNameFile.ReadOnly = true;
		this._colCreateTime.HeaderText = "Ngày tải lên";
		this._colCreateTime.Name = "_colCreateTime";
		this._colCreateTime.ReadOnly = true;
		this._colCreateTime.Width = 200;
		base.AutoScaleDimensions = new System.Drawing.SizeF(6f, 13f);
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		base.ClientSize = new System.Drawing.Size(701, 405);
		base.Controls.Add(this._btDelete);
		base.Controls.Add(this._btDownload);
		base.Controls.Add(this._btUpload);
		base.Controls.Add(this._btClose);
		base.Controls.Add(this._grid);
		base.Name = "F_Client_Download_Excel_Template";
		this.Text = "Tải tệp dữ liệu mẫu";
		base.Load += new System.EventHandler(F_Client_File_Excel_Load);
		((System.ComponentModel.ISupportInitialize)this._grid).EndInit();
		base.ResumeLayout(false);
	}
}
