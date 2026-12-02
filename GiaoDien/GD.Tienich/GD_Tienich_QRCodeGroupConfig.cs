using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using Controls.Controls;
using Controls.Forms;
using Ninject;
using Ninject.Parameters;
using Models.Helpers;
using Models.Interfaces.Utility;
using Models.Models.Core;
using Models.Models.Utility;
using Models.ResourceFiles.Messages;
using Sunny.UI;

namespace GD.Tienich;

public class GD_Tienich_QRCodeGroupConfig : BaseForm
{
	private IUtilityService _utilityService;

	private IContainer components;

	private Button_5491 btnAdd;

	private Grid5491 gridData;

	private Button_5491 btnClose;

	private Button_5491 btnEdit;

	private Button_5491 btnDelete;

	public bool ReloadQRCode { get; set; }

	public GD_Tienich_QRCodeGroupConfig(IUtilityService utilityService)
	{
		InitializeComponent();
		_utilityService = utilityService;
	}

	public void Reload()
	{
		ResponseModel<List<QRCodeGroupConfigModel>> qRCodeGroups = _utilityService.GetQRCodeGroups(FormCore.User);
		if (qRCodeGroups.IsSuccess)
		{
			gridData.DataSource = qRCodeGroups.Data;
			return;
		}
        this.ShowErrorDialog(Res_Warning.ErrorTitle, qRCodeGroups.Message, UIStyle.Red, true, 3000);
        Close();
	}

	private void F_Utility_QRCodeGroupConfig_Load(object sender, EventArgs e)
	{
		Reload();
	}

	private void btnClose_Click(object sender, EventArgs e)
	{
		Close();
	}

	private void btnAdd_Click(object sender, EventArgs e)
	{
		GD_Tienich_QRCodeGroupConfigUpsert f_Utility_QRCodeGroupConfigUpsert = MauBieuIoc.Kernel.Get<GD_Tienich_QRCodeGroupConfigUpsert>(new IParameter[0]);
		f_Utility_QRCodeGroupConfigUpsert.Model = new QRCodeGroupConfigModel();
		f_Utility_QRCodeGroupConfigUpsert.SuccessAction = delegate
		{
			Reload();
			ReloadQRCode = true;
		};
		f_Utility_QRCodeGroupConfigUpsert.ShowDialog();
	}

	private void btnEdit_Click(object sender, EventArgs e)
	{
		DataGridViewSelectedCellCollection selectedCells = gridData.SelectedCells;
		if (selectedCells == null || selectedCells.Count <= 0)
		{
			return;
		}
		object dataBoundItem = gridData.SelectedCells[0].OwningRow.DataBoundItem;
		if (dataBoundItem != null)
		{
			GD_Tienich_QRCodeGroupConfigUpsert f_Utility_QRCodeGroupConfigUpsert = MauBieuIoc.Kernel.Get<GD_Tienich_QRCodeGroupConfigUpsert>(new IParameter[0]);
			f_Utility_QRCodeGroupConfigUpsert.Model = (QRCodeGroupConfigModel)dataBoundItem;
			f_Utility_QRCodeGroupConfigUpsert.SuccessAction = delegate
			{
				Reload();
				ReloadQRCode = true;
			};
			f_Utility_QRCodeGroupConfigUpsert.ShowDialog();
		}
	}

	private void btnDelete_Click(object sender, EventArgs e)
	{
		DataGridViewSelectedCellCollection selectedCells = gridData.SelectedCells;
		if (selectedCells == null || selectedCells.Count <= 0)
		{
			return;
		}
		object dataBoundItem = gridData.SelectedCells[0].OwningRow.DataBoundItem;
        //if (dataBoundItem != null && ShowConfirm("Bạn có muốn xóa " + ((QRCodeGroupConfigModel)dataBoundItem).GroupName + " không?") == DialogResult.Yes)
        if (dataBoundItem != null && this.ShowAskDialog(Res_Warning.ConfirmTitle, "Bạn có muốn xóa " + ((QRCodeGroupConfigModel)dataBoundItem).GroupName + " không?", UIStyle.Orange, false))

        {
			ResponseModel responseModel = _utilityService.DeleteQRCodeGroup(FormCore.User, ((QRCodeGroupConfigModel)dataBoundItem).Id);
			if (responseModel.IsSuccess)
			{
				Reload();
                this.ShowSuccessTip(Res_Messages.DeleteSuccess);
                ReloadQRCode = true;
			}
			else
			{
                this.ShowErrorDialog(Res_Warning.ErrorTitle, responseModel.Message, UIStyle.Red, true, 3000);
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
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(GD.Tienich.GD_Tienich_QRCodeGroupConfig));
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle = new System.Windows.Forms.DataGridViewCellStyle();
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
		this.btnAdd = new Controls.Controls.Button_5491();
		this.gridData = new Controls.Controls.Grid5491();
		this.btnClose = new Controls.Controls.Button_5491();
		this.btnEdit = new Controls.Controls.Button_5491();
		this.btnDelete = new Controls.Controls.Button_5491();
		((System.ComponentModel.ISupportInitialize)this.gridData).BeginInit();
		base.SuspendLayout();
		this.btnAdd.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
		this.btnAdd.ButtonType = global::Controls.Controls.ButtonType.Add;
		this.btnAdd.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.btnAdd.Location = new System.Drawing.Point(152, 260);
		this.btnAdd.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
		this.btnAdd.Name = "btnAdd";
		this.btnAdd.Padding = new System.Windows.Forms.Padding(0, 0, 5, 0);
		this.btnAdd.Size = new System.Drawing.Size(109, 32);
		this.btnAdd.TabIndex = 26;
		this.btnAdd.Text = "Thêm mới";
		this.btnAdd.Click += new System.EventHandler(btnAdd_Click);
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
		this.gridData.Location = new System.Drawing.Point(12, 37);
		this.gridData.Name = "gridData";
		this.gridData.ReadOnly = true;
		dataGridViewCellStyle2.Font = new System.Drawing.Font("Microsoft Sans Serif", 10f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle2.BackColor = System.Drawing.Color.White;
        this.gridData.RowsDefaultCellStyle = dataGridViewCellStyle2;
        this.gridData.AlternatingRowsDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(235, 243, 255);
        this.gridData.RowTemplate.Height = 25;
		this.gridData.Size = new System.Drawing.Size(556, 216);
		this.gridData.TabIndex = 25;
		this.btnClose.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
		this.btnClose.ButtonType = global::Controls.Controls.ButtonType.Close;
		this.btnClose.DialogResult = System.Windows.Forms.DialogResult.Cancel;
		this.btnClose.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.btnClose.Location = new System.Drawing.Point(484, 260);
		this.btnClose.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
		this.btnClose.Name = "btnClose";
		this.btnClose.Padding = new System.Windows.Forms.Padding(0, 0, 5, 0);
		this.btnClose.Size = new System.Drawing.Size(84, 32);
		this.btnClose.TabIndex = 24;
		this.btnClose.Text = "Đóng";
		this.btnClose.Click += new System.EventHandler(btnClose_Click);
		this.btnEdit.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
		this.btnEdit.ButtonType = global::Controls.Controls.ButtonType.Edit;
		this.btnEdit.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.btnEdit.Location = new System.Drawing.Point(269, 260);
		this.btnEdit.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
		this.btnEdit.Name = "btnEdit";
		this.btnEdit.Padding = new System.Windows.Forms.Padding(0, 0, 5, 0);
		this.btnEdit.Size = new System.Drawing.Size(116, 32);
		this.btnEdit.TabIndex = 23;
		this.btnEdit.Text = "Chỉnh sửa";
		this.btnEdit.Click += new System.EventHandler(btnEdit_Click);
		this.btnDelete.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
		this.btnDelete.ButtonType = global::Controls.Controls.ButtonType.Delete;
		this.btnDelete.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.btnDelete.Location = new System.Drawing.Point(393, 260);
		this.btnDelete.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
		this.btnDelete.Name = "btnDelete";
		this.btnDelete.Padding = new System.Windows.Forms.Padding(0, 0, 5, 0);
		this.btnDelete.Size = new System.Drawing.Size(83, 32);
		this.btnDelete.TabIndex = 27;
		this.btnDelete.Text = "Xóa";
		this.btnDelete.Click += new System.EventHandler(btnDelete_Click);
		base.AutoScaleDimensions = new System.Drawing.SizeF(6f, 13f);
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		base.ClientSize = new System.Drawing.Size(580, 306);
		base.Controls.Add(this.btnDelete);
		base.Controls.Add(this.btnAdd);
		base.Controls.Add(this.gridData);
		base.Controls.Add(this.btnClose);
		base.Controls.Add(this.btnEdit);
		base.Name = "F_Utility_QRCodeGroupConfig";
		this.Text = "Cấu hình nhóm Scan QR Code";
		base.Load += new System.EventHandler(F_Utility_QRCodeGroupConfig_Load);
		((System.ComponentModel.ISupportInitialize)this.gridData).EndInit();
		base.ResumeLayout(false);
	}
}
