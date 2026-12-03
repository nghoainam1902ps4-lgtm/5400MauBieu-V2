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

public class GD_Template_Info_TTThongDung_Edit : BaseForm, IFormOwner
{
	private IInfoGeneralBusiness _business;

	private IInfoService _infoService;

	private FormHelper<InfoRefGeneralEditModel> _formHelper;

	private Guid _id;

	private IContainer components;

	private Button_5491 _btSave;

	private Button_5491 _btClose;

	private TextBox_5491 _txtTitle;

	private TextBox_5491 _txtPosition;

	private RichText_MB _txtDefault;

	private CheckBox_5491 _cbx_Update_All;

	private TextBox_5491 txtNote;

	private Label btnFormulaHelp;

	public Action SuccessCallBack { get; set; }

	public GD_Template_Info_TTThongDung_Edit(IInfoGeneralBusiness business, IInfoService infoService)
	{
		InitializeComponent();
		_business = business;
		_infoService = infoService;
		_formHelper = new FormHelper<InfoRefGeneralEditModel>();
	}

	public void Init(Guid id)
	{
		_business.Init(this);
		_id = id;
		_formHelper.Map(_txtTitle, (InfoRefGeneralEditModel m) => m.Title).Map(_txtDefault, (InfoRefGeneralEditModel m) => m.Value).Map(_cbx_Update_All, (InfoRefGeneralEditModel m) => m.UpdateForAll)
			.Map(_txtPosition, (InfoRefGeneralEditModel m) => m.Position)
			.Map(txtNote, (InfoRefGeneralEditModel q) => q.Note);
	}

	private void F_Info_Ref_General_Edit_Load(object sender, EventArgs e)
	{
		_business.LoadUpdateRefGeneral(FormCore.User, _id, delegate(InfoRefGeneralEditModel model)
		{
			_formHelper.Model = model;
		});
	}

	private void _btSave_Click(object sender, EventArgs e)
	{
		_business.UpdateRefGeneral(FormCore.User, _formHelper.Model, delegate(ResponseModel response)
		{
			if (response.Status == Status.Success)
			{
				SuccessCallBack?.Invoke();
                this.ShowSuccessTip(Res_Messages.UpdateSuccess);
                Close();
			}
			else
			{
				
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
		List<string> attrs = (from q in _infoService.GetRefGenerals(FormCore.User)
			select q.Title).ToList();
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
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(GD.Template.GD_Template_Info_TTThongDung_Edit));
		this._btSave = new Controls.Controls.Button_5491();
		this._btClose = new Controls.Controls.Button_5491();
		this._txtTitle = new Controls.Controls.TextBox_5491();
		this._txtPosition = new Controls.Controls.TextBox_5491();
		this._txtDefault = new Controls.Controls.RichText_MB();
		this._cbx_Update_All = new Controls.Controls.CheckBox_5491();
		this.txtNote = new Controls.Controls.TextBox_5491();
		this.btnFormulaHelp = new System.Windows.Forms.Label();
		base.SuspendLayout();
		this._btSave.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
		this._btSave.ButtonType = global::Controls.Controls.ButtonType.Done;
		this._btSave.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._btSave.Location = new System.Drawing.Point(480, 436);
		this._btSave.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
		this._btSave.Name = "_btSave";
		this._btSave.Padding = new System.Windows.Forms.Padding(0, 0, 5, 0);
		this._btSave.Size = new System.Drawing.Size(78, 32);
		this._btSave.TabIndex = 3;
		this._btSave.Text = "&Lưu";
		this._btSave.Click += new System.EventHandler(_btSave_Click);
		this._btClose.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
		this._btClose.ButtonType = global::Controls.Controls.ButtonType.Close;
		this._btClose.DialogResult = System.Windows.Forms.DialogResult.Cancel;
		this._btClose.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._btClose.Location = new System.Drawing.Point(570, 436);
		this._btClose.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
		this._btClose.Name = "_btClose";
		this._btClose.Padding = new System.Windows.Forms.Padding(0, 0, 5, 0);
		this._btClose.Size = new System.Drawing.Size(85, 32);
		this._btClose.TabIndex = 4;
		this._btClose.Text = "Đón&g";
		this._btClose.Click += new System.EventHandler(_btClose_Click);
		this._txtTitle.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this._txtTitle.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.None;
		this._txtTitle.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.None;
		this._txtTitle.HideLabel = false;
		this._txtTitle.Label = "Title";
		this._txtTitle.Location = new System.Drawing.Point(12, 35);
		this._txtTitle.Margin = new System.Windows.Forms.Padding(4);
		this._txtTitle.Name = "_txtTitle";
		this._txtTitle.ReadOnly = false;
		this._txtTitle.Size = new System.Drawing.Size(643, 51);
		this._txtTitle.TabIndex = 0;
		this._txtTitle.UseSystemPasswordChar = false;
		this._txtPosition.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this._txtPosition.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.None;
		this._txtPosition.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.None;
		this._txtPosition.HideLabel = false;
		this._txtPosition.Label = "Position";
		this._txtPosition.Location = new System.Drawing.Point(12, 359);
		this._txtPosition.Margin = new System.Windows.Forms.Padding(4);
		this._txtPosition.Name = "_txtPosition";
		this._txtPosition.ReadOnly = false;
		this._txtPosition.Size = new System.Drawing.Size(643, 60);
		this._txtPosition.TabIndex = 3;
		this._txtPosition.UseSystemPasswordChar = false;
		this._txtDefault.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this._txtDefault.HideLabel = false;
		this._txtDefault.Label = "Default";
		this._txtDefault.Location = new System.Drawing.Point(10, 86);
		this._txtDefault.Margin = new System.Windows.Forms.Padding(4);
		this._txtDefault.Name = "_txtDefault";
		this._txtDefault.Padding = new System.Windows.Forms.Padding(3, 0, 3, 3);
		this._txtDefault.ReadOnly = false;
		this._txtDefault.Size = new System.Drawing.Size(647, 210);
		this._txtDefault.TabIndex = 1;
		this._cbx_Update_All.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
		this._cbx_Update_All.Checked = false;
		this._cbx_Update_All.Label = "Cập nhật cho tất cả người dùng";
		this._cbx_Update_All.Location = new System.Drawing.Point(12, 439);
		this._cbx_Update_All.Name = "_cbx_Update_All";
		this._cbx_Update_All.Size = new System.Drawing.Size(250, 24);
		this._cbx_Update_All.TabIndex = 6;
		this._cbx_Update_All.Visible = false;
		this.txtNote.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.txtNote.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.None;
		this.txtNote.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.None;
		this.txtNote.HideLabel = false;
		this.txtNote.Label = "Note";
		this.txtNote.Location = new System.Drawing.Point(12, 297);
		this.txtNote.Margin = new System.Windows.Forms.Padding(4);
		this.txtNote.Name = "txtNote";
		this.txtNote.ReadOnly = false;
		this.txtNote.Size = new System.Drawing.Size(643, 60);
		this.txtNote.TabIndex = 2;
		this.txtNote.UseSystemPasswordChar = false;
		this.btnFormulaHelp.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		this.btnFormulaHelp.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.btnFormulaHelp.Cursor = System.Windows.Forms.Cursors.Hand;
		this.btnFormulaHelp.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.btnFormulaHelp.Location = new System.Drawing.Point(513, 89);
		this.btnFormulaHelp.Margin = new System.Windows.Forms.Padding(0);
		this.btnFormulaHelp.Name = "btnFormulaHelp";
		this.btnFormulaHelp.Size = new System.Drawing.Size(142, 26);
		this.btnFormulaHelp.TabIndex = 7;
		this.btnFormulaHelp.Text = "Công thức";
		this.btnFormulaHelp.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		this.btnFormulaHelp.Click += new System.EventHandler(btnFormulaHelp_Click);
		base.AcceptButton = this._btSave;
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
		base.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
		base.CancelButton = this._btClose;
		base.ClientSize = new System.Drawing.Size(664, 481);
		base.Controls.Add(this.btnFormulaHelp);
		base.Controls.Add(this.txtNote);
		base.Controls.Add(this._cbx_Update_All);
		base.Controls.Add(this._txtDefault);
		base.Controls.Add(this._txtPosition);
		base.Controls.Add(this._txtTitle);
		base.Controls.Add(this._btClose);
		base.Controls.Add(this._btSave);
		base.Name = "F_Info_Ref_General_Edit";
		this.Text = "Sửa Tên dữ liệu thông dụng";
		base.Load += new System.EventHandler(F_Info_Ref_General_Edit_Load);
		base.ResumeLayout(false);
	}
}
