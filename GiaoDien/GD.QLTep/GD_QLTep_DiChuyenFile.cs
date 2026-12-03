using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using Controls.Controls;
using Controls.Forms;
using Models.Enums;
using Models.Interfaces.FileManager;
using Models.Models.FileManager;
using Sunny.UI;

namespace GD.QLTep;

public class GD_QLTep_DiChuyenFile : BaseForm
{
	private IFileManagerService _fileManagerFolder;

	private List<ChangeFileFolderModel> _fileInfos;

	private IContainer components;

	private Button_5491 _btSave;

	private Button_5491 _btClose;

	private LabelMB lbFileName;

	private ComboBox_5491 cbbCurrentFolder;

	private LabelMB _label1;

	private LabelMB _label2;

	private ComboBox_5491 cbbNewFolder;

	private UIRichTextBox txtFileName;

	public Action<Guid> SavedAction { get; set; }

	public GD_QLTep_DiChuyenFile(IFileManagerService fileManagerFolder)
	{
		InitializeComponent();
		_fileManagerFolder = fileManagerFolder;
		base.MdiParent = null;
	}

	public void Init(List<ChangeFileFolderModel> fileInfos)
	{
		txtFileName.Text = string.Join("\r\n", fileInfos.Select((ChangeFileFolderModel q) => q.FileTitle).ToList());
		_fileInfos = fileInfos;
	}

	private void _btSave_Click(object sender, EventArgs e)
	{
		Guid? guid = cbbNewFolder.SelectedValue as Guid?;
		if (!guid.HasValue)
		{
			//ShowMessage();
			this.ShowWarningTip("Vui lòng chọn thư mục cần chuyển đến");
            return;
		}
		foreach (ChangeFileFolderModel fileInfo in _fileInfos)
		{
			if (guid == fileInfo.OldFolderId)
			{
				//ShowMessage();
                this.ShowWarningTip("Thư mục cần chuyển đến cần phải khác thư mục hiện tại");
                return;
			}
		}
		int num = 0;
		foreach (ChangeFileFolderModel fileInfo2 in _fileInfos)
		{
			fileInfo2.NewFolderId = guid.Value;
			if (_fileManagerFolder.ChangeFileFolder(fileInfo2).Status == Status.Success)
			{
				num++;
			}
		}
		//ShowMessage();
        this.ShowSuccessDialog("Thành công", $"Di chuyển thành công {num}/{_fileInfos.Count}", UIStyle.Green, true, 3000);
        SavedAction?.Invoke(Guid.Empty);
		Close();
	}

	private void _btClose_Click(object sender, EventArgs e)
	{
		Close();
	}

	private void F_File_ChangeFolder_Load(object sender, EventArgs e)
	{
		List<FolderModel> folders = _fileManagerFolder.GetFolders(FormCore.User);
		if (folders.Count > 0)
		{
			cbbCurrentFolder.DataSource = folders.Select((FolderModel q) => q.Clone()).ToList();
			cbbNewFolder.DataSource = folders.Select((FolderModel q) => q.Clone()).ToList();
			cbbCurrentFolder.SelectedValue = _fileInfos[0].OldFolderId;
			cbbNewFolder.SelectedValue = _fileInfos[0].OldFolderId;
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
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(GD.QLTep.GD_QLTep_DiChuyenFile));
		this._btSave = new Controls.Controls.Button_5491();
		this._btClose = new Controls.Controls.Button_5491();
		this.lbFileName = new Controls.Controls.LabelMB();
		this.cbbCurrentFolder = new Controls.Controls.ComboBox_5491();
		this._label1 = new Controls.Controls.LabelMB();
		this._label2 = new Controls.Controls.LabelMB();
		this.cbbNewFolder = new Controls.Controls.ComboBox_5491();
		this.txtFileName = new Sunny.UI.UIRichTextBox();
		base.SuspendLayout();
		this._btSave.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
		this._btSave.ButtonType = global::Controls.Controls.ButtonType.Done;
		this._btSave.Font = new System.Drawing.Font("Microsoft Sans Serif", 11f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._btSave.Location = new System.Drawing.Point(280, 320);
		this._btSave.Name = "_btSave";
		this._btSave.Padding = new System.Windows.Forms.Padding(0, 0, 5, 0);
		this._btSave.Size = new System.Drawing.Size(81, 32);
		this._btSave.TabIndex = 1;
		this._btSave.Text = "Lưu";
		this._btSave.Click += new System.EventHandler(_btSave_Click);
		this._btClose.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
		this._btClose.ButtonType = global::Controls.Controls.ButtonType.Close;
		this._btClose.DialogResult = System.Windows.Forms.DialogResult.Cancel;
		this._btClose.Font = new System.Drawing.Font("Microsoft Sans Serif", 11f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._btClose.Location = new System.Drawing.Point(367, 320);
		this._btClose.Name = "_btClose";
		this._btClose.Padding = new System.Windows.Forms.Padding(0, 0, 5, 0);
		this._btClose.Size = new System.Drawing.Size(89, 32);
		this._btClose.TabIndex = 1;
		this._btClose.Text = "Đóng";
		this._btClose.Click += new System.EventHandler(_btClose_Click);
		this.lbFileName.AutoSize = true;
		this.lbFileName.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.lbFileName.Location = new System.Drawing.Point(9, 14);
		this.lbFileName.Name = "lbFileName";
		this.lbFileName.Size = new System.Drawing.Size(55, 18);
		this.lbFileName.TabIndex = 3;
		this.lbFileName.Text = "Tên file";
		this.cbbCurrentFolder.DisplayMember = "Title";
		this.cbbCurrentFolder.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;	
        //this.cbbCurrentFolder.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
        this.cbbCurrentFolder.Enabled = false;
		this.cbbCurrentFolder.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		//this.cbbCurrentFolder.FormattingEnabled = true;
		this.cbbCurrentFolder.IsUserChange = false;
		this.cbbCurrentFolder.Location = new System.Drawing.Point(12, 209);
		this.cbbCurrentFolder.Name = "cbbCurrentFolder";
		this.cbbCurrentFolder.Optional = null;
		this.cbbCurrentFolder.Size = new System.Drawing.Size(444, 28);
		this.cbbCurrentFolder.TabIndex = 4;
		this.cbbCurrentFolder.ValueMember = "Id";
		this._label1.AutoSize = true;
		this._label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._label1.Location = new System.Drawing.Point(9, 188);
		this._label1.Name = "_label1";
		this._label1.Size = new System.Drawing.Size(116, 18);
		this._label1.TabIndex = 5;
		this._label1.Text = "Thư mục hiện tại";
		this._label2.AutoSize = true;
		this._label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._label2.Location = new System.Drawing.Point(9, 251);
		this._label2.Name = "_label2";
		this._label2.Size = new System.Drawing.Size(95, 18);
		this._label2.TabIndex = 7;
		this._label2.Text = "Thư mục mới";
		this.cbbNewFolder.DisplayMember = "Title";
		//this.cbbNewFolder.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.cbbNewFolder.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
        this.cbbNewFolder.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		//this.cbbNewFolder.FormattingEnabled = true;
		this.cbbNewFolder.IsUserChange = false;
		this.cbbNewFolder.Location = new System.Drawing.Point(12, 272);
		this.cbbNewFolder.Name = "cbbNewFolder";
		this.cbbNewFolder.Optional = null;
		this.cbbNewFolder.Size = new System.Drawing.Size(444, 28);
		this.cbbNewFolder.TabIndex = 6;
		this.cbbNewFolder.ValueMember = "Id";
		this.txtFileName.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.txtFileName.Location = new System.Drawing.Point(12, 39);
		this.txtFileName.Name = "txtFileName";
		this.txtFileName.ReadOnly = true;
		this.txtFileName.Size = new System.Drawing.Size(444, 139);
		this.txtFileName.TabIndex = 8;
		this.txtFileName.Text = "";
		base.AcceptButton = this._btSave;
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
		base.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
		base.CancelButton = this._btClose;
		base.ClientSize = new System.Drawing.Size(468, 361);
		base.Controls.Add(this.txtFileName);
		base.Controls.Add(this._label2);
		base.Controls.Add(this.cbbNewFolder);
		base.Controls.Add(this._label1);
		base.Controls.Add(this.cbbCurrentFolder);
		base.Controls.Add(this.lbFileName);
		base.Controls.Add(this._btClose);
		base.Controls.Add(this._btSave);
		base.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
		base.MaximizeBox = false;
		base.Name = "F_File_ChangeFolder";
		this.Text = "Di chuyển file - Mẫu biểu chung";
		base.Load += new System.EventHandler(F_File_ChangeFolder_Load);
		base.ResumeLayout(false);
		base.PerformLayout();
	}
}
