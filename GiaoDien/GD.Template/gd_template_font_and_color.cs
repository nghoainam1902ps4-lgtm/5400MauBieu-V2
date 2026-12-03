using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using Controls.Controls;
using Controls.Forms;
using Sunny.UI;
using Models.ResourceFiles.Messages;

namespace GD.Template;

public class gd_template_font_and_color : BaseForm
{
	private IContainer components;

	private TextBox_5491 txtFontColor;

	private Button_5491 btnFontColor;

	private TextBox_5491 _txtColor;

	private Button_5491 _btColor;

	private Button_5491 _btClose;

	private Button_5491 _btSave;

	private LabelMB _label1;

	public Action<string, string> SuccessFunc { get; set; }

	public gd_template_font_and_color()
	{
		InitializeComponent();
	}

	private void _btColor_Click(object sender, EventArgs e)
	{
		ColorDialog colorDialog = new ColorDialog();
		if (colorDialog.ShowDialog() == DialogResult.OK)
		{
			_txtColor.Text = colorDialog.Color.ToArgb().ToString();
			//_txtColor.BackColor = colorDialog.Color;
			_txtColor.FillColor = colorDialog.Color;
		}
	}

	private void btnFontColor_Click(object sender, EventArgs e)
	{
		ColorDialog colorDialog = new ColorDialog();
		if (colorDialog.ShowDialog() == DialogResult.OK)
		{
			txtFontColor.Text = colorDialog.Color.ToArgb().ToString();
			txtFontColor.ForeColor = colorDialog.Color;
		}
	}

	private void _btClose_Click(object sender, EventArgs e)
	{
		Close();
	}

	private void _btSave_Click(object sender, EventArgs e)
	{
		SuccessFunc?.Invoke(_txtColor.Text, txtFontColor.Text);
		this.ShowSuccessTip(Res_Messages.UpdateSuccess);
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
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(GD.Template.gd_template_font_and_color));
		this.txtFontColor = new Controls.Controls.TextBox_5491();
		this.btnFontColor = new Controls.Controls.Button_5491();
		this._txtColor = new Controls.Controls.TextBox_5491();
		this._btColor = new Controls.Controls.Button_5491();
		this._btClose = new Controls.Controls.Button_5491();
		this._btSave = new Controls.Controls.Button_5491();
		this._label1 = new Controls.Controls.LabelMB();
		base.SuspendLayout();
		this.txtFontColor.Anchor = System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right | System.Windows.Forms.AnchorStyles.Top;
        this.txtFontColor.HideLabel = false;
		this.txtFontColor.Label = "Màu chữ";
		this.txtFontColor.Location = new System.Drawing.Point(303, 35);
		this.txtFontColor.Margin = new System.Windows.Forms.Padding(4);
		this.txtFontColor.Name = "txtFontColor";
		this.txtFontColor.ReadOnly = false;
		this.txtFontColor.Size = new System.Drawing.Size(296, 60);
		this.txtFontColor.TabIndex = 26;
		this.txtFontColor.UseSystemPasswordChar = false;
		this.btnFontColor.Anchor = System.Windows.Forms.AnchorStyles.Right | System.Windows.Forms.AnchorStyles.Bottom;
        this.btnFontColor.ButtonType = global::Controls.Controls.ButtonType.Color;
		this.btnFontColor.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.btnFontColor.Location = new System.Drawing.Point(382, 64);
		this.btnFontColor.Margin = new System.Windows.Forms.Padding(4);
		this.btnFontColor.Name = "btnFontColor";
		this.btnFontColor.Padding = new System.Windows.Forms.Padding(0, 0, 5, 0);
		this.btnFontColor.Size = new System.Drawing.Size(150, 30);
		this.btnFontColor.TabIndex = 27;
		this.btnFontColor.Text = "Chọn màu &Font";
		this.btnFontColor.Click += new System.EventHandler(btnFontColor_Click);
		this._txtColor.Anchor = System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right | System.Windows.Forms.AnchorStyles.Top;
		this._txtColor.HideLabel = false;
		this._txtColor.Label = "Màu nền";
		this._txtColor.Location = new System.Drawing.Point(13, 35);
		this._txtColor.Margin = new System.Windows.Forms.Padding(4);
		this._txtColor.Name = "_txtColor";
		this._txtColor.ReadOnly = false;
		this._txtColor.Size = new System.Drawing.Size(270, 60);
		this._txtColor.TabIndex = 24;
		this._txtColor.UseSystemPasswordChar = false;
		this._btColor.Anchor = System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Bottom;
        this._btColor.ButtonType = global::Controls.Controls.ButtonType.Color;
		this._btColor.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._btColor.Location = new System.Drawing.Point(75, 64);
		this._btColor.Margin = new System.Windows.Forms.Padding(4);
		this._btColor.Name = "_btColor";
		this._btColor.Padding = new System.Windows.Forms.Padding(0, 0, 5, 0);
		this._btColor.Size = new System.Drawing.Size(150, 30);
		this._btColor.TabIndex = 25;
		this._btColor.Text = "Chọn màu &Nền";
		this._btColor.Click += new System.EventHandler(_btColor_Click);
		this._btClose.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
		this._btClose.ButtonType = global::Controls.Controls.ButtonType.Close;
		this._btClose.DialogResult = System.Windows.Forms.DialogResult.Cancel;
		this._btClose.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._btClose.Location = new System.Drawing.Point(514, 116);
		this._btClose.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
		this._btClose.Name = "_btClose";
		this._btClose.Padding = new System.Windows.Forms.Padding(0, 0, 5, 0);
		this._btClose.Size = new System.Drawing.Size(87, 32);
		this._btClose.TabIndex = 29;
		this._btClose.Text = "Đón&g";
		this._btClose.Click += new System.EventHandler(_btClose_Click);
		this._btSave.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
		this._btSave.ButtonType = global::Controls.Controls.ButtonType.Done;
		this._btSave.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._btSave.Location = new System.Drawing.Point(430, 116);
		this._btSave.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
		this._btSave.Name = "_btSave";
		this._btSave.Padding = new System.Windows.Forms.Padding(0, 0, 5, 0);
		this._btSave.Size = new System.Drawing.Size(76, 32);
		this._btSave.TabIndex = 28;
		this._btSave.Text = "&Lưu";
		this._btSave.Click += new System.EventHandler(_btSave_Click);
		this._label1.Anchor = System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Bottom;
		this._label1.AutoSize = true;
		this._label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._label1.Location = new System.Drawing.Point(12, 123);
		this._label1.Name = "_label1";
		this._label1.Size = new System.Drawing.Size(363, 18);
		this._label1.TabIndex = 30;
		this._label1.Text = "Nếu để trống màu nền, chữ thì sẽ trở về màu mặc định";
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
		base.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
		base.ClientSize = new System.Drawing.Size(614, 162);
		base.Controls.Add(this._label1);
		base.Controls.Add(this._btClose);
		base.Controls.Add(this._btSave);
		base.Controls.Add(this.txtFontColor);
		base.Controls.Add(this.btnFontColor);
		base.Controls.Add(this._txtColor);
		base.Controls.Add(this._btColor);
		base.MaximizeBox = false;
		base.MinimizeBox = false;
		base.Name = "f_template_font_and_color";
		this.Text = "Màu nền, chữ";
		base.ResumeLayout(false);
		base.PerformLayout();
	}
}
