using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using Models.ResourceFiles.Core;
using Sunny.UI;

namespace Controls.Controls;

[DefaultEvent("Click")] 
public class Button_5491 : UISymbolButton, IButtonControl
{
    private ButtonType buttonType;

    private IContainer components;

    public ButtonType ButtonType
    {
        get
        {
            return buttonType;
        }
        set
        {
            buttonType = value;
            if (value == ButtonType.None)
            {
                //base.Image = null;
                //TextAlign = ContentAlignment.MiddleCenter;
                base.TextAlign = ContentAlignment.MiddleCenter;
                base.Padding = new Padding(0);
                return;
            }
            base.Padding = new Padding(0, 0, 5, 0);
            TextAlign = ContentAlignment.MiddleCenter;
            base.TextAlign = ContentAlignment.MiddleCenter;
            base.ImageAlign = ContentAlignment.MiddleCenter;
            switch (value)
            {
                case ButtonType.Close:
                    //base.Image = Icons.ic_close;
                    base.Symbol = 361453;
                    base.Style = UIStyle.Red;

                    base.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(80)))), ((int)(((byte)(80)))));
                    base.FillColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(80)))), ((int)(((byte)(80)))));
                    base.FillHoverColor = System.Drawing.Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(115)))), ((int)(((byte)(115)))));
                    base.FillPressColor = System.Drawing.Color.FromArgb(((int)(((byte)(184)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
                    base.FillSelectedColor = System.Drawing.Color.FromArgb(((int)(((byte)(184)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
                    base.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
                    base.LightColor = System.Drawing.Color.FromArgb(((int)(((byte)(253)))), ((int)(((byte)(243)))), ((int)(((byte)(243)))));
                    base.RectColor = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(80)))), ((int)(((byte)(80)))));
                    base.RectHoverColor = System.Drawing.Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(115)))), ((int)(((byte)(115)))));
                    base.RectPressColor = System.Drawing.Color.FromArgb(((int)(((byte)(184)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
                    base.RectSelectedColor = System.Drawing.Color.FromArgb(((int)(((byte)(184)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
                    base.Size = new System.Drawing.Size(89, 32);
                    break;
                case ButtonType.Delete:
                    //base.Image = Icons.ic_delete;
                    base.SymbolColor = Color.FromArgb(204, 0, 0);
                    base.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(150)))), ((int)(((byte)(136)))));
                    base.FillColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(150)))), ((int)(((byte)(136)))));
                    base.FillHoverColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(171)))), ((int)(((byte)(160)))));
                    base.FillPressColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(120)))), ((int)(((byte)(109)))));
                    base.FillSelectedColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(120)))), ((int)(((byte)(109)))));
                    base.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
                    base.LightColor = System.Drawing.Color.FromArgb(((int)(((byte)(238)))), ((int)(((byte)(248)))), ((int)(((byte)(248)))));
                    base.Padding = new System.Windows.Forms.Padding(0, 0, 5, 0);
                    base.RectColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(150)))), ((int)(((byte)(136)))));
                    base.RectHoverColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(171)))), ((int)(((byte)(160)))));
                    base.RectPressColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(120)))), ((int)(((byte)(109)))));
                    base.RectSelectedColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(120)))), ((int)(((byte)(109)))));
                    base.Symbol = 361944;
                    base.SymbolColor = System.Drawing.Color.Firebrick;
                    base.SymbolHoverColor = Color.White;
                    break;
                case ButtonType.Edit:
                    //base.Image = Icons.ic_edit;
                    base.Style = Sunny.UI.UIStyle.Blue;
                    base.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
                    base.Padding = new System.Windows.Forms.Padding(0, 0, 5, 0);
                    base.Symbol = 563628;
                    base.SymbolColor = Color.FromArgb(189, 38, 55);
                    break;
                case ButtonType.Add:
                    //base.Image = Icons.ic_add;
                   base.Symbol = 557390;
                   base.Style = UIStyle.Blue;
                    base.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
                    base.Location = new System.Drawing.Point(12, 338);
                    base.Padding = new System.Windows.Forms.Padding(0, 0, 5, 0);
                    base.SymbolColor = Color.FromArgb(189, 38, 55);

                    break;
                case ButtonType.AddBox:
                    //base.Image = Icons.ic_add_box;
                    base.Symbol = 557390;
                    base.Style = UIStyle.Blue;
                    break;
                case ButtonType.Search:
                    //base.Image = Icons.ic_search;
                    base.Style = UIStyle.Blue;
                    base.Cursor = System.Windows.Forms.Cursors.Hand;
                    base.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
                    base.Symbol = 162443;
                    base.SymbolHoverColor = System.Drawing.Color.Brown;
                    base.TipsFont = new System.Drawing.Font("Microsoft Sans Serif", 9F);
                    break;
                case ButtonType.Done:
                    //base.Image = Icons.ic_done;
                    base.Symbol = 559510;
                    base.Style = UIStyle.Blue;
                    break;
                case ButtonType.Copy:
                    //base.Image = Icons.ic_content_copy;
                    base.Style = Sunny.UI.UIStyle.Blue;
                    base.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
                    base.Padding = new System.Windows.Forms.Padding(0, 0, 5, 0);
                    base.Symbol = 557715;
                    base.SymbolColor = Color.FromArgb(189, 38, 55);
                    break;
                case ButtonType.List:
                    //base.Image = Icons.ic_view_list;
                    base.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
                    base.Cursor = System.Windows.Forms.Cursors.Hand;
                    base.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
                    base.MinimumSize = new System.Drawing.Size(1, 1);
                    base.Padding = new System.Windows.Forms.Padding(0, 0, 5, 0);
                    base.Style = Sunny.UI.UIStyle.Custom;
                    base.Symbol = 61643;
                    base.SymbolColor = Color.FromArgb(171, 46, 59);
                    base.SymbolHoverColor = Color.White;

                    base.TipsFont = new System.Drawing.Font("Microsoft Sans Serif", 9F);

                    break;
                case ButtonType.OpenFolder:
                    //base.Image = Icons.ic_folder_open;
                    base.Symbol = 357733;
                    base.Style = UIStyle.Blue;
                    base.Cursor = System.Windows.Forms.Cursors.Hand;
                    base.MinimumSize = new System.Drawing.Size(1, 1);
                    base.Padding = new System.Windows.Forms.Padding(0, 0, 5, 0);
                    base.Radius = 10;
                    base.Size = new System.Drawing.Size(130, 32);
                    base.Symbol = 361564;
                    base.SymbolColor = System.Drawing.Color.Gold;
                    base.TipsFont = new System.Drawing.Font("Microsoft Sans Serif", 9F);
                    break;
                case ButtonType.Assignment_Return:
                    //base.Image = Icons.ic_assignment_return;
                    base.Symbol = 559490;
                    base.Style = UIStyle.Blue;  
                    break;
                case ButtonType.Description:
                    //base.Image = Icons.ic_description;
                    base.Symbol = 559507;
                    base.Style = UIStyle.Blue;
                    break;
                case ButtonType.Download:
                    //base.Image = Icons.ic_file_download;
                    //base.Symbol = 561440;
                    //base.Style = UIStyle.Blue;
                    //base.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
                    base.DialogResult = System.Windows.Forms.DialogResult.None;
                    base.Symbol = 361465;
                    base.Style = Sunny.UI.UIStyle.Blue;
                    base.SymbolColor = Color.FromArgb(51, 153, 51);

                    break;
                case ButtonType.Upload:
                    //base.Image = Icons.ic_file_upload;
                    base.DialogResult = System.Windows.Forms.DialogResult.None;
                    base.Symbol = 361587;
                    base.Style = Sunny.UI.UIStyle.Blue;
                    base.SymbolColor = Color.FromArgb(51, 153, 51);
                    break;
                case ButtonType.Help:
                    //base.Image = Icons.ic_help;
                    base.DialogResult = System.Windows.Forms.DialogResult.None;
                    base.Symbol = 557542;
                    base.Style = Sunny.UI.UIStyle.Blue;
                    base.SymbolColor = Color.FromArgb(189, 38, 55);
                    break;
                case ButtonType.Color:
                    //base.Image = Icons.ic_color;
                    base.DialogResult = System.Windows.Forms.DialogResult.None;
                    base.Symbol = 558295;
                    base.Style = Sunny.UI.UIStyle.Blue;
                    base.SymbolColor = Color.FromArgb(255, 204, 0);
                    break;
                case ButtonType.Attach_File:
                    //base.Image = Icons.ic_attach_file;
                    base.DialogResult = System.Windows.Forms.DialogResult.None;
                    base.Symbol = 57387;
                    base.Style = Sunny.UI.UIStyle.Blue;
                    base.SymbolColor = Color.FromArgb(204, 0, 0);
                    break;
                case ButtonType.Visibility:
                    //base.Image = Icons.ic_visibility;
                    base.Style = UIStyle.Blue;
                    base.Cursor = System.Windows.Forms.Cursors.Hand;
                    base.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
                    this.Padding = new System.Windows.Forms.Padding(0, 0, 5, 0);
                    this.Radius = 10;
                    this.Size = new System.Drawing.Size(93, 32);
                    this.Symbol = 558391;
                    this.SymbolColor = System.Drawing.Color.ForestGreen;
                    this.TabIndex = 7;
                    break;
                case ButtonType.Setting:
                    //base.Image = Icons.ic_settings;
                    base.Style = UIStyle.Blue;
                    this.Cursor = System.Windows.Forms.Cursors.Hand;
                    this.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
                    this.MinimumSize = new System.Drawing.Size(1, 1);
                    this.Radius = 10;
                    this.Size = new System.Drawing.Size(28, 28);
                    this.Symbol = 559576;
                    this.SymbolHoverColor = System.Drawing.Color.IndianRed;
                    this.SymbolColor = Color.White;
                    break;
                case ButtonType.Stop:
                    //base.Image = Icons.ic_stop;
                   
                    base.DialogResult = System.Windows.Forms.DialogResult.None;
                    base.Symbol = 561297;
                    base.Style = Sunny.UI.UIStyle.Blue;
                    base.SymbolColor = Color.FromArgb(204, 0, 0);
                    break;
                case ButtonType.Check:
                    //base.Image = Icons.ic_cached;
                    base.DialogResult = System.Windows.Forms.DialogResult.None;
                    base.Symbol = 559831;
                    base.Style = Sunny.UI.UIStyle.Blue;
                    base.SymbolColor = Color.FromArgb(204, 0, 0);
                    break;
                case ButtonType.Play:
                   // base.Image = Icons.ic_play;
                    base.Cursor = System.Windows.Forms.Cursors.Hand;
                    base.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(110)))), ((int)(((byte)(190)))), ((int)(((byte)(40)))));
                    base.FillColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(110)))), ((int)(((byte)(190)))), ((int)(((byte)(40)))));
                    base.FillHoverColor = System.Drawing.Color.FromArgb(((int)(((byte)(139)))), ((int)(((byte)(203)))), ((int)(((byte)(83)))));
                    base.FillPressColor = System.Drawing.Color.FromArgb(((int)(((byte)(88)))), ((int)(((byte)(152)))), ((int)(((byte)(32)))));
                    base.FillSelectedColor = System.Drawing.Color.FromArgb(((int)(((byte)(88)))), ((int)(((byte)(152)))), ((int)(((byte)(32)))));
                    base.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
                    base.LightColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(251)))), ((int)(((byte)(241)))));
                    base.MinimumSize = new System.Drawing.Size(1, 1);
                    this.Padding = new System.Windows.Forms.Padding(0, 0, 5, 0);
                    base.RectColor = System.Drawing.Color.FromArgb(((int)(((byte)(110)))), ((int)(((byte)(190)))), ((int)(((byte)(40)))));
                    base.RectHoverColor = System.Drawing.Color.FromArgb(((int)(((byte)(139)))), ((int)(((byte)(203)))), ((int)(((byte)(83)))));
                    base.RectPressColor = System.Drawing.Color.FromArgb(((int)(((byte)(88)))), ((int)(((byte)(152)))), ((int)(((byte)(32)))));
                    base.RectSelectedColor = System.Drawing.Color.FromArgb(((int)(((byte)(88)))), ((int)(((byte)(152)))), ((int)(((byte)(32)))));
                    this.SymbolColor = System.Drawing.Color.RoyalBlue;
                    base.Style = Sunny.UI.UIStyle.Custom;
                    base.Symbol = 61515;
                    base.TipsFont = new System.Drawing.Font("Microsoft Sans Serif", 9F);
                    break;
                case ButtonType.Excel:
                    //base.Image = Icons.ic_excel;
                    
                    base.DialogResult = System.Windows.Forms.DialogResult.None;
                    base.Symbol = 361891;
                    base.Style = Sunny.UI.UIStyle.Blue;
                    base.SymbolColor = Color.FromArgb(51, 153, 51);
                    break;
                case ButtonType.Word:
                    //base.Image = Icons.ic_word;
                  
                    base.DialogResult = System.Windows.Forms.DialogResult.None;
                    base.Symbol = 361890;
                    base.Style = Sunny.UI.UIStyle.Blue;
                    base.SymbolColor = Color.FromArgb(51, 153, 51);
                    break;
                case ButtonType.FontUp:
                    //base.Image = Icons.ic_font_up;
                    base.Symbol = 559706;
                    base.Style = UIStyle.Blue;
                    break;
                case ButtonType.FontDown:
                    //base.Image = Icons.ic_font_down;
                    base.Symbol = 559710;
                    base.Style = UIStyle.Blue;
                    break;
                case ButtonType.FromHS:
                    base.Cursor = System.Windows.Forms.Cursors.Hand;
                   base.FillColor = System.Drawing.Color.Transparent;
                    base.FillHoverColor = System.Drawing.Color.Blue;
                    base.FillDisableColor = System.Drawing.Color.FromArgb(64, 128, 204);
                    base.ForeDisableColor = System.Drawing.Color.FromArgb(80, 160, 255);
                    base.RectDisableColor = System.Drawing.Color.FromArgb(114, 177, 252);
                    base.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
                    base.ForeColor = System.Drawing.Color.Black;
                    base.ForeHoverColor = System.Drawing.Color.FromArgb(64, 128, 204);
                    base.ForePressColor = System.Drawing.Color.FromArgb(64,128,204);
                    //base.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
                    base.Padding = new System.Windows.Forms.Padding(5, 0, 10, 0);
                    base.Radius = 10;
                    base.Size = new System.Drawing.Size(100, 35);
                    base.Style = Sunny.UI.UIStyle.Custom;
                    base.StyleCustomMode = true;
                    base.Symbol = 61530;
                    base.SymbolColor = System.Drawing.Color.FromArgb(80, 160, 255);
                    //base.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
                    break;
                case ButtonType.Circle:
                    base.Cursor = System.Windows.Forms.Cursors.Hand;
                    base.FillColor = System.Drawing.Color.Transparent;
                    base.FillHoverColor = System.Drawing.Color.Blue;
                    base.FillDisableColor = System.Drawing.Color.FromArgb(64, 128, 204);
                    base.ForeDisableColor = System.Drawing.Color.FromArgb(80, 160, 255);
                    base.RectDisableColor = System.Drawing.Color.FromArgb(114, 177, 252);
                    base.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
                    base.ForeColor = System.Drawing.Color.Black;
                    base.ForeHoverColor = System.Drawing.Color.FromArgb(64, 128, 204);
                    base.ForePressColor = System.Drawing.Color.FromArgb(64, 128, 204);
                    base.IsCircle = true;
                    //base.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
                    base.Padding = new System.Windows.Forms.Padding(5, 0, 10, 0);
                    base.Radius = 10;
                    base.Size = new System.Drawing.Size(100, 35);
                    base.Style = Sunny.UI.UIStyle.Custom;
                    base.StyleCustomMode = true;
                    base.Symbol = 61530;
                    base.SymbolColor = System.Drawing.Color.FromArgb(80, 160, 255);
                    break;
            }
        }
    }

    public Button_5491()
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
        base.Name = "Button_5491";
        base.Size = new System.Drawing.Size(149, 32);
        this.Font = new System.Drawing.Font("Microsoft Sans Serif", 11f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
        base.Radius = 10;
        base.ResumeLayout(false);
    }
}
