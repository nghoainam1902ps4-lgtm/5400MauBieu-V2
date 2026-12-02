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

namespace GD.QLTep;

public class GD_QLTep_ThuMuc_Add : BaseForm
{
	public delegate void UpdateSuccess();

	private IFileManagerService _fileManagerService;

	private FormHelper<AddFolderModel> _formHelper;

	public UpdateSuccess UpdateSuccessHandler;

	private IContainer components;

	private TextBox_MB _txttitle;

	private LabelMB _label1;

	private Button_5491 _btnThem;

	private Button_5491 _bt_Close;

	public GD_QLTep_ThuMuc_Add(IFileManagerService fileManagerService)
	{
		InitializeComponent();
		_fileManagerService = fileManagerService;
		_formHelper = new FormHelper<AddFolderModel>();
	}

	private void f_file_Floder_Add_Load(object sender, EventArgs e)
	{
		_formHelper.Map(_txttitle, (AddFolderModel m) => m.Title);
	}

	private void _btnThem_Click(object sender, EventArgs e)
	{
		ResponseModel responseModel = _fileManagerService.AddFolder(FormCore.User, _formHelper.Model);
		if (responseModel.Status != Status.Success)
		{
			ShowMessage(responseModel.Message);
			return;
		}
		if (UpdateSuccessHandler != null)
		{
			UpdateSuccessHandler();
		}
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
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(GD.QLTep.GD_QLTep_ThuMuc_Add));
		this._txttitle = new Controls.Controls.TextBox_MB();
		this._label1 = new Controls.Controls.LabelMB();
		this._btnThem = new Controls.Controls.Button_5491();
		this._bt_Close = new Controls.Controls.Button_5491();
		base.SuspendLayout();
		this._txttitle.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        this._txttitle.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._txttitle.Label = null;
		this._txttitle.Location = new System.Drawing.Point(12, 60);
		this._txttitle.Name = "_txttitle";
		this._txttitle.Size = new System.Drawing.Size(413, 26);
		this._txttitle.TabIndex = 0;
		this._label1.Anchor = AnchorStyles.Top | AnchorStyles.Left;
        this._label1.AutoSize = true;
		this._label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._label1.Location = new System.Drawing.Point(8, 35);
		this._label1.Name = "_label1";
		this._label1.Size = new System.Drawing.Size(74, 20);
		this._label1.TabIndex = 1;
		this._label1.Text = "Thư Mục:";
		this._btnThem.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
        this._btnThem.ButtonType = global::Controls.Controls.ButtonType.Done;
		this._btnThem.Font = new System.Drawing.Font("Microsoft Sans Serif", 11f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		//this._btnThem.Image = (System.Drawing.Image)resources.GetObject("_btnThem.Image");
		this._btnThem.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
		this._btnThem.Location = new System.Drawing.Point(247, 64);
		this._btnThem.Name = "_btnThem";
		this._btnThem.Padding = new System.Windows.Forms.Padding(10, 0, 5, 0);
		this._btnThem.Size = new System.Drawing.Size(88, 32);
		this._btnThem.TabIndex = 2;
		this._btnThem.Text = "&Thêm";
		this._btnThem.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
		//this._btnThem.UseVisualStyleBackColor = true;
		this._btnThem.Click += new System.EventHandler(_btnThem_Click);
		this._bt_Close.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
        this._bt_Close.ButtonType = global::Controls.Controls.ButtonType.Close;
		this._bt_Close.DialogResult = System.Windows.Forms.DialogResult.Cancel;
		this._bt_Close.Font = new System.Drawing.Font("Microsoft Sans Serif", 11f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		//this._bt_Close.Image = (System.Drawing.Image)resources.GetObject("_bt_Close.Image");
		this._bt_Close.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
		this._bt_Close.Location = new System.Drawing.Point(341, 64);
		this._bt_Close.Name = "_bt_Close";
		this._bt_Close.Padding = new System.Windows.Forms.Padding(10, 0, 5, 0);
		this._bt_Close.Size = new System.Drawing.Size(84, 32);
		this._bt_Close.TabIndex = 2;
		this._bt_Close.Text = "Đón&g";
		this._bt_Close.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
		//this._bt_Close.UseVisualStyleBackColor = true;
		this._bt_Close.Click += new System.EventHandler(_bt_Close_Click);
		base.AcceptButton = this._btnThem;
		base.AutoScaleDimensions = new System.Drawing.SizeF(6f, 13f);
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		base.CancelButton = this._bt_Close;
		base.ClientSize = new System.Drawing.Size(437, 105);
		base.Controls.Add(this._bt_Close);
		base.Controls.Add(this._btnThem);
		base.Controls.Add(this._label1);
		base.Controls.Add(this._txttitle);
		base.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
		base.MaximizeBox = false;
		base.MinimizeBox = false;
		base.Name = "F_File_Folder_Add";
		this.Text = "Thêm Thư Mục - Mẫu biểu chung";
		base.Load += new System.EventHandler(f_file_Floder_Add_Load);
		base.ResumeLayout(false);
		base.PerformLayout();
	}
}
