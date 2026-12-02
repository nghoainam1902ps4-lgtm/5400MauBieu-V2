using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using Controls.Controls;
using Controls.Forms;
using Ninject;
using Ninject.Parameters;
using Models.Helpers;
using Models.Interfaces.Core;
using Models.Interfaces.Template;
using Models.Models.Template;
using Models.ResourceFiles.Messages;
using Sunny.UI;

namespace GD.Template;

public class gd_Template_CapNhat_NhomHoSo : BaseForm
{
	private ITemplateCategoryService _templateCategoryService;

	private ITemplateExportBusiness _templateExportBusiness;

	private IImportBusiness _importBusiness;

	private bool proccessing;

	private IContainer components;

	private Button_5491 _bt_Import;

	private Button_5491 _btClose;

	private TextBox_MB _txt_FilePath;

	private Button_5491 _bt_Select;

	private TextBox_MB _txtUpdateContent;

	private Label _lb_Path;

	private Panel _panel;

	private ComboBox_5491 _cbGroups;

	private LabelMB _label1;

	private OpenFileDialog openFileMain;

	public gd_Template_CapNhat_NhomHoSo(ITemplateCategoryService templateCategoryService, ITemplateExportBusiness templateExportBusiness, IImportBusiness importBusiness)
	{
		InitializeComponent();
		_templateCategoryService = templateCategoryService;
		_templateExportBusiness = templateExportBusiness;
		_importBusiness = importBusiness;
	}

	private void f_template_export_import_Load(object sender, EventArgs e)
	{
		_templateExportBusiness.Init(this, FormCore.User);
		_cbGroups.SetItems(_templateCategoryService.GetGroups(FormCore.User), "Title");
        //if (_cbGroups.Item.Count > 0)
        if (_cbGroups.Count > 0)
		{
			_cbGroups.SelectedIndex = 0;
		}
	}

	private void _bt_Import_Click(object sender, EventArgs e)
	{
		TemplateGroupListItemModel selected = _cbGroups.GetSelected<TemplateGroupListItemModel>();
		ILoading loading = MauBieuIoc.Kernel.Get<ILoading>(new IParameter[0]).Init(this);
		_importBusiness.ShowMessages = delegate(string txt)
		{
			//ShowMessage(txt);
            //this.ShowWarningDialog(, txt, UIStyle.Orange, true, 3000);
            this.ShowSuccessDialog(Res_Warning.ConfirmTitle, txt, UIStyle.Green, true, 3000);
        };
		_importBusiness.ShowErrors = delegate(string txt)
		{
			//ShowError();
            this.ShowErrorDialog(Res_Warning.ErrorTitle, txt, UIStyle.Red, true, 3000);
        };
		proccessing = true;
		_importBusiness.ImportCategories(FormCore.User, loading, _templateCategoryService, selected, delegate
		{
			proccessing = false;
			FormCore.MainForm.ReloadMenu();
		}, _txt_FilePath.Text);
	}

	private void _btClose_Click(object sender, EventArgs e)
	{
        //if (!proccessing || ShowConfirm() != DialogResult.No)
        if (!proccessing || this.ShowAskDialog(Res_Warning.ConfirmTitle, "Đang cập nhật mẫu biểu, bạn chắc chắn muốn đóng?", UIStyle.Orange, false))
        {
			Close();
		}
	}

	private void _bt_Select_Click(object sender, EventArgs e)
	{
		openFileMain.ShowDialog();
	}

	private void openFileMain_FileOk(object sender, CancelEventArgs e)
	{
		_txt_FilePath.Text = openFileMain.FileName;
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
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(GD.Template.gd_Template_CapNhat_NhomHoSo));
		this._bt_Import = new Controls.Controls.Button_5491();
		this._btClose = new Controls.Controls.Button_5491();
        //this._txt_FilePath = new System.Windows.Forms.TextBox();
        this._txt_FilePath = new Controls.Controls.TextBox_MB();
        //this._bt_Select = new System.Windows.Forms.Button();
        this._bt_Select = new Controls.Controls.Button_5491();
        this._txtUpdateContent = new Controls.Controls.TextBox_MB();
		this._lb_Path = new System.Windows.Forms.Label();
		this._panel = new System.Windows.Forms.Panel();
		this._label1 = new Controls.Controls.LabelMB();
		this._cbGroups = new Controls.Controls.ComboBox_5491();
		this.openFileMain = new System.Windows.Forms.OpenFileDialog();
		this._panel.SuspendLayout();
		base.SuspendLayout();
		this._bt_Import.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
		this._bt_Import.ButtonType = global::Controls.Controls.ButtonType.Upload;
		this._bt_Import.Font = new System.Drawing.Font("Microsoft Sans Serif", 11f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._bt_Import.Location = new System.Drawing.Point(12, 245);
		this._bt_Import.Name = "_bt_Import";
		this._bt_Import.Padding = new System.Windows.Forms.Padding(0, 0, 5, 0);
		this._bt_Import.Size = new System.Drawing.Size(110, 32);
		this._bt_Import.TabIndex = 12;
		this._bt_Import.Text = "&Thực hiện";
		this._bt_Import.Click += new System.EventHandler(_bt_Import_Click);
		this._btClose.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
		this._btClose.ButtonType = global::Controls.Controls.ButtonType.Close;
		this._btClose.DialogResult = System.Windows.Forms.DialogResult.Cancel;
		this._btClose.Font = new System.Drawing.Font("Microsoft Sans Serif", 11f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._btClose.Location = new System.Drawing.Point(493, 245);
		this._btClose.Name = "_btClose";
		this._btClose.Padding = new System.Windows.Forms.Padding(0, 0, 5, 0);
		this._btClose.Size = new System.Drawing.Size(84, 32);
		this._btClose.TabIndex = 13;
		this._btClose.Text = "Đón&g";
		this._btClose.Click += new System.EventHandler(_btClose_Click);
		this._txt_FilePath.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this._txt_FilePath.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._txt_FilePath.Location = new System.Drawing.Point(9, 22);
		this._txt_FilePath.Name = "_txt_FilePath";
		this._txt_FilePath.Size = new System.Drawing.Size(449, 24);
		this._txt_FilePath.TabIndex = 6;
		this._bt_Select.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		this._bt_Select.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._bt_Select.ButtonType = global::Controls.Controls.ButtonType.Attach_File;
        this._bt_Select.Location = new System.Drawing.Point(464, 21);
		this._bt_Select.Name = "_bt_Select";
		this._bt_Select.Padding = new System.Windows.Forms.Padding(5, 0, 5, 0);
		this._bt_Select.Size = new System.Drawing.Size(110, 26);
		this._bt_Select.TabIndex = 7;
		this._bt_Select.Text = "&Chọn file";
		this._bt_Select.Click += new System.EventHandler(_bt_Select_Click);
		this._txtUpdateContent.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this._txtUpdateContent.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._txtUpdateContent.Label = null;
		this._txtUpdateContent.Location = new System.Drawing.Point(9, 115);
		this._txtUpdateContent.Multiline = true;
		this._txtUpdateContent.Name = "_txtUpdateContent";
		this._txtUpdateContent.ReadOnly = true;
		//this._txtUpdateContent.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
		this._txtUpdateContent.Size = new System.Drawing.Size(565, 76);
		this._txtUpdateContent.TabIndex = 5;
		this._txtUpdateContent.Text = "Hướng dẫn: Chức năng này giúp cập nhật mẫu biểu vào ứng dụng và không ảnh hưởng đến mẫu biểu đã có sẵn";
		this._lb_Path.AutoSize = true;
		this._lb_Path.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._lb_Path.Location = new System.Drawing.Point(6, 1);
		this._lb_Path.Name = "_lb_Path";
		this._lb_Path.Size = new System.Drawing.Size(408, 18);
		this._lb_Path.TabIndex = 8;
		this._lb_Path.Text = "Bấm \"Chọn file\" để chọn đến file nén để cập nhật mẫu biểu";
		this._panel.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this._panel.Controls.Add(this._label1);
		this._panel.Controls.Add(this._cbGroups);
		this._panel.Controls.Add(this._lb_Path);
		this._panel.Controls.Add(this._txt_FilePath);
		this._panel.Controls.Add(this._bt_Select);
		this._panel.Controls.Add(this._txtUpdateContent);
		this._panel.Location = new System.Drawing.Point(3, 35);
		this._panel.Name = "_panel";
		this._panel.Size = new System.Drawing.Size(582, 203);
		this._panel.TabIndex = 16;
		this._label1.AutoSize = true;
		this._label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._label1.Location = new System.Drawing.Point(9, 62);
		this._label1.Name = "_label1";
		this._label1.Size = new System.Drawing.Size(237, 18);
		this._label1.TabIndex = 10;
		this._label1.Text = "Chọn Menu sẽ chứa nhóm hồ sơ";
		this._cbGroups.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		//this._cbGroups.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this._cbGroups.Font = new System.Drawing.Font("Microsoft Sans Serif", 11f);
		//this._cbGroups.FormattingEnabled = true;
		this._cbGroups.IsUserChange = false;
		this._cbGroups.Location = new System.Drawing.Point(9, 83);
		this._cbGroups.Name = "_cbGroups";
		this._cbGroups.Optional = "-- Menu --";
		this._cbGroups.Size = new System.Drawing.Size(564, 26);
		this._cbGroups.TabIndex = 9;
		this.openFileMain.Filter = "NhomHS file (*.NhomHS)|*.NhomHS";
		this.openFileMain.FileOk += new System.ComponentModel.CancelEventHandler(openFileMain_FileOk);
		base.AutoScaleDimensions = new System.Drawing.SizeF(6f, 13f);
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		base.ClientSize = new System.Drawing.Size(588, 284);
		base.Controls.Add(this._bt_Import);
		base.Controls.Add(this._btClose);
		base.Controls.Add(this._panel);
		base.Name = "f_template_export_import";
		this.Text = "Cập nhật nhóm hồ sơ";
		base.Load += new System.EventHandler(f_template_export_import_Load);
		this._panel.ResumeLayout(false);
		this._panel.PerformLayout();
		base.ResumeLayout(false);
	}
}
