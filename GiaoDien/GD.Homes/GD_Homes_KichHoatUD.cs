using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using Controls.Controls;
using Controls.Forms;
using Controls.Interfaces;
using Ninject;
using Ninject.Parameters;
using Models.Enums;
using Models.Helpers;
using Models.Interfaces.Core;
using Models.Interfaces.Main;
using Models.Models.Core;
using Models.Models.Main;
using Models.ResourceFiles.Main;

namespace GD.Homes;

public class GD_Homes_KichHoatUD : BaseForm, IFormOwner, IActiveForm
{
	private IMainStartupBusiness _business;

	private IContainer components;

	private Label label1;

	private TextBox_MB _txt_AppId;

	private Label label2;

	private TextBox_MB _txt_Key;

	private Label label4;

	private LinkLabel _link_apc;

	private Button5491Old _bt_Close;

	private Button5491Old _bt_Active;

	private Label label5;

	private Label label6;

	private Label label7;

	private Label label3;

	private Button5491Old btnRestoreKey;

	private Button5491Old btnCopyAPCCode;

	private Label label8;

	private Label label11;

	public GD_Homes_KichHoatUD(IMainStartupBusiness business)
	{
		InitializeComponent();
		_business = business;
	}

	public GD_Homes_KichHoatUD Init(Form owner)
	{
		base.Owner = owner;
		_business.Init(this);
		return this;
	}

	public DialogResult ShowDialog(IFormOwner owner)
	{
		base.Owner = (Form)owner;
		return ShowDialog();
	}

	private void F_Main_Setup_Load(object sender, EventArgs e)
	{
		_txt_AppId.Text = HardwareInfoHelper.GetId();
	}

	private void _link_apc_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
	{
		Clipboard.SetText(_link_apc.Text);
		ShowMessage("Đã sao chép: " + _link_apc.Text);
	}

	private void _bt_Active_Click(object sender, EventArgs e)
	{
		_business.Active(FormCore.User, Resources.pro_pub, _txt_Key.Text, delegate(ResponseModel<ApcInfoModel> rep)
		{
			if (rep.Status == Status.Success)
			{
				ShowMessage(MainRes.ValidKey);
				FormCore.ApcInfoModel = rep.Data;
				base.DialogResult = DialogResult.OK;
				FormCore.MainForm.UpdateDays(FormCore.ApcInfoModel.Days);
				Close();
			}
			else
			{
				ShowMessage(rep.Message);
			}
		});
	}

	private void _bt_Close_Click(object sender, EventArgs e)
	{
		Close();
	}

	private void btnRestoreKey_Click(object sender, EventArgs e)
	{
		ILoading loading = MauBieuIoc.Kernel.Get<ILoading>(new IParameter[0]).Init(this);
		loading.DoWork += delegate(object loadingSender, DoWorkEventArgs eLoading)
		{
			LicenceInfoModel key = _business.GetKey(FormCore.User);
			eLoading.Result = key;
		};
		loading.RunWorkerCompleted += delegate(object loadingSender, RunWorkerCompletedEventArgs eLoading)
		{
			if (eLoading.Result is LicenceInfoModel licenceInfoModel)
			{
				_txt_Key.Text = licenceInfoModel.Key;
			}
			else
			{
				ShowMessage(MainRes.KeyNotFound);
			}
		};
		loading.RunWorkerAsync();
	}

	private void btnCopyAPCCode_Click(object sender, EventArgs e)
	{
		Clipboard.SetText(_txt_AppId.Text);
		ShowMessage("Copy mã APC thành công!");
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
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(GD.Homes.GD_Homes_KichHoatUD));
		this._bt_Active = new Controls.Controls.Button5491Old();
		this._bt_Close = new Controls.Controls.Button5491Old();
		this._link_apc = new System.Windows.Forms.LinkLabel();
		this._txt_Key = new Controls.Controls.TextBox_MB();
		this.label2 = new System.Windows.Forms.Label();
		this._txt_AppId = new Controls.Controls.TextBox_MB();
		this.label4 = new System.Windows.Forms.Label();
		this.label1 = new System.Windows.Forms.Label();
		this.label5 = new System.Windows.Forms.Label();
		this.label6 = new System.Windows.Forms.Label();
		this.label7 = new System.Windows.Forms.Label();
		this.label3 = new System.Windows.Forms.Label();
		this.btnRestoreKey = new Controls.Controls.Button5491Old();
		this.btnCopyAPCCode = new Controls.Controls.Button5491Old();
		this.label8 = new System.Windows.Forms.Label();
		this.label11 = new System.Windows.Forms.Label();
		base.SuspendLayout();
		this._bt_Active.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
		this._bt_Active.ButtonType = global::Controls.Controls.ButtonType.Done;
		this._bt_Active.Font = new System.Drawing.Font("Microsoft Sans Serif", 11f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._bt_Active.Image = (System.Drawing.Image)resources.GetObject("_bt_Active.Image");
		this._bt_Active.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
		this._bt_Active.Location = new System.Drawing.Point(413, 381);
		this._bt_Active.Name = "_bt_Active";
		this._bt_Active.Padding = new System.Windows.Forms.Padding(0, 0, 5, 0);
		this._bt_Active.Size = new System.Drawing.Size(118, 32);
		this._bt_Active.TabIndex = 3;
		this._bt_Active.Text = "&Kích hoạt";
		this._bt_Active.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
		this._bt_Active.UseVisualStyleBackColor = true;
		this._bt_Active.Click += new System.EventHandler(_bt_Active_Click);
		this._bt_Active.Visible = false;
		this._bt_Close.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
		this._bt_Close.ButtonType = global::Controls.Controls.ButtonType.Close;
		this._bt_Close.DialogResult = System.Windows.Forms.DialogResult.Cancel;
		this._bt_Close.Font = new System.Drawing.Font("Microsoft Sans Serif", 11f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._bt_Close.Image = (System.Drawing.Image)resources.GetObject("_bt_Close.Image");
		this._bt_Close.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
		this._bt_Close.Location = new System.Drawing.Point(538, 381);
		this._bt_Close.Name = "_bt_Close";
		this._bt_Close.Padding = new System.Windows.Forms.Padding(0, 0, 5, 0);
		this._bt_Close.Size = new System.Drawing.Size(86, 32);
		this._bt_Close.TabIndex = 3;
		this._bt_Close.Text = "&Thoát";
		this._bt_Close.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
		this._bt_Close.UseVisualStyleBackColor = true;
		this._bt_Close.Click += new System.EventHandler(_bt_Close_Click);
		this._bt_Close.Visible = false;
		this._link_apc.AutoSize = true;
		this._link_apc.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._link_apc.Location = new System.Drawing.Point(18, 50);
		this._link_apc.Name = "_link_apc";
		this._link_apc.Size = new System.Drawing.Size(160, 18);
		this._link_apc.TabIndex = 2;
		this._link_apc.TabStop = true;
		//this._link_apc.Text = "info.apcez@gmail.com";
		this._link_apc.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
		this._link_apc.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(_link_apc_LinkClicked);
		this._txt_Key.AcceptsReturn = true;
		this._txt_Key.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this._txt_Key.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._txt_Key.Label = null;
		this._txt_Key.Location = new System.Drawing.Point(22, 213);
		this._txt_Key.Multiline = true;
		this._txt_Key.Name = "_txt_Key";
		this._txt_Key.Visible = false;
		//this._txt_Key.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
		this._txt_Key.Size = new System.Drawing.Size(602, 130);
		this._txt_Key.TabIndex = 1;
		this.label2.AutoSize = true;
		this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.label2.Location = new System.Drawing.Point(20, 192);
		this.label2.Name = "label2";
		this.label2.Size = new System.Drawing.Size(101, 18);
		this.label2.TabIndex = 0;
		//this.label2.Text = "Key kích hoạt:";
		this._txt_AppId.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this._txt_AppId.Font = new System.Drawing.Font("Tahoma", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._txt_AppId.Label = null;
		this._txt_AppId.Location = new System.Drawing.Point(23, 163);
		this._txt_AppId.Name = "_txt_AppId";
		this._txt_AppId.ReadOnly = true;
		this._txt_AppId.Size = new System.Drawing.Size(478, 27);
		this._txt_AppId.TabIndex = 1;
		this._txt_AppId.Visible = false;
		this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.label4.Location = new System.Drawing.Point(18, 29);
		this.label4.Name = "label4";
		this.label4.Size = new System.Drawing.Size(587, 18);
		this.label4.TabIndex = 0;
		//this.label4.Text = "Để kích hoạt chương trình, vui lòng copy mã APC dưới đây và gửi email đến địa chỉ:";
		this.label4.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
		this.label1.AutoSize = true;
		this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.label1.Location = new System.Drawing.Point(19, 143);
		this.label1.Name = "label1";
		this.label1.Size = new System.Drawing.Size(181, 18);
		this.label1.TabIndex = 0;
		//this.label1.Text = "Mã APC của máy tính này:";
		this.label5.AutoSize = true;
		this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.label5.Location = new System.Drawing.Point(18, 71);
		this.label5.Name = "label5";
		this.label5.Size = new System.Drawing.Size(477, 18);
		this.label5.TabIndex = 4;
		//this.label5.Text = "Nội dung email xin ghi rõ “Dùng thử APC Pro” hoặc “Mua key APC Pro”.";
		this.label5.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
		this.label6.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.label6.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.label6.Location = new System.Drawing.Point(166, 9);
		this.label6.Name = "label6";
		this.label6.Size = new System.Drawing.Size(257, 18);
		this.label6.TabIndex = 7;
		this.label6.Text = "";
		this.label6.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		this.label7.AutoSize = true;
		this.label7.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.label7.Location = new System.Drawing.Point(174, 50);
		this.label7.Name = "label7";
		this.label7.Size = new System.Drawing.Size(270, 18);
		this.label7.TabIndex = 8;
		//this.label7.Text = "(miễn phí key dùng thử đầy đủ tính năng)";
		this.label3.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.label3.AutoSize = true;
		this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.label3.ForeColor = System.Drawing.Color.Red;
		this.label3.Location = new System.Drawing.Point(19, 346);
		this.label3.Name = "label3";
		this.label3.Size = new System.Drawing.Size(560, 18);
		this.label3.TabIndex = 11;
		//this.label3.Text = "Lưu ý: Vui lòng thiết lập ngày giờ của máy tính một cách chính xác trước khi kích hoạt";
		this.btnRestoreKey.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
		this.btnRestoreKey.ButtonType = global::Controls.Controls.ButtonType.Check;
		this.btnRestoreKey.Font = new System.Drawing.Font("Microsoft Sans Serif", 11f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.btnRestoreKey.Image = (System.Drawing.Image)resources.GetObject("btnRestoreKey.Image");
		this.btnRestoreKey.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
		this.btnRestoreKey.Location = new System.Drawing.Point(22, 379);
		this.btnRestoreKey.Name = "btnRestoreKey";
		this.btnRestoreKey.Padding = new System.Windows.Forms.Padding(0, 0, 5, 0);
		this.btnRestoreKey.Size = new System.Drawing.Size(164, 32);
		this.btnRestoreKey.TabIndex = 12;
		this.btnRestoreKey.Text = "Khôi phục lại Key";
		this.btnRestoreKey.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
		this.btnRestoreKey.UseVisualStyleBackColor = true;
		this.btnRestoreKey.Click += new System.EventHandler(btnRestoreKey_Click);
		this.btnRestoreKey.Visible = false;
		this.btnCopyAPCCode.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		this.btnCopyAPCCode.ButtonType = global::Controls.Controls.ButtonType.None;
		this.btnCopyAPCCode.Font = new System.Drawing.Font("Microsoft Sans Serif", 11f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.btnCopyAPCCode.Location = new System.Drawing.Point(507, 163);
		this.btnCopyAPCCode.Name = "btnCopyAPCCode";
		this.btnCopyAPCCode.Size = new System.Drawing.Size(118, 28);
		this.btnCopyAPCCode.TabIndex = 13;
		this.btnCopyAPCCode.Text = "Copy mã máy";
		this.btnCopyAPCCode.UseVisualStyleBackColor = true;
		this.btnCopyAPCCode.Visible = false;
		this.btnCopyAPCCode.Click += new System.EventHandler(btnCopyAPCCode_Click);
		this.label8.AutoSize = true;
		this.label8.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.label8.Location = new System.Drawing.Point(18, 92);
		this.label8.Name = "label8";
		this.label8.Size = new System.Drawing.Size(396, 18);
		this.label8.TabIndex = 15;
		//this.label8.Text = "Hệ thống sẽ tự động phản hồi khi nhận được email của bạn.";
		this.label11.AutoSize = true;
		this.label11.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.label11.Location = new System.Drawing.Point(18, 113);
		this.label11.Name = "label11";
		this.label11.Size = new System.Drawing.Size(544, 18);
		this.label11.TabIndex = 19;
		//this.label11.Text = "Mã máy của mỗi máy tính sẽ khác nhau tùy thuộc vào thông số kỹ thuật của máy.";
		this.label11.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
		base.AcceptButton = this._bt_Active;
		base.AutoScaleDimensions = new System.Drawing.SizeF(6f, 13f);
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		base.CancelButton = this._bt_Close;
		base.ClientSize = new System.Drawing.Size(644, 425);
		base.ControlBox = false;
		base.Controls.Add(this.label11);
		base.Controls.Add(this.label8);
		base.Controls.Add(this.btnCopyAPCCode);
		base.Controls.Add(this.btnRestoreKey);
		base.Controls.Add(this.label3);
		base.Controls.Add(this.label7);
		base.Controls.Add(this.label6);
		base.Controls.Add(this.label5);
		base.Controls.Add(this._bt_Active);
		base.Controls.Add(this._bt_Close);
		base.Controls.Add(this._link_apc);
		base.Controls.Add(this._txt_Key);
		base.Controls.Add(this.label2);
		base.Controls.Add(this._txt_AppId);
		base.Controls.Add(this.label4);
		base.Controls.Add(this.label1);
		base.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
		base.Name = "F_Main_Setup";
		this.Text = "Kích hoạt ứng dụng";
		base.Load += new System.EventHandler(F_Main_Setup_Load);
		base.ResumeLayout(false);
		base.PerformLayout();
	}
}
