using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using Controls.Controls;
using Controls.Forms;
using Models.Enums;
using Models.Interfaces.Core;
using Models.Interfaces.Info;
using Models.Models.Core;
using Models.Models.Info;
using Models.ResourceFiles.Messages;
using Sunny.UI;

namespace GD.Template;

public class GD_Template_Info_ThongtinCN_Edit_Row : BaseForm, IFormOwner
{
	private Guid _id;

	private int _siteId;

	private IInfoBranchBusiness _infoBranchBusiness;

	private IInfoService _infoService;

	private FormHelper<InfoRefBranchEditModel> _formHelper;

	private IContainer components;

	private Button_5491 _btSave;

	private Button_5491 _btClose;

	private TextBox_5491 _txtTitle;

	private TextBox_5491 _txtPosition;

	private RichText_MB _txtDefault;

	private DropDownList_5491 _txtReference;

	private LabelMB btnFormulaHelp;

	private Btn_Switch cbAcceptEdit;

	public Action SuccessCallBack { get; set; }

	public GD_Template_Info_ThongtinCN_Edit_Row(IInfoBranchBusiness business, IInfoService infoService)
	{
		InitializeComponent();
		_infoBranchBusiness = business;
		_infoService = infoService;
		_formHelper = new FormHelper<InfoRefBranchEditModel>();
	}

	public void Init(Guid id, int siteId)
	{
		_infoBranchBusiness.Init(this);
		_id = id;
		_siteId = siteId;
		_formHelper.Model.Id = _id;
		_formHelper.Map(_txtTitle, (InfoRefBranchEditModel m) => m.Title).Map(_txtDefault, (InfoRefBranchEditModel m) => m.Value).Map(_txtPosition, (InfoRefBranchEditModel m) => m.Position);
		_infoBranchBusiness.LoadData(FormCore.User, FormCore.User.BranchSiteId, delegate(ResponseModel<List<InfoBranchModel>> response)
		{
			if (!response.IsSuccess)
			{
				//ShowError(response.Message);
				this.ShowErrorDialog(Res_Warning.ErrorTitle, response.Message, UIStyle.Red, true, 3000);

                Close();
			}
			else
			{
				List<InfoBranchModel> list = response.Data.Where((InfoBranchModel q) => q.Id != id).ToList();
				list.Insert(0, new InfoBranchModel
				{
					Id = Guid.Empty,
					Key = ""
				});
				_txtReference.SetDataSource(list, "Key", "Id");
			}
		});
	}

	private void F_Info_Ref_Branch_Edit_Load(object sender, EventArgs e)
	{
		_infoBranchBusiness.LoadUpdateRefBranch(FormCore.User, _id, delegate(InfoRefBranchEditModel model)
		{
			_formHelper.Model = model;
			_txtReference.SelectedValue = _formHelper.Model.AttrReference;
			cbAcceptEdit.Checked = model.IsAllowEditInProfile;
		});
	}

	private void _btSave_Click(object sender, EventArgs e)
	{
		_formHelper.Model.AttrReference = _txtReference.SelectedValueT<Guid?>();
		if (_formHelper.Model.AttrReference == Guid.Empty)
		{
			_formHelper.Model.AttrReference = null;
		}
		_formHelper.Model.IsAllowEditInProfile = cbAcceptEdit.Checked;
		_infoBranchBusiness.UpdateRefBranch(FormCore.User, _siteId, _formHelper.Model, delegate(ResponseModel response)
		{
			if (response.Status == Status.Success)
			{
				SuccessCallBack?.Invoke();
                this.ShowSuccessTip(Res_Messages.UpdateSuccess);
                Close();
			}
			else
			{
				//ShowMessage(response.Message);
                this.ShowWarningTip(response.Message);
            }
		});
	}

	private void _btClose_Click(object sender, EventArgs e)
	{
		Close();
	}

	private void btnFormulaHelp_Click(object sender, EventArgs e)
	{
		List<string> attrs = (from q in _infoService.GetBranchInfo(FormCore.User, _siteId)
			select q.Key).ToList();
		gd_Template_Import_formula obj = new gd_Template_Import_formula(_txtDefault.Text);
		obj.Init(attrs);
		obj.TextChangingEvent = delegate(string txt)
		{
			_txtDefault.Text = txt;
		};
		obj.ShowDialog();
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
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(GD.Template.GD_Template_Info_ThongtinCN_Edit_Row));
		this._btSave = new Controls.Controls.Button_5491();
		this._btClose = new Controls.Controls.Button_5491();
		this._txtTitle = new Controls.Controls.TextBox_5491();
		this._txtPosition = new Controls.Controls.TextBox_5491();
		this._txtDefault = new Controls.Controls.RichText_MB();
		this._txtReference = new Controls.Controls.DropDownList_5491();
		//this.btnFormulaHelp = new System.Windows.Forms.Label();
		this.btnFormulaHelp = new Controls.Controls.LabelMB();
        this.cbAcceptEdit = new Controls.Controls.Btn_Switch();
		base.SuspendLayout();
		this._btSave.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
		this._btSave.ButtonType = global::Controls.Controls.ButtonType.Done;
		this._btSave.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._btSave.Location = new System.Drawing.Point(480, 435);
		this._btSave.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
		this._btSave.Name = "_btSave";
		this._btSave.Padding = new System.Windows.Forms.Padding(0, 0, 5, 0);
		this._btSave.Size = new System.Drawing.Size(77, 32);
		this._btSave.TabIndex = 3;
		this._btSave.Text = "&Lưu";
		this._btSave.Click += new System.EventHandler(_btSave_Click);
		this._btClose.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
		this._btClose.ButtonType = global::Controls.Controls.ButtonType.Close;
		this._btClose.DialogResult = System.Windows.Forms.DialogResult.Cancel;
		this._btClose.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._btClose.Location = new System.Drawing.Point(565, 435);
		this._btClose.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
		this._btClose.Name = "_btClose";
		this._btClose.Padding = new System.Windows.Forms.Padding(0, 0, 5, 0);
		this._btClose.Size = new System.Drawing.Size(86, 32);
		this._btClose.TabIndex = 4;
		this._btClose.Text = "Đón&g";
		this._btClose.Click += new System.EventHandler(_btClose_Click);
		this._txtTitle.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this._txtTitle.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.None;
		this._txtTitle.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.None;
		this._txtTitle.HideLabel = false;
		this._txtTitle.Label = "Title";
		this._txtTitle.Location = new System.Drawing.Point(12, 35);
		this._txtTitle.Name = "_txtTitle";
		this._txtTitle.ReadOnly = false;
		this._txtTitle.Size = new System.Drawing.Size(640, 50);
		this._txtTitle.TabIndex = 0;
		this._txtTitle.UseSystemPasswordChar = false;
		this._txtPosition.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this._txtPosition.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.None;
		this._txtPosition.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.None;
		this._txtPosition.HideLabel = false;
		this._txtPosition.Label = "Vị trí hiển thị";
		this._txtPosition.Location = new System.Drawing.Point(11, 301);
		this._txtPosition.Name = "_txtPosition";
		this._txtPosition.ReadOnly = false;
		this._txtPosition.Size = new System.Drawing.Size(640, 50);
		this._txtPosition.TabIndex = 2;
		this._txtPosition.UseSystemPasswordChar = false;
		this._txtDefault.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this._txtDefault.HideLabel = false;
		this._txtDefault.Label = "Công thức";
		this._txtDefault.Location = new System.Drawing.Point(9, 86);
		this._txtDefault.Name = "_txtDefault";
		this._txtDefault.Padding = new System.Windows.Forms.Padding(3, 0, 3, 3);
		this._txtDefault.ReadOnly = false;
		this._txtDefault.Size = new System.Drawing.Size(645, 206);
		this._txtDefault.TabIndex = 1;
		this._txtReference.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		//this._txtReference.ComboBoxStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this._txtReference.IsTrigger = false;
		this._txtReference.Label = "Dữ liệu liên kết";
		this._txtReference.Location = new System.Drawing.Point(11, 360);
		this._txtReference.Name = "_txtReference";
		this._txtReference.SelectedIndex = -1;
		this._txtReference.SelectedValue = null;
		this._txtReference.Size = new System.Drawing.Size(640, 50);
		this._txtReference.TabIndex = 26;
		this.btnFormulaHelp.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		this.btnFormulaHelp.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.btnFormulaHelp.Cursor = System.Windows.Forms.Cursors.Hand;
		this.btnFormulaHelp.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.btnFormulaHelp.Location = new System.Drawing.Point(508, 89);
		this.btnFormulaHelp.Margin = new System.Windows.Forms.Padding(0);
		this.btnFormulaHelp.Name = "btnFormulaHelp";
		this.btnFormulaHelp.Size = new System.Drawing.Size(142, 26);
		this.btnFormulaHelp.TabIndex = 27;
		this.btnFormulaHelp.Text = "Công thức";
		this.btnFormulaHelp.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		this.btnFormulaHelp.Click += new System.EventHandler(btnFormulaHelp_Click);
		this.cbAcceptEdit.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
        this.cbAcceptEdit.Checked = false;
		this.cbAcceptEdit.Label = "Cho phép sửa trong hồ sơ khác với công thức đang có";
		this.cbAcceptEdit.Location = new System.Drawing.Point(12, 435);
		this.cbAcceptEdit.Name = "cbAcceptEdit";
		this.cbAcceptEdit.Size = new System.Drawing.Size(437, 28);
		this.cbAcceptEdit.TabIndex = 28;
		base.AcceptButton = this._btSave;
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
		base.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
		base.CancelButton = this._btClose;
		base.ClientSize = new System.Drawing.Size(664, 481);
		base.Controls.Add(this.cbAcceptEdit);
		base.Controls.Add(this.btnFormulaHelp);
		base.Controls.Add(this._txtReference);
		base.Controls.Add(this._txtDefault);
		base.Controls.Add(this._txtPosition);
		base.Controls.Add(this._txtTitle);
		base.Controls.Add(this._btClose);
		base.Controls.Add(this._btSave);
		base.Name = "F_Info_Ref_Branch_Edit";
		this.Text = "Sửa tên dữ liệu thông tin chi nhánh";
		base.Load += new System.EventHandler(F_Info_Ref_Branch_Edit_Load);
		base.ResumeLayout(false);
	}
}
