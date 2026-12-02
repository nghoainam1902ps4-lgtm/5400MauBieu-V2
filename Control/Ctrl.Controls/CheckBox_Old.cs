using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using Controls.Interfaces;
using Sunny.UI;

namespace Controls.Controls;

//public class CheckBox_Old : UserControl, IApcControl
public class CheckBox_Old : UICheckBox, IApcControl
{
	private IContainer components;

	private UICheckBox _checkBox;

	public string Label
	{
		get
		{
			return _checkBox.Text;
		}
		set
		{
			_checkBox.Text = value;
		}
	}

	public override string Text
	{
		get
		{
			return _checkBox.Checked.ToString();
		}
		set
		{
			_checkBox.Checked = bool.TryParse(value, out var result) && result;
		}
	}

	public new bool Checked
	{
		get
		{
			return _checkBox.Checked;
		}
		set
		{
			_checkBox.Checked = value;
		}
	}

	public new event EventHandler CheckedChanged;

	public CheckBox_Old()
	{
		InitializeComponent();
		_checkBox.CheckedChanged += _checkBox_CheckedChanged;
	}

	private void _checkBox_CheckedChanged(object sender, EventArgs e)
	{
		if (this.CheckedChanged != null)
		{
			this.CheckedChanged(sender, e);
		}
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
		this._checkBox = new Sunny.UI.UICheckBox();
		base.SuspendLayout();
		this._checkBox.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this._checkBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._checkBox.Location = new System.Drawing.Point(2, 2);
		this._checkBox.Margin = new System.Windows.Forms.Padding(0);
		this._checkBox.Name = "_checkBox";
		this._checkBox.Size = new System.Drawing.Size(136, 22);
		this._checkBox.TabIndex = 0;
		this._checkBox.Text = "label";
		//this._checkBox.UseVisualStyleBackColor = true;
		//base.AutoScaleDimensions = new System.Drawing.SizeF(6f, 13f);
		//base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		base.Controls.Add(this._checkBox);
		base.Name = "CheckBox_Old";
		base.Size = new System.Drawing.Size(138, 24);
		base.ResumeLayout(false);
	}
}
