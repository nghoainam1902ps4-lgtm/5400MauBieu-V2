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
using GD.Homes;
using Ninject;
using Ninject.Parameters;
using Models.Enums;
using Models.Helpers;
using Models.Interfaces.Core;
using Models.Interfaces.Info;
using Models.Interfaces.Main;
using Models.Models.Core;
using Models.Models.Info;
using Models.Models.User;
using Models.ResourceFiles.Messages;
using Sunny.UI;

namespace GD.Template;

public class GD_Template_Info_ThongtinCN : BaseForm, IFormOwner
{
    private IInfoBranchBusiness _infoBranchBusiness;

    private IMainService _mainService;

    private IInfoService _infoService;

    private List<AttributeReferenceRowModel> attributeRows = new List<AttributeReferenceRowModel>();

    private bool onload;

    private IContainer components;

    private Button_5491 _btClose;

    private Grid5491 _grid;

    private Button_5491 _btDelete;

    private Button_5491 _btEdit;

    private Button_5491 _btAdd;

    private Button_5491 _btExport;

    private Button_5491 _btImport;

    private OpenFileDialog openFileExcel;

    private SaveFileDialog saveFileExcel;

    private Button_5491 btnSave;

    private ComboBox_5491 cbbSite;


    private UIButton btnSiteEdit;

    private LabelMB _label1;

    private Button_5491 btnCopy;

    private DataGridViewTextBoxColumn _col_Title;

    private DataGridViewTextBoxColumn _col_Value;

    private DataGridViewTextBoxColumn _col_Position;

    public GD_Template_Info_ThongtinCN(IInfoBranchBusiness business, IMainService mainService, IInfoService infoService)
    {
        InitializeComponent();
        _infoBranchBusiness = business;
        _mainService = mainService;
        _infoService = infoService;
    }

    private void F_Info_Branch_Load(object sender, EventArgs e)
    {
        onload = true;
        _infoBranchBusiness.Init(this);
        List<InfoSiteModel> sites = _infoBranchBusiness.GetSites(FormCore.User);
        cbbSite.DataSource = sites;
        cbbSite.SelectedValue = FormCore.User.BranchSiteId;
        //LoadData();
        onload = false;
    }

    private void _btAdd_Click(object sender, EventArgs e)
    {
        GD_Template_Info_ThongtinCN_Add_Row f_Info_Ref_Branch_Add = MauBieuIoc.Kernel.Get<GD_Template_Info_ThongtinCN_Add_Row>(new IParameter[0]);
        f_Info_Ref_Branch_Add.Init(siteId: (int)cbbSite.SelectedValue, nextPosition: _grid.GetNextPosition());
        f_Info_Ref_Branch_Add.SuccessCallBack = delegate
        {
            LoadData();
        };
        f_Info_Ref_Branch_Add.ShowDialog();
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
        List<InfoBranchModel> selectedRows = _grid.GetSelectedRows<InfoBranchModel>();
        if (selectedRows != null)
        {
            //if (ShowConfirm(Res_Warning.DeleteMessage) != DialogResult.Yes)
            if (!this.ShowAskDialog("Chú ý", Res_Warning.DeleteMessage, UIStyle.Orange, false))
            {
                return;
            }
            _infoBranchBusiness.DeleteRefBranchs(FormCore.User, selectedRows.Select((InfoBranchModel m) => m.AttributeId), delegate (ResponseModel response)
            {
                if (response.Status != Status.Success)
                {

                    this.ShowWarningTip(Res_Warning.SystemError);
                }
                this.ShowSuccessTip(Res_Messages.DeleteSuccess);
                LoadData();
            });
        }
        else
        {
            //ShowMessage(Res_Messages.NoDataSelected);
            this.ShowWarningTip(Res_Messages.NoDataSelected);
        }
    }

    private void _btClose_Click(object sender, EventArgs e)
    {
        Close();
    }

    private void LoadData()
    {
        _grid.ClearRows();
        attributeRows.Clear();
        _infoBranchBusiness.LoadData(FormCore.User, FormCore.User.BranchSiteId, delegate (ResponseModel<List<InfoBranchModel>> response)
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
                datum.RowIndex = dataGridViewRow.Index;
                _grid.ShowEditorCellNew(dataGridViewRow.Index, datum.Value, datum.DefaultValue, string.Empty, DataType.Default, GridRowType.Client);
                dataGridViewRow.Cells[_col_Position.Index].Value = datum.Position;
                attributeRows.Add(new AttributeReferenceRowModel
                {
                    Id = datum.Id,
                    AttrReference = datum.AttrReference,
                    RowIndex = dataGridViewRow.Index
                });
            }
            _grid.ExcuteMethods(null);
        });
    }

    private void _grid_EditingControlShowing(object sender, DataGridViewEditingControlShowingEventArgs e)
    {
        if (e.Control is DataGridViewComboBoxEditingControl dataGridViewComboBoxEditingControl)
        {
            dataGridViewComboBoxEditingControl.SelectedIndexChanged -= _comboBox_SelectedIndexChanged;
            dataGridViewComboBoxEditingControl.SelectedIndexChanged += _comboBox_SelectedIndexChanged;
        }
    }

    private void _comboBox_SelectedIndexChanged(object sender, EventArgs e)
    {
        DataGridViewComboBoxEditingControl dataGridViewComboBoxEditingControl = (DataGridViewComboBoxEditingControl)sender;
        if (dataGridViewComboBoxEditingControl != null)
        {
            dataGridViewComboBoxEditingControl.EditingControlDataGridView.Rows[dataGridViewComboBoxEditingControl.EditingControlRowIndex].Cells[_col_Value.Index].Tag = dataGridViewComboBoxEditingControl.SelectedIndex;
        }
    }

    private void ComboboxUpdate(int rowIndex)
    {
        if (_grid.Rows[rowIndex].Tag is InfoBranchModel infoBranchModel)
        {
            InfoBranchUpdateItemModel model = new InfoBranchUpdateItemModel
            {
                RefId = infoBranchModel.Id,
                Value = _grid.Rows[rowIndex].Cells[_col_Value.Index].Value?.ToString()
            };
            _infoService.UpdateBranchInfo(FormCore.User, model);
        }
    }

    private void Edit()
    {
        InfoBranchModel selectedRow = _grid.GetSelectedRow<InfoBranchModel>();
        if (selectedRow != null)
        {
            GD_Template_Info_ThongtinCN_Edit_Row f_Info_Ref_Branch_Edit = MauBieuIoc.Kernel.Get<GD_Template_Info_ThongtinCN_Edit_Row>(new IParameter[0]);
            f_Info_Ref_Branch_Edit.Init(siteId: (int)cbbSite.SelectedValue, id: selectedRow.AttributeId);
            f_Info_Ref_Branch_Edit.SuccessCallBack = delegate
            {
                LoadData();
            };
            f_Info_Ref_Branch_Edit.ShowDialog();
        }
        else
        {
            //ShowMessage(Res_Messages.NoDataSelected);
            this.ShowWarningDialog(Res_Messages.NoDataSelected);
        }
    }

    private void _btImport_Click(object sender, EventArgs e)
    {
        openFileExcel.ShowDialog();
    }

    private void _btExport_Click(object sender, EventArgs e)
    {
        saveFileExcel.FileName = "ThongTinChung_" + DateTime.Now.ToString("yyyyMMddHHmmss");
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
            Name = "ThongTinChung_" + DateTime.Now.ToString("yyyyMMddHHmmss"),
            ColumnNames = new List<string>(),
            Rows = new List<ExcelRowModel>()
        };
        sheet.ColumnNames.Add(_col_Title.HeaderText);
        sheet.ColumnNames.Add(_col_Value.HeaderText);
        sheet.ColumnNames.Add(_col_Position.HeaderText);
        sheet.ColumnNames.Add("Dữ liệu liên kết");
        _infoBranchBusiness.LoadData(FormCore.User, FormCore.User.BranchSiteId, delegate (ResponseModel<List<InfoBranchModel>> response)
        {
            foreach (InfoBranchModel datum in response.Data)
            {
                ExcelRowModel excelRowModel = new ExcelRowModel
                {
                    Values = new List<string>()
                };
                excelRowModel.Values.Add(datum.Key);
                excelRowModel.Values.Add(datum.DefaultValue);
                excelRowModel.Values.Add(datum.Position.ToString());
                excelRowModel.Values.Add(datum.AttrReferenceName);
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

            this.ShowWarningDialog(Res_Warning.ConfirmTitle, "Không có nội dung", UIStyle.Orange, true, 3000);
            return;
        }
        string[][] data = responseModel.Data;
        List<InfoRefObjectImportModel> list = new List<InfoRefObjectImportModel>();
        for (int i = 1; i < data.Length; i++)
        {
            InfoRefObjectImportModel infoRefObjectImportModel = new InfoRefObjectImportModel
            {
                Title = data[i][0].StringEmptyIfNull(),
                Default = data[i][1].StringEmptyIfNull()
            };
            if (string.IsNullOrWhiteSpace(infoRefObjectImportModel.Title))
            {
                if (string.IsNullOrWhiteSpace(infoRefObjectImportModel.Default))
                {
                    continue;
                }
                //MessageBox.Show("", Text, MessageBoxButtons.OK, MessageBoxIcon.Hand);
                this.ShowErrorDialog(Res_Warning.ConfirmTitle, $"Tên dữ liệu không đúng (dòng {i + 2})!", UIStyle.Red, true, 3000);

            }
            string text = data[i][2].StringEmptyIfNull().Trim();
            if (string.IsNullOrWhiteSpace(text))
            {
                //MessageBox.Show(, Text, MessageBoxButtons.OK, MessageBoxIcon.Hand);
                this.ShowErrorDialog(Res_Warning.ConfirmTitle, $"Vị trí không đúng (dòng {i + 2})!", UIStyle.Red, true, 3000);
                return;
            }
            if (int.TryParse(text, out var result2))
            {
                infoRefObjectImportModel.Position = result2;
                if (data[i].Length > 3)
                {
                    infoRefObjectImportModel.AttrReferenceName = data[i][3].StringEmptyIfNull();
                }
                list.Add(infoRefObjectImportModel);
                continue;
            }
            this.ShowErrorDialog(Res_Warning.ConfirmTitle, $"Vị trí không đúng (dòng {i + 2})!", UIStyle.Red, true, 3000);
            //MessageBox.Show(, Text, MessageBoxButtons.OK, MessageBoxIcon.Hand);
            return;
        }
        int siteId = (int)cbbSite.SelectedValue;
        _infoBranchBusiness.ImportRefBranch(FormCore.User, siteId, list, delegate (ResponseModel<int> result)
        {
            if (result.IsSuccess)
            {
                //ShowMessage();
                this.ShowSuccessDialog(Res_Messages.UpdateSuccess, $"Import thành công {result.Data} Tên Dữ Liệu!", UIStyle.Green, true, 3000);
                LoadData();
            }
            else
            {

                this.ShowErrorDialog(Res_Warning.ErrorTitle, result.Message, UIStyle.Red, true, 3000);

            }
        });
    }

    private void btnSave_Click(object sender, EventArgs e)
    {
        bool isSuccess = true;
        foreach (DataGridViewRow item in (IEnumerable)_grid.Rows)
        {
            if (item.Tag is InfoBranchModel infoBranchModel && item.Cells[_col_Value.Index].GetType() == typeof(DataGridViewComboBoxCell))
            {
                string selectedValue = item.Cells[_col_Value.Index].Value.ToString();
                InfoRefBranchEditModel model = new InfoRefBranchEditModel
                {
                    Id = infoBranchModel.Id,
                    Value = infoBranchModel.DefaultValue,
                    Title = infoBranchModel.Key,
                    Position = infoBranchModel.Position,
                    SelectedValue = selectedValue
                };
                int siteId = (int)cbbSite.SelectedValue;
                _infoBranchBusiness.UpdateRefBranch(FormCore.User, siteId, model, delegate (ResponseModel res)
                {
                    _ = res.IsSuccess;
                    isSuccess = isSuccess && res.IsSuccess;
                });
            }
        }
        if (isSuccess)
        {

            this.ShowSuccessTip(Res_Messages.UpdateSuccess);
        }
        else
        {
            //MessageBox.Show("Lưu thất bại!", Text, MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
            this.ShowErrorTip("Lưu thất bại!");
        }
    }

    private void _grid_CellBeginEdit(object sender, DataGridViewCellCancelEventArgs e)
    {
        if (e.ColumnIndex >= 0 && e.RowIndex >= 0 && !(_grid.Rows[e.RowIndex].Cells[e.ColumnIndex] is DataGridViewComboBoxCell))
        {
            e.Cancel = true;
        }
    }

    private void btnSiteEdit_Click(object sender, EventArgs e)
    {
        gd_Template_Info_ThongtinCN_list obj = MauBieuIoc.Kernel.Get<gd_Template_Info_ThongtinCN_list>(new IParameter[0]);
        obj.UpdatedDataFunc = delegate
        {
            onload = true;
            int num = (int)cbbSite.SelectedValue;
            List<InfoSiteModel> sites = _infoBranchBusiness.GetSites(FormCore.User);
            cbbSite.DataSource = sites;
            cbbSite.SelectedValue = num;
            onload = false;
        };
        obj.DeletedDataFunc = delegate (int siteIdDeleted)
        {
            onload = true;
            int num2 = (int)cbbSite.SelectedValue;
            List<InfoSiteModel> sites2 = _infoBranchBusiness.GetSites(FormCore.User);
            cbbSite.DataSource = sites2;
            if (num2 == siteIdDeleted)
            {
                cbbSite.SelectedValue = 0;
                _mainService.SetSiteIdSelected(FormCore.User, 0);
                FormCore.User.BranchSiteId = 0;
            }
            else
            {
                cbbSite.SelectedValue = num2;
            }
            LoadData();
            onload = false;
        };
        obj.ShowDialog();
    }

    private void cbbSite_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (!onload)
        {
            int num = (int)cbbSite.SelectedValue;
            _mainService.SetSiteIdSelected(FormCore.User, num);
            FormCore.User.BranchSiteId = num;
            LoadData();
        }
    }

    private void btnCopy_Click(object sender, EventArgs e)
    {
        gd_Template_Info_ThongtinCN_Copy_Row obj = MauBieuIoc.Kernel.Get<gd_Template_Info_ThongtinCN_Copy_Row>(new IParameter[0]);
        obj.siteModel = (InfoSiteModel)cbbSite.SelectedItem;
        obj.Init();
        obj.SuccessCallBack = delegate
        {
            LoadData();
        };
        obj.Show();
    }

    private void LoopCheckToEnd(Grid5491 grid, int colValueIndex, int rowIndex, int comboSelectedIndex)
    {
        AttributeReferenceRowModel attrRow = attributeRows.FirstOrDefault((AttributeReferenceRowModel q) => q.RowIndex == rowIndex);
        if (attrRow == null || comboSelectedIndex < 0)
        {
            return;
        }
        bool flag = false;
        if (attrRow.AttrReference.HasValue)
        {
            _ = grid.Rows[attrRow.RowIndex].Cells[colValueIndex];
            List<AttributeReferenceRowModel> list = attributeRows.Where((AttributeReferenceRowModel q) => q.Id == attrRow.AttrReference.Value).ToList();
            if (list != null && list.Count > 0)
            {
                foreach (AttributeReferenceRowModel item in list)
                {
                    if (grid.Rows[item.RowIndex].Cells[colValueIndex] is DataGridViewComboBoxCell dataGridViewComboBoxCell)
                    {
                        int index = Math.Min(dataGridViewComboBoxCell.Items.Count - 1, comboSelectedIndex);
                        dataGridViewComboBoxCell.Value = dataGridViewComboBoxCell.Items[index];
                        ComboboxUpdate(dataGridViewComboBoxCell.RowIndex);
                        flag = true;
                        attrRow.IsLooping = true;
                        if (!item.IsLooping)
                        {
                            LoopCheckToEnd(grid, colValueIndex, item.RowIndex, comboSelectedIndex);
                        }
                        attrRow.IsLooping = false;
                    }
                }
            }
        }
        if (attributeRows.Exists((AttributeReferenceRowModel q) => q.AttrReference == attrRow.Id))
        {
            _ = grid.Rows[attrRow.RowIndex].Cells[colValueIndex];
            List<AttributeReferenceRowModel> list2 = attributeRows.Where((AttributeReferenceRowModel q) => q.AttrReference == attrRow.Id).ToList();
            if (list2 != null && list2.Count > 0)
            {
                foreach (AttributeReferenceRowModel item2 in list2)
                {
                    if (grid.Rows[item2.RowIndex].Cells[colValueIndex] is DataGridViewComboBoxCell dataGridViewComboBoxCell2)
                    {
                        int index2 = Math.Min(dataGridViewComboBoxCell2.Items.Count - 1, comboSelectedIndex);
                        dataGridViewComboBoxCell2.Value = dataGridViewComboBoxCell2.Items[index2];
                        ComboboxUpdate(dataGridViewComboBoxCell2.RowIndex);
                        flag = true;
                        attrRow.IsLooping = true;
                        if (!item2.IsLooping)
                        {
                            LoopCheckToEnd(grid, colValueIndex, item2.RowIndex, comboSelectedIndex);
                        }
                        attrRow.IsLooping = false;
                    }
                }
            }
        }
        if (!flag)
        {
            ComboboxUpdate(rowIndex);
        }
    }

    private void _grid_CellEndEdit(object sender, DataGridViewCellEventArgs e)
    {
        if (e.ColumnIndex != _col_Value.Index)
        {
            return;
        }
        if (_grid.Rows[e.RowIndex].Cells[e.ColumnIndex] is DataGridViewComboBoxCell)
        {
            int? num = _grid.Rows[e.RowIndex].Cells[e.ColumnIndex].Tag as int?;
            if (num.HasValue)
            {
                LoopCheckToEnd(_grid, e.ColumnIndex, e.RowIndex, num.Value);
            }
        }
        _grid.ExcuteMethods(e.RowIndex);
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
        System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(GD.Template.GD_Template_Info_ThongtinCN));
        System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle = new System.Windows.Forms.DataGridViewCellStyle();
        System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
        System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
        System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
        this._btClose = new Controls.Controls.Button_5491();
        this._grid = new Controls.Controls.Grid5491();
        this._btDelete = new Controls.Controls.Button_5491();
        this._btEdit = new Controls.Controls.Button_5491();
        this._btAdd = new Controls.Controls.Button_5491();
        this._btExport = new Controls.Controls.Button_5491();
        this._btImport = new Controls.Controls.Button_5491();
        this.openFileExcel = new System.Windows.Forms.OpenFileDialog();
        this.saveFileExcel = new System.Windows.Forms.SaveFileDialog();
        this.btnSave = new Controls.Controls.Button_5491();
        this.cbbSite = new Controls.Controls.ComboBox_5491();
        this.btnSiteEdit = new Sunny.UI.UIButton();
        this._label1 = new Controls.Controls.LabelMB();
        this.btnCopy = new Controls.Controls.Button_5491();
        this._col_Title = new System.Windows.Forms.DataGridViewTextBoxColumn();
        this._col_Value = new System.Windows.Forms.DataGridViewTextBoxColumn();
        this._col_Position = new System.Windows.Forms.DataGridViewTextBoxColumn();
        ((System.ComponentModel.ISupportInitialize)this._grid).BeginInit();
        base.SuspendLayout();
        this._btClose.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
        this._btClose.ButtonType = global::Controls.Controls.ButtonType.Close;
        this._btClose.DialogResult = System.Windows.Forms.DialogResult.Cancel;
        this._btClose.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
        this._btClose.Location = new System.Drawing.Point(795, 418);
        this._btClose.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
        this._btClose.Name = "_btClose";
        this._btClose.Padding = new System.Windows.Forms.Padding(0, 0, 5, 0);
        this._btClose.Size = new System.Drawing.Size(88, 32);
        this._btClose.TabIndex = 3;
        this._btClose.Text = "Đón&g";
        this._btClose.Click += new System.EventHandler(_btClose_Click);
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
        dataGridViewCellStyle3.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
        dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
        dataGridViewCellStyle3.BackColor = System.Drawing.Color.White;
        this._grid.RowsDefaultCellStyle = dataGridViewCellStyle3;
        this._grid.AlternatingRowsDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(235, 243, 255);
        this._grid.RowTemplate.DefaultCellStyle.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
        this._grid.RowTemplate.Height = 25;
        this._grid.Size = new System.Drawing.Size(870, 340);
        this._grid.TabIndex = 4;
        this._grid.CellBeginEdit += new System.Windows.Forms.DataGridViewCellCancelEventHandler(_grid_CellBeginEdit);
        this._grid.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(_grid_CellDoubleClick);
        this._grid.CellEndEdit += new System.Windows.Forms.DataGridViewCellEventHandler(_grid_CellEndEdit);
        this._grid.EditingControlShowing += new System.Windows.Forms.DataGridViewEditingControlShowingEventHandler(_grid_EditingControlShowing);
        this._btDelete.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
        this._btDelete.ButtonType = global::Controls.Controls.ButtonType.Delete;
        this._btDelete.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
        this._btDelete.Location = new System.Drawing.Point(194, 420);
        this._btDelete.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
        this._btDelete.Name = "_btDelete";
        this._btDelete.Padding = new System.Windows.Forms.Padding(0, 0, 5, 0);
        this._btDelete.Size = new System.Drawing.Size(79, 32);
        this._btDelete.TabIndex = 7;
        this._btDelete.Text = "&Xóa";
        this._btDelete.Click += new System.EventHandler(_btDelete_Click);
        this._btEdit.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
        this._btEdit.ButtonType = global::Controls.Controls.ButtonType.Edit;
        this._btEdit.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
        this._btEdit.Location = new System.Drawing.Point(107, 420);
        this._btEdit.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
        this._btEdit.Name = "_btEdit";
        this._btEdit.Padding = new System.Windows.Forms.Padding(0, 0, 5, 0);
        this._btEdit.Size = new System.Drawing.Size(79, 32);
        this._btEdit.TabIndex = 6;
        this._btEdit.Text = "&Sửa";
        this._btEdit.Click += new System.EventHandler(_btEdit_Click);
        this._btAdd.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
        this._btAdd.ButtonType = global::Controls.Controls.ButtonType.Add;
        this._btAdd.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
        this._btAdd.Location = new System.Drawing.Point(12, 420);
        this._btAdd.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
        this._btAdd.Name = "_btAdd";
        this._btAdd.Padding = new System.Windows.Forms.Padding(0, 0, 5, 0);
        this._btAdd.Size = new System.Drawing.Size(87, 32);
        this._btAdd.TabIndex = 5;
        this._btAdd.Text = "&Thêm";
        this._btAdd.Click += new System.EventHandler(_btAdd_Click);
        this._btExport.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
        this._btExport.ButtonType = global::Controls.Controls.ButtonType.Upload;
        this._btExport.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
        this._btExport.Location = new System.Drawing.Point(410, 420);
        this._btExport.Name = "_btExport";
        this._btExport.Padding = new System.Windows.Forms.Padding(0, 0, 5, 0);
        this._btExport.Size = new System.Drawing.Size(118, 32);
        this._btExport.TabIndex = 9;
        this._btExport.Text = "&Xuất Excel";
        this._btExport.Click += new System.EventHandler(_btExport_Click);
        this._btImport.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
        this._btImport.ButtonType = global::Controls.Controls.ButtonType.Download;
        this._btImport.DialogResult = System.Windows.Forms.DialogResult.No;
        this._btImport.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
        this._btImport.Location = new System.Drawing.Point(281, 420);
        this._btImport.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
        this._btImport.Name = "_btImport";
        this._btImport.Padding = new System.Windows.Forms.Padding(0, 0, 5, 0);
        this._btImport.Size = new System.Drawing.Size(122, 32);
        this._btImport.TabIndex = 8;
        this._btImport.Text = "&Nhập Excel";
        this._btImport.Click += new System.EventHandler(_btImport_Click);
        this.openFileExcel.Filter = "|*.xls; *.xlsx";
        this.openFileExcel.FileOk += new System.ComponentModel.CancelEventHandler(openFileExcel_FileOk);
        this.saveFileExcel.Filter = "|*.xlsx; *.xls";
        this.saveFileExcel.FileOk += new System.ComponentModel.CancelEventHandler(saveFileExcel_FileOk);
        this.btnSave.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
        this.btnSave.ButtonType = global::Controls.Controls.ButtonType.Done;
        this.btnSave.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
        this.btnSave.Location = new System.Drawing.Point(708, 418);
        this.btnSave.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
        this.btnSave.Name = "btnSave";
        this.btnSave.Padding = new System.Windows.Forms.Padding(0, 0, 5, 0);
        this.btnSave.Size = new System.Drawing.Size(79, 32);
        this.btnSave.TabIndex = 10;
        this.btnSave.Text = "&Lưu";
        this.btnSave.Visible = false;
        this.btnSave.Click += new System.EventHandler(btnSave_Click);
        this.cbbSite.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
        this.cbbSite.DisplayMember = "Title";
        //this.cbbSite.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
        this.cbbSite.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
        //this.cbbSite.FormattingEnabled = true;
        this.cbbSite.IsUserChange = false;
        this.cbbSite.Location = new System.Drawing.Point(342, 37);
        this.cbbSite.Name = "cbbSite";
        this.cbbSite.Optional = null;
        this.cbbSite.Size = new System.Drawing.Size(390, 26);
        this.cbbSite.TabIndex = 12;
        this.cbbSite.ValueMember = "Id";
        this.cbbSite.SelectedIndexChanged += new System.EventHandler(cbbSite_SelectedIndexChanged);
        this.btnSiteEdit.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
        this.btnSiteEdit.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
        this.btnSiteEdit.Location = new System.Drawing.Point(739, 35);
        this.btnSiteEdit.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
        this.btnSiteEdit.Name = "btnSiteEdit";
        this.btnSiteEdit.Size = new System.Drawing.Size(145, 30);
        this.btnSiteEdit.TabIndex = 13;
        this.btnSiteEdit.Text = "Nhập CN, PGD";
        this.btnSiteEdit.Radius = 10;
        this.btnSiteEdit.Click += new System.EventHandler(btnSiteEdit_Click);
        this._label1.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
        this._label1.AutoSize = true;
        this._label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
        this._label1.ForeColor = System.Drawing.Color.Green;
        this._label1.Location = new System.Drawing.Point(231, 39);
        this._label1.Name = "_label1";
        this._label1.Size = new System.Drawing.Size(103, 18);
        this._label1.TabIndex = 14;
        this._label1.Text = "Đang sử dụng:";
        this.btnCopy.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
        this.btnCopy.ButtonType = global::Controls.Controls.ButtonType.Copy;
        this.btnCopy.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
        this.btnCopy.Location = new System.Drawing.Point(534, 420);
        this.btnCopy.Name = "btnCopy";
        this.btnCopy.Size = new System.Drawing.Size(158, 32);
        this.btnCopy.TabIndex = 15;
        this.btnCopy.Text = "Copy từ form khác";
        this.btnCopy.Click += new System.EventHandler(btnCopy_Click);
        dataGridViewCellStyle4.BackColor = System.Drawing.Color.FromArgb(224, 224, 224);
        this._col_Title.DefaultCellStyle = dataGridViewCellStyle4;
        this._col_Title.HeaderText = "Tên dữ liệu";
        this._col_Title.Name = "_col_Title";
        this._col_Title.ReadOnly = true;
        this._col_Title.Width = 186;
        this._col_Value.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
        this._col_Value.HeaderText = "Công thức";
        this._col_Value.MinimumWidth = 300;
        this._col_Value.Name = "_col_Value";
        this._col_Position.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
        this._col_Position.HeaderText = "Vị trí";
        this._col_Position.Name = "_col_Position";
        this._col_Position.Resizable = System.Windows.Forms.DataGridViewTriState.False;
        this._col_Position.Width = 70;
        base.AutoScaleDimensions = new System.Drawing.SizeF(6f, 13f);
        base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        base.CancelButton = this._btClose;
        base.ClientSize = new System.Drawing.Size(894, 461);
        base.Controls.Add(this.btnCopy);
        base.Controls.Add(this._label1);
        base.Controls.Add(this.btnSiteEdit);
        base.Controls.Add(this.cbbSite);
        base.Controls.Add(this.btnSave);
        base.Controls.Add(this._btExport);
        base.Controls.Add(this._btImport);
        base.Controls.Add(this._btDelete);
        base.Controls.Add(this._btEdit);
        base.Controls.Add(this._btAdd);
        base.Controls.Add(this._grid);
        base.Controls.Add(this._btClose);
        base.Name = "F_Info_Branch";
        this.Text = "Cập nhật thông tin chi nhánh";
        base.Load += new System.EventHandler(F_Info_Branch_Load);
        ((System.ComponentModel.ISupportInitialize)this._grid).EndInit();
        base.ResumeLayout(false);
        base.PerformLayout();
    }
}
