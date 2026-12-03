using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using Controls.Controls;
using Controls.Forms;
using Models.ResourceFiles.Messages;
using Sunny.UI;

namespace GD.Hoso;

public class gd_Hoso_Danhsach_Rename : BaseForm
{
	private IContainer components;

	private TextBox_5491 txtName;

	private Button_5491 btnOK;

	private Button_5491 btnCancel;

	public static string NewName { get; set; }

	public gd_Hoso_Danhsach_Rename()
	{
		InitializeComponent();
	}

	public void Init(string OldName)
	{
		NewName = string.Empty;
		txtName.Text = OldName;
	}

	private void btnOK_Click(object sender, EventArgs e)
	{
		NewName = txtName.Text;
		this.ShowSuccessTip(Res_Messages.UpdateSuccess);
		Close();
	}

	private void btnCancel_Click(object sender, EventArgs e)
	{
		NewName = string.Empty;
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
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(GD.Hoso.gd_Hoso_Danhsach_Rename));
		this.txtName = new Controls.Controls.TextBox_5491();
		this.btnOK = new Controls.Controls.Button_5491();
		this.btnCancel = new Controls.Controls.Button_5491();
		base.SuspendLayout();
		this.txtName.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
        this.txtName.HideLabel = false;
		this.txtName.Label = "Tên mới";
		this.txtName.Location = new System.Drawing.Point(13, 35);
		this.txtName.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
		this.txtName.Name = "txtName";
		this.txtName.ReadOnly = false;
		this.txtName.Size = new System.Drawing.Size(346, 60);
		this.txtName.TabIndex = 0;
		this.txtName.UseSystemPasswordChar = false;
		this.btnOK.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
        this.btnOK.ButtonType = global::Controls.Controls.ButtonType.Done;
		this.btnOK.DialogResult = System.Windows.Forms.DialogResult.None;
		this.btnOK.Text = "Xác nhận";
		this.btnOK.Location = new System.Drawing.Point(136, 110);
		this.btnOK.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
		this.btnOK.Name = "btnOK";
		this.btnOK.Size = new System.Drawing.Size(110, 32);
		this.btnOK.TabIndex = 1;
		this.btnOK.Click += new System.EventHandler(btnOK_Click);
		this.btnCancel.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
        this.btnCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
        this.btnCancel.ButtonType = global::Controls.Controls.ButtonType.Close;
		this.btnCancel.DialogResult = System.Windows.Forms.DialogResult.None;
		this.btnCancel.Text = "Hủy bỏ";
		this.btnCancel.Location = new System.Drawing.Point(249, 110);
		this.btnCancel.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
		this.btnCancel.Name = "btnCancel";
		this.btnCancel.Size = new System.Drawing.Size(110, 32);
		this.btnCancel.TabIndex = 2;
		this.btnCancel.Click += new System.EventHandler(btnCancel_Click);
		base.AcceptButton = this.btnOK;
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
		base.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
		base.CancelButton = this.btnCancel;
		base.ClientSize = new System.Drawing.Size(372, 150);
		base.ControlBox = false;
		base.Controls.Add(this.btnCancel);
		base.Controls.Add(this.btnOK);
		base.Controls.Add(this.txtName);
		this.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		base.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
		base.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
		base.Name = "f_Popup_Change_Name";
		base.ShowIcon = false;
		base.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
		this.Text = "Đổi tên danh sách";
		base.ResumeLayout(false);
	}
}
