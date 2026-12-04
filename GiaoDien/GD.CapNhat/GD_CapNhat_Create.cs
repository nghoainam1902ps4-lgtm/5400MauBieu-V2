using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using Controls.Controls;
using Controls.Forms;
using Models.Enums;
using Models.Interfaces.Core;
using Models.Interfaces.Update;
using Models.Models.Core;
using Models.Models.Update;
using Models.ResourceFiles.Update;
using Models.ResourceFiles.Messages;
using Sunny.UI;

namespace GD.CapNhat;

public class GD_CapNhat_Create : BaseForm
{
	private IAppSetting _appSetting;

	private IUpdateBusiness _business;

	private UpdateCreateViewModel _viewModel;

	private IContainer components;

	private TextBox_MB txtURL;

	private LabelMB _label2;

	private Button_5491 btnSelectFolder;

	private Btn_Switch cbBranch;

	private Btn_Switch cbFolderAndDoc;

	private Btn_Switch cbPersonal;

	private Btn_Switch cbImExport;

	private Btn_Switch cbGeneral;

	private Button_5491 btnClose;

	private Button_5491 btnCreate;

	private UIRichTextBox txtDesc;

	private LabelMB _label1;

	private LabelMB lbUpdateReport;

	private Btn_Switch cbClipboard;

	private Btn_Switch cbQRCode;

	private Btn_Switch cbPhuongAn;

	private TableLayoutPanel tableLayoutPanel1;

	public GD_CapNhat_Create(IUpdateBusiness business, IAppSetting appSetting)
	{
		InitializeComponent();
		_business = business;
		_appSetting = appSetting;
		_viewModel = new UpdateCreateViewModel();
	}

	private void F_Update_Create_Load(object sender, EventArgs e)
	{
        _viewModel.UpdateFolderPath = _appSetting.LinkUpdate;
        txtURL.Text = _appSetting.LinkUpdate;
        _viewModel.UpdateReport = UpdateRes.UpdateReport;
        lbUpdateReport.Text = UpdateRes.UpdateReport;
        cbBranch.Checked = _viewModel.Branch;
        cbFolderAndDoc.Checked = _viewModel.FolderAndDoc;
        cbGeneral.Checked = _viewModel.General;
        cbImExport.Checked = _viewModel.ImExport;
        cbPersonal.Checked = _viewModel.Personal;
        cbClipboard.Checked = _viewModel.Clipboard;
        cbQRCode.Checked = _viewModel.QRCode;
        cbPhuongAn.Checked = _viewModel.PhuongAn;

    }

    private void btnCreate_Click(object sender, EventArgs e)
	{
		//if (ShowConfirm(UpdateRes.CreateUpdateConfirm) != DialogResult.Yes)
            if (!this.ShowAskDialog(Res_Warning.ConfirmTitle, UpdateRes.CreateUpdateConfirm, UIStyle.Orange, false))
            {
			return;
		}
		CreateUpdateModel viewModel = _viewModel.GetViewModel();
		_business.CreateUpdatePackage(this, FormCore.User, FormCore.AppSetting.AppVersion, viewModel, delegate(ResponseModel<string> rep)
		{
			if (rep.Status == Status.Success)
			{
				//ShowMessage();
                this.ShowSuccessDialog(Res_Messages.Complete, UpdateRes.CreateUpdateSuccess, UIStyle.Green, true, 3000);
                Process.Start(rep.Data);
				Focus();
			}
			else
			{
				//ShowMessage(rep.Message);
				this.ShowWarningTip(rep.Message);
            }
		}, delegate(string report)
		{
			_viewModel.UpdateReport = report;
			lbUpdateReport.Text = report;
		});
	}

	private void btnSelectFolder_Click(object sender, EventArgs e)
	{
		FolderBrowserDialog folderBrowserDialog = new FolderBrowserDialog
		{
			ShowNewFolderButton = true,
			SelectedPath = _viewModel.UpdateFolderPath
		};
		if (folderBrowserDialog.ShowDialog() == DialogResult.OK)
		{
			_viewModel.UpdateFolderPath = folderBrowserDialog.SelectedPath;
			txtURL.Text = folderBrowserDialog.SelectedPath;
		}
	}

	private void btnClose_Click(object sender, EventArgs e)
	{
		Close();
	}

	private void txtURL_TextChanged(object sender, EventArgs e)
	{
		if (Directory.Exists(txtURL.Text))
		{
			_business.UpdateFolderPath(this, FormCore.User, txtURL.Text);
			_appSetting.LinkUpdate = txtURL.Text;
			_viewModel.UpdateFolderPath = txtURL.Text;
		}
	}

	private void cbBranch_CheckedChanged(object sender, EventArgs e)
	{
		_viewModel.Branch = cbBranch.Checked;
	}

	private void cbPersonal_CheckedChanged(object sender, EventArgs e)
	{
		_viewModel.Personal = cbPersonal.Checked;
	}

	private void cbGeneral_CheckedChanged(object sender, EventArgs e)
	{
		_viewModel.General = cbGeneral.Checked;
	}

	private void cbFolder_CheckedChanged(object sender, EventArgs e)
	{
		_viewModel.FolderAndDoc = cbFolderAndDoc.Checked;
	}

	private void cbImExport_CheckedChanged(object sender, EventArgs e)
	{
		_viewModel.ImExport = cbImExport.Checked;
	}

	private void txtDesc_TextChanged(object sender, EventArgs e)
	{
		_viewModel.UpdateContent = txtDesc.Text;
	}

	private void cbClipboard_CheckedChanged(object sender, EventArgs e)
	{
		_viewModel.Clipboard = cbClipboard.Checked;
	}

	private void cbQRCode_CheckedChanged(object sender, EventArgs e)
	{
		_viewModel.QRCode = cbQRCode.Checked;
	}

	private void cbPhuongAn_CheckedChanged(object sender, EventArgs e)
	{
		_viewModel.PhuongAn = cbPhuongAn.Checked;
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
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(GD.CapNhat.GD_CapNhat_Create));
		this.lbUpdateReport = new Controls.Controls.LabelMB();
		this.btnClose = new Controls.Controls.Button_5491();
		this.btnCreate = new Controls.Controls.Button_5491();
		this.txtDesc = new Sunny.UI.UIRichTextBox();
		this._label1 = new Controls.Controls.LabelMB();
		this.cbImExport = new Controls.Controls.Btn_Switch();
		this.cbGeneral = new Controls.Controls.Btn_Switch();
		this.cbPersonal = new Controls.Controls.Btn_Switch();
		this.cbFolderAndDoc = new Controls.Controls.Btn_Switch();
		this.cbBranch = new Controls.Controls.Btn_Switch();
		this.txtURL = new Controls.Controls.TextBox_MB();
		this._label2 = new Controls.Controls.LabelMB();
		this.btnSelectFolder = new Controls.Controls.Button_5491();
		this.cbClipboard = new Controls.Controls.Btn_Switch();
		this.cbQRCode = new Controls.Controls.Btn_Switch();
		this.cbPhuongAn = new Controls.Controls.Btn_Switch();
		this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
		this.tableLayoutPanel1.SuspendLayout();
		base.SuspendLayout();
		this.lbUpdateReport.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.lbUpdateReport.Location = new System.Drawing.Point(12, 91);
		this.lbUpdateReport.Name = "lbUpdateReport";
		this.lbUpdateReport.Size = new System.Drawing.Size(548, 23);
		this.lbUpdateReport.TabIndex = 26;
		this.lbUpdateReport.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
		this.btnClose.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
		this.btnClose.ButtonType = global::Controls.Controls.ButtonType.Close;
		this.btnClose.Font = new System.Drawing.Font("Microsoft Sans Serif", 11f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.btnClose.Location = new System.Drawing.Point(622, 333);
		this.btnClose.Name = "btnClose";
		this.btnClose.Padding = new System.Windows.Forms.Padding(0, 0, 5, 0);
		this.btnClose.Size = new System.Drawing.Size(85, 32);
		this.btnClose.TabIndex = 25;
		this.btnClose.Text = "Đóng";
		this.btnClose.Click += new System.EventHandler(btnClose_Click);
		this.btnCreate.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
		this.btnCreate.ButtonType = global::Controls.Controls.ButtonType.Play;
		this.btnCreate.Font = new System.Drawing.Font("Microsoft Sans Serif", 11f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.btnCreate.Location = new System.Drawing.Point(8, 333);
		this.btnCreate.Name = "btnCreate";
		this.btnCreate.Padding = new System.Windows.Forms.Padding(0, 0, 5, 0);
		this.btnCreate.Size = new System.Drawing.Size(160, 32);
		this.btnCreate.TabIndex = 24;
		this.btnCreate.Text = "Tạo bản cập nhật";
		this.btnCreate.Click += new System.EventHandler(btnCreate_Click);
		this.txtDesc.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.txtDesc.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.txtDesc.Location = new System.Drawing.Point(12, 243);
		this.txtDesc.Name = "txtDesc";
		this.txtDesc.Size = new System.Drawing.Size(695, 84);
		this.txtDesc.TabIndex = 22;
		this.txtDesc.Text = "";
		this.txtDesc.TextChanged += new System.EventHandler(txtDesc_TextChanged);
		this._label1.AutoSize = true;
		this._label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._label1.Location = new System.Drawing.Point(12, 220);
		this._label1.Name = "_label1";
		this._label1.Size = new System.Drawing.Size(134, 20);
		this._label1.TabIndex = 21;
		this._label1.Text = "Nội dung cập nhật";
		//this.cbImExport.AutoSize = true;
		this.cbImExport.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f);
		this.cbImExport.Location = new System.Drawing.Point(234, 33);
		this.cbImExport.Name = "cbImExport";
		this.cbImExport.Size = new System.Drawing.Size(225, 24);
		this.cbImExport.TabIndex = 20;
		this.cbImExport.Label = "Cấu hình import/export";
		//this.cbImExport.UseVisualStyleBackColor = true;
		this.cbImExport.CheckedChanged += new System.EventHandler(cbImExport_CheckedChanged);
		//this.cbGeneral.AutoSize = true;
		this.cbGeneral.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f);
		this.cbGeneral.Location = new System.Drawing.Point(465, 3);
		this.cbGeneral.Name = "cbGeneral";
		this.cbGeneral.Size = new System.Drawing.Size(210, 24);
		this.cbGeneral.TabIndex = 19;
		this.cbGeneral.Label = "Thông tin thông dụng";
		//this.cbGeneral.UseVisualStyleBackColor = true;
		this.cbGeneral.CheckedChanged += new System.EventHandler(cbGeneral_CheckedChanged);
		//this.cbPersonal.AutoSize = true;
		this.cbPersonal.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f);
		this.cbPersonal.Location = new System.Drawing.Point(234, 3);
		this.cbPersonal.Name = "cbPersonal";
		this.cbPersonal.Size = new System.Drawing.Size(210, 24);
		this.cbPersonal.TabIndex = 17;
		this.cbPersonal.Label = "Thông tin người dùng";
		//this.cbPersonal.UseVisualStyleBackColor = true;
		this.cbPersonal.CheckedChanged += new System.EventHandler(cbPersonal_CheckedChanged);
		//this.cbFolderAndDoc.AutoSize = true;
		this.cbFolderAndDoc.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f);
		this.cbFolderAndDoc.Location = new System.Drawing.Point(3, 33);
		this.cbFolderAndDoc.Name = "cbFolderAndDoc";
		this.cbFolderAndDoc.Size = new System.Drawing.Size(169, 24);
		this.cbFolderAndDoc.TabIndex = 16;
		this.cbFolderAndDoc.Label = "Hồ sơ mẫu biểu";
		//this.cbFolderAndDoc.UseVisualStyleBackColor = true;
		this.cbFolderAndDoc.CheckedChanged += new System.EventHandler(cbFolder_CheckedChanged);
		//this.cbBranch.AutoSize = true;
		this.cbBranch.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f);
		this.cbBranch.Location = new System.Drawing.Point(3, 3);
		this.cbBranch.Name = "cbBranch";
		this.cbBranch.Size = new System.Drawing.Size(172, 24);
		this.cbBranch.TabIndex = 15;
		this.cbBranch.Label = "Thông tin chung";
		//this.cbBranch.UseVisualStyleBackColor = true;
		this.cbBranch.CheckedChanged += new System.EventHandler(cbBranch_CheckedChanged);
		this.txtURL.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.txtURL.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.txtURL.Label = null;
		this.txtURL.Location = new System.Drawing.Point(12, 60);
		this.txtURL.Name = "txtURL";
		this.txtURL.Size = new System.Drawing.Size(550, 26);
		this.txtURL.TabIndex = 14;
		this.txtURL.TextChanged += new System.EventHandler(txtURL_TextChanged);
		this._label2.AutoSize = true;
		this._label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._label2.Location = new System.Drawing.Point(12, 9);
		this._label2.Name = "_label2";
		this._label2.Size = new System.Drawing.Size(195, 20);
		this._label2.TabIndex = 13;
		this._label2.Text = "Thư mục chứa file cập nhật";
		this.btnSelectFolder.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		this.btnSelectFolder.ButtonType = global::Controls.Controls.ButtonType.OpenFolder;
		this.btnSelectFolder.Font = new System.Drawing.Font("Microsoft Sans Serif", 11f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.btnSelectFolder.Location = new System.Drawing.Point(568, 56);
		this.btnSelectFolder.Name = "btnSelectFolder";
		this.btnSelectFolder.Padding = new System.Windows.Forms.Padding(0, 0, 5, 0);
		this.btnSelectFolder.Size = new System.Drawing.Size(139, 32);
		this.btnSelectFolder.TabIndex = 12;
		this.btnSelectFolder.Text = "Chọn thư mục";
		this.btnSelectFolder.Click += new System.EventHandler(btnSelectFolder_Click);
		//this.cbClipboard.AutoSize = true;
		this.cbClipboard.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f);
		this.cbClipboard.Location = new System.Drawing.Point(3, 63);
		this.cbClipboard.Name = "cbClipboard";
		this.cbClipboard.Size = new System.Drawing.Size(192, 24);
		this.cbClipboard.TabIndex = 27;
		this.cbClipboard.Label = "Cấu hình Clipboard";
		//this.cbClipboard.UseVisualStyleBackColor = true;
		this.cbClipboard.CheckedChanged += new System.EventHandler(cbClipboard_CheckedChanged);
		//this.cbQRCode.AutoSize = true;
		this.cbQRCode.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f);
		this.cbQRCode.Location = new System.Drawing.Point(234, 63);
		this.cbQRCode.Name = "cbQRCode";
		this.cbQRCode.Size = new System.Drawing.Size(188, 24);
		this.cbQRCode.TabIndex = 28;
		this.cbQRCode.Label = "Cấu hình QR code";
		this.cbPhuongAn.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f);
		this.cbPhuongAn.Location = new System.Drawing.Point(465, 33);
		this.cbPhuongAn.Name = "cbPhuongAn";
		this.cbPhuongAn.Size = new System.Drawing.Size(188, 24);
		this.cbPhuongAn.TabIndex = 29;
		this.cbPhuongAn.Label = "Phương án, dự án";
		this.cbPhuongAn.CheckedChanged += new System.EventHandler(cbPhuongAn_CheckedChanged);
		//this.cbQRCode.UseVisualStyleBackColor = true;
		this.cbQRCode.CheckedChanged += new System.EventHandler(cbQRCode_CheckedChanged);
		this.tableLayoutPanel1.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.tableLayoutPanel1.ColumnCount = 3;
		this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.33333f));
		this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.33333f));
		this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.33333f));
		this.tableLayoutPanel1.Controls.Add(this.cbBranch, 0, 0);
		this.tableLayoutPanel1.Controls.Add(this.cbQRCode, 1, 2);
		this.tableLayoutPanel1.Controls.Add(this.cbPersonal, 1, 0);
		this.tableLayoutPanel1.Controls.Add(this.cbClipboard, 0, 2);
		this.tableLayoutPanel1.Controls.Add(this.cbGeneral, 2, 0);
		this.tableLayoutPanel1.Controls.Add(this.cbFolderAndDoc, 0, 1);
		this.tableLayoutPanel1.Controls.Add(this.cbImExport, 1, 1);
		this.tableLayoutPanel1.Controls.Add(this.cbPhuongAn, 2, 1);
		this.tableLayoutPanel1.Location = new System.Drawing.Point(12, 117);
		this.tableLayoutPanel1.Name = "tableLayoutPanel1";
		this.tableLayoutPanel1.RowCount = 3;
		this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 30f));
		this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 30f));
		this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 30f));
		this.tableLayoutPanel1.Size = new System.Drawing.Size(693, 90);
		this.tableLayoutPanel1.TabIndex = 29;
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
		base.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
		base.ClientSize = new System.Drawing.Size(719, 376);
		base.Controls.Add(this.tableLayoutPanel1);
		base.Controls.Add(this.lbUpdateReport);
		base.Controls.Add(this.btnClose);
		base.Controls.Add(this.btnCreate);
		base.Controls.Add(this.txtDesc);
		base.Controls.Add(this._label1);
		base.Controls.Add(this.txtURL);
		base.Controls.Add(this._label2);
		base.Controls.Add(this.btnSelectFolder);
		base.Name = "F_Update_Create";
		this.Text = "Tạo bản cập nhật";
		base.Load += new System.EventHandler(F_Update_Create_Load);
		this.tableLayoutPanel1.ResumeLayout(false);
		this.tableLayoutPanel1.PerformLayout();
		base.ResumeLayout(false);
		base.PerformLayout();
	}
}
