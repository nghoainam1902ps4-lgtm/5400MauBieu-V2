using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using Controls.Controls;
using Controls.Forms;
using Models.Interfaces.Client;
using Models.Models.Client;
using Models.ResourceFiles.Client;
using Models.ResourceFiles.Messages;
using Sunny.UI;

namespace GD.KhachHang;

public class GD_KhachHang_CauHinh_Import : BaseForm
{
	private IClientImportBusiness _business;

	private AutoCompleteStringCollection _attributes;

	private IContainer components;

	private Button_5491 _btClose;

	private Button_5491 _btSave;

	private Button_5491 _btDelete;

	private Grid5491 _grid;

	private DataGridViewTextBoxColumn _colAttributeImport;

	private DataGridViewTextBoxColumn _colAttributeTitle;

	public Action Callback { get; set; }

	public GD_KhachHang_CauHinh_Import(IClientImportBusiness business)
	{
		InitializeComponent();
		_business = business;
		_attributes = new AutoCompleteStringCollection();
	}

	private void F_Client_Import_Config_Load(object sender, EventArgs e)
	{
		_business.Init(this);
		_business.LoadClientTitles(FormCore.User, delegate(string[] titles)
		{
			_attributes.AddRange(titles);
		});
		LoadData();
	}

	private void _grid_EditingControlShowing(object sender, DataGridViewEditingControlShowingEventArgs e)
	{
		if (_grid.CurrentCell.ColumnIndex == _colAttributeTitle.Index && e.Control is TextBox textBox)
		{
			textBox.AutoCompleteCustomSource = _attributes;
			textBox.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
			textBox.AutoCompleteSource = AutoCompleteSource.CustomSource;
		}
	}

	private void _btSave_Click(object sender, EventArgs e)
	{
		_grid.EndEdit();
		List<ClientImportAttributeModel> list = new List<ClientImportAttributeModel>();
		bool flag = true;
		for (int i = 0; i < _grid.Rows.Count; i++)
		{
			string text = _grid.Rows[i].Cells[_colAttributeImport.Index].Value as string;
			string text2 = _grid.Rows[i].Cells[_colAttributeTitle.Index].Value as string;
			if (!string.IsNullOrEmpty(text) && !string.IsNullOrEmpty(text2))
			{
				if (!_attributes.Contains(text2))
				{
					flag = false;
					break;
				}
				list.Add(new ClientImportAttributeModel
				{
					Position = i,
					ColumnName = text,
					AttributeTitle = text2
				});
			}
		}
		if (flag)
		{
			_business.SaveImportAttribute(FormCore.User, list, delegate
			{
				LoadData();
                this.ShowSuccessTip("Lưu thành công");
                Close();
			});
		}
		else
		{
			//MessageBox.Show(ClientRes.MessClient_NotFoundAttributeImport);
			this.ShowErrorDialog("Lỗi", ClientRes.MessClient_NotFoundAttributeImport, UIStyle.Red, true, 3000);

        }
	}

	private void _btDelete_Click(object sender, EventArgs e)
	{
		List<ClientImportAttributeModel> selectedRows = _grid.GetSelectedRows<ClientImportAttributeModel>();
		if (selectedRows != null && selectedRows.Count > 0)
		{
            //if (MessageBox.Show(Res_Warning.DeleteMessage, Res_Warning.DeleteTitle, MessageBoxButtons.YesNo) == DialogResult.Yes)
            if (this.ShowAskDialog("Chú ý", Res_Warning.DeleteMessage, UIStyle.Orange, false))
            {
				_business.DeleteAttributeImport(selectedRows.Select((ClientImportAttributeModel m) => m.Id), delegate
				{
					LoadData();
				});
			}
		}
		else
		{
			//ShowMessage(ClientRes.ImportClient_Nolumn);
			this.ShowErrorDialog("Đã xảy ra lỗi", ClientRes.ImportClient_Nolumn, UIStyle.Red, true, 3000);


        }
	}

	private void _btClose_Click(object sender, EventArgs e)
	{
		Close();
	}

	private void F_Client_Import_Config_FormClosed(object sender, FormClosedEventArgs e)
	{
		Callback?.Invoke();
	}

	private void LoadData()
	{
		_grid.ClearRows();
		_business.GetImportAttributes(delegate(List<ClientImportAttributeModel> list)
		{
			foreach (ClientImportAttributeModel item in list)
			{
				DataGridViewRow dataGridViewRow = _grid.AddRow(item);
				dataGridViewRow.Cells[_colAttributeImport.Index].Value = item.ColumnName;
				dataGridViewRow.Cells[_colAttributeTitle.Index].Value = item.AttributeTitle;
			}
		});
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
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(GD.KhachHang.GD_KhachHang_CauHinh_Import));
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle = new System.Windows.Forms.DataGridViewCellStyle();
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
		this._btClose = new Controls.Controls.Button_5491();
		this._btSave = new Controls.Controls.Button_5491();
		this._btDelete = new Controls.Controls.Button_5491();
		this._grid = new Controls.Controls.Grid5491();
		this._colAttributeImport = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this._colAttributeTitle = new System.Windows.Forms.DataGridViewTextBoxColumn();
		((System.ComponentModel.ISupportInitialize)this._grid).BeginInit();
		base.SuspendLayout();
		this._btClose.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
		this._btClose.ButtonType = global::Controls.Controls.ButtonType.Close;
		this._btClose.Font = new System.Drawing.Font("Microsoft Sans Serif", 11f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);

		this._btClose.Location = new System.Drawing.Point(740, 370);
		this._btClose.Name = "_btClose";
		this._btClose.Padding = new System.Windows.Forms.Padding(0, 0, 5, 0);
		this._btClose.Size = new System.Drawing.Size(84, 32);
		this._btClose.TabIndex = 1;
		this._btClose.Text = "Đóng";

		//this._btClose.UseVisualStyleBackColor = true;
		this._btClose.Click += new System.EventHandler(_btClose_Click);
		this._btSave.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
		this._btSave.ButtonType = global::Controls.Controls.ButtonType.Done;
		this._btSave.Font = new System.Drawing.Font("Microsoft Sans Serif", 11f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);

		this._btSave.Location = new System.Drawing.Point(660, 370);
		this._btSave.Name = "_btSave";
		this._btSave.Padding = new System.Windows.Forms.Padding(0, 0, 5, 0);
		this._btSave.Size = new System.Drawing.Size(74, 32);
		this._btSave.TabIndex = 1;
		this._btSave.Text = "Lưu";

		//this._btSave.UseVisualStyleBackColor = true;
		this._btSave.Click += new System.EventHandler(_btSave_Click);

		this._btDelete.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
		this._btDelete.ButtonType = global::Controls.Controls.ButtonType.Delete;
		this._btDelete.Font = new System.Drawing.Font("Microsoft Sans Serif", 11f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._btDelete.Location = new System.Drawing.Point(11, 370);
		this._btDelete.Name = "_btDelete";
		this._btDelete.Padding = new System.Windows.Forms.Padding(0, 0, 5, 0);
		this._btDelete.Size = new System.Drawing.Size(78, 32);
		this._btDelete.TabIndex = 1;
		this._btDelete.Text = "Xóa";

		//this._btDelete.UseVisualStyleBackColor = true;
		this._btDelete.Click += new System.EventHandler(_btDelete_Click);
		this._grid.AllowUserToOrderColumns = true;
		this._grid.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this._grid.AutoSizeRowsMode = System.Windows.Forms.DataGridViewAutoSizeRowsMode.AllCells;
		this._grid.BackgroundColor = System.Drawing.Color.White;
		dataGridViewCellStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle.BackColor = Color.FromArgb(235, 243, 255);
        dataGridViewCellStyle.Font = new System.Drawing.Font("Microsoft Sans Serif", 10f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle.ForeColor = System.Drawing.SystemColors.WindowText;
		dataGridViewCellStyle.SelectionBackColor = System.Drawing.SystemColors.Highlight;
		dataGridViewCellStyle.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
		dataGridViewCellStyle.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
		this._grid.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle;
		this._grid.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		this._grid.Columns.AddRange(this._colAttributeImport, this._colAttributeTitle);
		this._grid.Location = new System.Drawing.Point(12, 12);
		this._grid.Name = "_grid";
		this._grid.RowHeadersVisible = false;
		dataGridViewCellStyle2.Font = new System.Drawing.Font("Microsoft Sans Serif", 10f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle2.BackColor = System.Drawing.Color.White;
        this._grid.RowsDefaultCellStyle = dataGridViewCellStyle2;
		this._grid.AlternatingRowsDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(235, 243, 255);
        this._grid.RowTemplate.Height = 25;
		this._grid.Size = new System.Drawing.Size(811, 328);
		this._grid.TabIndex = 2;
		this._grid.EditingControlShowing += new System.Windows.Forms.DataGridViewEditingControlShowingEventHandler(_grid_EditingControlShowing);
		this._colAttributeImport.HeaderText = "Tên dữ liệu file import";
		this._colAttributeImport.Name = "_colAttributeImport";
		this._colAttributeImport.Width = 350;
		this._colAttributeTitle.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
		this._colAttributeTitle.HeaderText = "Tên dữ liệu trong ứng dụng";
		this._colAttributeTitle.Name = "_colAttributeTitle";
		base.AutoScaleDimensions = new System.Drawing.SizeF(6f, 13f);
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		base.ClientSize = new System.Drawing.Size(835, 414);
		base.Controls.Add(this._grid);
		base.Controls.Add(this._btDelete);
		base.Controls.Add(this._btSave);
		base.Controls.Add(this._btClose);
		base.Name = "F_Client_Import_Config";
		this.Text = "Cấu hình import dữ liệu khách hàng";
		base.FormClosed += new System.Windows.Forms.FormClosedEventHandler(F_Client_Import_Config_FormClosed);
		base.Load += new System.EventHandler(F_Client_Import_Config_Load);
		((System.ComponentModel.ISupportInitialize)this._grid).EndInit();
		base.ResumeLayout(false);
	}
}
