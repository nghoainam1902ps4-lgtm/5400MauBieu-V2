using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using Controls.Controls;
using Controls.Forms;
using Models.Helpers;
using Models.ResourceFiles.Messages;
using Models.ResourceFiles.Profile;
using Sunny.UI;


namespace GD.Hoso;

public class gd_Timkiem_Hoso_datao : BaseForm
{
    private string _docFolderPath;

    private IContainer components;

    private LabelMB _label1;

    private UITextBox _txtSearch;

    private Grid5491 _grid;

    private Button_5491 _btShowAll;

    private Button_5491 _btDelete;

    private UISymbolButton _btMove;

    private Button_5491 _btOpen;

    private Button_5491 _btSearch;

    private Button_5491 _bt_Close;

    private Button_5491 _btOpenFolder;

    private DataGridViewTextBoxColumn _col_FileName;

    private DataGridViewTextBoxColumn colUpdatedDate;

    private DataGridViewTextBoxColumn _col_CreatedTime;

    public gd_Timkiem_Hoso_datao(string docFolderPath)
    {
        InitializeComponent();
        _docFolderPath = docFolderPath;
    }

    private void f_search_profile_profile_created_Load(object sender, EventArgs e)
    {
        LoadAllDocuments();
        _grid.ApplyModernStyle();
    }

    private void _btSearch_Click(object sender, EventArgs e)
    {
        LoadAllDocuments(_txtSearch.Text);
    }

    private void _btShowAll_Click(object sender, EventArgs e)
    {
        LoadAllDocuments();
        this.ShowSuccessTip(Res_Messages.Complete);
    }

    private void _btDelete_Click(object sender, EventArgs e)
    {
        List<DataGridViewCell> source = _grid.SelectedCells.Cast<DataGridViewCell>().ToList();
        List<DataGridViewRow> source2 = _grid.SelectedRows.Cast<DataGridViewRow>().ToList();
        List<int> list = source.Select((DataGridViewCell q) => q.RowIndex).ToList();
        list.AddRange(source2.Select((DataGridViewRow q) => q.Index).ToList());
        list = list.Distinct().ToList();
        if (list.Count <= 0)
        {
            //ShowMessage(ProfileRes.MustSelectFileDelete);
            this.ShowWarningDialog("Lưu ý",ProfileRes.MustSelectFileDelete,UIStyle.Orange,false,3000);
        }
        else
        {
            //if (ShowConfirm(ProfileRes.ConfirmDelete) != DialogResult.Yes)
            if (!this.ShowAskDialog(Res_Warning.ConfirmTitle, ProfileRes.ConfirmDelete, UIStyle.Orange, false))
            {
                return;
            }
            int num = 0;
            foreach (int item in list)
            {
                string text = _grid.Rows[item].Tag as string;
                if (string.IsNullOrEmpty(text))
                {
                    continue;
                }
                if (File.Exists(text))
                {
                    try
                    {
                        File.Delete(text);
                        num++;
                    }
                    catch
                    {
                    }
                }
                else
                {
                    ShowMessage(ProfileRes.DocumentNotFound);
                }
            }
            if (num > 1)
            {
                //ShowMessage();
                this.ShowSuccessDialog("Thành công", $"Đã xóa {num} file thành công, {list.Count - num} file không thành công!", UIStyle.Green, true, 3000);
            }
            LoadAllDocuments();
        }
    }

    private void _btMove_Click(object sender, EventArgs e)
    {
        List<DataGridViewCell> source = _grid.SelectedCells.Cast<DataGridViewCell>().ToList();
        List<DataGridViewRow> source2 = _grid.SelectedRows.Cast<DataGridViewRow>().ToList();
        List<int> list = source.Select((DataGridViewCell q) => q.RowIndex).ToList();
        list.AddRange(source2.Select((DataGridViewRow q) => q.Index).ToList());
        list = list.Distinct().ToList();
        if (list.Count <= 0)
        {
            ShowMessage(ProfileRes.MustFileToMove);
            return;
        }
        DirectoryInfo directoryInfo = new DirectoryInfo(_docFolderPath);
        FolderBrowserDialog folderBrowserDialog = new FolderBrowserDialog
        {
            SelectedPath = directoryInfo.FullName,
            ShowNewFolderButton = true
        };
        if (folderBrowserDialog.ShowDialog() != DialogResult.OK)
        {
            return;
        }
        foreach (int item in list)
        {
            string text = _grid.Rows[item].Tag as string;
            if (!string.IsNullOrEmpty(text))
            {
                FileInfo fileInfo = new FileInfo(text);
                if (fileInfo.Exists)
                {
                    fileInfo.MoveTo(folderBrowserDialog.SelectedPath + "\\" + fileInfo.Name);
                }
                else
                {
                    ShowMessage(ProfileRes.DocumentNotFound);
                }
            }
        }
        LoadAllDocuments();
    }

    private void _btOpen_Click(object sender, EventArgs e)
    {
        OpenFile();
    }

    private void _grid_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
    {
        OpenFile();
    }

    private void LoadAllDocuments(string fileName = "")
    {
        fileName = StringHelper.MakeAlias(fileName, removeSpecialChar: true, KeepUpper: false, KeepSpace: true);
        DirectoryInfo directoryInfo = new DirectoryInfo(_docFolderPath);
        if (!directoryInfo.Exists)
        {
            directoryInfo.Create();
        }
        _grid.Rows.Clear();
        _ = new string[5] { ".doc", ".docx", ".pdf", ".xlsx", ".xls" };
        List<FileInfo> list = new List<FileInfo>();
        FileInfo[] files = directoryInfo.GetFiles();
        foreach (FileInfo fileInfo in files)
        {
            if (!fileInfo.Attributes.HasFlag(FileAttributes.Hidden))
            {
                list.Add(fileInfo);
            }
        }
        foreach (FileInfo item in list.OrderByDescending((FileInfo m) => m.CreationTime))
        {
            if (fileName == "" || (fileName != "" && item.Name.ToLower().Contains(fileName)))
            {
                DataGridViewRow dataGridViewRow = _grid.AddRow(item.FullName);
                dataGridViewRow.Cells[_col_FileName.Index].Value = item.Name;
                dataGridViewRow.Cells[colUpdatedDate.Index].Value = item.LastWriteTime.ToString("dd/MM/yyyy");
                dataGridViewRow.Cells[_col_CreatedTime.Index].Value = item.CreationTime.ToString("dd/MM/yyyy");
            }
        }
        _grid.ClearSelection();
    }

    private void _btOpenFolder_Click(object sender, EventArgs e)
    {
        DirectoryInfo directoryInfo = new DirectoryInfo(_docFolderPath);
        if (!directoryInfo.Exists)
        {
            directoryInfo.Create();
        }
        Process.Start(directoryInfo.FullName);
    }

    private void OpenFile()
    {
        string selectedRow = _grid.GetSelectedRow<string>();
        if (selectedRow == null)
        {
            ShowMessage(ProfileRes.MustSelectFile);
        }
        else if (File.Exists(selectedRow))
        {
            Process.Start(selectedRow);
        }
        else
        {
            ShowMessage(ProfileRes.DocumentNotFound);
        }
    }

    private void _bt_Close_Click(object sender, EventArgs e)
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle5 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle6 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle7 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
            this._btSearch = new Controls.Controls.Button_5491();
        this._bt_Close = new Controls.Controls.Button_5491();
        this._btOpenFolder = new Controls.Controls.Button_5491();
            this._btOpen = new Controls.Controls.Button_5491();
        this._btMove = new Sunny.UI.UISymbolButton();
            this._btDelete = new Controls.Controls.Button_5491();
            this._btShowAll = new Controls.Controls.Button_5491();
            this._grid = new Controls.Controls.Grid5491();
            this._col_FileName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colUpdatedDate = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this._col_CreatedTime = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this._txtSearch = new Sunny.UI.UITextBox();
            this._label1 = new Controls.Controls.LabelMB();
            ((System.ComponentModel.ISupportInitialize)(this._grid)).BeginInit();
            this.SuspendLayout();
            // 
            // _btSearch
            // 
            this._btSearch.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this._btSearch.Cursor = System.Windows.Forms.Cursors.Hand;
            this._btSearch.ButtonType = global::Controls.Controls.ButtonType.Search;
            this._btSearch.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this._btSearch.Location = new System.Drawing.Point(794, 58);
            this._btSearch.MinimumSize = new System.Drawing.Size(1, 1);
            this._btSearch.Name = "_btSearch";
            this._btSearch.Radius = 10;
            this._btSearch.Size = new System.Drawing.Size(101, 28);
            this._btSearch.TabIndex = 8;
            this._btSearch.Text = "&Tìm kiếm";
            this._btSearch.TipsFont = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this._btSearch.Click += new System.EventHandler(this._btSearch_Click);
            // 
            // _bt_Close
            // 
            this._bt_Close.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this._bt_Close.Cursor = System.Windows.Forms.Cursors.Hand;
            this._bt_Close.ButtonType = global::Controls.Controls.ButtonType.Close;
        this._bt_Close.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this._bt_Close.FillSelectedColor = System.Drawing.Color.FromArgb(((int)(((byte)(184)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this._bt_Close.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this._bt_Close.Location = new System.Drawing.Point(812, 531);
            this._bt_Close.MinimumSize = new System.Drawing.Size(1, 1);
            this._bt_Close.Name = "_bt_Close";
            this._bt_Close.Padding = new System.Windows.Forms.Padding(0, 0, 5, 0);
            this._bt_Close.Size = new System.Drawing.Size(83, 32);
            this._bt_Close.TabIndex = 7;
            this._bt_Close.Text = "Đón&g";
            this._bt_Close.TipsFont = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this._bt_Close.Click += new System.EventHandler(this._bt_Close_Click);
            // 
            // _btOpenFolder
            // 
            this._btOpenFolder.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this._btOpenFolder.Cursor = System.Windows.Forms.Cursors.Hand;
            this._btOpenFolder.ButtonType = global::Controls.Controls.ButtonType.OpenFolder;
            this._btOpenFolder.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this._btOpenFolder.Location = new System.Drawing.Point(580, 531);
            this._btOpenFolder.MinimumSize = new System.Drawing.Size(1, 1);
            this._btOpenFolder.Name = "_btOpenFolder";
            this._btOpenFolder.Padding = new System.Windows.Forms.Padding(0, 0, 5, 0);
            this._btOpenFolder.Radius = 10;
            this._btOpenFolder.Size = new System.Drawing.Size(130, 32);
            this._btOpenFolder.TabIndex = 9;
            this._btOpenFolder.Text = "&Mở thư mục";
            this._btOpenFolder.TipsFont = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this._btOpenFolder.Click += new System.EventHandler(this._btOpenFolder_Click);
            // 
            // _btOpen
            // 
            this._btOpen.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this._btOpen.Cursor = System.Windows.Forms.Cursors.Hand;
            this._btOpen.ButtonType = global::Controls.Controls.ButtonType.Visibility;
        this._btOpen.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this._btOpen.Location = new System.Drawing.Point(713, 531);
            this._btOpen.MinimumSize = new System.Drawing.Size(1, 1);
            this._btOpen.Name = "_btOpen";
            this._btOpen.Padding = new System.Windows.Forms.Padding(0, 0, 5, 0);
            this._btOpen.Radius = 10;
            this._btOpen.Size = new System.Drawing.Size(93, 32);
            this._btOpen.Symbol = 558391;
            this._btOpen.SymbolColor = System.Drawing.Color.ForestGreen;
            this._btOpen.TabIndex = 7;
            this._btOpen.Text = "&Mở file";
            this._btOpen.TipsFont = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this._btOpen.Click += new System.EventHandler(this._btOpen_Click);
            // 
            // _btMove
            // 
            this._btMove.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this._btMove.Cursor = System.Windows.Forms.Cursors.Hand;
            this._btMove.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this._btMove.Location = new System.Drawing.Point(229, 531);
            this._btMove.MinimumSize = new System.Drawing.Size(1, 1);
            this._btMove.Name = "_btMove";
            this._btMove.Padding = new System.Windows.Forms.Padding(0, 0, 5, 0);
            this._btMove.Radius = 10;
            this._btMove.Size = new System.Drawing.Size(117, 32);
            this._btMove.Symbol = 559245;
            this._btMove.SymbolColor = System.Drawing.Color.Khaki;
            this._btMove.TabIndex = 6;
            this._btMove.Text = "Di chuyển";
            this._btMove.TipsFont = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this._btMove.Click += new System.EventHandler(this._btMove_Click);
            // 
            // _btDelete
            // 
            this._btDelete.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this._btDelete.ButtonType = global::Controls.Controls.ButtonType.Delete;
            this._btDelete.Cursor = System.Windows.Forms.Cursors.Hand;
            this._btDelete.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(150)))), ((int)(((byte)(136)))));
            this._btDelete.FillColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(150)))), ((int)(((byte)(136)))));
            this._btDelete.FillHoverColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(171)))), ((int)(((byte)(160)))));
            this._btDelete.FillPressColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(120)))), ((int)(((byte)(109)))));
            this._btDelete.FillSelectedColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(120)))), ((int)(((byte)(109)))));
            this._btDelete.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this._btDelete.LightColor = System.Drawing.Color.FromArgb(((int)(((byte)(238)))), ((int)(((byte)(248)))), ((int)(((byte)(248)))));
            this._btDelete.Location = new System.Drawing.Point(144, 531);
            this._btDelete.MinimumSize = new System.Drawing.Size(1, 1);
            this._btDelete.Name = "_btDelete";
            this._btDelete.Padding = new System.Windows.Forms.Padding(0, 0, 5, 0);
            this._btDelete.Radius = 10;
            this._btDelete.RectColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(150)))), ((int)(((byte)(136)))));
            this._btDelete.RectHoverColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(171)))), ((int)(((byte)(160)))));
            this._btDelete.RectPressColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(120)))), ((int)(((byte)(109)))));
            this._btDelete.RectSelectedColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(120)))), ((int)(((byte)(109)))));
            this._btDelete.Size = new System.Drawing.Size(79, 32);
            this._btDelete.Style = Sunny.UI.UIStyle.Custom;
            this._btDelete.Symbol = 361944;
            this._btDelete.SymbolColor = System.Drawing.Color.Firebrick;
            this._btDelete.TabIndex = 5;
            this._btDelete.Text = "&Xóa";
            this._btDelete.TipsFont = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this._btDelete.Click += new System.EventHandler(this._btDelete_Click);
            // 
            // _btShowAll
            // 
            this._btShowAll.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this._btShowAll.ButtonType = global::Controls.Controls.ButtonType.List;
            this._btShowAll.Cursor = System.Windows.Forms.Cursors.Hand;
            this._btShowAll.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this._btShowAll.Location = new System.Drawing.Point(12, 531);
            this._btShowAll.MinimumSize = new System.Drawing.Size(1, 1);
            this._btShowAll.Name = "_btShowAll";
            this._btShowAll.Padding = new System.Windows.Forms.Padding(0, 0, 5, 0);
            this._btShowAll.Radius = 10;
            this._btShowAll.Size = new System.Drawing.Size(126, 32);
            this._btShowAll.Style = Sunny.UI.UIStyle.Custom;
            this._btShowAll.SymbolColor = Color.FromArgb(171, 46, 59);
            this._btShowAll.SymbolHoverColor = Color.White;
            this._btShowAll.TabIndex = 4;
            this._btShowAll.Text = "&Hiển thị hết";
            this._btShowAll.TipsFont = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this._btShowAll.Click += new System.EventHandler(this._btShowAll_Click);
            // 
            // _grid
            // 
            this._grid.AllowUserToAddRows = false;
            this._grid.AllowUserToDeleteRows = false;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(243)))), ((int)(((byte)(255)))));
            this._grid.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            this._grid.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this._grid.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this._grid.AutoSizeRowsMode = System.Windows.Forms.DataGridViewAutoSizeRowsMode.AllCells;
            this._grid.BackgroundColor = System.Drawing.Color.White;
            this._grid.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Single;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle2.BackColor = Color.FromArgb(235, 243, 255); // Màu xanh nhạt
        dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this._grid.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            this._grid.ColumnHeadersHeight = 32;
            this._grid.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this._grid.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this._col_FileName,
            this.colUpdatedDate,
            this._col_CreatedTime});
            dataGridViewCellStyle5.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle5.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle5.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            dataGridViewCellStyle5.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(48)))), ((int)(((byte)(48)))));
            dataGridViewCellStyle5.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle5.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle5.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this._grid.DefaultCellStyle = dataGridViewCellStyle5;
            this._grid.EnableHeadersVisualStyles = false;
            this._grid.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this._grid.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(80)))), ((int)(((byte)(160)))), ((int)(((byte)(255)))));
            this._grid.Location = new System.Drawing.Point(12, 92);
            this._grid.Name = "_grid";
            this._grid.ReadOnly = true;
            dataGridViewCellStyle6.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle6.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(243)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle6.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            dataGridViewCellStyle6.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(48)))), ((int)(((byte)(48)))));
            dataGridViewCellStyle6.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(80)))), ((int)(((byte)(160)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle6.SelectionForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle6.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this._grid.RowHeadersDefaultCellStyle = dataGridViewCellStyle6;
            this._grid.RowHeadersVisible = false;
            dataGridViewCellStyle7.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this._grid.RowsDefaultCellStyle = dataGridViewCellStyle7;
            this._grid.RowTemplate.Height = 25;
            this._grid.SelectedIndex = -1;
            this._grid.Size = new System.Drawing.Size(883, 425);
            this._grid.StripeEvenColor = System.Drawing.Color.Empty;
            this._grid.StripeOddColor = System.Drawing.Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(243)))), ((int)(((byte)(255)))));
            this._grid.TabIndex = 3;
            this._grid.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this._grid_CellDoubleClick);
            // 
            // _col_FileName
            // 
            this._col_FileName.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            this._col_FileName.DefaultCellStyle = dataGridViewCellStyle3;
            this._col_FileName.HeaderText = "Tên tài liệu";
            this._col_FileName.MinimumWidth = 630;
            this._col_FileName.Name = "_col_FileName";
            this._col_FileName.ReadOnly = true;
            // 
            // colUpdatedDate
            // 
            this.colUpdatedDate.HeaderText = "Ngày sửa đổi";
            this.colUpdatedDate.MinimumWidth = 124;
            this.colUpdatedDate.Name = "colUpdatedDate";
            this.colUpdatedDate.ReadOnly = true;
            // 
            // _col_CreatedTime
            // 
            dataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            this._col_CreatedTime.DefaultCellStyle = dataGridViewCellStyle4;
            this._col_CreatedTime.HeaderText = "Ngày tạo";
            this._col_CreatedTime.MinimumWidth = 124;
            this._col_CreatedTime.Name = "_col_CreatedTime";
            this._col_CreatedTime.ReadOnly = true;
            // 
            // _txtSearch
            // 
            this._txtSearch.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this._txtSearch.Cursor = System.Windows.Forms.Cursors.IBeam;
            this._txtSearch.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this._txtSearch.Location = new System.Drawing.Point(12, 60);
            this._txtSearch.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this._txtSearch.MinimumSize = new System.Drawing.Size(1, 16);
            this._txtSearch.Name = "_txtSearch";
            this._txtSearch.Padding = new System.Windows.Forms.Padding(5);
            this._txtSearch.ShowText = false;
            this._txtSearch.Size = new System.Drawing.Size(776, 26);
            this._txtSearch.TabIndex = 1;
            this._txtSearch.TextAlignment = System.Drawing.ContentAlignment.MiddleLeft;
            this._txtSearch.Watermark = "";
            // 
            // _label1
            // 
            this._label1.AutoSize = true;
            this._label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this._label1.Location = new System.Drawing.Point(12, 35);
            this._label1.Name = "_label1";
            this._label1.Size = new System.Drawing.Size(104, 20);
            this._label1.TabIndex = 0;
            this._label1.Text = "Nhập từ khóa";
            // 
            // f_search_profile_profile_created
            // 
            this.AcceptButton = this._btSearch;
            // Scale theo DPI màn hình (trước đây None: không scale). Ở 100% hệ số = 1, không đổi gì.
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.CancelButton = this._bt_Close;
            this.ClientSize = new System.Drawing.Size(907, 575);
            this.Controls.Add(this._btOpenFolder);
            this.Controls.Add(this._btSearch);
            this.Controls.Add(this._bt_Close);
            this.Controls.Add(this._btOpen);
            this.Controls.Add(this._btMove);
            this.Controls.Add(this._btDelete);
            this.Controls.Add(this._btShowAll);
            this.Controls.Add(this._grid);
            this.Controls.Add(this._txtSearch);
            this.Controls.Add(this._label1);
            this.Name = "f_search_profile_profile_created";
            this.Text = "Tìm kiếm hồ sơ đã tạo";
            this.ZoomScaleRect = new System.Drawing.Rectangle(15, 15, 907, 575);
            this.Load += new System.EventHandler(this.f_search_profile_profile_created_Load);
            ((System.ComponentModel.ISupportInitialize)(this._grid)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

    }
}
