using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using Controls.Controls;
using Controls.Forms;
using Models.Extensions;
using Models.Interfaces.Utility;
using Models.Models.Core;
using Models.Models.Utility;
using Models.ResourceFiles.Messages;
using Sunny.UI;

namespace GD.Tienich;

public class GD_Tienich_ClipboardConfig : BaseForm
{
	private IUtilityService _utilityService;

	private IContainer components;

	private Button_5491 btnClose;

	private Button_5491 btnSave;

	private Grid5491 gridData;

	private ComboBox_5491 cbbClipboardGroup;

	private Button_5491 btnReload;

	private DataGridViewTextBoxColumn colClipboardData;

	private DataGridViewTextBoxColumn colSettingData;

	public bool ReloadClipboard { get; set; }

	public GD_Tienich_ClipboardConfig(IUtilityService utilityService)
	{
		InitializeComponent();
		_utilityService = utilityService;
	}

	private void F_Utility_Clipboard_Load(object sender, EventArgs e)
	{
		ResponseModel<List<ClipboardGroupConfigModel>> clipboardGroups = _utilityService.GetClipboardGroups(FormCore.User);
		if (clipboardGroups.IsSuccess)
		{
			cbbClipboardGroup.DataSource = clipboardGroups.Data;
			return;
		}
		this.ShowErrorDialog(Res_Warning.ErrorTitle, clipboardGroups.Message, UIStyle.Red, true, 3000);
		Close();
	}

	private void cbbClipboardGroup_SelectedIndexChanged(object sender, EventArgs e)
	{
		int? num = cbbClipboardGroup.SelectedValue as int?;
		if (num.HasValue)
		{
			ResponseModel<List<ClipboardConfigModel>> clipboards = _utilityService.GetClipboards(FormCore.User, num.Value);
			if (clipboards.IsSuccess)
			{
				ReloadData(clipboards.Data);
			}
			else
			{
				this.ShowErrorDialog(Res_Warning.ErrorTitle, clipboards.Message, UIStyle.Red, true, 3000);

			}
		}
	}

	private void ReloadData(List<ClipboardConfigModel> data)
	{
		gridData.Rows.Clear();
		foreach (ClipboardConfigModel datum in data)
		{
			int index = gridData.Rows.Add();
			gridData.Rows[index].Cells[0].Value = datum.OutSiteCode;
			gridData.Rows[index].Cells[1].Value = datum.InsiteCode;
			gridData.Rows[index].Tag = datum;
		}
		//this.ShowSuccessTip(Res_Messages.UpdateSuccess);
	}

	private void btnClose_Click(object sender, EventArgs e)
	{
		Close();
	}

	private void btnSave_Click(object sender, EventArgs e)
	{
		gridData.EndEdit();
		if (!(cbbClipboardGroup.SelectedItem is ClipboardGroupConfigModel clipboardGroupConfigModel))
		{
			return;
		}
		List<ClipboardConfigModel> list = new List<ClipboardConfigModel>();
		for (int i = 0; i < gridData.RowCount; i++)
		{
			if (!gridData.Rows[i].IsNewRow)
			{
				ClipboardConfigModel clipboardConfigModel = gridData.Rows[i].Tag as ClipboardConfigModel;
				if (clipboardConfigModel == null)
				{
					clipboardConfigModel = new ClipboardConfigModel
					{
						GroupId = clipboardGroupConfigModel.Id,
						GroupCode = clipboardGroupConfigModel.GroupCode
					};
				}
				clipboardConfigModel.OutSiteCode = gridData.Rows[i].Cells[0].Value?.ToString();
				clipboardConfigModel.InsiteCode = gridData.Rows[i].Cells[1].Value?.ToString();
                //if (clipboardConfigModel.OutSiteCode.IsNullOrWhiteSpace() || clipboardConfigModel.InsiteCode.IsNullOrWhiteSpace())
                if (Models.Extensions.StringExtension.IsNullOrWhiteSpace(clipboardConfigModel.OutSiteCode) || Models.Extensions.StringExtension.IsNullOrWhiteSpace(clipboardConfigModel.InsiteCode))
                {
                    this.ShowErrorDialog(Res_Warning.ErrorTitle, "Dữ liệu Clipboard và Cấu hình phải có giá trị!", UIStyle.Red, true, 3000);
                    return;
				}
				list.Add(clipboardConfigModel);
			}
		}
		if (list.Select((ClipboardConfigModel q) => q.InsiteCode.Trim().ToLower()).Distinct().Count() < list.Count)
		{
            this.ShowErrorDialog(Res_Warning.ErrorTitle, "Mỗi dòng Dữ liệu Cấu hình phải là duy nhất!", UIStyle.Red, true, 3000);
            return;
		}
		ResponseModel<List<ClipboardConfigModel>> responseModel = _utilityService.SaveClipboards(FormCore.User, clipboardGroupConfigModel.Id, list);
		if (responseModel.IsSuccess)
		{
			ReloadData(responseModel.Data);
			ReloadClipboard = true;
			this.ShowSuccessTip(Res_Messages.UpdateSuccess);
		}
		else
		{
            this.ShowErrorDialog(Res_Warning.ErrorTitle, responseModel.Message, UIStyle.Red, true, 3000);
        }
	}

	private void btnReload_Click(object sender, EventArgs e)
	{
		cbbClipboardGroup_SelectedIndexChanged(null, null);
		this.ShowSuccessTip(Res_Messages.UpdateSuccess);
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
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(GD.Tienich.GD_Tienich_ClipboardConfig));
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle = new System.Windows.Forms.DataGridViewCellStyle();
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
		this.btnClose = new Controls.Controls.Button_5491();
		this.btnSave = new Controls.Controls.Button_5491();
		this.gridData = new Controls.Controls.Grid5491();
		this.cbbClipboardGroup = new Controls.Controls.ComboBox_5491();
		this.btnReload = new Controls.Controls.Button_5491();
		this.colClipboardData = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this.colSettingData = new System.Windows.Forms.DataGridViewTextBoxColumn();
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
		this.gridData.Columns.AddRange(this.colClipboardData, this.colSettingData);
		this.gridData.Location = new System.Drawing.Point(12, 66);
		this.gridData.Name = "gridData";
		dataGridViewCellStyle2.Font = new System.Drawing.Font("Microsoft Sans Serif", 10f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle2.BackColor = System.Drawing.Color.White;
        this.gridData.RowsDefaultCellStyle = dataGridViewCellStyle2;
        this.gridData.AlternatingRowsDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(235, 243, 255);
        this.gridData.RowTemplate.Height = 25;
		this.gridData.Size = new System.Drawing.Size(609, 242);
		this.gridData.TabIndex = 20;
		this.cbbClipboardGroup.DisplayMember = "GroupName";
		//this.cbbClipboardGroup.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.cbbClipboardGroup.Font = new System.Drawing.Font("Microsoft Sans Serif", 10f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		//this.cbbClipboardGroup.FormattingEnabled = true;
		this.cbbClipboardGroup.IsUserChange = false;
		this.cbbClipboardGroup.Location = new System.Drawing.Point(12, 37);
		this.cbbClipboardGroup.Name = "cbbClipboardGroup";
		this.cbbClipboardGroup.Optional = null;
		this.cbbClipboardGroup.Size = new System.Drawing.Size(330, 24);
		this.cbbClipboardGroup.TabIndex = 21;
		this.cbbClipboardGroup.ValueMember = "Id";
		this.cbbClipboardGroup.SelectedIndexChanged += new System.EventHandler(cbbClipboardGroup_SelectedIndexChanged);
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
		this.colClipboardData.HeaderText = "Dữ liệu Clipboard";
		this.colClipboardData.Name = "colClipboardData";
		this.colSettingData.HeaderText = "Dữ liệu cấu hình";
		this.colSettingData.Name = "colSettingData";
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
		base.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
		base.ClientSize = new System.Drawing.Size(634, 361);
		base.Controls.Add(this.btnReload);
		base.Controls.Add(this.cbbClipboardGroup);
		base.Controls.Add(this.gridData);
		base.Controls.Add(this.btnClose);
		base.Controls.Add(this.btnSave);
		base.Name = "F_Utility_ClipboardConfig";
		this.Text = "Cấu hình Clipboard";
		base.Load += new System.EventHandler(F_Utility_Clipboard_Load);
		((System.ComponentModel.ISupportInitialize)this.gridData).EndInit();
		base.ResumeLayout(false);
	}
}
