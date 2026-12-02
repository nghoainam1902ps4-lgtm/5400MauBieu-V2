using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using Controls.Controls;
using Controls.Forms;
using Controls.Interfaces;
using GD.KhachHang;
using Models.Enums;
using Models.Interfaces.Client;
using Models.Interfaces.Profile;
using Models.Models.Client;
using Models.Models.Core;
using Models.Models.Profile;
using Models.ResourceFiles.Messages;
using Models.ResourceFiles.Profile;
using Sunny.UI;

namespace GD.Hoso;

public class gd_Hoso_search_KH : BaseForm1, ISearchClient
{
	private Guid _templateId;

	private IProfileService _profileService;

	private IClientBusiness _clientBusiness;

	private Dictionary<Guid, string> _columns;

	private List<Models.Models.Profile.SearchConditionItemModel> _conditions;

	private IContainer components;

	private Button_5491 _btCLose;

	private Button_5491 _btSelect;

	private Button_5491 _btCopy;

	private Button_5491 _btDelete;

	private U_Client_Grid _clientGrid;

	public event EventHandler SelectClient;

	public event EventHandler DeleteClient;

	public gd_Hoso_search_KH(IProfileService profileService, IClientBusiness clientBusiness)
	{
		InitializeComponent();
		_profileService = profileService;
		_clientBusiness = clientBusiness;
		_clientGrid.ShowCheckBox = false;
	}

	public void Init(Guid templateId, Dictionary<Guid, string> columns)
	{
		_columns = columns;
		_templateId = templateId;
		_conditions = _profileService.GetSearchConditions(FormCore1.User, _templateId);
		_clientGrid.ShowCheckBox = false;
		_clientGrid._conditions = _conditions.Select((Models.Models.Profile.SearchConditionItemModel q) => new Models.Models.Client.SearchConditionItemModel
		{
			Id = q.Id,
			Title = q.Title
		}).ToList();
		_clientGrid.Init(_clientBusiness, FormCore1.User);
		_clientGrid.CellDoubleClick = DoubleClickEvent;
	}

	private void f_client_search_Load(object sender, EventArgs e)
	{
		_ = this.DeleteClient;
	}

	private void _grid_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
	{
		SelectRow();
	}

	private void _btSelect_Click(object sender, EventArgs e)
	{
		SelectRow();
	}

	private void _btCLose_Click(object sender, EventArgs e)
	{
		Close();
	}

	private void SelectRow()
	{
		Guid currentClient = _clientGrid.GetCurrentClient();
		if (currentClient != Guid.Empty)
		{
			this.SelectClient?.Invoke(currentClient, null);
			Close();
		}
		else
		{
			//ShowMessage(Res_Messages.NoDataSelected);
            this.ShowErrorTip(Res_Messages.NoDataSelected);
        }
	}

	private void DoubleClickEvent(SearchResultModel client)
	{
		if (client == null || client.ClientId == Guid.Empty)
		{
			//ShowMessage(Res_Messages.NoDataSelected);
            this.ShowErrorTip(Res_Messages.NoDataSelected);
            return;
		}
		this.SelectClient?.Invoke(client.ClientId, null);
		Close();
	}

	private void _btCopy_Click(object sender, EventArgs e)
	{
		Guid currentClient = _clientGrid.GetCurrentClient();
		if (!(currentClient != Guid.Empty))
		{
			//ShowMessage(Res_Messages.NoDataSelected);
			this.ShowErrorTip(Res_Messages.NoDataSelected);
            return;
		}
		Guid newClientId = Guid.NewGuid();
		List<SelectedProfileModel> profileClient = _profileService.GetProfileClient(FormCore1.User, currentClient);
		try
		{
			_profileService.CopyClient(FormCore1.User, currentClient, newClientId);
			foreach (SelectedProfileModel item in profileClient)
			{
				if (item.CreatedBy == FormCore1.User.Id)
				{
					//ShowMessage(ProfileRes.CopyFormSearch);
					this.ShowSuccessTip(ProfileRes.CopyFormSearch);
                }
				else
				{
					//ShowMessage(ProfileRes.CopyAnoderPerson);
					this.ShowSuccessTip(ProfileRes.CopyAnoderPerson);
                }
			}
		}
		catch (Exception ex)
		{
			//ShowMessage();
            this.ShowWarningDialog(Res_Warning.ConfirmTitle, ex.Message, UIStyle.Orange, true, 3000);
        }
		_clientGrid.Reload(rePaging: true);
	}

	private void _btDelete_Click(object sender, EventArgs e)
	{
		Guid currentClient = _clientGrid.GetCurrentClient();
		if (currentClient != Guid.Empty)
		{
			if (ShowConfirm(ProfileRes.Delete_Client) == DialogResult.Yes)
			{
				List<Guid> clientIds = new List<Guid> { currentClient };
				_clientBusiness.DeleteClients(FormCore1.User, clientIds, delegate(ResponseModel complete)
				{
					if (complete.Status == Status.Success)
					{
						_clientGrid.Reload(rePaging: true);
					}
				});
			}
		}
		else
		{
			//ShowMessage(ProfileRes.NotSelected);
			this.ShowWarningTip(ProfileRes.NotSelected);
        }
		_clientGrid.Reload(rePaging: true);
	}

	private void f_client_search_Shown(object sender, EventArgs e)
	{
		_clientGrid.SeachBox.Focus();
	}

	void ISearchClient.ShowDialog()
	{
		ShowDialog();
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
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(GD.Hoso.gd_Hoso_search_KH));
		this._btCLose = new Controls.Controls.Button_5491();
        this._btDelete = new Controls.Controls.Button_5491();
		this._btCopy = new Controls.Controls.Button_5491();
		this._btSelect = new Controls.Controls.Button_5491();
        this._clientGrid = new GD.KhachHang.U_Client_Grid();
		base.SuspendLayout();
		this._btCLose.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
		this._btCLose.DialogResult = System.Windows.Forms.DialogResult.Cancel;
		this._btCLose.ButtonType = global::Controls.Controls.ButtonType.Close;
        this._btCLose.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._btCLose.Location = new System.Drawing.Point(869, 515);
		this._btCLose.Name = "_btCLose";
		this._btCLose.Size = new System.Drawing.Size(78, 32);
		this._btCLose.TabIndex = 4;
		this._btCLose.Text = "Đóng";
		this._btCLose.Click += new System.EventHandler(_btCLose_Click);
		this._btDelete.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
		this._btDelete.ButtonType = global::Controls.Controls.ButtonType.Delete;
		this._btDelete.Font = new System.Drawing.Font("Microsoft Sans Serif", 11f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._btDelete.Location = new System.Drawing.Point(136, 515);
		this._btDelete.Name = "_btDelete";
		this._btDelete.Padding = new System.Windows.Forms.Padding(0, 0, 5, 0);
		this._btDelete.Size = new System.Drawing.Size(76, 32);
		this._btDelete.TabIndex = 8;
		this._btDelete.Text = "Xóa";
		this._btDelete.Click += new System.EventHandler(_btDelete_Click);
		this._btCopy.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
		this._btCopy.ButtonType = global::Controls.Controls.ButtonType.Copy;
		this._btCopy.Font = new System.Drawing.Font("Microsoft Sans Serif", 11f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._btCopy.Location = new System.Drawing.Point(12, 514);
		this._btCopy.Name = "_btCopy";
		this._btCopy.Padding = new System.Windows.Forms.Padding(0, 0, 5, 0);
		this._btCopy.Size = new System.Drawing.Size(118, 32);
		this._btCopy.TabIndex = 7;
		this._btCopy.Text = "Sao chép";
		this._btCopy.Click += new System.EventHandler(_btCopy_Click);
		this._btSelect.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
		this._btSelect.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._btSelect.Location = new System.Drawing.Point(782, 514);
		this._btSelect.Name = "_btSelect";
		this._btSelect.Size = new System.Drawing.Size(81, 32);
		this._btSelect.TabIndex = 3;
		this._btSelect.Text = "Chọn";
		this._btSelect.Click += new System.EventHandler(_btSelect_Click);
		this._clientGrid.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this._clientGrid.CellDoubleClick = null;
		this._clientGrid.Location = new System.Drawing.Point(12, 35);
		this._clientGrid.Name = "_clientGrid";
		this._clientGrid.ShowCheckBox = false;
		this._clientGrid.Size = new System.Drawing.Size(931, 470);
		this._clientGrid.TabIndex = 58;
		base.AutoScaleDimensions = new System.Drawing.SizeF(6f, 13f);
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		base.BackColor = Color.FromArgb(243,249,255);
		base.CancelButton = this._btCLose;
		base.ClientSize = new System.Drawing.Size(957, 557);
		base.Controls.Add(this._clientGrid);
		base.Controls.Add(this._btDelete);
		base.Controls.Add(this._btCopy);
		base.Controls.Add(this._btSelect);
		base.Controls.Add(this._btCLose);
		base.Name = "f_client_search";
		this.Text = "Tìm kiếm dữ liệu";
		base.Load += new System.EventHandler(f_client_search_Load);
		base.Shown += new System.EventHandler(f_client_search_Shown);
		base.ResumeLayout(false);
	}

	void ISearchClient.Show()
	{
		Show();
	}
}
