using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using Controls.Controls;
using Controls.Forms;
using Models.Interfaces.Client;
using Models.Models.Client;
using Models.Models.Core;
using Models.ResourceFiles.Client;
using Models.ResourceFiles.Messages;
using Sunny.UI;

namespace GD.KhachHang;

public class GD_KhachHang_TenDuLieu_Search_Edit : BaseForm
{
	public delegate void UpdateSuccess();

	private Guid _id;

	private IClientBusiness _business;

	public UpdateSuccess UpdateSuccessHanlder;

	private IContainer components;

	private Btn_Switch _cbxIsShow;

	private Button_5491 _btClose;

	private Button_5491 _btSave;

	private UITextBox _txtPosition;

	private UILabel apcLabel3;

	private UITextBox _txtTitle;

	private UILabel apcLabel1;

	public GD_KhachHang_TenDuLieu_Search_Edit(IClientBusiness business)
	{
		InitializeComponent();
		_business = business;
	}

	public void Init(Guid id)
	{
		_id = id;
		_business.Init(this);
		_business.ShowMessage = ((FormCore)this).ShowMessage;
		_business.GetUpdateAttributeSearch(FormCore.User, id, delegate(ResponseModel<EditAttributeSearchModel> complete)
		{
			if (complete.Data != null)
			{
				_txtTitle.Text = complete.Data.Title;
				_txtPosition.Text = complete.Data.Position.ToString();
				_cbxIsShow.Checked = complete.Data.IsShow;
			}
			_business.GetSuggestAttributes(FormCore.User, delegate(string[] complete1)
			{
				if (complete1 != null)
				{
					_txtTitle.AutoCompleteCustomSource.AddRange(complete1);
				}
			});
		});
	}

	private void F_Client_Attribute_Search_Edit_Load(object sender, EventArgs e)
	{
	}

	private void _btSave_Click(object sender, EventArgs e)
	{
		string title = _txtTitle.Text;
		bool @checked = _cbxIsShow.Checked;
		if (int.TryParse(_txtPosition.Text, out var result))
		{
			EditAttributeSearchModel attributeUpdate = new EditAttributeSearchModel
			{
				Id = _id,
				Title = title,
				Position = result,
				IsShow = @checked
			};
			_business.UpdateAttributeSearch(FormCore.User, attributeUpdate, delegate
			{
				UpdateSuccessHanlder();
                this.ShowSuccessTip(Res_Messages.UpdateSuccess);
                Close();
			});
		}
		else
		{
			//ShowMessage(ClientRes.RequireData);
            this.ShowErrorTip(ClientRes.RequireData);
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
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(GD.KhachHang.GD_KhachHang_TenDuLieu_Search_Edit));
		this._cbxIsShow = new Controls.Controls.Btn_Switch();
        this._btClose = new Controls.Controls.Button_5491();
        this._btSave = new Controls.Controls.Button_5491();
		this._txtPosition = new Sunny.UI.UITextBox();
        this.apcLabel3 = new Sunny.UI.UILabel();
        this._txtTitle = new Sunny.UI.UITextBox();
        this.apcLabel1 = new Sunny.UI.UILabel();
        base.SuspendLayout();
		this._cbxIsShow.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
		this._cbxIsShow.Checked = false;
		this._cbxIsShow.Label = "Hiển thị";
		this._cbxIsShow.Location = new System.Drawing.Point(16, 146);
		this._cbxIsShow.Name = "_cbxIsShow";
		this._cbxIsShow.Size = new System.Drawing.Size(138, 24);
		this._cbxIsShow.TabIndex = 15;
		this._btClose.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
		this._btClose.ButtonType = global::Controls.Controls.ButtonType.Close;
		this._btClose.DialogResult = System.Windows.Forms.DialogResult.None;
		//this._btClose.Image = (System.Drawing.Image)resources.GetObject("_btClose.Image");
		this._btClose.Text = "Đón&g";
		this._btClose.Location = new System.Drawing.Point(387, 138);
		this._btClose.Name = "_btClose";
		this._btClose.Size = new System.Drawing.Size(80, 32);
		this._btClose.TabIndex = 14;
		//this._btClose.UseVisualStyleBackColor = true;
		this._btClose.Click += new System.EventHandler(_btClose_Click);
		this._btSave.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
		this._btSave.ButtonType = global::Controls.Controls.ButtonType.Done;
		this._btSave.DialogResult = System.Windows.Forms.DialogResult.None;
		//this._btSave.Image = (System.Drawing.Image)resources.GetObject("_btSave.Image");
		this._btSave.Text = "&Lưu";
		this._btSave.Location = new System.Drawing.Point(309, 138);
		this._btSave.Name = "_btSave";
		this._btSave.Size = new System.Drawing.Size(72, 32);
		this._btSave.TabIndex = 13;
		//this._btSave.UseVisualStyleBackColor = true;
		this._btSave.Click += new System.EventHandler(_btSave_Click);
		this._txtPosition.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		//this._txtPosition.Label = null;
		this._txtPosition.Location = new System.Drawing.Point(16, 120);
		this._txtPosition.Name = "_txtPosition";
		this._txtPosition.Size = new System.Drawing.Size(451, 26);
		this._txtPosition.TabIndex = 12;
		this.apcLabel3.AutoSize = true;
		this.apcLabel3.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.apcLabel3.Location = new System.Drawing.Point(12, 96);
		this.apcLabel3.Name = "apcLabel3";
		this.apcLabel3.Size = new System.Drawing.Size(95, 20);
		this.apcLabel3.TabIndex = 11;
		this.apcLabel3.Text = "Vị trí hiển thị";
		this._txtTitle.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.Suggest;
		this._txtTitle.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.CustomSource;
		this._txtTitle.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		//this._txtTitle.Label = null;
		this._txtTitle.Location = new System.Drawing.Point(16, 62);
		this._txtTitle.Name = "_txtTitle";
		this._txtTitle.Size = new System.Drawing.Size(451, 26);
		this._txtTitle.TabIndex = 10;
		this.apcLabel1.AutoSize = true;
		this.apcLabel1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.apcLabel1.Location = new System.Drawing.Point(12, 40);
		this.apcLabel1.Name = "apcLabel1";
		this.apcLabel1.Size = new System.Drawing.Size(110, 20);
		this.apcLabel1.TabIndex = 9;
		this.apcLabel1.Text = "Tên dữ liệu";
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
		base.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
		base.ClientSize = new System.Drawing.Size(479, 180);
		base.Controls.Add(this._cbxIsShow);
		base.Controls.Add(this._btClose);
		base.Controls.Add(this._btSave);
		base.Controls.Add(this._txtPosition);
		base.Controls.Add(this.apcLabel3);
		base.Controls.Add(this._txtTitle);
		base.Controls.Add(this.apcLabel1);
		base.Name = "F_Client_Attribute_Search_Edit";
		this.Text = "Sửa Tên Dữ Liệu tìm kiếm khách hàng";
		base.Load += new System.EventHandler(F_Client_Attribute_Search_Edit_Load);
		base.ResumeLayout(false);
		base.PerformLayout();
	}
}
