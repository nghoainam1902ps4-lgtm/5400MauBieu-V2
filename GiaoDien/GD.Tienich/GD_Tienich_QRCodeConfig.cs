using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using Controls.Controls;
using Controls.Forms;
using Ninject;
using Ninject.Parameters;
using Models.Extensions;
using Models.Helpers;
using Models.Interfaces.Utility;
using Models.Models.Core;
using Models.Models.Utility;
using Sunny.UI;
using Models.ResourceFiles.Messages;

namespace GD.Tienich;

public class GD_Tienich_QRCodeConfig : BaseForm
{
	private IUtilityService _utilityService;

	private IContainer components;

	private Button_5491 btnClose;

	private Button_5491 btnSave;

	private Grid5491 gridData;

	private ComboBox_5491 cbbQRCodeGroup;

	private Button_5491 btnReload;

	private Button_5491 btnSetting;

	public bool ReloadQRCode { get; set; }

	public GD_Tienich_QRCodeConfig(IUtilityService utilityService)
	{
		InitializeComponent();
		_utilityService = utilityService;
	}

	private void Reload()
	{
		ResponseModel<List<QRCodeGroupConfigModel>> qRCodeGroups = _utilityService.GetQRCodeGroups(FormCore.User);
		if (qRCodeGroups.IsSuccess)
		{
			cbbQRCodeGroup.DataSource = qRCodeGroups.Data;
		}
		else
		{
            this.ShowErrorDialog(Res_Warning.ErrorTitle, qRCodeGroups.Message, UIStyle.Red, true, 3000);
        }
	}

	private void F_Utility_QRCode_Load(object sender, EventArgs e)
	{
		Reload();
	}

	private void cbbQRCodeGroup_SelectedIndexChanged(object sender, EventArgs e)
	{
		if (cbbQRCodeGroup.SelectedValue is QRCodeGroupConfigModel qRCodeGroupConfigModel)
		{
			ResponseModel<List<QRCodeConfigModel>> qRCodes = _utilityService.GetQRCodes(FormCore.User, qRCodeGroupConfigModel.Id);
			if (qRCodes.IsSuccess)
			{
				gridData.DataSource = new BindingList<QRCodeConfigModel>(qRCodes.Data);
				gridData.Columns["OutSiteCode"].ReadOnly = true;
			}
			else
			{
                this.ShowErrorDialog(Res_Warning.ErrorTitle, qRCodes.Message, UIStyle.Red, true, 3000);
            }
		}
	}

	private void btnClose_Click(object sender, EventArgs e)
	{
		Close();
	}

	private void btnSave_Click(object sender, EventArgs e)
	{
		gridData.EndEdit();
		if (!(cbbQRCodeGroup.SelectedValue is QRCodeGroupConfigModel qRCodeGroupConfigModel))
		{
			return;
		}
		List<QRCodeConfigModel> list = (from q in (gridData.DataSource as BindingList<QRCodeConfigModel>).ToList()
			where q.InsiteCode.IsNotNullAndWhiteSpace()
			select q).ToList();
		for (int i = 0; i < list.Count - 1; i++)
		{
			for (int j = i + 1; j < list.Count; j++)
			{
				if (list[i].InsiteCode.ToLower().Trim() == list[j].InsiteCode.ToLower().Trim())
				{
                    this.ShowErrorDialog(Res_Warning.ErrorTitle, "Mỗi dòng Dữ liệu Cấu hình phải là duy nhất!", UIStyle.Red, true, 3000);
                    return;
				}
			}
		}
		ResponseModel<List<QRCodeConfigModel>> responseModel = _utilityService.SaveQRCodes(FormCore.User, qRCodeGroupConfigModel.Id, list);
		if (responseModel.IsSuccess)
		{
			gridData.DataSource = new BindingList<QRCodeConfigModel>(responseModel.Data);
			ReloadQRCode = true;
            this.ShowSuccessDialog(Res_Messages.Complete, "Lưu thành công cho " + qRCodeGroupConfigModel.GroupName, UIStyle.Green, true, 3000);
        }
		else
		{
            this.ShowErrorDialog(Res_Warning.ErrorTitle, responseModel.Message, UIStyle.Red, true, 3000);
        }
	}

	private void btnReload_Click(object sender, EventArgs e)
	{
		cbbQRCodeGroup_SelectedIndexChanged(null, null);
		this.ShowSuccessTip(Res_Messages.UpdateSuccess);
	}

	private void btnSetting_Click(object sender, EventArgs e)
	{
		GD_Tienich_QRCodeGroupConfig f_Utility_QRCodeGroupConfig = MauBieuIoc.Kernel.Get<GD_Tienich_QRCodeGroupConfig>(new IParameter[0]);
		f_Utility_QRCodeGroupConfig.ShowDialog();
		Reload();
		if (f_Utility_QRCodeGroupConfig.ReloadQRCode)
		{
			ReloadQRCode = f_Utility_QRCodeGroupConfig.ReloadQRCode;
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
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(GD.Tienich.GD_Tienich_QRCodeConfig));
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle = new System.Windows.Forms.DataGridViewCellStyle();
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
		this.btnClose = new Controls.Controls.Button_5491();
		this.btnSave = new Controls.Controls.Button_5491();
		this.gridData = new Controls.Controls.Grid5491();
		this.cbbQRCodeGroup = new Controls.Controls.ComboBox_5491();
		this.btnReload = new Controls.Controls.Button_5491();
		this.btnSetting = new Controls.Controls.Button_5491();
		((System.ComponentModel.ISupportInitialize)this.gridData).BeginInit();
		base.SuspendLayout();
		this.btnClose.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
		this.btnClose.ButtonType = global::Controls.Controls.ButtonType.Close;
		this.btnClose.DialogResult = System.Windows.Forms.DialogResult.Cancel;
		this.btnClose.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.btnClose.Location = new System.Drawing.Point(537, 318);
		this.btnClose.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
		this.btnClose.Name = "btnClose";
		this.btnClose.Padding = new System.Windows.Forms.Padding(0, 0, 5, 0);
		this.btnClose.Size = new System.Drawing.Size(84, 32);
		this.btnClose.TabIndex = 19;
		this.btnClose.Text = "Đóng";
		this.btnClose.Click += new System.EventHandler(btnClose_Click);
		this.btnSave.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
		this.btnSave.ButtonType = global::Controls.Controls.ButtonType.Done;
		this.btnSave.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.btnSave.Location = new System.Drawing.Point(456, 318);
		this.btnSave.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
		this.btnSave.Name = "btnSave";
		this.btnSave.Padding = new System.Windows.Forms.Padding(0, 0, 5, 0);
		this.btnSave.Size = new System.Drawing.Size(73, 32);
		this.btnSave.TabIndex = 18;
		this.btnSave.Text = "Lưu";
		this.btnSave.Click += new System.EventHandler(btnSave_Click);
		this.gridData.AllowUserToAddRows = false;
		this.gridData.AllowUserToDeleteRows = false;
		this.gridData.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.gridData.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
		this.gridData.AutoSizeRowsMode = System.Windows.Forms.DataGridViewAutoSizeRowsMode.AllCells;
		this.gridData.BackgroundColor = System.Drawing.Color.White;
		dataGridViewCellStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle.BackColor = Color.FromArgb(235, 243, 255);
        dataGridViewCellStyle.Font = new System.Drawing.Font("Microsoft Sans Serif", 10f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle.ForeColor = System.Drawing.SystemColors.WindowText;
		dataGridViewCellStyle.SelectionBackColor = System.Drawing.SystemColors.Highlight;
		dataGridViewCellStyle.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
		dataGridViewCellStyle.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
		this.gridData.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle;
		this.gridData.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		this.gridData.Location = new System.Drawing.Point(12, 70);
		this.gridData.Name = "gridData";
		dataGridViewCellStyle2.Font = new System.Drawing.Font("Microsoft Sans Serif", 10f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle2.BackColor = System.Drawing.Color.White;
        this.gridData.RowsDefaultCellStyle = dataGridViewCellStyle2;
        this.gridData.AlternatingRowsDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(235, 243, 255);
        this.gridData.RowTemplate.Height = 25;
		this.gridData.Size = new System.Drawing.Size(609, 243);
		this.gridData.TabIndex = 20;
		this.cbbQRCodeGroup.DisplayMember = "GroupName";
		//this.cbbQRCodeGroup.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.cbbQRCodeGroup.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		//this.cbbQRCodeGroup.FormattingEnabled = true;
		this.cbbQRCodeGroup.IsUserChange = false;
		this.cbbQRCodeGroup.Location = new System.Drawing.Point(12, 37);
		this.cbbQRCodeGroup.Name = "cbbQRCodeGroup";
		this.cbbQRCodeGroup.Optional = null;
		this.cbbQRCodeGroup.Size = new System.Drawing.Size(330, 28);
		this.cbbQRCodeGroup.TabIndex = 21;
		this.cbbQRCodeGroup.SelectedIndexChanged += new System.EventHandler(cbbQRCodeGroup_SelectedIndexChanged);
		this.btnReload.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
		this.btnReload.ButtonType = global::Controls.Controls.ButtonType.Check;
		this.btnReload.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.btnReload.Location = new System.Drawing.Point(345, 318);
		this.btnReload.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
		this.btnReload.Name = "btnReload";
		this.btnReload.Padding = new System.Windows.Forms.Padding(0, 0, 5, 0);
		this.btnReload.Size = new System.Drawing.Size(103, 32);
		this.btnReload.TabIndex = 22;
		this.btnReload.Text = "Làm mới";
		this.btnReload.Click += new System.EventHandler(btnReload_Click);
		this.btnSetting.ButtonType = global::Controls.Controls.ButtonType.Setting;
		this.btnSetting.Font = new System.Drawing.Font("Microsoft Sans Serif", 11f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.btnSetting.Location = new System.Drawing.Point(348, 2);
		this.btnSetting.Name = "btnSetting";
		this.btnSetting.Size = new System.Drawing.Size(112, 32);
		this.btnSetting.TabIndex = 23;
		this.btnSetting.Text = "Chỉnh sửa";
		this.btnSetting.Click += new System.EventHandler(btnSetting_Click);
		base.AutoScaleDimensions = new System.Drawing.SizeF(6f, 13f);
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		base.ClientSize = new System.Drawing.Size(634, 361);
		base.Controls.Add(this.btnSetting);
		base.Controls.Add(this.btnReload);
		base.Controls.Add(this.cbbQRCodeGroup);
		base.Controls.Add(this.gridData);
		base.Controls.Add(this.btnClose);
		base.Controls.Add(this.btnSave);
		base.Name = "F_Utility_QRCodeConfig";
		this.Text = "Cấu hình Scan QR";
		base.Load += new System.EventHandler(F_Utility_QRCode_Load);
		((System.ComponentModel.ISupportInitialize)this.gridData).EndInit();
		base.ResumeLayout(false);
	}
}
