using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using Controls.Interfaces;
using Sunny.UI;

namespace Controls.Controls;

public class TextBox_5491 : UserControl, IApcControl
{
    private IContainer components;

    private UITextBox _txtProperty;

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
            return _txtProperty.Text;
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
    public new Color FillColor
    {
        get
        {
            return _txtProperty.FillColor;
        }
        set
        {
            _txtProperty.FillColor = value;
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

    public bool UseSystemPasswordChar
    {
        get
        {
            return _txtProperty.PasswordChar != '\0'; // Kiểm tra xem có ký tự mật khẩu nào không
        }
        set
        {
            _txtProperty.PasswordChar = value ? '*' : '\0'; // Sử dụng '*' khi giá trị true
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

    public AutoCompleteMode AutoCompleteMode
    {
        get
        {
            return _txtProperty.AutoCompleteMode;
        }
        set
        {
            _txtProperty.AutoCompleteMode = value;
        }
    }

    public AutoCompleteSource AutoCompleteSource
    {
        get
        {
            return _txtProperty.AutoCompleteSource;
        }
        set
        {
            _txtProperty.AutoCompleteSource = value;
        }
    }

    public AutoCompleteStringCollection AutoCompleteCustomSource
    {
        get
        {
            return _txtProperty.AutoCompleteCustomSource;
        }
        set
        {
            _txtProperty.AutoCompleteCustomSource = value;
        }
    }

    public TextBox_5491()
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
    private void _txtProperty_DoubleClick(object sender, EventArgs e)
    {
        MouseEventArgs mouseEventArgs = new MouseEventArgs(MouseButtons.Left, 2, 0, 0, 0);
        OnMouseDoubleClick(mouseEventArgs);
    }
    private void InitializeComponent()
    {
        this._txtProperty = new Sunny.UI.UITextBox();
        this._lbTitle = new Sunny.UI.UILabel();
        base.SuspendLayout();
        this._txtProperty.Dock = System.Windows.Forms.DockStyle.Bottom;
        this._txtProperty.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
        this._txtProperty.Location = new System.Drawing.Point(0, 26);
        this._txtProperty.Name = "_txtProperty";
        this._txtProperty.Size = new System.Drawing.Size(276, 26);
        this._txtProperty.TabIndex = 0;
        //this._txtProperty.MouseDoubleClick += new System.Windows.Forms.MouseEventHandler(_txtProperty_MouseDoubleClick);
        this._txtProperty.DoubleClick += new System.EventHandler(_txtProperty_DoubleClick);
        this._lbTitle.Dock = System.Windows.Forms.DockStyle.Fill;
        this._lbTitle.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
        this._lbTitle.Location = new System.Drawing.Point(0, 0);
        this._lbTitle.Name = "_lbTitle";
        this._lbTitle.Size = new System.Drawing.Size(276, 26);
        this._lbTitle.TabIndex = 1;
        this._lbTitle.Text = "label";
        this._lbTitle.TextAlign = System.Drawing.ContentAlignment.BottomLeft;
        base.AutoScaleDimensions = new System.Drawing.SizeF(6f, 13f);
        base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        base.Controls.Add(this._lbTitle);
        base.Controls.Add(this._txtProperty);
        base.Name = "TextBox_5491";
        base.Size = new System.Drawing.Size(276, 52);
        base.ResumeLayout(false);
        base.PerformLayout();
    }
}
