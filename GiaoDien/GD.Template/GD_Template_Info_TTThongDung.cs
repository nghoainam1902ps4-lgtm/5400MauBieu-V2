using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using Controls.Controls;
using Controls.Forms;
using Ninject;
using Ninject.Parameters;
using Models.Enums;
using Models.Helpers;
using Models.Interfaces.Core;
using Models.Interfaces.Info;
using Models.Models.Core;
using Models.Models.Info;
using Models.ResourceFiles.Messages;
using Sunny.UI;

namespace GD.Template;

public class GD_Template_Info_TTThongDung : BaseForm, IFormOwner
{
	private IInfoGeneralBusiness _business;

	private IContainer components;

	private Button_5491 _btClose;

	private Grid5491 _grid;

	private Button_5491 _btDelete;

	private Button_5491 _btEdit;

	private Button_5491 _btAdd;

	private Button_5491 _btExport;

	private Button_5491 _btImport;

	private SaveFileDialog saveFileExcel;

	private OpenFileDialog openFileExcel;

	private Button_5491 btnSave;

	private DataGridViewTextBoxColumn _col_Title;

	private DataGridViewTextBoxColumn _col_Value;

	private DataGridViewTextBoxColumn colNote;

	private DataGridViewTextBoxColumn _col_Position;

	public GD_Template_Info_TTThongDung(IInfoGeneralBusiness business)
	{
		InitializeComponent();
		_business = business;
	}

	private void F_Info_General_Load(object sender, EventArgs e)
	{
		_business.Init(this);
		LoadData();
	}

	private void _btAdd_Click(object sender, EventArgs e)
	{
		GD_Template_Info_TTThongDung_Add f_Info_Ref_General_Add = MauBieuIoc.Kernel.Get<GD_Template_Info_TTThongDung_Add>(new IParameter[0]);
		f_Info_Ref_General_Add.Init(_grid.GetNextPosition());
		f_Info_Ref_General_Add.SuccessCallBack = delegate
		{
			LoadData();
		};
		f_Info_Ref_General_Add.ShowDialog();
	}

	private void _btEdit_Click(object sender, EventArgs e)
	{
		Edit();
	}

	private void _grid_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
	{
	}

	private void _btDelete_Click(object sender, EventArgs e)
	{
		List<InfoGeneralModel> selectedRows = _grid.GetSelectedRows<InfoGeneralModel>();
		if (selectedRows != null)
		{
			//if (ShowConfirm(Res_Warning.DeleteMessage) != DialogResult.Yes)
                if (!this.ShowAskDialog(Res_Warning.ConfirmTitle, Res_Warning.DeleteMessage, UIStyle.Orange, false))
                {
				return;
			}
			_business.DeleteRefGenerals(FormCore.User, selectedRows.Select((InfoGeneralModel m) => m.AttributeId), delegate(ResponseModel response)
			{
				if (response.Status != Status.Success)
				{
					this.ShowWarningTip(response.Message);
                }
				this.ShowSuccessTip(Res_Messages.DeleteSuccess);
                LoadData();
			});
		}
		else
		{
			
            this.ShowWarningDialog(Res_Warning.ConfirmTitle, Res_Messages.NoDataSelected, UIStyle.Orange, true, 3000);
        }
	}

	private void _btClose_Click(object sender, EventArgs e)
	{
		Close();
	}

	private void LoadData()
	{
		_grid.ClearRows();
		_business.LoadData(FormCore.User, delegate(ResponseModel<List<InfoGeneralModel>> response)
		{
			foreach (InfoGeneralModel datum in response.Data)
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
				dataGridViewRow.Cells[colNote.Index].Value = datum.Note;
			}
			_grid.EditingControlShowing += _grid_EditingControlShowing;
			_grid.ExcuteMethods(null);
		});
	}

	private void _grid_EditingControlShowing(object sender, DataGridViewEditingControlShowingEventArgs e)
	{
		if (e.Control is ComboBox comboBox)
		{
			comboBox.SelectedIndexChanged -= ComboBox_SelectedIndexChanged;
			comboBox.SelectedIndexChanged += ComboBox_SelectedIndexChanged;
		}
	}

	private void ComboBox_SelectedIndexChanged(object sender, EventArgs e)
	{
		ComboBox comboBox = (ComboBox)sender;
		if (comboBox != null)
		{
			string selectedValue = comboBox.SelectedItem.ToString();
			InfoGeneralModel selectedRow = _grid.GetSelectedRow<InfoGeneralModel>();
			if (selectedRow != null)
			{
				InfoRefGeneralEditModel model = new InfoRefGeneralEditModel
				{
					Id = selectedRow.Id,
					Value = selectedRow.DefaultValue,
					Title = selectedRow.Key,
					Position = selectedRow.Position,
					SelectedValue = selectedValue
				};
				_business.UpdateRefGeneral(FormCore.User, model, delegate
				{
				});
			}
		}
	}

	private void Edit()
	{
		InfoGeneralModel selectedRow = _grid.GetSelectedRow<InfoGeneralModel>();
		if (selectedRow != null)
		{
			GD_Template_Info_TTThongDung_Edit f_Info_Ref_General_Edit = MauBieuIoc.Kernel.Get<GD_Template_Info_TTThongDung_Edit>(new IParameter[0]);
			f_Info_Ref_General_Edit.Init(selectedRow.AttributeId);
			f_Info_Ref_General_Edit.SuccessCallBack = delegate
			{
				LoadData();
			};
			f_Info_Ref_General_Edit.ShowDialog();
		}
		else
		{
			ShowMessage(Res_Messages.NoDataSelected);
            this.ShowWarningDialog(Res_Warning.ConfirmTitle, Res_Messages.NoDataSelected, UIStyle.Orange, true, 3000);
        }
	}

	private void _btImport_Click(object sender, EventArgs e)
	{
		openFileExcel.ShowDialog();
	}

	private void _btExport_Click(object sender, EventArgs e)
	{
		saveFileExcel.FileName = "TTThongDung_" + DateTime.Now.ToString("yyyyMMddHHmmss");
		saveFileExcel.ShowDialog();
	}

	private void saveFileExcel_FileOk(object sender, CancelEventArgs e)
	{
		ExcelGenerateInfo data = new ExcelGenerateInfo
		{
			FilePath = saveFileExcel.FileName,
			Sheets = new List<ExcelSheetModel>()
		};
		ExcelSheetModel sheet = new ExcelSheetModel
		{
			Name = "TTThongDung_" + DateTime.Now.ToString("yyyyMMddHHmmss"),
			ColumnNames = new List<string>(),
			Rows = new List<ExcelRowModel>()
		};
		sheet.ColumnNames.Add(_col_Title.HeaderText);
		sheet.ColumnNames.Add(_col_Value.HeaderText);
		sheet.ColumnNames.Add(colNote.HeaderText);
		sheet.ColumnNames.Add(_col_Position.HeaderText);
		_business.LoadData(FormCore.User, delegate(ResponseModel<List<InfoGeneralModel>> response)
		{
			foreach (InfoGeneralModel datum in response.Data)
			{
				ExcelRowModel excelRowModel = new ExcelRowModel
				{
					Values = new List<string>()
				};
				excelRowModel.Values.Add(datum.Key);
				excelRowModel.Values.Add(datum.Value);
				excelRowModel.Values.Add(datum.Note);
				excelRowModel.Values.Add(datum.Position.ToString());
				sheet.Rows.Add(excelRowModel);
			}
			data.Sheets.Add(sheet);
			ResponseModel<string> responseModel = ExcelHelper.Create(data, columnAutoFit: true, rawText: true);
			if (responseModel.IsSuccess)
			{
				Process.Start(Path.GetDirectoryName(saveFileExcel.FileName));
			}
			else
			{
				//ShowError(responseModel.Message);
				this.ShowErrorDialog(Res_Warning.ErrorTitle, responseModel.Message, UIStyle.Red, true, 3000);

            }
		});
	}

	private void openFileExcel_FileOk(object sender, CancelEventArgs e)
	{
		ResponseModel<string[][]> responseModel = ExcelHelper.Read(openFileExcel.FileName, 1, thousandFormat: false, keepRawText: true);
		if (responseModel.Status != Status.Success)
		{
			MessageBox.Show(responseModel.Message, Text, MessageBoxButtons.OK);
			return;
		}
		if (responseModel.Data.Length < 1)
		{
            this.ShowWarningDialog(Res_Warning.ConfirmTitle, "Không có nội dung!", UIStyle.Orange, true, 3000);
            return;
		}
		string[][] data = responseModel.Data;
		List<InfoGeneralModel> importData = new List<InfoGeneralModel>();
		for (int i = 1; i < data.Length; i++)
		{
			InfoGeneralModel infoGeneralModel = new InfoGeneralModel
			{
				Key = data[i][0].StringEmptyIfNull(),
				Value = data[i][1].StringEmptyIfNull(),
				Note = data[i][2].StringEmptyIfNull()
			};
			if (string.IsNullOrWhiteSpace(infoGeneralModel.Key))
			{
				if (string.IsNullOrWhiteSpace(infoGeneralModel.Value))
				{
					continue;
				}
				//MessageBox.Show(, Text, MessageBoxButtons.OK, MessageBoxIcon.Hand);
                this.ShowWarningDialog(Res_Warning.ConfirmTitle, $"Tên dữ liệu không đúng (dòng {i + 2})!", UIStyle.Orange, true, 3000);
            }
			string text = data[i][3].StringEmptyIfNull().Trim();
			if (string.IsNullOrWhiteSpace(text))
			{
				//MessageBox.Show(, Text, MessageBoxButtons.OK, MessageBoxIcon.Hand);
                this.ShowWarningDialog(Res_Warning.ConfirmTitle, $"Vị trí không đúng (dòng {i + 2})!", UIStyle.Orange, true, 3000);
                return;
			}
			if (int.TryParse(text, out var result2))
			{
				infoGeneralModel.Position = result2;
				importData.Add(infoGeneralModel);
				continue;
			}
			//MessageBox.Show(, Text, MessageBoxButtons.OK, MessageBoxIcon.Hand);
            this.ShowWarningDialog(Res_Warning.ConfirmTitle, $"Vị trí không đúng (dòng {i + 2})!", UIStyle.Orange, true, 3000);
            return;
		}
		_business.ImportRefGeneral(FormCore.User, importData, delegate(ResponseModel<int> result)
		{
			if (result.IsSuccess)
			{
				LoadData();
				//MessageBox.Show(, Text, MessageBoxButtons.OK);
                this.ShowSuccessDialog(Res_Messages.Complete, $"Thành công {result.Data}/{importData.Count} dòng!", UIStyle.Green, true, 3000);
            }
			else
			{
				//MessageBox.Show(result.Message, Text, MessageBoxButtons.OK, MessageBoxIcon.Hand);
				this.ShowErrorDialog(Res_Warning.ErrorTitle, result.Message, UIStyle.Red, true, 3000);

            }
		});
	}

	private void btnSave_Click(object sender, EventArgs e)
	{
		bool isSuccess = true;
		foreach (DataGridViewRow item in (IEnumerable)_grid.Rows)
		{
			string selectedValue = item.Cells[_col_Value.Index].Value.ToString();
			if (item.Tag is InfoGeneralModel infoGeneralModel && item.Cells[_col_Value.Index].GetType() == typeof(DataGridViewComboBoxCell))
			{
				InfoRefGeneralEditModel model = new InfoRefGeneralEditModel
				{
					Id = infoGeneralModel.Id,
					Value = infoGeneralModel.DefaultValue,
					Title = infoGeneralModel.Key,
					Position = infoGeneralModel.Position,
					SelectedValue = selectedValue
				};
				_business.UpdateRefGeneral(FormCore.User, model, delegate(ResponseModel res)
				{
					isSuccess = isSuccess && res.IsSuccess;
				});
			}
		}
		if (isSuccess)
		{
			//MessageBox.Show(, Text, MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
            this.ShowSuccessDialog("OK", "Lưu thành công!", UIStyle.Green, true, 3000);
        }
		else
		{
			//MessageBox.Show(, Text, MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
			this.ShowErrorDialog(Res_Warning.ErrorTitle, "Lưu thất bại!", UIStyle.Red, true, 3000);

        }
	}

	private void _grid_CellBeginEdit(object sender, DataGridViewCellCancelEventArgs e)
	{
		if (e.ColumnIndex >= 0 && e.RowIndex >= 0 && !(_grid.Rows[e.RowIndex].Cells[e.ColumnIndex] is DataGridViewComboBoxCell))
		{
			e.Cancel = true;
		}
	}

	private void _grid_CellEndEdit(object sender, DataGridViewCellEventArgs e)
	{
		if (e.ColumnIndex == _col_Value.Index)
		{
			_grid.ExcuteMethods(e.RowIndex);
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
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(GD.Template.GD_Template_Info_TTThongDung));
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle = new System.Windows.Forms.DataGridViewCellStyle();
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
		this._btClose = new Controls.Controls.Button_5491();
		this._grid = new Controls.Controls.Grid5491();
		this._col_Title = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this._col_Value = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this.colNote = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this._col_Position = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this._btDelete = new Controls.Controls.Button_5491();
		this._btEdit = new Controls.Controls.Button_5491();
		this._btAdd = new Controls.Controls.Button_5491();
		this._btExport = new Controls.Controls.Button_5491();
		this._btImport = new Controls.Controls.Button_5491();
		this.saveFileExcel = new System.Windows.Forms.SaveFileDialog();
		this.openFileExcel = new System.Windows.Forms.OpenFileDialog();
		this.btnSave = new Controls.Controls.Button_5491();
		((System.ComponentModel.ISupportInitialize)this._grid).BeginInit();
		base.SuspendLayout();
		this._btClose.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
		this._btClose.ButtonType = global::Controls.Controls.ButtonType.Close;
		this._btClose.DialogResult = System.Windows.Forms.DialogResult.Cancel;
		this._btClose.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._btClose.Location = new System.Drawing.Point(783, 429);
		this._btClose.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
		this._btClose.Name = "_btClose";
		this._btClose.Padding = new System.Windows.Forms.Padding(0, 0, 5, 0);
		this._btClose.Size = new System.Drawing.Size(89, 32);
		this._btClose.TabIndex = 3;
		this._btClose.Text = "Đón&g";
		this._btClose.Click += new System.EventHandler(_btClose_Click);
		this._grid.AllowUserToAddRows = false;
		this._grid.AllowUserToDeleteRows = false;
		this._grid.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this._grid.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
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
		this._grid.Columns.AddRange(this._col_Title, this._col_Value, this.colNote, this._col_Position);
		dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.Window;
		dataGridViewCellStyle2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.ControlText;
		dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
		dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
		dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
		this._grid.DefaultCellStyle = dataGridViewCellStyle2;
		this._grid.Location = new System.Drawing.Point(12, 37);
		this._grid.Name = "_grid";
		this._grid.RowHeadersWidth = 30;
		dataGridViewCellStyle3.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle3.BackColor = System.Drawing.Color.White;
        this._grid.AlternatingRowsDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(235, 243, 255);
        this._grid.RowsDefaultCellStyle = dataGridViewCellStyle3;
		this._grid.RowTemplate.Height = 25;
		this._grid.Size = new System.Drawing.Size(860, 385);
		this._grid.TabIndex = 4;
		this._grid.CellBeginEdit += new System.Windows.Forms.DataGridViewCellCancelEventHandler(_grid_CellBeginEdit);
		this._grid.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(_grid_CellDoubleClick);
		this._grid.CellEndEdit += new System.Windows.Forms.DataGridViewCellEventHandler(_grid_CellEndEdit);
		this._col_Title.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
		dataGridViewCellStyle4.BackColor = System.Drawing.Color.FromArgb(224, 224, 224);
		this._col_Title.DefaultCellStyle = dataGridViewCellStyle4;
		this._col_Title.HeaderText = "Tên dữ liệu";
		this._col_Title.Name = "_col_Title";
		this._col_Title.ReadOnly = true;
		this._col_Title.Width = 200;
		this._col_Value.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
		this._col_Value.HeaderText = "Công thức";
		this._col_Value.Name = "_col_Value";
		this.colNote.FillWeight = 70f;
		this.colNote.HeaderText = "Ghi chú";
		this.colNote.Name = "colNote";
		this.colNote.ReadOnly = true;
		this._col_Position.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
		this._col_Position.HeaderText = "Vị trí";
		this._col_Position.Name = "_col_Position";
		this._col_Position.ReadOnly = true;
		this._col_Position.Resizable = System.Windows.Forms.DataGridViewTriState.False;
		this._col_Position.Width = 70;
		this._btDelete.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
		this._btDelete.ButtonType = global::Controls.Controls.ButtonType.Delete;
		this._btDelete.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._btDelete.Location = new System.Drawing.Point(191, 431);
		this._btDelete.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
		this._btDelete.Name = "_btDelete";
		this._btDelete.Padding = new System.Windows.Forms.Padding(0, 0, 5, 0);
		this._btDelete.Size = new System.Drawing.Size(79, 32);
		this._btDelete.TabIndex = 10;
		this._btDelete.Text = "&Xóa";
		this._btDelete.Click += new System.EventHandler(_btDelete_Click);
		this._btEdit.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
		this._btEdit.ButtonType = global::Controls.Controls.ButtonType.Edit;
		this._btEdit.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._btEdit.Location = new System.Drawing.Point(104, 431);
		this._btEdit.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
		this._btEdit.Name = "_btEdit";
		this._btEdit.Padding = new System.Windows.Forms.Padding(0, 0, 5, 0);
		this._btEdit.Size = new System.Drawing.Size(79, 32);
		this._btEdit.TabIndex = 9;
		this._btEdit.Text = "&Sửa";
		this._btEdit.Click += new System.EventHandler(_btEdit_Click);
		this._btAdd.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
		this._btAdd.ButtonType = global::Controls.Controls.ButtonType.Add;
		this._btAdd.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._btAdd.Location = new System.Drawing.Point(11, 431);
		this._btAdd.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
		this._btAdd.Name = "_btAdd";
		this._btAdd.Padding = new System.Windows.Forms.Padding(0, 0, 5, 0);
		this._btAdd.Size = new System.Drawing.Size(85, 32);
		this._btAdd.TabIndex = 8;
		this._btAdd.Text = "&Thêm";
		this._btAdd.Click += new System.EventHandler(_btAdd_Click);
		this._btExport.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
		this._btExport.ButtonType = global::Controls.Controls.ButtonType.Upload;
		this._btExport.Font = new System.Drawing.Font("Microsoft Sans Serif", 11f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._btExport.Location = new System.Drawing.Point(407, 431);
		this._btExport.Name = "_btExport";
		this._btExport.Padding = new System.Windows.Forms.Padding(0, 0, 5, 0);
		this._btExport.Size = new System.Drawing.Size(118, 32);
		this._btExport.TabIndex = 14;
		this._btExport.Text = "&Xuất Excel";
		this._btExport.Click += new System.EventHandler(_btExport_Click);
		this._btImport.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
		this._btImport.ButtonType = global::Controls.Controls.ButtonType.Download;
		this._btImport.DialogResult = System.Windows.Forms.DialogResult.No;
		this._btImport.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._btImport.Location = new System.Drawing.Point(278, 431);
		this._btImport.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
		this._btImport.Name = "_btImport";
		this._btImport.Padding = new System.Windows.Forms.Padding(0, 0, 5, 0);
		this._btImport.Size = new System.Drawing.Size(122, 32);
		this._btImport.TabIndex = 13;
		this._btImport.Text = "&Nhập Excel";
		this._btImport.Click += new System.EventHandler(_btImport_Click);
		this.saveFileExcel.Filter = "|*.xlsx; *.xls";
		this.saveFileExcel.FileOk += new System.ComponentModel.CancelEventHandler(saveFileExcel_FileOk);
		this.openFileExcel.Filter = "|*.xls; *.xlsx";
		this.openFileExcel.FileOk += new System.ComponentModel.CancelEventHandler(openFileExcel_FileOk);
		this.btnSave.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
		this.btnSave.ButtonType = global::Controls.Controls.ButtonType.Done;
		this.btnSave.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.btnSave.Location = new System.Drawing.Point(696, 429);
		this.btnSave.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
		this.btnSave.Name = "btnSave";
		this.btnSave.Padding = new System.Windows.Forms.Padding(0, 0, 5, 0);
		this.btnSave.Size = new System.Drawing.Size(79, 32);
		this.btnSave.TabIndex = 15;
		this.btnSave.Text = "&Lưu";
		this.btnSave.Visible = false;
		this.btnSave.Click += new System.EventHandler(btnSave_Click);
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
		base.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
		base.CancelButton = this._btClose;
		base.ClientSize = new System.Drawing.Size(884, 475);
		base.Controls.Add(this.btnSave);
		base.Controls.Add(this._btExport);
		base.Controls.Add(this._btImport);
		base.Controls.Add(this._btDelete);
		base.Controls.Add(this._btEdit);
		base.Controls.Add(this._btAdd);
		base.Controls.Add(this._grid);
		base.Controls.Add(this._btClose);
		base.Name = "F_Info_General";
		this.Text = "Thông tin thông dụng";
		base.Load += new System.EventHandler(F_Info_General_Load);
		((System.ComponentModel.ISupportInitialize)this._grid).EndInit();
		base.ResumeLayout(false);
	}
}
