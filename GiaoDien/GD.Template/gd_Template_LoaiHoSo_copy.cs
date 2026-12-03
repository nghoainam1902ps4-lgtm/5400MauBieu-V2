using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Reflection;
using System.Windows.Forms;
using Controls.Controls;
using Controls.Forms;
using Models.Enums;
using Models.Interfaces.Template;
using Models.Models.Core;
using Models.Models.Template;
using Models.ResourceFiles.Core;
using Models.ResourceFiles.Messages;
using Models.ResourceFiles.Template;
using Sunny.UI;

namespace GD.Template;

public class gd_Template_LoaiHoSo_copy : BaseForm
{
	public delegate void CopySuccess();

	private int _nextPosition;

	private Guid _forCategoryId;

	private ITemplateFolderService _templateFolderService;

	private ITemplateCategoryService _templateCategoryService;

	private ITemplateAttributeService _templateAttributeService;

	private ITemplateDocumentService _templateDocumentService;

	public CopySuccess CopySuccessHandler;

	private IContainer components;

	private Button_5491 _btClose;

	private ComboBox_5491 _cbCategories;

	private ComboBox_5491 _cbGroups;

	private Grid5491 _grid;

	private Button_5491 _btSelect;

	private DataGridViewCheckBoxColumn _col_select;

	private DataGridViewTextBoxColumn _col_Title;
    private DataGridViewImageColumn _col_Image;

    private Btn_Switch cbSelectAll;

	public gd_Template_LoaiHoSo_copy(ITemplateCategoryService templateCategoryService, ITemplateFolderService templateFolderService, ITemplateAttributeService templateAttributeService, ITemplateDocumentService templateDocumentService, ITemplateAssetService _templateAssetService)
	{
		InitializeComponent();
		_templateFolderService = templateFolderService;
		_templateCategoryService = templateCategoryService;
		_templateAttributeService = templateAttributeService;
		_templateDocumentService = templateDocumentService;
	}

	public void Init(Guid categoryId, int nextPosition)
	{
		_forCategoryId = categoryId;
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
		LoadData();
	}

	private void _btSelect_Click(object sender, EventArgs e)
	{
		_grid.EndEdit();
		List<Guid> list = new List<Guid>();
		if (_cbCategories.GetSelected<CategoryListItemModel>() != null)
		{
			List<FolderListItemModel> folders = _templateFolderService.GetFolders(FormCore.User, _forCategoryId);
			foreach (DataGridViewRow item2 in (IEnumerable)_grid.Rows)
			{
				if ((bool)item2.Cells[_col_select.Index].Value)
				{
					FolderListItemModel item = (FolderListItemModel)item2.Tag;
					if (folders.Exists((FolderListItemModel q) => q.Title == item.Title))
					{
						//ShowError();
                        this.ShowErrorDialog(Res_Warning.ErrorTitle, Res_ValidationMessage.MustBeUniqueInfo + "\r\n" + item.Title, UIStyle.Red, true, 3000);
                        return;
					}
					list.Add(item.Id);
				}
			}
		}
		if (list.Count > 0)
		{
			ResponseModel responseModel = _templateFolderService.CopyFolders(FormCore.User, _forCategoryId, list, _nextPosition);
			if (responseModel.Status == Status.Success)
			{
				//ShowMessage();
                this.ShowSuccessDialog(Res_Messages.UpdateSuccess, TemplateRes.CopyFolderSuccess, UIStyle.Green, true, 3000);
                CopySuccessHandler?.Invoke();
				Close();
			}
			else
			{
				//ShowMessage();
                this.ShowErrorDialog(Res_Warning.ErrorTitle, "Sao chép thất bại:" + responseModel.Message, UIStyle.Red, true, 3000);
            }
		}
		else
		{
			//ShowMessage();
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
		CategoryListItemModel selected = _cbCategories.GetSelected<CategoryListItemModel>();
		if (selected == null)
		{
			return;
		}
		foreach (FolderListItemModel folder in _templateFolderService.GetFolders(FormCore.User, selected.Id))
		{
			DataGridViewRow dataGridViewRow = _grid.AddRow(folder);
			dataGridViewRow.Cells[_col_select.Index].Value = true;
			dataGridViewRow.Cells[_col_Title.Index].Value = folder.Title;
			//them iconmenu
            Bitmap menuIcon = null;
            if (string.IsNullOrEmpty(folder.ImgMenu))
            {
                menuIcon = IconsMenu.blank;
            }
            else
            {
                var propertyInfo = typeof(IconsMenu).GetProperty(folder.ImgMenu, BindingFlags.Static | BindingFlags.Public);
                if (propertyInfo != null)
                {
                    menuIcon = propertyInfo.GetValue(null, null) as Bitmap;

                    if (menuIcon == null)
                    {
                        menuIcon = IconsMenu.blank;
                    }
                }
                else
                {
                    menuIcon = IconsMenu.blank;
                }
            }
            dataGridViewRow.Cells[_col_Image.Index].Value = menuIcon;
			//het them
        }
	}

	private void cbSelectAll_CheckedChanged(object sender, EventArgs e)
	{
		foreach (DataGridViewRow item in (IEnumerable)_grid.Rows)
		{
			item.Cells[_col_select.Index].Value = cbSelectAll.Checked;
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
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(GD.Template.gd_Template_LoaiHoSo_copy));
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle = new System.Windows.Forms.DataGridViewCellStyle();
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
		this._btClose = new Controls.Controls.Button_5491();
		this._cbCategories = new Controls.Controls.ComboBox_5491();
		this._cbGroups = new Controls.Controls.ComboBox_5491();
		this._grid = new Controls.Controls.Grid5491();
		this._col_select = new System.Windows.Forms.DataGridViewCheckBoxColumn();
		this._col_Title = new System.Windows.Forms.DataGridViewTextBoxColumn();
        this._col_Image = new DataGridViewImageColumn();
        this._btSelect = new Controls.Controls.Button_5491();
		this.cbSelectAll = new Controls.Controls.Btn_Switch();
        ((System.ComponentModel.ISupportInitialize)this._grid).BeginInit();
		base.SuspendLayout();
		this._btClose.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
		this._btClose.ButtonType = global::Controls.Controls.ButtonType.Close;
		this._btClose.DialogResult = System.Windows.Forms.DialogResult.Cancel;
		this._btClose.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._btClose.Location = new System.Drawing.Point(409, 465);
		this._btClose.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
		this._btClose.Name = "_btClose";
		this._btClose.Padding = new System.Windows.Forms.Padding(0, 0, 5, 0);
		this._btClose.Size = new System.Drawing.Size(84, 32);
		this._btClose.TabIndex = 5;
		this._btClose.Text = "Đóng";
		this._btClose.Click += new System.EventHandler(_btClose_Click);
		this._cbCategories.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		//this._cbCategories.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this._cbCategories.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f);
		//this._cbCategories.FormattingEnabled = true;
		this._cbCategories.IsUserChange = false;
		this._cbCategories.Location = new System.Drawing.Point(12, 68);
		this._cbCategories.Name = "_cbCategories";
		this._cbCategories.Optional = "-- Nhóm hồ sơ --";
		this._cbCategories.Size = new System.Drawing.Size(481, 24);
		this._cbCategories.TabIndex = 1;
		this._cbCategories.SelectedIndexChanged += new System.EventHandler(_cbCategories_SelectedIndexChanged);
		this._cbGroups.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		//this._cbGroups.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this._cbGroups.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f);
		//this._cbGroups.FormattingEnabled = true;
		this._cbGroups.IsUserChange = false;
		this._cbGroups.Location = new System.Drawing.Point(12, 37);
		this._cbGroups.Name = "_cbGroups";
		this._cbGroups.Optional = "-- Menu --";
		this._cbGroups.Size = new System.Drawing.Size(481, 24);
		this._cbGroups.TabIndex = 0;
		this._cbGroups.SelectedIndexChanged += new System.EventHandler(_cbGroup_SelectedIndexChanged);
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
		this._grid.Columns.AddRange(this._col_select, this._col_Title, this._col_Image);
		this._grid.Location = new System.Drawing.Point(13, 100);
		this._grid.MultiSelect = false;
		this._grid.Name = "_grid";
		this._grid.RowHeadersWidth = 20;
		dataGridViewCellStyle2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle2.BackColor = System.Drawing.Color.White;
        this._grid.RowsDefaultCellStyle = dataGridViewCellStyle2;
        this._grid.AlternatingRowsDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(235, 243, 255);
        this._grid.RowTemplate.Height = 25;
		this._grid.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.CellSelect;
		this._grid.Size = new System.Drawing.Size(480, 356);
		this._grid.TabIndex = 3;
		this._col_select.HeaderText = "Chọn";
		this._col_select.Name = "_col_select";
		this._col_select.Resizable = System.Windows.Forms.DataGridViewTriState.True;
		this._col_select.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic;
		this._col_select.Width = 60;
        this._col_Title.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
        this._col_Title.HeaderText = "Tên hồ sơ";
		this._col_Title.Name = "_col_Title";
		this._col_Title.ReadOnly = true;
        this._col_Image.HeaderText = "Icon Menu";
        this._col_Image.Name = "_col_Image";
        this._col_Image.ReadOnly = true;
        this._col_Title.Resizable = System.Windows.Forms.DataGridViewTriState.True;
		this._col_Title.Width = 398;
		this._btSelect.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
		this._btSelect.ButtonType = global::Controls.Controls.ButtonType.Copy;
		this._btSelect.DialogResult = System.Windows.Forms.DialogResult.Cancel;
        this._btSelect.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._btSelect.Location = new System.Drawing.Point(284, 465);
		this._btSelect.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
		this._btSelect.Name = "_btSelect";
		this._btSelect.Padding = new System.Windows.Forms.Padding(0, 0, 5, 0);
		this._btSelect.Size = new System.Drawing.Size(117, 32);
		this._btSelect.TabIndex = 4;
		this._btSelect.Text = "Sao chép";
		this._btSelect.Click += new System.EventHandler(_btSelect_Click);
		this.cbSelectAll.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;	
        this.cbSelectAll.AutoSize = true;
		this.cbSelectAll.Checked = true;
		//this.cbSelectAll.CheckState = System.Windows.Forms.CheckState.Checked;
		this.cbSelectAll.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.cbSelectAll.Location = new System.Drawing.Point(13, 471);
		this.cbSelectAll.Name = "cbSelectAll";
		this.cbSelectAll.Size = new System.Drawing.Size(115, 22);
		this.cbSelectAll.TabIndex = 7;
		this.cbSelectAll.Label = "Chọn tất cả";
		//this.cbSelectAll.UseVisualStyleBackColor = true;
		this.cbSelectAll.CheckedChanged += new System.EventHandler(cbSelectAll_CheckedChanged);
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
		base.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
		base.CancelButton = this._btClose;
		base.ClientSize = new System.Drawing.Size(506, 511);
		base.Controls.Add(this.cbSelectAll);
		base.Controls.Add(this._grid);
		base.Controls.Add(this._cbGroups);
		base.Controls.Add(this._cbCategories);
		base.Controls.Add(this._btSelect);
		base.Controls.Add(this._btClose);
		base.Name = "f_template_folder_copy";
		this.Text = "Sao chép loại hồ sơ";
		base.Load += new System.EventHandler(f_template_document_copy_Load);
		((System.ComponentModel.ISupportInitialize)this._grid).EndInit();
		base.ResumeLayout(false);
		base.PerformLayout();
	}
}
