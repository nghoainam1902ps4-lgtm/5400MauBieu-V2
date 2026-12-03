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
using Models.Helpers;
using Models.Interfaces.Profile;
using Models.Models.Profile;
using Models.ResourceFiles.Messages;
using Sunny.UI;
using Dpi = Controls.Helpers.DpiHelper;

namespace GD.Hoso;

public class gd_Hoso_Danhsach_Copy : BaseForm
{
	public static List<ProfileClientAssetSearchModel> CheckData = new List<ProfileClientAssetSearchModel>();

	private IProfileService _profileService;

	private List<SearchConditionItemModel> _conditions;

	private Guid _categoryId;

	private Guid _templateId;

	private IContainer components;

	private Button_5491 btnSearch;

	private TextBox_MB txtSearch;

	private Grid5491 _grid;

	private Button_5491 btnOK;

	private Button_5491 btnCancel;

	private ComboBox_5491 cbbSearchConditions;

	public gd_Hoso_Danhsach_Copy(Guid categoryId, Guid templateId)
	{
		InitializeComponent();
		_profileService = MauBieuIoc.Kernel.Get<IProfileService>(new IParameter[0]);
		_categoryId = categoryId;
		_templateId = templateId;
		CheckData.Clear();
		_conditions = _profileService.GetSearchConditions(FormCore.User, _templateId);
		cbbSearchConditions.DisplayMember = "Title";
		cbbSearchConditions.ValueMember = "Id";
		cbbSearchConditions.DataSource = _conditions;
		if (_conditions.Count > 0)
		{
			cbbSearchConditions.SelectedIndex = 0;
		}
	}

	private void btnSearch_Click(object sender, EventArgs e)
	{
		List<SearchConditionItemModel> list = _conditions.Take(6).ToList();
		Guid searchCondition = (Guid)cbbSearchConditions.SelectedValue;
		List<ProfileClientAssetSearchModel> dataSource = _profileService.SearchAsset(FormCore.User, txtSearch.Text.Trim(), _categoryId, list.Select((SearchConditionItemModel q) => q.Id).ToList(), searchCondition);
		_grid.DataSource = dataSource;
		if (list.Count < 6)
		{
			for (int i = list.Count; i < 6; i++)
			{
				_grid.Columns[$"Column{i}"].Visible = false;
			}
		}
		for (int j = 0; j < list.Count(); j++)
		{
			_grid.Columns[$"Column{j}"].HeaderText = list[j].Title;
		}
		for (int k = 0; k < _grid.Columns.Count; k++)
		{
			_grid.Columns[k].ReadOnly = true;
		}
		_grid.Columns["Checked"].ReadOnly = false;
		_grid.Columns["Checked"].Width = Dpi.Scale(80);
	}

	private void btnCancel_Click(object sender, EventArgs e)
	{
		Close();
	}

	private void btnOK_Click(object sender, EventArgs e)
	{
		_grid.EndEdit();
		List<ProfileClientAssetSearchModel> collection = (_grid.DataSource as List<ProfileClientAssetSearchModel>).Where((ProfileClientAssetSearchModel q) => q.Checked).ToList();
		CheckData.Clear();
		CheckData.AddRange(collection);
		this.ShowSuccessTip(Res_Messages.UpdateSuccess);
		Close();
	}

	private void _grid_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Space && _grid.CurrentRow != null && _grid.CurrentRow.DataBoundItem is ProfileClientAssetSearchModel profileClientAssetSearchModel)
		{
			profileClientAssetSearchModel.Checked = !profileClientAssetSearchModel.Checked;
			_grid.EndEdit();
			_grid.Refresh();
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
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(GD.Hoso.gd_Hoso_Danhsach_Copy));
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle = new System.Windows.Forms.DataGridViewCellStyle();
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
		this.btnSearch = new Controls.Controls.Button_5491();
        this.txtSearch = new Controls.Controls.TextBox_MB();
		this._grid = new Controls.Controls.Grid5491();
		this.btnOK = new Controls.Controls.Button_5491();
		this.btnCancel = new Controls.Controls.Button_5491();
		this.cbbSearchConditions = new Controls.Controls.ComboBox_5491();
        ((System.ComponentModel.ISupportInitialize)this._grid).BeginInit();
		base.SuspendLayout();
		this.btnSearch.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		this.btnSearch.ButtonType = global::Controls.Controls.ButtonType.Search;
        this.btnSearch.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.btnSearch.Location = new System.Drawing.Point(740, 12);
		this.btnSearch.Name = "btnSearch";
		this.btnSearch.Size = new System.Drawing.Size(99, 28);
		this.btnSearch.TabIndex = 1;
		this.btnSearch.Text = "&Tìm kiếm";
		this.btnSearch.Click += new System.EventHandler(btnSearch_Click);
		this.txtSearch.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.txtSearch.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.txtSearch.Label = null;
		this.txtSearch.Location = new System.Drawing.Point(179, 14);
		this.txtSearch.Name = "txtSearch";
		this.txtSearch.Size = new System.Drawing.Size(555, 26);
		this.txtSearch.TabIndex = 0;
		this._grid.AllowUserToAddRows = false;
		this._grid.AllowUserToDeleteRows = false;
		this._grid.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this._grid.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.AllCells;
		this._grid.AutoSizeRowsMode = System.Windows.Forms.DataGridViewAutoSizeRowsMode.AllCells;
		this._grid.BackgroundColor = System.Drawing.Color.White;
		this._grid.ClipboardCopyMode = System.Windows.Forms.DataGridViewClipboardCopyMode.EnableWithoutHeaderText;
		dataGridViewCellStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle.BackColor = Color.FromArgb(235, 243, 255);
        dataGridViewCellStyle.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle.ForeColor = System.Drawing.SystemColors.WindowText;
		dataGridViewCellStyle.SelectionBackColor = System.Drawing.SystemColors.Highlight;
		dataGridViewCellStyle.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
		dataGridViewCellStyle.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
		this._grid.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle;
		this._grid.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.Window;
		dataGridViewCellStyle2.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.ControlText;
		dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
		dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
		dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
		this._grid.DefaultCellStyle = dataGridViewCellStyle2;
		this._grid.Location = new System.Drawing.Point(9, 70);
		this._grid.Margin = new System.Windows.Forms.Padding(0);
		this._grid.Name = "_grid";
		this._grid.RowHeadersVisible = false;
		this._grid.RowHeadersWidth = 20;
		dataGridViewCellStyle3.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._grid.BackColor = System.Drawing.Color.White;
        this._grid.RowsDefaultCellStyle = dataGridViewCellStyle3;
        this._grid.AlternatingRowsDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(235, 243, 255);
        this._grid.RowTemplate.Height = 25;
		this._grid.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.CellSelect;
		this._grid.Size = new System.Drawing.Size(830, 437);
		this._grid.TabIndex = 4;
		this._grid.VirtualMode = true;
		this._grid.KeyDown += new System.Windows.Forms.KeyEventHandler(_grid_KeyDown);
		this.btnOK.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
		this.btnOK.ButtonType = global::Controls.Controls.ButtonType.Done;
		this.btnOK.DialogResult = System.Windows.Forms.DialogResult.None;
		this.btnOK.Text = "Xác nhận";
		this.btnOK.Location = new System.Drawing.Point(612, 516);
		this.btnOK.Name = "btnOK";
		this.btnOK.Size = new System.Drawing.Size(111, 32);
		this.btnOK.TabIndex = 2;
		this.btnOK.Click += new System.EventHandler(btnOK_Click);
		this.btnCancel.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
		this.btnCancel.ButtonType = global::Controls.Controls.ButtonType.Close;
		this.btnCancel.DialogResult = System.Windows.Forms.DialogResult.None;
		this.btnCancel.Text = "Hủy bỏ";
		this.btnCancel.Location = new System.Drawing.Point(740, 516);
		this.btnCancel.Name = "btnCancel";
		this.btnCancel.Size = new System.Drawing.Size(99, 32);
		this.btnCancel.TabIndex = 3;
		this.btnCancel.Click += new System.EventHandler(btnCancel_Click);
		this.cbbSearchConditions.DisplayMember = "Title";
		//this.cbbSearchConditions.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.cbbSearchConditions.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		//this.cbbSearchConditions.FormattingEnabled = true;
		this.cbbSearchConditions.Location = new System.Drawing.Point(9, 14);
		this.cbbSearchConditions.Name = "cbbSearchConditions";
		this.cbbSearchConditions.Size = new System.Drawing.Size(164, 26);
		this.cbbSearchConditions.TabIndex = 6;
		this.cbbSearchConditions.ValueMember = "Id";
		base.AcceptButton = this.btnSearch;
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
		base.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
		base.ClientSize = new System.Drawing.Size(857, 557);
		base.Controls.Add(this.cbbSearchConditions);
		base.Controls.Add(this.btnCancel);
		base.Controls.Add(this.btnOK);
		base.Controls.Add(this.btnSearch);
		base.Controls.Add(this.txtSearch);
		base.Controls.Add(this._grid);
		base.Name = "f_Profile_Copy_Asset";
		this.Text = "Tìm kiếm";
		((System.ComponentModel.ISupportInitialize)this._grid).EndInit();
		base.ResumeLayout(false);
		base.PerformLayout();
	}
}
