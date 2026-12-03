using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using Controls.Controls;
using Controls.Forms;
using Controls.Interfaces;
using Models.Enums;
using Models.Helpers;
using Models.Interfaces.FileManager;
using Models.Models.Core;
using Models.Models.FileManager;
using Models.ResourceFiles.FileManager;
using Models.ResourceFiles.Messages;
using Sunny.UI;

namespace GD.QLTep;

public class GD_QLTep_Document_Edit : BaseForm
{
	private IFileManagerService _fileManagerFolder;

	private FormHelper<FileDocumentEdit> _formHelper;

	private IDocumentStore _documentStore;

	public Action ClosedFunc;

	private IContainer components;

	private TextBox_5491 _txtTitle;

	private Button_5491 _btSave;

	private Button_5491 _btClose;

	public GD_QLTep_Document_Edit(IFileManagerService fileManagerFolder, IDocumentStore documentStore)
	{
		InitializeComponent();
		_fileManagerFolder = fileManagerFolder;
		_documentStore = documentStore;
		_formHelper = new FormHelper<FileDocumentEdit>();
		base.MdiParent = null;
	}

	public void Init(FileDocumentEdit modelFile)
	{
		_formHelper.Model = modelFile;
	}

	private void F_File_Document_Update_Load(object sender, EventArgs e)
	{
		FileDocumentEdit model = _formHelper.Model;
		string fileName = model.FileName;
		fileName = _documentStore.Download(FolderName.Temp, Guid.Parse(model.FileId), fileName, out var errorMessage);
		if (errorMessage != null)
		{
			ShowMessage(errorMessage);
			Close();
		}
		else if (!File.Exists(fileName))
		{
			this.ShowErrorDialog(Res_Warning.ErrorTitle, Res_ValidationMessage.NotFoundData, UIStyle.Red, true, 3000);
        }
		else if (FileHelper.IsSafeToOpen(fileName))
		{
			Process.Start(fileName);
		}
		_txtTitle.Text = fileName;
	}

	private void _btSave_Click(object sender, EventArgs e)
	{
		FileDocumentEdit model = _formHelper.Model;
		FileInfo fileInfo = new FileInfo(_txtTitle.Text);
		if (fileInfo.Exists)
		{
			model.FileName = fileInfo.Name;
			model.FileData = FileHelper.ReadFile(fileInfo.FullName, out var status);
			switch (status)
			{
			case FileStatus.Opening:
                    this.ShowErrorDialog(Res_Warning.ErrorTitle, FileManagerRes.CantOverWrite, UIStyle.Red, true, 3000);
                    return;
			case FileStatus.Error:
                    this.ShowErrorDialog(Res_Warning.ErrorTitle, Res_Warning.SystemError, UIStyle.Red, true, 3000);
                    return;
			}
			ResponseModel responseModel = _fileManagerFolder.UpdateDocumentFile(model);
			if (responseModel.Status != Status.Success)
			{
				//ShowMessage(responseModel.Message);
				this.ShowWarningTip(responseModel.Message);
                return;
			}
			fileInfo.Delete();
			this.ShowSuccessTip(Res_Messages.UpdateSuccess);
			Close();
		}
		else
		{
            this.ShowErrorDialog(Res_Warning.ErrorTitle, Res_ValidationMessage.NotFoundData, UIStyle.Red, true, 3000);
        }
	}

	private void _btClose_Click(object sender, EventArgs e)
	{
		Close();
	}

	private void F_File_Document_Update_FormClosing(object sender, FormClosingEventArgs e)
	{
		try
		{
			string text = _txtTitle.Text;
			if (!string.IsNullOrEmpty(text) && File.Exists(text))
			{
				File.Delete(text);
			}
		}
		catch
		{
		}
	}

	private void F_File_Document_Update_FormClosed(object sender, FormClosedEventArgs e)
	{
		ClosedFunc?.Invoke();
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
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(GD.QLTep.GD_QLTep_Document_Edit));
		this._txtTitle = new Controls.Controls.TextBox_5491();
		this._btSave = new Controls.Controls.Button_5491();
		this._btClose = new Controls.Controls.Button_5491();
		base.SuspendLayout();
		this._txtTitle.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this._txtTitle.HideLabel = false;
		this._txtTitle.Label = "Tên tài liệu";
		this._txtTitle.Location = new System.Drawing.Point(12, 5);
		this._txtTitle.Name = "_txtTitle";
		this._txtTitle.ReadOnly = true;
		this._txtTitle.Size = new System.Drawing.Size(413, 60);
		this._txtTitle.TabIndex = 0;
		this._txtTitle.UseSystemPasswordChar = false;
		this._btSave.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
		this._btSave.ButtonType = global::Controls.Controls.ButtonType.Done;
		this._btSave.Font = new System.Drawing.Font("Microsoft Sans Serif", 11f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._btSave.Location = new System.Drawing.Point(257, 80);
		this._btSave.Name = "_btSave";
		this._btSave.Padding = new System.Windows.Forms.Padding(0, 0, 5, 0);
		this._btSave.Size = new System.Drawing.Size(78, 32);
		this._btSave.TabIndex = 1;
		this._btSave.Text = "&Lưu";
		this._btSave.Click += new System.EventHandler(_btSave_Click);
		this._btClose.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
		this._btClose.ButtonType = global::Controls.Controls.ButtonType.Close;
		this._btClose.Font = new System.Drawing.Font("Microsoft Sans Serif", 11f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._btClose.Location = new System.Drawing.Point(341, 80);
		this._btClose.Name = "_btClose";
		this._btClose.Padding = new System.Windows.Forms.Padding(0, 0, 5, 0);
		this._btClose.Size = new System.Drawing.Size(84, 32);
		this._btClose.TabIndex = 1;
		this._btClose.Text = "Đón&g";
		this._btClose.Click += new System.EventHandler(_btClose_Click);
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
		base.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
		base.ClientSize = new System.Drawing.Size(437, 121);
		base.Controls.Add(this._btClose);
		base.Controls.Add(this._btSave);
		base.Controls.Add(this._txtTitle);
		base.Name = "F_File_Document_Update";
		this.Text = "Sửa tài liệu - Mẫu biểu chung";
		base.FormClosing += new System.Windows.Forms.FormClosingEventHandler(F_File_Document_Update_FormClosing);
		base.FormClosed += new System.Windows.Forms.FormClosedEventHandler(F_File_Document_Update_FormClosed);
		base.Load += new System.EventHandler(F_File_Document_Update_Load);
		base.ResumeLayout(false);
	}
}
