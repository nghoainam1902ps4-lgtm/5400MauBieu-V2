using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using Controls.Controls;
using Controls.Forms;
using Models.Enums;
using Models.Interfaces.FileManager;
using Models.Models.Core;
using Models.Models.FileManager;
using Models.ResourceFiles.Messages;
using Sunny.UI;

namespace GD.QLTep;

public class GD_QLTep_ThuMuc_Update : BaseForm
{
	public delegate void UpdateSuccess();

	private IFileManagerService _fileManagerService;

	private FormHelper<UpdateFolderModel> _formHelper;

	public UpdateSuccess UpdateSuccessHandler;

	private IContainer components;

	private TextBox_MB _txtTitle;

	private LabelMB _label1;

	private Button_5491 _btnSave;

	private Button_5491 _bt_Close;

	public GD_QLTep_ThuMuc_Update(IFileManagerService FileManagerService)
	{
		InitializeComponent();
		_fileManagerService = FileManagerService;
		_formHelper = new FormHelper<UpdateFolderModel>();
	}

	public void Init(Guid id)
	{
		UpdateFolderModel updateModel = _fileManagerService.GetUpdateModel(FormCore.User, id);
		if (updateModel == null)
		{
			ShowMessage(Res_Messages.NotFound, id);
			Close();
		}
		else
		{
			_formHelper.Map(_txtTitle, (UpdateFolderModel m) => m.Title);
			_formHelper.Model = updateModel;
		}
	}

	private void _btnSave_Click(object sender, EventArgs e)
	{
		ResponseModel responseModel = _fileManagerService.UpdateFolderModel(FormCore.User, _formHelper.Model);
		if (responseModel.Status != Status.Success)
		{
			ShowMessage(responseModel.Message);
			return;
		}
		UpdateSuccessHandler?.Invoke();
		this.ShowSuccessTip(Res_Messages.UpdateSuccess);
        Close();
	}

	private void _bt_Close_Click(object sender, EventArgs e)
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
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(GD.QLTep.GD_QLTep_ThuMuc_Update));
		this._txtTitle = new Controls.Controls.TextBox_MB();
		this._label1 = new Controls.Controls.LabelMB();
		this._btnSave = new Controls.Controls.Button_5491();
		this._bt_Close = new Controls.Controls.Button_5491();
		base.SuspendLayout();
		this._txtTitle.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._txtTitle.Label = null;
		this._txtTitle.Location = new System.Drawing.Point(12, 58);
		this._txtTitle.Name = "_txtTitle";
		this._txtTitle.Size = new System.Drawing.Size(413, 26);
		this._txtTitle.TabIndex = 0;
		this._label1.AutoSize = true;
		this._label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._label1.Location = new System.Drawing.Point(8, 35);
		this._label1.Name = "_label1";
		this._label1.Size = new System.Drawing.Size(74, 20);
		this._label1.TabIndex = 1;
		this._label1.Text = "Thư Mục:";
		this._btnSave.ButtonType = global::Controls.Controls.ButtonType.Done;
		this._btnSave.Font = new System.Drawing.Font("Microsoft Sans Serif", 11f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._btnSave.Location = new System.Drawing.Point(261, 94);
		this._btnSave.Name = "_btnSave";
		this._btnSave.Padding = new System.Windows.Forms.Padding(0, 0, 5, 0);
		this._btnSave.Size = new System.Drawing.Size(74, 32);
		this._btnSave.TabIndex = 2;
		this._btnSave.Text = "Lưu";
		this._btnSave.Click += new System.EventHandler(_btnSave_Click);
		this._bt_Close.ButtonType = global::Controls.Controls.ButtonType.Close;
		this._bt_Close.DialogResult = System.Windows.Forms.DialogResult.Cancel;
		this._bt_Close.Font = new System.Drawing.Font("Microsoft Sans Serif", 11f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._bt_Close.Location = new System.Drawing.Point(341, 94);
		this._bt_Close.Name = "_bt_Close";
		this._bt_Close.Padding = new System.Windows.Forms.Padding(0, 0, 5, 0);
		this._bt_Close.Size = new System.Drawing.Size(84, 32);
		this._bt_Close.TabIndex = 2;
		this._bt_Close.Text = "Đóng";
		this._bt_Close.Click += new System.EventHandler(_bt_Close_Click);
		base.AcceptButton = this._btnSave;
		base.AutoScaleDimensions = new System.Drawing.SizeF(6f, 13f);
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		base.CancelButton = this._bt_Close;
		base.ClientSize = new System.Drawing.Size(437, 137);
		base.Controls.Add(this._bt_Close);
		base.Controls.Add(this._btnSave);
		base.Controls.Add(this._label1);
		base.Controls.Add(this._txtTitle);
		base.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
		base.MaximizeBox = false;
		base.MinimizeBox = false;
		base.Name = "F_File_Folder_Update";
		this.Text = "Sửa Tên Thư Mục - Mãu biểu chung";
		base.ResumeLayout(false);
		base.PerformLayout();
	}
}
