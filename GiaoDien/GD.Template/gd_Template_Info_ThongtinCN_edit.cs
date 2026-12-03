using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using Controls.Controls;
using Controls.Forms;
using Models.Enums;
using Models.Interfaces.Info;
using Models.Models.Core;
using Models.Models.User;
using Models.ResourceFiles.Messages;
using Sunny.UI;

namespace GD.Template;

public class gd_Template_Info_ThongtinCN_edit : BaseForm
{
	private IInfoService _infoService;

	private IContainer components;

	private TextBox_5491 txtName;

	private TextBox_5491 txtIDX;

	private Button_5491 btnClose;

	private Button_5491 btnSave;

	public EventHandler SuccessCallBack { get; set; }

	public gd_Template_Info_ThongtinCN_edit(IInfoService infoService)
	{
		InitializeComponent();
		_infoService = infoService;
	}

	public void LoadData(int idx, string title)
	{
		txtIDX.Text = idx.ToString();
		txtName.Text = title;
	}

	private void btnSave_Click(object sender, EventArgs e)
	{
		ResponseModel responseModel = _infoService.UpdateSite(FormCore.User, new InfoSiteModel
		{
			Id = int.Parse(txtIDX.Text),
			Title = txtName.Text
		});
		if (responseModel.Status == Status.Success)
		{
			SuccessCallBack?.Invoke(this, null);
			this.ShowSuccessTip(Res_Messages.UpdateSuccess);
            Close();
		}
		else
		{
            //ShowError(responseModel.Message);
            this.ShowErrorTip(responseModel.Message);
        }
	}

	private void btnClose_Click(object sender, EventArgs e)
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
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(GD.Template.gd_Template_Info_ThongtinCN_edit));
		this.txtName = new Controls.Controls.TextBox_5491();
		this.txtIDX = new Controls.Controls.TextBox_5491();
		this.btnClose = new Controls.Controls.Button_5491();
		this.btnSave = new Controls.Controls.Button_5491();
		base.SuspendLayout();
		this.txtName.HideLabel = false;
        this.txtName.Anchor = (System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right);
        this.txtName.Label = "Tên chi nhánh";
		this.txtName.Location = new System.Drawing.Point(23, 105);
		this.txtName.Margin = new System.Windows.Forms.Padding(4);
		this.txtName.Name = "txtName";
		this.txtName.ReadOnly = false;
		this.txtName.Size = new System.Drawing.Size(512, 60);
		this.txtName.TabIndex = 4;
		this.txtName.UseSystemPasswordChar = false;
		this.txtIDX.HideLabel = false;
        this.txtIDX.Anchor = (System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right);
        this.txtIDX.Label = "ID";
		this.txtIDX.Location = new System.Drawing.Point(23, 36);
		this.txtIDX.Margin = new System.Windows.Forms.Padding(4);
		this.txtIDX.Name = "txtIDX";
		this.txtIDX.ReadOnly = true;
		this.txtIDX.Size = new System.Drawing.Size(512, 60);
		this.txtIDX.TabIndex = 7;
		this.txtIDX.UseSystemPasswordChar = false;
		this.btnClose.ButtonType = global::Controls.Controls.ButtonType.Close;
		this.btnClose.DialogResult = System.Windows.Forms.DialogResult.Cancel;
		this.btnClose.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.btnClose.Location = new System.Drawing.Point(445, 193);
		this.btnClose.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
		this.btnClose.Name = "btnClose";
		this.btnClose.Padding = new System.Windows.Forms.Padding(0, 0, 5, 0);
		this.btnClose.Size = new System.Drawing.Size(85, 32);
		this.btnClose.TabIndex = 6;
		this.btnClose.Text = "Đóng";
		this.btnClose.Click += new System.EventHandler(btnClose_Click);
		this.btnSave.ButtonType = global::Controls.Controls.ButtonType.Done;
		this.btnSave.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.btnSave.Location = new System.Drawing.Point(360, 193);
		this.btnSave.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
		this.btnSave.Name = "btnSave";
		this.btnSave.Padding = new System.Windows.Forms.Padding(0, 0, 5, 0);
		this.btnSave.Size = new System.Drawing.Size(77, 32);
		this.btnSave.TabIndex = 5;
		this.btnSave.Text = "Lưu";
		this.btnSave.Click += new System.EventHandler(btnSave_Click);
		base.AcceptButton = this.btnSave;
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
		base.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
		base.CancelButton = this.btnClose;
		base.ClientSize = new System.Drawing.Size(558, 238);
		base.Controls.Add(this.txtName);
		base.Controls.Add(this.txtIDX);
		base.Controls.Add(this.btnClose);
		base.Controls.Add(this.btnSave);
		base.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
		base.MaximizeBox = false;
		base.MinimizeBox = false;
		base.Name = "f_info_site_edit";
		this.Text = "Sửa thông tin chi nhánh";
		base.ResumeLayout(false);
	}
}
