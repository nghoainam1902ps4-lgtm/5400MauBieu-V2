using System;
using System.ComponentModel;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using Controls.Controls;
using Controls.Forms;
using Models.Helpers;
using Models.Models.Core;
using Models.Models.Profile;
using Models.ResourceFiles.Profile;

namespace GD.Hoso;

public class gd_Hoso_danhsach_total : BaseForm
{
	private IContainer components;

	private Grid5491 _grid;

	private Button_5491 _btClose;

	private LabelMB _lbAssetCount;

	private DataGridViewTextBoxColumn _col_Title;

	private DataGridViewTextBoxColumn _col_Value;

	public gd_Hoso_danhsach_total()
	{
		InitializeComponent();
	}

	public void Init(ProfileTemplateTableModel assetTable, ProfileClientAssetCategoryModel clientAssetCategory)
	{
		_lbAssetCount.Text = string.Format(ProfileRes.AssetCount, clientAssetCategory.ClientAssets.Count((ProfileClientAssetModel m) => m.IsSelected));
		foreach (ProfileTemplateAssetTotalModel item in assetTable.AssetTotals)
		{
			ValueModel<decimal> valueModel = new ValueModel<decimal>();
			if (clientAssetCategory != null && clientAssetCategory.ClientAssets != null)
			{
				foreach (ProfileClientAssetModel clientAsset in clientAssetCategory.ClientAssets)
				{
					if (!clientAsset.IsSelected)
					{
						continue;
					}
					ProfileClientAssetPropertyModel profileClientAssetPropertyModel = clientAsset.Properties.FirstOrDefault((ProfileClientAssetPropertyModel m) => m.ClientAssetAttributeId == item.ClientAssetAttributeId);
					if (profileClientAssetPropertyModel != null && !string.IsNullOrEmpty(profileClientAssetPropertyModel.Value))
					{
						decimal? num = NumberHelper.ParseDecimal(profileClientAssetPropertyModel.Value)?.Item1;
						if (num.HasValue)
						{
							valueModel.HasValue = true;
							valueModel.Value += num.Value;
						}
					}
				}
			}
			DataGridViewRow dataGridViewRow = _grid.AddRow();
			DataGridViewRow dataGridViewRow2 = _grid.AddRow();
			dataGridViewRow.Cells[_col_Title.Index].Value = item.TotalName;
			dataGridViewRow2.Cells[_col_Title.Index].Value = item.TotalNameString;
			if (valueModel.HasValue)
			{
				dataGridViewRow.Cells[_col_Value.Index].Value = ConvertHelper.GroupDecimal(valueModel.Value, isSmallestOrMaxDefault: false);
				string text = NumberHelper.ReadNumber(valueModel.Value, null);
				if (!string.IsNullOrEmpty(text))
				{
					dataGridViewRow2.Cells[_col_Value.Index].Value = text + " " + item.ExtendTotalName;
				}
			}
		}
	}

	private void f_profile_asset_total_Load(object sender, EventArgs e)
	{
	}

	private void _btClose_Click(object sender, EventArgs e)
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
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(GD.Hoso.gd_Hoso_danhsach_total));
		this._grid = new Controls.Controls.Grid5491();
		this._col_Title = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this._col_Value = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this._btClose = new Controls.Controls.Button_5491();
		this._lbAssetCount = new Controls.Controls.LabelMB();
		((System.ComponentModel.ISupportInitialize)this._grid).BeginInit();
		base.SuspendLayout();
		this._grid.AllowUserToAddRows = false;
		this._grid.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this._grid.AutoSizeRowsMode = System.Windows.Forms.DataGridViewAutoSizeRowsMode.AllCells;
		this._grid.BackgroundColor = System.Drawing.Color.White;
		dataGridViewCellStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle.BackColor = Color.FromArgb(235, 243, 255);
        dataGridViewCellStyle.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle.ForeColor = System.Drawing.SystemColors.WindowText;
		dataGridViewCellStyle.SelectionBackColor = System.Drawing.SystemColors.Highlight;
		dataGridViewCellStyle.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
		dataGridViewCellStyle.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
		this._grid.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle;
		this._grid.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		this._grid.Columns.AddRange(this._col_Title, this._col_Value);
		this._grid.Location = new System.Drawing.Point(11, 58);
		this._grid.Name = "_grid";
		this._grid.ReadOnly = true;
		dataGridViewCellStyle2.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle2.BackColor = System.Drawing.Color.White;
        this._grid.RowsDefaultCellStyle = dataGridViewCellStyle2;
        this._grid.AlternatingRowsDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(235, 243, 255);
        this._grid.RowTemplate.Height = 25;
		this._grid.Size = new System.Drawing.Size(779, 279);
		this._grid.TabIndex = 12;
		this._col_Title.HeaderText = "Tên dữ liệu";
		this._col_Title.Name = "_col_Title";
		this._col_Title.ReadOnly = true;
		this._col_Title.Width = 300;
		this._col_Value.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
		this._col_Value.HeaderText = "Dữ liệu";
		this._col_Value.Name = "_col_Value";
		this._col_Value.ReadOnly = true;
		this._btClose.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
		this._btClose.ButtonType = global::Controls.Controls.ButtonType.Close;
		this._btClose.DialogResult = System.Windows.Forms.DialogResult.Cancel;
		this._btClose.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._btClose.Location = new System.Drawing.Point(707, 344);
		this._btClose.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
		this._btClose.Name = "_btClose";
		this._btClose.Padding = new System.Windows.Forms.Padding(0, 0, 5, 0);
		this._btClose.Size = new System.Drawing.Size(83, 32);
		this._btClose.TabIndex = 11;
		this._btClose.Text = "Đón&g";
		this._btClose.Click += new System.EventHandler(_btClose_Click);
		this._lbAssetCount.AutoSize = true;
		this._lbAssetCount.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._lbAssetCount.Location = new System.Drawing.Point(8, 9);
		this._lbAssetCount.Name = "_lbAssetCount";
		this._lbAssetCount.Size = new System.Drawing.Size(169, 20);
		this._lbAssetCount.TabIndex = 13;
		this._lbAssetCount.Text = "Danh sách đang chọn:";
		base.AutoScaleDimensions = new System.Drawing.SizeF(6f, 13f);
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		base.CancelButton = this._btClose;
		base.ClientSize = new System.Drawing.Size(803, 390);
		base.Controls.Add(this._lbAssetCount);
		base.Controls.Add(this._grid);
		base.Controls.Add(this._btClose);
		base.Name = "f_profile_asset_total";
		this.Text = "Danh sách tổng cộng";
		base.Load += new System.EventHandler(f_profile_asset_total_Load);
		((System.ComponentModel.ISupportInitialize)this._grid).EndInit();
		base.ResumeLayout(false);
		base.PerformLayout();
	}
}
