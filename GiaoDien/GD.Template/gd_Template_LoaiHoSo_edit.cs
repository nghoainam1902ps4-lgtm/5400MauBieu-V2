using System;
using System.ComponentModel;
using System.Drawing;
using System.Reflection;
using System.Windows.Forms;
using Controls.Controls;
using Controls.Forms;
using Controls.Interfaces;
using Ninject;
using Ninject.Parameters;
using Models.Enums;
using Models.Helpers;
using Models.Interfaces.Template;
using Models.Models.Core;
using Models.Models.Template;
using Models.ResourceFiles.Core;
using Models.ResourceFiles.Messages;
using Sunny.UI;

namespace GD.Template;

public class gd_Template_LoaiHoSo_edit : BaseForm
{
	private Guid _id;

	private FormHelper<FolderEditModel> _formHelper;

	private ITemplateFolderService _templateFolderService;

	private ITemplateCategoryService _templateCategoryService;

	private ITemplateModuleService _templateModuleService;

	private IContainer components;

	private Btn_Switch _cbShowProject;

	private Btn_Switch _cbHide;

	private TextBox_5491 _txtTitle;

	//private Button_5491 _btClose;

	private Button_5491 _btSave;

	private TextBox_5491 _txtPosition;

	private Btn_Switch _cb_ShowFolderAttributes;

	private Btn_Switch _cb_ShowPersonalAttributes;

	private Btn_Switch _cb_ShowBranchAttributes;

	private Button_5491 btnClose;

	private DropDownList_5491 _cbGroups;

	private DropDownList_5491 _cbCategory;

	private Btn_Switch _cbIsShowCategoryType;

	private Button_5491 btnSelectFolder;

	private Label lbSelectedFolderName;

	private Btn_Switch cbAddBreackLine;

	public Action SuccessCallBack { get; set; }

    private LabelMB _label1;
    private UIImageButton ImgMenu;

    public gd_Template_LoaiHoSo_edit(ITemplateFolderService templateFolderService, ITemplateCategoryService templateCategoryService, ITemplateModuleService templateModuleService)
	{
		InitializeComponent();
		_templateFolderService = templateFolderService;
		_templateCategoryService = templateCategoryService;
		_templateModuleService = templateModuleService;
		_formHelper = new FormHelper<FolderEditModel>();
	}

	public void Init(Guid id)
	{
    FolderEditModel updateFolder = _templateFolderService.GetUpdateFolder(FormCore.User, id);
    var groups = _templateCategoryService.GetGroups(FormCore.User);
    _cbGroups.BindAndSelect(groups, "Title", "Id", updateFolder.Groupid);
    var categories = _templateCategoryService.GetCategories(FormCore.User, updateFolder.Groupid);
    _cbCategory.BindAndSelect(categories, "Title", "Id", updateFolder.Categoryid);
		_id = id;
		_formHelper.Map(_txtTitle, (FolderEditModel m) => m.Title).Map(_cbHide, (FolderEditModel m) => m.IsShow).Map(_txtPosition, (FolderEditModel m) => m.Position)
			.Map(_cb_ShowFolderAttributes, (FolderEditModel m) => m.IsHideFolderAttributes)
			.Map(_cb_ShowPersonalAttributes, (FolderEditModel m) => m.IsHidePersonalAttributes)
			.Map(_cbIsShowCategoryType, (FolderEditModel m) => m.IsShowCategoryType)
			.Map(_cb_ShowBranchAttributes, (FolderEditModel m) => m.IsHideBranchAttributes)
            .Map(new ImageButtonWrapper_5491(ImgMenu), (FolderEditModel m) => m.ImgMenu)
            .Map(cbAddBreackLine, (FolderEditModel m) => m.IsShowBreakLine);
		lbSelectedFolderName.Text = updateFolder.SelectedFolderName;
		_formHelper.Model = updateFolder;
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

	private void _cbGroups_SelectedIndexChanged(object sender, EventArgs e)
	{
    Guid groupId = _cbGroups.SelectedValueT<Guid>();
    if (groupId == Guid.Empty) return;
    var categories = _templateCategoryService.GetCategories(FormCore.User, groupId);
    _cbCategory.BindAndSelect(categories, "Title", "Id", _formHelper?.Model?.Categoryid);
	}

	private void f_template_category_edit_Load(object sender, EventArgs e)
	{
        //MessageBox.Show($"SelectedValue of _cbCategory: {_cbCategory.SelectedValue}", "Debug Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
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
		_formHelper.Model.Groupid = _cbGroups.SelectedValueT<Guid>();
		_formHelper.Model.Categoryid = _cbCategory.SelectedValueT<Guid>();
		ResponseModel responseModel = _templateFolderService.UpdateFolder(FormCore.User, _formHelper.Model);
		if (responseModel.Status == Status.Success)
		{
			SuccessCallBack?.Invoke();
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

	private void _cbShowProject_CheckedChanged(object sender, EventArgs e)
	{
	}

	private void btnSelectFolder_Click(object sender, EventArgs e)
	{
		IDocViewer docViewer = MauBieuIoc.Kernel.Get<IDocViewer>(new IParameter[0]);
		string projectName = "Mẫu biểu chung";
		docViewer.IsSelectFoldelMode = true;
		if (docViewer.ShowDialog(projectName) == DialogResult.OK)
		{
			Guid? selectedFolderId = docViewer.SelectedFolderId;
			_formHelper.Model.SelectedFolderId = selectedFolderId;
			lbSelectedFolderName.Text = docViewer.SelectedFolderName;
		}
	}

	private void _cbIsShowCategoryType_CheckedChanged(object sender, EventArgs e)
	{
		Button_5491 apcButton = btnSelectFolder;
		bool visible = (lbSelectedFolderName.Visible = _cbIsShowCategoryType.Checked);
		apcButton.Visible = visible;
		Btn_Switch cb_ShowBranchAttributes = _cb_ShowBranchAttributes;
		Btn_Switch cb_ShowPersonalAttributes = _cb_ShowPersonalAttributes;
		bool flag2 = (_cb_ShowFolderAttributes.Enabled = !_cbIsShowCategoryType.Checked);
		visible = (cb_ShowPersonalAttributes.Enabled = flag2);
		cb_ShowBranchAttributes.Enabled = visible;
		if (_cbIsShowCategoryType.Checked)
		{
			Btn_Switch cb_ShowBranchAttributes2 = _cb_ShowBranchAttributes;
			Btn_Switch cb_ShowPersonalAttributes2 = _cb_ShowPersonalAttributes;
			flag2 = (_cb_ShowFolderAttributes.Checked = false);
			visible = (cb_ShowPersonalAttributes2.Checked = flag2);
			cb_ShowBranchAttributes2.Checked = visible;
		}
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
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(GD.Template.gd_Template_LoaiHoSo_edit));
		this._cbShowProject = new Controls.Controls.Btn_Switch();
		this._cbHide = new Controls.Controls.Btn_Switch();
		this._txtTitle = new Controls.Controls.TextBox_5491();
		//this._btClose = new CBase.Controls.Button_5491();
		this._btSave = new Controls.Controls.Button_5491();
		this._txtPosition = new Controls.Controls.TextBox_5491();
		this._cb_ShowFolderAttributes = new Controls.Controls.Btn_Switch();
		this._cb_ShowPersonalAttributes = new Controls.Controls.Btn_Switch();
		this._cb_ShowBranchAttributes = new Controls.Controls.Btn_Switch();
		this.btnClose = new Controls.Controls.Button_5491();
		this._cbGroups = new Controls.Controls.DropDownList_5491();
		this._cbCategory = new Controls.Controls.DropDownList_5491();
		this._cbIsShowCategoryType = new Controls.Controls.Btn_Switch();
		this.btnSelectFolder = new Controls.Controls.Button_5491();
		this.lbSelectedFolderName = new System.Windows.Forms.Label();
		this.cbAddBreackLine = new Controls.Controls.Btn_Switch();
        this.ImgMenu = new Sunny.UI.UIImageButton();
        this._label1 = new Controls.Controls.LabelMB();
        base.SuspendLayout();
        this._cbShowProject.Anchor = AnchorStyles.Top | AnchorStyles.Left;
        this._cbShowProject.Checked = false;
		this._cbShowProject.Label = "Hiển thị nút Mẫu biểu chung?";
		this._cbShowProject.Location = new System.Drawing.Point(13, 362);
		this._cbShowProject.Name = "_cbShowProject";
		this._cbShowProject.Size = new System.Drawing.Size(231, 28);
		this._cbShowProject.TabIndex = 4;
		this._cbShowProject.Visible = false;
		this._cbShowProject.CheckedChanged += new System.EventHandler(_cbShowProject_CheckedChanged);
		this._cbHide.Anchor = AnchorStyles.Top | AnchorStyles.Left;
		this._cbHide.Checked = false;
		this._cbHide.Label = "Hiển thị";
		this._cbHide.Location = new System.Drawing.Point(11, 264);
		this._cbHide.Name = "_cbHide";
		this._cbHide.Size = new System.Drawing.Size(106, 28);
		this._cbHide.TabIndex = 2;
		this._txtTitle.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this._txtTitle.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.None;
		this._txtTitle.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.None;
		this._txtTitle.HideLabel = false;
		this._txtTitle.Label = "Tên hồ sơ";
		this._txtTitle.Location = new System.Drawing.Point(12, 143);
		this._txtTitle.Margin = new System.Windows.Forms.Padding(4);
		this._txtTitle.Name = "_txtTitle";
		this._txtTitle.ReadOnly = false;
		this._txtTitle.Size = new System.Drawing.Size(585, 50);
		this._txtTitle.TabIndex = 0;
		this._txtTitle.UseSystemPasswordChar = false;

		this._btSave.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
		this._btSave.ButtonType = global::Controls.Controls.ButtonType.Done;
		this._btSave.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._btSave.Location = new System.Drawing.Point(432, 405);
		this._btSave.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
		this._btSave.Name = "_btSave";
		this._btSave.Padding = new System.Windows.Forms.Padding(0, 0, 5, 0);
		this._btSave.Size = new System.Drawing.Size(74, 32);
		this._btSave.TabIndex = 5;
		this._btSave.Text = "Lưu";
		this._btSave.Click += new System.EventHandler(_btSave_Click);
		this._txtPosition.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this._txtPosition.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.None;
		this._txtPosition.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.None;
		this._txtPosition.HideLabel = false;
		this._txtPosition.Label = "Vị trí hiển thị";
		this._txtPosition.Location = new System.Drawing.Point(11, 202);
		this._txtPosition.Name = "_txtPosition";
		this._txtPosition.ReadOnly = false;
		this._txtPosition.Size = new System.Drawing.Size(262, 50);
		this._txtPosition.TabIndex = 1;
		this._txtPosition.UseSystemPasswordChar = false;
		// Cột công tắc bên phải: x = 350, rộng 240 để nhãn dài nhất ("Ẩn thông tin người dùng?") không bị mép form cắt
		this._cb_ShowFolderAttributes.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		this._cb_ShowFolderAttributes.Checked = false;
		this._cb_ShowFolderAttributes.Label = "Ẩn thông tin hồ sơ?";
		this._cb_ShowFolderAttributes.Location = new System.Drawing.Point(350, 338);
		this._cb_ShowFolderAttributes.Name = "_cb_ShowFolderAttributes";
		this._cb_ShowFolderAttributes.Size = new System.Drawing.Size(240, 28);
		this._cb_ShowFolderAttributes.TabIndex = 7;
		this._cb_ShowPersonalAttributes.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		this._cb_ShowPersonalAttributes.Checked = false;
		this._cb_ShowPersonalAttributes.Label = "Ẩn thông tin người dùng?";
		this._cb_ShowPersonalAttributes.Location = new System.Drawing.Point(350, 306);
		this._cb_ShowPersonalAttributes.Name = "_cb_ShowPersonalAttributes";
		this._cb_ShowPersonalAttributes.Size = new System.Drawing.Size(240, 28);
		this._cb_ShowPersonalAttributes.TabIndex = 8;
		this._cb_ShowBranchAttributes.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		this._cb_ShowBranchAttributes.Checked = false;
		this._cb_ShowBranchAttributes.Label = "Ẩn thông tin chung?";
		this._cb_ShowBranchAttributes.Location = new System.Drawing.Point(350, 274);
		this._cb_ShowBranchAttributes.Margin = new System.Windows.Forms.Padding(4);
		this._cb_ShowBranchAttributes.Name = "_cb_ShowBranchAttributes";
		this._cb_ShowBranchAttributes.Size = new System.Drawing.Size(240, 28);
		this._cb_ShowBranchAttributes.TabIndex = 9;
		this.btnClose.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
		this.btnClose.ButtonType = global::Controls.Controls.ButtonType.Close;
		this.btnClose.DialogResult = System.Windows.Forms.DialogResult.Cancel;
		this.btnClose.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.btnClose.Location = new System.Drawing.Point(514, 405);
		this.btnClose.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
		this.btnClose.Name = "btnClose";
		this.btnClose.Padding = new System.Windows.Forms.Padding(0, 0, 5, 0);
		this.btnClose.Size = new System.Drawing.Size(84, 32);
		this.btnClose.TabIndex = 6;
		this.btnClose.Text = "Đóng";
		this.btnClose.Click += new System.EventHandler(_btClose_Click);
		this._cbGroups.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		//this._cbGroups.ComboBoxStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this._cbGroups.IsTrigger = false;
		this._cbGroups.Label = "Tên Menu";
		this._cbGroups.Location = new System.Drawing.Point(12, 35);
		this._cbGroups.Name = "_cbGroups";
		this._cbGroups.SelectedIndex = -1;
		this._cbGroups.SelectedValue = null;
		this._cbGroups.Size = new System.Drawing.Size(586, 50);
		this._cbGroups.TabIndex = 14;
		this._cbGroups.SelectedIndexChanged += new System.EventHandler(_cbGroups_SelectedIndexChanged);
		this._cbCategory.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		//this._cbCategory.ComboBoxStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this._cbCategory.IsTrigger = false;
		this._cbCategory.Label = "Nhóm hồ sơ";
		this._cbCategory.Location = new System.Drawing.Point(12, 88);
		this._cbCategory.Name = "_cbCategory";
		//this._cbCategory.SelectedIndex = -1;
		this._cbCategory.SelectedValue = null;
		this._cbCategory.Size = new System.Drawing.Size(586, 50);
		this._cbCategory.TabIndex = 13;
		this._cbIsShowCategoryType.Anchor = AnchorStyles.Top | AnchorStyles.Left;
        this._cbIsShowCategoryType.Checked = false;
		this._cbIsShowCategoryType.Label = "Hiển thị form ở dạng thư mục";
		this._cbIsShowCategoryType.Location = new System.Drawing.Point(11, 296);
		this._cbIsShowCategoryType.Margin = new System.Windows.Forms.Padding(4);
		this._cbIsShowCategoryType.Name = "_cbIsShowCategoryType";
		this._cbIsShowCategoryType.Size = new System.Drawing.Size(239, 28);
		this._cbIsShowCategoryType.TabIndex = 16;
		this._cbIsShowCategoryType.CheckedChanged += new System.EventHandler(_cbIsShowCategoryType_CheckedChanged);
		this.btnSelectFolder.Anchor = AnchorStyles.Top | AnchorStyles.Right;
		this.btnSelectFolder.ButtonType = global::Controls.Controls.ButtonType.OpenFolder;
		this.btnSelectFolder.Font = new System.Drawing.Font("Microsoft Sans Serif", 11f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.btnSelectFolder.Location = new System.Drawing.Point(12, 327);
		this.btnSelectFolder.Name = "btnSelectFolder";
		this.btnSelectFolder.Size = new System.Drawing.Size(135, 28);
		this.btnSelectFolder.TabIndex = 15;
		this.btnSelectFolder.Text = "Chọn thư mục";
		this.btnSelectFolder.Visible = false;
		this.btnSelectFolder.Click += new System.EventHandler(btnSelectFolder_Click);
		this.lbSelectedFolderName.Anchor = AnchorStyles.Top | AnchorStyles.Right;
		this.lbSelectedFolderName.Location = new System.Drawing.Point(158, 327);
		this.lbSelectedFolderName.Name = "lbSelectedFolderName";
		this.lbSelectedFolderName.Size = new System.Drawing.Size(208, 28);
		this.lbSelectedFolderName.TabIndex = 17;
		this.lbSelectedFolderName.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
		this.lbSelectedFolderName.Visible = false;
		this.cbAddBreackLine.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        this.cbAddBreackLine.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		this.cbAddBreackLine.Checked = false;
		this.cbAddBreackLine.Label = "Thêm BreackLine trước hồ sơ này";
		this.cbAddBreackLine.Location = new System.Drawing.Point(281, 223);
		this.cbAddBreackLine.Name = "cbAddBreackLine";
		this.cbAddBreackLine.Size = new System.Drawing.Size(316, 28);
		this.cbAddBreackLine.TabIndex = 18;
        //label1
        this._label1.Anchor = (System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left);
        this._label1.Text = "Thay đổi Icon Menu:";
        this._label1.Location = new System.Drawing.Point(10, 370);
        this._label1.Name = "_label1";
        this._label1.Size = new System.Drawing.Size(180, 30);
        //
        //img menu
        this.ImgMenu.Anchor = (System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left);
        this.ImgMenu.Location = new System.Drawing.Point(170, 360);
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
		base.CancelButton = this.btnClose;
		base.ClientSize = new System.Drawing.Size(610, 450);
		base.Controls.Add(this.cbAddBreackLine);
		base.Controls.Add(this.lbSelectedFolderName);
		base.Controls.Add(this._cbIsShowCategoryType);
		base.Controls.Add(this.btnSelectFolder);
		base.Controls.Add(this._cbGroups);
		base.Controls.Add(this._cbCategory);
		base.Controls.Add(this._cb_ShowFolderAttributes);
		base.Controls.Add(this._cb_ShowPersonalAttributes);
		base.Controls.Add(this._cb_ShowBranchAttributes);
		base.Controls.Add(this._txtPosition);
		base.Controls.Add(this._cbShowProject);
		base.Controls.Add(this._cbHide);
		base.Controls.Add(this._txtTitle);
		base.Controls.Add(this.btnClose);
		base.Controls.Add(this._btSave);
        base.Controls.Add(this.ImgMenu);
        base.Controls.Add(this._label1);
        base.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
		base.MaximizeBox = false;
		base.MinimizeBox = false;
		base.Name = "f_template_folder_edit";
		this.Text = "Sửa hồ sơ";
		base.Load += new System.EventHandler(f_template_category_edit_Load);
		base.ResumeLayout(false);
	}
}
