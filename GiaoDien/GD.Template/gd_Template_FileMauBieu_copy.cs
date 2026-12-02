using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using Controls.Controls;
using Controls.Forms;
using Models.Enums;
using Models.Interfaces.Template;
using Models.Models.Core;
using Models.Models.Template;
using Models.ResourceFiles.Messages;
using Sunny.UI;

namespace GD.Template;

public class gd_Template_FileMauBieu_copy : BaseForm
{
    public delegate void CopySuccess();

    private int _nextPosition;

    private Guid _forFolderId;

    private ITemplateFolderService _templateFolderService;

    private ITemplateCategoryService _templateCategoryService;

    private ITemplateDocumentService _templateDocumentService;

    public CopySuccess CopySuccessHandler;

    private IContainer components;

    private Button_5491 _btClose;

    private ComboBox_5491 _cbCategories;

    private ComboBox_5491 _cbFolders;

    private ComboBox_5491 _cbGroups;

    private Grid5491 _grid;

    private Button_5491 _btSelect;

    private Button_5491 _btSelectAll;

    private DataGridViewCheckBoxColumn _col_select;

    private DataGridViewTextBoxColumn _col_Title;

    public gd_Template_FileMauBieu_copy(ITemplateCategoryService templateCategoryService, ITemplateFolderService templateFolderService, ITemplateDocumentService templateDocumentService)
    {
        InitializeComponent();
        _templateFolderService = templateFolderService;
        _templateCategoryService = templateCategoryService;
        _templateDocumentService = templateDocumentService;
    }

    public void Init(Guid forFolderId, int nextPosition)
    {
        _forFolderId = forFolderId;
        _nextPosition = nextPosition;
    }

    private void f_template_document_copy_Load(object sender, EventArgs e)
    {
        List<TemplateGroupListItemModel> groups = _templateCategoryService.GetGroups(FormCore.User);
        _cbGroups.AddOptional();
        _cbGroups.SetItems(groups, "Title");
        _cbGroups.SelectedIndex = 0;
    }

    private void _cbGroup_SelectedIndexChanged(object sender, EventArgs e)
    {
        _cbCategories.ClearItems();
        _cbCategories.AddOptional();
        TemplateGroupListItemModel selected = _cbGroups.GetSelected<TemplateGroupListItemModel>();
        if (selected != null)
        {
            _cbCategories.SetItems(_templateCategoryService.GetCategories(FormCore.User, selected.Id), "Title");
        }
        _cbCategories.SelectedIndex = 0;
    }

    private void _cbCategories_SelectedIndexChanged(object sender, EventArgs e)
    {
        _cbFolders.ClearItems();
        _cbFolders.AddOptional();
        CategoryListItemModel selected = _cbCategories.GetSelected<CategoryListItemModel>();
        if (selected != null)
        {
            List<FolderListItemModel> folders = _templateFolderService.GetFolders(FormCore.User, selected.Id);
            _cbFolders.SetItems(folders, "Title");
        }
        _cbFolders.SelectedIndex = 0;
    }

    private void _cbFolders_SelectedIndexChanged(object sender, EventArgs e)
    {
        LoadData();
    }

    private void _btSelectAll_Click(object sender, EventArgs e)
    {
        bool flag = true;
        foreach (DataGridViewRow item in (IEnumerable)_grid.Rows)
        {
            object value = item.Cells[_col_select.Index].Value;
            if (value == null || !(bool)value)
            {
                flag = false;
                break;
            }
        }
        foreach (DataGridViewRow item2 in (IEnumerable)_grid.Rows)
        {
            item2.Cells[_col_select.Index].Value = !flag;
        }
    }

    private void _btSelect_Click(object sender, EventArgs e)
    {
        _grid.EndEdit();
        List<Guid> list = new List<Guid>();
        foreach (DataGridViewRow item in (IEnumerable)_grid.Rows)
        {
            if ((bool)item.Cells[_col_select.Index].Value)
            {
                list.Add(((DocumentListItemModel)item.Tag).Id);
            }
        }
        if (list.Count > 0)
        {
            ResponseModel responseModel = _templateDocumentService.CopyDocumentToFolder(FormCore.User, _forFolderId, list, _nextPosition);
            if (responseModel.Status != Status.Success)
            {
                this.ShowWarningTip(responseModel.Message);
                return;
            }
            CopySuccessHandler?.Invoke();
            this.ShowSuccessTip(Res_Messages.UpdateSuccess);
            Close();
        }
        else
        {
            this.ShowErrorDialog(Res_Warning.ErrorTitle, Res_Messages.NoDataSelected, UIStyle.Red, true, 3000);
        }
    }

    private void _btClose_Click(object sender, EventArgs e)
    {
        Close();
    }

    private void LoadData()
    {
        _grid.ClearRows();
        FolderListItemModel selected = _cbFolders.GetSelected<FolderListItemModel>();
        if (selected == null)
        {
            return;
        }
        foreach (DocumentListItemModel templateDocument in _templateDocumentService.GetTemplateDocuments(FormCore.User, selected.Id))
        {
            DataGridViewRow dataGridViewRow = _grid.AddRow(templateDocument);
            dataGridViewRow.Cells[_col_select.Index].Value = true;
            dataGridViewRow.Cells[_col_Title.Index].Value = templateDocument.Title;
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
        System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(GD.Template.gd_Template_FileMauBieu_copy));
        System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle = new System.Windows.Forms.DataGridViewCellStyle();
        System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
        this._btClose = new Controls.Controls.Button_5491();
        this._cbCategories = new Controls.Controls.ComboBox_5491();
        this._cbFolders = new Controls.Controls.ComboBox_5491();
        this._cbGroups = new Controls.Controls.ComboBox_5491();
        this._grid = new Controls.Controls.Grid5491();
        this._col_select = new System.Windows.Forms.DataGridViewCheckBoxColumn();
        this._col_Title = new System.Windows.Forms.DataGridViewTextBoxColumn();
        this._btSelect = new Controls.Controls.Button_5491();
        this._btSelectAll = new Controls.Controls.Button_5491();
        ((System.ComponentModel.ISupportInitialize)this._grid).BeginInit();
        base.SuspendLayout();
        this._btClose.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
        this._btClose.ButtonType = global::Controls.Controls.ButtonType.Close;
        this._btClose.DialogResult = System.Windows.Forms.DialogResult.Cancel;
        this._btClose.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
        this._btClose.Text = "Đón&g";
        this._btClose.Location = new System.Drawing.Point(408, 465);
        this._btClose.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
        this._btClose.Name = "_btClose";
        this._btClose.Size = new System.Drawing.Size(85, 32);
        this._btClose.TabIndex = 5;
        this._btClose.Click += new System.EventHandler(_btClose_Click);
        this._cbCategories.Anchor = System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right | System.Windows.Forms.AnchorStyles.Top;
        //this._cbCategories.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
        this._cbCategories.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
        //this._cbCategories.FormattingEnabled = true;
        this._cbCategories.IsUserChange = false;
        this._cbCategories.Location = new System.Drawing.Point(12, 70);
        this._cbCategories.Name = "_cbCategories";
        this._cbCategories.Optional = "-- Loại hồ sơ --";
        this._cbCategories.Size = new System.Drawing.Size(481, 24);
        this._cbCategories.TabIndex = 1;
        this._cbCategories.SelectedIndexChanged += new System.EventHandler(_cbCategories_SelectedIndexChanged);
        this._cbFolders.Anchor = System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right | System.Windows.Forms.AnchorStyles.Top;
        //this._cbFolders.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
        this._cbFolders.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
       // this._cbFolders.FormattingEnabled = true;
        this._cbFolders.IsUserChange = false;
        this._cbFolders.Location = new System.Drawing.Point(12, 105);
        this._cbFolders.Name = "_cbFolders";
        this._cbFolders.Optional = "-- Biểu mẫu --";
        this._cbFolders.Size = new System.Drawing.Size(481, 24);
        this._cbFolders.TabIndex = 2;
        this._cbFolders.SelectedIndexChanged += new System.EventHandler(_cbFolders_SelectedIndexChanged);
        this._cbGroups.Anchor = System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right | System.Windows.Forms.AnchorStyles.Top;
        //this._cbGroups.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
        this._cbGroups.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
       // this._cbGroups.FormattingEnabled = true;
        this._cbGroups.IsUserChange = false;
        this._cbGroups.Location = new System.Drawing.Point(12, 37);
        this._cbGroups.Name = "_cbGroups";
        this._cbGroups.Optional = "-- Tab Menu --";
        this._cbGroups.Size = new System.Drawing.Size(481, 24);
        this._cbGroups.TabIndex = 0;
        this._cbGroups.SelectedIndexChanged += new System.EventHandler(_cbGroup_SelectedIndexChanged);
        this._grid.Anchor = System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right | System.Windows.Forms.AnchorStyles.Top;
        this._grid.AllowUserToAddRows = false;
        this._grid.AllowUserToDeleteRows = false;
        this._grid.AutoSizeRowsMode = System.Windows.Forms.DataGridViewAutoSizeRowsMode.AllCells;
        this._grid.BackgroundColor = System.Drawing.Color.White;
        dataGridViewCellStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
        dataGridViewCellStyle.BackColor = Color.FromArgb(235, 243, 255);
        dataGridViewCellStyle.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
        dataGridViewCellStyle.ForeColor = System.Drawing.SystemColors.WindowText;
        dataGridViewCellStyle.SelectionBackColor = System.Drawing.SystemColors.Highlight;
        dataGridViewCellStyle.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
        dataGridViewCellStyle.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
        this._grid.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle;
        this._grid.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        this._grid.Columns.AddRange(this._col_select, this._col_Title);
        this._grid.Location = new System.Drawing.Point(13, 145);
        this._grid.MultiSelect = false;
        this._grid.Name = "_grid";
        this._grid.RowHeadersWidth = 20;
        dataGridViewCellStyle2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
        dataGridViewCellStyle2.BackColor = System.Drawing.Color.White;
        this._grid.RowsDefaultCellStyle = dataGridViewCellStyle2;
        this._grid.AlternatingRowsDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(235, 243, 255);
        this._grid.RowTemplate.Height = 25;
        this._grid.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.CellSelect;
        this._grid.Size = new System.Drawing.Size(480, 335);
        this._grid.TabIndex = 3;
        this._col_select.HeaderText = "Chọn";
        this._col_select.Name = "_col_select";
        this._col_select.Resizable = System.Windows.Forms.DataGridViewTriState.True;
        this._col_select.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic;
        this._col_select.Width = 60;
        this._col_Title.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
        this._col_Title.HeaderText = "Tên mẫu biểu";
        this._col_Title.MinimumWidth = 200;
        this._col_Title.Name = "_col_Title";
        this._col_Title.ReadOnly = true;
        this._col_Title.Resizable = System.Windows.Forms.DataGridViewTriState.True;
        this._btSelect.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
        this._btSelect.ButtonType = global::Controls.Controls.ButtonType.Copy;
        this._btSelect.DialogResult = System.Windows.Forms.DialogResult.None;
        this._btSelect.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
        this._btSelect.Text = "&Sao chép";
        this._btSelect.Location = new System.Drawing.Point(283, 465);
        this._btSelect.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
        this._btSelect.Name = "_btSelect";
        this._btSelect.Size = new System.Drawing.Size(117, 32);
        this._btSelect.TabIndex = 4;
        this._btSelect.Click += new System.EventHandler(_btSelect_Click);
        this._btSelectAll.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
        this._btSelectAll.ButtonType = global::Controls.Controls.ButtonType.List;
        this._btSelectAll.DialogResult = System.Windows.Forms.DialogResult.None;
        this._btSelectAll.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
        this._btSelectAll.Text = "&Chọn tất cả";
        this._btSelectAll.Location = new System.Drawing.Point(13, 465);
        this._btSelectAll.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
        this._btSelectAll.Name = "_btSelectAll";
        this._btSelectAll.Size = new System.Drawing.Size(130, 32);
        this._btSelectAll.TabIndex = 4;
        this._btSelectAll.Click += new System.EventHandler(_btSelectAll_Click);
        base.AutoScaleDimensions = new System.Drawing.SizeF(6f, 13f);
        base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        base.CancelButton = this._btClose;
        base.ClientSize = new System.Drawing.Size(506, 511);
        base.Controls.Add(this._grid);
        base.Controls.Add(this._cbGroups);
        base.Controls.Add(this._cbFolders);
        base.Controls.Add(this._cbCategories);
        base.Controls.Add(this._btSelectAll);
        base.Controls.Add(this._btSelect);
        base.Controls.Add(this._btClose);
        base.Name = "f_template_document_copy";
        this.Text = "Sao chép mẫu biểu từ hồ sơ khác";
        base.Load += new System.EventHandler(f_template_document_copy_Load);
        ((System.ComponentModel.ISupportInitialize)this._grid).EndInit();
        base.ResumeLayout(false);
    }
}
