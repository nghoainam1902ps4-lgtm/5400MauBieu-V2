using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using Models.Helpers;
using Sunny.UI;

namespace Controls.Controls;

[DefaultEvent("SelectedIndexChanged")]
public class DropDownList_5491 : UserControl
{
    private class EnumItem
    {
        public string Title { get; set; }

        public int Value { get; set; }
    }

    private IContainer components;

    private ComboBox_5491 _cbBox;

    private UILabel _lbTitle;

    public bool IsTrigger { get; set; }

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

    public object SelectedValue
    {
        get
        {
            return _cbBox.SelectedValue;
        }
        set
        {
            if (value == null)
            {
                _cbBox.SelectedIndex = -1;
            }
            else
            {
                _cbBox.SelectedValue = value;
            }
        }
    }

    //public ComboBoxStyle ComboBoxStyle
    //{
       // get
       // {
       //     return _cbBox.DropDownStyle;
       // }
       // set
       // {
       //     _cbBox.DropDownStyle = value;
       // }
    //}

    public int SelectedIndex
    {
        get
        {
            return _cbBox.SelectedIndex;
        }
        set
        {
            _cbBox.SelectedIndex = value;
        }
    }

    public event EventHandler SelectedIndexChanged;

    public DropDownList_5491()
    {
        InitializeComponent();
        _cbBox.SelectedIndexChanged += _cbBox_SelectedIndexChanged;
    }

    public T SelectedValueT<T>()
    {
        return (T)_cbBox.SelectedValue;
    }

    public void SetDataSource<T>(List<T> list, string displayMember, string valueMember = null)
    {
        // Đối với Sunny.UI, cần đặt ValueMember/DisplayMember trước khi gán DataSource
        IsTrigger = false;
        _cbBox.DataSource = null;
        if (valueMember != null)
        {
            _cbBox.ValueMember = valueMember;
        }
        _cbBox.DisplayMember = displayMember;
        _cbBox.DataSource = list;
        IsTrigger = true;
    }

    // Bind theo đúng thứ tự và chọn sẵn SelectedValue sau khi bind
    public void BindAndSelect<T>(List<T> list, string displayMember, string valueMember, object selectedValue)
    {
        IsTrigger = false;
        _cbBox.DataSource = null;
        _cbBox.ValueMember = valueMember;
        _cbBox.DisplayMember = displayMember;
        _cbBox.DataSource = list;
        _cbBox.SelectedValue = selectedValue;
        // Fallback: nếu SelectedValue chưa nhận, thử đặt theo SelectedIndex bằng phản xạ
        if (selectedValue != null && _cbBox.SelectedValue == null)
        {
            int idx = -1;
            int i = 0;
            foreach (var item in list)
            {
                var prop = item?.GetType().GetProperty(valueMember);
                if (prop != null)
                {
                    var val = prop.GetValue(item, null);
                    if (object.Equals(val, selectedValue))
                    {
                        idx = i;
                        break;
                    }
                }
                i++;
            }
            if (idx >= 0)
            {
                _cbBox.SelectedIndex = idx;
            }
        }
        IsTrigger = true;
    }

    public void SetDataSourceEnum<T>() where T : struct
    {
        List<EnumItem> list = new List<EnumItem>();
        foreach (T item in Enum.GetValues(typeof(T)).Cast<T>())
        {
            list.Add(new EnumItem
            {
                Value = (int)(object)item,
                Title = EnumHelper.GetDescription<T>((int)(object)item)
            });
        }
        IsTrigger = false;
        _cbBox.DataSource = list;
        _cbBox.ValueMember = "Value";
        _cbBox.DisplayMember = "Title";
        IsTrigger = true;
    }

    private void _cbBox_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (IsTrigger)
        {
            this.SelectedIndexChanged?.Invoke(sender, e);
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
        this._lbTitle = new Sunny.UI.UILabel();
        this._cbBox = new global::Controls.Controls.ComboBox_5491();
        base.SuspendLayout();
        this._lbTitle.Dock = System.Windows.Forms.DockStyle.Fill;
        this._lbTitle.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
        this._lbTitle.Location = new System.Drawing.Point(0, 0);
        this._lbTitle.Name = "_lbTitle";
        this._lbTitle.Padding = new System.Windows.Forms.Padding(0, 0, 0, 3);
        this._lbTitle.Size = new System.Drawing.Size(276, 27);
        this._lbTitle.TabIndex = 2;
        this._lbTitle.Text = "label";
        this._lbTitle.TextAlign = System.Drawing.ContentAlignment.BottomLeft;
        this._cbBox.Dock = System.Windows.Forms.DockStyle.Bottom;
        this._cbBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
        //this._cbBox.FormattingEnabled = true;
        this._cbBox.IsUserChange = false;
        this._cbBox.Location = new System.Drawing.Point(0, 27);
        this._cbBox.Name = "_cbBox";
        //this._cbBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
        //this._cbBox.Optional = null;
        this._cbBox.Size = new System.Drawing.Size(276, 26);
        this._cbBox.TabIndex = 0;
        base.AutoScaleDimensions = new System.Drawing.SizeF(6f, 13f);
        base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        base.Controls.Add(this._lbTitle);
        base.Controls.Add(this._cbBox);
        base.Name = "DropDownList_5491";
        base.Size = new System.Drawing.Size(276, 53);
        base.ResumeLayout(false);
    }
}
