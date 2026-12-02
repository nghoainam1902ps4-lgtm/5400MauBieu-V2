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
using Models.Enums;
using Models.Helpers;
using Models.Interfaces.Template;
using Models.Models.Core;
using Models.Models.Template;
using Models.ResourceFiles.Messages;
using Models.ResourceFiles.Template;
using Sunny.UI;

namespace GD.Template;

public class gd_Template_TenDuLieu_manage : BaseForm
{
    private ITemplateFolderService _templateFolderService;

    private ITemplateCategoryService _templateCategoryService;

    private ITemplateAttributeService _templateAttributeService;

    private gd_Template_TenDuLieu_add addForm;

    private gd_Template_TenDuLieu_edit editForm;

    private IContainer components;

    private Button_5491 _btAdd;

    private Button_5491 _btDelete;

    private Button_5491 _btClose;

    private Button_5491 _btEdit;

    private ComboBox_5491 _cbCategories;

    private ComboBox_5491 _cbFolders;

    private ComboBox_5491 _cbGroup;

    private Grid5491 _grid;

    private Button_5491 _btCopy;

    private DataGridViewTextBoxColumn _col_Title;

    private DataGridViewTextBoxColumn _col_DataType;

    private DataGridViewTextBoxColumn _col_Formular;

    private DataGridViewCheckBoxColumn _col_search;

    private DataGridViewCheckBoxColumn _col_Show;

    private DataGridViewTextBoxColumn _col_Position;

    private Button_5491 btnColorAndFont;

    public gd_Template_TenDuLieu_manage(ITemplateCategoryService templateCategoryService, ITemplateFolderService templateFolderService, ITemplateAttributeService templateAttributeService)
    {
        InitializeComponent();
        _templateFolderService = templateFolderService;
        _templateCategoryService = templateCategoryService;
        _templateAttributeService = templateAttributeService;
    }

    private void f_template_attribute_list_Load(object sender, EventArgs e)
    {
        _cbGroup.AddOptional();
        _cbGroup.SetItems(_templateCategoryService.GetGroups(FormCore.User), "Title");
        _cbGroup.SelectedIndex = 0;

    }

    private void _cbGroup_SelectedIndexChanged(object sender, EventArgs e)
    {
        _cbCategories.ClearItems();
        _cbCategories.AddOptional();
        TemplateGroupListItemModel selected = _cbGroup.GetSelected<TemplateGroupListItemModel>();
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
            _cbFolders.SetItems(_templateFolderService.GetFolders(FormCore.User, selected.Id), "Title");
        }
        _cbFolders.SelectedIndex = 0;
    }

    private void _cbFolders_SelectedIndexChanged(object sender, EventArgs e)
    {
        LoadData();
    }

    private void _btAdd_Click(object sender, EventArgs e)
    {
        FolderListItemModel selected = _cbFolders.GetSelected<FolderListItemModel>();
        if (selected != null)
        {
            addForm = MauBieuIoc.Kernel.Get<gd_Template_TenDuLieu_add>(new IParameter[0]);
            addForm.Init(selected.Id, _grid.GetNextPosition());
            addForm.SuccessCallBack = delegate
            {
                LoadData();
            };
            addForm.Show();
        }
        else
        {
            this.ShowErrorDialog(Res_Warning.ErrorTitle, TemplateRes.TemplateFolderRequired, UIStyle.Red, true, 3000);
        }
    }

    private void _btEdit_Click(object sender, EventArgs e)
    {
        Edit();
    }

    private void _grid_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
    {
        Edit();
    }

    private void _btDelete_Click(object sender, EventArgs e)
    {
        List<AttributeListItemModel> selectedRows = _grid.GetSelectedRows<AttributeListItemModel>();
        if (selectedRows != null && selectedRows.Count > 0)
        {
            List<Guid> ids = selectedRows.Select((AttributeListItemModel m) => m.Id).ToList();
            //if (ShowDeleteConfirm(selectedRows.Count) == DialogResult.Yes)
            if (this.ShowAskDialog(Res_Warning.ConfirmTitle, string.Format(Res_Warning.DeleteMessageItems, selectedRows.Count), UIStyle.Orange, false))
            {
                ResponseModel responseModel = _templateAttributeService.DeleteAttributes(FormCore.User, ids);
                if (responseModel.Status == Status.Success)
                {
                    this.ShowSuccessTip(Res_Messages.DeleteSuccess);
                    LoadData();
                }
                else
                {
                    this.ShowErrorTip(responseModel.Message);
                }
            }
        }
        else
        {
            this.ShowErrorDialog(Res_Warning.ErrorTitle, TemplateRes.NoItemSelected, UIStyle.Red, true, 3000);
        }
    }

    private void _btCopy_Click(object sender, EventArgs e)
    {
        FolderListItemModel selected = _cbFolders.GetSelected<FolderListItemModel>();
        if (selected == null)
        {
            this.ShowErrorDialog(Res_Warning.ErrorTitle, Res_Messages.NoDataSelected, UIStyle.Red, true, 3000);
            return;
        }
        gd_Template_TenDuLieu_copy obj = MauBieuIoc.Kernel.Get<gd_Template_TenDuLieu_copy>(new IParameter[0]);
        obj.Init(selected.Id, _grid.GetNextPosition());
        obj.CopySuccessHandler = delegate
        {
            LoadData();
        };
        obj.ShowDialog();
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
        foreach (AttributeListItemModel attribute in _templateAttributeService.GetAttributes(FormCore.User, selected.Id))
        {
            DataGridViewRow row = _grid.AddRow(attribute);
            row.Cells[_col_Show.Index].Value = attribute.IsShow;
            row.Cells[_col_search.Index].Value = attribute.CanSearch;
            row.Cells[_col_DataType.Index].Value = attribute.DataType;
            row.Cells[_col_Position.Index].Value = attribute.Position;
            row.Cells[_col_Formular.Index].Value = attribute.Formular;
            if (attribute.IsPrimary)
            {
                row.Cells[_col_Title.Index].Value = $"[{attribute.AttributeName}]";
                row.HeaderCell.Value = "*";
            }
            else
            {
                row.Cells[_col_Title.Index].Value = $"[{attribute.AttributeName}]";
            }
            ColorHelper.TryApply(attribute.Color, delegate (Color color)
            {
                row.DefaultCellStyle.BackColor = color;
            });
            ColorHelper.TryApply(attribute.FontColor, delegate (Color color)
            {
                row.DefaultCellStyle.ForeColor = color;
            });
        }
    }

    private void Edit()
    {
        AttributeListItemModel selectedRow = _grid.GetSelectedRow<AttributeListItemModel>();
        FolderListItemModel selected = _cbFolders.GetSelected<FolderListItemModel>();
        if (selectedRow != null && selected != null)
        {
            editForm = MauBieuIoc.Kernel.Get<gd_Template_TenDuLieu_edit>(new IParameter[0]);
            editForm.Init(selectedRow.Id, selected.Id);
            editForm.SuccessCallBack = delegate
            {
                LoadData();
            };
            editForm.Show();
        }
        else
        {
            this.ShowErrorDialog(Res_Warning.ErrorTitle, TemplateRes.NoItemSelected, UIStyle.Red, true, 3000);
        }
    }

    private void btnColorAndFont_Click(object sender, EventArgs e)
    {
        List<AttributeListItemModel> selectedRows = _grid.GetSelectedRows<AttributeListItemModel>();
        if (selectedRows != null && selectedRows.Count > 0)
        {
            List<Guid> ids = selectedRows.Select((AttributeListItemModel m) => m.Id).ToList();
            gd_template_font_and_color obj = new gd_template_font_and_color();
            obj.SuccessFunc = delegate (string backColor, string foreColor)
            {
                ResponseModel responseModel = _templateAttributeService.UpdateAttributeColor(FormCore.User, new FontAndColorUpdateModel
                {
                    BackColor = backColor,
                    ForeColor = foreColor,
                    Ids = ids
                });
                if (responseModel.IsSuccess)
                {
                    LoadData();
                }
                else
                {

                    this.ShowErrorTip(responseModel.Message);
                }
            };
            obj.ShowDialog();
        }
        else
        {
            this.ShowErrorDialog(Res_Warning.ErrorTitle, TemplateRes.NoItemSelected, UIStyle.Red, true, 3000);
        }
    }

    private void f_template_attribute_list_Activated(object sender, EventArgs e)
    {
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
        System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(GD.Template.gd_Template_TenDuLieu_manage));
        System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle = new System.Windows.Forms.DataGridViewCellStyle();
        System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
        System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
        System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
        System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle5 = new System.Windows.Forms.DataGridViewCellStyle();
        this._btAdd = new Controls.Controls.Button_5491();
        this._btDelete = new Controls.Controls.Button_5491();
        this._btClose = new Controls.Controls.Button_5491();
        this._btEdit = new Controls.Controls.Button_5491();
        this._cbCategories = new Controls.Controls.ComboBox_5491();
        this._cbFolders = new Controls.Controls.ComboBox_5491();
        //this._cbGroup = new CBase.Controls.Combobox_Old();
        this._cbGroup = new Controls.Controls.ComboBox_5491();
        this._grid = new Controls.Controls.Grid5491();
        this._col_Title = new System.Windows.Forms.DataGridViewTextBoxColumn();
        this._col_DataType = new System.Windows.Forms.DataGridViewTextBoxColumn();
        this._col_Formular = new System.Windows.Forms.DataGridViewTextBoxColumn();
        this._col_search = new System.Windows.Forms.DataGridViewCheckBoxColumn();
        this._col_Show = new System.Windows.Forms.DataGridViewCheckBoxColumn();
        this._col_Position = new System.Windows.Forms.DataGridViewTextBoxColumn();
        this._btCopy = new Controls.Controls.Button_5491();
        this.btnColorAndFont = new Controls.Controls.Button_5491();
        ((System.ComponentModel.ISupportInitialize)this._grid).BeginInit();
        base.SuspendLayout();
        this._btAdd.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
        this._btAdd.ButtonType = global::Controls.Controls.ButtonType.Add;
        this._btAdd.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
        this._btAdd.Location = new System.Drawing.Point(12, 467);
        this._btAdd.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
        this._btAdd.Name = "_btAdd";
        this._btAdd.Padding = new System.Windows.Forms.Padding(0, 0, 5, 0);
        this._btAdd.Size = new System.Drawing.Size(81, 32);
        this._btAdd.TabIndex = 1;
        this._btAdd.Text = "&Thêm";
        this._btAdd.Click += new System.EventHandler(_btAdd_Click);
        this._btDelete.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
        this._btDelete.ButtonType = global::Controls.Controls.ButtonType.Delete;
        this._btDelete.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
        this._btDelete.Location = new System.Drawing.Point(182, 467);
        this._btDelete.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
        this._btDelete.Name = "_btDelete";
        this._btDelete.Padding = new System.Windows.Forms.Padding(0, 0, 5, 0);
        this._btDelete.Size = new System.Drawing.Size(74, 32);
        this._btDelete.TabIndex = 1;
        this._btDelete.Text = "&Xóa";
        this._btDelete.Click += new System.EventHandler(_btDelete_Click);
        this._btClose.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
        this._btClose.ButtonType = global::Controls.Controls.ButtonType.Close;
        this._btClose.DialogResult = System.Windows.Forms.DialogResult.Cancel;
        this._btClose.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
        this._btClose.Location = new System.Drawing.Point(857, 467);
        this._btClose.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
        this._btClose.Name = "_btClose";
        this._btClose.Padding = new System.Windows.Forms.Padding(0, 0, 5, 0);
        this._btClose.Size = new System.Drawing.Size(85, 32);
        this._btClose.TabIndex = 1;
        this._btClose.Text = "Đón&g";
        this._btClose.Click += new System.EventHandler(_btClose_Click);
        this._btEdit.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
        this._btEdit.ButtonType = global::Controls.Controls.ButtonType.Edit;
        this._btEdit.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
        this._btEdit.Location = new System.Drawing.Point(101, 467);
        this._btEdit.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
        this._btEdit.Name = "_btEdit";
        this._btEdit.Padding = new System.Windows.Forms.Padding(0, 0, 5, 0);
        this._btEdit.Size = new System.Drawing.Size(73, 32);
        this._btEdit.TabIndex = 1;
        this._btEdit.Text = "&Sửa";
        this._btEdit.Click += new System.EventHandler(_btEdit_Click);
        //this._cbCategories.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
        this._cbCategories.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
        //this._cbCategories.FormattingEnabled = true;
        this._cbCategories.IsUserChange = false;
        this._cbCategories.Location = new System.Drawing.Point(283, 35);
        this._cbCategories.Name = "_cbCategories";
        this._cbCategories.Optional = "-- Nhóm hồ sơ --";
        this._cbCategories.Size = new System.Drawing.Size(322, 24);
        this._cbCategories.TabIndex = 2;
        this._cbCategories.SelectedIndexChanged += new System.EventHandler(_cbCategories_SelectedIndexChanged);
        this._cbFolders.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
        //this._cbFolders.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
        this._cbFolders.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
        //this._cbFolders.FormattingEnabled = true;
        this._cbFolders.IsUserChange = false;
        this._cbFolders.Location = new System.Drawing.Point(611, 35);
        this._cbFolders.Name = "_cbFolders";
        this._cbFolders.Optional = "-- Hồ sơ --";
        this._cbFolders.Size = new System.Drawing.Size(331, 24);
        this._cbFolders.TabIndex = 2;
        this._cbFolders.SelectedIndexChanged += new System.EventHandler(_cbFolders_SelectedIndexChanged);
        //this._cbGroup.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
        this._cbGroup.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
        //this._cbGroup.FormattingEnabled = true;
        this._cbGroup.IsUserChange = false;
        this._cbGroup.Location = new System.Drawing.Point(12, 35);
        this._cbGroup.Name = "_cbGroup";
        this._cbGroup.Optional = "-- Menu --";
        this._cbGroup.Size = new System.Drawing.Size(265, 24);
        this._cbGroup.TabIndex = 2;
        this._cbGroup.SelectedIndexChanged += new System.EventHandler(_cbGroup_SelectedIndexChanged);
        this._grid.AllowUserToAddRows = false;
        this._grid.AllowUserToDeleteRows = false;
        this._grid.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
        this._grid.AutoSizeRowsMode = System.Windows.Forms.DataGridViewAutoSizeRowsMode.AllCells;
        this._grid.BackgroundColor = System.Drawing.Color.White;
        dataGridViewCellStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
        dataGridViewCellStyle.BackColor = Color.FromArgb(235, 243, 255);
        dataGridViewCellStyle.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f);
        dataGridViewCellStyle.ForeColor = System.Drawing.SystemColors.WindowText;
        dataGridViewCellStyle.SelectionBackColor = System.Drawing.SystemColors.Highlight;
        dataGridViewCellStyle.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
        dataGridViewCellStyle.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
        this._grid.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle;
        this._grid.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        this._grid.Columns.AddRange(this._col_Title, this._col_DataType, this._col_Formular, this._col_search, this._col_Show, this._col_Position);
        dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
        dataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.Window;
        dataGridViewCellStyle2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f);
        dataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.ControlText;
        dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
        dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
        dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
        this._grid.DefaultCellStyle = dataGridViewCellStyle2;
        this._grid.Location = new System.Drawing.Point(13, 68);
        this._grid.Name = "_grid";
        this._grid.ReadOnly = true;
        dataGridViewCellStyle3.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
        dataGridViewCellStyle3.BackColor = System.Drawing.Color.White;
        dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
        this._grid.RowsDefaultCellStyle = dataGridViewCellStyle3;
        this._grid.AlternatingRowsDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(235, 243, 255);
        this._grid.RowTemplate.Height = 25;
        this._grid.Size = new System.Drawing.Size(929, 390);
        this._grid.TabIndex = 11;
        this._grid.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(_grid_CellDoubleClick);
        this._col_Title.HeaderText = "Tên dữ liệu";
        this._col_Title.MinimumWidth = 186;
        this._col_Title.Name = "_col_Title";
        this._col_Title.ReadOnly = true;
        this._col_Title.Resizable = System.Windows.Forms.DataGridViewTriState.True;
        this._col_Title.Width = 186;
        dataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
        this._col_DataType.DefaultCellStyle = dataGridViewCellStyle4;
        this._col_DataType.HeaderText = "Kiểu dữ liệu";
        this._col_DataType.Name = "_col_DataType";
        this._col_DataType.ReadOnly = true;
        this._col_Formular.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
        this._col_Formular.HeaderText = "Công thức";
        this._col_Formular.Name = "_col_Formular";
        this._col_Formular.ReadOnly = true;
        this._col_search.HeaderText = "Tìm kiếm";
        this._col_search.Name = "_col_search";
        this._col_search.ReadOnly = true;
        this._col_search.Width = 90;
        this._col_Show.HeaderText = "Hiển thị";
        this._col_Show.Name = "_col_Show";
        this._col_Show.ReadOnly = true;
        this._col_Show.Resizable = System.Windows.Forms.DataGridViewTriState.True;
        this._col_Show.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic;
        this._col_Show.Width = 75;
        dataGridViewCellStyle5.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
        this._col_Position.DefaultCellStyle = dataGridViewCellStyle5;
        this._col_Position.HeaderText = "Vị trí";
        this._col_Position.Name = "_col_Position";
        this._col_Position.ReadOnly = true;
        this._col_Position.Width = 70;
        this._btCopy.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
        this._btCopy.ButtonType = global::Controls.Controls.ButtonType.Copy;
        this._btCopy.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
        this._btCopy.Location = new System.Drawing.Point(264, 467);
        this._btCopy.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
        this._btCopy.Name = "_btCopy";
        this._btCopy.Padding = new System.Windows.Forms.Padding(0, 0, 5, 0);
        this._btCopy.Size = new System.Drawing.Size(174, 32);
        this._btCopy.TabIndex = 1;
        this._btCopy.Text = "&Copy từ form khác";
        this._btCopy.Click += new System.EventHandler(_btCopy_Click);
        this.btnColorAndFont.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
        this.btnColorAndFont.ButtonType = global::Controls.Controls.ButtonType.Color;
        this.btnColorAndFont.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f);
        this.btnColorAndFont.Location = new System.Drawing.Point(445, 467);
        this.btnColorAndFont.Name = "btnColorAndFont";
        this.btnColorAndFont.Size = new System.Drawing.Size(141, 32);
        this.btnColorAndFont.TabIndex = 12;
        this.btnColorAndFont.Text = "Màu nền, chữ";
        this.btnColorAndFont.Click += new System.EventHandler(btnColorAndFont_Click);
        base.AcceptButton = this._btAdd;
        base.AutoScaleDimensions = new System.Drawing.SizeF(6f, 13f);
        base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        base.CancelButton = this._btClose;
        base.ClientSize = new System.Drawing.Size(954, 511);
        base.Controls.Add(this.btnColorAndFont);
        base.Controls.Add(this._grid);
        base.Controls.Add(this._cbFolders);
        base.Controls.Add(this._cbGroup);
        base.Controls.Add(this._cbCategories);
        base.Controls.Add(this._btCopy);
        base.Controls.Add(this._btClose);
        base.Controls.Add(this._btDelete);
        base.Controls.Add(this._btEdit);
        base.Controls.Add(this._btAdd);
        base.Name = "f_template_attribute_list";
        this.Text = "Quản lý tên dữ liệu";
        base.Activated += new System.EventHandler(f_template_attribute_list_Activated);
        base.Load += new System.EventHandler(f_template_attribute_list_Load);
        ((System.ComponentModel.ISupportInitialize)this._grid).EndInit();
        base.ResumeLayout(false);
    }
}
