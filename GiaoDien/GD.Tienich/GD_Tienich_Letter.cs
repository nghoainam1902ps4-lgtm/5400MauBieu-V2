using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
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
using Models.Interfaces.Utility;
using Models.Models.Core;
using Models.Models.Info;
using Models.Models.Utility;
using Models.ResourceFiles.Messages;
using Models.ResourceFiles.Utility;
using Sunny.UI;
using Dpi = Controls.Helpers.DpiHelper;

namespace GD.Tienich;

public class GD_Tienich_Letter : BaseForm
{
    private IUtilityLetterBusiness _business;

    private List<AttributeReferenceRowModel> attributeRows = new List<AttributeReferenceRowModel>();

    private IContainer components;

    private FlowLayoutPanel_5491 _groupBox;

    private Grid5491 _grid;

    private DataGridViewTextBoxColumn _col_NameAtributes;

    private DataGridViewTextBoxColumn _col_ValueData;

    private Button_5491 _btClose;

    private Label _lb_report;

    private Label label1;

    private UIPanel panel1;

    private Button_5491 _btSelectFileWord;

    private LabelMB _label1;

    private Button_5491 _btRun;

    private Button_5491 _btSelectFileExcel;

    private LabelMB _label2;

    private Button_5491 _btStopLoading;

    private Button_5491 _btSetting;

    private TableLayoutPanel tableLayoutPanel1;

    private Button_5491 _bt_huongdan;

    public GD_Tienich_Letter(IUtilityLetterBusiness business)
    {
        InitializeComponent();
        _business = business;
        _guideFont = _label2.Font;
        FitGuideLabel();
        _btSelectFileExcel.LocationChanged += (s, e) => FitGuideLabel();
    }

    private Font _guideFont;

    // Dòng "Có thể tự chọn riêng file word và excel..." chỉ hở nút "Chọn file excel" 3px ở 100%;
    // khi phóng to (150%) chữ rộng hơn tỉ lệ nên bị nút che. Không đủ chỗ thì thu nhỏ chữ cho vừa.
    private void FitGuideLabel()
    {
        int available = _btSelectFileExcel.Left - _label2.Left - Dpi.Scale(4);
        if (_guideFont == null || available <= 0)
        {
            return;
        }
        float size = _guideFont.Size;
        while (size > 8f)
        {
            using (Font probe = new Font(_guideFont.FontFamily, size, _guideFont.Style))
            {
                if (TextRenderer.MeasureText(_label2.Text, probe).Width <= available)
                {
                    break;
                }
            }
            size -= 0.25f;
        }
        if (Math.Abs(size - _label2.Font.Size) > 0.01f)
        {
            _label2.Font = size == _guideFont.Size ? _guideFont : new Font(_guideFont.FontFamily, size, _guideFont.Style);
        }
    }

    private void F_Utility_Letter_Load(object sender, EventArgs e)
    {
        _business.Init(this);
        _business.ShowMessage = ((FormCore)this).ShowMessage;
        LoadData();
    }

    private void _btStopLoading_Click(object sender, EventArgs e)
    {
        if (ShowConfirm(UtilityRes.StopProcess) == DialogResult.Yes)
        {
            _business.CancelLoading();
        }
    }

    private void _btClose_Click(object sender, EventArgs e)
    {
        Close();
    }

    private void _btSelectFileExcel_Click(object sender, EventArgs e)
    {
        Button_5491 apcButton = (Button_5491)sender;
        OpenFileDialog openFileDialog = new OpenFileDialog
        {
            Filter = "Excel file (*.xlsx)|*.xlsx"
        };
        if (openFileDialog.ShowDialog() == DialogResult.OK)
        {
            apcButton.Tag = openFileDialog.FileName;
            apcButton.ForeColor = Color.Green;
        }
    }

    private void _btSelectFileWord_Click(object sender, EventArgs e)
    {
        Button_5491 button = (Button_5491)sender;
        OpenFileDialog openFileDialog = new OpenFileDialog
        {
            Filter = "Word file (*.docx;*.docm)|*.docx;*.docm"
        };
        if (openFileDialog.ShowDialog() == DialogResult.OK)
        {
            LetterCreateModel buttonCreate = new LetterCreateModel
            {
                FileName = openFileDialog.FileName
            };
            _business.CreateButtonTemplate(FormCore.User, buttonCreate, delegate (LetterButtonModel result)
            {
                button.Tag = result;
                button.ForeColor = Color.Blue;
            });
        }
    }

    private void _btSetting_Click(object sender, EventArgs e)
    {
        GD_Tienich_Letter_Manager f_Utility_Letter_Manager = MauBieuIoc.Kernel.Get<GD_Tienich_Letter_Manager>(new IParameter[0]);
        f_Utility_Letter_Manager.Callback = LoadData;
        f_Utility_Letter_Manager.ShowDialog();
    }
    private void _bt_huongdan_Click(object sender, EventArgs e)
    {
        GD_Tienich_Letter_Manager f_Utility_Letter_Manager = MauBieuIoc.Kernel.Get<GD_Tienich_Letter_Manager>(new IParameter[0]);
        f_Utility_Letter_Manager.Callback = LoadData;
        f_Utility_Letter_Manager.ShowDialog();
    }
    private void _btRun_Click(object sender, EventArgs e)
    {
        if (_btSelectFileExcel.Tag == null || _btSelectFileWord.Tag == null)
        {
            ShowMessage(UtilityRes.NoItemSelected);
            return;
        }
        _btStopLoading.Enabled = true;
        LetterButtonModel model = _btSelectFileWord.Tag as LetterButtonModel;
        CreateLetter(_btSelectFileExcel.Tag.ToString(), model);
    }

    private void CreateButtons(List<LetterButtonModel> letter)
    {
        _groupBox.Controls.Clear();
        for (int i = 0; i < letter.Count; i++)
        {
            LetterButtonModel letterButtonModel = letter[i];
            Label label = new Label
            {
                Name = "label_" + i,
                Text = ((!string.IsNullOrEmpty(letterButtonModel.Note)) ? letterButtonModel.Note : UtilityRes.SelectFileExcelRequire),
                Margin = new Padding(0, 6, 0, 2),
                Font = new Font("Microsoft Sans Serif", 11f, FontStyle.Regular, GraphicsUnit.Point, 0)
            };
            if (letter.Count > 6)
            {
                label.Size = new Size(Dpi.Scale(467), Dpi.Scale(32));
                label.MaximumSize = new Size(Dpi.Scale(469), Dpi.Scale(32));
            }
            else
            {
                label.Size = new Size(Dpi.Scale(485), Dpi.Scale(32));
                label.MaximumSize = new Size(Dpi.Scale(487), Dpi.Scale(32));
            }
            if (!string.IsNullOrEmpty(letterButtonModel.Note))
            {
                new ToolTip().SetToolTip(label, letterButtonModel.Note);
            }
            Button_5491HS button = new Button_5491HS
            {
                Name = "select_" + i,
                Size = new Size(Dpi.Scale(70), Dpi.Scale(32)),
                MaximumSize = new Size(Dpi.Scale(75), Dpi.Scale(32)),
                Text = "Chọn",
                Margin = new Padding(0, 0, 0, 2),
                Font = new Font("Microsoft Sans Serif", 11f, FontStyle.Regular, GraphicsUnit.Point, 0)
            };
            Button_5491HS button2 = new Button_5491HS
            {
                Name = "button_" + i,
                Size = new Size(Dpi.Scale(235), Dpi.Scale(32)),
                MaximumSize = new Size(Dpi.Scale(240), Dpi.Scale(32)),
                Text = letterButtonModel.Title,
                Tag = letterButtonModel,
                Margin = new Padding(0, 0, 4, 2),
                Font = new Font("Microsoft Sans Serif", 11f, FontStyle.Regular, GraphicsUnit.Point, 0)
            };
            if (!string.IsNullOrEmpty(letterButtonModel.Title))
            {
                new ToolTip().SetToolTip(button2, letterButtonModel.Title);
            }
            _groupBox.Controls.Add(label);
            _groupBox.Controls.Add(button);
            _groupBox.Controls.Add(button2);
            button.Click += OpenButtonEmpty;
            button2.Click += OpenButtonLetter;
        }
    }

    private void OpenButtonEmpty(object sender, EventArgs e)
    {
        Button_5491HS button = (Button_5491HS)sender;
        int num = int.Parse(button.Name.Replace("select_", null));
        Label label = _groupBox.Controls.Find("label_" + num, searchAllChildren: true).FirstOrDefault() as Label;
        OpenFileDialog openFileDialog = new OpenFileDialog
        {
            Filter = "Excel file (*.xlsx)|*.xlsx"
        };
        if (openFileDialog.ShowDialog() == DialogResult.OK)
        {
            button.Tag = openFileDialog.FileName;
            label.Text = openFileDialog.FileName;
        }
    }

    private void OpenButtonLetter(object sender, EventArgs e)
    {
        _btStopLoading.Enabled = true;
        Button_5491HS obj = (Button_5491HS)sender;
        LetterButtonModel model = obj.Tag as LetterButtonModel;
        int num = int.Parse(obj.Name.Replace("button_", null));
        string fileExcel = (_groupBox.Controls.Find("select_" + num, searchAllChildren: true).FirstOrDefault() as Button_5491HS).Tag as string;
        CreateLetter(fileExcel, model);
    }

    private void CreateLetter(string fileExcel, LetterButtonModel model)
    {
        if (string.IsNullOrEmpty(fileExcel))
        {
            ShowMessage(UtilityRes.SelectFileExcel);
            return;
        }
        if (!File.Exists(fileExcel))
        {
            ShowMessage(Res_ValidationMessage.NotFoundData + ":" + fileExcel);
            return;
        }
        _groupBox.Enabled = false;
        DocxGenerateList docxGenerateList = new DocxGenerateList
        {
            FilePath = fileExcel,
            GeneralInfo = new List<DocxKeyValue>()
        };
        foreach (DataGridViewRow item in (IEnumerable)_grid.Rows)
        {
            string text = item.Cells[_col_NameAtributes.Index].Value.ToString();
            string value = item.Cells[_col_ValueData.Index].Value.StringEmptyIfNull();
            docxGenerateList.GeneralInfo.Add(new DocxKeyValue("[" + text + "]", value));
        }
        _business.GenerateDocument(FormCore.User, model, docxGenerateList, delegate (bool groupboxEnabled)
        {
            _lb_report.Text = null;
            _groupBox.Enabled = groupboxEnabled;
            _btStopLoading.Enabled = false;
        }, delegate (string lbReportText)
        {
            _lb_report.Text = lbReportText;
        });
    }

    private void AddRows(List<InfoPersonalModel> personalInfo, List<InfoBranchModel> branchInfo)
    {
        _grid.ClearRows();
        foreach (InfoPersonalModel item in personalInfo)
        {
            DataGridViewRow dataGridViewRow = _grid.AddFormulaRow(item.Key, new FormulaAttributeRow
            {
                RowType = GridRowType.Client,
                DataType = DataType.Default,
                Formula = item.Value
            });
            item.RowIndex = dataGridViewRow.Index;
            dataGridViewRow.Tag = item;
            dataGridViewRow.DefaultCellStyle.ForeColor = Color.FromArgb(0, 192, 0);
            attributeRows.Add(new AttributeReferenceRowModel
            {
                Id = item.Id,
                AttrReference = item.AttrReference,
                RowIndex = dataGridViewRow.Index,
                RowType = GridRowType.Client
            });
            _grid.ShowEditorCellNew(dataGridViewRow.Index, item.SelectedValue, item.Value, string.Empty, DataType.Default, GridRowType.Client);
        }
        foreach (InfoBranchModel item2 in branchInfo)
        {
            DataGridViewRow dataGridViewRow2 = _grid.AddFormulaRow(item2.Key, new FormulaAttributeRow
            {
                RowType = GridRowType.Client,
                DataType = DataType.Default,
                Formula = item2.DefaultValue
            });
            item2.RowIndex = dataGridViewRow2.Index;
            dataGridViewRow2.Tag = item2;
            dataGridViewRow2.DefaultCellStyle.ForeColor = Color.FromArgb(0, 192, 0);
            attributeRows.Add(new AttributeReferenceRowModel
            {
                Id = item2.Id,
                AttrReference = item2.AttrReference,
                RowIndex = dataGridViewRow2.Index,
                RowType = GridRowType.Client
            });
            _grid.ShowEditorCellNew(dataGridViewRow2.Index, item2.Value, item2.DefaultValue, string.Empty, DataType.Default, GridRowType.Client);
        }
        _grid.ExcuteMethods(null);
    }

    private void LoadData()
    {
        ILoading loading = MauBieuIoc.Kernel.Get<ILoading>(new IParameter[0]).Init(this);
        loading.DoWork += delegate (object loadingSender, DoWorkEventArgs eLoading)
        {
            object result = new
            {
                BranchInfo = _business.GetBranchInfos(FormCore.User),
                PersonalInfo = _business.GetPersonalInfos(FormCore.User),
                ButtonLetter = _business.GetButtonLetters(FormCore.User)
            };
            eLoading.Result = result;
        };
        loading.RunWorkerCompleted += delegate (object loadingSender, RunWorkerCompletedEventArgs eLoading)
        {
            dynamic result2 = eLoading.Result;
            List<InfoBranchModel> branchInfo = result2.BranchInfo as List<InfoBranchModel>;
            List<InfoPersonalModel> personalInfo = result2.PersonalInfo as List<InfoPersonalModel>;
            List<LetterButtonModel> letter = result2.ButtonLetter as List<LetterButtonModel>;
            CreateButtons(letter);
            AddRows(personalInfo, branchInfo);
        };
        loading.RunWorkerAsync();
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
            dataGridViewComboBoxEditingControl.EditingControlDataGridView.Rows[dataGridViewComboBoxEditingControl.EditingControlRowIndex].Cells[_col_ValueData.Index].Tag = dataGridViewComboBoxEditingControl.SelectedIndex;
        }
    }

    private void _grid_CellEndEdit(object sender, DataGridViewCellEventArgs e)
    {
        if (e.ColumnIndex != _col_ValueData.Index)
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
        _grid.ExcuteMethods(null);
    }

    private void LoopCheckToEnd(Grid5491 grid, int colValueIndex, int rowIndex, int comboSelectedIndex)
    {
        AttributeReferenceRowModel attrRow = attributeRows.FirstOrDefault((AttributeReferenceRowModel q) => q.RowIndex == rowIndex);
        if (attrRow == null || comboSelectedIndex < 0)
        {
            return;
        }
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
        if (!attributeRows.Exists((AttributeReferenceRowModel q) => q.AttrReference == attrRow.Id))
        {
            return;
        }
        _ = grid.Rows[attrRow.RowIndex].Cells[colValueIndex];
        List<AttributeReferenceRowModel> list2 = attributeRows.Where((AttributeReferenceRowModel q) => q.AttrReference == attrRow.Id).ToList();
        if (list2 == null || list2.Count <= 0)
        {
            return;
        }
        foreach (AttributeReferenceRowModel item2 in list2)
        {
            if (grid.Rows[item2.RowIndex].Cells[colValueIndex] is DataGridViewComboBoxCell dataGridViewComboBoxCell2)
            {
                int index2 = Math.Min(dataGridViewComboBoxCell2.Items.Count - 1, comboSelectedIndex);
                dataGridViewComboBoxCell2.Value = dataGridViewComboBoxCell2.Items[index2];
                attrRow.IsLooping = true;
                if (!item2.IsLooping)
                {
                    LoopCheckToEnd(grid, colValueIndex, item2.RowIndex, comboSelectedIndex);
                }
                attrRow.IsLooping = false;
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle5 = new System.Windows.Forms.DataGridViewCellStyle();
            this._groupBox = new Controls.Controls.FlowLayoutPanel_5491();
            this._grid = new Controls.Controls.Grid5491();
            this._col_NameAtributes = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this._col_ValueData = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this._btClose = new Controls.Controls.Button_5491();
            this._lb_report = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.panel1 = new Sunny.UI.UIPanel();
            this._btRun = new Controls.Controls.Button_5491();
            this._btSelectFileExcel = new Controls.Controls.Button_5491();
            this._btSelectFileWord = new Controls.Controls.Button_5491();
            this._label2 = new Controls.Controls.LabelMB();
            this._label1 = new Controls.Controls.LabelMB();
            this._btStopLoading = new Controls.Controls.Button_5491();
            this._btSetting = new Controls.Controls.Button_5491();
            this._bt_huongdan = new Controls.Controls.Button_5491();
            this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
            ((System.ComponentModel.ISupportInitialize)(this._grid)).BeginInit();
            this.panel1.SuspendLayout();
            this.tableLayoutPanel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // _groupBox
            // 
            this._groupBox.AutoScroll = true;
            this._groupBox.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(80)))), ((int)(((byte)(160)))), ((int)(((byte)(255)))));
            this._groupBox.BorderSize = 1;
            this._groupBox.Dock = System.Windows.Forms.DockStyle.Fill;
            this._groupBox.Location = new System.Drawing.Point(3, 3);
            this._groupBox.Name = "_groupBox";
            this._groupBox.Padding = new System.Windows.Forms.Padding(5);
            this._groupBox.Size = new System.Drawing.Size(806, 160);
            this._groupBox.TabIndex = 34;
            // 
            // _grid
            // 
            this._grid.AllowUserToDeleteRows = false;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(243)))), ((int)(((byte)(255)))));
            this._grid.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            this._grid.AutoSizeRowsMode = System.Windows.Forms.DataGridViewAutoSizeRowsMode.AllCells;
            this._grid.BackgroundColor = System.Drawing.Color.White;
            this._grid.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Single;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(243)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this._grid.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            this._grid.ColumnHeadersHeight = 32;
            this._grid.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this._grid.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this._col_NameAtributes,
            this._col_ValueData});
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            dataGridViewCellStyle3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(48)))), ((int)(((byte)(48)))));
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this._grid.DefaultCellStyle = dataGridViewCellStyle3;
            this._grid.Dock = System.Windows.Forms.DockStyle.Fill;
            this._grid.EnableHeadersVisualStyles = false;
            this._grid.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this._grid.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(80)))), ((int)(((byte)(160)))), ((int)(((byte)(255)))));
            this._grid.Location = new System.Drawing.Point(3, 169);
            this._grid.Name = "_grid";
            dataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle4.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(243)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle4.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            dataGridViewCellStyle4.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(48)))), ((int)(((byte)(48)))));
            dataGridViewCellStyle4.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(80)))), ((int)(((byte)(160)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle4.SelectionForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle4.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this._grid.RowHeadersDefaultCellStyle = dataGridViewCellStyle4;
            dataGridViewCellStyle5.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle5.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this._grid.RowsDefaultCellStyle = dataGridViewCellStyle5;
            this._grid.RowTemplate.Height = 25;
            this._grid.SelectedIndex = -1;
            this._grid.Size = new System.Drawing.Size(806, 216);
            this._grid.StripeOddColor = System.Drawing.Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(243)))), ((int)(((byte)(255)))));
            this._grid.TabIndex = 32;
            this._grid.CellEndEdit += new System.Windows.Forms.DataGridViewCellEventHandler(this._grid_CellEndEdit);
            this._grid.EditingControlShowing += new System.Windows.Forms.DataGridViewEditingControlShowingEventHandler(this._grid_EditingControlShowing);
            // 
            // _col_NameAtributes
            // 
            this._col_NameAtributes.HeaderText = "Tên dữ liệu";
            this._col_NameAtributes.Name = "_col_NameAtributes";
            this._col_NameAtributes.Width = 250;
            // 
            // _col_ValueData
            // 
            this._col_ValueData.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this._col_ValueData.HeaderText = "Dữ liệu";
            this._col_ValueData.Name = "_col_ValueData";
            // 
            // _btClose
            // 
            this._btClose.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this._btClose.ButtonType = global::Controls.Controls.ButtonType.Close;
            this._btClose.Cursor = System.Windows.Forms.Cursors.Hand;
            this._btClose.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(80)))), ((int)(((byte)(80)))));
            this._btClose.FillColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(80)))), ((int)(((byte)(80)))));
            this._btClose.FillHoverColor = System.Drawing.Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(115)))), ((int)(((byte)(115)))));
            this._btClose.FillPressColor = System.Drawing.Color.FromArgb(((int)(((byte)(184)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this._btClose.FillSelectedColor = System.Drawing.Color.FromArgb(((int)(((byte)(184)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this._btClose.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this._btClose.LightColor = System.Drawing.Color.FromArgb(((int)(((byte)(253)))), ((int)(((byte)(243)))), ((int)(((byte)(243)))));
            this._btClose.Location = new System.Drawing.Point(736, 532);
            this._btClose.MinimumSize = new System.Drawing.Size(1, 1);
            this._btClose.Name = "_btClose";
            this._btClose.Padding = new System.Windows.Forms.Padding(0, 0, 5, 0);
            this._btClose.Radius = 10;
            this._btClose.RectColor = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(80)))), ((int)(((byte)(80)))));
            this._btClose.RectHoverColor = System.Drawing.Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(115)))), ((int)(((byte)(115)))));
            this._btClose.RectPressColor = System.Drawing.Color.FromArgb(((int)(((byte)(184)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this._btClose.RectSelectedColor = System.Drawing.Color.FromArgb(((int)(((byte)(184)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this._btClose.Size = new System.Drawing.Size(84, 32);
            this._btClose.Style = Sunny.UI.UIStyle.Custom;
            this._btClose.Symbol = 361453;
            this._btClose.TabIndex = 36;
            this._btClose.Text = "Đón&g";
            this._btClose.TipsFont = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this._btClose.Click += new System.EventHandler(this._btClose_Click);
            // 
            // _lb_report
            // 
            this._lb_report.AutoSize = true;
            this._lb_report.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this._lb_report.Location = new System.Drawing.Point(12, 551);
            this._lb_report.Name = "_lb_report";
            this._lb_report.Size = new System.Drawing.Size(0, 16);
            this._lb_report.TabIndex = 35;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.DarkOrange;
            this.label1.Location = new System.Drawing.Point(12, 476);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(312, 18);
            this.label1.TabIndex = 33;
            this.label1.Text = "Chú ý: File Excel cần lưu với định dạng là *.xlsx";
            // 
            // panel1
            // 
            this.panel1.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.panel1.Controls.Add(this._btRun);
            this.panel1.Controls.Add(this._btSelectFileExcel);
            this.panel1.Controls.Add(this._btSelectFileWord);
            this.panel1.Controls.Add(this._label2);
            this.panel1.Controls.Add(this._label1);
            this.panel1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.panel1.Location = new System.Drawing.Point(12, 500);
            this.panel1.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.panel1.MinimumSize = new System.Drawing.Size(1, 1);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(806, 62);
            this.panel1.TabIndex = 38;
            this.panel1.Text = null;
            this.panel1.TextAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // _btRun
            // 
            this._btRun.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this._btRun.ButtonType = global::Controls.Controls.ButtonType.Play;
            this._btRun.Cursor = System.Windows.Forms.Cursors.Hand;
            this._btRun.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(110)))), ((int)(((byte)(190)))), ((int)(((byte)(40)))));
            this._btRun.FillColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(110)))), ((int)(((byte)(190)))), ((int)(((byte)(40)))));
            this._btRun.FillHoverColor = System.Drawing.Color.FromArgb(((int)(((byte)(139)))), ((int)(((byte)(203)))), ((int)(((byte)(83)))));
            this._btRun.FillPressColor = System.Drawing.Color.FromArgb(((int)(((byte)(88)))), ((int)(((byte)(152)))), ((int)(((byte)(32)))));
            this._btRun.FillSelectedColor = System.Drawing.Color.FromArgb(((int)(((byte)(88)))), ((int)(((byte)(152)))), ((int)(((byte)(32)))));
            this._btRun.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this._btRun.LightColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(251)))), ((int)(((byte)(241)))));
            this._btRun.Location = new System.Drawing.Point(692, 15);
            this._btRun.MinimumSize = new System.Drawing.Size(1, 1);
            this._btRun.Name = "_btRun";
            this._btRun.Padding = new System.Windows.Forms.Padding(0, 0, 5, 0);
            this._btRun.Radius = 10;
            this._btRun.RectColor = System.Drawing.Color.FromArgb(((int)(((byte)(110)))), ((int)(((byte)(190)))), ((int)(((byte)(40)))));
            this._btRun.RectHoverColor = System.Drawing.Color.FromArgb(((int)(((byte)(139)))), ((int)(((byte)(203)))), ((int)(((byte)(83)))));
            this._btRun.RectPressColor = System.Drawing.Color.FromArgb(((int)(((byte)(88)))), ((int)(((byte)(152)))), ((int)(((byte)(32)))));
            this._btRun.RectSelectedColor = System.Drawing.Color.FromArgb(((int)(((byte)(88)))), ((int)(((byte)(152)))), ((int)(((byte)(32)))));
            this._btRun.Size = new System.Drawing.Size(101, 32);
            this._btRun.Style = Sunny.UI.UIStyle.Custom;
            this._btRun.Symbol = 61515;
            this._btRun.SymbolColor = System.Drawing.Color.RoyalBlue;
            this._btRun.TabIndex = 4;
            this._btRun.Text = "Bắt đầu";
            this._btRun.TipsFont = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this._btRun.Click += new System.EventHandler(this._btRun_Click);
            // 
            // _btSelectFileExcel
            // 
            this._btSelectFileExcel.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this._btSelectFileExcel.ButtonType = global::Controls.Controls.ButtonType.Excel;
            this._btSelectFileExcel.Cursor = System.Windows.Forms.Cursors.Hand;
            this._btSelectFileExcel.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this._btSelectFileExcel.Location = new System.Drawing.Point(340, 15);
            this._btSelectFileExcel.MinimumSize = new System.Drawing.Size(1, 1);
            this._btSelectFileExcel.Name = "_btSelectFileExcel";
            this._btSelectFileExcel.Padding = new System.Windows.Forms.Padding(0, 0, 5, 0);
            this._btSelectFileExcel.Radius = 10;
            this._btSelectFileExcel.Size = new System.Drawing.Size(135, 32);
            this._btSelectFileExcel.Style = Sunny.UI.UIStyle.Custom;
            this._btSelectFileExcel.Symbol = 361891;
            this._btSelectFileExcel.SymbolColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(153)))), ((int)(((byte)(51)))));
            this._btSelectFileExcel.TabIndex = 3;
            this._btSelectFileExcel.Text = "Chọn file excel";
            this._btSelectFileExcel.TipsFont = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this._btSelectFileExcel.Click += new System.EventHandler(this._btSelectFileExcel_Click);
            // 
            // _btSelectFileWord
            // 
            this._btSelectFileWord.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this._btSelectFileWord.ButtonType = global::Controls.Controls.ButtonType.Word;
            this._btSelectFileWord.Cursor = System.Windows.Forms.Cursors.Hand;
            this._btSelectFileWord.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this._btSelectFileWord.Location = new System.Drawing.Point(489, 15);
            this._btSelectFileWord.MinimumSize = new System.Drawing.Size(1, 1);
            this._btSelectFileWord.Name = "_btSelectFileWord";
            this._btSelectFileWord.Padding = new System.Windows.Forms.Padding(0, 0, 5, 0);
            this._btSelectFileWord.Radius = 10;
            this._btSelectFileWord.Size = new System.Drawing.Size(177, 32);
            this._btSelectFileWord.Style = Sunny.UI.UIStyle.Custom;
            this._btSelectFileWord.Symbol = 361890;
            this._btSelectFileWord.SymbolColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(153)))), ((int)(((byte)(51)))));
            this._btSelectFileWord.TabIndex = 2;
            this._btSelectFileWord.Text = "Chọn file word  mẫu";
            this._btSelectFileWord.TipsFont = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this._btSelectFileWord.Click += new System.EventHandler(this._btSelectFileWord_Click);
            // 
            // _label2
            // 
            this._label2.AutoSize = true;
            this._label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this._label2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(48)))), ((int)(((byte)(48)))));
            this._label2.Location = new System.Drawing.Point(6, 28);
            this._label2.Name = "_label2";
            this._label2.Size = new System.Drawing.Size(331, 18);
            this._label2.TabIndex = 0;
            this._label2.Text = "Có thể tự chọn riêng file word và excel để trộn thư";
            // 
            // _label1
            // 
            this._label1.AutoSize = true;
            this._label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this._label1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(48)))), ((int)(((byte)(48)))));
            this._label1.Location = new System.Drawing.Point(7, 8);
            this._label1.Name = "_label1";
            this._label1.Size = new System.Drawing.Size(88, 18);
            this._label1.TabIndex = 0;
            this._label1.Text = "Hướng dẫn: ";
            // 
            // _btStopLoading
            // 
            this._btStopLoading.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this._btStopLoading.ButtonType = global::Controls.Controls.ButtonType.Stop;
            this._btStopLoading.Cursor = System.Windows.Forms.Cursors.Hand;
            this._btStopLoading.Enabled = false;
            this._btStopLoading.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this._btStopLoading.Location = new System.Drawing.Point(645, 532);
            this._btStopLoading.MinimumSize = new System.Drawing.Size(1, 1);
            this._btStopLoading.Name = "_btStopLoading";
            this._btStopLoading.Padding = new System.Windows.Forms.Padding(0, 0, 5, 0);
            this._btStopLoading.Radius = 10;
            this._btStopLoading.Size = new System.Drawing.Size(85, 32);
            this._btStopLoading.Style = Sunny.UI.UIStyle.Custom;
            this._btStopLoading.Symbol = 561297;
            this._btStopLoading.SymbolColor = System.Drawing.Color.FromArgb(((int)(((byte)(204)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this._btStopLoading.TabIndex = 39;
            this._btStopLoading.Text = "Dừng";
            this._btStopLoading.TipsFont = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this._btStopLoading.Click += new System.EventHandler(this._btStopLoading_Click);
            // 
            // _btSetting
            // 
            this._btSetting.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this._btSetting.ButtonType = global::Controls.Controls.ButtonType.Setting;
            this._btSetting.Cursor = System.Windows.Forms.Cursors.Hand;
            this._btSetting.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this._btSetting.Location = new System.Drawing.Point(11, 535);
            this._btSetting.MinimumSize = new System.Drawing.Size(1, 1);
            this._btSetting.Name = "_btSetting";
            this._btSetting.Padding = new System.Windows.Forms.Padding(0, 0, 5, 0);
            this._btSetting.Radius = 10;
            this._btSetting.Size = new System.Drawing.Size(169, 32);
            this._btSetting.Style = Sunny.UI.UIStyle.Custom;
            this._btSetting.Symbol = 559576;
            this._btSetting.SymbolColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(153)))), ((int)(((byte)(51)))));
            this._btSetting.SymbolHoverColor = System.Drawing.Color.IndianRed;
            this._btSetting.TabIndex = 40;
            this._btSetting.Text = "Cấu hình trộn thư";
            this._btSetting.TipsFont = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this._btSetting.Click += new System.EventHandler(this._btSetting_Click);
            // 
            // _bt_huongdan
            // 
            this._bt_huongdan.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this._bt_huongdan.ButtonType = global::Controls.Controls.ButtonType.Help;
            this._bt_huongdan.Cursor = System.Windows.Forms.Cursors.Hand;
            this._bt_huongdan.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this._bt_huongdan.Location = new System.Drawing.Point(190, 535);
            this._bt_huongdan.MinimumSize = new System.Drawing.Size(1, 1);
            this._bt_huongdan.Name = "_bt_huongdan";
            this._bt_huongdan.Padding = new System.Windows.Forms.Padding(0, 0, 5, 0);
            this._bt_huongdan.Radius = 10;
            this._bt_huongdan.Size = new System.Drawing.Size(169, 32);
            this._bt_huongdan.Style = Sunny.UI.UIStyle.Custom;
            this._bt_huongdan.Symbol = 557542;
            this._bt_huongdan.SymbolColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(153)))), ((int)(((byte)(51)))));
            this._bt_huongdan.TabIndex = 40;
            this._bt_huongdan.Text = "Hướng dẫn";
            this._bt_huongdan.TipsFont = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this._bt_huongdan.Click += new System.EventHandler(this._bt_huongdan_Click);
            // 
            // tableLayoutPanel1
            // 
            this.tableLayoutPanel1.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.tableLayoutPanel1.ColumnCount = 1;
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel1.Controls.Add(this._groupBox, 0, 0);
            this.tableLayoutPanel1.Controls.Add(this._grid, 0, 1);
            this.tableLayoutPanel1.Location = new System.Drawing.Point(9, 45);
            this.tableLayoutPanel1.Name = "tableLayoutPanel1";
            this.tableLayoutPanel1.RowCount = 2;
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 30F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 40F));
            this.tableLayoutPanel1.Size = new System.Drawing.Size(812, 388);
            this.tableLayoutPanel1.TabIndex = 41;
            // 
            // F_Utility_Letter
            // 
            // Scale theo DPI màn hình (trước đây None: không scale). Ở 100% hệ số = 1, không đổi gì.
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.ClientSize = new System.Drawing.Size(832, 576);
            this.Controls.Add(this.tableLayoutPanel1);
            this.Controls.Add(this._btSetting);
            this.Controls.Add(this._btStopLoading);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this._btClose);
            this.Controls.Add(this._lb_report);
            this.Controls.Add(this.label1);
            this.Controls.Add(this._bt_huongdan);
            this.Name = "F_Utility_Letter";
            this.Text = "Tạo mẫu biểu theo lô";
            this.ZoomScaleRect = new System.Drawing.Rectangle(15, 15, 832, 576);
            this.Load += new System.EventHandler(this.F_Utility_Letter_Load);
            ((System.ComponentModel.ISupportInitialize)(this._grid)).EndInit();
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.tableLayoutPanel1.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

    }
}
