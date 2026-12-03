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
using Models.Helpers;
using Models.Interfaces.Client;
using Models.Models.Client;
using Models.ResourceFiles.Client;
using Models.ResourceFiles.Messages;
using Sunny.UI;

namespace GD.KhachHang;

public class GD_KhachHang_TenDuLieu_Search_Manage : BaseForm
{
    private IClientBusiness _business;

    private IContainer components;

    private Grid5491 _grid;

    private Button_5491 _btAdd;

    private Button_5491 _btClose;

    private Button_5491 _btDelete;

    private Button_5491 _btEdit;

    private DataGridViewTextBoxColumn _colTitle;

    private DataGridViewCheckBoxColumn _colIsShow;

    private DataGridViewTextBoxColumn _colPosition;

    public Action CallBack { get; set; }

    public GD_KhachHang_TenDuLieu_Search_Manage(IClientBusiness business)
    {
        InitializeComponent();
        _business = business;
    }

    private void F_Client_Attribute_Search_Manage_Load(object sender, EventArgs e)
    {
        _business.Init(this);
        LoadData();
        _grid.ApplyModernStyle();
    }

    private void _btAdd_Click(object sender, EventArgs e)
    {
        GD_KhachHang_TenDuLieu_Search_Add f_Client_Attribute_Search_Add = MauBieuIoc.Kernel.Get<GD_KhachHang_TenDuLieu_Search_Add>(new IParameter[0]);
        f_Client_Attribute_Search_Add.Init(_grid.GetNextPosition());
        f_Client_Attribute_Search_Add.UpdateSuccessHanlder = (GD_KhachHang_TenDuLieu_Search_Add.UpdateSuccess)Delegate.Combine(f_Client_Attribute_Search_Add.UpdateSuccessHanlder, (GD_KhachHang_TenDuLieu_Search_Add.UpdateSuccess)delegate
        {
            LoadData();
        });
        f_Client_Attribute_Search_Add.ShowDialog();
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
        List<ClientAttributeSearchViewModel> selectedRows = _grid.GetSelectedRows<ClientAttributeSearchViewModel>();
        if (selectedRows.Count > 0)
        {
            List<Guid> list = new List<Guid>();
            foreach (ClientAttributeSearchViewModel item in selectedRows)
            {
                list.Add(item.Id);
            }
            //if (ShowConfirm(ClientRes.ConfirmDelete) == DialogResult.Yes)
            if (this.ShowAskDialog("Chú ý", ClientRes.ConfirmDelete, UIStyle.Orange, false))
            {
                _business.DeleteAttributeSearch(FormCore.User, list, delegate
                {
                    LoadData();
                });
            }
        }
        else
        {
            //ShowMessage(ClientRes.RequireSelectAttribute);
            this.ShowWarningDialog(Res_Warning.ConfirmTitle, ClientRes.RequireSelectAttribute, UIStyle.Orange, true, 3000);
        }
    }

    private void _btClose_Click(object sender, EventArgs e)
    {
        Close();
    }

    private void F_FormClosing(object sender, FormClosingEventArgs e)
    {
        CallBack?.Invoke();
    }

    private void LoadData()
    {
        // remove old switches before reload
        foreach (Control c in _grid.Controls.OfType<Controls.Controls.Btn_Switch>().ToList())
        {
            c.Dispose();
        }
        _business.GetAttributeSearchs(FormCore.User, delegate (IEnumerable<ClientAttributeSearchViewModel> attributes)
        {
            if (attributes != null)
            {
                _grid.ClearRows();
                foreach (ClientAttributeSearchViewModel item in attributes.OrderBy((ClientAttributeSearchViewModel m) => m.Position))
                {
                    DataGridViewRow dataGridViewRow = _grid.AddRow(item);
                    dataGridViewRow.Cells[_colTitle.Index].Value = item.Title;
                    dataGridViewRow.Cells[_colPosition.Index].Value = item.Position;
                    dataGridViewRow.Cells[_colIsShow.Index].Value = item.IsShow;

                    // overlay a Btn_Switch on top of this cell
                    var sw = new Controls.Controls.Btn_Switch
                    {
                        Label = string.Empty,
                        Checked = item.IsShow,
                        Tag = item,
                        Height = 18,
                        Width = 42
                    };
                    sw.CheckedChanged += (s, e) =>
                    {
                        if (!(s is Controls.Controls.Btn_Switch bs)) return;
                        var vm = bs.Tag as ClientAttributeSearchViewModel;
                        if (vm == null) return;
                        vm.IsShow = bs.Checked;
                        // Update in place without reloading to avoid freeze
                        var row = _grid.Rows.Cast<DataGridViewRow>().FirstOrDefault(r => ReferenceEquals(r.Tag, vm));
                        if (row != null)
                        {
                            row.Cells[_colIsShow.Index].Value = vm.IsShow;
                        }
                        var edit = new EditAttributeSearchModel { Id = vm.Id, Title = vm.Title, Position = vm.Position, IsShow = vm.IsShow };
                        _business.UpdateAttributeSearch(FormCore.User, edit, null);
                    };
                    _grid.Controls.Add(sw);
                    PositionSwitch(sw, dataGridViewRow);
                }
                _grid.ClearSelection();
                HookLayoutEvents();
            }
        });
    }

    private void HookLayoutEvents()
    {
        // hook once
        _grid.Scroll -= Grid_RepositionSwitches;
        _grid.Resize -= Grid_RepositionSwitches;
        _grid.RowHeightChanged -= Grid_RowHeightChanged;
        _grid.ColumnWidthChanged -= Grid_ColumnWidthChanged;

        _grid.Scroll += Grid_RepositionSwitches;
        _grid.Resize += Grid_RepositionSwitches;
        _grid.RowHeightChanged += Grid_RowHeightChanged;
        _grid.ColumnWidthChanged += Grid_ColumnWidthChanged;
    }

    private void Grid_RepositionSwitches(object sender, EventArgs e)
    {
        foreach (var sw in _grid.Controls.OfType<Controls.Controls.Btn_Switch>())
        {
            var vm = sw.Tag as ClientAttributeSearchViewModel;
            if (vm == null) continue;
            var row = _grid.Rows.Cast<DataGridViewRow>().FirstOrDefault(r => ReferenceEquals(r.Tag, vm));
            if (row != null) PositionSwitch(sw, row);
        }
    }

    private void Grid_RowHeightChanged(object sender, DataGridViewRowEventArgs e)
    {
        foreach (var sw in _grid.Controls.OfType<Controls.Controls.Btn_Switch>())
        {
            var vm = sw.Tag as ClientAttributeSearchViewModel;
            if (vm == null) continue;
            if (ReferenceEquals(e.Row.Tag, vm)) PositionSwitch(sw, e.Row);
        }
    }

    private void Grid_ColumnWidthChanged(object sender, DataGridViewColumnEventArgs e)
    {
        if (e.Column == _colIsShow)
        {
            Grid_RepositionSwitches(sender, EventArgs.Empty);
        }
    }

    private void PositionSwitch(Controls.Controls.Btn_Switch sw, DataGridViewRow row)
    {
        Rectangle rect = _grid.GetCellDisplayRectangle(_colIsShow.Index, row.Index, true);
        int w = Math.Min(42, Math.Max(30, rect.Width - 6));
        int h = Math.Min(18, Math.Max(16, rect.Height - 6));
        int x = rect.X + (rect.Width - w) / 2;
        int y = rect.Y + (rect.Height - h) / 2;
        sw.SetBounds(x, y, w, h);
        sw.Visible = rect.Height > 0 && rect.Width > 0;
    }

    private void Edit()
    {
        ClientAttributeSearchViewModel selectedRow = _grid.GetSelectedRow<ClientAttributeSearchViewModel>();
        if (selectedRow != null)
        {
            _ = selectedRow.Id;
            if (selectedRow.Id != Guid.Empty)
            {
                GD_KhachHang_TenDuLieu_Search_Edit f_Client_Attribute_Search_Edit = MauBieuIoc.Kernel.Get<GD_KhachHang_TenDuLieu_Search_Edit>(new IParameter[0]);
                f_Client_Attribute_Search_Edit.Init(selectedRow.Id);
                f_Client_Attribute_Search_Edit.UpdateSuccessHanlder = (GD_KhachHang_TenDuLieu_Search_Edit.UpdateSuccess)Delegate.Combine(f_Client_Attribute_Search_Edit.UpdateSuccessHanlder, (GD_KhachHang_TenDuLieu_Search_Edit.UpdateSuccess)delegate
                {
                    LoadData();
                });
                f_Client_Attribute_Search_Edit.ShowDialog();
                return;
            }
        }
        //ShowMessage(ClientRes.RequireSelectAttribute);
        this.ShowErrorTip(ClientRes.RequireSelectAttribute);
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
        System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
        System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle5 = new System.Windows.Forms.DataGridViewCellStyle();
        System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle6 = new System.Windows.Forms.DataGridViewCellStyle();
        System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
        System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(GD_KhachHang_TenDuLieu_Search_Manage));
        this._grid = new Controls.Controls.Grid5491();
        this._colTitle = new System.Windows.Forms.DataGridViewTextBoxColumn();
        this._colIsShow = new System.Windows.Forms.DataGridViewCheckBoxColumn();
        this._colPosition = new System.Windows.Forms.DataGridViewTextBoxColumn();
        this._btAdd = new Controls.Controls.Button_5491();
        this._btClose = new Controls.Controls.Button_5491();
        this._btDelete = new Controls.Controls.Button_5491();
        this._btEdit = new Controls.Controls.Button_5491();
        ((System.ComponentModel.ISupportInitialize)(this._grid)).BeginInit();
        this.SuspendLayout();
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
        this._grid.AutoSizeRowsMode = System.Windows.Forms.DataGridViewAutoSizeRowsMode.None;
        this._grid.BackgroundColor = System.Drawing.Color.White;
        this._grid.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Single;
        dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
        dataGridViewCellStyle2.BackColor = Color.FromArgb(235, 243, 255);//System.Drawing.SystemColors.Control;
        dataGridViewCellStyle2.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
        dataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.WindowText;
        dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
        dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
        dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
        this._grid.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
        this._grid.ColumnHeadersHeight = 28;
        this._grid.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
        this._grid.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this._colTitle,
            this._colIsShow,
            this._colPosition});
        dataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
        dataGridViewCellStyle4.BackColor = System.Drawing.SystemColors.Window;
        dataGridViewCellStyle4.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
        dataGridViewCellStyle4.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(48)))), ((int)(((byte)(48)))));
        dataGridViewCellStyle4.SelectionBackColor = System.Drawing.SystemColors.Highlight;
        dataGridViewCellStyle4.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
        dataGridViewCellStyle4.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
        this._grid.DefaultCellStyle = dataGridViewCellStyle4;
        this._grid.EnableHeadersVisualStyles = false;
        this._grid.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
        this._grid.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(80)))), ((int)(((byte)(160)))), ((int)(((byte)(255)))));
        this._grid.Location = new System.Drawing.Point(13, 35);
        this._grid.Name = "_grid";
        this._grid.ReadOnly = true;
        dataGridViewCellStyle5.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
        dataGridViewCellStyle5.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(243)))), ((int)(((byte)(255)))));
        dataGridViewCellStyle5.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
        dataGridViewCellStyle5.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(48)))), ((int)(((byte)(48)))));
        dataGridViewCellStyle5.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(80)))), ((int)(((byte)(160)))), ((int)(((byte)(255)))));
        dataGridViewCellStyle5.SelectionForeColor = System.Drawing.Color.White;
        dataGridViewCellStyle5.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
        this._grid.RowHeadersDefaultCellStyle = dataGridViewCellStyle5;
        dataGridViewCellStyle6.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
        dataGridViewCellStyle6.BackColor = System.Drawing.Color.White;
        this._grid.RowsDefaultCellStyle = dataGridViewCellStyle6;
        this._grid.AlternatingRowsDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(235, 243, 255);
        this._grid.RowTemplate.Height = 25;
        this._grid.RowTemplate.Height = 24;
        this._grid.DefaultCellStyle.Padding = new System.Windows.Forms.Padding(0, 2, 0, 2);
        this._grid.SelectedIndex = -1;
        this._grid.Size = new System.Drawing.Size(550, 295);
        this._grid.StripeEvenColor = System.Drawing.Color.Empty;
        this._grid.StripeOddColor = System.Drawing.Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(243)))), ((int)(((byte)(255)))));
        this._grid.TabIndex = 0;
        this._grid.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this._grid_CellDoubleClick);
        // 
        // _colTitle
        // 
        this._colTitle.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
        this._colTitle.FillWeight = 5.686043F;
        this._colTitle.HeaderText = "Tên dữ liệu";
        this._colTitle.Name = "_colTitle";
        this._colTitle.ReadOnly = true;
        // 
        // _colIsShow
        // 
        dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
        dataGridViewCellStyle3.NullValue = false;
        dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
        this._colIsShow.DefaultCellStyle = dataGridViewCellStyle3;
        this._colIsShow.HeaderText = "Hiển thị";
        this._colIsShow.Name = "_colIsShow";
        this._colIsShow.ReadOnly = true;
        this._colIsShow.Resizable = System.Windows.Forms.DataGridViewTriState.True;
        this._colIsShow.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic;
        // 
        // _colPosition
        // 
        this._colPosition.HeaderText = "Vị trí";
        this._colPosition.Name = "_colPosition";
        this._colPosition.ReadOnly = true;
        // 
        // _btAdd
        // 
        this._btAdd.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
        this._btAdd.ButtonType = global::Controls.Controls.ButtonType.Add;
        this._btAdd.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));


        this._btAdd.Location = new System.Drawing.Point(12, 338);
        this._btAdd.Name = "_btAdd";
        this._btAdd.Padding = new System.Windows.Forms.Padding(0, 0, 5, 0);
        this._btAdd.Size = new System.Drawing.Size(80, 32);
        this._btAdd.SymbolColor = Color.FromArgb(189, 38, 55);
        this._btAdd.TabIndex = 1;
        this._btAdd.Text = "&Thêm";

        //this._btAdd.UseVisualStyleBackColor = true;
        this._btAdd.Click += new System.EventHandler(this._btAdd_Click);
        // 
        // _btClose
        // 
        this._btClose.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
        this._btClose.ButtonType = global::Controls.Controls.ButtonType.Close;
        this._btClose.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));

        this._btClose.Location = new System.Drawing.Point(484, 338);
        this._btClose.Name = "_btClose";
        this._btClose.Padding = new System.Windows.Forms.Padding(0, 0, 5, 0);
        this._btClose.Size = new System.Drawing.Size(80, 32);
        this._btClose.TabIndex = 2;
        this._btClose.Text = "Đón&g";

        //this._btClose.UseVisualStyleBackColor = true;
        this._btClose.Click += new System.EventHandler(this._btClose_Click);
        // 
        // _btDelete
        // 
        this._btDelete.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
        this._btDelete.ButtonType = global::Controls.Controls.ButtonType.Delete;
        this._btDelete.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
        this._btDelete.Location = new System.Drawing.Point(177, 338);
        this._btDelete.Name = "_btDelete";
        this._btDelete.Padding = new System.Windows.Forms.Padding(0, 0, 5, 0);
        this._btDelete.Size = new System.Drawing.Size(73, 32);
        this._btDelete.TabIndex = 3;
        this._btDelete.Text = "&Xóa";
        //this._btDelete.UseVisualStyleBackColor = true;
        this._btDelete.Click += new System.EventHandler(this._btDelete_Click);
        // 
        // _btEdit
        // 
        this._btEdit.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
        this._btEdit.ButtonType = global::Controls.Controls.ButtonType.Edit;
        this._btEdit.Style = Sunny.UI.UIStyle.Blue;
        this._btEdit.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
        this._btEdit.Location = new System.Drawing.Point(98, 338);
        this._btEdit.Name = "_btEdit";
        this._btEdit.Padding = new System.Windows.Forms.Padding(0, 0, 5, 0);
        this._btEdit.Size = new System.Drawing.Size(73, 32);
        this._btEdit.TabIndex = 4;
        this._btEdit.Text = "&Sửa";
        this._btEdit.Symbol = 563628;
        this._btEdit.SymbolColor = Color.FromArgb(189, 38, 55);
        //this._btEdit.UseVisualStyleBackColor = true;
        this._btEdit.Click += new System.EventHandler(this._btEdit_Click);
        // 
        // F_Client_Attribute_Search_Manage
        // 
        // Scale theo DPI màn hình (trước đây None: không scale). Ở 100% hệ số = 1, không đổi gì.
        this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
        this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
        this.ClientSize = new System.Drawing.Size(575, 382);
        this.Controls.Add(this._btEdit);
        this.Controls.Add(this._btDelete);
        this.Controls.Add(this._btClose);
        this.Controls.Add(this._btAdd);
        this.Controls.Add(this._grid);
        this.Name = "F_Client_Attribute_Search_Manage";
        this.Text = "Cấu hình thông tin tìm kiếm khách hàng";
        this.ZoomScaleRect = new System.Drawing.Rectangle(15, 15, 575, 382);
        this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.F_FormClosing);
        this.Load += new System.EventHandler(this.F_Client_Attribute_Search_Manage_Load);
        ((System.ComponentModel.ISupportInitialize)(this._grid)).EndInit();
        this.ResumeLayout(false);

    }
}
