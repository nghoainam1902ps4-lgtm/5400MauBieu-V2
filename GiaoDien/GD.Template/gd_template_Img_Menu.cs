using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using Controls.Controls;
using Controls.Forms;
using Sunny.UI;
using Models.ResourceFiles.Messages;
using Models.ResourceFiles.Core;

namespace GD.Template;

public class gd_template_Img_Menu : BaseForm
{
    private IContainer components;

    //private TextBox_5491 txtFontColor;

    //private Button_5491 btnFontColor;

    //private TextBox_5491 _txtColor;

    //private Button_5491 _btColor;

    private Button_5491 _btClose;

    private Button_5491 _btSave;

    private TableLayoutPanel _tableLayoutPanel;
    private TextBox_MB _txtimg;
    private List<PictureBox> _pictureBoxes;
    public Action<string, string> SuccessFunc { get; set; }

    public gd_template_Img_Menu()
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
        SuccessFunc?.Invoke(_txtimg.Text, null);
        this.ShowSuccessTip(Res_Messages.UpdateSuccess);
        Close();
    }
    public override void Init()
    {
        _pictureBoxes = new List<PictureBox>();

        // Tối ưu khi vẽ lại
        _tableLayoutPanel.SuspendLayout();

        // Xóa control & style cũ (quan trọng: loại bỏ cột Absolute 20px từ Designer)
        _tableLayoutPanel.Controls.Clear();
        _tableLayoutPanel.ColumnStyles.Clear();
        _tableLayoutPanel.RowStyles.Clear();

        // Danh sách icon
        var icons = new[]
        {
        new { Icon = IconsMenu.blank, Name = "blank" },
        new { Icon = IconsMenu.ic_menu, Name = "ic_menu" },
        new { Icon = IconsMenu.ic_nhomhs, Name = "ic_nhomhs" },
        new { Icon = IconsMenu.ic_hoso, Name = "ic_hoso" },
        new { Icon = IconsMenu.ic_loaihoso, Name = "ic_loaihoso" },
        new { Icon = IconsMenu.ic_tendulieu, Name = "ic_tendulieu" },
        new { Icon = IconsMenu.ic_formhs, Name = "ic_formhs" },
        new { Icon = IconsMenu.ic_qrcode, Name = "ic_qrcode" },
        new { Icon = IconsMenu.ic_attach_file, Name = "ic_attach_file" },
        new { Icon = IconsMenu.ic_build, Name = "ic_build" },
        new { Icon = IconsMenu.ic_cached, Name = "ic_cached" },
        new { Icon = IconsMenu.ic_clipboard, Name = "ic_clipboard" },
        new { Icon = IconsMenu.ic_close, Name = "ic_close" },
        new { Icon = IconsMenu.ic_close_small, Name = "ic_close_small" },
        new { Icon = IconsMenu.ic_color, Name = "ic_color" },
        new { Icon = IconsMenu.ic_contact, Name = "ic_contact" },
        new { Icon = IconsMenu.ic_content_copy, Name = "ic_content_copy" },
        new { Icon = IconsMenu.ic_delete, Name = "ic_delete" },
        new { Icon = IconsMenu.ic_description, Name = "ic_description" },
        new { Icon = IconsMenu.ic_done, Name = "ic_done" },
        new { Icon = IconsMenu.ic_edit, Name = "ic_edit" },
        new { Icon = IconsMenu.ic_excel, Name = "ic_excel" },
        new { Icon = IconsMenu.ic_file_download, Name = "ic_file_download" },
        new { Icon = IconsMenu.ic_file_upload, Name = "ic_file_upload" },
        new { Icon = IconsMenu.ic_folder_open, Name = "ic_folder_open" },
        new { Icon = IconsMenu.ic_font_down, Name = "ic_font_down" },
        new { Icon = IconsMenu.ic_font_up, Name = "ic_font_up" },
        new { Icon = IconsMenu.ic_form, Name = "ic_form" },
        new { Icon = IconsMenu.ic_help, Name = "ic_help" },
        new { Icon = IconsMenu.ic_info_outline, Name = "ic_info_outline" },
        new { Icon = IconsMenu.ic_mood, Name = "ic_mood" },
        new { Icon = IconsMenu.ic_people, Name = "ic_people" },
        new { Icon = IconsMenu.ic_play, Name = "ic_play" },
        new { Icon = IconsMenu.ic_search, Name = "ic_search" },
        new { Icon = IconsMenu.ic_setting2, Name = "ic_setting2" },
        new { Icon = IconsMenu.ic_settings, Name = "ic_settings" },
        new { Icon = IconsMenu.ic_stop, Name = "ic_stop" },
        new { Icon = IconsMenu.ic_tab, Name = "ic_tab" },
        new { Icon = IconsMenu.ic_view_list, Name = "ic_view_list" },
        new { Icon = IconsMenu.ic_visibility, Name = "ic_visibility" },
        new { Icon = IconsMenu.ic_word, Name = "ic_word" },
        new { Icon = IconsMenu.ic_work, Name = "ic_work" },
        new { Icon = IconsMenu.minimize_flat_red, Name = "minimize_flat_red" },
        new { Icon = IconsMenu.Minimize1, Name = "Minimize1" },
        new { Icon = IconsMenu.star_16, Name = "star_16" },
        new { Icon = IconsMenu.star_16_black, Name = "star_16_black" },
        new { Icon = IconsMenu.ic_01, Name = "ic_01" },
    new { Icon = IconsMenu.ic_02, Name = "ic_02" },
    new { Icon = IconsMenu.ic_03, Name = "ic_03" },
    new { Icon = IconsMenu.ic_04, Name = "ic_04" },
    new { Icon = IconsMenu.ic_05, Name = "ic_05" },
    new { Icon = IconsMenu.ic_06, Name = "ic_06" },
    new { Icon = IconsMenu.ic_07, Name = "ic_07" },
    new { Icon = IconsMenu.ic_08, Name = "ic_08" },
    new { Icon = IconsMenu.ic_09, Name = "ic_09" },
    new { Icon = IconsMenu.ic_10, Name = "ic_10" },
    new { Icon = IconsMenu.ic_11, Name = "ic_11" },
    new { Icon = IconsMenu.ic_12, Name = "ic_12" },
    new { Icon = IconsMenu.ic_13, Name = "ic_13" },
    new { Icon = IconsMenu.ic_14, Name = "ic_14" },
    new { Icon = IconsMenu.ic_15, Name = "ic_15" },
    new { Icon = IconsMenu.ic_16, Name = "ic_16" },
    new { Icon = IconsMenu.ic_17, Name = "ic_17" },
    new { Icon = IconsMenu.ic_18, Name = "ic_18" },
    new { Icon = IconsMenu.ic_19, Name = "ic_19" },
    new { Icon = IconsMenu.ic_20, Name = "ic_20" }

    };

        // Cấu hình lưới
        const int columns = 6;
        int rows = (int)Math.Ceiling(icons.Length / (double)columns);

        _tableLayoutPanel.ColumnCount = columns;
        _tableLayoutPanel.RowCount = rows;

        // Chia đều 5 cột theo %
        for (int i = 0; i < columns; i++)
            _tableLayoutPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f / columns));

        // Chiều cao mỗi hàng (có thể tăng/giảm tùy ý)
        float rowHeight = 45f;
        for (int i = 0; i < rows; i++)
            _tableLayoutPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, rowHeight));

        // Tạo PictureBox cho từng icon
        for (int i = 0; i < icons.Length; i++)
        {
            var iconData = icons[i];
            var pictureBox = new PictureBox
            {
                Dock = DockStyle.Fill,                 // giúp các ô đều nhau
                Margin = new Padding(6),               // khoảng cách giữa các ô
                SizeMode = PictureBoxSizeMode.Zoom,
                Image = iconData.Icon,
                Tag = iconData.Name,
                BackColor = Color.White,
                BorderStyle = BorderStyle.None,
                Cursor = Cursors.Hand
            };

            pictureBox.Click += PictureBox_Click;
            pictureBox.DoubleClick += PictureBox_DoubleClick;
            pictureBox.MouseEnter += PictureBox_MouseEnter;
            pictureBox.MouseLeave += PictureBox_MouseLeave;

            _pictureBoxes.Add(pictureBox);
            _tableLayoutPanel.Controls.Add(pictureBox, i % columns, i / columns);
        }

        // Dọn & vẽ lại
        _tableLayoutPanel.ResumeLayout(true);

        // Reset text chọn
        _txtimg.Text = string.Empty;
    }


    protected override void Dispose(bool disposing)
    {
        if (disposing && components != null)
        {
            components.Dispose();
        }
        base.Dispose(disposing);
    }
    private void PictureBox_Click(object sender, EventArgs e)
    {
        if (sender is PictureBox pictureBox)
        {
            // Reset tất cả PictureBox về trạng thái bình thường
            foreach (var pb in _pictureBoxes)
            {
                pb.BackColor = Color.White;
            }

            // Highlight PictureBox được chọn
            pictureBox.BackColor = Color.FromArgb(155, 200, 255);

            // Cập nhật text với tên icon được chọn
            _txtimg.Text = pictureBox.Tag?.ToString() ?? "";
        }
    }

    private void PictureBox_DoubleClick(object sender, EventArgs e)
    {
        if (sender is PictureBox pictureBox)
        {
            // Chọn icon này
            PictureBox_Click(sender, e);

            // Thực hiện lưu như nhấn nút Lưu
            _btSave_Click(sender, e);
        }
    }

    private void PictureBox_MouseEnter(object sender, EventArgs e)
    {
        if (sender is PictureBox pictureBox && pictureBox.BackColor != Color.FromArgb(155, 200, 255))
        {
            pictureBox.BackColor = Color.FromArgb(235, 243, 255);
        }
    }

    private void PictureBox_MouseLeave(object sender, EventArgs e)
    {
        if (sender is PictureBox pictureBox && pictureBox.BackColor != Color.FromArgb(155, 200, 255))
        {
            pictureBox.BackColor = Color.White;
        }
    }
    private void InitializeComponent()
    {
            this._btClose = new Controls.Controls.Button_5491();
            this._btSave = new Controls.Controls.Button_5491();
            this._tableLayoutPanel = new System.Windows.Forms.TableLayoutPanel();
            this._txtimg = new Controls.Controls.TextBox_MB();
            this.SuspendLayout();
            // 
            // _btClose
            // 
            this._btClose.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this._btClose.ButtonType = global::Controls.Controls.ButtonType.Close;
            this._btClose.Cursor = System.Windows.Forms.Cursors.Hand;
            this._btClose.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this._btClose.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(80)))), ((int)(((byte)(80)))));
            this._btClose.FillColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(80)))), ((int)(((byte)(80)))));
            this._btClose.FillHoverColor = System.Drawing.Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(115)))), ((int)(((byte)(115)))));
            this._btClose.FillPressColor = System.Drawing.Color.FromArgb(((int)(((byte)(184)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this._btClose.FillSelectedColor = System.Drawing.Color.FromArgb(((int)(((byte)(184)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this._btClose.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this._btClose.LightColor = System.Drawing.Color.FromArgb(((int)(((byte)(253)))), ((int)(((byte)(243)))), ((int)(((byte)(243)))));
            this._btClose.Location = new System.Drawing.Point(254, 400);
            this._btClose.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this._btClose.MinimumSize = new System.Drawing.Size(1, 1);
            this._btClose.Name = "_btClose";
            this._btClose.Padding = new System.Windows.Forms.Padding(0, 0, 5, 0);
            this._btClose.Radius = 10;
            this._btClose.RectColor = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(80)))), ((int)(((byte)(80)))));
            this._btClose.RectHoverColor = System.Drawing.Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(115)))), ((int)(((byte)(115)))));
            this._btClose.RectPressColor = System.Drawing.Color.FromArgb(((int)(((byte)(184)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this._btClose.RectSelectedColor = System.Drawing.Color.FromArgb(((int)(((byte)(184)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this._btClose.Size = new System.Drawing.Size(87, 32);
            this._btClose.Style = Sunny.UI.UIStyle.Custom;
            this._btClose.Symbol = 361453;
            this._btClose.TabIndex = 29;
            this._btClose.Text = "Đón&g";
            this._btClose.TipsFont = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this._btClose.Click += new System.EventHandler(this._btClose_Click);
            // 
            // _btSave
            // 
            this._btSave.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this._btSave.ButtonType = global::Controls.Controls.ButtonType.Done;
            this._btSave.Cursor = System.Windows.Forms.Cursors.Hand;
            this._btSave.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this._btSave.Location = new System.Drawing.Point(169, 400);
            this._btSave.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this._btSave.MinimumSize = new System.Drawing.Size(1, 1);
            this._btSave.Name = "_btSave";
            this._btSave.Padding = new System.Windows.Forms.Padding(0, 0, 5, 0);
            this._btSave.Radius = 10;
            this._btSave.Size = new System.Drawing.Size(76, 32);
            this._btSave.Style = Sunny.UI.UIStyle.Custom;
            this._btSave.Symbol = 559510;
            this._btSave.TabIndex = 28;
            this._btSave.Text = "&Lưu";
            this._btSave.TipsFont = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this._btSave.Click += new System.EventHandler(this._btSave_Click);
            // 
            // _tableLayoutPanel
            // 
            this._tableLayoutPanel.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this._tableLayoutPanel.AutoScroll = true;
            this._tableLayoutPanel.BackColor = System.Drawing.Color.White;
            this._tableLayoutPanel.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this._tableLayoutPanel.Location = new System.Drawing.Point(9, 40);
            this._tableLayoutPanel.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this._tableLayoutPanel.Name = "_tableLayoutPanel";
            this._tableLayoutPanel.Padding = new System.Windows.Forms.Padding(2);
            this._tableLayoutPanel.Size = new System.Drawing.Size(332, 340);
            this._tableLayoutPanel.TabIndex = 24;
            // 
            // _txtimg
            // 
            this._txtimg.Cursor = System.Windows.Forms.Cursors.IBeam;
            this._txtimg.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this._txtimg.Label = null;
            this._txtimg.Location = new System.Drawing.Point(9, 400);
            this._txtimg.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this._txtimg.MinimumSize = new System.Drawing.Size(1, 16);
            this._txtimg.Name = "_txtimg";
            this._txtimg.Padding = new System.Windows.Forms.Padding(5);
            this._txtimg.ShowText = false;
            this._txtimg.Size = new System.Drawing.Size(150, 29);
            this._txtimg.TabIndex = 30;
            this._txtimg.TextAlignment = System.Drawing.ContentAlignment.MiddleLeft;
            this._txtimg.Visible = false;
            this._txtimg.Watermark = "";
            // 
            // f_template_Img_Menu
            // 
            // Scale theo DPI màn hình (trước đây None: không scale). Ở 100% hệ số = 1, không đổi gì.
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.ClientSize = new System.Drawing.Size(350, 450);
            this.Controls.Add(this._btClose);
            this.Controls.Add(this._btSave);
            this.Controls.Add(this._tableLayoutPanel);
            this.Controls.Add(this._txtimg);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "f_template_Img_Menu";
            this.Text = "Chọn hình đại diện cho Menu";
            this.ZoomScaleRect = new System.Drawing.Rectangle(15, 15, 350, 450);
            this.ResumeLayout(false);

    }
}
