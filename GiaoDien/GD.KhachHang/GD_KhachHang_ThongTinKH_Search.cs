using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using Controls.Controls;
using Controls.Forms;
using Ninject;
using Ninject.Parameters;
using Models.Enums;
using Models.Helpers;
using Models.Interfaces.Client;
using Models.Models.Client;
using Models.Models.Core;
using Models.ResourceFiles.Client;
using Models.ResourceFiles.Messages;
using Sunny.UI;

namespace GD.KhachHang;

public class GD_KhachHang_ThongTinKH_Search : BaseForm1
{
    private IClientBusiness _clientBusiness;

    private IContainer components;

    private UISymbolButton _btClose;
    private UISymbolButton btnSelect;
    private Button_5491 btnScanDoubleClient;
    private Button_5491 _btDelete;
    private UISymbolButton _btViewDetails;




    private U_Client_Grid _clientGrid;





    public bool IsSearch { get; set; }

    public Action<SearchResultModel> SelectClient { get; set; }

    public GD_KhachHang_ThongTinKH_Search(IClientBusiness clientBusiness)
    {
        InitializeComponent();
        _clientBusiness = clientBusiness;
        //this.WindowState = FormWindowState.Maximized;
    }

    private void F_Client_Client_Search_Load(object sender, EventArgs e)
    {
        _clientBusiness.Init(this);
        _clientGrid.Init(_clientBusiness, FormCore1.User);
        _clientGrid.CellDoubleClick = ViewClient;
        if (IsSearch)
        {
            btnSelect.Visible = true;
        }
    }

    private void _btViewDetails_Click(object sender, EventArgs e)
    {
        ViewClient(null);
    }

    private void _btDelete_Click(object sender, EventArgs e)
    {
        List<Guid> selectedClients = _clientGrid.GetSelectedClients();
        if (selectedClients != null && selectedClients.Count > 0)
        {
            //if (ShowDeleteConfirm(selectedClients.Count) != DialogResult.Yes)
            if (!this.ShowAskDialog(Res_Warning.ConfirmTitle, string.Format(Res_Warning.DeleteMessageItems, selectedClients.Count), UIStyle.Orange, false))
            {
                return;
            }
            _clientBusiness.DeleteClients(FormCore1.User, selectedClients, delegate (ResponseModel rep)
            {
                if (rep.Status == Status.Success)
                {
                    _clientGrid.Reload(rePaging: true);
                }
                else
                {
                    //ShowMessage(rep.Message);
                    this.ShowSuccessTip(rep.Message);
                }
            });
        }
        else
        {
            //ShowMessage(ClientRes.NotFoundClient);
            this.ShowErrorTip(ClientRes.NotFoundClient);
        }
    }

    private void _btClose_Click(object sender, EventArgs e)
    {
        Close();
    }

    private void ViewClient(SearchResultModel client)
    {
        SearchResultModel selectedClient = _clientGrid.GetSelectedClient();
        if (selectedClient != null)
        {
            client = selectedClient;
            if (IsSearch)
            {
                btnSelect_Click(null, null);
                return;
            }
            GD_KhachHang_CapNhatDuLieu_List f_Client_Client_Attribute_List = MauBieuIoc.Kernel.Get<GD_KhachHang_CapNhatDuLieu_List>(new IParameter[0]);
            f_Client_Client_Attribute_List.LoadData(client.ClientId);
            f_Client_Client_Attribute_List.ShowDialog();
        }
        else if (client == null || client.ClientId == Guid.Empty)
        {
            //ShowMessage(ClientRes.NotFoundClient);
            this.ShowErrorTip(ClientRes.NotFoundClient);
        }
    }

    private void btnSelect_Click(object sender, EventArgs e)
    {
        SearchResultModel selectedClient = _clientGrid.GetSelectedClient();
        if (selectedClient != null)
        {
            SelectClient?.Invoke(selectedClient);
            Close();
        }
        else
        {
            //ShowMessage(ClientRes.NotFoundClient);
            this.ShowWarningTip(ClientRes.NotFoundClient);
        }
    }

    private void btnScanDoubleClient_Click(object sender, EventArgs e)
    {
        MauBieuIoc.Kernel.Get<GD_KhachHang_ClearDouble>(new IParameter[0]).ShowDialog();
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
        this._btClose = new Sunny.UI.UISymbolButton();
        this._btDelete = new Controls.Controls.Button_5491();
        this._btViewDetails = new Sunny.UI.UISymbolButton();
        this.btnSelect = new Sunny.UI.UISymbolButton();
        this.btnScanDoubleClient = new Controls.Controls.Button_5491();
        this._clientGrid = new GD.KhachHang.U_Client_Grid();
        this.SuspendLayout();
        // 
        // _btClose
        // 
        this._btClose.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
        this._btClose.Cursor = System.Windows.Forms.Cursors.Hand;
        this._btClose.DialogResult = System.Windows.Forms.DialogResult.Cancel;
        this._btClose.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(80)))), ((int)(((byte)(80)))));
        this._btClose.FillColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(80)))), ((int)(((byte)(80)))));
        this._btClose.FillHoverColor = System.Drawing.Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(115)))), ((int)(((byte)(115)))));
        this._btClose.FillPressColor = System.Drawing.Color.FromArgb(((int)(((byte)(184)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
        this._btClose.FillSelectedColor = System.Drawing.Color.FromArgb(((int)(((byte)(184)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
        this._btClose.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
        this._btClose.LightColor = System.Drawing.Color.FromArgb(((int)(((byte)(253)))), ((int)(((byte)(243)))), ((int)(((byte)(243)))));
        this._btClose.Location = new System.Drawing.Point(859, 514);
        this._btClose.MinimumSize = new System.Drawing.Size(1, 1);
        this._btClose.Name = "_btClose";
        this._btClose.Padding = new System.Windows.Forms.Padding(0, 0, 5, 0);
        this._btClose.Radius = 10;
        this._btClose.RectColor = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(80)))), ((int)(((byte)(80)))));
        this._btClose.RectHoverColor = System.Drawing.Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(115)))), ((int)(((byte)(115)))));
        this._btClose.RectPressColor = System.Drawing.Color.FromArgb(((int)(((byte)(184)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
        this._btClose.RectSelectedColor = System.Drawing.Color.FromArgb(((int)(((byte)(184)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
        this._btClose.Size = new System.Drawing.Size(85, 31);
        this._btClose.Style = Sunny.UI.UIStyle.Custom;
        this._btClose.Symbol = 361453;
        this._btClose.TabIndex = 4;
        this._btClose.Text = "&Đóng";
        this._btClose.TipsFont = new System.Drawing.Font("Microsoft Sans Serif", 9F);
        this._btClose.Click += new System.EventHandler(this._btClose_Click);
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
        this._btDelete.Location = new System.Drawing.Point(96, 513);
        this._btDelete.MinimumSize = new System.Drawing.Size(1, 1);
        this._btDelete.Name = "_btDelete";
        this._btDelete.Padding = new System.Windows.Forms.Padding(0, 0, 5, 0);
        this._btDelete.Radius = 10;
        this._btDelete.RectColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(150)))), ((int)(((byte)(136)))));
        this._btDelete.RectHoverColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(171)))), ((int)(((byte)(160)))));
        this._btDelete.RectPressColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(120)))), ((int)(((byte)(109)))));
        this._btDelete.RectSelectedColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(120)))), ((int)(((byte)(109)))));
        this._btDelete.Size = new System.Drawing.Size(75, 32);
        this._btDelete.Style = Sunny.UI.UIStyle.Custom;
        this._btDelete.Symbol = 361944;
        this._btDelete.SymbolColor = System.Drawing.Color.FromArgb(((int)(((byte)(204)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
        this._btDelete.TabIndex = 8;
        this._btDelete.Text = "&Xóa";

        this._btDelete.TipsFont = new System.Drawing.Font("Microsoft Sans Serif", 9F);
        this._btDelete.Click += new System.EventHandler(this._btDelete_Click);
        // 
        // _btViewDetails
        // 
        this._btViewDetails.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
        this._btViewDetails.Cursor = System.Windows.Forms.Cursors.Hand;
        this._btViewDetails.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(153)))), ((int)(((byte)(30)))));
        this._btViewDetails.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
        this._btViewDetails.Location = new System.Drawing.Point(10, 513);
        this._btViewDetails.MinimumSize = new System.Drawing.Size(1, 1);
        this._btViewDetails.Name = "_btViewDetails";
        this._btViewDetails.Padding = new System.Windows.Forms.Padding(0, 0, 5, 0);
        this._btViewDetails.Radius = 10;
        this._btViewDetails.Size = new System.Drawing.Size(79, 32);
        this._btViewDetails.Symbol = 561524;
        this._btViewDetails.SymbolHoverColor = System.Drawing.Color.Gray;
        this._btViewDetails.TabIndex = 5;
        this._btViewDetails.Text = "&Xem";
        this._btViewDetails.TipsFont = new System.Drawing.Font("Microsoft Sans Serif", 9F);
        this._btViewDetails.Click += new System.EventHandler(this._btViewDetails_Click);
        // 
        // btnSelect
        // 
        this.btnSelect.Cursor = System.Windows.Forms.Cursors.Hand;
        this.btnSelect.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
        this.btnSelect.Location = new System.Drawing.Point(768, 514);
        this.btnSelect.MinimumSize = new System.Drawing.Size(1, 1);
        this.btnSelect.Name = "btnSelect";
        this.btnSelect.Padding = new System.Windows.Forms.Padding(0, 0, 5, 0);
        this.btnSelect.Radius = 10;
        this.btnSelect.Size = new System.Drawing.Size(85, 31);
        this.btnSelect.TabIndex = 54;
        this.btnSelect.Text = "Chọn";
        this.btnSelect.TipsFont = new System.Drawing.Font("Microsoft Sans Serif", 9F);
        this.btnSelect.Visible = false;
        this.btnSelect.Click += new System.EventHandler(this.btnSelect_Click);
        // 
        // btnScanDoubleClient
        // 
        this.btnScanDoubleClient.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
        this.btnScanDoubleClient.Cursor = System.Windows.Forms.Cursors.Hand;
        this.btnScanDoubleClient.ButtonType = global::Controls.Controls.ButtonType.Play;
        this.btnScanDoubleClient.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
        this.btnScanDoubleClient.Location = new System.Drawing.Point(177, 513);
        this.btnScanDoubleClient.MinimumSize = new System.Drawing.Size(1, 1);
        this.btnScanDoubleClient.Name = "btnScanDoubleClient";
        this.btnScanDoubleClient.Size = new System.Drawing.Size(174, 32);
        this.btnScanDoubleClient.TabIndex = 55;
        this.btnScanDoubleClient.Text = "Quét KH trùng lặp";
        this.btnScanDoubleClient.TipsFont = new System.Drawing.Font("Microsoft Sans Serif", 9F);
        this.btnScanDoubleClient.Click += new System.EventHandler(this.btnScanDoubleClient_Click);
        // 
        // _clientGrid
        // 
        this._clientGrid.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
        | System.Windows.Forms.AnchorStyles.Left)
        | System.Windows.Forms.AnchorStyles.Right)));
        this._clientGrid.CellDoubleClick = null;
        this._clientGrid.Location = new System.Drawing.Point(11, 40);
        this._clientGrid.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
        this._clientGrid.Name = "_clientGrid";
        this._clientGrid.ShowCheckBox = true;
        this._clientGrid.Size = new System.Drawing.Size(931, 460);
        this._clientGrid.TabIndex = 53;
        // 
        // F_Client_Client_Search
        // 
        this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
        this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
        this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(249)))), ((int)(((byte)(255)))));
        this.CancelButton = this._btClose;
        this.ClientSize = new System.Drawing.Size(954, 557);
        this.Controls.Add(this.btnScanDoubleClient);
        this.Controls.Add(this.btnSelect);
        this.Controls.Add(this._clientGrid);
        this.Controls.Add(this._btDelete);
        this.Controls.Add(this._btViewDetails);
        this.Controls.Add(this._btClose);
        this.Name = "F_Client_Client_Search";
        this.Text = "Dữ liệu khách hàng";
        this.Load += new System.EventHandler(this.F_Client_Client_Search_Load);
        this.Controls.SetChildIndex(this._btClose, 0);
        this.Controls.SetChildIndex(this._btViewDetails, 0);
        this.Controls.SetChildIndex(this._btDelete, 0);
        this.Controls.SetChildIndex(this._clientGrid, 0);
        this.Controls.SetChildIndex(this.btnSelect, 0);
        this.Controls.SetChildIndex(this.btnScanDoubleClient, 0);
        this.ResumeLayout(false);

    }
}