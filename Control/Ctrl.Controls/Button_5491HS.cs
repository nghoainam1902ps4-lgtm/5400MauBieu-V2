using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using Models.ResourceFiles.Core;
using Sunny.UI;

namespace Controls.Controls;

[DefaultEvent("Click")]
public class Button_5491HS : UIButton, IButtonControl
{
    //private ButtonType buttonType;

    private IContainer components;



    public Button_5491HS()
    {
        InitializeComponent();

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
        base.SuspendLayout();
        base.Name = "Button_5491HS";
        base.Size = new System.Drawing.Size(149, 32);
        this.Font = new System.Drawing.Font("Microsoft Sans Serif", 11f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
        base.Radius = 10;
        base.Cursor = System.Windows.Forms.Cursors.Hand;
        base.FillColor = System.Drawing.Color.Transparent;
        base.FillHoverColor = System.Drawing.Color.Blue;
        base.FillDisableColor = System.Drawing.Color.FromArgb(64, 128, 204);
        base.ForeDisableColor = System.Drawing.Color.FromArgb(80, 160, 255);
        base.RectDisableColor = System.Drawing.Color.FromArgb(114, 177, 252);
        //base.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
        base.ForeColor = System.Drawing.Color.Black;
        base.ForeHoverColor = System.Drawing.Color.FromArgb(64, 128, 204);
        base.ForePressColor = System.Drawing.Color.FromArgb(64, 128, 204);
        //base.Padding = new System.Windows.Forms.Padding(5, 0, 10, 0);
        base.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
        base.Radius = 10;
        base.Style = Sunny.UI.UIStyle.Custom;
        base.StyleCustomMode = true;
        base.ResumeLayout(false);
    }
}
