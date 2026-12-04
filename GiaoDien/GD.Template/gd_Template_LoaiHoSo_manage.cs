using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Reflection;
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
using Models.ResourceFiles.Core;
using Models.ResourceFiles.Messages;
using Models.ResourceFiles.Template;
using Sunny.UI;

namespace GD.Template;

public class gd_Template_LoaiHoSo_manage : BaseForm
{
    private ITemplateFolderService _templateFolderService;

    private ITemplateCategoryService _templateCategoryService;

    private ITemplateExportBusiness _templateExportBusiness;

    	private IContainer components;

	// Prevent recursion while loading data
	private bool _suppressSwitchSave = false;

	private Button_5491 _btAdd;

    private Button_5491 _btDelete;

    private Button_5491 _btClose;

    private Button_5491 _btEdit;

    private ComboBox_5491 _cbCategories;

    private ComboBox_5491 _cbGroup;

    private Grid5491 _grid;

    private Button_5491 _btImport;

    private Button_5491 _btExport;

    private Button_5491 _btCopy;

    	private DataGridViewTextBoxColumn _col_Title;

	private DataGridViewCheckBoxColumn _col_ShowCatType;

	private Controls.Controls.DataGridViewSwitchColumn _col_Show;

    private DataGridViewTextBoxColumn _col_Position;

    private DataGridViewImageColumn _col_Image;

    public gd_Template_LoaiHoSo_manage(ITemplateCategoryService templateCategoryService, ITemplateFolderService templateFolderService, ITemplateExportBusiness templateExportBusiness)
    {
        InitializeComponent();
        _templateFolderService = templateFolderService;
        _templateCategoryService = templateCategoryService;
        _templateExportBusiness = templateExportBusiness;
    }

    	private void f_template_folder_list_Load(object sender, EventArgs e)
	{
		_templateExportBusiness.Init(this, FormCore.User);
		_templateExportBusiness.ShowMessages = ((FormCore)this).ShowMessage;
		_cbGroup.AddOptional();
		_cbGroup.SetItems(_templateCategoryService.GetGroups(FormCore.User), "Title");
		_cbGroup.SelectedIndex = 0;
		
		// Example of using the new helper (alternative approach):
		// _col_Show = DataGridViewSwitchHelper.AddSwitchColumnWithService<FolderListItemModel>(
		//     _grid, 3, "Hiển thị", 90,
		//     () => GetUser(),
		//     () => GetMain(),
		//     _templateFolderService,
		//     LoadData
		// );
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
        LoadData();
    }

    private void _btAdd_Click(object sender, EventArgs e)
    {
        CategoryListItemModel selected = _cbCategories.GetSelected<CategoryListItemModel>();
        gd_Template_LoaiHoSo_add f_template_folder_add2 = MauBieuIoc.Kernel.Get<gd_Template_LoaiHoSo_add>(new IParameter[0]);
        if (selected != null)
        {
            f_template_folder_add2.Init(selected.Id, _grid.GetNextPosition());
            f_template_folder_add2.SuccessCallBack = delegate
            {
                LoadData();
            };
            f_template_folder_add2.ShowDialog();
        }
        else
        {
            this.ShowErrorDialog(Res_Warning.ErrorTitle, TemplateRes.NotSeletedFolder, UIStyle.Red, true, 3000);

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
        List<FolderListItemModel> selectedRows = _grid.GetSelectedRows<FolderListItemModel>();
        if (selectedRows != null && selectedRows.Count > 0)
        {
            //if (MessageBox.Show(Res_Warning.DeleteMessage, Res_Warning.DeleteTitle, MessageBoxButtons.YesNo) != DialogResult.Yes)
            if (!this.ShowAskDialog(Res_Warning.DeleteTitle, Res_Warning.DeleteMessage, UIStyle.Orange, false))
            {
                return;
            }
            ResponseModel responseModel = new ResponseModel();
            foreach (FolderListItemModel item in selectedRows)
            {
                responseModel = _templateFolderService.DeleteFolder(FormCore.User, item.Id);
                if (responseModel.Status != Status.Success)
                {
                    break;
                }
            }
            if (responseModel.Status != Status.Success)
            {
                this.ShowWarningTip(responseModel.Message);
            }
            LoadData();
            this.ShowSuccessTip(Res_Messages.DeleteSuccess);
            FormCore.MainForm.ReloadMenu();
        }
        else
        {
            this.ShowErrorDialog(Res_Warning.ErrorTitle, TemplateRes.NoItemSelected, UIStyle.Red, true, 3000);
        }
    }

    private void _btImport_Click(object sender, EventArgs e)
    {
        CategoryListItemModel selected = _cbCategories.GetSelected<CategoryListItemModel>();
        if (selected != null)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog
            {
                RestoreDirectory = true
            };
            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                gd_Template_LoaiHoSo_import obj = MauBieuIoc.Kernel.Get<gd_Template_LoaiHoSo_import>(new IParameter[0]);
                obj.Init(selected.Id, _grid.GetNextPosition(), openFileDialog.FileName);
                obj.ImportSuccessHandler = delegate
                {
                    LoadData();
                };
                obj.ShowDialog();
            }
        }
        else
        {
            this.ShowErrorDialog(Res_Warning.ErrorTitle, TemplateRes.TemplateCategoryRequired, UIStyle.Red, true, 3000);
        }
    }

    private void _btExport_Click(object sender, EventArgs e)
    {
        FolderListItemModel selectedRow = _grid.GetSelectedRow<FolderListItemModel>();
        _templateExportBusiness.ExportProfile(selectedRow, delegate (ResponseModel<string> data)
        {
            if (data.Status == Status.Success)
            {
                Process.Start(Path.GetDirectoryName(data.Data));
            }
            else
            {
                this.ShowErrorTip(data.Message);
            }
        });
    }

    private void _btClose_Click(object sender, EventArgs e)
    {
        Close();
    }

    private Bitmap ResizeIcon(Bitmap originalIcon, int width, int height)
    {
        if (originalIcon == null) return null;
        
        Bitmap resizedIcon = new Bitmap(width, height);
        using (Graphics g = Graphics.FromImage(resizedIcon))
        {
            g.InterpolationMode = System.Drawing.Drawing2D.InterpolationMode.HighQualityBicubic;
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.HighQuality;
            g.PixelOffsetMode = System.Drawing.Drawing2D.PixelOffsetMode.HighQuality;
            g.CompositingQuality = System.Drawing.Drawing2D.CompositingQuality.HighQuality;
            g.DrawImage(originalIcon, 0, 0, width, height);
        }
        return resizedIcon;
    }

    	private void LoadData()
	{
		_suppressSwitchSave = true;
		try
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
				dataGridViewRow.Tag = folder;
				dataGridViewRow.Cells[_col_Show.Index].Value = folder.Show;
				dataGridViewRow.Cells[_col_Title.Index].Value = folder.Title;
				dataGridViewRow.Cells[_col_Position.Index].Value = folder.Position;
				dataGridViewRow.Cells[_col_ShowCatType.Index].Value = folder.IsShowCategoryType;
            //Them icon menu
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
            dataGridViewRow.Cells[_col_Image.Index].Value = ResizeIcon(menuIcon, 24, 24);
            //end
        }
		}
		finally
		{
			_suppressSwitchSave = false;
		}
    }

    private void Edit()
    {
        FolderListItemModel selectedRow = _grid.GetSelectedRow<FolderListItemModel>();
        if (selectedRow != null)
        {
            gd_Template_LoaiHoSo_edit obj = MauBieuIoc.Kernel.Get<gd_Template_LoaiHoSo_edit>(new IParameter[0]);
            obj.Init(selectedRow.Id);
            obj.SuccessCallBack = delegate
            {
                LoadData();
            };
            obj.ShowDialog();
        }
        else
        {
            this.ShowErrorDialog(Res_Warning.ErrorTitle, TemplateRes.NoItemSelected, UIStyle.Red, true, 3000);
        }
    }

    private void _btCopy_Click(object sender, EventArgs e)
    {
        CategoryListItemModel selected = _cbCategories.GetSelected<CategoryListItemModel>();
        if (selected == null)
        {
            this.ShowWarningDialog(Res_Warning.ConfirmTitle, Res_Messages.NoDataSelected, UIStyle.Orange, true, 3000);
            return;
        }
        gd_Template_LoaiHoSo_copy obj = MauBieuIoc.Kernel.Get<gd_Template_LoaiHoSo_copy>(new IParameter[0]);
        obj.Init(selected.Id, _grid.GetNextPosition());
        obj.CopySuccessHandler = delegate
        {
            LoadData();
            this.ShowSuccessTip(Res_Messages.UpdateSuccess);
            FormCore.MainForm.ReloadMenu();
        };
        obj.Show();
    	}

	// Save Show flag when cell value changed (only for _col_Show switch column)
	private void _grid_CellValueChanged_SaveShow(object sender, DataGridViewCellEventArgs e)
	{
		if (_suppressSwitchSave) return;
		if (e.RowIndex < 0) return;
		if (e.ColumnIndex != _col_Show.Index) return; // Only handle _col_Show column
		
		try
		{
			var row = _grid.Rows[e.RowIndex];
			var tag = row?.Tag as FolderListItemModel;
			if (tag == null) return;

			// Get selected category from combobox
			CategoryListItemModel selected = _cbCategories.GetSelected<CategoryListItemModel>();
			if (selected == null) return;

			// Get selected group from combobox
			TemplateGroupListItemModel selectedGroup = _cbGroup.GetSelected<TemplateGroupListItemModel>();
			if (selectedGroup == null) return;

			bool newVal = false;
			var cellVal = row.Cells[e.ColumnIndex].Value;
			if (cellVal != null && cellVal != DBNull.Value) bool.TryParse(cellVal.ToString(), out newVal);

			// Update Show property
			var edit = new FolderEditModel
			{
				Id = tag.Id,
				Title = tag.Title,
				Position = tag.Position,
				IsShow = newVal,
				IsShowCategoryType = tag.IsShowCategoryType,
				ImgMenu = tag.ImgMenu,
				Categoryid = selected.Id,
				Groupid = selectedGroup.Id // Lấy Groupid từ selected group
			};

			var svc = MauBieuIoc.Kernel.Get<ITemplateFolderService>(new IParameter[0]);
			var resp = svc.UpdateFolder(GetUser(), edit);
			if (resp.Status == Status.Success)
			{
				// Chỉ cập nhật dòng vừa gạt, không nạp lại cả lưới: giữ nguyên chỗ đang cuộn và dòng đang chọn.
				tag.Show = newVal;
				GetMain()?.ReloadMenu();
			}
			else
			{
				RevertSwitch(row.Cells[e.ColumnIndex], tag.Show);
			}
		}
		catch { }
	}

	// Lưu không được: gạt nút về như cũ để lưới hiện đúng dữ liệu đã lưu.
	private void RevertSwitch(DataGridViewCell cell, bool saved)
	{
		_suppressSwitchSave = true;
		try
		{
			cell.Value = saved;
		}
		finally
		{
			_suppressSwitchSave = false;
		}
	}

	// Helpers to reach protected members of FormCore safely
	private Models.Models.Core.UserModel GetUser()
	{
		var prop = typeof(FormCore).GetProperty("User", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Static);
		return (Models.Models.Core.UserModel)prop.GetValue(null, null);
	}
	private Controls.Interfaces.IMainForm GetMain()
	{
		var method = typeof(FormCore).GetMethod("GetMainForm", System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Static);
		return (Controls.Interfaces.IMainForm)method.Invoke(null, null);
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
        System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(GD.Template.gd_Template_LoaiHoSo_manage));
        System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle = new System.Windows.Forms.DataGridViewCellStyle();
        System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
        System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
        this._btAdd = new Controls.Controls.Button_5491();
        this._btDelete = new Controls.Controls.Button_5491();
        this._btClose = new Controls.Controls.Button_5491();
        this._btEdit = new Controls.Controls.Button_5491();
        this._cbCategories = new Controls.Controls.ComboBox_5491();
        this._cbGroup = new Controls.Controls.ComboBox_5491();
        this._grid = new Controls.Controls.Grid5491();
        this._btImport = new Controls.Controls.Button_5491();
        this._btExport = new Controls.Controls.Button_5491();
        this._btCopy = new Controls.Controls.Button_5491();
        		this._col_Title = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this._col_ShowCatType = new System.Windows.Forms.DataGridViewCheckBoxColumn();
		this._col_Show = new Controls.Controls.DataGridViewSwitchColumn();
		this._col_Position = new System.Windows.Forms.DataGridViewTextBoxColumn();
        this._col_Image = new DataGridViewImageColumn();
        ((System.ComponentModel.ISupportInitialize)this._grid).BeginInit();
        base.SuspendLayout();
        this._btAdd.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
        this._btAdd.ButtonType = global::Controls.Controls.ButtonType.Add;
        this._btAdd.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
        this._btAdd.Location = new System.Drawing.Point(9, 494);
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
        this._btDelete.Location = new System.Drawing.Point(185, 495);
        this._btDelete.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
        this._btDelete.Name = "_btDelete";
        this._btDelete.Padding = new System.Windows.Forms.Padding(0, 0, 5, 0);
        this._btDelete.Size = new System.Drawing.Size(77, 32);
        this._btDelete.TabIndex = 1;
        this._btDelete.Text = "&Xóa";
        this._btDelete.Click += new System.EventHandler(_btDelete_Click);
        this._btClose.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
        this._btClose.ButtonType = global::Controls.Controls.ButtonType.Close;
        this._btClose.DialogResult = System.Windows.Forms.DialogResult.Cancel;
        this._btClose.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
        this._btClose.Location = new System.Drawing.Point(804, 495);
        this._btClose.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
        this._btClose.Name = "_btClose";
        this._btClose.Padding = new System.Windows.Forms.Padding(0, 0, 5, 0);
        this._btClose.Size = new System.Drawing.Size(83, 32);
        this._btClose.TabIndex = 1;
        this._btClose.Text = "Đón&g";
        this._btClose.Click += new System.EventHandler(_btClose_Click);
        this._btEdit.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
        this._btEdit.ButtonType = global::Controls.Controls.ButtonType.Edit;
        this._btEdit.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
        this._btEdit.Location = new System.Drawing.Point(99, 494);
        this._btEdit.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
        this._btEdit.Name = "_btEdit";
        this._btEdit.Padding = new System.Windows.Forms.Padding(0, 0, 5, 0);
        this._btEdit.Size = new System.Drawing.Size(78, 32);
        this._btEdit.TabIndex = 1;
        this._btEdit.Text = "&Sửa";
        this._btEdit.Click += new System.EventHandler(_btEdit_Click);
        this._cbCategories.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
        //this._cbCategories.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
        this._cbCategories.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
        //this._cbCategories.FormattingEnabled = true;
        this._cbCategories.IsUserChange = false;
        this._cbCategories.Location = new System.Drawing.Point(442, 12);
        this._cbCategories.Name = "_cbCategories";
        this._cbCategories.Optional = "-- Nhóm hồ sơ --";
        this._cbCategories.Size = new System.Drawing.Size(445, 24);
        this._cbCategories.TabIndex = 2;
        this._cbCategories.SelectedIndexChanged += new System.EventHandler(_cbCategories_SelectedIndexChanged);
        //this._cbGroup.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
        this._cbGroup.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
        //this._cbGroup.FormattingEnabled = true;
        this._cbGroup.IsUserChange = false;
        this._cbGroup.Location = new System.Drawing.Point(10, 12);
        this._cbGroup.Name = "_cbGroup";
        this._cbGroup.Optional = "-- Menu --";
        this._cbGroup.Size = new System.Drawing.Size(424, 24);
        this._cbGroup.TabIndex = 2;
        this._cbGroup.SelectedIndexChanged += new System.EventHandler(_cbGroup_SelectedIndexChanged);
        this._grid.AllowUserToAddRows = false;
        this._grid.AllowUserToDeleteRows = false;
        this._grid.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
        //this._grid.AutoSizeRowsMode = System.Windows.Forms.DataGridViewAutoSizeRowsMode.AllCells;
        this._grid.AutoSizeRowsMode = System.Windows.Forms.DataGridViewAutoSizeRowsMode.None;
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
        this._grid.Columns.AddRange(this._col_Title, this._col_Image, this._col_ShowCatType, this._col_Show, this._col_Position);
        dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
        dataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.Window;
        dataGridViewCellStyle2.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
        dataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.ControlText;
        dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
        dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
        dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
        this._grid.DefaultCellStyle = dataGridViewCellStyle2;
        this._grid.Location = new System.Drawing.Point(10, 68);
        this._grid.Margin = new System.Windows.Forms.Padding(2);
        this._grid.Name = "_grid";
        this._grid.ReadOnly = true;
        dataGridViewCellStyle3.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
        dataGridViewCellStyle3.BackColor = System.Drawing.Color.White;
        this._grid.RowsDefaultCellStyle = dataGridViewCellStyle3;
        this._grid.AlternatingRowsDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(235, 243, 255);
        this._grid.RowTemplate.Height = 28;
        this._grid.Size = new System.Drawing.Size(877, 418);
        		this._grid.TabIndex = 5;
		this._grid.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(_grid_CellDoubleClick);
		this._grid.CellValueChanged += new System.Windows.Forms.DataGridViewCellEventHandler(this._grid_CellValueChanged_SaveShow);
        this._btImport.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
        this._btImport.ButtonType = global::Controls.Controls.ButtonType.Download;
        this._btImport.DialogResult = System.Windows.Forms.DialogResult.No;
        this._btImport.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
        this._btImport.Location = new System.Drawing.Point(270, 495);
        this._btImport.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
        this._btImport.Name = "_btImport";
        this._btImport.Padding = new System.Windows.Forms.Padding(0, 0, 5, 0);
        this._btImport.Size = new System.Drawing.Size(90, 32);
        this._btImport.TabIndex = 1;
        this._btImport.Text = "&Nhập";
        this._btImport.Click += new System.EventHandler(_btImport_Click);
        this._btExport.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
        this._btExport.ButtonType = global::Controls.Controls.ButtonType.Upload;
        this._btExport.Font = new System.Drawing.Font("Microsoft Sans Serif", 11f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
        this._btExport.Location = new System.Drawing.Point(367, 495);
        this._btExport.Name = "_btExport";
        this._btExport.Padding = new System.Windows.Forms.Padding(0, 0, 5, 0);
        this._btExport.Size = new System.Drawing.Size(91, 32);
        this._btExport.TabIndex = 6;
        this._btExport.Text = "&Xuất";
        this._btExport.Click += new System.EventHandler(_btExport_Click);
        this._btCopy.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
        this._btCopy.ButtonType = global::Controls.Controls.ButtonType.Copy;
        this._btCopy.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
        this._btCopy.Location = new System.Drawing.Point(465, 495);
        this._btCopy.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
        this._btCopy.Name = "_btCopy";
        this._btCopy.Padding = new System.Windows.Forms.Padding(0, 0, 5, 0);
        this._btCopy.Size = new System.Drawing.Size(175, 32);
        this._btCopy.TabIndex = 9;
        this._btCopy.Text = "Copy từ form khác";
        this._btCopy.Click += new System.EventHandler(_btCopy_Click);
        this._col_Title.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
        this._col_Title.HeaderText = "Tên hồ sơ";
        this._col_Title.Name = "_col_Title";
        this._col_Title.ReadOnly = true;
        this._col_ShowCatType.HeaderText = "Dạng thư mục?";
        this._col_ShowCatType.Name = "_col_ShowCatType";
        this._col_ShowCatType.ReadOnly = true;
        this._col_ShowCatType.Width = 120;
        this._col_Show.HeaderText = "Hiển thị";
        this._col_Show.Name = "_col_Show";
        this._col_Show.ReadOnly = true;
        this._col_Image.HeaderText = "Icon Menu";
        this._col_Image.Name = "_col_Image";
        this._col_Image.ReadOnly = true;
        this._col_Show.Resizable = System.Windows.Forms.DataGridViewTriState.True;
        this._col_Show.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic;
        this._col_Show.Width = 90;
        this._col_Position.HeaderText = "Vị trí";
        this._col_Position.Name = "_col_Position";
        this._col_Position.ReadOnly = true;
        this._col_Position.Width = 74;
        base.AcceptButton = this._btAdd;
        base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
        base.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
        base.CancelButton = this._btClose;
        base.ClientSize = new System.Drawing.Size(898, 537);
        base.Controls.Add(this._btCopy);
        base.Controls.Add(this._btExport);
        base.Controls.Add(this._grid);
        base.Controls.Add(this._cbGroup);
        base.Controls.Add(this._cbCategories);
        base.Controls.Add(this._btClose);
        base.Controls.Add(this._btDelete);
        base.Controls.Add(this._btEdit);
        base.Controls.Add(this._btImport);
        base.Controls.Add(this._btAdd);
        base.Name = "f_template_folder_list";
        this.Text = "Quản lý loại Hồ sơ";
        base.Load += new System.EventHandler(f_template_folder_list_Load);
        ((System.ComponentModel.ISupportInitialize)this._grid).EndInit();
        base.ResumeLayout(false);
    }
}
