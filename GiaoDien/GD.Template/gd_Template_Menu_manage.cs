using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Reflection;
using System.Windows.Forms;
using Controls.Controls;
using Controls.Forms;
using Controls.Interfaces;
using Ninject;
using Ninject.Parameters;
using Models.Enums;
using Models.Helpers;
using Models.Interfaces.Core;
using Models.Interfaces.Template;
using Models.Models.Core;
using Models.Models.Template;
using Models.ResourceFiles.Messages;
using Models.ResourceFiles.Template;
using Sunny.UI;
using Models.ResourceFiles.Core;
using Controls.Controls;

namespace GD.Template;

public class gd_Template_Menu_manage : BaseForm
{
    private ITemplateModuleService _templateModuleService;

    private ITemplateCategoryService _templateCategoryService;

    private ITemplateExportBusiness _templateExportBusiness;

    private IImportBusiness _importBusiness;

    private IContainer components;

    // Prevent recursion while loading data
    private bool _suppressSwitchSave = false;

    private Button_5491 _btAdd;

    private Button_5491 _btDelete;

    private Button_5491 _btClose;

    private Button_5491 _btEdit;

    private Grid5491 _grid;

    private DataGridViewTextBoxColumn _col_Title;

    private Controls.Controls.DataGridViewSwitchColumn _col_Show;

    private DataGridViewTextBoxColumn _col_Position;
    private DataGridViewImageColumn _col_Image;

    private Button_5491 _btExport;

    private Button_5491 _btImport;

    private SaveFileDialog saveFileMain;

    public gd_Template_Menu_manage(ITemplateModuleService templateModuleService, ITemplateCategoryService templateCategoryService, ITemplateExportBusiness templateExportBusiness, IImportBusiness importBusiness)
    {
        InitializeComponent();
        _templateModuleService = templateModuleService;
        _templateCategoryService = templateCategoryService;
        _templateExportBusiness = templateExportBusiness;
        _importBusiness = importBusiness;
    }

    private void f_template_module_list_Load(object sender, EventArgs e)
    {
        _templateExportBusiness.Init(this, FormCore.User);
        
        // Example of using the new helper (alternative approach):
        // _col_Show = DataGridViewSwitchHelper.AddSwitchColumnWithService<ModuleListItemModel>(
        //     _grid, 2, "Hiển thị", 60,
        //     () => GetUser(),
        //     () => GetMain(),
        //     _templateModuleService,
        //     LoadData
        // );
        
        LoadData();
    }

    private void _btAdd_Click(object sender, EventArgs e)
    {
        gd_Template_Menu_add obj = MauBieuIoc.Kernel.Get<gd_Template_Menu_add>(new IParameter[0]);
        obj.Init(_grid.GetNextPosition());
        obj.SuccessCallBack = delegate
        {
            LoadData();
        };
        obj.ShowDialog();
    }

    private void _btEdit_Click(object sender, EventArgs e)
    {
        Edit();
    }

    private void _grid_DoubleClick(object sender, EventArgs e)
    {
        Edit();
    }

    private void _btDelete_Click(object sender, EventArgs e)
    {
        List<ModuleListItemModel> selectedRows = _grid.GetSelectedRows<ModuleListItemModel>();
        if (selectedRows != null && selectedRows.Count > 0)
        {
            //if (MessageBox.Show(Res_Warning.DeleteMessage, Res_Warning.DeleteTitle, MessageBoxButtons.YesNo) == DialogResult.Yes)
            if (this.ShowAskDialog(Res_Warning.ConfirmTitle, Res_Warning.DeleteTitle, UIStyle.Orange, false))
            {
                ResponseModel responseModel = new ResponseModel();
                responseModel = _templateModuleService.DeleteModule(FormCore.User, selectedRows.Select((ModuleListItemModel m) => m.Id));
                if (responseModel.Status != Status.Success)
                {
                    //ShowMessage(responseModel.Message);
                    this.ShowWarningTip(responseModel.Message);
                }
                LoadData();
                this.ShowSuccessTip(Res_Messages.DeleteSuccess);
                FormCore.MainForm.ReloadMenu();
            }
        }
        else
        {
            this.ShowWarningDialog(Res_Warning.ConfirmTitle, TemplateRes.NoItemSelected, UIStyle.Orange, true, 3000);
        }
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
            foreach (ModuleListItemModel module in _templateModuleService.GetModules(GetUser()))
            {
                DataGridViewRow dataGridViewRow = _grid.AddRow(module);
                dataGridViewRow.Tag = module;
                dataGridViewRow.Cells[_col_Show.Index].Value = module.Show;
                dataGridViewRow.Cells[_col_Title.Index].Value = module.Title;
                dataGridViewRow.Cells[_col_Position.Index].Value = module.Position;
                //dataGridViewRow.Cells[_col_Image.Index].Value = IconsMenu.ic_work;
                Bitmap menuIcon = null;
                if (string.IsNullOrEmpty(module.ImgMenu))
                {
                    menuIcon = IconsMenu.ic_work;
                }
                else
                {
                    var propertyInfo = typeof(IconsMenu).GetProperty(module.ImgMenu, BindingFlags.Static | BindingFlags.Public);
                    if (propertyInfo != null)
                    {
                        menuIcon = propertyInfo.GetValue(null, null) as Bitmap;

                        if (menuIcon == null)
                        {
                            menuIcon = IconsMenu.ic_work;
                        }
                    }
                    else
                    {
                        menuIcon = IconsMenu.ic_work;
                    }
                }
                dataGridViewRow.Cells[_col_Image.Index].Value = ResizeIcon(menuIcon, 24, 24);
            }
        }
        finally
        {
            _suppressSwitchSave = false;
        }
    }

    private void Edit()
    {
        ModuleListItemModel selectedRow = _grid.GetSelectedRow<ModuleListItemModel>();
        if (selectedRow != null)
        {
            gd_Template_Menu_edit obj = MauBieuIoc.Kernel.Get<gd_Template_Menu_edit>(new IParameter[0]);
            obj.Init(selectedRow.Id);
            obj.SuccessCallBack = delegate
            {
                LoadData();
            };
            obj.ShowDialog();
        }
        else
        {
            this.ShowWarningDialog(Res_Warning.ConfirmTitle, TemplateRes.NoItemSelected, UIStyle.Orange, true, 3000);
        }
    }

    private void _btExport_Click(object sender, EventArgs e)
    {
        ModuleListItemModel selectedRow = _grid.GetSelectedRow<ModuleListItemModel>();
        if (selectedRow != null)
        {
            ILoading loading = MauBieuIoc.Kernel.Get<ILoading>(new IParameter[0]).Init(this);
            _templateExportBusiness.ShowMessages = delegate (string txt)
            {
                //ShowMessage(txt);
                this.ShowSuccessDialog("Export", txt, UIStyle.Green, true, 3000);
            };
            _templateExportBusiness.ShowErrors = delegate (string txt)
            {
                this.ShowErrorDialog(Res_Warning.ErrorTitle, txt, UIStyle.Red, true, 3000);
            };
            _templateExportBusiness.ExportModule(FormCore.User, loading, _templateCategoryService, selectedRow);
        }
        else
        {
            this.ShowWarningDialog(Res_Warning.ConfirmTitle, "Vui lòng chọn Module", UIStyle.Orange, true, 3000);
        }
    }

    private void _btImport_Click(object sender, EventArgs e)
    {
        ILoading loading = MauBieuIoc.Kernel.Get<ILoading>(new IParameter[0]).Init(this);
        _importBusiness.ShowMessages = delegate (string txt)
        {
            this.ShowSuccessDialog("Import", txt, UIStyle.Green, true, 3000);
        };
        _importBusiness.ShowErrors = delegate (string txt)
        {
            this.ShowErrorDialog(Res_Warning.ErrorTitle, txt, UIStyle.Red, true, 3000);

        };
        _importBusiness.ImportModule(FormCore.User, loading, _templateModuleService, _templateCategoryService, delegate
        {
            LoadData();
            FormCore.MainForm.ReloadMenu();
        });
    }

    // Save Show flag when cell value changed (no direct FormCore access)
    private void _grid_CellValueChanged_SaveShow(object sender, DataGridViewCellEventArgs e)
    {
        if (_suppressSwitchSave) return;
        if (e.RowIndex < 0 || e.ColumnIndex != _col_Show.Index) return;
        try
        {
            var row = _grid.Rows[e.RowIndex];
            var tag = row?.Tag as ModuleListItemModel;
            if (tag == null) return;

            bool newVal = false;
            var cellVal = row.Cells[_col_Show.Index].Value;
            if (cellVal != null && cellVal != DBNull.Value) bool.TryParse(cellVal.ToString(), out newVal);

            // Build edit model and call service (User from BaseForm protected property via this)
            var edit = new ModuleEditModel
            {
                Id = tag.Id,
                Title = tag.Title,
                Position = tag.Position,
                IsShow = newVal,
                ImgMenu = tag.ImgMenu
            };

            var svc = MauBieuIoc.Kernel.Get<ITemplateModuleService>(new IParameter[0]);
            var resp = svc.UpdateModule(GetUser(), edit);
            if (resp.Status == Status.Success)
            {
                // Chỉ cập nhật dòng vừa gạt, không nạp lại cả lưới: giữ nguyên chỗ đang cuộn và dòng đang chọn.
                tag.Show = newVal;
                GetMain()?.ReloadMenu();
            }
            else
            {
                RevertSwitch(row.Cells[_col_Show.Index], tag.Show);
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
        System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(GD.Template.gd_Template_Menu_manage));
        System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle = new System.Windows.Forms.DataGridViewCellStyle();
        System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
        System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
        this._btAdd = new Controls.Controls.Button_5491();
        this._btDelete = new Controls.Controls.Button_5491();
        this._btClose = new Controls.Controls.Button_5491();
        this._btEdit = new Controls.Controls.Button_5491();
        this._grid = new Controls.Controls.Grid5491();
        this._col_Title = new System.Windows.Forms.DataGridViewTextBoxColumn();
        this._col_Show = new Controls.Controls.DataGridViewSwitchColumn();
        this._col_Position = new System.Windows.Forms.DataGridViewTextBoxColumn();
        this._btExport = new Controls.Controls.Button_5491();
        this._btImport = new Controls.Controls.Button_5491();
        this.saveFileMain = new System.Windows.Forms.SaveFileDialog();
        this._col_Image = new DataGridViewImageColumn();
        ((System.ComponentModel.ISupportInitialize)this._grid).BeginInit();
        base.SuspendLayout();
        this._btAdd.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
        this._btAdd.ButtonType = global::Controls.Controls.ButtonType.Add;
        this._btAdd.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
        this._btAdd.Location = new System.Drawing.Point(10, 377);
        this._btAdd.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
        this._btAdd.Name = "_btAdd";
        this._btAdd.Padding = new System.Windows.Forms.Padding(0, 0, 5, 0);
        this._btAdd.Size = new System.Drawing.Size(84, 32);
        this._btAdd.TabIndex = 1;
        this._btAdd.Text = "&Thêm";
        this._btAdd.Click += new System.EventHandler(_btAdd_Click);
        this._btDelete.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
        this._btDelete.ButtonType = global::Controls.Controls.ButtonType.Delete;
        this._btDelete.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
        this._btDelete.Location = new System.Drawing.Point(184, 377);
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
        this._btClose.Location = new System.Drawing.Point(649, 377);
        this._btClose.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
        this._btClose.Name = "_btClose";
        this._btClose.Padding = new System.Windows.Forms.Padding(0, 0, 5, 0);
        this._btClose.Size = new System.Drawing.Size(100, 32);
        this._btClose.TabIndex = 1;
        this._btClose.Text = "Đón&g";
        this._btClose.Click += new System.EventHandler(_btClose_Click);
        this._btEdit.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
        this._btEdit.ButtonType = global::Controls.Controls.ButtonType.Edit;
        this._btEdit.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
        this._btEdit.Location = new System.Drawing.Point(102, 377);
        this._btEdit.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
        this._btEdit.Name = "_btEdit";
        this._btEdit.Padding = new System.Windows.Forms.Padding(0, 0, 5, 0);
        this._btEdit.Size = new System.Drawing.Size(74, 32);
        this._btEdit.TabIndex = 1;
        this._btEdit.Text = "&Sửa";
        this._btEdit.Click += new System.EventHandler(_btEdit_Click);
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
        this._grid.Columns.AddRange(this._col_Title, this._col_Image, this._col_Show, this._col_Position);
        dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
        dataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.Window;
        dataGridViewCellStyle2.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
        dataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.ControlText;
        dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
        dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
        dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
        this._grid.DefaultCellStyle = dataGridViewCellStyle2;
        this._col_Image.HeaderText = "Icon Menu";
        this._col_Image.Name = "_col_Image";
        this._col_Image.ReadOnly = true;
        this._grid.Location = new System.Drawing.Point(10, 37);
        this._grid.Margin = new System.Windows.Forms.Padding(2);
        this._grid.Name = "_grid";
        this._grid.ReadOnly = true;
        dataGridViewCellStyle3.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
        dataGridViewCellStyle3.BackColor = System.Drawing.Color.White;
        this._grid.RowsDefaultCellStyle = dataGridViewCellStyle3;
        this._grid.AlternatingRowsDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(235, 243, 255);
        this._grid.RowTemplate.Height = 28;
        this._grid.Size = new System.Drawing.Size(742, 330);
        this._grid.TabIndex = 4;
        this._grid.DoubleClick += new System.EventHandler(_grid_DoubleClick);
        this._grid.CellValueChanged += new System.Windows.Forms.DataGridViewCellEventHandler(this._grid_CellValueChanged_SaveShow);
        this._col_Title.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
        this._col_Title.HeaderText = "Tên Menu";
        this._col_Title.Name = "_col_Title";
        this._col_Title.ReadOnly = true;
        this._col_Show.HeaderText = "Hiển thị";
        this._col_Show.Name = "_col_Show";
        this._col_Show.ReadOnly = true;
        this._col_Show.Resizable = System.Windows.Forms.DataGridViewTriState.True;
        this._col_Show.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic;
        this._col_Show.Width = 60;
        this._col_Position.HeaderText = "Vị trí";
        this._col_Position.Name = "_col_Position";
        this._col_Position.ReadOnly = true;
        this._col_Position.Width = 57;
        this._btExport.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
        this._btExport.ButtonType = global::Controls.Controls.ButtonType.Upload;
        this._btExport.Font = new System.Drawing.Font("Microsoft Sans Serif", 11f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
        this._btExport.Location = new System.Drawing.Point(362, 377);
        this._btExport.Name = "_btExport";
        this._btExport.Padding = new System.Windows.Forms.Padding(0, 0, 5, 0);
        this._btExport.Size = new System.Drawing.Size(86, 32);
        this._btExport.TabIndex = 10;
        this._btExport.Text = "&Xuất";
        this._btExport.Click += new System.EventHandler(_btExport_Click);
        this._btImport.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
        this._btImport.ButtonType = global::Controls.Controls.ButtonType.Download;
        this._btImport.DialogResult = System.Windows.Forms.DialogResult.No;
        this._btImport.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
        this._btImport.Location = new System.Drawing.Point(266, 377);
        this._btImport.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
        this._btImport.Name = "_btImport";
        this._btImport.Padding = new System.Windows.Forms.Padding(0, 0, 5, 0);
        this._btImport.Size = new System.Drawing.Size(89, 32);
        this._btImport.TabIndex = 9;
        this._btImport.Text = "&Nhập";
        this._btImport.Click += new System.EventHandler(_btImport_Click);
        this.saveFileMain.Filter = "Backup file (*.apcz)|*.apcz";
        base.AcceptButton = this._btAdd;
        base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
        base.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
        base.CancelButton = this._btClose;
        base.ClientSize = new System.Drawing.Size(764, 423);
        base.Controls.Add(this._btExport);
        base.Controls.Add(this._btImport);
        base.Controls.Add(this._grid);
        base.Controls.Add(this._btClose);
        base.Controls.Add(this._btDelete);
        base.Controls.Add(this._btEdit);
        base.Controls.Add(this._btAdd);
        base.Name = "f_template_module_list";
        this.Text = "Quản lý Menu";
        base.Load += new System.EventHandler(f_template_module_list_Load);
        ((System.ComponentModel.ISupportInitialize)this._grid).EndInit();
        base.ResumeLayout(false);
    }
}
