using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using Controls.Interfaces;
using Sunny.UI;
namespace Controls.Controls;

public class RichText_MB : UserControl, IApcControl
{
	private IContainer components;

	private UIRichTextBox _txtProperty;

	private UILabel _lbTitle;

	public string Label
	{
		get
		{
			return _lbTitle.Text;
		}
		set
		{
			_lbTitle.Text = value;
		}
	}

	public override string Text
	{
		get
		{
			return _txtProperty.Text?.ToString();
		}
		set
		{
			_txtProperty.Text = value;
		}
	}

	public new Color BackColor
	{
		get
		{
			return _txtProperty.BackColor;
		}
		set
		{
			_txtProperty.BackColor = value;
		}
	}

	public new Color ForeColor
	{
		get
		{
			return _txtProperty.ForeColor;
		}
		set
		{
			_txtProperty.ForeColor = value;
		}
	}

	public bool ReadOnly
	{
		get
		{
			return _txtProperty.ReadOnly;
		}
		set
		{
			_txtProperty.ReadOnly = value;
		}
	}

	public bool HideLabel
	{
		get
		{
			return !_lbTitle.Visible;
		}
		set
		{
			_lbTitle.Visible = !value;
		}
	}

	// Các thành viên dưới đây gộp từ RichText_5491 (form Nhập công thức cần chọn/chèn chữ tại con trỏ).
	public bool DetectUrls
	{
		get { return _txtProperty.DetectUrls; }
		set { _txtProperty.DetectUrls = value; }
	}

	public new Font Font
	{
		get { return _txtProperty.Font; }
		set { _txtProperty.Font = value; }
	}

	[Browsable(false)]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
	public int SelectionStart
	{
		get { return _txtProperty.SelectionStart; }
		set { _txtProperty.SelectionStart = value; }
	}

	[Browsable(false)]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
	public int SelectionLength
	{
		get { return _txtProperty.SelectionLength; }
		set { _txtProperty.SelectionLength = value; }
	}

	[Browsable(false)]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
	public string SelectedText
	{
		get { return _txtProperty.SelectedText; }
		set { _txtProperty.SelectedText = value; }
	}

	[Browsable(false)]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
	public Color SelectionColor
	{
		get { return _txtProperty.SelectionColor; }
		set { _txtProperty.SelectionColor = value; }
	}

	[Browsable(false)]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
	public Font SelectionFont
	{
		get { return _txtProperty.SelectionFont; }
		set { _txtProperty.SelectionFont = value; }
	}

	[Browsable(false)]
	public UIRichTextBox Inner => _txtProperty;

	public void AppendText(string text) => _txtProperty.AppendText(text);

	public void Clear() => _txtProperty.Clear();

	public void Select(int start, int length) => _txtProperty.Select(start, length);

	public void SelectAll() => _txtProperty.SelectAll();

	public void Copy() => _txtProperty.Copy();

	public void Cut() => _txtProperty.Cut();

	public void Paste() => _txtProperty.Paste();

	public RichText_MB()
	{
		InitializeComponent();
		// Báo TextChanged của ô nhập ra ngoài (người dùng gõ vào ô bên trong, không phải UserControl).
		_txtProperty.TextChanged += (s, e) => OnTextChanged(e);
	}

	private void _txtProperty_MouseDoubleClick(object sender, MouseEventArgs e)
	{
		OnMouseDoubleClick(e);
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
		this._txtProperty = new Sunny.UI.UIRichTextBox();
        this._lbTitle = new Sunny.UI.UILabel();
        base.SuspendLayout();
		this._txtProperty.DetectUrls = false;
		this._txtProperty.Dock = System.Windows.Forms.DockStyle.Fill;
		this._txtProperty.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._txtProperty.Location = new System.Drawing.Point(3, 26);
		this._txtProperty.Name = "_txtProperty";
		this._txtProperty.Size = new System.Drawing.Size(270, 31);
		this._txtProperty.TabIndex = 0;
		this._txtProperty.Text = "";
		this._txtProperty.MouseDoubleClick += new System.Windows.Forms.MouseEventHandler(_txtProperty_MouseDoubleClick);
		this._lbTitle.Dock = System.Windows.Forms.DockStyle.Top;
		this._lbTitle.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._lbTitle.Location = new System.Drawing.Point(3, 0);
		this._lbTitle.Name = "_lbTitle";
		this._lbTitle.Padding = new System.Windows.Forms.Padding(0, 0, 0, 3);
		this._lbTitle.Size = new System.Drawing.Size(270, 26);
		this._lbTitle.TabIndex = 1;
		this._lbTitle.Text = "label";
		this._lbTitle.TextAlign = System.Drawing.ContentAlignment.BottomLeft;
		base.AutoScaleDimensions = new System.Drawing.SizeF(6f, 13f);
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		base.Controls.Add(this._txtProperty);
		base.Controls.Add(this._lbTitle);
		base.Name = "RichText_MB";
		base.Padding = new System.Windows.Forms.Padding(3, 0, 3, 3);
		base.Size = new System.Drawing.Size(276, 60);
		base.ResumeLayout(false);
	}
}
