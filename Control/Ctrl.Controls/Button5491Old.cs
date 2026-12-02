using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using Models.ResourceFiles.Core;   // nơi chứa Icons.*
using Sunny.UI;

namespace Controls.Controls
{
    public enum ButtonSkin5491 { Primary, Danger, Neutral }

    [DefaultEvent("Click")]
    public class Button5491Old : Button, IButtonControl
    {
        // ========= (1) GIỮ NGUYÊN: gán Image theo ButtonType =========
        private ButtonType buttonType;
        private IContainer components;

        [Category("5491")]
        public ButtonType ButtonType
        {
            get => buttonType;
            set
            {
                buttonType = value;

                if (value == ButtonType.None)
                {
                    Image = null;
                    Padding = new Padding(0);
                }
                else
                {
                    Padding = new Padding(0, 0, 12, 0);
                    ImageAlign = ContentAlignment.MiddleLeft;

                    switch (value)
                    {
                        case ButtonType.Close: Image = Icons.ic_close; break;
                        case ButtonType.Delete: Image = Icons.ic_delete; break;
                        case ButtonType.Edit: Image = Icons.ic_edit; break;
                        case ButtonType.Add: Image = Icons.ic_add; break;
                        case ButtonType.AddBox: Image = Icons.ic_add_box; break;
                        case ButtonType.Search: Image = Icons.ic_search; break;
                        case ButtonType.Done: Image = Icons.ic_done; break;
                        case ButtonType.Copy: Image = Icons.ic_content_copy; break;
                        case ButtonType.List: Image = Icons.ic_view_list; break;
                        case ButtonType.OpenFolder: Image = Icons.ic_folder_open; break;
                        case ButtonType.Assignment_Return: Image = Icons.ic_assignment_return; break;
                        case ButtonType.Description: Image = Icons.ic_description; break;
                        case ButtonType.Download: Image = Icons.ic_file_download; break;
                        case ButtonType.Upload: Image = Icons.ic_file_upload; break;
                        case ButtonType.Help: Image = Icons.ic_help; break;
                        case ButtonType.Color: Image = Icons.ic_color; break;
                        case ButtonType.Attach_File: Image = Icons.ic_attach_file; break;
                        case ButtonType.Visibility: Image = Icons.ic_visibility; break;
                        case ButtonType.Setting: Image = Icons.ic_settings; break;
                        case ButtonType.Stop: Image = Icons.ic_stop; break;
                        case ButtonType.Check: Image = Icons.ic_cached; break;
                        case ButtonType.Play: Image = Icons.ic_play; break;
                        case ButtonType.Excel: Image = Icons.ic_excel; break;
                        case ButtonType.Word: Image = Icons.ic_word; break;
                        case ButtonType.FontUp: Image = Icons.ic_font_up; break;
                        case ButtonType.FontDown: Image = Icons.ic_font_down; break;
                    }
                }

                Invalidate(); // vẽ lại
            }
        }

        // ========= (2) THUỘC TÍNH GIAO DIỆN =========
        [Category("5491 - Style")] public ButtonSkin5491 Skin { get; set; } = ButtonSkin5491.Primary;
        [Category("5491 - Style")] public bool AutoRoundHeight { get; set; } = false; // bo nhẹ, không pill
        [Category("5491 - Style")] public int CornerRadius { get; set; } = 6;
        [Category("5491 - Style")] public bool CenterContent { get; set; } = true;    // căn giữa icon+text theo chiều ngang
        [Category("5491 - Style")] public bool UseIconCircle { get; set; } = false;   // tắt vòng tròn quanh icon
        [Category("5491 - Style")] public int IconSize { get; set; } = 20;            // kích thước icon (px)
        [Category("5491 - Style")] public int IconPaddingVertical { get; set; } = 5;  // lề trên+dưới của khung icon
        [Category("5491 - Style")] public int IconPaddingInside { get; set; } = 2;   // lề trong khi fit ảnh
        [Category("5491 - Style")] public int IconLeftPadding { get; set; } = 10;     // dùng khi CenterContent=false
        [Category("5491 - Style")] public int IconTextSpacing { get; set; } = 8;
        [Category("5491 - Style")] public int TextRightPadding { get; set; } = 12;

        // Hover/Pressed (có thể tinh chỉnh cường độ)
        [Category("5491 - Style")] public float HoverLighten { get; set; } = 0.06f;
        [Category("5491 - Style")] public float PressedDarken { get; set; } = 0.05f;

        // ========= (3) SHADOW tinh gọn – mặc định tắt =========
        [Category("5491 - Shadow")] public bool ShadowEnabled { get; set; } = false;
        [Category("5491 - Shadow")] public int ShadowAlpha { get; set; } = 28;     // 0..255
        [Category("5491 - Shadow")] public int ShadowSpread { get; set; } = 3;      // 1..6
        [Category("5491 - Shadow")] public Point ShadowOffset { get; set; } = new Point(0, 2);

        private bool _hover, _pressed;

        public Button5491Old()
        {
            InitializeComponent();

            DoubleBuffered = true;
            FlatStyle = FlatStyle.Flat;
            FlatAppearance.BorderSize = 0;
            FlatAppearance.MouseDownBackColor = Color.Transparent;
            FlatAppearance.MouseOverBackColor = Color.Transparent;

            SetStyle(ControlStyles.AllPaintingInWmPaint |
                     ControlStyles.UserPaint |
                     ControlStyles.OptimizedDoubleBuffer |
                     ControlStyles.ResizeRedraw, true);
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            SuspendLayout();
            Name = "Button5491Old";
            Size = new Size(150, 36); // CHIỀU NGANG GIỮ NGUYÊN BẠN ĐẶT; KHÔNG AUTOSIZE
            Font = new Font("Segoe UI", 10.5f, FontStyle.Bold, GraphicsUnit.Point);
            ResumeLayout(false);
        }

        // ========= (4) FIX “lẹm góc”: cập nhật Region ở thời điểm phù hợp =========
        protected override void OnCreateControl()
        {
            base.OnCreateControl();
            UpdateRoundedRegion();
        }

        protected override void OnSizeChanged(EventArgs e)
        {
            base.OnSizeChanged(e);
            if (AutoRoundHeight) CornerRadius = Math.Max(6, Height / 2);
            UpdateRoundedRegion();
            Invalidate();
        }

        private void UpdateRoundedRegion()
        {
            using (var path = RoundedRectF(new RectangleF(0f, 0f, Width, Height), CornerRadius))
            {
                Region = new Region(path); // Region theo toạ độ NGUYÊN
            }
        }

        // ========= (5) STATE =========
        protected override void OnTextChanged(EventArgs e) { Invalidate(); base.OnTextChanged(e); }
        protected override void OnFontChanged(EventArgs e) { Invalidate(); base.OnFontChanged(e); }
        protected override void OnMouseEnter(EventArgs e) { _hover = true; Invalidate(); base.OnMouseEnter(e); }
        protected override void OnMouseLeave(EventArgs e) { _hover = false; _pressed = false; Invalidate(); base.OnMouseLeave(e); }
        protected override void OnMouseDown(MouseEventArgs e) { if (e.Button == MouseButtons.Left) { _pressed = true; Invalidate(); } base.OnMouseDown(e); }
        protected override void OnMouseUp(MouseEventArgs e) { _pressed = false; Invalidate(); base.OnMouseUp(e); }

        // ========= (6) VẼ: fill/stroke tách riêng; icon+text căn giữa; shadow subtle =========
        protected override void OnPaint(PaintEventArgs e)
        {
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.CompositingQuality = CompositingQuality.HighQuality;
            g.InterpolationMode = InterpolationMode.HighQualityBicubic;

            if (AutoRoundHeight) CornerRadius = Math.Max(6, Height / 2);

            // Bảng màu
            GetPalette(out var bg, out var fg, out var bgHover, out var bgDown, out var border);
            var fill = !Enabled ? bg : _pressed ? bgDown : _hover ? bgHover : bg;

            // Shadow (mặc định OFF)
            if (ShadowEnabled && ShadowAlpha > 0 && ShadowSpread > 0)
                DrawSubtleShadow(g,
                    new Rectangle(ShadowOffset.X, ShadowOffset.Y, Width - 1, Height - 1),
                    CornerRadius, ShadowSpread, ShadowAlpha);

            // Fill (toạ độ NGUYÊN, không 0.5)
            var rectFill = new RectangleF(0f, 0f, Width, Height);
            using (var pathFill = RoundedRectF(rectFill, CornerRadius))
            using (var sb = new SolidBrush(fill))
                g.FillPath(sb, pathFill);

            // Stroke riêng (0.5f) để mịn, không ảnh hưởng Region
            var rectStroke = new RectangleF(0.5f, 0.5f, Width - 1f, Height - 1f);
            using (var pathStroke = RoundedRectF(rectStroke, CornerRadius))
            using (var pen = new Pen(border, 1f) { Alignment = PenAlignment.Inset, LineJoin = LineJoin.Round })
                g.DrawPath(pen, pathStroke);

            // ===== Layout: CĂN GIỮA icon + text =====
            bool hasIcon = (Image != null || ButtonType != ButtonType.None);
            int icn = Math.Min(IconSize, Math.Max(16, Height - 2 * IconPaddingVertical));
            int spacing = (hasIcon && !string.IsNullOrEmpty(Text)) ? IconTextSpacing : 0;
            int textW = string.IsNullOrEmpty(Text) ? 0 : TextRenderer.MeasureText(Text, Font).Width;

            int contentW = (hasIcon ? icn : 0) + spacing + textW;
            int x = CenterContent ? Math.Max(0, (Width - contentW) / 2) : IconLeftPadding;

            // Icon (không vòng tròn theo mặc định)
            if (hasIcon)
            {
                var r = new Rectangle(x, IconPaddingVertical, icn, Height - 2 * IconPaddingVertical);

                if (UseIconCircle)
                {
                    using (var br = new SolidBrush(Color.FromArgb(245, Color.White)))
                        g.FillEllipse(br, r);
                    r = Rectangle.Inflate(r, -5, -5);
                }
                else
                {
                    r = Rectangle.Inflate(r, -IconPaddingInside, -IconPaddingInside);
                }

                if (Image != null) g.DrawImage(Image, r);
                x = r.Right + spacing + (UseIconCircle ? 2 : 0);
            }

            // Text (ellipsis nếu thiếu chỗ) – không đổi Width
            var textRect = new Rectangle(x, 0, Math.Max(0, Width - x - TextRightPadding), Height);
            var flags = TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPadding;
            TextRenderer.DrawText(g, Text, Font, textRect, fg, flags);

            // Focus cue
            if (Focused && ShowFocusCues)
            {
                var rfc = Rectangle.Inflate(new Rectangle(0, 0, Width - 1, Height - 1), -4, -4);
                ControlPaint.DrawFocusRectangle(g, rfc);
            }
        }

        // ========= (7) Bảng màu & hover/pressed =========
        private void GetPalette(out Color bg, out Color fg, out Color hover, out Color down, out Color border)
        {
            bool disabled = !Enabled;

            Color primary = Color.FromArgb(52, 120, 246);   // xanh
            Color danger = Color.FromArgb(235, 87, 87);    // đỏ
            Color neutral = Color.FromArgb(229, 236, 245);  // xám nhạt

            Color baseColor =
                (Skin == ButtonSkin5491.Danger || ButtonType == ButtonType.Close) ? danger :
                (Skin == ButtonSkin5491.Neutral ? neutral : primary);

            bg = disabled ? ControlPaint.Light(baseColor, .6f) : baseColor;
            hover = disabled ? bg : ControlPaint.Light(baseColor, HoverLighten);
            down = disabled ? bg : ControlPaint.Dark(baseColor, PressedDarken);

            fg = (Skin == ButtonSkin5491.Neutral && ButtonType != ButtonType.Close) ? Color.FromArgb(32, 41, 56) : Color.White;
            border = Color.FromArgb(22, 0, 0, 0);
        }

        // ========= (8) Path bo tròn dùng float (mượt) =========
        private static GraphicsPath RoundedRectF(RectangleF bounds, int radius)
        {
            float d = radius * 2f;
            var path = new GraphicsPath { FillMode = FillMode.Winding };
            path.AddArc(bounds.X, bounds.Y, d, d, 180, 90);
            path.AddArc(bounds.Right - d, bounds.Y, d, d, 270, 90);
            path.AddArc(bounds.Right - d, bounds.Bottom - d, d, d, 0, 90);
            path.AddArc(bounds.X, bounds.Bottom - d, d, d, 90, 90);
            path.CloseFigure();
            return path;
        }

        // ========= (9) Shadow subtle (nhiều lớp giãn, nhẹ) =========
        private void DrawSubtleShadow(Graphics g, Rectangle rect, int radius, int layers, int maxAlpha)
        {
            layers = Math.Max(1, Math.Min(6, layers));
            for (int i = layers; i >= 1; i--)
            {
                float t = i / (float)(layers + 1);            // 0..1
                int a = (int)(maxAlpha * t * t);              // easing bình phương -> mép mềm
                if (a <= 0) continue;

                var r = Rectangle.Inflate(rect, i, i);
                using (var path = RoundedRectF(new RectangleF(r.X + 0.5f, r.Y + 0.5f, r.Width - 1f, r.Height - 1f), radius + i))
                using (var br = new SolidBrush(Color.FromArgb(a, 0, 0, 0)))
                    g.FillPath(br, path);
            }
        }
    }
}
