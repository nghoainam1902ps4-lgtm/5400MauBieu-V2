using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using Controls.Controls;
using Controls.Forms;
using Models.Enums;
using Models.Interfaces.Client;
using Models.Models.Client;
using Models.Models.Core;
using Models.ResourceFiles.Messages;
using Sunny.UI;

namespace GD.KhachHang;

public class gd_tendulieu_danhsach_edit : BaseForm
{
	public delegate void SuccessEvent();

	private IClientService _clientService;

	public SuccessEvent SuccessEventHandler;

	private FormHelper<AttributeAssetEditModel> _formHelper;

	private IContainer components;

	private TextBox_5491 _txtTitle;

	private Button_5491 _btClose;

	private Button_5491 _btSave;

	public gd_tendulieu_danhsach_edit(IClientService clientService)
	{
		InitializeComponent();
		_clientService = clientService;
		_formHelper = new FormHelper<AttributeAssetEditModel>();
	}

	public void Init(Guid Id)
	{
		AttributeAssetEditModel updateAssetAttributeModel = _clientService.GetUpdateAssetAttributeModel(FormCore.User, Id);
		if (updateAssetAttributeModel == null)
		{
			//ShowMessage(Res_Messages.NotFound, Id);
            this.ShowErrorDialog(Res_Warning.ErrorTitle, string.Format(Res_Messages.NotFound, Id), UIStyle.Red, true, 3000);
            return;
		}
		_formHelper.Map(_txtTitle, (AttributeAssetEditModel m) => m.Title);
		_formHelper.Model = updateAssetAttributeModel;
		
		// Đảm bảo Label hiển thị đúng sau khi FormHelper mapping
		_txtTitle.Label = "Dữ liệu danh sách";
	}

	private void _btSave_Click(object sender, EventArgs e)
	{
		ResponseModel responseModel = _clientService.UpdateAssetAttribute(FormCore.User, _formHelper.Model);
		if (responseModel.Status != Status.Success)
		{
			this.ShowErrorTip(responseModel.Message);
			return;
		}
		SuccessEventHandler?.Invoke();
		this.ShowSuccessTip(Res_Messages.UpdateSuccess);
		Close();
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
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(GD.KhachHang.gd_tendulieu_danhsach_edit));
		this._txtTitle = new Controls.Controls.TextBox_5491();
		this._btClose = new Controls.Controls.Button_5491();
		this._btSave = new Controls.Controls.Button_5491();
		base.SuspendLayout();
		this._txtTitle.HideLabel = false;
		this._txtTitle.Label = "Dữ liệu danh sách";
        this._txtTitle.Location = new System.Drawing.Point(12, 35);
		this._txtTitle.Name = "_txtTitle";
		this._txtTitle.ReadOnly = false;
		this._txtTitle.Size = new System.Drawing.Size(379, 60);
		this._txtTitle.TabIndex = 2;
		this._txtTitle.UseSystemPasswordChar = false;
		this._btClose.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
		this._btClose.ButtonType = global::Controls.Controls.ButtonType.Close;
		this._btClose.DialogResult = System.Windows.Forms.DialogResult.None;
		//this._btClose.Image = (System.Drawing.Image)resources.GetObject("_btClose.Image");
		this._btClose.Text = "Đón&g";
		this._btClose.Location = new System.Drawing.Point(308, 92);
		this._btClose.Name = "_btClose";
		this._btClose.Size = new System.Drawing.Size(83, 32);
		this._btClose.TabIndex = 3;
		this._btClose.Click += new System.EventHandler(_btClose_Click);
		this._btSave.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
        this._btSave.ButtonType = global::Controls.Controls.ButtonType.Done;
		this._btSave.DialogResult = System.Windows.Forms.DialogResult.None;
		//this._btSave.Image = (System.Drawing.Image)resources.GetObject("_btSave.Image");
		this._btSave.Text = "&Lưu";
		this._btSave.Location = new System.Drawing.Point(228, 92);
		this._btSave.Name = "_btSave";
		this._btSave.Size = new System.Drawing.Size(74, 32);
		this._btSave.TabIndex = 4;
		this._btSave.Click += new System.EventHandler(_btSave_Click);
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
		base.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
		base.ClientSize = new System.Drawing.Size(403, 136);
		base.Controls.Add(this._btSave);
		base.Controls.Add(this._btClose);
		base.Controls.Add(this._txtTitle);
		base.Name = "f_attribute_asset_edit";
		this.Text = "Sửa Tên dữ liệu danh sách";
		base.ResumeLayout(false);
	}
}
