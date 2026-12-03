using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using Controls.Controls;
using Controls.Forms;
using Ninject;
using Ninject.Parameters;
using Models.Helpers;

namespace GD.Homes;

public class GD_Homes_ReportDay_Key : BaseForm
{
	private IContainer components;

	private LabelMB _label1;

	private Button_5491 btnClose;

	public LabelMB txtReday;

	private Button_5491 btnView;

	public GD_Homes_ReportDay_Key()
	{
		InitializeComponent();
	}

	private void btnClose_Click(object sender, EventArgs e)
	{
		Close();
	}

	private void btnView_Click(object sender, EventArgs e)
	{
		MauBieuIoc.Kernel.Get<GD_Homes_KichHoatUD>(new IParameter[0]).Show(this);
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
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(GD.Homes.GD_Homes_ReportDay_Key));
		this.txtReday = new Controls.Controls.LabelMB();
		this._label1 = new Controls.Controls.LabelMB();
		this.btnClose = new Controls.Controls.Button_5491();
		this.btnView = new Controls.Controls.Button_5491();
		base.SuspendLayout();
		this.txtReday.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.txtReday.ForeColor = System.Drawing.Color.Red;
		this.txtReday.Location = new System.Drawing.Point(12, 8);
		this.txtReday.Name = "txtReday";
		this.txtReday.Size = new System.Drawing.Size(375, 23);
		this.txtReday.TabIndex = 0;
		this._label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._label1.Location = new System.Drawing.Point(12, 36);
		this._label1.Name = "_label1";
		this._label1.Size = new System.Drawing.Size(373, 44);
		this._label1.TabIndex = 1;
		this._label1.Text = "Để biết thông tin kích hoạt xin vui lòng xem tại menu Hệ thống\\Kích hoạt ứng dụng";
		this._label1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
		this.btnClose.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
		this.btnClose.ButtonType = global::Controls.Controls.ButtonType.Close;
		this.btnClose.Font = new System.Drawing.Font("Microsoft Sans Serif", 11f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.btnClose.Location = new System.Drawing.Point(299, 83);
		this.btnClose.Name = "btnClose";
		this.btnClose.Size = new System.Drawing.Size(85, 32);
		this.btnClose.TabIndex = 3;
		this.btnClose.Text = "Đóng";
		this.btnClose.Click += new System.EventHandler(btnClose_Click);
		this.btnView.ButtonType = global::Controls.Controls.ButtonType.None;
		this.btnView.Symbol = 0;
		this.btnView.Font = new System.Drawing.Font("Microsoft Sans Serif", 11f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		// Neo cùng góc với nút Đóng, nếu không khi form giãn ra hai nút lệch hàng
		this.btnView.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
		this.btnView.Location = new System.Drawing.Point(205, 83);
		this.btnView.Name = "btnView";
		this.btnView.Size = new System.Drawing.Size(88, 32);
		this.btnView.TabIndex = 4;
		this.btnView.Text = "Xem";
		this.btnView.Click += new System.EventHandler(btnView_Click);
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
		base.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
		base.ClientSize = new System.Drawing.Size(392, 121);
		base.Controls.Add(this.btnView);
		base.Controls.Add(this.btnClose);
		base.Controls.Add(this._label1);
		base.Controls.Add(this.txtReday);
		base.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
		base.MaximizeBox = false;
		base.MinimizeBox = false;
		base.Name = "F_Main_RemainDay";
		this.Text = "Thông báo";
		base.ResumeLayout(false);
	}
}
