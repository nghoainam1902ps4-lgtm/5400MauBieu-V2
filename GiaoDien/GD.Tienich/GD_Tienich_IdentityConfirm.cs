using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using Controls.Controls;
using Controls.Forms;
using Models.ResourceFiles.Messages;
using Sunny.UI;

namespace GD.Tienich;

public class GD_Tienich_IdentityConfirm : BaseForm
{
	private IContainer components;

	private Button_5491 btnClose;

	private Button_5491 btnConfirm;

	private TextBox_MB txtIdentity;

	public string Result { get; set; }

	public string ErrorMessage { get; set; }

	public Button_5491 BtnConfirm => btnConfirm;

	public bool IsConfirm { get; set; }

	public GD_Tienich_IdentityConfirm()
	{
		InitializeComponent();
	}

	private void btnClose_Click(object sender, EventArgs e)
	{
		IsConfirm = false;
		Close();
	}

	private void btnConfirm_Click(object sender, EventArgs e)
	{
		if (string.IsNullOrWhiteSpace(txtIdentity.Text.Trim()) && !string.IsNullOrWhiteSpace(ErrorMessage))
		{
			ShowError(ErrorMessage);
			return;
		}
		Result = txtIdentity.Text.Trim();
		IsConfirm = true;
        this.ShowSuccessTip(Res_Messages.UpdateSuccess);
        Close();
	}

	private void F_Utility_IdentityConfirm_Shown(object sender, EventArgs e)
	{
		txtIdentity.Text = Result;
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
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(GD.Tienich.GD_Tienich_IdentityConfirm));
		this.btnClose = new Controls.Controls.Button_5491();
		this.btnConfirm = new Controls.Controls.Button_5491();
		this.txtIdentity = new Controls.Controls.TextBox_MB();
		base.SuspendLayout();
		this.btnClose.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
		this.btnClose.ButtonType = global::Controls.Controls.ButtonType.Close;
		this.btnClose.DialogResult = System.Windows.Forms.DialogResult.None;
		this.btnClose.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.btnClose.Text = "Đóng";
		this.btnClose.Location = new System.Drawing.Point(229, 52);
		this.btnClose.Name = "btnClose";
		this.btnClose.Size = new System.Drawing.Size(84, 32);
		this.btnClose.TabIndex = 2;
		this.btnClose.Click += new System.EventHandler(btnClose_Click);
		this.btnConfirm.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
		this.btnConfirm.ButtonType = global::Controls.Controls.ButtonType.Done;
		this.btnConfirm.DialogResult = System.Windows.Forms.DialogResult.None;
		this.btnConfirm.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.btnConfirm.Text = "Xác nhận";
		this.btnConfirm.Location = new System.Drawing.Point(113, 52);
		this.btnConfirm.Name = "btnConfirm";
		this.btnConfirm.Size = new System.Drawing.Size(110, 32);
		this.btnConfirm.TabIndex = 1;
		this.btnConfirm.Click += new System.EventHandler(btnConfirm_Click);
		this.txtIdentity.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.txtIdentity.Label = null;
		this.txtIdentity.Location = new System.Drawing.Point(12, 36);
		this.txtIdentity.Name = "txtIdentity";
		this.txtIdentity.Size = new System.Drawing.Size(301, 26);
		this.txtIdentity.TabIndex = 0;
		base.AcceptButton = this.btnConfirm;
		base.AutoScaleDimensions = new System.Drawing.SizeF(6f, 13f);
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		base.ClientSize = new System.Drawing.Size(325, 96);
		base.ControlBox = false;
		base.Controls.Add(this.txtIdentity);
		base.Controls.Add(this.btnClose);
		base.Controls.Add(this.btnConfirm);
		base.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
		base.Name = "F_Utility_IdentityConfirm";
		this.Text = "";
		base.Shown += new System.EventHandler(F_Utility_IdentityConfirm_Shown);
		base.ResumeLayout(false);
		base.PerformLayout();
	}
}
