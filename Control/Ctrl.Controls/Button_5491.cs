using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using Controls.Helpers;
using Sunny.UI;

namespace Controls.Controls;

[DefaultEvent("Click")]
public class Button_5491 : UISymbolButton, IButtonControl
{
    private ButtonType buttonType;

    private IContainer components;

    /// <summary>
    /// Kiểu nút: CHỈ quyết định giao diện (icon, màu, font, bo góc, padding, con trỏ).
    /// Không đụng tới Size, Location, Anchor, TabIndex, DialogResult — các thuộc tính bố cục
    /// này do form tự đặt. Trước đây setter ghi đè chúng nên kết quả phụ thuộc thứ tự gán
    /// trong InitializeComponent (vd. nút Add bị đặt về Location (12, 338), nút List bị đổi Anchor).
    /// </summary>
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
                base.TextAlign = ContentAlignment.MiddleCenter;
                base.Padding = new Padding(0);
                return;
            }
            base.Padding = new Padding(0, 0, 5, 0);
            base.TextAlign = ContentAlignment.MiddleCenter;
            base.ImageAlign = ContentAlignment.MiddleCenter;
            switch (value)
            {
                case ButtonType.Close:
                    base.Symbol = 361453;
                    base.Style = UIStyle.Red;
                    base.FillColor = AppTheme.Colors.Danger;
                    base.FillColor2 = AppTheme.Colors.Danger;
                    base.FillHoverColor = AppTheme.Colors.DangerHover;
                    base.FillPressColor = AppTheme.Colors.DangerPress;
                    base.FillSelectedColor = AppTheme.Colors.DangerPress;
                    base.Font = AppTheme.Fonts.Regular12;
                    base.LightColor = AppTheme.Colors.DangerLight;
                    base.RectColor = AppTheme.Colors.Danger;
                    base.RectHoverColor = AppTheme.Colors.DangerHover;
                    base.RectPressColor = AppTheme.Colors.DangerPress;
                    base.RectSelectedColor = AppTheme.Colors.DangerPress;
                    break;
                case ButtonType.Delete:
                    base.FillColor = AppTheme.Colors.Teal;
                    base.FillColor2 = AppTheme.Colors.Teal;
                    base.FillHoverColor = AppTheme.Colors.TealHover;
                    base.FillPressColor = AppTheme.Colors.TealPress;
                    base.FillSelectedColor = AppTheme.Colors.TealPress;
                    base.Font = AppTheme.Fonts.Regular11;
                    base.LightColor = AppTheme.Colors.TealLight;
                    base.RectColor = AppTheme.Colors.Teal;
                    base.RectHoverColor = AppTheme.Colors.TealHover;
                    base.RectPressColor = AppTheme.Colors.TealPress;
                    base.RectSelectedColor = AppTheme.Colors.TealPress;
                    base.Symbol = 361944;
                    base.SymbolColor = Color.Firebrick;
                    base.SymbolHoverColor = Color.White;
                    break;
                case ButtonType.Edit:
                    base.Style = UIStyle.Blue;
                    base.Font = AppTheme.Fonts.Regular11;
                    base.Symbol = 563628;
                    base.SymbolColor = AppTheme.Colors.SymbolAccent;
                    break;
                case ButtonType.Add:
                    base.Symbol = 557390;
                    base.Style = UIStyle.Blue;
                    base.Font = AppTheme.Fonts.Regular11;
                    base.SymbolColor = AppTheme.Colors.SymbolAccent;
                    break;
                case ButtonType.AddBox:
                    base.Symbol = 557390;
                    base.Style = UIStyle.Blue;
                    break;
                case ButtonType.Search:
                    base.Style = UIStyle.Blue;
                    base.Cursor = Cursors.Hand;
                    base.Font = AppTheme.Fonts.Regular12;
                    base.Symbol = 162443;
                    base.SymbolHoverColor = Color.Brown;
                    base.TipsFont = AppTheme.Fonts.Regular9;
                    break;
                case ButtonType.Done:
                    base.Symbol = 559510;
                    base.Style = UIStyle.Blue;
                    break;
                case ButtonType.Copy:
                    base.Style = UIStyle.Blue;
                    base.Font = AppTheme.Fonts.Regular11;
                    base.Symbol = 557715;
                    base.SymbolColor = AppTheme.Colors.SymbolAccent;
                    break;
                case ButtonType.List:
                    base.Cursor = Cursors.Hand;
                    base.Font = AppTheme.Fonts.Regular11;
                    base.MinimumSize = new Size(1, 1);
                    base.Style = UIStyle.Custom;
                    base.Symbol = 61643;
                    base.SymbolColor = AppTheme.Colors.SymbolList;
                    base.SymbolHoverColor = Color.White;
                    base.TipsFont = AppTheme.Fonts.Regular9;
                    break;
                case ButtonType.OpenFolder:
                    base.Style = UIStyle.Blue;
                    base.Cursor = Cursors.Hand;
                    base.MinimumSize = new Size(1, 1);
                    base.Radius = 10;
                    base.Symbol = 361564;
                    base.SymbolColor = Color.Gold;
                    base.TipsFont = AppTheme.Fonts.Regular9;
                    break;
                case ButtonType.Assignment_Return:
                    base.Symbol = 559490;
                    base.Style = UIStyle.Blue;
                    break;
                case ButtonType.Description:
                    base.Symbol = 559507;
                    base.Style = UIStyle.Blue;
                    break;
                case ButtonType.Download:
                    base.Symbol = 361465;
                    base.Style = UIStyle.Blue;
                    base.SymbolColor = AppTheme.Colors.SymbolGreen;
                    break;
                case ButtonType.Upload:
                    base.Symbol = 361587;
                    base.Style = UIStyle.Blue;
                    base.SymbolColor = AppTheme.Colors.SymbolGreen;
                    break;
                case ButtonType.Help:
                    base.Symbol = 557542;
                    base.Style = UIStyle.Blue;
                    base.SymbolColor = AppTheme.Colors.SymbolAccent;
                    break;
                case ButtonType.Color:
                    base.Symbol = 558295;
                    base.Style = UIStyle.Blue;
                    base.SymbolColor = AppTheme.Colors.SymbolYellow;
                    break;
                case ButtonType.Attach_File:
                    base.Symbol = 57387;
                    base.Style = UIStyle.Blue;
                    base.SymbolColor = AppTheme.Colors.SymbolRed;
                    break;
                case ButtonType.Visibility:
                    base.Style = UIStyle.Blue;
                    base.Cursor = Cursors.Hand;
                    base.Font = AppTheme.Fonts.Regular11;
                    base.Radius = 10;
                    base.Symbol = 558391;
                    base.SymbolColor = Color.ForestGreen;
                    break;
                case ButtonType.Setting:
                    base.Style = UIStyle.Blue;
                    base.Cursor = Cursors.Hand;
                    base.Font = AppTheme.Fonts.Regular11;
                    base.MinimumSize = new Size(1, 1);
                    base.Radius = 10;
                    base.Symbol = 559576;
                    base.SymbolHoverColor = Color.IndianRed;
                    base.SymbolColor = Color.White;
                    break;
                case ButtonType.Stop:
                    base.Symbol = 561297;
                    base.Style = UIStyle.Blue;
                    base.SymbolColor = AppTheme.Colors.SymbolRed;
                    break;
                case ButtonType.Check:
                    base.Symbol = 559831;
                    base.Style = UIStyle.Blue;
                    base.SymbolColor = AppTheme.Colors.SymbolRed;
                    break;
                case ButtonType.Play:
                    base.Cursor = Cursors.Hand;
                    base.FillColor = AppTheme.Colors.Success;
                    base.FillColor2 = AppTheme.Colors.Success;
                    base.FillHoverColor = AppTheme.Colors.SuccessHover;
                    base.FillPressColor = AppTheme.Colors.SuccessPress;
                    base.FillSelectedColor = AppTheme.Colors.SuccessPress;
                    base.Font = AppTheme.Fonts.Regular11;
                    base.LightColor = AppTheme.Colors.SuccessLight;
                    base.MinimumSize = new Size(1, 1);
                    base.RectColor = AppTheme.Colors.Success;
                    base.RectHoverColor = AppTheme.Colors.SuccessHover;
                    base.RectPressColor = AppTheme.Colors.SuccessPress;
                    base.RectSelectedColor = AppTheme.Colors.SuccessPress;
                    base.SymbolColor = Color.RoyalBlue;
                    base.Style = UIStyle.Custom;
                    base.Symbol = 61515;
                    base.TipsFont = AppTheme.Fonts.Regular9;
                    break;
                case ButtonType.Excel:
                    base.Symbol = 361891;
                    base.Style = UIStyle.Blue;
                    base.SymbolColor = AppTheme.Colors.SymbolGreen;
                    break;
                case ButtonType.Word:
                    base.Symbol = 361890;
                    base.Style = UIStyle.Blue;
                    base.SymbolColor = AppTheme.Colors.SymbolGreen;
                    break;
                case ButtonType.FontUp:
                    base.Symbol = 559706;
                    base.Style = UIStyle.Blue;
                    break;
                case ButtonType.FontDown:
                    base.Symbol = 559710;
                    base.Style = UIStyle.Blue;
                    break;
                case ButtonType.FromHS:
                case ButtonType.Circle:
                    base.Cursor = Cursors.Hand;
                    base.FillColor = Color.Transparent;
                    base.FillHoverColor = Color.Blue;
                    base.FillDisableColor = AppTheme.Colors.PrimaryDark;
                    base.ForeDisableColor = AppTheme.Colors.Primary;
                    base.RectDisableColor = AppTheme.Colors.PrimaryDisabledRect;
                    base.Font = AppTheme.Fonts.Regular12;
                    base.ForeColor = Color.Black;
                    base.ForeHoverColor = AppTheme.Colors.PrimaryDark;
                    base.ForePressColor = AppTheme.Colors.PrimaryDark;
                    if (value == ButtonType.Circle)
                    {
                        base.IsCircle = true;
                    }
                    base.Padding = new Padding(5, 0, 10, 0);
                    base.Radius = 10;
                    base.Style = UIStyle.Custom;
                    base.StyleCustomMode = true;
                    base.Symbol = 61530;
                    base.SymbolColor = AppTheme.Colors.Primary;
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
        base.Size = new Size(149, 32);
        this.Font = AppTheme.Fonts.Regular11;
        base.Radius = 10;
        base.ResumeLayout(false);
    }
}
