using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using Controls.Controls;
using Controls.Forms;
using Models.Enums;
using Models.Interfaces.Template;
using Models.Models.Core;
using Models.Models.Template;
using Sunny.UI;
using Models.ResourceFiles.Messages;

namespace GD.Template;

public class gd_Template_DanhSach_LoaiDS_edit : BaseForm
{
	private ITemplateAssetService _assetService;

	private FormHelper<AssetCategoryEditModel> _formHelper;

	private IContainer components;

	private Button_5491 _btSave;

	private Button_5491 _btClose;

	private TextBox_5491 _txtTitle;

	private TextBox_5491 _txtCode;

	private TextBox_5491 _txtPosition;

	public EventHandler SuccessCallBack { get; set; }

	public gd_Template_DanhSach_LoaiDS_edit(ITemplateAssetService assetService)
	{
		InitializeComponent();
		_assetService = assetService;
		_formHelper = new FormHelper<AssetCategoryEditModel>();
	}

	public void Init(Guid assetCategoryId)
	{
		_formHelper.Map(_txtCode, (AssetCategoryEditModel m) => m.Code).Map(_txtTitle, (AssetCategoryEditModel m) => m.Title).Map(_txtPosition, (AssetCategoryEditModel m) => m.Position);
		_formHelper.Model = _assetService.GetUpdateAssetCategory(FormCore.User, assetCategoryId);
	}

	private void f_template_asset_category_edit_Load(object sender, EventArgs e)
	{
	}

	private void _btSave_Click(object sender, EventArgs e)
	{
		ResponseModel responseModel = _assetService.UpdateAssetCategory(FormCore.User, _formHelper.Model);
		if (responseModel.Status == Status.Success)
		{
			SuccessCallBack?.Invoke(this, null);
            this.ShowSuccessTip(Res_Messages.UpdateSuccess);
            Close();
		}
		else
		{
            this.ShowErrorTip(responseModel.Message);
        }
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
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(GD.Template.gd_Template_DanhSach_LoaiDS_edit));
		this._btSave = new Controls.Controls.Button_5491();
		this._btClose = new Controls.Controls.Button_5491();
		this._txtTitle = new Controls.Controls.TextBox_5491();
		this._txtCode = new Controls.Controls.TextBox_5491();
		this._txtPosition = new Controls.Controls.TextBox_5491();
		base.SuspendLayout();
        this._btSave.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
        this._btSave.ButtonType = global::Controls.Controls.ButtonType.Done;
		this._btSave.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._btSave.Location = new System.Drawing.Point(350, 219);
		this._btSave.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
		this._btSave.Name = "_btSave";
		this._btSave.Padding = new System.Windows.Forms.Padding(0, 0, 5, 0);
		this._btSave.Size = new System.Drawing.Size(78, 32);
		this._btSave.TabIndex = 3;
		this._btSave.Text = "&Lưu";
		this._btSave.Click += new System.EventHandler(_btSave_Click);
        this._btClose.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
        this._btClose.ButtonType = global::Controls.Controls.ButtonType.Close;
		this._btClose.DialogResult = System.Windows.Forms.DialogResult.Cancel;
		this._btClose.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._btClose.Location = new System.Drawing.Point(436, 219);
		this._btClose.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
		this._btClose.Name = "_btClose";
		this._btClose.Padding = new System.Windows.Forms.Padding(0, 0, 5, 0);
		this._btClose.Size = new System.Drawing.Size(85, 32);
		this._btClose.TabIndex = 4;
		this._btClose.Text = "Đón&g";
		this._btClose.Click += new System.EventHandler(_btClose_Click);
        this._txtTitle.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right | System.Windows.Forms.AnchorStyles.Left;
        this._txtTitle.HideLabel = false;
		this._txtTitle.Label = "Loại danh sách";
		this._txtTitle.Location = new System.Drawing.Point(12, 35);
		this._txtTitle.Margin = new System.Windows.Forms.Padding(4);
		this._txtTitle.Name = "_txtTitle";
		this._txtTitle.ReadOnly = false;
		this._txtTitle.Size = new System.Drawing.Size(509, 60);
		this._txtTitle.TabIndex = 0;
		this._txtTitle.UseSystemPasswordChar = false;
        this._txtCode.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right | System.Windows.Forms.AnchorStyles.Left;
        this._txtCode.HideLabel = false;
		this._txtCode.Label = "Mã danh sách";
		this._txtCode.Location = new System.Drawing.Point(12, 95);
		this._txtCode.Margin = new System.Windows.Forms.Padding(4);
		this._txtCode.Name = "_txtCode";
		this._txtCode.ReadOnly = false;
		this._txtCode.Size = new System.Drawing.Size(509, 60);
		this._txtCode.TabIndex = 1;
		this._txtCode.UseSystemPasswordChar = false;
        this._txtPosition.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right | System.Windows.Forms.AnchorStyles.Left;
        this._txtPosition.HideLabel = false;
		this._txtPosition.Label = "Vị trí hiển thị";
		this._txtPosition.Location = new System.Drawing.Point(10, 156);
		this._txtPosition.Margin = new System.Windows.Forms.Padding(4);
		this._txtPosition.Name = "_txtPosition";
		this._txtPosition.ReadOnly = false;
		this._txtPosition.Size = new System.Drawing.Size(511, 60);
		this._txtPosition.TabIndex = 2;
		this._txtPosition.UseSystemPasswordChar = false;
		base.AcceptButton = this._btSave;
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
		base.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
		base.CancelButton = this._btClose;
		base.ClientSize = new System.Drawing.Size(533, 258);
		base.Controls.Add(this._txtPosition);
		base.Controls.Add(this._txtCode);
		base.Controls.Add(this._txtTitle);
		base.Controls.Add(this._btClose);
		base.Controls.Add(this._btSave);
		base.Name = "f_template_asset_category_edit";
		this.Text = "Sửa loại danh sách";
		base.Load += new System.EventHandler(f_template_asset_category_edit_Load);
		base.ResumeLayout(false);
	}
}
