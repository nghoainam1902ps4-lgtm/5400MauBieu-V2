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
using Models.ResourceFiles.Messages;
using Models.ResourceFiles.Core;
using Sunny.UI;
using MSel.Template;
using System.Collections.Generic;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;
using System.Reflection;

namespace GD.Template;

public class gd_Template_Menu_add : BaseForm
{
	private FormHelper<ModuleCreateModel> _formHelper;

	private ITemplateModuleService _templateModuleService;

	private IContainer components;

	private Button_5491 _btSave;

	private LabelMB _label1;

    private Button_5491 _btClose;

	private TextBox_5491 _txtTitle;

	private Btn_Switch _cbIsShow;

	private TextBox_5491 _txtPosition;
	private UIImageButton _imgMenu;

	public EventHandler SuccessCallBack { get; set; }

	public gd_Template_Menu_add(ITemplateModuleService templateModuleService)
	{
		InitializeComponent();
		_templateModuleService = templateModuleService;
		_formHelper = new FormHelper<ModuleCreateModel>();
	}

	public void Init(int nextPosition)
	{
		_txtPosition.Text = nextPosition.ToString();
	}

	private void f_template_module_add_Load(object sender, EventArgs e)
	{
		_cbIsShow.Checked = true;
		//_formHelper.Map(_cbIsShow, (ModuleCreateModel m) => m.IsShow).Map(_txtTitle, (ModuleCreateModel m) => m.Title).Map(_txtPosition, (ModuleCreateModel m) => m.Position);
        _formHelper.Map(_cbIsShow, (ModuleCreateModel m) => m.IsShow).Map(_txtTitle, (ModuleCreateModel m) => m.Title).Map(_txtPosition, (ModuleCreateModel m) => m.Position).Map(new ImageButtonWrapper_5491(_imgMenu), (ModuleCreateModel m) => m.ImgMenu);
		_imgMenu.Text = "ic_work";
    }

	private void _btSave_Click(object sender, EventArgs e)
	{
		ResponseModel<Guid> responseModel = _templateModuleService.CreateModule(FormCore.User, _formHelper.Model);
        //if (responseModel.Status == Status.Success)
        if (responseModel.Status == Models.Enums.Status.Success)
        {
			SuccessCallBack?.Invoke(this, null);
            this.ShowSuccessTip(Res_Messages.UpdateSuccess);
            Close();
			FormCore.MainForm.ReloadMenu();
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
    private void _btImage_Click(object sender, EventArgs e)
    {
            gd_template_Img_Menu obj = new gd_template_Img_Menu();
            obj.SuccessFunc = delegate (string txtimg,string txtimg2)
            {
                Bitmap menuIcon = null;
                var propertyInfo = typeof(IconsMenu).GetProperty(txtimg, BindingFlags.Static | BindingFlags.Public);
                menuIcon = (Bitmap)propertyInfo.GetValue(null, null);
				_imgMenu.Image = menuIcon;
                _imgMenu.Text = txtimg;
				_imgMenu.Name = txtimg;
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
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(GD.Template.gd_Template_Menu_add));
		this._btSave = new Controls.Controls.Button_5491();
		this._btClose = new Controls.Controls.Button_5491();
		this._txtTitle = new Controls.Controls.TextBox_5491();
		this._cbIsShow = new Controls.Controls.Btn_Switch();
		this._imgMenu = new Sunny.UI.UIImageButton();
        this._txtPosition = new Controls.Controls.TextBox_5491();
		this._label1 = new Controls.Controls.LabelMB();
        base.SuspendLayout();
		this._btSave.Anchor = (System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right);
        this._btSave.ButtonType = global::Controls.Controls.ButtonType.Done;
		this._btSave.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._btSave.Location = new System.Drawing.Point(224, 210);
		this._btSave.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
		this._btSave.Name = "_btSave";
		this._btSave.Padding = new System.Windows.Forms.Padding(0, 0, 5, 0);
		this._btSave.Size = new System.Drawing.Size(74, 32);
		this._btSave.TabIndex = 4;
		this._btSave.Text = "&Lưu";
        this._btSave.Click += new System.EventHandler(_btSave_Click);

		this._btClose.Anchor = (System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right);
        this._btClose.ButtonType = global::Controls.Controls.ButtonType.Close;
		this._btClose.DialogResult = System.Windows.Forms.DialogResult.Cancel;
		this._btClose.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._btClose.Location = new System.Drawing.Point(306, 210);
		this._btClose.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
		this._btClose.Name = "_btClose";
		this._btClose.Padding = new System.Windows.Forms.Padding(0, 0, 5, 0);
		this._btClose.Size = new System.Drawing.Size(86, 32);
		this._btClose.TabIndex = 5;
		this._btClose.Text = "Đón&g";
		this._btClose.Click += new System.EventHandler(_btClose_Click);
		this._txtTitle.Anchor = (System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right);
        this._txtTitle.HideLabel = false;
		this._txtTitle.Label = "Tên Menu";
		this._txtTitle.Location = new System.Drawing.Point(10, 35);
		this._txtTitle.Margin = new System.Windows.Forms.Padding(4);
		this._txtTitle.Name = "_txtTitle";
		this._txtTitle.ReadOnly = false;
		this._txtTitle.Size = new System.Drawing.Size(382, 50);
		this._txtTitle.TabIndex = 0;
		this._txtTitle.UseSystemPasswordChar = false;
		this._cbIsShow.Anchor = (System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left);
        this._cbIsShow.Checked = false;
		this._cbIsShow.Label = "Hiển thị";
		this._cbIsShow.Location = new System.Drawing.Point(13, 215);
		this._cbIsShow.Margin = new System.Windows.Forms.Padding(4);
		this._cbIsShow.Name = "_cbIsShow";
		this._cbIsShow.Size = new System.Drawing.Size(200, 22);
		this._cbIsShow.TabIndex = 3;
		this._txtPosition.Anchor = (System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right);
        this._txtPosition.HideLabel = false;
		this._txtPosition.Label = "Vị trí hiển thị";
		this._txtPosition.Location = new System.Drawing.Point(13, 97);
		this._txtPosition.Margin = new System.Windows.Forms.Padding(4);
		this._txtPosition.Name = "_txtPosition";
		this._txtPosition.ReadOnly = false;
		this._txtPosition.Size = new System.Drawing.Size(379, 50);
		this._txtPosition.TabIndex = 2;
		this._txtPosition.UseSystemPasswordChar = false;
		//img menu
		this._imgMenu.Anchor = (System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left);
        this._imgMenu.Location = new System.Drawing.Point(170, 158);
		this._imgMenu.Name = "ic_work";
		this._imgMenu.Size = new System.Drawing.Size(140, 40);
		this._imgMenu.Image = IconsMenu.ic_work;
		this._imgMenu.ImageOffset = new System.Drawing.Point(57 ,0);
        this._imgMenu.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
		this._imgMenu.Text = "ic_work";
		this._imgMenu.Click += new System.EventHandler(_btImage_Click);
		//this._imgMenu.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
        //label1
		this._label1.Anchor = (System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left);
        this._label1.Text = "Thay đổi Icon Menu:";
		this._label1.Location = new System.Drawing.Point(13, 165);
		this._label1.Name = "_label1";
		this._label1.Size = new System.Drawing.Size(180, 30);
        //
        base.AcceptButton = this._btSave;
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
		base.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
		base.CancelButton = this._btClose;
		base.ClientSize = new System.Drawing.Size(403, 251);
		base.Controls.Add(this._txtPosition);
		base.Controls.Add(this._cbIsShow);
		base.Controls.Add(this._txtTitle);
		base.Controls.Add(this._btClose);
		base.Controls.Add(this._btSave);
		base.Controls.Add(this._imgMenu);
		base.Controls.Add(this._label1);
        base.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
		base.MaximizeBox = false;
		base.Name = "f_template_module_add";
		this.Text = "Thêm nút bấm Menu";
		base.Load += new System.EventHandler(f_template_module_add_Load);
		base.ResumeLayout(false);
	}
}
