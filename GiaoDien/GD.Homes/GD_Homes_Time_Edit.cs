using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using Controls.Controls;
using Controls.Forms;
using Models.Extensions;
using Models.Interfaces.Main;
using Models.Models.Core;
using Models.Models.Main;
using Models.ResourceFiles.Main;

namespace GD.Homes;

public class GD_Homes_Time_Edit : BaseForm
{
	private IMainStartupBusiness _business;

	private bool _isSuccess;

	private IContainer components;

	private TableLayoutPanel tableLayoutPanel1;

	private Label label1;

	private Label label2;

	private TextBox txtCode;

	private RichTextBox txtKey;

	private Button_5491 btnCreateCode;

	private Label label3;

	private Button_5491 btnExecute;

	private Label label4;

	public GD_Homes_Time_Edit(IMainStartupBusiness business)
	{
		InitializeComponent();
		_business = business;
	}

	private void btnCreateCode_Click(object sender, EventArgs e)
	{
		btnCreateCode.Enabled = false;
		txtCode.Text = Guid.NewGuid().ToString().ToUpper();
		txtCode.Focus();
		txtCode.SelectAll();
	}

	private void btnExecute_Click(object sender, EventArgs e)
	{
		if (txtKey.Text.IsNotNullAndWhiteSpace() && txtCode.Text.IsNullOrWhiteSpace())
		{
			ShowError("Bạn chưa nhập mã phản hồi!");
			return;
		}
		ResponseModel<LastAccessModel> responseModel = _business.ValidateTData<LastAccessModel>(Resources.pro_pub, txtKey.Text);
		if (!responseModel.IsSuccess)
		{
			ShowError("Mã phản hồi không đúng!");
			return;
		}
		if (responseModel.Data.ClientKey != txtCode.Text)
		{
			ShowError("Mã khởi tạo không hợp lệ!");
			return;
		}
		ResponseModel responseModel2 = _business.ManualUpdateLassAccess(FormCore.User, responseModel.Data.LastAccessTime);
		if (!responseModel2.IsSuccess)
		{
			ShowError(responseModel2.Message);
			return;
		}
		_isSuccess = true;
		Close();
	}

	private void F_Main_Edit_LassAccess_FormClosing(object sender, FormClosingEventArgs e)
	{
		if (txtCode.Text.IsNotNullAndWhiteSpace() && !_isSuccess)
		{
			if (ShowConfirm("Bạn chưa thực hiện sửa lỗi!, bạn vẫn muốn thoát?") != DialogResult.Yes)
			{
				e.Cancel = true;
			}
			else
			{
				txtCode.Text = string.Empty;
			}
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
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(GD.Homes.GD_Homes_Time_Edit));
		this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
		this.label1 = new System.Windows.Forms.Label();
		this.label2 = new System.Windows.Forms.Label();
		this.txtCode = new System.Windows.Forms.TextBox();
		this.txtKey = new System.Windows.Forms.RichTextBox();
		this.btnCreateCode = new Controls.Controls.Button_5491();
		this.label3 = new System.Windows.Forms.Label();
		this.btnExecute = new Controls.Controls.Button_5491();
		this.label4 = new System.Windows.Forms.Label();
		this.tableLayoutPanel1.SuspendLayout();
		base.SuspendLayout();
		this.tableLayoutPanel1.ColumnCount = 3;
		this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 100f));
		this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100f));
		this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 100f));
		this.tableLayoutPanel1.Controls.Add(this.label1, 0, 0);
		this.tableLayoutPanel1.Controls.Add(this.label2, 0, 1);
		this.tableLayoutPanel1.Controls.Add(this.txtCode, 1, 0);
		this.tableLayoutPanel1.Controls.Add(this.txtKey, 1, 1);
		this.tableLayoutPanel1.Controls.Add(this.btnCreateCode, 2, 0);
		this.tableLayoutPanel1.Controls.Add(this.label3, 0, 2);
		this.tableLayoutPanel1.Controls.Add(this.btnExecute, 2, 3);
		this.tableLayoutPanel1.Controls.Add(this.label4, 0, 3);
		this.tableLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Fill;
		this.tableLayoutPanel1.Location = new System.Drawing.Point(0, 0);
		this.tableLayoutPanel1.Name = "tableLayoutPanel1";
		// Chừa lề để viền form không đè lên control sát mép
		this.tableLayoutPanel1.Padding = new System.Windows.Forms.Padding(6, 4, 6, 6);
		this.tableLayoutPanel1.RowCount = 4;
		this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 35f));
		this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100f));
		this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 60f));
		// Đủ cao cho dòng cảnh báo đỏ xuống 2 dòng và nút "Thực hiện"
		this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 52f));
		this.tableLayoutPanel1.Size = new System.Drawing.Size(657, 380);
		this.tableLayoutPanel1.TabIndex = 0;
		this.label1.Anchor = System.Windows.Forms.AnchorStyles.Left;
		this.label1.AutoSize = true;
		this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.label1.Location = new System.Drawing.Point(3, 8);
		this.label1.Name = "label1";
		this.label1.Size = new System.Drawing.Size(86, 18);
		this.label1.TabIndex = 0;
		this.label1.Text = "Mã khởi tạo";
		this.label2.AutoSize = true;
		this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.label2.Location = new System.Drawing.Point(3, 43);
		this.label2.Margin = new System.Windows.Forms.Padding(3, 8, 3, 0);
		this.label2.Name = "label2";
		this.label2.Size = new System.Drawing.Size(89, 18);
		this.label2.TabIndex = 1;
		this.label2.Text = "Mã phản hồi";
		this.txtCode.Dock = System.Windows.Forms.DockStyle.Fill;
		this.txtCode.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.txtCode.Location = new System.Drawing.Point(103, 6);
		this.txtCode.Margin = new System.Windows.Forms.Padding(3, 6, 3, 3);
		this.txtCode.Name = "txtCode";
		this.txtCode.ReadOnly = true;
		this.txtCode.Size = new System.Drawing.Size(439, 26);
		this.txtCode.TabIndex = 2;
		this.tableLayoutPanel1.SetColumnSpan(this.txtKey, 2);
		this.txtKey.DetectUrls = false;
		this.txtKey.Dock = System.Windows.Forms.DockStyle.Fill;
		this.txtKey.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f);
		this.txtKey.Location = new System.Drawing.Point(103, 38);
		this.txtKey.Name = "txtKey";
		this.txtKey.Size = new System.Drawing.Size(539, 217);
		this.txtKey.TabIndex = 3;
		this.txtKey.Text = "";
		this.btnCreateCode.ButtonType = global::Controls.Controls.ButtonType.None;
		this.btnCreateCode.Symbol = 0;
		this.btnCreateCode.Font = new System.Drawing.Font("Microsoft Sans Serif", 11f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.btnCreateCode.Location = new System.Drawing.Point(548, 3);
		this.btnCreateCode.Name = "btnCreateCode";
		this.btnCreateCode.Size = new System.Drawing.Size(94, 29);
		this.btnCreateCode.TabIndex = 4;
		this.btnCreateCode.Text = "Tạo mã";
		this.btnCreateCode.Click += new System.EventHandler(btnCreateCode_Click);
		this.label3.AutoSize = true;
		this.tableLayoutPanel1.SetColumnSpan(this.label3, 3);
		this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.label3.Location = new System.Drawing.Point(3, 266);
		this.label3.Margin = new System.Windows.Forms.Padding(3, 8, 3, 0);
		this.label3.Name = "label3";
		this.label3.Size = new System.Drawing.Size(639, 48);
		this.label3.TabIndex = 5;
		this.label3.Text = resources.GetString("label3.Text");
		this.btnExecute.ButtonType = global::Controls.Controls.ButtonType.None;
		this.btnExecute.Symbol = 0;
		this.btnExecute.Font = new System.Drawing.Font("Microsoft Sans Serif", 11f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.btnExecute.Location = new System.Drawing.Point(548, 330);
		this.btnExecute.Margin = new System.Windows.Forms.Padding(3, 12, 3, 3);
		this.btnExecute.Name = "btnExecute";
		this.btnExecute.Size = new System.Drawing.Size(94, 29);
		this.btnExecute.TabIndex = 6;
		this.btnExecute.Text = "Thực hiện";
		this.btnExecute.Click += new System.EventHandler(btnExecute_Click);
		this.tableLayoutPanel1.SetColumnSpan(this.label4, 2);
		this.label4.Dock = System.Windows.Forms.DockStyle.Fill;
		this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f);
		this.label4.ForeColor = System.Drawing.Color.Red;
		this.label4.Location = new System.Drawing.Point(3, 326);
		this.label4.Margin = new System.Windows.Forms.Padding(3, 8, 3, 0);
		this.label4.Name = "label4";
		this.label4.Size = new System.Drawing.Size(539, 37);
		this.label4.TabIndex = 7;
		this.label4.Text = "Mã khởi tạo được tạo ngẫu nhiên, vui lòng không tắt form này khi chưa hoàn thành thực hiện sửa lỗi";
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
		base.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
		base.ClientSize = new System.Drawing.Size(657, 380);
		base.Controls.Add(this.tableLayoutPanel1);
		base.MaximizeBox = false;
		base.MinimizeBox = false;
		base.Name = "F_Main_Edit_LassAccess";
		this.Text = "Sửa lỗi thời gian hệ thống";
		base.FormClosing += new System.Windows.Forms.FormClosingEventHandler(F_Main_Edit_LassAccess_FormClosing);
		this.tableLayoutPanel1.ResumeLayout(false);
		this.tableLayoutPanel1.PerformLayout();
		base.ResumeLayout(false);
	}
}
