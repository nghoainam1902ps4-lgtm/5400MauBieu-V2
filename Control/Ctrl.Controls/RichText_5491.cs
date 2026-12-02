using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using Sunny.UI;

namespace Controls.Controls
{
    // Wrapper around Sunny.UI.UIRichTextBox that mimics WinForms RichTextBox API
    // to remain compatible with existing code across the project.
    public class RichText_5491 : UserControl
    {
        private IContainer components;
        private UIRichTextBox _inner;
        private UILabel _label;

        public RichText_5491()
        {
            InitializeComponent();
        }

        // ===== Label support (compatible with other 5491 controls) =====
        [Browsable(true)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        public string Label
        {
            get => _label.Text;
            set => _label.Text = value;
        }

        [Browsable(true)]
        public bool HideLabel
        {
            get => !_label.Visible;
            set => _label.Visible = !value;
        }

        // ===== Core RichTextBox-like members =====
        public override string Text
        {
            get => _inner.Text;
            set => _inner.Text = value;
        }

        public new Color BackColor
        {
            get => _inner.BackColor;
            set => _inner.BackColor = value;
        }

        public new Color ForeColor
        {
            get => _inner.ForeColor;
            set => _inner.ForeColor = value;
        }

        [Browsable(true)]
        public bool ReadOnly
        {
            get => _inner.ReadOnly;
            set => _inner.ReadOnly = value;
        }

        [Browsable(true)]
        public bool DetectUrls
        {
            get => _inner.DetectUrls;
            set => _inner.DetectUrls = value;
        }

        [Browsable(true)]
        public new Font Font
        {
            get => _inner.Font;
            set => _inner.Font = value;
        }

        // Selection API surface (mapping to inner control)
        [Browsable(false)]
        public int SelectionStart
        {
            get => _inner.SelectionStart;
            set => _inner.SelectionStart = value;
        }

        [Browsable(false)]
        public int SelectionLength
        {
            get => _inner.SelectionLength;
            set => _inner.SelectionLength = value;
        }

        [Browsable(false)]
        public string SelectedText
        {
            get => _inner.SelectedText;
            set => _inner.SelectedText = value;
        }

        [Browsable(false)]
        public Color SelectionColor
        {
            get => _inner.SelectionColor;
            set => _inner.SelectionColor = value;
        }

        [Browsable(false)]
        public Font SelectionFont
        {
            get => _inner.SelectionFont;
            set => _inner.SelectionFont = value;
        }

        // Methods similar to RichTextBox
        public void AppendText(string text)
        {
            _inner.AppendText(text);
        }

        public void Clear()
        {
            _inner.Clear();
        }

        public void Select(int start, int length)
        {
            _inner.Select(start, length);
        }

        public void SelectAll()
        {
            _inner.SelectAll();
        }

        public void Copy()
        {
            _inner.Copy();
        }

        public void Cut()
        {
            _inner.Cut();
        }

        public void Paste()
        {
            _inner.Paste();
        }

        // Expose underlying control for advanced scenarios
        [Browsable(false)]
        public UIRichTextBox Inner => _inner;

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
            components = new Container();
            _inner = new UIRichTextBox();
            _label = new UILabel();

            SuspendLayout();

            // label
            _label.Dock = DockStyle.Top;
            _label.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            _label.Padding = new Padding(0, 0, 0, 3);
            _label.TextAlign = ContentAlignment.BottomLeft;
            _label.Text = "label";
            _label.Height = 26;

            // inner UIRichTextBox
            _inner.Dock = DockStyle.Fill;
            _inner.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            _inner.Location = new Point(3, 26);
            _inner.DetectUrls = false;
            _inner.Text = string.Empty;

            // forward important events
            _inner.MouseDoubleClick += (s, e) => OnMouseDoubleClick(e);
            _inner.TextChanged += (s, e) => OnTextChanged(e);

            // control
            AutoScaleDimensions = new SizeF(6F, 13F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(_inner);
            Controls.Add(_label);
            Name = nameof(RichText_5491);
            Padding = new Padding(3, 0, 3, 3);
            Size = new Size(276, 60);

            ResumeLayout(false);
        }
    }
}










