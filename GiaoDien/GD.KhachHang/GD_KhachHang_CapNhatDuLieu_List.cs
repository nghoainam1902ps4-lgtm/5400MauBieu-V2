using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using Controls.Controls;
using Controls.Forms;
using Ninject;
using Ninject.Parameters;
using Models.Helpers;
using Models.Interfaces.Client;
using Models.Models.Client;
using Models.Models.Core;
using Models.ResourceFiles.Client;
using Sunny.UI;

namespace GD.KhachHang;

public class GD_KhachHang_CapNhatDuLieu_List : BaseForm
{
    private IClientService _clientservice;

    private Guid _clientId;

    private IContainer components;

    private Grid5491 _grid;

    private Button_5491 _btClose;

    private Button_5491 _btSave;

    private Button_5491 _btShow;

    private DataGridViewTextBoxColumn _col_Title;

    private DataGridViewTextBoxColumn _col_Value;

    public GD_KhachHang_CapNhatDuLieu_List(IClientService clientservice)
    {
        InitializeComponent();
        _clientservice = clientservice;
    }

    private void F_Client_Client_Attribute_List_Load(object sender, EventArgs e)
    {
        LoadData(_clientId);
    }

    public void LoadData(Guid _clientId)
    {
        this._clientId = _clientId;
        _grid.ClearRows();
        foreach (ClientAttributeValueListItemModel item in _clientservice.GetAttributeClient(FormCore.User, _clientId))
        {
            DataGridViewRow dataGridViewRow = _grid.AddRow(item);
            dataGridViewRow.Cells[_col_Title.Index].Value = item.Title;
            dataGridViewRow.Cells[_col_Value.Index].Value = item.Value;
        }
    }

    private void _btSave_Click(object sender, EventArgs e)
    {
        ResponseModel responseModel = _clientservice.UpdateClientInfo(FormCore.User, _clientId, GetClientInfoList());
        //ShowMessage(responseModel.Message);
        this.ShowSuccessTip(responseModel.Message);
    }

    private List<InfoClientUpdateItemModel> GetClientInfoList()
    {
        List<InfoClientUpdateItemModel> list = new List<InfoClientUpdateItemModel>();
        _grid.EndEdit();
        foreach (DataGridViewRow item in (IEnumerable)_grid.Rows)
        {
            if (item.Tag is ClientAttributeValueListItemModel clientAttributeValueListItemModel)
            {
                string text = item.Cells[_col_Value.Index].Value as string;
                list.Add(new InfoClientUpdateItemModel
                {
                    Id = clientAttributeValueListItemModel.AttributeId,
                    Value = (text ?? string.Empty)
                });
            }
        }
        return list;
    }

    private void _btShow_Click(object sender, EventArgs e)
    {
        GD_KhachHang_DanhSach_List f_Client_Asset_List = MauBieuIoc.Kernel.Get<GD_KhachHang_DanhSach_List>(new IParameter[0]);
        _ = _clientId;
        if (_clientId == Guid.Empty)
        {
            //ShowMessage(ClientRes.NotFoundClient);
            this.ShowErrorTip(ClientRes.NotFoundClient);
            return;
        }
        f_Client_Asset_List.Init(_clientId);
        f_Client_Asset_List.ShowDialog();
    }

    private void _btClose_Click(object sender, EventArgs e)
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle5 = new System.Windows.Forms.DataGridViewCellStyle();
            this._grid = new Controls.Controls.Grid5491();
            this._col_Title = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this._col_Value = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this._btClose = new Controls.Controls.Button_5491();
            this._btSave = new Controls.Controls.Button_5491();
            this._btShow = new Controls.Controls.Button_5491();
            ((System.ComponentModel.ISupportInitialize)(this._grid)).BeginInit();
            this.SuspendLayout();
            // 
            // _grid
            // 
            this._grid.AllowUserToAddRows = false;
            this._grid.AllowUserToDeleteRows = false;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(235, 243, 255);
        this._grid.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            this._grid.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this._grid.AutoSizeRowsMode = System.Windows.Forms.DataGridViewAutoSizeRowsMode.AllCells;
            this._grid.BackgroundColor = System.Drawing.Color.White;
            this._grid.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Single;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
        dataGridViewCellStyle2.BackColor = System.Drawing.Color.FromArgb(235, 243, 255);
        dataGridViewCellStyle2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this._grid.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            this._grid.ColumnHeadersHeight = 32;
            this._grid.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this._grid.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this._col_Title,
            this._col_Value});
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            dataGridViewCellStyle3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(48)))), ((int)(((byte)(48)))));
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this._grid.DefaultCellStyle = dataGridViewCellStyle3;
            this._grid.EnableHeadersVisualStyles = false;
            this._grid.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this._grid.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(80)))), ((int)(((byte)(160)))), ((int)(((byte)(255)))));
            this._grid.Location = new System.Drawing.Point(12, 35);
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
        dataGridViewCellStyle5.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this._grid.RowsDefaultCellStyle = dataGridViewCellStyle5;
            this._grid.RowTemplate.Height = 25;
            this._grid.SelectedIndex = -1;
            this._grid.Size = new System.Drawing.Size(830, 450);
            this._grid.TabIndex = 0;
            // 
            // _col_Title
            // 
            this._col_Title.HeaderText = "Tên dữ liệu";
            this._col_Title.Name = "_col_Title";
            this._col_Title.ReadOnly = true;
            this._col_Title.Width = 300;
            // 
            // _col_Value
            // 
            this._col_Value.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this._col_Value.HeaderText = "Dữ liệu";
            this._col_Value.Name = "_col_Value";
            // 
            // _btClose
            // 
            this._btClose.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this._btClose.ButtonType = global::Controls.Controls.ButtonType.Close;
            this._btClose.Cursor = System.Windows.Forms.Cursors.Hand;
            this._btClose.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this._btClose.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(80)))), ((int)(((byte)(80)))));
            this._btClose.FillColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(80)))), ((int)(((byte)(80)))));
            this._btClose.FillHoverColor = System.Drawing.Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(115)))), ((int)(((byte)(115)))));
            this._btClose.FillPressColor = System.Drawing.Color.FromArgb(((int)(((byte)(184)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this._btClose.FillSelectedColor = System.Drawing.Color.FromArgb(((int)(((byte)(184)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this._btClose.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this._btClose.LightColor = System.Drawing.Color.FromArgb(((int)(((byte)(253)))), ((int)(((byte)(243)))), ((int)(((byte)(243)))));
            this._btClose.Location = new System.Drawing.Point(760, 493);
            this._btClose.MinimumSize = new System.Drawing.Size(1, 1);
            this._btClose.Name = "_btClose";
            this._btClose.Padding = new System.Windows.Forms.Padding(0, 0, 5, 0);
            this._btClose.Radius = 10;
            this._btClose.RectColor = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(80)))), ((int)(((byte)(80)))));
            this._btClose.RectHoverColor = System.Drawing.Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(115)))), ((int)(((byte)(115)))));
            this._btClose.RectPressColor = System.Drawing.Color.FromArgb(((int)(((byte)(184)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this._btClose.RectSelectedColor = System.Drawing.Color.FromArgb(((int)(((byte)(184)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this._btClose.Size = new System.Drawing.Size(82, 32);
            this._btClose.Style = Sunny.UI.UIStyle.Custom;
            this._btClose.Symbol = 361453;
            this._btClose.TabIndex = 1;
            this._btClose.Text = "Đón&g";
            this._btClose.TipsFont = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this._btClose.Click += new System.EventHandler(this._btClose_Click);
            // 
            // _btSave
            // 
            this._btSave.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this._btSave.ButtonType = global::Controls.Controls.ButtonType.Done;
            this._btSave.Cursor = System.Windows.Forms.Cursors.Hand;
            this._btSave.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this._btSave.Location = new System.Drawing.Point(682, 493);
            this._btSave.MinimumSize = new System.Drawing.Size(1, 1);
            this._btSave.Name = "_btSave";
            this._btSave.Padding = new System.Windows.Forms.Padding(0, 0, 5, 0);
            this._btSave.Radius = 10;
            this._btSave.Size = new System.Drawing.Size(72, 32);
            this._btSave.Style = Sunny.UI.UIStyle.Custom;
            this._btSave.Symbol = 559510;
            this._btSave.TabIndex = 2;
            this._btSave.Text = "&Lưu";
            this._btSave.TipsFont = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this._btSave.Click += new System.EventHandler(this._btSave_Click);
            // 
            // _btShow
            // 
            this._btShow.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this._btShow.ButtonType = global::Controls.Controls.ButtonType.Play;
            this._btShow.Cursor = System.Windows.Forms.Cursors.Hand;
            this._btShow.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(110)))), ((int)(((byte)(190)))), ((int)(((byte)(40)))));
            this._btShow.FillColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(110)))), ((int)(((byte)(190)))), ((int)(((byte)(40)))));
            this._btShow.FillHoverColor = System.Drawing.Color.FromArgb(((int)(((byte)(139)))), ((int)(((byte)(203)))), ((int)(((byte)(83)))));
            this._btShow.FillPressColor = System.Drawing.Color.FromArgb(((int)(((byte)(88)))), ((int)(((byte)(152)))), ((int)(((byte)(32)))));
            this._btShow.FillSelectedColor = System.Drawing.Color.FromArgb(((int)(((byte)(88)))), ((int)(((byte)(152)))), ((int)(((byte)(32)))));
            this._btShow.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this._btShow.LightColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(251)))), ((int)(((byte)(241)))));
            this._btShow.Location = new System.Drawing.Point(12, 493);
            this._btShow.MinimumSize = new System.Drawing.Size(1, 1);
            this._btShow.Name = "_btShow";
            this._btShow.Padding = new System.Windows.Forms.Padding(0, 0, 5, 0);
            this._btShow.Radius = 10;
            this._btShow.RectColor = System.Drawing.Color.FromArgb(((int)(((byte)(110)))), ((int)(((byte)(190)))), ((int)(((byte)(40)))));
            this._btShow.RectHoverColor = System.Drawing.Color.FromArgb(((int)(((byte)(139)))), ((int)(((byte)(203)))), ((int)(((byte)(83)))));
            this._btShow.RectPressColor = System.Drawing.Color.FromArgb(((int)(((byte)(88)))), ((int)(((byte)(152)))), ((int)(((byte)(32)))));
            this._btShow.RectSelectedColor = System.Drawing.Color.FromArgb(((int)(((byte)(88)))), ((int)(((byte)(152)))), ((int)(((byte)(32)))));
            this._btShow.Size = new System.Drawing.Size(155, 32);
            this._btShow.Style = Sunny.UI.UIStyle.Custom;
            this._btShow.Symbol = 61515;
            this._btShow.SymbolColor = System.Drawing.Color.RoyalBlue;
            this._btShow.TabIndex = 6;
            this._btShow.Text = "&Xem danh sách";
            this._btShow.TipsFont = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this._btShow.Click += new System.EventHandler(this._btShow_Click);
            // 
            // F_Client_Client_Attribute_List
            // 
            // Scale theo DPI màn hình (trước đây None: không scale). Ở 100% hệ số = 1, không đổi gì.
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.CancelButton = this._btClose;
            this.ClientSize = new System.Drawing.Size(854, 537);
            this.Controls.Add(this._btShow);
            this.Controls.Add(this._btSave);
            this.Controls.Add(this._btClose);
            this.Controls.Add(this._grid);
            this.Name = "F_Client_Client_Attribute_List";
            this.Text = "Cập nhật dữ liệu khách hàng";
            this.ZoomScaleRect = new System.Drawing.Rectangle(15, 15, 854, 537);
            this.Load += new System.EventHandler(this.F_Client_Client_Attribute_List_Load);
            ((System.ComponentModel.ISupportInitialize)(this._grid)).EndInit();
            this.ResumeLayout(false);

    }
}
