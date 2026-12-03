using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using Controls.Controls;
using Controls.Forms;
using GD.Properties;
using Models.ResourceFiles.Messages;
using Sunny.UI;

namespace GD.Homes;

public class GD_Homes_TenFileHS_Setting : BaseForm
{
	public Action<string> OKFunc;

	private IContainer components;

	private TextBox_MB txtFileName;

	private Button_5491 btnClear;

	private Button_5491 btnButtonName;

	private Button_5491 btnFormName;

	private Button_5491 btnTimeTick;

	private Button_5491 btnyyMMdd;

	private Button_5491 btnddMMyy;

	private Button_5491 btnCancel;

	private Button_5491 btnOK;

	private Button_5491 btnDefault;

	private Button_5491 btnHHmmss;

	private UIRichTextBox richTextBox1;

	public string TextOption
	{
		get
		{
			return txtFileName.Text;
		}
		set
		{
			txtFileName.Text = value;
		}
	}

	public GD_Homes_TenFileHS_Setting()
	{
		InitializeComponent();
	}

	private void btnButtonName_Click(object sender, EventArgs e)
	{
		UITextBox apcTextBox = txtFileName;
		apcTextBox.Text = apcTextBox.Text + ((!string.IsNullOrEmpty(txtFileName.Text)) ? "_" : "") + "[TenNutBam]";
	}

	private void btnFormName_Click(object sender, EventArgs e)
	{
		UITextBox apcTextBox = txtFileName;
		apcTextBox.Text = apcTextBox.Text + ((!string.IsNullOrEmpty(txtFileName.Text)) ? "_" : "") + "[TenHoSo]";
	}

	private void btnTimeTick_Click(object sender, EventArgs e)
	{
		UITextBox apcTextBox = txtFileName;
		apcTextBox.Text = apcTextBox.Text + ((!string.IsNullOrEmpty(txtFileName.Text)) ? "_" : "") + "[ThoiGianTick]";
	}

	private void btnyyMMdd_Click(object sender, EventArgs e)
	{
		UITextBox apcTextBox = txtFileName;
		apcTextBox.Text = apcTextBox.Text + ((!string.IsNullOrEmpty(txtFileName.Text)) ? "_" : "") + "[NamThangNgay]";
	}

	private void btnddMMyy_Click(object sender, EventArgs e)
	{
		UITextBox apcTextBox = txtFileName;
		apcTextBox.Text = apcTextBox.Text + ((!string.IsNullOrEmpty(txtFileName.Text)) ? "_" : "") + "[NgayThangNam]";
	}

	private void btnHHmmss_Click(object sender, EventArgs e)
	{
		UITextBox apcTextBox = txtFileName;
		apcTextBox.Text = apcTextBox.Text + ((!string.IsNullOrEmpty(txtFileName.Text)) ? "_" : "") + "[GioPhutGiay]";
	}

	private void btnOK_Click(object sender, EventArgs e)
	{
		OKFunc?.Invoke(txtFileName.Text);
        this.ShowSuccessTip(Res_Messages.UpdateSuccess);
		Close();
	}

	private void btnCancel_Click(object sender, EventArgs e)
	{
		Close();
	}

	private void btnClear_Click(object sender, EventArgs e)
	{
		txtFileName.Text = string.Empty;
	}

	private void btnDefault_Click(object sender, EventArgs e)
	{
		txtFileName.Text += "[TenKhachHang]_[TenNutBam]";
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(GD_Homes_TenFileHS_Setting));
            this.txtFileName = new Controls.Controls.TextBox_MB();
        this.btnClear = new Controls.Controls.Button_5491();
        this.btnButtonName = new Controls.Controls.Button_5491();
            this.btnFormName = new Controls.Controls.Button_5491();
            this.btnTimeTick = new Controls.Controls.Button_5491();
            this.btnyyMMdd = new Controls.Controls.Button_5491();
            this.btnddMMyy = new Controls.Controls.Button_5491();
            this.btnCancel = new Controls.Controls.Button_5491();
        this.btnOK = new Controls.Controls.Button_5491();
        this.btnDefault = new Controls.Controls.Button_5491();
            this.btnHHmmss = new Controls.Controls.Button_5491();
            this.richTextBox1 = new Sunny.UI.UIRichTextBox();

            this.SuspendLayout();
            // 
            // txtFileName
            // 
            this.txtFileName.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtFileName.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtFileName.Location = new System.Drawing.Point(12, 38);
            this.txtFileName.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.txtFileName.MinimumSize = new System.Drawing.Size(1, 16);
            this.txtFileName.Name = "txtFileName";
            this.txtFileName.Padding = new System.Windows.Forms.Padding(5);
            this.txtFileName.ShowText = false;
            this.txtFileName.Size = new System.Drawing.Size(491, 26);
            this.txtFileName.TabIndex = 18;
            this.txtFileName.TextAlignment = System.Drawing.ContentAlignment.MiddleLeft;
            this.txtFileName.Watermark = "";
            // 
            // btnClear
            // 
            this.btnClear.Cursor = System.Windows.Forms.Cursors.Hand;
        this.btnClear.ButtonType = global::Controls.Controls.ButtonType.Delete;
            this.btnClear.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.btnClear.Location = new System.Drawing.Point(507, 35);
            this.btnClear.MinimumSize = new System.Drawing.Size(1, 1);
            this.btnClear.Name = "btnClear";
            this.btnClear.Radius = 10;
            this.btnClear.Size = new System.Drawing.Size(82, 31);
            this.btnClear.Symbol = 361944;
            this.btnClear.TabIndex = 19;
            this.btnClear.Text = "Xóa";
            this.btnClear.TipsFont = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.btnClear.Click += new System.EventHandler(this.btnClear_Click);
            // 
            // btnButtonName
            // 
            this.btnButtonName.ButtonType = global::Controls.Controls.ButtonType.None;
            this.btnButtonName.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnButtonName.Location = new System.Drawing.Point(12, 70);
            this.btnButtonName.Margin = new System.Windows.Forms.Padding(4);
            this.btnButtonName.Name = "btnButtonName";
            this.btnButtonName.Size = new System.Drawing.Size(250, 32);
            this.btnButtonName.TabIndex = 22;
            this.btnButtonName.Text = "Tên Mẫu biểu";
            //this.btnButtonName.UseVisualStyleBackColor = true;
            this.btnButtonName.Click += new System.EventHandler(this.btnButtonName_Click);
            // 
            // btnFormName
            // 
            this.btnFormName.ButtonType = global::Controls.Controls.ButtonType.None;
            this.btnFormName.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnFormName.Location = new System.Drawing.Point(12, 110);
            this.btnFormName.Margin = new System.Windows.Forms.Padding(4);
            this.btnFormName.Name = "btnFormName";
            this.btnFormName.Size = new System.Drawing.Size(250, 32);
            this.btnFormName.TabIndex = 23;
            this.btnFormName.Text = "Tên form hồ sơ";
            //this.btnFormName.UseVisualStyleBackColor = true;
            this.btnFormName.Click += new System.EventHandler(this.btnFormName_Click);
            // 
            // btnTimeTick
            // 
            this.btnTimeTick.ButtonType = global::Controls.Controls.ButtonType.None;
            this.btnTimeTick.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnTimeTick.Location = new System.Drawing.Point(13, 270);
            this.btnTimeTick.Margin = new System.Windows.Forms.Padding(4);
            this.btnTimeTick.Name = "btnTimeTick";
            this.btnTimeTick.Size = new System.Drawing.Size(250, 32);
            this.btnTimeTick.TabIndex = 24;
            this.btnTimeTick.Text = "Thời gian Tick";
            //this.btnTimeTick.UseVisualStyleBackColor = true;
            this.btnTimeTick.Click += new System.EventHandler(this.btnTimeTick_Click);
            // 
            // btnyyMMdd
            // 
            this.btnyyMMdd.ButtonType = global::Controls.Controls.ButtonType.None;
            this.btnyyMMdd.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnyyMMdd.Location = new System.Drawing.Point(13, 190);
            this.btnyyMMdd.Margin = new System.Windows.Forms.Padding(4);
            this.btnyyMMdd.Name = "btnyyMMdd";
            this.btnyyMMdd.Size = new System.Drawing.Size(250, 32);
            this.btnyyMMdd.TabIndex = 25;
            this.btnyyMMdd.Text = "Thời gian năm-tháng-ngày";
            //this.btnyyMMdd.UseVisualStyleBackColor = true;
            this.btnyyMMdd.Click += new System.EventHandler(this.btnyyMMdd_Click);
            // 
            // btnddMMyy
            // 
            this.btnddMMyy.ButtonType = global::Controls.Controls.ButtonType.None;
            this.btnddMMyy.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnddMMyy.Location = new System.Drawing.Point(13, 230);
            this.btnddMMyy.Margin = new System.Windows.Forms.Padding(4);
            this.btnddMMyy.Name = "btnddMMyy";
            this.btnddMMyy.Size = new System.Drawing.Size(250, 32);
            this.btnddMMyy.TabIndex = 26;
            this.btnddMMyy.Text = "Thời gian ngày-tháng-năm";
            //this.btnddMMyy.UseVisualStyleBackColor = true;
            this.btnddMMyy.Click += new System.EventHandler(this.btnddMMyy_Click);
            // 
            // btnCancel
            // 
            this.btnCancel.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnCancel.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnCancel.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(80)))), ((int)(((byte)(80)))));
            this.btnCancel.FillColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(80)))), ((int)(((byte)(80)))));
            this.btnCancel.FillHoverColor = System.Drawing.Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(115)))), ((int)(((byte)(115)))));
            this.btnCancel.FillPressColor = System.Drawing.Color.FromArgb(((int)(((byte)(184)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.btnCancel.FillSelectedColor = System.Drawing.Color.FromArgb(((int)(((byte)(184)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.btnCancel.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnCancel.LightColor = System.Drawing.Color.FromArgb(((int)(((byte)(253)))), ((int)(((byte)(243)))), ((int)(((byte)(243)))));
            this.btnCancel.Location = new System.Drawing.Point(511, 341);
            this.btnCancel.MinimumSize = new System.Drawing.Size(1, 1);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Padding = new System.Windows.Forms.Padding(0, 0, 5, 0);
            this.btnCancel.Radius = 10;
            this.btnCancel.RectColor = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(80)))), ((int)(((byte)(80)))));
            this.btnCancel.RectHoverColor = System.Drawing.Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(115)))), ((int)(((byte)(115)))));
            this.btnCancel.RectPressColor = System.Drawing.Color.FromArgb(((int)(((byte)(184)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.btnCancel.RectSelectedColor = System.Drawing.Color.FromArgb(((int)(((byte)(184)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.btnCancel.Size = new System.Drawing.Size(82, 32);
            this.btnCancel.Style = Sunny.UI.UIStyle.Custom;
            this.btnCancel.Symbol = 361453;
            this.btnCancel.TabIndex = 27;
            this.btnCancel.Text = "&Hùy";
            this.btnCancel.TipsFont = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            // 
            // btnOK
            // 
            this.btnOK.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnOK.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnOK.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnOK.Location = new System.Drawing.Point(393, 341);
            this.btnOK.MinimumSize = new System.Drawing.Size(1, 1);
            this.btnOK.Name = "btnOK";
            this.btnOK.Padding = new System.Windows.Forms.Padding(0, 0, 5, 0);
            this.btnOK.Radius = 10;
            this.btnOK.Size = new System.Drawing.Size(112, 32);
            this.btnOK.TabIndex = 28;
            this.btnOK.Text = "&Xác nhận";
            this.btnOK.TipsFont = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.btnOK.Click += new System.EventHandler(this.btnOK_Click);
            // 
            // btnDefault
            // 
            this.btnDefault.ButtonType = global::Controls.Controls.ButtonType.None;
            this.btnDefault.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnDefault.Location = new System.Drawing.Point(13, 310);
            this.btnDefault.Margin = new System.Windows.Forms.Padding(4);
            this.btnDefault.Name = "btnDefault";
            this.btnDefault.Size = new System.Drawing.Size(250, 32);
            this.btnDefault.TabIndex = 29;
            this.btnDefault.Text = "Đặt lại mặc định";
            //this.btnDefault.UseVisualStyleBackColor = true;
            this.btnDefault.Click += new System.EventHandler(this.btnDefault_Click);
            // 
            // btnHHmmss
            // 
            this.btnHHmmss.ButtonType = global::Controls.Controls.ButtonType.None;
            this.btnHHmmss.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnHHmmss.Location = new System.Drawing.Point(12, 150);
            this.btnHHmmss.Margin = new System.Windows.Forms.Padding(4);
            this.btnHHmmss.Name = "btnHHmmss";
            this.btnHHmmss.Size = new System.Drawing.Size(250, 32);
            this.btnHHmmss.TabIndex = 31;
            this.btnHHmmss.Text = "Giờ-phút-giây";
            //this.btnHHmmss.UseVisualStyleBackColor = true;
            this.btnHHmmss.Click += new System.EventHandler(this.btnHHmmss_Click);
            // 
            // richTextBox1
            // 
            this.richTextBox1.FillColor = System.Drawing.Color.White;
            this.richTextBox1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.richTextBox1.Location = new System.Drawing.Point(269, 70);
            this.richTextBox1.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.richTextBox1.MinimumSize = new System.Drawing.Size(1, 1);
            this.richTextBox1.Name = "richTextBox1";
            this.richTextBox1.Padding = new System.Windows.Forms.Padding(2);
            this.richTextBox1.ReadOnly = true;
            this.richTextBox1.ShowText = false;
            this.richTextBox1.Size = new System.Drawing.Size(320, 272);
            this.richTextBox1.TabIndex = 32;
            this.richTextBox1.TextAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            this.richTextBox1.Text = resources.GetString("richTextBox1.Text");
        // 
        // F_Main_PopupSetting
        // 
        this.AcceptButton = this.btnOK;
            // Scale theo DPI màn hình (trước đây None: không scale). Ở 100% hệ số = 1, không đổi gì.
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.CancelButton = this.btnCancel;
            this.ClientSize = new System.Drawing.Size(605, 386);
            this.Controls.Add(this.richTextBox1);
            this.Controls.Add(this.btnHHmmss);
            this.Controls.Add(this.btnDefault);
            this.Controls.Add(this.btnOK);
            this.Controls.Add(this.btnCancel);
            this.Controls.Add(this.btnddMMyy);
            this.Controls.Add(this.btnyyMMdd);
            this.Controls.Add(this.btnTimeTick);
            this.Controls.Add(this.btnFormName);
            this.Controls.Add(this.btnButtonName);
            this.Controls.Add(this.btnClear);
            this.Controls.Add(this.txtFileName);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Name = "F_Main_PopupSetting";
            this.Text = "Cấu hình tùy chọn tên hồ sơ xuất ra";
            this.ZoomScaleRect = new System.Drawing.Rectangle(15, 15, 605, 386);
            this.ResumeLayout(false);

	}
}
