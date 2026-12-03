using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using Controls.Controls;
using Controls.Forms;
using Models.Enums;
using Models.Interfaces.Core;
using Models.Interfaces.Info;
using Models.Models.Core;
using Models.Models.Info;
using Models.Models.User;
using Sunny.UI;
using Models.ResourceFiles.Messages;

namespace GD.Template;

public class GD_Template_Info_ThongtinCN_Select : BaseForm, IFormOwner
{
	private IInfoBranchBusiness _business;

	private bool onload;

	private IContainer components;

	private Grid5491 _grid;

	private Button_5491 btnSelect;

	private DataGridViewTextBoxColumn _col_Title;

	private DataGridViewTextBoxColumn _col_Value;

	private DataGridViewTextBoxColumn _col_Position;

	private ComboBox_5491 cbbSite;

	private LabelMB _label1;

	public Action<int> SelectedFunc { get; set; }

	public GD_Template_Info_ThongtinCN_Select(IInfoBranchBusiness business)
	{
		InitializeComponent();
		_business = business;
	}

	private void F_Info_Branch_Load(object sender, EventArgs e)
	{
		onload = true;
		_business.Init(this);
		List<InfoSiteModel> sites = _business.GetSites(FormCore.User);
		cbbSite.DataSource = sites;
		cbbSite.SelectedValue = FormCore.User.BranchSiteId;
		//LoadData();
		onload = false;
	}

	private void LoadData()
	{
		_grid.ClearRows();
		int siteId = (int)cbbSite.SelectedValue;
		_business.LoadData(FormCore.User, siteId, delegate(ResponseModel<List<InfoBranchModel>> response)
		{
			foreach (InfoBranchModel datum in response.Data)
			{
				DataGridViewRow dataGridViewRow = _grid.AddFormulaRow(datum.Key, new FormulaAttributeRow
				{
					Formula = datum.DefaultValue,
					DataType = DataType.Default,
					AutoFormula = string.Empty,
					RowType = GridRowType.Client
				});
				dataGridViewRow.Tag = datum;
				dataGridViewRow.Cells[_col_Title.Index].Value = datum.Key;
				_grid.ShowEditorCellNew(dataGridViewRow.Index, datum.Value, datum.DefaultValue, string.Empty, DataType.Default, GridRowType.Client);
				dataGridViewRow.Cells[_col_Position.Index].Value = datum.Position;
			}
			_grid.ExcuteMethods(null);
		});
	}

	private void cbbSite_SelectedIndexChanged(object sender, EventArgs e)
	{
		if (!onload)
		{
			LoadData();
		}
	}

	private void btnSelect_Click(object sender, EventArgs e)
	{
		int obj = (int)cbbSite.SelectedValue;
		SelectedFunc?.Invoke(obj);
		this.ShowSuccessTip(Res_Messages.UpdateSuccess);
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
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(GD.Template.GD_Template_Info_ThongtinCN_Select));
		this._grid = new Controls.Controls.Grid5491();
		this._col_Title = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this._col_Value = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this._col_Position = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this.btnSelect = new Controls.Controls.Button_5491();
		this.cbbSite = new Controls.Controls.ComboBox_5491();
		this._label1 = new Controls.Controls.LabelMB();
		((System.ComponentModel.ISupportInitialize)this._grid).BeginInit();
		base.SuspendLayout();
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
		this._grid.Columns.AddRange(this._col_Title, this._col_Value, this._col_Position);
		dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.Window;
		dataGridViewCellStyle2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.ControlText;
		dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
		dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
		dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
		this._grid.DefaultCellStyle = dataGridViewCellStyle2;
		this._grid.Location = new System.Drawing.Point(12, 70);
		this._grid.Name = "_grid";
		this._grid.ReadOnly = true;
		dataGridViewCellStyle3.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
		dataGridViewCellStyle3.BackColor = System.Drawing.Color.White;
        this._grid.RowsDefaultCellStyle = dataGridViewCellStyle3;
        this._grid.AlternatingRowsDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(235, 243, 255);
        this._grid.RowTemplate.DefaultCellStyle.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._grid.RowTemplate.Height = 25;
		this._grid.Size = new System.Drawing.Size(760, 339);
		this._grid.TabIndex = 4;
		dataGridViewCellStyle4.BackColor = System.Drawing.Color.FromArgb(224, 224, 224);
		this._col_Title.DefaultCellStyle = dataGridViewCellStyle4;
		this._col_Title.HeaderText = "Tên dữ liệu";
		this._col_Title.Name = "_col_Title";
		this._col_Title.ReadOnly = true;
		this._col_Title.Width = 186;
		this._col_Value.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
		this._col_Value.HeaderText = "Giá trị";
		this._col_Value.MinimumWidth = 300;
		this._col_Value.Name = "_col_Value";
		this._col_Value.ReadOnly = true;
		this._col_Position.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
		this._col_Position.HeaderText = "Vị trí";
		this._col_Position.Name = "_col_Position";
		this._col_Position.ReadOnly = true;
		this._col_Position.Resizable = System.Windows.Forms.DataGridViewTriState.False;
		this._col_Position.Width = 70;
		this.btnSelect.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
		this.btnSelect.ButtonType = global::Controls.Controls.ButtonType.Done;
		this.btnSelect.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.btnSelect.Location = new System.Drawing.Point(685, 417);
		this.btnSelect.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
		this.btnSelect.Name = "btnSelect";
		this.btnSelect.Padding = new System.Windows.Forms.Padding(0, 0, 5, 0);
		this.btnSelect.Size = new System.Drawing.Size(86, 32);
		this.btnSelect.TabIndex = 10;
		this.btnSelect.Text = "Chọn";
		this.btnSelect.Click += new System.EventHandler(btnSelect_Click);
		this.cbbSite.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		this.cbbSite.DisplayMember = "Title";
		//this.cbbSite.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.cbbSite.Font = new System.Drawing.Font("Microsoft Sans Serif", 10f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		//this.cbbSite.FormattingEnabled = true;
		this.cbbSite.IsUserChange = false;
		this.cbbSite.Location = new System.Drawing.Point(377, 37);
		this.cbbSite.Name = "cbbSite";
		this.cbbSite.Optional = null;
		this.cbbSite.Size = new System.Drawing.Size(395, 24);
		this.cbbSite.TabIndex = 11;
		this.cbbSite.ValueMember = "Id";
		this.cbbSite.SelectedIndexChanged += new System.EventHandler(cbbSite_SelectedIndexChanged);
		this._label1.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		this._label1.AutoSize = true;
		this._label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._label1.Location = new System.Drawing.Point(215, 40);
		this._label1.Name = "_label1";
		this._label1.Size = new System.Drawing.Size(156, 18);
		this._label1.TabIndex = 12;
		this._label1.Text = "Chọn chi nhánh, PGD:";
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
		base.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
		base.ClientSize = new System.Drawing.Size(784, 459);
		base.Controls.Add(this._label1);
		base.Controls.Add(this.cbbSite);
		base.Controls.Add(this.btnSelect);
		base.Controls.Add(this._grid);
		base.Name = "F_Info_Branch_Select";
		this.Text = "Chọn thông tin Chi nhánh/PGD";
		base.Load += new System.EventHandler(F_Info_Branch_Load);
		((System.ComponentModel.ISupportInitialize)this._grid).EndInit();
		base.ResumeLayout(false);
		base.PerformLayout();
	}
}
