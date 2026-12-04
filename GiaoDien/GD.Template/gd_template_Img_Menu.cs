using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using Controls.Controls;
using Controls.Forms;
using Sunny.UI;
using Models.ResourceFiles.Messages;
using Models.ResourceFiles.Core;
using Models.Helpers;
using Models.Interfaces.Template;
using Ninject;
using Ninject.Parameters;

namespace GD.Template;

public class gd_template_Img_Menu : BaseForm
{
    private static readonly Color SelectedColor = Color.FromArgb(155, 200, 255);

    private static readonly Color HoverColor = Color.FromArgb(235, 243, 255);

    /// <summary>Tên icon có sẵn trong IconsMenu, theo thứ tự hiển thị.</summary>
    private static readonly string[] BuiltInIconNames =
    {
        "blank", "ic_menu", "ic_nhomhs", "ic_hoso", "ic_loaihoso", "ic_tendulieu", "ic_formhs", "ic_qrcode",
        "ic_attach_file", "ic_build", "ic_cached", "ic_clipboard", "ic_close", "ic_close_small", "ic_color",
        "ic_contact", "ic_content_copy", "ic_delete", "ic_description", "ic_done", "ic_edit", "ic_excel",
        "ic_file_download", "ic_file_upload", "ic_folder_open", "ic_font_down", "ic_font_up", "ic_form", "ic_help",
        "ic_info_outline", "ic_mood", "ic_people", "ic_play", "ic_search", "ic_setting2", "ic_settings", "ic_stop",
        "ic_tab", "ic_view_list", "ic_visibility", "ic_word", "ic_work", "minimize_flat_red", "Minimize1",
        "star_16", "star_16_black",
        "ic_01", "ic_02", "ic_03", "ic_04", "ic_05", "ic_06", "ic_07", "ic_08", "ic_09", "ic_10",
        "ic_11", "ic_12", "ic_13", "ic_14", "ic_15", "ic_16", "ic_17", "ic_18", "ic_19", "ic_20",
    };

    private const int Columns = 6;

    private const float RowHeight = 45f;

    private IContainer components;

    private Button_5491 _btClose;

    private Button_5491 _btSave;

    private Button_5491 _btBrowse;

    private TableLayoutPanel _tableLayoutPanel;
    private TextBox_MB _txtimg;
    private List<PictureBox> _pictureBoxes;

    /// <summary>Số ô icon có sẵn; các ô sau đó là thư viện ảnh riêng (bắt đầu ở hàng mới).</summary>
    private int _builtInCount;

    private PictureBox _selectedBox;

    /// <summary>(key, null). key: tên icon có sẵn hoặc "b64:..." ảnh riêng — xem <see cref="MenuIconStore"/>.</summary>
    public Action<string, string> SuccessFunc { get; set; }

    /// <summary>Icon đang dùng (nếu có) để chọn sẵn khi mở.</summary>
    public string CurrentKey { get; set; }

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
        if (string.IsNullOrEmpty(_txtimg.Text))
        {
            this.ShowWarningTip("Vui lòng chọn một hình.");
            return;
        }
        SuccessFunc?.Invoke(_txtimg.Text, null);
        this.ShowSuccessTip(Res_Messages.UpdateSuccess);
        Close();
    }

    private void _btBrowse_Click(object sender, EventArgs e)
    {
        string key;
        using (OpenFileDialog dialog = new OpenFileDialog
        {
            Title = "Chọn hình đại diện cho Menu",
            Filter = MenuIconStore.OpenFileFilter,
            Multiselect = false,
            CheckFileExists = true,
        })
        {
            if (dialog.ShowDialog(this) != DialogResult.OK)
            {
                return;
            }
            try
            {
                key = MenuIconStore.CreateFromFile(dialog.FileName);
            }
            catch (Exception ex) when (ex is InvalidOperationException || ex is System.IO.IOException || ex is UnauthorizedAccessException)
            {
                this.ShowWarningTip(ex.Message);
                return;
            }
        }
        SelectAndShow(AddCustomBox(key));
    }

    public override void Init()
    {
        _pictureBoxes = new List<PictureBox>(BuiltInIconNames.Length + 1);
        _tableLayoutPanel.SuspendLayout();

        // Xóa control & style cũ (quan trọng: loại bỏ cột Absolute 20px từ Designer)
        _tableLayoutPanel.Controls.Clear();
        _tableLayoutPanel.ColumnStyles.Clear();
        _tableLayoutPanel.RowStyles.Clear();

        int rows = (BuiltInIconNames.Length + Columns - 1) / Columns;
        _tableLayoutPanel.ColumnCount = Columns;
        _tableLayoutPanel.RowCount = rows;
        for (int i = 0; i < Columns; i++)
        {
            _tableLayoutPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f / Columns));
        }
        for (int i = 0; i < rows; i++)
        {
            _tableLayoutPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, RowHeight));
        }

        // Ảnh lấy từ cache dùng chung của MenuIconStore: mở form lần sau không giải mã lại resource.
        for (int i = 0; i < BuiltInIconNames.Length; i++)
        {
            string name = BuiltInIconNames[i];
            AddBox(MenuIconStore.Get(name), name, name);
        }

        _builtInCount = _pictureBoxes.Count;

        // Thư viện ảnh riêng: ảnh đang dùng trong CSDL + ảnh vừa thêm trong phiên (kể cả chưa lưu).
        foreach (string key in LoadCustomKeys())
        {
            AddCustomBox(key);
        }

        _tableLayoutPanel.ResumeLayout(true);
        _txtimg.Text = string.Empty;
    }

    private static IEnumerable<string> LoadCustomKeys()
    {
        List<string> keys = new List<string>();
        try
        {
            keys.AddRange(MauBieuIoc.Kernel.Get<ITemplateModuleService>(new IParameter[0]).GetCustomMenuIcons(FormCore.User));
        }
        catch (Exception ex)
        {
            // Không đọc được CSDL thì vẫn cho chọn icon có sẵn / ảnh khác.
            System.Diagnostics.Trace.TraceWarning("Không tải được thư viện ảnh riêng: " + ex.Message);
        }
        keys.AddRange(MenuIconStore.GetAddedThisSession());
        return keys.Distinct(StringComparer.Ordinal);
    }

    protected override void OnLoad(EventArgs e)
    {
        base.OnLoad(e);
        if (string.IsNullOrEmpty(CurrentKey))
        {
            return;
        }
        PictureBox box = MenuIconStore.IsCustom(CurrentKey) ? AddCustomBox(CurrentKey) : FindBox(CurrentKey);
        if (box != null)
        {
            SelectAndShow(box);
        }
    }

    private PictureBox FindBox(string key)
    {
        return _pictureBoxes.FirstOrDefault(b => b != null && string.Equals(b.Tag as string, key, StringComparison.Ordinal));
    }

    /// <summary>
    /// Thêm ô ảnh riêng vào cuối lưới (ảnh riêng đầu tiên bắt đầu ở hàng mới, tách khỏi icon có sẵn).
    /// Đã có thì trả về ô cũ; ảnh hỏng (không giải mã được) thì bỏ qua, trả về null.
    /// </summary>
    private PictureBox AddCustomBox(string key)
    {
        PictureBox existing = FindBox(key);
        if (existing != null)
        {
            return existing;
        }
        Bitmap image = MenuIconStore.Get(key);
        if (image == null)
        {
            return null;
        }
        if (_pictureBoxes.Count == _builtInCount)
        {
            // Lấp ô trống ở hàng cuối của icon có sẵn để ảnh riêng sang hàng mới.
            while (_pictureBoxes.Count % Columns != 0)
            {
                _pictureBoxes.Add(null);
            }
        }
        int row = _pictureBoxes.Count / Columns;
        if (row >= _tableLayoutPanel.RowCount)
        {
            _tableLayoutPanel.RowCount = row + 1;
            _tableLayoutPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, RowHeight));
        }
        return AddBox(image, key, MenuIconStore.CustomDisplayName);
    }

    private void SelectAndShow(PictureBox box)
    {
        if (box == null)
        {
            return;
        }
        SelectBox(box);
        _tableLayoutPanel.ScrollControlIntoView(box);
    }

    private PictureBox AddBox(Image image, string key, string tooltip)
    {
        PictureBox pictureBox = new PictureBox
        {
            Dock = DockStyle.Fill,
            Margin = new Padding(6),
            SizeMode = PictureBoxSizeMode.Zoom,
            Image = image,
            Tag = key,
            BackColor = Color.White,
            BorderStyle = BorderStyle.None,
            Cursor = Cursors.Hand,
            AccessibleName = tooltip,
        };
        pictureBox.Click += PictureBox_Click;
        pictureBox.DoubleClick += PictureBox_DoubleClick;
        pictureBox.MouseEnter += PictureBox_MouseEnter;
        pictureBox.MouseLeave += PictureBox_MouseLeave;

        int index = _pictureBoxes.Count;
        _pictureBoxes.Add(pictureBox);
        _tableLayoutPanel.Controls.Add(pictureBox, index % Columns, index / Columns);
        return pictureBox;
    }

    private void SelectBox(PictureBox pictureBox)
    {
        // Chỉ bỏ chọn ô cũ thay vì duyệt lại toàn bộ lưới.
        if (_selectedBox != null && _selectedBox != pictureBox)
        {
            _selectedBox.BackColor = Color.White;
        }
        _selectedBox = pictureBox;
        pictureBox.BackColor = SelectedColor;
        _txtimg.Text = pictureBox.Tag as string ?? string.Empty;
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            // Ảnh trong các ô là ảnh dùng chung của MenuIconStore: gỡ ra trước để không ai Dispose nhầm.
            if (_pictureBoxes != null)
            {
                foreach (PictureBox box in _pictureBoxes)
                {
                    if (box != null)
                    {
                        box.Image = null;
                    }
                }
            }
            components?.Dispose();
        }
        base.Dispose(disposing);
    }

    private void PictureBox_Click(object sender, EventArgs e)
    {
        if (sender is PictureBox pictureBox)
        {
            SelectBox(pictureBox);
        }
    }

    private void PictureBox_DoubleClick(object sender, EventArgs e)
    {
        if (sender is PictureBox pictureBox)
        {
            SelectBox(pictureBox);
            _btSave_Click(sender, e);
        }
    }

    private void PictureBox_MouseEnter(object sender, EventArgs e)
    {
        if (sender is PictureBox pictureBox && pictureBox != _selectedBox)
        {
            pictureBox.BackColor = HoverColor;
        }
    }

    private void PictureBox_MouseLeave(object sender, EventArgs e)
    {
        if (sender is PictureBox pictureBox && pictureBox != _selectedBox)
        {
            pictureBox.BackColor = Color.White;
        }
    }
    private void InitializeComponent()
    {
            this._btClose = new Controls.Controls.Button_5491();
            this._btSave = new Controls.Controls.Button_5491();
            this._btBrowse = new Controls.Controls.Button_5491();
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
            // _btBrowse
            //
            this._btBrowse.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this._btBrowse.ButtonType = global::Controls.Controls.ButtonType.OpenFolder;
            this._btBrowse.Cursor = System.Windows.Forms.Cursors.Hand;
            this._btBrowse.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this._btBrowse.Location = new System.Drawing.Point(9, 400);
            this._btBrowse.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this._btBrowse.MinimumSize = new System.Drawing.Size(1, 1);
            this._btBrowse.Name = "_btBrowse";
            this._btBrowse.Padding = new System.Windows.Forms.Padding(0, 0, 5, 0);
            this._btBrowse.Radius = 10;
            this._btBrowse.Size = new System.Drawing.Size(130, 32);
            this._btBrowse.Style = Sunny.UI.UIStyle.Custom;
            this._btBrowse.TabIndex = 27;
            this._btBrowse.Text = "Ả&nh khác...";
            this._btBrowse.TipsFont = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this._btBrowse.Click += new System.EventHandler(this._btBrowse_Click);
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
            this.Controls.Add(this._btBrowse);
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
