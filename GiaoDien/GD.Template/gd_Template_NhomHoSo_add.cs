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
using System.Reflection;

namespace GD.Template;

public class gd_Template_NhomHoSo_add : BaseForm
{
	private FormHelper<CategoryCreateModel> _formHelper;

	private ITemplateCategoryService _templateCategoryService;

	private IContainer components;

	private Button_5491 _btSave;

	private Button_5491 _btClose;

	private TextBox_5491 _txtTitle;
    private LabelMB _label1;

    private Btn_Switch _cbIsShow;

	private DropDownList_5491 _cbGroups;

	private TextBox_5491 _txtPosition;

    private UIImageButton ImgMenu;

    private Btn_Switch cbAddBreackLine;

	public EventHandler SuccessCallBack { get; set; }

	public gd_Template_NhomHoSo_add(ITemplateCategoryService templateCategoryService)
	{
		InitializeComponent();
		_templateCategoryService = templateCategoryService;
		_formHelper = new FormHelper<CategoryCreateModel>();
	}

	public void Init(int nextPosition, Guid groupId)
	{
		_txtPosition.Text = nextPosition.ToString();
		_cbIsShow.Checked = true;
		_cbGroups.SetDataSource(_templateCategoryService.GetGroups(FormCore.User), "Title", "Id");
		_cbGroups.SelectedValue = groupId;
		_formHelper.Map(_cbIsShow, (CategoryCreateModel m) => m.IsShow).Map(_txtTitle, (CategoryCreateModel m) => m.Title).Map(_txtPosition, (CategoryCreateModel m) => m.Position)
			.Map(cbAddBreackLine, (CategoryCreateModel m) => m.IsShowBreakLine).Map(new ImageButtonWrapper_5491(ImgMenu), (CategoryCreateModel m) => m.ImgMenu);
		ImgMenu.Text = "blank";
    }

	private void f_template_category_add_Load(object sender, EventArgs e)
	{
	}
    private void _btImage_Click(object sender, EventArgs e)
    {
        gd_template_Img_Menu obj = new gd_template_Img_Menu();
        obj.SuccessFunc = delegate (string txtimg, string txtimg2)
        {
            Bitmap menuIcon = null;
            var propertyInfo = typeof(IconsMenu).GetProperty(txtimg, BindingFlags.Static | BindingFlags.Public);
            menuIcon = (Bitmap)propertyInfo.GetValue(null, null);
            ImgMenu.Image = menuIcon;
            ImgMenu.Text = txtimg;
            ImgMenu.Name = txtimg;
        };
        obj.ShowDialog();
    }
    private void _btSave_Click(object sender, EventArgs e)
	{
		_formHelper.Model.GroupId = _cbGroups.SelectedValueT<Guid>();
		ResponseModel<Guid> responseModel = _templateCategoryService.CreateCategory(FormCore.User, _formHelper.Model);
		if (responseModel.Status == Status.Success)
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
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(GD.Template.gd_Template_NhomHoSo_add));
		this._btSave = new Controls.Controls.Button_5491();
		this._btClose = new Controls.Controls.Button_5491();
		this._txtTitle = new Controls.Controls.TextBox_5491();
		this._cbIsShow = new Controls.Controls.Btn_Switch();
		this._cbGroups = new Controls.Controls.DropDownList_5491();
		this._txtPosition = new Controls.Controls.TextBox_5491();
		this.cbAddBreackLine = new Controls.Controls.Btn_Switch();
        this.ImgMenu = new Sunny.UI.UIImageButton();
        this._label1 = new Controls.Controls.LabelMB();
        base.SuspendLayout();
		this._btSave.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
		this._btSave.ButtonType = global::Controls.Controls.ButtonType.Done;
		this._btSave.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._btSave.Location = new System.Drawing.Point(300, 252);
		this._btSave.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
		this._btSave.Name = "_btSave";
		this._btSave.Padding = new System.Windows.Forms.Padding(0, 0, 5, 0);
		this._btSave.Size = new System.Drawing.Size(78, 32);
		this._btSave.TabIndex = 4;
		this._btSave.Text = "&Lưu";
		this._btSave.Click += new System.EventHandler(_btSave_Click);
		this._btClose.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
		this._btClose.ButtonType = global::Controls.Controls.ButtonType.Close;
		this._btClose.DialogResult = System.Windows.Forms.DialogResult.Cancel;
		this._btClose.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._btClose.Location = new System.Drawing.Point(386, 252);
		this._btClose.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
		this._btClose.Name = "_btClose";
		this._btClose.Padding = new System.Windows.Forms.Padding(0, 0, 5, 0);
		this._btClose.Size = new System.Drawing.Size(87, 32);
		this._btClose.TabIndex = 5;
		this._btClose.Text = "Đón&g";
		this._btClose.Click += new System.EventHandler(_btClose_Click);
		this._txtTitle.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this._txtTitle.HideLabel = false;
		this._txtTitle.Label = "Tên nhóm hồ sơ";
		this._txtTitle.Location = new System.Drawing.Point(10, 35);
		this._txtTitle.Margin = new System.Windows.Forms.Padding(4);
		this._txtTitle.Name = "_txtTitle";
		this._txtTitle.ReadOnly = false;
		this._txtTitle.Size = new System.Drawing.Size(463, 50);
		this._txtTitle.TabIndex = 0;
		this._txtTitle.UseSystemPasswordChar = false;
		this._cbIsShow.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
        this._cbIsShow.Checked = false;
		this._cbIsShow.Label = "Hiển thị";
		this._cbIsShow.Location = new System.Drawing.Point(10, 217);
		this._cbIsShow.Margin = new System.Windows.Forms.Padding(4);
		this._cbIsShow.Name = "_cbIsShow";
		this._cbIsShow.Size = new System.Drawing.Size(114, 24);
		this._cbIsShow.TabIndex = 3;
		this._cbGroups.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		//this._cbGroups.ComboBoxStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this._cbGroups.IsTrigger = false;
		this._cbGroups.Label = "Tên Menu";
		this._cbGroups.Location = new System.Drawing.Point(10, 89);
		this._cbGroups.Name = "_cbGroups";
		this._cbGroups.SelectedIndex = -1;
		this._cbGroups.Size = new System.Drawing.Size(464, 50);
		this._cbGroups.TabIndex = 1;
		this._txtPosition.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this._txtPosition.HideLabel = false;
		this._txtPosition.Label = "Vị trí hiển thị";
		this._txtPosition.Location = new System.Drawing.Point(10, 146);
		this._txtPosition.Margin = new System.Windows.Forms.Padding(4);
		this._txtPosition.Name = "_txtPosition";
		this._txtPosition.ReadOnly = false;
		this._txtPosition.Size = new System.Drawing.Size(463, 50);
		this._txtPosition.TabIndex = 2;
		this._txtPosition.UseSystemPasswordChar = false;
		this.cbAddBreackLine.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
		this.cbAddBreackLine.Checked = false;
		this.cbAddBreackLine.Label = "Tạo đường phân cách trước nhóm hồ sơ";
		this.cbAddBreackLine.Location = new System.Drawing.Point(121, 217);
		this.cbAddBreackLine.Margin = new System.Windows.Forms.Padding(4);
		this.cbAddBreackLine.Name = "cbAddBreackLine";
		this.cbAddBreackLine.Size = new System.Drawing.Size(353, 24);
		this.cbAddBreackLine.TabIndex = 16;
        //label1
        this._label1.Anchor = (System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left);
        this._label1.Text = "Thay đổi Icon Menu:";
        this._label1.Location = new System.Drawing.Point(10, 177);
        this._label1.Name = "_label1";
        this._label1.Size = new System.Drawing.Size(180, 30);
        //
        //img menu
        this.ImgMenu.Anchor = (System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left);
        this.ImgMenu.Location = new System.Drawing.Point(170, 168);
        this.ImgMenu.Name = "blank";
        this.ImgMenu.Size = new System.Drawing.Size(140, 40);
        this.ImgMenu.Image = IconsMenu.blank;
        this.ImgMenu.ImageOffset = new System.Drawing.Point(57, 0);
        this.ImgMenu.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
        this.ImgMenu.Text = "blank";
        this.ImgMenu.Click += new System.EventHandler(_btImage_Click);
        //
        base.AcceptButton = this._btSave;
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
		base.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
		base.CancelButton = this._btClose;
		base.ClientSize = new System.Drawing.Size(486, 296);
		base.Controls.Add(this.cbAddBreackLine);
		base.Controls.Add(this._txtPosition);
		base.Controls.Add(this._cbGroups);
		base.Controls.Add(this._cbIsShow);
		base.Controls.Add(this._txtTitle);
		base.Controls.Add(this._btClose);
		base.Controls.Add(this._btSave);
		base.Controls.Add(this._label1);
		base.Controls.Add(this.ImgMenu);
        base.Name = "f_template_category_add";
		this.Text = "Thêm nhóm hồ sơ";
		base.Load += new System.EventHandler(f_template_category_add_Load);
		base.ResumeLayout(false);
	}
}
