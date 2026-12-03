using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using Controls.Controls;
using Controls.Forms;
using Models.Interfaces.Main;
using Models.Models.Core;
using Sunny.UI;

namespace GD.Homes;

public class GD_Homes_PhucHoiDuLieu : BaseForm
{
	private IMainStartupBusiness _mainStartupBusiness;

	private IContainer components;

	private FlowLayoutPanel pnMain;

	private UISymbolButton btnConfirm;

	private Label label1;

	public static bool IsShow { get; set; }

	public GD_Homes_PhucHoiDuLieu(IMainStartupBusiness mainStartupBusiness)
	{
		InitializeComponent();
		_mainStartupBusiness = mainStartupBusiness;
	}

	private RadioButton CreateRadioButton(string text, string value)
	{
		return new RadioButton
		{
			AutoSize = true,
			Name = "rdbt",
			TabStop = true,
			Text = "Dữ liệu lúc: " + text,
			UseVisualStyleBackColor = true,
			Tag = value
		};
	}

	private void F_Main_RestoreData_Load(object sender, EventArgs e)
	{
		Dictionary<string, DateTime> dataNameList = _mainStartupBusiness.GetDataNameList(FormCore.User);
		if (dataNameList.Count == 0)
		{
			ShowMessage("Không có dữ liệu dự phòng!");
			Close();
			return;
		}
		foreach (KeyValuePair<string, DateTime> item in dataNameList)
		{
			RadioButton value = CreateRadioButton(item.Value.ToString("dd/MM/yyyy HH:mm:ss"), item.Key);
			pnMain.Controls.Add(value);
		}
	}

	private void btnConfirm_Click(object sender, EventArgs e)
	{
		RadioButton radioButton = (from RadioButton q in pnMain.Controls
			where q.Checked
			select q).SingleOrDefault();
		if (radioButton == null)
		{
			ShowMessage("Vui lòng chọn thời điểm phục hồi dữ liệu");
			return;
		}
		string tempName = radioButton.Tag as string;
		ResponseModel responseModel = _mainStartupBusiness.RestoreDatabase(FormCore.User, tempName);
		if (responseModel.IsSuccess)
		{
			ShowMessage("Đã phục hồi thành công, vùi lòng khởi động lại chương trình!");
			Application.Restart();
		}
		else
		{
			ShowError(responseModel.Message);
		}
	}

	private void F_Main_RestoreData_Shown(object sender, EventArgs e)
	{
		IsShow = true;
	}

	private void F_Main_RestoreData_FormClosed(object sender, FormClosedEventArgs e)
	{
		IsShow = false;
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
            this.pnMain = new System.Windows.Forms.FlowLayoutPanel();
            this.btnConfirm = new Sunny.UI.UISymbolButton();
            this.label1 = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // pnMain
            // 
            this.pnMain.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.pnMain.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
            // Một cột + thanh cuộn dọc: trước đây WrapContents (mặc định true) đẩy bản sao lưu thứ 8 trở đi
            // sang cột thứ hai nằm ngoài khung nên bị che, không chọn được.
            this.pnMain.WrapContents = false;
            this.pnMain.AutoScroll = true;
            this.pnMain.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.pnMain.Location = new System.Drawing.Point(12, 74);
            this.pnMain.Name = "pnMain";
            this.pnMain.Size = new System.Drawing.Size(276, 174);
            this.pnMain.TabIndex = 0;
            // 
            // btnConfirm
            // 
            this.btnConfirm.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnConfirm.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnConfirm.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnConfirm.Location = new System.Drawing.Point(179, 256);
            this.btnConfirm.MinimumSize = new System.Drawing.Size(1, 1);
            this.btnConfirm.Name = "btnConfirm";
            this.btnConfirm.Padding = new System.Windows.Forms.Padding(0, 0, 5, 0);
            this.btnConfirm.Radius = 10;
            this.btnConfirm.Size = new System.Drawing.Size(109, 32);
            this.btnConfirm.Symbol = 361880;
            this.btnConfirm.TabIndex = 1;
            this.btnConfirm.Text = "Phục hồi";
            this.btnConfirm.TipsFont = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.btnConfirm.Click += new System.EventHandler(this.btnConfirm_Click);
            // 
            // label1
            // 
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.Red;
            this.label1.Location = new System.Drawing.Point(12, 35);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(276, 38);
            this.label1.TabIndex = 2;
            this.label1.Text = "Dữ liệu của bạn có thể đã bị hỏng, vui lòng chọn thời điểm để cập nhật dữ liệu dự" +
    " phòng";
            // 
            // F_Main_RestoreData
            // 
            // Scale theo DPI màn hình (trước đây None: không scale). Ở 100% hệ số = 1, không đổi gì.
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.ClientSize = new System.Drawing.Size(300, 297);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.btnConfirm);
            this.Controls.Add(this.pnMain);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "F_Main_RestoreData";
            this.Text = "Phục hồi dữ liệu";
            this.ZoomScaleRect = new System.Drawing.Rectangle(15, 15, 300, 297);
            this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.F_Main_RestoreData_FormClosed);
            this.Load += new System.EventHandler(this.F_Main_RestoreData_Load);
            this.Shown += new System.EventHandler(this.F_Main_RestoreData_Shown);
            this.ResumeLayout(false);

	}
}
