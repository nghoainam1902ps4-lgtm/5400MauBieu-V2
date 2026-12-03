using System;
using System.ComponentModel;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using Controls.Controls;
using Controls.Forms;
using Models.Enums;
using Models.Interfaces.FileManager;
using Models.Models.Core;
using Models.Models.FileManager;
using Sunny.UI;

namespace GD.QLTep;

public class GD_QLTep_ChangeName : BaseForm
{
	private IFileManagerService _fileManagerFolder;

	private FileInfoModel _fileInfo;

	private IContainer components;

	private TextBox_5491 _txtTitle;

	private Button_5491 _btSave;

	private Button_5491 _btClose;

	public Action<string> SavedAction { get; set; }

	public GD_QLTep_ChangeName(IFileManagerService fileManagerFolder)
	{
		InitializeComponent();
		_fileManagerFolder = fileManagerFolder;
		base.MdiParent = null;
	}

	public void Init(FileInfoModel fileInfo)
	{
		_fileInfo = fileInfo.Clone();
		_txtTitle.Text = Path.GetFileNameWithoutExtension(fileInfo.Title);
	}

	private void _btSave_Click(object sender, EventArgs e)
	{
		_fileInfo.Title = _txtTitle.Text;
		_fileInfo.Title = _fileInfo.Title.Trim();
		if (string.IsNullOrWhiteSpace(_fileInfo.Title))
		{
			//ShowMessage();
			this.ShowErrorTip("Tên file không được bỏ trống!");
			return;
		}
		ResponseModel<string> responseModel = _fileManagerFolder.ChangeFileName(_fileInfo);
		if (responseModel.Status != Status.Success)
		{
			//ShowMessage();
            this.ShowErrorTip(responseModel.Message);
            return;
		}
		SavedAction?.Invoke(responseModel.Data);
		this.ShowSuccessTip("Đổi tên file thành công!");
        Close();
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
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(GD.QLTep.GD_QLTep_ChangeName));
		this._txtTitle = new Controls.Controls.TextBox_5491();
		this._btSave = new Controls.Controls.Button_5491();
		this._btClose = new Controls.Controls.Button_5491();
		base.SuspendLayout();
		this._txtTitle.HideLabel = false;
		this._txtTitle.Label = "Tên file mới";
		this._txtTitle.Location = new System.Drawing.Point(12, 35);
		this._txtTitle.Name = "_txtTitle";
		this._txtTitle.ReadOnly = false;
		this._txtTitle.Size = new System.Drawing.Size(413, 50);
		this._txtTitle.TabIndex = 0;
		this._txtTitle.UseSystemPasswordChar = false;
		this._btSave.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
		this._btSave.ButtonType = global::Controls.Controls.ButtonType.Done;
		this._btSave.Font = new System.Drawing.Font("Microsoft Sans Serif", 11f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._btSave.Location = new System.Drawing.Point(249, 95);
		this._btSave.Name = "_btSave";
		this._btSave.Padding = new System.Windows.Forms.Padding(0, 0, 5, 0);
		this._btSave.Size = new System.Drawing.Size(81, 32);
		this._btSave.TabIndex = 1;
		this._btSave.Text = "Lưu";
		this._btSave.Click += new System.EventHandler(_btSave_Click);
		this._btClose.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
		this._btClose.ButtonType = global::Controls.Controls.ButtonType.Close;
		this._btClose.Font = new System.Drawing.Font("Microsoft Sans Serif", 11f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._btClose.Location = new System.Drawing.Point(336, 95);
		this._btClose.Name = "_btClose";
		this._btClose.Padding = new System.Windows.Forms.Padding(0, 0, 5, 0);
		this._btClose.Size = new System.Drawing.Size(89, 32);
		this._btClose.TabIndex = 1;
		this._btClose.Text = "Đóng";
		this._btClose.Click += new System.EventHandler(_btClose_Click);
		base.AcceptButton = this._btSave;
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
		base.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
		base.CancelButton = this._btClose;
		base.ClientSize = new System.Drawing.Size(437, 141);
		base.Controls.Add(this._btClose);
		base.Controls.Add(this._btSave);
		base.Controls.Add(this._txtTitle);
		base.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
		base.MaximizeBox = false;
		base.Name = "F_File_ChangeName";
		this.Text = "Đổi tên file - Mẫu biểu chung";
		base.ResumeLayout(false);
	}
}
