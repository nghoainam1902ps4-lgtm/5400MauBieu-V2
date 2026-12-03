using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using Controls.Controls;
using Controls.Forms;
using Controls.Interfaces;
using Models.ResourceFiles.Main;
using Sunny.UI;

namespace GD.Tienich;

public class gd_Tienich_formular_help : BaseForm, IFormularHelpForm
{
	private IContainer components;

	private UIRichTextBox txtContent;
	private Button_5491 _btnClose;
	public gd_Tienich_formular_help()
	{
		InitializeComponent();
	}

	public new void ShowDialog()
	{
		base.ShowDialog();
	}

	private void f_utility_formular_help_Load(object sender, EventArgs e)
	{
		txtContent.Rtf = Resources.FormulaHelp;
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
		this._btnClose = new Controls.Controls.Button_5491();
        //this.txtContent = new System.Windows.Forms.RichTextBox();
        this.txtContent = new Sunny.UI.UIRichTextBox();
        base.SuspendLayout();
        this._btnClose.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
        this._btnClose.Cursor = System.Windows.Forms.Cursors.Hand;
		this._btnClose.ButtonType = global::Controls.Controls.ButtonType.Close;
        this._btnClose.DialogResult = System.Windows.Forms.DialogResult.Cancel;
		this._btnClose.Location = new System.Drawing.Point(690, 485);
		this._btnClose.MinimumSize = new System.Drawing.Size(1, 1);
		this._btnClose.Size = new System.Drawing.Size(84, 32);
		this._btnClose.Text = "Đóng";

        //this.txtContent.Dock = System.Windows.Forms.DockStyle.Fill;
        this.txtContent.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
        this.txtContent.Location = new System.Drawing.Point(3, 38);
		this.txtContent.Name = "txtContent";
		this.txtContent.ReadOnly = true;
		this.txtContent.Size = new System.Drawing.Size(791, 440);
		this.txtContent.TabIndex = 0;
		this.txtContent.Text = "";
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
		base.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
		base.ClientSize = new System.Drawing.Size(797, 524);
		base.Controls.Add(this.txtContent);
		base.Controls.Add(this._btnClose);
		this.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		base.Margin = new System.Windows.Forms.Padding(4);
		base.Name = "f_utility_formular_help";
		this.Text = "Hướng dẫn sử dụng các hàm dựng sẵn";
		base.Load += new System.EventHandler(f_utility_formular_help_Load);
		base.ResumeLayout(false);
	}

	void IFormularHelpForm.Show()
	{
		Show();
	}
}
