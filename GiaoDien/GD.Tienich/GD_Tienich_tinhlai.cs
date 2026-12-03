using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using Controls.Controls;
using Controls.Forms;
using Models.Helpers;
using Sunny.UI;

namespace GD.Tienich;

public class GD_Tienich_tinhlai : BaseForm
{
    private int Day;

    private int SendDay;

    private IContainer components;

    private UIGroupBox groupBox1;

    private Label label1;

    private DatePicker_5491 _tv_ngayVay;

    private Label label2;

    private DatePicker_5491 _tv_HanTra;

    private Label label13;

    private Label label12;

    private Label label10;

    private Label label9;

    private Label label8;

    private Label label11;

    //private GroupBox groupBox2;
    private UIGroupBox groupBox2;

    private Label label15;

    private UITextBox txtChenhLenh;

    private UITextBox _tv_TongCong;

    private UITextBox _tv_TienLai;

    private UITextBox _tv_SoNgay;

    private UITextBox _tv_LaiSuatVay;

    private UITextBox _tv_SoTienVay;

    private LabelMB _label1;

    private UIComboBox _cbSelect;

    private UIComboBox _cbTypeSend;

    private UITextBox _tg_TongCong;

    private LabelMB _label2;

    private Label label3;

    private DatePicker_5491 _tg_ngayGui;

    private Label label4;

    private UITextBox _tg_TienLai;

    private UITextBox _tg_SoNgay;

    private DatePicker_5491 _tg_NgayDenHan;

    private Label label5;

    private Label label6;

    private Label label7;

    private Label label14;

    private UITextBox _tg_LaiSuatGui;

    private Label label16;

    private UITextBox _tg_SoTienGui;

    private Label label17;

    public DateTime TienVay_NgayVay => _tv_ngayVay.Value.Date;

    public DateTime TienVay_HanTra => _tv_HanTra.Value.Date;

    public int TienVay_SoNgay
    {
        get
        {
            if (!(_tv_SoNgay.Text == ""))
            {
                return int.Parse(_tv_SoNgay.Text);
            }
            return 0;
        }
        set
        {
            _tv_SoNgay.Text = ((value < 0) ? "0" : value.ToString());
        }
    }

    public decimal TienVay_TienLai
    {
        get
        {
            if (!(_tv_TienLai.Text == ""))
            {
                return decimal.Parse(_tv_TienLai.Text.Replace(".", "").Replace(',', '.'), System.Globalization.NumberStyles.Number, System.Globalization.CultureInfo.InvariantCulture);
            }
            return 0m;
        }
        set
        {
            _tv_TienLai.Text = ConvertHelper.GroupDecimal(value, isSmallestOrMaxDefault: false);
        }
    }

    public decimal TienVay_SoTienVay
    {
        get
        {
            if (!(_tv_SoTienVay.Text == ""))
            {
                return decimal.Parse(_tv_SoTienVay.Text.Replace(".", "").Replace(',', '.'), System.Globalization.NumberStyles.Number, System.Globalization.CultureInfo.InvariantCulture);
            }
            return 0m;
        }
    }

    public decimal TienVay_TongCong
    {
        get
        {
            if (!(_tv_TongCong.Text == ""))
            {
                return decimal.Parse(_tv_TongCong.Text.Replace(".", "").Replace(',', '.'), System.Globalization.NumberStyles.Number, System.Globalization.CultureInfo.InvariantCulture);
            }
            return 0m;
        }
        set
        {
            _tv_TongCong.Text = ConvertHelper.GroupDecimal(value, isSmallestOrMaxDefault: false);
        }
    }

    public decimal TienVay_LaySuatVay
    {
        get
        {
            if (!(_tv_LaiSuatVay.Text == ""))
            {
                return decimal.Parse(_tv_LaiSuatVay.Text.Replace(".", "").Replace(',', '.'), System.Globalization.NumberStyles.Number, System.Globalization.CultureInfo.InvariantCulture);
            }
            return 0m;
        }
        set
        {
            _tv_LaiSuatVay.Text = ConvertHelper.GroupDecimal(value, isSmallestOrMaxDefault: false);
        }
    }

    public decimal TienGui_TienLai
    {
        get
        {
            if (!(_tg_TienLai.Text == ""))
            {
                return decimal.Parse(_tg_TienLai.Text.Replace(".", "").Replace(',', '.'), System.Globalization.NumberStyles.Number, System.Globalization.CultureInfo.InvariantCulture);
            }
            return 0m;
        }
        set
        {
            _tg_TienLai.Text = ConvertHelper.GroupDecimal(value, isSmallestOrMaxDefault: false);
        }
    }

    public decimal TienGui_TongCong
    {
        get
        {
            if (!(_tg_TongCong.Text == ""))
            {
                return decimal.Parse(_tg_TongCong.Text.Replace(".", "").Replace(',', '.'), System.Globalization.NumberStyles.Number, System.Globalization.CultureInfo.InvariantCulture);
            }
            return 0m;
        }
        set
        {
            _tg_TongCong.Text = ConvertHelper.GroupDecimal(value, isSmallestOrMaxDefault: false);
        }
    }

    public DateTime TienGui_NgayGui => _tg_ngayGui.Value.Date;

    public DateTime TienGui_NgayDenHan => _tg_NgayDenHan.Value.Date;

    public int TienGui_SoNgay
    {
        get
        {
            if (!(_tg_SoNgay.Text == ""))
            {
                return int.Parse(_tg_SoNgay.Text);
            }
            return 0;
        }
        set
        {
            _tg_SoNgay.Text = ((value < 0) ? "0" : value.ToString());
        }
    }

    public decimal TienGui_SoTienGui
    {
        get
        {
            if (!(_tg_SoTienGui.Text == ""))
            {
                return decimal.Parse(_tg_SoTienGui.Text.Replace(".", "").Replace(',', '.'), System.Globalization.NumberStyles.Number, System.Globalization.CultureInfo.InvariantCulture);
            }
            return 0m;
        }
    }

    public decimal TienGui_LaySuatGui
    {
        get
        {
            if (!(_tg_LaiSuatGui.Text == ""))
            {
                return decimal.Parse(_tg_LaiSuatGui.Text.Replace(".", "").Replace(',', '.'), System.Globalization.NumberStyles.Number, System.Globalization.CultureInfo.InvariantCulture);
            }
            return 0m;
        }
        set
        {
            _tg_LaiSuatGui.Text = ConvertHelper.GroupDecimal(value, isSmallestOrMaxDefault: false);
        }
    }

    public decimal ChenhLech
    {
        get
        {
            if (!(txtChenhLenh.Text == ""))
            {
                return decimal.Parse(txtChenhLenh.Text.Replace(".", "").Replace(',', '.'), System.Globalization.NumberStyles.Number, System.Globalization.CultureInfo.InvariantCulture);
            }
            return 0m;
        }
        set
        {
            if (value < 0m)
            {
                txtChenhLenh.Text = "-" + ConvertHelper.GroupDecimal(-value, isSmallestOrMaxDefault: false);
            }
            else
            {
                txtChenhLenh.Text = ConvertHelper.GroupDecimal(value, isSmallestOrMaxDefault: false);
            }
        }
    }

    public GD_Tienich_tinhlai()
    {
        InitializeComponent();
    }

    private void TinhLai_Load(object sender, EventArgs e)
    {
        _cbTypeSend.SelectedIndex = 0;
        _cbSelect.SelectedIndex = 0;
    }

    private void TienGui_TinhTongCong(object sender, EventArgs e)
    {
        TienGui_SoNgay = (int)(TienGui_NgayDenHan.Date - TienGui_NgayGui.Date).TotalDays;
        TienGui_TienLai = Math.Round(TienGui_SoTienGui * TienGui_LaySuatGui * (decimal)TienGui_SoNgay / (decimal)SendDay);
        TienGui_TongCong = TienGui_SoTienGui + TienGui_TienLai;
        TinhChenhLech();
    }

    private void TienVay_TinhTongCong(object sender, EventArgs e)
    {
        TienVay_SoNgay = (int)(TienVay_HanTra.Date - TienVay_NgayVay.Date).TotalDays;
        TienVay_TienLai = Math.Round(TienVay_SoTienVay * TienVay_LaySuatVay * (decimal)TienVay_SoNgay / (decimal)Day);
        TienVay_TongCong = TienVay_SoTienVay + TienVay_TienLai;
        TinhChenhLech();
    }

    private void TinhChenhLech()
    {
        ChenhLech = TienGui_TongCong - TienVay_TongCong;
    }

    private void _cbSelect_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (_cbSelect.SelectedIndex == 0)
        {
            Day = 36500;
        }
        else
        {
            Day = 36000;
        }
        TienVay_TinhTongCong(null, null);
    }

    private void _cbTypeSend_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (_cbTypeSend.SelectedIndex == 0)
        {
            SendDay = 36500;
        }
        else
        {
            SendDay = 36000;
        }
        TienGui_TinhTongCong(null, null);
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
        this.txtChenhLenh = new Sunny.UI.UITextBox();
        this.groupBox1 = new Sunny.UI.UIGroupBox();
        this._cbSelect = new Sunny.UI.UIComboBox();
        this._tv_TongCong = new Sunny.UI.UITextBox();
        this._label1 = new Controls.Controls.LabelMB();
        this.label1 = new System.Windows.Forms.Label();
        this._tv_ngayVay = new Controls.Controls.DatePicker_5491();
        this.label2 = new System.Windows.Forms.Label();
        this._tv_TienLai = new Sunny.UI.UITextBox();
        this._tv_SoNgay = new Sunny.UI.UITextBox();
        this._tv_HanTra = new Controls.Controls.DatePicker_5491();
        this.label13 = new System.Windows.Forms.Label();
        this.label12 = new System.Windows.Forms.Label();
        this.label10 = new System.Windows.Forms.Label();
        this.label9 = new System.Windows.Forms.Label();
        this._tv_LaiSuatVay = new Sunny.UI.UITextBox();
        this.label8 = new System.Windows.Forms.Label();
        this._tv_SoTienVay = new Sunny.UI.UITextBox();
        this.label11 = new System.Windows.Forms.Label();
        //this.groupBox2 = new System.Windows.Forms.GroupBox();
        this.groupBox2 = new Sunny.UI.UIGroupBox();
        this._cbTypeSend = new Sunny.UI.UIComboBox();
        this._tg_TongCong = new Sunny.UI.UITextBox();
        this._label2 = new Controls.Controls.LabelMB();
        this.label3 = new System.Windows.Forms.Label();
        this._tg_ngayGui = new Controls.Controls.DatePicker_5491();
        this.label4 = new System.Windows.Forms.Label();
        this._tg_TienLai = new Sunny.UI.UITextBox();
        this._tg_SoNgay = new Sunny.UI.UITextBox();
        this._tg_NgayDenHan = new Controls.Controls.DatePicker_5491();
        this.label5 = new System.Windows.Forms.Label();
        this.label6 = new System.Windows.Forms.Label();
        this.label7 = new System.Windows.Forms.Label();
        this.label14 = new System.Windows.Forms.Label();
        this._tg_LaiSuatGui = new Sunny.UI.UITextBox();
        this.label16 = new System.Windows.Forms.Label();
        this._tg_SoTienGui = new Sunny.UI.UITextBox();
        this.label17 = new System.Windows.Forms.Label();
        this.label15 = new System.Windows.Forms.Label();
        this.groupBox1.SuspendLayout();
        this.groupBox2.SuspendLayout();
        base.SuspendLayout();
        this.txtChenhLenh.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
        //this.txtChenhLenh.Label = null;
        this.txtChenhLenh.Location = new System.Drawing.Point(371, 357);
        this.txtChenhLenh.Name = "txtChenhLenh";
        this.txtChenhLenh.ReadOnly = true;
        this.txtChenhLenh.Size = new System.Drawing.Size(337, 26);
        this.txtChenhLenh.TabIndex = 16;
        this.txtChenhLenh.TabStop = false;
        this.txtChenhLenh.TextAlignment = System.Drawing.ContentAlignment.MiddleRight;
        this.groupBox1.Controls.Add(this._cbSelect);
        this.groupBox1.Controls.Add(this._tv_TongCong);
        this.groupBox1.Controls.Add(this._label1);
        this.groupBox1.Controls.Add(this.label1);
        this.groupBox1.Controls.Add(this._tv_ngayVay);
        this.groupBox1.Controls.Add(this.label2);
        this.groupBox1.Controls.Add(this._tv_TienLai);
        this.groupBox1.Controls.Add(this._tv_SoNgay);
        this.groupBox1.Controls.Add(this._tv_HanTra);
        this.groupBox1.Controls.Add(this.label13);
        this.groupBox1.Controls.Add(this.label12);
        this.groupBox1.Controls.Add(this.label10);
        this.groupBox1.Controls.Add(this.label9);
        this.groupBox1.Controls.Add(this._tv_LaiSuatVay);
        this.groupBox1.Controls.Add(this.label8);
        this.groupBox1.Controls.Add(this._tv_SoTienVay);
        this.groupBox1.Controls.Add(this.label11);
        this.groupBox1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
        this.groupBox1.Location = new System.Drawing.Point(371, 12);
        this.groupBox1.Name = "groupBox1";
        this.groupBox1.Size = new System.Drawing.Size(337, 311);
        this.groupBox1.TabIndex = 13;
        this.groupBox1.TabStop = false;
        this.groupBox1.Text = "Tiền vay";
        //this._cbSelect.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
        this._cbSelect.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
        this._cbSelect.FormattingEnabled = true;
        this._cbSelect.Items.AddRange(new object[2] { "365", "360" });
        this._cbSelect.Location = new System.Drawing.Point(130, 37);
        this._cbSelect.Name = "_cbSelect";
        this._cbSelect.Size = new System.Drawing.Size(141, 24);
        this._cbSelect.TabIndex = 20;
        this._cbSelect.SelectedIndexChanged += new System.EventHandler(_cbSelect_SelectedIndexChanged);
        this._tv_TongCong.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
        this._tv_TongCong.ForeColor = System.Drawing.Color.Blue;
        //this._tv_TongCong.Label = null;
        this._tv_TongCong.Location = new System.Drawing.Point(130, 267);
        this._tv_TongCong.Name = "_tv_TongCong";
        this._tv_TongCong.ReadOnly = true;
        this._tv_TongCong.Size = new System.Drawing.Size(141, 26);
        this._tv_TongCong.TabIndex = 11;
        this._tv_TongCong.TabStop = false;
        this._tv_TongCong.TextAlignment = System.Drawing.ContentAlignment.MiddleRight;
        this._label1.AutoSize = true;
        this._label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
        this._label1.Location = new System.Drawing.Point(35, 41);
        this._label1.Name = "_label1";
        this._label1.Size = new System.Drawing.Size(89, 20);
        this._label1.TabIndex = 19;
        this._label1.Text = "Kiểu tính lãi";
        this.label1.AutoSize = true;
        this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
        this.label1.Location = new System.Drawing.Point(35, 73);
        this.label1.Name = "label1";
        this.label1.Size = new System.Drawing.Size(72, 20);
        this.label1.TabIndex = 0;
        this.label1.Text = "Ngày vay";
        this._tv_ngayVay.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
        this._tv_ngayVay.Location = new System.Drawing.Point(130, 70);
        this._tv_ngayVay.Name = "_tv_ngayVay";
        this._tv_ngayVay.Size = new System.Drawing.Size(141, 26);
        this._tv_ngayVay.TabIndex = 5;
        this._tv_ngayVay.ValueChanged += new System.EventHandler(TienVay_TinhTongCong);
        this.label2.AutoSize = true;
        this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
        this.label2.Location = new System.Drawing.Point(35, 108);
        this.label2.Name = "label2";
        this.label2.Size = new System.Drawing.Size(62, 20);
        this.label2.TabIndex = 0;
        this.label2.Text = "Hạn trả";
        this._tv_TienLai.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
        this._tv_TienLai.ForeColor = System.Drawing.Color.Blue;
        //this._tv_TienLai.Label = null;
        this._tv_TienLai.Location = new System.Drawing.Point(130, 233);
        this._tv_TienLai.Name = "_tv_TienLai";
        this._tv_TienLai.ReadOnly = true;
        this._tv_TienLai.Size = new System.Drawing.Size(141, 26);
        this._tv_TienLai.TabIndex = 10;
        this._tv_TienLai.TabStop = false;
        this._tv_TienLai.TextAlignment = System.Drawing.ContentAlignment.MiddleRight;
        this._tv_SoNgay.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
        this._tv_SoNgay.ForeColor = System.Drawing.Color.Blue;
        //this._tv_SoNgay.Label = null;
        this._tv_SoNgay.Location = new System.Drawing.Point(130, 201);
        this._tv_SoNgay.Name = "_tv_SoNgay";
        this._tv_SoNgay.ReadOnly = true;
        this._tv_SoNgay.Size = new System.Drawing.Size(141, 26);
        this._tv_SoNgay.TabIndex = 9;
        this._tv_SoNgay.TabStop = false;
        this._tv_SoNgay.TextAlignment = System.Drawing.ContentAlignment.MiddleRight;
        this._tv_HanTra.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
        this._tv_HanTra.Location = new System.Drawing.Point(130, 105);
        this._tv_HanTra.Name = "_tv_HanTra";
        this._tv_HanTra.Size = new System.Drawing.Size(141, 26);
        this._tv_HanTra.TabIndex = 6;
        this._tv_HanTra.ValueChanged += new System.EventHandler(TienVay_TinhTongCong);
        this.label13.AutoSize = true;
        this.label13.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
        this.label13.Location = new System.Drawing.Point(273, 172);
        this.label13.Name = "label13";
        this.label13.Size = new System.Drawing.Size(58, 20);
        this.label13.TabIndex = 0;
        this.label13.Text = "%/năm";
        this.label12.AutoSize = true;
        this.label12.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
        this.label12.ForeColor = System.Drawing.Color.Black;
        this.label12.Location = new System.Drawing.Point(35, 270);
        this.label12.Name = "label12";
        this.label12.Size = new System.Drawing.Size(84, 20);
        this.label12.TabIndex = 0;
        this.label12.Text = "Tổng cộng";
        this.label10.AutoSize = true;
        this.label10.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
        this.label10.ForeColor = System.Drawing.Color.Black;
        this.label10.Location = new System.Drawing.Point(35, 237);
        this.label10.Name = "label10";
        this.label10.Size = new System.Drawing.Size(85, 20);
        this.label10.TabIndex = 0;
        this.label10.Text = "Tiền lãi vay";
        this.label9.AutoSize = true;
        this.label9.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
        this.label9.ForeColor = System.Drawing.Color.Black;
        this.label9.Location = new System.Drawing.Point(35, 204);
        this.label9.Name = "label9";
        this.label9.Size = new System.Drawing.Size(67, 20);
        this.label9.TabIndex = 0;
        this.label9.Text = "Số ngày";
        this._tv_LaiSuatVay.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
        this._tv_LaiSuatVay.ForeColor = System.Drawing.Color.Blue;
        //this._tv_LaiSuatVay.Label = null;
        this._tv_LaiSuatVay.Location = new System.Drawing.Point(130, 169);
        this._tv_LaiSuatVay.Name = "_tv_LaiSuatVay";
        this._tv_LaiSuatVay.Size = new System.Drawing.Size(141, 26);
        this._tv_LaiSuatVay.TabIndex = 8;
        this._tv_LaiSuatVay.TextAlignment = System.Drawing.ContentAlignment.MiddleRight;
        this._tv_LaiSuatVay.TextChanged += new System.EventHandler(TienVay_TinhTongCong);
        this.label8.AutoSize = true;
        this.label8.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
        this.label8.ForeColor = System.Drawing.Color.Black;
        this.label8.Location = new System.Drawing.Point(35, 172);
        this.label8.Name = "label8";
        this.label8.Size = new System.Drawing.Size(92, 20);
        this.label8.TabIndex = 0;
        this.label8.Text = "Lãi suất vay";
        this._tv_SoTienVay.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
        this._tv_SoTienVay.ForeColor = System.Drawing.Color.Blue;
        //this._tv_SoTienVay.Label = null;
        this._tv_SoTienVay.Location = new System.Drawing.Point(130, 137);
        this._tv_SoTienVay.Name = "_tv_SoTienVay";
        this._tv_SoTienVay.Size = new System.Drawing.Size(141, 26);
        this._tv_SoTienVay.TabIndex = 7;
        this._tv_SoTienVay.TextAlignment = System.Drawing.ContentAlignment.MiddleRight;
        this._tv_SoTienVay.TextChanged += new System.EventHandler(TienVay_TinhTongCong);
        this.label11.AutoSize = true;
        this.label11.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
        this.label11.ForeColor = System.Drawing.Color.Black;
        this.label11.Location = new System.Drawing.Point(35, 140);
        this.label11.Name = "label11";
        this.label11.Size = new System.Drawing.Size(86, 20);
        this.label11.TabIndex = 0;
        this.label11.Text = "Số tiền vay";
        this.groupBox2.Controls.Add(this._cbTypeSend);
        this.groupBox2.Controls.Add(this._tg_TongCong);
        this.groupBox2.Controls.Add(this._label2);
        this.groupBox2.Controls.Add(this.label3);
        this.groupBox2.Controls.Add(this._tg_ngayGui);
        this.groupBox2.Controls.Add(this.label4);
        this.groupBox2.Controls.Add(this._tg_TienLai);
        this.groupBox2.Controls.Add(this._tg_SoNgay);
        this.groupBox2.Controls.Add(this._tg_NgayDenHan);
        this.groupBox2.Controls.Add(this.label5);
        this.groupBox2.Controls.Add(this.label6);
        this.groupBox2.Controls.Add(this.label7);
        this.groupBox2.Controls.Add(this.label14);
        this.groupBox2.Controls.Add(this._tg_LaiSuatGui);
        this.groupBox2.Controls.Add(this.label16);
        this.groupBox2.Controls.Add(this._tg_SoTienGui);
        this.groupBox2.Controls.Add(this.label17);
        this.groupBox2.Font = new System.Drawing.Font("Microsoft Sans Serif", 12.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
        this.groupBox2.Location = new System.Drawing.Point(12, 12);
        this.groupBox2.Name = "groupBox2";
        this.groupBox2.Size = new System.Drawing.Size(337, 311);
        this.groupBox2.TabIndex = 14;
        this.groupBox2.TabStop = false;
        this.groupBox2.Text = "Tiền gửi";
        //this._cbTypeSend.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
        this._cbTypeSend.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
        this._cbTypeSend.FormattingEnabled = true;
        this._cbTypeSend.Items.AddRange(new object[2] { "365", "360" });
        this._cbTypeSend.Location = new System.Drawing.Point(130, 38);
        this._cbTypeSend.Name = "_cbTypeSend";
        this._cbTypeSend.Size = new System.Drawing.Size(141, 24);
        this._cbTypeSend.TabIndex = 37;
        this._cbTypeSend.SelectedIndexChanged += new System.EventHandler(_cbTypeSend_SelectedIndexChanged);
        this._tg_TongCong.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
        this._tg_TongCong.ForeColor = System.Drawing.Color.Blue;
        //this._tg_TongCong.Label = null;
        this._tg_TongCong.Location = new System.Drawing.Point(130, 265);
        this._tg_TongCong.Name = "_tg_TongCong";
        this._tg_TongCong.ReadOnly = true;
        this._tg_TongCong.Size = new System.Drawing.Size(141, 26);
        this._tg_TongCong.TabIndex = 35;
        this._tg_TongCong.TabStop = false;
        this._tg_TongCong.TextAlignment = System.Drawing.ContentAlignment.MiddleRight;
        this._label2.AutoSize = true;
        this._label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
        this._label2.Location = new System.Drawing.Point(20, 42);
        this._label2.Name = "_label2";
        this._label2.Size = new System.Drawing.Size(89, 20);
        this._label2.TabIndex = 36;
        this._label2.Text = "Kiểu tính lãi";
        this.label3.AutoSize = true;
        this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
        this.label3.Location = new System.Drawing.Point(20, 74);
        this.label3.Name = "label3";
        this.label3.Size = new System.Drawing.Size(70, 20);
        this.label3.TabIndex = 24;
        this.label3.Text = "Ngày gửi";
        //this._tg_ngayGui.DateFormat = "dd-MM-yyyy";
        this._tg_ngayGui.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
        //this._tg_ngayGui.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
        this._tg_ngayGui.Location = new System.Drawing.Point(130, 71);
        this._tg_ngayGui.Name = "_tg_ngayGui";
        this._tg_ngayGui.Size = new System.Drawing.Size(141, 26);
        this._tg_ngayGui.TabIndex = 29;
        this._tg_ngayGui.ValueChanged += new System.EventHandler(TienGui_TinhTongCong);
        this.label4.AutoSize = true;
        this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
        this.label4.Location = new System.Drawing.Point(20, 109);
        this.label4.Name = "label4";
        this.label4.Size = new System.Drawing.Size(107, 20);
        this.label4.TabIndex = 25;
        this.label4.Text = "Ngày đến hạn";
        this._tg_TienLai.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
        this._tg_TienLai.ForeColor = System.Drawing.Color.Blue;
        //this._tg_TienLai.Label = null;
        this._tg_TienLai.Location = new System.Drawing.Point(130, 234);
        this._tg_TienLai.Name = "_tg_TienLai";
        this._tg_TienLai.ReadOnly = true;
        this._tg_TienLai.Size = new System.Drawing.Size(141, 26);
        this._tg_TienLai.TabIndex = 34;
        this._tg_TienLai.TabStop = false;
        this._tg_TienLai.TextAlignment = System.Drawing.ContentAlignment.MiddleRight;
        this._tg_SoNgay.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
        this._tg_SoNgay.ForeColor = System.Drawing.Color.Blue;
        //this._tg_SoNgay.Label = null;
        this._tg_SoNgay.Location = new System.Drawing.Point(130, 202);
        this._tg_SoNgay.Name = "_tg_SoNgay";
        this._tg_SoNgay.ReadOnly = true;
        this._tg_SoNgay.Size = new System.Drawing.Size(141, 26);
        this._tg_SoNgay.TabIndex = 33;
        this._tg_SoNgay.TabStop = false;
        this._tg_SoNgay.TextAlignment = System.Drawing.ContentAlignment.MiddleRight;
        this._tg_NgayDenHan.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
        this._tg_NgayDenHan.Location = new System.Drawing.Point(130, 106);
        this._tg_NgayDenHan.Name = "_tg_NgayDenHan";
        this._tg_NgayDenHan.Size = new System.Drawing.Size(141, 26);
        this._tg_NgayDenHan.TabIndex = 30;
        this._tg_NgayDenHan.ValueChanged += new System.EventHandler(TienGui_TinhTongCong);
        this.label5.AutoSize = true;
        this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
        this.label5.Location = new System.Drawing.Point(273, 180);
        this.label5.Name = "label5";
        this.label5.Size = new System.Drawing.Size(58, 20);
        this.label5.TabIndex = 28;
        this.label5.Text = "%/năm";
        this.label6.AutoSize = true;
        this.label6.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
        this.label6.ForeColor = System.Drawing.Color.Black;
        this.label6.Location = new System.Drawing.Point(20, 271);
        this.label6.Name = "label6";
        this.label6.Size = new System.Drawing.Size(84, 20);
        this.label6.TabIndex = 27;
        this.label6.Text = "Tổng cộng";
        this.label7.AutoSize = true;
        this.label7.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
        this.label7.ForeColor = System.Drawing.Color.Black;
        this.label7.Location = new System.Drawing.Point(20, 238);
        this.label7.Name = "label7";
        this.label7.Size = new System.Drawing.Size(83, 20);
        this.label7.TabIndex = 26;
        this.label7.Text = "Tiền lãi gửi";
        this.label14.AutoSize = true;
        this.label14.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
        this.label14.ForeColor = System.Drawing.Color.Black;
        this.label14.Location = new System.Drawing.Point(20, 205);
        this.label14.Name = "label14";
        this.label14.Size = new System.Drawing.Size(67, 20);
        this.label14.TabIndex = 23;
        this.label14.Text = "Số ngày";
        this._tg_LaiSuatGui.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
        this._tg_LaiSuatGui.ForeColor = System.Drawing.Color.Blue;
        //this._tg_LaiSuatGui.Label = null;
        this._tg_LaiSuatGui.Location = new System.Drawing.Point(130, 170);
        this._tg_LaiSuatGui.Name = "_tg_LaiSuatGui";
        this._tg_LaiSuatGui.Size = new System.Drawing.Size(141, 26);
        this._tg_LaiSuatGui.TabIndex = 32;
        this._tg_LaiSuatGui.TextAlignment = System.Drawing.ContentAlignment.MiddleRight;
        this._tg_LaiSuatGui.TextChanged += new System.EventHandler(TienGui_TinhTongCong);
        this.label16.AutoSize = true;
        this.label16.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
        this.label16.ForeColor = System.Drawing.Color.Black;
        this.label16.Location = new System.Drawing.Point(20, 173);
        this.label16.Name = "label16";
        this.label16.Size = new System.Drawing.Size(90, 20);
        this.label16.TabIndex = 22;
        this.label16.Text = "Lãi suất gửi";
        this._tg_SoTienGui.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
        this._tg_SoTienGui.ForeColor = System.Drawing.Color.Blue;
        //this._tg_SoTienGui.Label = null;
        this._tg_SoTienGui.Location = new System.Drawing.Point(130, 138);
        this._tg_SoTienGui.Name = "_tg_SoTienGui";
        this._tg_SoTienGui.Size = new System.Drawing.Size(141, 26);
        this._tg_SoTienGui.TabIndex = 31;
        this._tg_SoTienGui.TextAlignment = System.Drawing.ContentAlignment.MiddleRight;
        this._tg_SoTienGui.TextChanged += new System.EventHandler(TienGui_TinhTongCong);
        this.label17.AutoSize = true;
        this.label17.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
        this.label17.ForeColor = System.Drawing.Color.Black;
        this.label17.Location = new System.Drawing.Point(20, 141);
        this.label17.Name = "label17";
        this.label17.Size = new System.Drawing.Size(84, 20);
        this.label17.TabIndex = 21;
        this.label17.Text = "Số tiền gửi";
        this.label15.AutoSize = true;
        this.label15.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
        this.label15.Location = new System.Drawing.Point(129, 360);
        this.label15.Name = "label15";
        this.label15.Size = new System.Drawing.Size(218, 20);
        this.label15.TabIndex = 15;
        this.label15.Text = "Chênh lệch Tiền gửi - Tiền vay";
        base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
        base.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
        base.ClientSize = new System.Drawing.Size(723, 388);
        base.Controls.Add(this.txtChenhLenh);
        base.Controls.Add(this.groupBox1);
        base.Controls.Add(this.groupBox2);
        base.Controls.Add(this.label15);
        base.Name = "f_utility_tinhlai";
        this.Text = "Tính Lãi";
        base.Load += new System.EventHandler(TinhLai_Load);
        this.groupBox1.ResumeLayout(false);
        this.groupBox1.PerformLayout();
        this.groupBox2.ResumeLayout(false);
        this.groupBox2.PerformLayout();
        base.ResumeLayout(false);
        base.PerformLayout();
    }
}
