using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using Controls.Controls;
using Controls.Forms;
using Models.Interfaces.Utility;
using Models.Models.Core;
using Models.Models.Utility;
using Models.ResourceFiles.Messages;
using Sunny.UI;

namespace GD.Tienich;

public class GD_Tienich_QRCodeGroupConfigUpsert : BaseForm
{
	private IUtilityService _utilityService;

	private IContainer components;

	private LabelMB lbName;

	private TextBox_MB txtGroupName;

	private Button_5491 btnClose;

	private Button_5491 btnSave;

	public QRCodeGroupConfigModel Model { get; set; }

	public Action SuccessAction { get; set; }

	public GD_Tienich_QRCodeGroupConfigUpsert(IUtilityService utilityService)
	{
		InitializeComponent();
		_utilityService = utilityService;
	}

	private void btnClose_Click(object sender, EventArgs e)
	{
		Close();
	}

	private void F_Utility_QRCodeGroupConfigUpsert_Load(object sender, EventArgs e)
	{
		txtGroupName.Text = Model.GroupName;
		QRCodeGroupConfigModel model = Model;
		if (model != null && model.Id > 0)
		{
			Text = "Sửa cấu hình nhóm Scan QR Code";
		}
		else
		{
			Text = "Thêm cấu hình nhóm Scan QR Code";
		}
	}

	private void btnSave_Click(object sender, EventArgs e)
	{
		Model.GroupName = txtGroupName.Text.Trim();
		ResponseModel responseModel = _utilityService.SaveQRCodeGroup(FormCore.User, Model);
		if (responseModel.IsSuccess)
		{
			SuccessAction?.Invoke();
			this.ShowSuccessTip(Res_Messages.UpdateSuccess);
			Close();
		}
		else
		{
            this.ShowErrorDialog(Res_Warning.ErrorTitle, responseModel.Message, UIStyle.Red, true, 3000);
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
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(GD.Tienich.GD_Tienich_QRCodeGroupConfigUpsert));
		this.lbName = new Controls.Controls.LabelMB();
		this.txtGroupName = new Controls.Controls.TextBox_MB();
		this.btnClose = new Controls.Controls.Button_5491();
		this.btnSave = new Controls.Controls.Button_5491();
		base.SuspendLayout();
		this.lbName.Anchor = System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Top;
		this.lbName.AutoSize = true;
		this.lbName.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.lbName.Location = new System.Drawing.Point(12, 35);
		this.lbName.Name = "lbName";
		this.lbName.Size = new System.Drawing.Size(75, 18);
		this.lbName.TabIndex = 0;
		this.lbName.Text = "Tên nhóm";
		this.txtGroupName.Anchor = System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Top;
        this.txtGroupName.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.txtGroupName.Label = null;
		this.txtGroupName.Location = new System.Drawing.Point(12, 60);
		this.txtGroupName.Name = "txtGroupName";
		this.txtGroupName.Size = new System.Drawing.Size(412, 26);
		this.txtGroupName.TabIndex = 1;
		this.btnClose.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
		this.btnClose.ButtonType = global::Controls.Controls.ButtonType.Close;
		this.btnClose.DialogResult = System.Windows.Forms.DialogResult.Cancel;
		this.btnClose.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.btnClose.Location = new System.Drawing.Point(337, 84);
		this.btnClose.Name = "btnClose";
		this.btnClose.Padding = new System.Windows.Forms.Padding(0, 0, 5, 0);
		this.btnClose.Size = new System.Drawing.Size(87, 32);
		this.btnClose.TabIndex = 16;
		this.btnClose.Text = "Đóng";
		this.btnClose.Click += new System.EventHandler(btnClose_Click);
		this.btnSave.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
		this.btnSave.ButtonType = global::Controls.Controls.ButtonType.Done;
		this.btnSave.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.btnSave.Location = new System.Drawing.Point(253, 84);
		this.btnSave.Name = "btnSave";
		this.btnSave.Padding = new System.Windows.Forms.Padding(0, 0, 5, 0);
		this.btnSave.Size = new System.Drawing.Size(76, 32);
		this.btnSave.TabIndex = 15;
		this.btnSave.Text = "Lưu";
		this.btnSave.Click += new System.EventHandler(btnSave_Click);
		base.AcceptButton = this.btnSave;
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
		base.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
		base.CancelButton = this.btnClose;
		base.ClientSize = new System.Drawing.Size(436, 128);
		base.Controls.Add(this.btnClose);
		base.Controls.Add(this.btnSave);
		base.Controls.Add(this.txtGroupName);
		base.Controls.Add(this.lbName);
		base.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
		base.MaximizeBox = false;
		base.MinimizeBox = false;
		base.Name = "F_Utility_QRCodeGroupConfigUpsert";
		this.Text = "Thêm cấu hình nhóm Scan QR Code";
		base.Load += new System.EventHandler(F_Utility_QRCodeGroupConfigUpsert_Load);
		base.ResumeLayout(false);
		base.PerformLayout();
	}
}
