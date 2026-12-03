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

public class gd_Template_LoaiHoSo_add : BaseForm
{
	private Guid _categoryId;

	private FormHelper<FolderCreateModel> _formHelper;

	private ITemplateFolderService _templateFolderService;

	private IContainer components;

	private Button_5491 _btSave;

	private Button_5491 _btClose;

	private TextBox_5491 _txtTitle;

	private Btn_Switch _cbIsShow;

	private Btn_Switch _cbShowProject;

	private TextBox_5491 _txtPosition;

	private Btn_Switch _cb_ShowBranchAttributes;

	private Btn_Switch _cb_ShowPersonalAttributes;

	private Btn_Switch _cb_ShowFolderAttributes;

	private Button_5491 btnSelectFolder;

	private Btn_Switch _cbIsShowCategoryType;

	private Label lbSelectedFolderName;

	private Btn_Switch cbAddBreackLine;

	public EventHandler SuccessCallBack { get; set; }

    private LabelMB _label1;
    private UIImageButton ImgMenu;

    public gd_Template_LoaiHoSo_add(ITemplateFolderService templateFolderService)
	{
		InitializeComponent();
		_templateFolderService = templateFolderService;
		_formHelper = new FormHelper<FolderCreateModel>();
	}

	public void Init(Guid categoryId, int nextPosition)
	{
		_cbIsShow.Checked = true;
		_txtPosition.Text = nextPosition.ToString();
		_categoryId = categoryId;
		_formHelper.Model.CategoryId = categoryId;
		_formHelper.Map(_txtTitle, (FolderCreateModel m) => m.Title).Map(_cbIsShow, (FolderCreateModel m) => m.IsShow).Map(_cb_ShowFolderAttributes, (FolderCreateModel m) => m.IsHideFolderAttributes)
			.Map(_cbIsShowCategoryType, (FolderCreateModel m) => m.IsShowCategoryType)
			.Map(_cb_ShowPersonalAttributes, (FolderCreateModel m) => m.IsHidePersonalAttributes)
			.Map(_cb_ShowBranchAttributes, (FolderCreateModel m) => m.IsHideBranchAttributes)
			.Map(_txtPosition, (FolderCreateModel m) => m.Position)
			.Map(cbAddBreackLine, (FolderCreateModel m) => m.IsShowBreakLine)
            .Map(new ImageButtonWrapper_5491(ImgMenu), (FolderCreateModel m) => m.ImgMenu);
        ImgMenu.Text = "blank";
    }

	private void f_template_folder_add_Load(object sender, EventArgs e)
	{
	}

	private void _btSave_Click(object sender, EventArgs e)
	{
		ResponseModel responseModel = _templateFolderService.CreateFolder(FormCore.User, _formHelper.Model);
		if (responseModel.Status == Status.Success)
		{
			SuccessCallBack?.Invoke(this, null);
			this.ShowSuccessTip(Res_Messages.UpdateSuccess);
			Close();
			FormCore.MainForm.ReloadMenu();
		}
		else
		{
			this.ShowWarningTip(responseModel.Message);
        }
	}

	private void _btClose_Click(object sender, EventArgs e)
	{
		Close();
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

	private void _cbShowProject_CheckedChanged(object sender, EventArgs e)
	{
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
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(GD.Template.gd_Template_LoaiHoSo_add));
		this._btSave = new Controls.Controls.Button_5491();
		this._btClose = new Controls.Controls.Button_5491();
		this._txtTitle = new Controls.Controls.TextBox_5491();
		this._cbIsShow = new Controls.Controls.Btn_Switch();
		this._cbShowProject = new Controls.Controls.Btn_Switch();
		this._txtPosition = new Controls.Controls.TextBox_5491();
		this._cb_ShowBranchAttributes = new Controls.Controls.Btn_Switch();
		this._cb_ShowPersonalAttributes = new Controls.Controls.Btn_Switch();
		this._cb_ShowFolderAttributes = new Controls.Controls.Btn_Switch();
		this.btnSelectFolder = new Controls.Controls.Button_5491();
		this._cbIsShowCategoryType = new Controls.Controls.Btn_Switch();
		this.lbSelectedFolderName = new System.Windows.Forms.Label();
		this.cbAddBreackLine = new Controls.Controls.Btn_Switch();
        this.ImgMenu = new Sunny.UI.UIImageButton();
        this._label1 = new Controls.Controls.LabelMB();
        base.SuspendLayout();
		this._btSave.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
		this._btSave.ButtonType = global::Controls.Controls.ButtonType.Done;
		this._btSave.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._btSave.Location = new System.Drawing.Point(423, 270);
		this._btSave.Name = "_btSave";
		this._btSave.Padding = new System.Windows.Forms.Padding(0, 0, 5, 0);
		this._btSave.Size = new System.Drawing.Size(78, 32);
		this._btSave.TabIndex = 5;
		this._btSave.Text = "Lưu";
		this._btSave.Click += new System.EventHandler(_btSave_Click);
		this._btClose.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
		this._btClose.ButtonType = global::Controls.Controls.ButtonType.Close;
		this._btClose.DialogResult = System.Windows.Forms.DialogResult.Cancel;
		this._btClose.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._btClose.Location = new System.Drawing.Point(509, 270);
		this._btClose.Name = "_btClose";
		this._btClose.Padding = new System.Windows.Forms.Padding(0, 0, 5, 0);
		this._btClose.Size = new System.Drawing.Size(84, 32);
		this._btClose.TabIndex = 6;
		this._btClose.Text = "Đóng";
		this._btClose.Click += new System.EventHandler(_btClose_Click);
		this._txtTitle.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this._txtTitle.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.None;
		this._txtTitle.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.None;
		this._txtTitle.HideLabel = false;
		this._txtTitle.Label = "Tên hồ sơ";
		this._txtTitle.Location = new System.Drawing.Point(12, 35);
		this._txtTitle.Name = "_txtTitle";
		this._txtTitle.ReadOnly = false;
		this._txtTitle.Size = new System.Drawing.Size(582, 50);
		this._txtTitle.TabIndex = 0;
		this._txtTitle.UseSystemPasswordChar = false;
		this._cbIsShow.Anchor = AnchorStyles.Top | AnchorStyles.Left;
        this._cbIsShow.Checked = false;
		this._cbIsShow.Label = "Hiển thị?";
		this._cbIsShow.Location = new System.Drawing.Point(12, 142);
		this._cbIsShow.Name = "_cbIsShow";
		this._cbIsShow.Size = new System.Drawing.Size(116, 28);
		this._cbIsShow.TabIndex = 2;
        this._cbShowProject.Anchor = AnchorStyles.Top | AnchorStyles.Left;
        this._cbShowProject.Checked = false;
		this._cbShowProject.Label = "Hiển thị nút Mẫu biểu chung?";
		this._cbShowProject.Location = new System.Drawing.Point(13, 241);
		this._cbShowProject.Name = "_cbShowProject";
		this._cbShowProject.Size = new System.Drawing.Size(227, 28);
		this._cbShowProject.TabIndex = 4;
		this._cbShowProject.Visible = false;
		this._cbShowProject.CheckedChanged += new System.EventHandler(_cbShowProject_CheckedChanged);
		this._txtPosition.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left;
		this._txtPosition.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.None;
		this._txtPosition.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.None;
		this._txtPosition.HideLabel = false;
		this._txtPosition.Label = "Vị trí hiển thị";
		this._txtPosition.Location = new System.Drawing.Point(10, 89);
		this._txtPosition.Name = "_txtPosition";
		this._txtPosition.ReadOnly = false;
		this._txtPosition.Size = new System.Drawing.Size(260, 50);
		this._txtPosition.TabIndex = 1;
		this._txtPosition.UseSystemPasswordChar = false;
		// Cột công tắc bên phải: x = 350, rộng 240 để nhãn dài nhất ("Ẩn thông tin người dùng?") không bị mép form cắt
		this._cb_ShowBranchAttributes.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		this._cb_ShowBranchAttributes.Checked = false;
		this._cb_ShowBranchAttributes.Label = "Ẩn thông tin chi nhánh?";
		this._cb_ShowBranchAttributes.Location = new System.Drawing.Point(350, 142);
		this._cb_ShowBranchAttributes.Name = "_cb_ShowBranchAttributes";
		this._cb_ShowBranchAttributes.Size = new System.Drawing.Size(240, 28);
		this._cb_ShowBranchAttributes.TabIndex = 2;
		this._cb_ShowPersonalAttributes.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		this._cb_ShowPersonalAttributes.Checked = false;
		this._cb_ShowPersonalAttributes.Label = "Ẩn thông tin người dùng";
		this._cb_ShowPersonalAttributes.Location = new System.Drawing.Point(350, 174);
		this._cb_ShowPersonalAttributes.Name = "_cb_ShowPersonalAttributes";
		this._cb_ShowPersonalAttributes.Size = new System.Drawing.Size(240, 28);
		this._cb_ShowPersonalAttributes.TabIndex = 2;
		this._cb_ShowFolderAttributes.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		this._cb_ShowFolderAttributes.Checked = false;
		this._cb_ShowFolderAttributes.Label = "Ẩn thông tin hồ sơ";
		this._cb_ShowFolderAttributes.Location = new System.Drawing.Point(350, 206);
		this._cb_ShowFolderAttributes.Name = "_cb_ShowFolderAttributes";
		this._cb_ShowFolderAttributes.Size = new System.Drawing.Size(240, 28);
		this._cb_ShowFolderAttributes.TabIndex = 2;
		this.btnSelectFolder.Anchor = AnchorStyles.Top | AnchorStyles.Left;
		this.btnSelectFolder.ButtonType = global::Controls.Controls.ButtonType.OpenFolder;
		this.btnSelectFolder.Font = new System.Drawing.Font("Microsoft Sans Serif", 11f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.btnSelectFolder.Location = new System.Drawing.Point(12, 206);
		this.btnSelectFolder.Name = "btnSelectFolder";
		this.btnSelectFolder.Size = new System.Drawing.Size(130, 28);
		this.btnSelectFolder.TabIndex = 7;
		this.btnSelectFolder.Text = "Chọn thư mục";
		this.btnSelectFolder.Visible = false;
		this.btnSelectFolder.Click += new System.EventHandler(btnSelectFolder_Click);
		this._cbIsShowCategoryType.Anchor = AnchorStyles.Top | AnchorStyles.Left;
		this._cbIsShowCategoryType.Checked = false;
		this._cbIsShowCategoryType.Label = "Hiển thị ở dạng thư mục";
		this._cbIsShowCategoryType.Location = new System.Drawing.Point(10, 174);
		this._cbIsShowCategoryType.Name = "_cbIsShowCategoryType";
		this._cbIsShowCategoryType.Size = new System.Drawing.Size(239, 28);
		this._cbIsShowCategoryType.TabIndex = 8;
		this._cbIsShowCategoryType.CheckedChanged += new System.EventHandler(_cbIsShowCategoryType_CheckedChanged);
		this.lbSelectedFolderName.Anchor = AnchorStyles.Top | AnchorStyles.Left;
        this.lbSelectedFolderName.Location = new System.Drawing.Point(155, 206);
		this.lbSelectedFolderName.Name = "lbSelectedFolderName";
		this.lbSelectedFolderName.Size = new System.Drawing.Size(208, 28);
		this.lbSelectedFolderName.TabIndex = 9;
		this.lbSelectedFolderName.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
		this.lbSelectedFolderName.Visible = false;
		this.cbAddBreackLine.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		this.cbAddBreackLine.Checked = false;
		this.cbAddBreackLine.Label = "Tạo BreackLine trước hồ sơ này";
		this.cbAddBreackLine.Location = new System.Drawing.Point(278, 109);
		this.cbAddBreackLine.Name = "cbAddBreackLine";
		this.cbAddBreackLine.Size = new System.Drawing.Size(315, 28);
		this.cbAddBreackLine.TabIndex = 15;
        //label1
        this._label1.Anchor = (System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left);
        this._label1.Text = "Thay đổi Icon Menu:";
        this._label1.Location = new System.Drawing.Point(10, 248);
        this._label1.Name = "_label1";
        this._label1.Size = new System.Drawing.Size(180, 30);
        //
        //img menu
        this.ImgMenu.Anchor = (System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left);
        this.ImgMenu.Location = new System.Drawing.Point(170, 235);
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
		base.ClientSize = new System.Drawing.Size(606, 316);
		base.Controls.Add(this.cbAddBreackLine);
		base.Controls.Add(this.lbSelectedFolderName);
		base.Controls.Add(this._cbIsShowCategoryType);
		base.Controls.Add(this.btnSelectFolder);
		base.Controls.Add(this._txtPosition);
		base.Controls.Add(this._cbShowProject);
		base.Controls.Add(this._cb_ShowFolderAttributes);
		base.Controls.Add(this._cb_ShowPersonalAttributes);
		base.Controls.Add(this._cb_ShowBranchAttributes);
		base.Controls.Add(this._cbIsShow);
		base.Controls.Add(this._txtTitle);
		base.Controls.Add(this._btClose);
		base.Controls.Add(this._btSave);
		base.Controls.Add(this.ImgMenu);
		base.Controls.Add(this._label1);
        base.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
		base.MaximizeBox = false;
		base.MinimizeBox = false;
		base.Name = "f_template_folder_add";
		this.Text = "Thêm loại hồ sơ";
		base.Load += new System.EventHandler(f_template_folder_add_Load);
		base.ResumeLayout(false);
	}
}
