using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using Controls.Controls;
using Controls.Forms;
using Sunny.UI;
using Models.ResourceFiles.Messages;
using Models.ResourceFiles.Core;

namespace GD.Template;

public class gd_template_Dichvu : BaseForm
{
    private IContainer components;

    //private TextBox_5491 txtFontColor;

    //private Button_5491 btnFontColor;

    //private TextBox_5491 _txtColor;

    //private Button_5491 _btColor;

    private Button_5491 _btSave;
    public Action<string, string> SuccessFunc { get; set; }

    public gd_template_Dichvu()
    {
        InitializeComponent();
        Init();
    }





    private void _btClose_Click(object sender, EventArgs e)
    {
        Close();
    }

    private void _btSave_Click(object sender, EventArgs e)
    {
        //SuccessFunc?.Invoke(_txtimg.Text, null);
        this.ShowSuccessTip(Res_Messages.UpdateSuccess);
        Close();
    }
    public override void Init()
    {
       
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing && components != null)
        {
            components.Dispose();
        }
        base.Dispose(disposing);
    }
    private void _imgListBox1_ItemClick(object sender, System.EventArgs e)
    {
        //this.ShowSuccessTip(_imgListBox1.SelectedItem.Description);
        //_txtimg.Text = _imgListBox1.SelectedItem.Description;
    }
    private void InitializeComponent()
    {
            this._btSave = new Controls.Controls.Button_5491();
            this.SuspendLayout();
            // 
            // _btSave
            // 
            this._btSave.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this._btSave.ButtonType = global::Controls.Controls.ButtonType.Done;
            this._btSave.Cursor = System.Windows.Forms.Cursors.Hand;
            this._btSave.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this._btSave.Location = new System.Drawing.Point(292, 461);
            this._btSave.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this._btSave.MinimumSize = new System.Drawing.Size(1, 1);
            this._btSave.Name = "_btSave";
            this._btSave.Padding = new System.Windows.Forms.Padding(0, 0, 5, 0);
            this._btSave.Radius = 10;
            this._btSave.Size = new System.Drawing.Size(76, 32);
            this._btSave.Style = Sunny.UI.UIStyle.Custom;
            this._btSave.Symbol = 559510;
            this._btSave.TabIndex = 28;
            this._btSave.Text = "&Xong";
            this._btSave.TipsFont = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this._btSave.Click += new System.EventHandler(this._btSave_Click);
            // 
            // f_template_Dichvu
            // 
            // Scale theo DPI màn hình (trước đây None: không scale). Ở 100% hệ số = 1, không đổi gì.
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.ClientSize = new System.Drawing.Size(384, 502);
            this.Controls.Add(this._btSave);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "f_template_Dichvu";
            this.Text = "Đăng ký sản phẩm dịch vụ";
            this.ZoomScaleRect = new System.Drawing.Rectangle(15, 15, 284, 402);
            this.ResumeLayout(false);

    }
}
