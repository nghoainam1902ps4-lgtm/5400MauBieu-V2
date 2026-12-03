using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using Controls.Controls;
using Controls.Forms;
using Models.Enums;
using Models.Interfaces.Info;
using Models.Models.Core;
using Models.Models.Info;
using Models.Models.User;
using Models.ResourceFiles.Messages;
using Sunny.UI;

namespace GD.Template;

public class gd_Template_Info_ThongtinCN_Copy_Row : BaseForm
{
	private IInfoService _infoService;

	private bool onload;

	private IContainer components;

	private ComboBox_5491 cbbSiteFrom;

	private Grid5491 _grid;

	private LabelMB _label1;

	private LabelMB _label2;

	private Btn_Switch cbSelectAll;

	private Button_5491 btnAccept;

	private Button_5491 btnCancel;

	private TextBox_MB txtSiteTo;

	private DataGridViewCheckBoxColumn colSelect;

	private DataGridViewTextBoxColumn colIDX;

	private DataGridViewTextBoxColumn _col_Title;

	private DataGridViewTextBoxColumn _col_Value;

	private DataGridViewTextBoxColumn _col_Position;

	public InfoSiteModel siteModel { get; set; }

	public EventHandler SuccessCallBack { get; set; }

	public gd_Template_Info_ThongtinCN_Copy_Row(IInfoService infoService)
	{
		InitializeComponent();
		_infoService = infoService;
	}

	public void Init()
	{
		if (siteModel == null)
		{
			//ShowError();
            this.ShowErrorDialog(Res_Warning.ErrorTitle, "Không tìm thấy chi nhánh", UIStyle.Red, true, 3000);
            Close();
		}
		txtSiteTo.Text = siteModel.Title;
	}

	private void LoadData()
	{
		int siteId = (int)cbbSiteFrom.SelectedValue;
		_grid.ClearRows();
		foreach (InfoBranchModel item in _infoService.GetBranchInfo(FormCore.User, siteId))
		{
			DataGridViewRow dataGridViewRow = _grid.AddRow(item);
			dataGridViewRow.Cells[colIDX.Index].Value = item.Id;
			dataGridViewRow.Cells[_col_Title.Index].Value = item.Key;
			dataGridViewRow.Cells[_col_Value.Index].Value = item.DefaultValue;
			dataGridViewRow.Cells[_col_Position.Index].Value = item.Position;
		}
	}

	private void f_info_ref_branch_copy_Load(object sender, EventArgs e)
	{
		onload = true;
		cbbSiteFrom.ValueMember = "Id";
		cbbSiteFrom.DisplayMember = "Title";
		cbbSiteFrom.DataSource = _infoService.GetSites(FormCore.User);
		cbbSiteFrom.SelectedValue = FormCore.User.SiteId;
		onload = false;
		LoadData();
	}

	private void cbbSiteFrom_SelectedIndexChanged(object sender, EventArgs e)
	{
		if (!onload)
		{
			LoadData();
		}
	}

	private void cbSelectAll_CheckedChanged(object sender, EventArgs e)
	{
		for (int i = 0; i < _grid.RowCount; i++)
		{
			_grid.Rows[i].Cells[colSelect.Index].Value = cbSelectAll.Checked;
		}
	}

	private void btnAccept_Click(object sender, EventArgs e)
	{
		int? num = (int)cbbSiteFrom.SelectedValue;
		if (!num.HasValue || cbbSiteFrom.SelectedIndex < 0)
		{
			return;
		}
		if (siteModel == null)
		{
			//ShowError();
            this.ShowWarningDialog(Res_Warning.ConfirmTitle, "Không tìm thấy chi nhánh", UIStyle.Orange, true, 3000);
            Close();
		}
		List<Guid> list = new List<Guid>();
		for (int i = 0; i < _grid.RowCount; i++)
		{
			if ((bool?)_grid.Rows[i].Cells[colSelect.Index].Value == true)
			{
				Guid item = (Guid)_grid.Rows[i].Cells[colIDX.Index].Value;
				list.Add(item);
			}
		}
		ResponseModel responseModel = _infoService.CopyRefBranch(FormCore.User, list, num.Value, siteModel.Id);
		//ShowMessage();
        this.ShowWarningDialog(Res_Warning.ConfirmTitle, responseModel.Message, UIStyle.Orange, true, 3000);
        if (responseModel.Status == Status.Success)
		{
			SuccessCallBack?.Invoke(this, null);
			this.ShowSuccessTip(Res_Messages.UpdateSuccess);
			Close();
		}
	}

	private void btnCancel_Click(object sender, EventArgs e)
	{
		Close();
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
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle = new System.Windows.Forms.DataGridViewCellStyle();
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(GD.Template.gd_Template_Info_ThongtinCN_Copy_Row));
		this.cbbSiteFrom = new Controls.Controls.ComboBox_5491();
		this._grid = new Controls.Controls.Grid5491();
		this.colSelect = new System.Windows.Forms.DataGridViewCheckBoxColumn();
		this.colIDX = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this._col_Title = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this._col_Value = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this._col_Position = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this._label1 = new Controls.Controls.LabelMB();
		this._label2 = new Controls.Controls.LabelMB();
		this.cbSelectAll = new Controls.Controls.Btn_Switch();
		this.btnAccept = new Controls.Controls.Button_5491();
		this.btnCancel = new Controls.Controls.Button_5491();
		this.txtSiteTo = new Controls.Controls.TextBox_MB();
		((System.ComponentModel.ISupportInitialize)this._grid).BeginInit();
		base.SuspendLayout();
		this.cbbSiteFrom.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		this.cbbSiteFrom.DisplayMember = "Title";
		//this.cbbSiteFrom.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.cbbSiteFrom.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		//this.cbbSiteFrom.FormattingEnabled = true;
		this.cbbSiteFrom.IsUserChange = false;
		this.cbbSiteFrom.Location = new System.Drawing.Point(112, 36);
		this.cbbSiteFrom.Name = "cbbSiteFrom";
		this.cbbSiteFrom.Optional = null;
		this.cbbSiteFrom.Size = new System.Drawing.Size(302, 28);
		this.cbbSiteFrom.TabIndex = 7;
		this.cbbSiteFrom.ValueMember = "Id";
		this.cbbSiteFrom.SelectedIndexChanged += new System.EventHandler(cbbSiteFrom_SelectedIndexChanged);
		this._grid.AllowUserToAddRows = false;
		this._grid.AllowUserToDeleteRows = false;
		this._grid.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this._grid.AutoSizeRowsMode = System.Windows.Forms.DataGridViewAutoSizeRowsMode.AllCells;
		this._grid.BackgroundColor = System.Drawing.Color.White;
		dataGridViewCellStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle.BackColor = Color.FromArgb(235, 243, 255);
        dataGridViewCellStyle.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle.ForeColor = System.Drawing.SystemColors.WindowText;
		dataGridViewCellStyle.SelectionBackColor = System.Drawing.SystemColors.Highlight;
		dataGridViewCellStyle.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
		dataGridViewCellStyle.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
		this._grid.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle;
		this._grid.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		this._grid.Columns.AddRange(this.colSelect, this.colIDX, this._col_Title, this._col_Value, this._col_Position);
		dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.Window;
		dataGridViewCellStyle2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.ControlText;
		dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
		dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
		dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
		this._grid.DefaultCellStyle = dataGridViewCellStyle2;
		this._grid.Location = new System.Drawing.Point(12, 73);
		this._grid.Name = "_grid";
		dataGridViewCellStyle3.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle3.BackColor = System.Drawing.Color.White;
        this._grid.RowsDefaultCellStyle = dataGridViewCellStyle3;
        this._grid.AlternatingRowsDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(235, 243, 255);
        this._grid.RowTemplate.Height = 25;
		this._grid.Size = new System.Drawing.Size(840, 405);
		this._grid.TabIndex = 6;
		this.colSelect.HeaderText = "Chọn";
		this.colSelect.Name = "colSelect";
		this.colSelect.Width = 50;
		this.colIDX.HeaderText = "IDX";
		this.colIDX.Name = "colIDX";
		this.colIDX.Visible = false;
		this._col_Title.HeaderText = "Tên dữ liệu";
		this._col_Title.Name = "_col_Title";
		this._col_Title.ReadOnly = true;
		this._col_Title.Width = 250;
		this._col_Value.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
		this._col_Value.HeaderText = "Giá trị mặc định";
		this._col_Value.MinimumWidth = 300;
		this._col_Value.Name = "_col_Value";
		this._col_Value.ReadOnly = true;
		this._col_Position.HeaderText = "Vị trí";
		this._col_Position.Name = "_col_Position";
		this._col_Position.ReadOnly = true;
		this._col_Position.Width = 90;
		this._label1.AutoSize = true;
		this._label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._label1.Location = new System.Drawing.Point(9, 39);
		this._label1.Name = "_label1";
		this._label1.Size = new System.Drawing.Size(67, 20);
		this._label1.TabIndex = 8;
		this._label1.Text = "Sao chép từ:";
		this._label2.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		this._label2.AutoSize = true;
		this._label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._label2.Location = new System.Drawing.Point(418, 39);
		this._label2.Name = "_label2";
		this._label2.Size = new System.Drawing.Size(80, 20);
		this._label2.TabIndex = 9;
		this._label2.Text = "Sao chép đến:";
		this.cbSelectAll.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
		this.cbSelectAll.Checked = false;
		this.cbSelectAll.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.cbSelectAll.Label = "Chọn hết";
		this.cbSelectAll.Location = new System.Drawing.Point(13, 488);
		this.cbSelectAll.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
		this.cbSelectAll.Name = "cbSelectAll";
		this.cbSelectAll.Size = new System.Drawing.Size(146, 30);
		this.cbSelectAll.TabIndex = 11;
		this.cbSelectAll.CheckedChanged += new System.EventHandler(cbSelectAll_CheckedChanged);
		this.btnAccept.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
		this.btnAccept.ButtonType = global::Controls.Controls.ButtonType.Copy;
		this.btnAccept.Font = new System.Drawing.Font("Microsoft Sans Serif", 11f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.btnAccept.Location = new System.Drawing.Point(611, 489);
		this.btnAccept.Name = "btnAccept";
		this.btnAccept.Padding = new System.Windows.Forms.Padding(0, 0, 5, 0);
		this.btnAccept.Size = new System.Drawing.Size(130, 36);
		this.btnAccept.TabIndex = 12;
		this.btnAccept.Text = "Chấp nhận";
		this.btnAccept.Click += new System.EventHandler(btnAccept_Click);
		this.btnCancel.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
		this.btnCancel.ButtonType = global::Controls.Controls.ButtonType.Close;
		this.btnCancel.Font = new System.Drawing.Font("Microsoft Sans Serif", 11f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		//this.btnCancel.ForeColor = System.Drawing.Color.Red;
		this.btnCancel.Location = new System.Drawing.Point(747, 489);
		this.btnCancel.Name = "btnCancel";
		this.btnCancel.Size = new System.Drawing.Size(105, 36);
		this.btnCancel.TabIndex = 13;
		this.btnCancel.Text = "Hủy bỏ";
		this.btnCancel.Click += new System.EventHandler(btnCancel_Click);
		this.txtSiteTo.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		this.txtSiteTo.Enabled = false;
		this.txtSiteTo.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.txtSiteTo.Label = null;
		this.txtSiteTo.Location = new System.Drawing.Point(534, 37);
		this.txtSiteTo.Name = "txtSiteTo";
		this.txtSiteTo.Size = new System.Drawing.Size(318, 26);
		this.txtSiteTo.TabIndex = 14;
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
		base.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
		base.ClientSize = new System.Drawing.Size(864, 530);
		base.Controls.Add(this.txtSiteTo);
		base.Controls.Add(this.btnCancel);
		base.Controls.Add(this.btnAccept);
		base.Controls.Add(this.cbSelectAll);
		base.Controls.Add(this._label2);
		base.Controls.Add(this._label1);
		base.Controls.Add(this.cbbSiteFrom);
		base.Controls.Add(this._grid);
		base.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
		base.Name = "f_info_ref_branch_copy";
		this.Text = "Sao chép thông tin chi nhánh";
		base.Load += new System.EventHandler(f_info_ref_branch_copy_Load);
		((System.ComponentModel.ISupportInitialize)this._grid).EndInit();
		base.ResumeLayout(false);
		base.PerformLayout();
	}
}
