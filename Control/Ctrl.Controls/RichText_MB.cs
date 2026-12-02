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

	public RichText_MB()
	{
		InitializeComponent();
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
