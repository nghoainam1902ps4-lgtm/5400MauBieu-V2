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
using Ninject;
using Ninject.Parameters;
using Models.Enums;
using Models.Helpers;
using Models.Interfaces.Client;
using Models.Models.Core;
using Models.ResourceFiles.Client;
using Models.ResourceFiles.Messages;
using Sunny.UI;

namespace GD.KhachHang;

public class gd_KhachHang_XuatDuLieu_excel : BaseForm1
{
	private IClientExportBusiness _business;

	private IClientBusiness _clientBusiness;

	public Action<int, int> ReportProcess;

	private IContainer components;

	private Button_5491 _btClose;

	private Button_5491 _btExportExcel;

	private Button_5491 _btExportBk;

	private U_Client_Grid _clientGrid;

	private Button_5491 _exportAll;

	private ProgressBar progressBarLoad;

	public gd_KhachHang_XuatDuLieu_excel(IClientExportBusiness business, IClientBusiness clientBusiness)
	{
		InitializeComponent();
		_business = business;
		_clientBusiness = clientBusiness;
	}

	private void f_client_export_excel_Load(object sender, EventArgs e)
	{
		_business.Init(this, FormCore1.User);
		_clientBusiness.Init(this);
		_clientGrid.Init(_clientBusiness, FormCore1.User);
	}

	private void _btExportExcel_Click(object sender, EventArgs e)
	{
		List<Guid> selectedClients = _clientGrid.GetSelectedClients();
		if (selectedClients != null && selectedClients.Count > 0)
		{
			gd_KhachHang_ChonCotDuLieu_export_excel obj = MauBieuIoc.Kernel.Get<gd_KhachHang_ChonCotDuLieu_export_excel>(new IParameter[0]).Init(selectedClients);
			obj.ReportProcess = delegate(int Finish, int CountData)
			{
				Invoke((MethodInvoker)delegate
				{
					progressBarLoad.Value = Finish * 100 / CountData;
				});
			};
			obj.ShowDialog();
		}
		else
		{
			//ShowMessage(Res_Messages.NoDataSelected);
			this.ShowErrorTip(Res_Messages.NoDataSelected);
		}
	}

	private void _btExportBk_Click(object sender, EventArgs e)
	{
		List<Guid> selectedClients = _clientGrid.GetSelectedClients();
		exportClient(selectedClients);
	}

	private void _btClose_Click(object sender, EventArgs e)
	{
		Close();
	}

	private void _exportAll_Click(object sender, EventArgs e)
	{
		_clientBusiness.GetAllClientId(FormCore1.User, delegate(int Finish, int CountData)
		{
			Invoke((MethodInvoker)delegate
			{
				progressBarLoad.Value = Finish * 100 / CountData;
			});
		}, delegate(IEnumerable<Guid> resp)
		{
			if (resp.Any())
			{
				exportClient(resp.ToList());
			}
			else
			{
				//ShowMessage(ClientRes.NoClient);
				this.ShowErrorTip(ClientRes.NoClient);
			}
		});
	}

	private void exportClient(List<Guid> clientIds)
	{
		if (clientIds.Count <= 0)
		{
			return;
		}
		_business.Export(clientIds, delegate(int Finish, int CountData)
		{
			Invoke((MethodInvoker)delegate
			{
				progressBarLoad.Value = Finish * 100 / CountData;
			});
		}, delegate(ResponseModel<string> response)
		{
			if (response.Status != Status.Success)
			{
				//ShowMessage(response.Message);
				this.ShowWarningTip(response.Message);
			}
			else
			{
				Process.Start(Path.GetDirectoryName(response.Data));
			}
		});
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
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(GD.KhachHang.gd_KhachHang_XuatDuLieu_excel));
		this._btClose = new Controls.Controls.Button_5491();
		this._btExportExcel = new Controls.Controls.Button_5491();
		this._btExportBk = new Controls.Controls.Button_5491();
		this._exportAll = new Controls.Controls.Button_5491();
		this._clientGrid = new GD.KhachHang.U_Client_Grid();
		this.progressBarLoad = new System.Windows.Forms.ProgressBar();
		base.SuspendLayout();
		this._btClose.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
		this._btClose.ButtonType = global::Controls.Controls.ButtonType.Close;
		this._btClose.DialogResult = System.Windows.Forms.DialogResult.Cancel;
		//this._btClose.Image = (System.Drawing.Image)resources.GetObject("_btClose.Image");
		this._btClose.Text = "Đóng";
		this._btClose.Location = new System.Drawing.Point(855, 515);
		this._btClose.Name = "_btClose";
		this._btClose.Size = new System.Drawing.Size(88, 32);
		this._btClose.TabIndex = 41;
		//this._btClose.UseVisualStyleBackColor = true;
		this._btClose.Click += new System.EventHandler(_btClose_Click);
		this._btExportExcel.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
		this._btExportExcel.ButtonType = global::Controls.Controls.ButtonType.Download;
		this._btExportExcel.DialogResult = System.Windows.Forms.DialogResult.None;
		//this._btExportExcel.Image = (System.Drawing.Image)resources.GetObject("_btExportExcel.Image");
		this._btExportExcel.Text = "Xuất excel";
		this._btExportExcel.Location = new System.Drawing.Point(10, 515);
		this._btExportExcel.Name = "_btExportExcel";
		this._btExportExcel.Size = new System.Drawing.Size(116, 32);
		this._btExportExcel.TabIndex = 40;
		//this._btExportExcel.UseVisualStyleBackColor = true;
		this._btExportExcel.Click += new System.EventHandler(_btExportExcel_Click);
		this._btExportBk.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
		this._btExportBk.ButtonType = global::Controls.Controls.ButtonType.Download;
		this._btExportBk.DialogResult = System.Windows.Forms.DialogResult.None;
		//this._btExportBk.Image = (System.Drawing.Image)resources.GetObject("_btExportBk.Image");
		this._btExportBk.Text = "Xuất file bk";
		this._btExportBk.Location = new System.Drawing.Point(133, 515);
		this._btExportBk.Name = "_btExportBk";
		this._btExportBk.Size = new System.Drawing.Size(129, 32);
		this._btExportBk.TabIndex = 46;
		//this._btExportBk.UseVisualStyleBackColor = true;
		this._btExportBk.Click += new System.EventHandler(_btExportBk_Click);
		this._exportAll.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
		this._exportAll.ButtonType = global::Controls.Controls.ButtonType.Download;
		this._exportAll.DialogResult = System.Windows.Forms.DialogResult.None;
		//this._exportAll.Image = (System.Drawing.Image)resources.GetObject("_exportAll.Image");
		this._exportAll.Text = "Xuất tất cả KH ra file bk";
		this._exportAll.Location = new System.Drawing.Point(268, 515);
		this._exportAll.Name = "_exportAll";
		this._exportAll.Size = new System.Drawing.Size(214, 32);
		this._exportAll.TabIndex = 55;
		//this._exportAll.UseVisualStyleBackColor = true;
		this._exportAll.Click += new System.EventHandler(_exportAll_Click);
		this._clientGrid.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this._clientGrid.Location = new System.Drawing.Point(11, 38);
		this._clientGrid.Name = "_clientGrid";
		this._clientGrid.Size = new System.Drawing.Size(931, 473);
		this._clientGrid.TabIndex = 54;
		this.progressBarLoad.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.progressBarLoad.Location = new System.Drawing.Point(11, 499);
		this.progressBarLoad.Name = "progressBarLoad";
		this.progressBarLoad.Size = new System.Drawing.Size(931, 10);
		this.progressBarLoad.TabIndex = 60;
		this.progressBarLoad.Visible = false;
        this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(249)))), ((int)(((byte)(255)))));
        base.AutoScaleDimensions = new System.Drawing.SizeF(6f, 13f);
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		base.ClientSize = new System.Drawing.Size(954, 557);
		base.Controls.Add(this.progressBarLoad);
		base.Controls.Add(this._exportAll);
		base.Controls.Add(this._clientGrid);
		base.Controls.Add(this._btExportBk);
		base.Controls.Add(this._btClose);
		base.Controls.Add(this._btExportExcel);
		base.Name = "f_client_export_excel";
		this.Text = "Xuất file dữ liệu khách hàng";
		base.Load += new System.EventHandler(f_client_export_excel_Load);
		base.ResumeLayout(false);
	}
}
