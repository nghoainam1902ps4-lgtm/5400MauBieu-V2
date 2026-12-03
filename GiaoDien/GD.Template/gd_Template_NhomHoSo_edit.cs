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

public class gd_Template_NhomHoSo_edit : BaseForm
{
	private Guid _categoryId;

	private ITemplateCategoryService _templateCategoryService;

	private FormHelper<CategoryEditModel> _formHelper;

	private IContainer components;

	private TextBox_5491 _txtPosition;

	private Btn_Switch _cbIsShow;

	private TextBox_5491 _txtTitle;

	private Button_5491 _btClose;

	private Button_5491 _btSave;

	private DropDownList_5491 _cbGroups;

	private Btn_Switch cbAddBreackLine;

    private LabelMB _label1;
    private UIImageButton ImgMenu;

    public EventHandler SuccessCallBack { get; set; }

	public gd_Template_NhomHoSo_edit(ITemplateCategoryService templateCategoryService)
	{
		InitializeComponent();
		_templateCategoryService = templateCategoryService;
		_formHelper = new FormHelper<CategoryEditModel>();
	}

	public void Init(Guid categoryId)
	{
		CategoryEditModel updateCategory = _templateCategoryService.GetUpdateCategory(FormCore.User, categoryId);
		_categoryId = categoryId;
		_cbGroups.SetDataSource(_templateCategoryService.GetGroups(FormCore.User), "Title", "Id");
		_cbGroups.SelectedValue = updateCategory.GroupId;
		_formHelper.Map(_cbIsShow, (CategoryEditModel m) => m.IsShow).Map(_txtTitle, (CategoryEditModel m) => m.Title).Map(_txtPosition, (CategoryEditModel m) => m.Position)
			.Map(cbAddBreackLine, (CategoryEditModel m) => m.IsShowBreakLine).Map(new ImageButtonWrapper_5491(ImgMenu), (CategoryEditModel m) => m.ImgMenu);
		_formHelper.Model = updateCategory;
        string txtimg = _formHelper.Model.ImgMenu;
        if (txtimg != null)
        {
            Bitmap menuIcon = null;
            var propertyInfo = typeof(IconsMenu).GetProperty(txtimg, BindingFlags.Static | BindingFlags.Public);
            menuIcon = (Bitmap)propertyInfo.GetValue(null, null);
            ImgMenu.Image = menuIcon;
			ImgMenu.Text = txtimg;
        }
        else
        {
            ImgMenu.Image = IconsMenu.blank;
            ImgMenu.Text = "blank";
        }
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
    private void f_template_category_edit_Load(object sender, EventArgs e)
	{
	}

	private void _btSave_Click(object sender, EventArgs e)
	{
		_formHelper.Model.GroupId = _cbGroups.SelectedValueT<Guid>();
		ResponseModel responseModel = _templateCategoryService.UpdateCategory(FormCore.User, _formHelper.Model);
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
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(GD.Template.gd_Template_NhomHoSo_edit));
		this._txtPosition = new Controls.Controls.TextBox_5491();
		this._cbIsShow = new Controls.Controls.Btn_Switch();
		this._txtTitle = new Controls.Controls.TextBox_5491();
		this._btClose = new Controls.Controls.Button_5491();
		this._btSave = new Controls.Controls.Button_5491();
		this._cbGroups = new Controls.Controls.DropDownList_5491();
		this.cbAddBreackLine = new Controls.Controls.Btn_Switch();
        this.ImgMenu = new Sunny.UI.UIImageButton();
        this._label1 = new Controls.Controls.LabelMB();
        base.SuspendLayout();
		this._txtPosition.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this._txtPosition.HideLabel = false;
		this._txtPosition.Label = "Vị trí hiển thị";
		this._txtPosition.Location = new System.Drawing.Point(12, 146);
		this._txtPosition.Margin = new System.Windows.Forms.Padding(4);
		this._txtPosition.Name = "_txtPosition";
		this._txtPosition.ReadOnly = false;
		this._txtPosition.Size = new System.Drawing.Size(463, 50);
		this._txtPosition.TabIndex = 8;
		this._txtPosition.UseSystemPasswordChar = false;
		this._cbIsShow.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
        this._cbIsShow.Checked = false;
		this._cbIsShow.Label = "Hiển thị";
		this._cbIsShow.Location = new System.Drawing.Point(12, 220);
		this._cbIsShow.Margin = new System.Windows.Forms.Padding(4);
		this._cbIsShow.Name = "_cbIsShow";
		this._cbIsShow.Size = new System.Drawing.Size(138, 24);
		this._cbIsShow.TabIndex = 9;
		this._txtTitle.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this._txtTitle.HideLabel = false;
		this._txtTitle.Label = "Tên nhóm hồ sơ";
		this._txtTitle.Location = new System.Drawing.Point(12, 89);
		this._txtTitle.Margin = new System.Windows.Forms.Padding(4);
		this._txtTitle.Name = "_txtTitle";
		this._txtTitle.ReadOnly = false;
		this._txtTitle.Size = new System.Drawing.Size(463, 50);
		this._txtTitle.TabIndex = 6;
		this._txtTitle.UseSystemPasswordChar = false;
		this._btClose.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
		this._btClose.ButtonType = global::Controls.Controls.ButtonType.Close;
		this._btClose.DialogResult = System.Windows.Forms.DialogResult.Cancel;
		this._btClose.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._btClose.Location = new System.Drawing.Point(386, 253);
		this._btClose.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
		this._btClose.Name = "_btClose";
		this._btClose.Padding = new System.Windows.Forms.Padding(0, 0, 5, 0);
		this._btClose.Size = new System.Drawing.Size(89, 32);
		this._btClose.TabIndex = 11;
		this._btClose.Text = "Đón&g";
		this._btClose.Click += new System.EventHandler(_btClose_Click);
		this._btSave.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
		this._btSave.ButtonType = global::Controls.Controls.ButtonType.Done;
		this._btSave.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._btSave.Location = new System.Drawing.Point(299, 253);
		this._btSave.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
		this._btSave.Name = "_btSave";
		this._btSave.Padding = new System.Windows.Forms.Padding(0, 0, 5, 0);
		this._btSave.Size = new System.Drawing.Size(79, 32);
		this._btSave.TabIndex = 10;
		this._btSave.Text = "&Lưu";
		this._btSave.Click += new System.EventHandler(_btSave_Click);
		this._cbGroups.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		//this._cbGroups.ComboBoxStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this._cbGroups.IsTrigger = false;
		this._cbGroups.Label = "Tên Menu";
		this._cbGroups.Location = new System.Drawing.Point(12, 35);
		this._cbGroups.Name = "_cbGroups";
		this._cbGroups.SelectedIndex = -1;
		this._cbGroups.Size = new System.Drawing.Size(463, 50);
		this._cbGroups.TabIndex = 12;
		this.cbAddBreackLine.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
		this.cbAddBreackLine.Checked = false;
		this.cbAddBreackLine.Label = "Tạo đường phân cách trước nhóm hồ sơ";
		this.cbAddBreackLine.Location = new System.Drawing.Point(121, 220);
		this.cbAddBreackLine.Margin = new System.Windows.Forms.Padding(4);
		this.cbAddBreackLine.Name = "cbAddBreackLine";
		this.cbAddBreackLine.Size = new System.Drawing.Size(354, 24);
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
        this.cbAddBreackLine.TabIndex = 15;
		base.AcceptButton = this._btSave;
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
		base.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
		base.ClientSize = new System.Drawing.Size(489, 296);
		base.Controls.Add(this.cbAddBreackLine);
		base.Controls.Add(this._cbGroups);
		base.Controls.Add(this._txtPosition);
		base.Controls.Add(this._cbIsShow);
		base.Controls.Add(this._txtTitle);
		base.Controls.Add(this._btClose);
		base.Controls.Add(this._btSave);
		base.Controls.Add(this.ImgMenu);
		base.Controls.Add(this._label1);
        base.Name = "f_template_category_edit";
		this.Text = "Sửa nhóm hồ sơ";
		base.Load += new System.EventHandler(f_template_category_edit_Load);
		base.ResumeLayout(false);
	}
}
