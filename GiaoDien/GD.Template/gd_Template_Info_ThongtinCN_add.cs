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

public class gd_Template_Info_ThongtinCN_add : BaseForm
{
	private IInfoService _infoService;

	private IContainer components;

	private TextBox_5491 txtName;

	private TextBox_5491 txtIDX;

	private Button_5491 _btClose;

	private Button_5491 _btSave;

	public EventHandler SuccessCallBack { get; set; }

	public gd_Template_Info_ThongtinCN_add(IInfoService infoService)
	{
		InitializeComponent();
		_infoService = infoService;
	}

	private void f_info_site_add_Load(object sender, EventArgs e)
	{
		int siteIDX = _infoService.GetSiteIDX(FormCore.User);
		txtIDX.Text = siteIDX.ToString();
		txtName.Focus();
	}

	private void _btSave_Click(object sender, EventArgs e)
	{
		ResponseModel responseModel = _infoService.InsertSite(FormCore.User, new InfoSiteModel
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
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(GD.Template.gd_Template_Info_ThongtinCN_add));
		this.txtName = new Controls.Controls.TextBox_5491();
		this.txtIDX = new Controls.Controls.TextBox_5491();
		this._btClose = new Controls.Controls.Button_5491();
		this._btSave = new Controls.Controls.Button_5491();
		base.SuspendLayout();
		this.txtName.HideLabel = false;
		this.txtName.Anchor = (System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right);
        this.txtName.Label = "Tên chi nhánh";
		this.txtName.Location = new System.Drawing.Point(13, 105);
		this.txtName.Margin = new System.Windows.Forms.Padding(4);
		this.txtName.Name = "txtName";
		this.txtName.ReadOnly = false;
		this.txtName.Size = new System.Drawing.Size(530, 60);
		this.txtName.TabIndex = 0;
		this.txtName.UseSystemPasswordChar = false;
		this.txtIDX.HideLabel = false;
		this.txtIDX.Anchor = (System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right);
        this.txtIDX.Label = "ID";
		this.txtIDX.Location = new System.Drawing.Point(13, 36);
		this.txtIDX.Margin = new System.Windows.Forms.Padding(4);
		this.txtIDX.Name = "txtIDX";
		this.txtIDX.ReadOnly = true;
		this.txtIDX.Size = new System.Drawing.Size(530, 60);
		this.txtIDX.TabIndex = 3;
		this.txtIDX.UseSystemPasswordChar = false;
		this._btClose.Anchor = (System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right);
        this._btClose.ButtonType = global::Controls.Controls.ButtonType.Close;
		this._btClose.DialogResult = System.Windows.Forms.DialogResult.Cancel;
		this._btClose.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._btClose.Location = new System.Drawing.Point(440, 193);
		this._btClose.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
		this._btClose.Name = "_btClose";
		this._btClose.Padding = new System.Windows.Forms.Padding(0, 0, 5, 0);
		this._btClose.Size = new System.Drawing.Size(85, 32);
		this._btClose.TabIndex = 2;
		this._btClose.Text = "Đóng";
		this._btClose.Click += new System.EventHandler(_btClose_Click);
		this._btSave.Anchor = (System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right);
        this._btSave.ButtonType = global::Controls.Controls.ButtonType.Done;
		this._btSave.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._btSave.Location = new System.Drawing.Point(355, 193);
		this._btSave.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
		this._btSave.Name = "_btSave";
		this._btSave.Padding = new System.Windows.Forms.Padding(0, 0, 5, 0);
		this._btSave.Size = new System.Drawing.Size(77, 32);
		this._btSave.TabIndex = 1;
		this._btSave.Text = "Lưu";
		this._btSave.Click += new System.EventHandler(_btSave_Click);
		base.AcceptButton = this._btSave;
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
		base.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
		base.CancelButton = this._btClose;
		base.ClientSize = new System.Drawing.Size(558, 238);
		base.Controls.Add(this.txtName);
		base.Controls.Add(this.txtIDX);
		base.Controls.Add(this._btClose);
		base.Controls.Add(this._btSave);
		base.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
		base.MaximizeBox = false;
		base.MinimizeBox = false;
		base.Name = "f_info_site_add";
		this.Text = "Thêm chi nhánh";
		base.Load += new System.EventHandler(f_info_site_add_Load);
		base.ResumeLayout(false);
	}
}
