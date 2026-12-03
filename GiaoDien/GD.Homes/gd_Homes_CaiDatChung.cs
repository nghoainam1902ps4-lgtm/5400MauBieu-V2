using System;
using System.ComponentModel;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using Controls.Controls;
using Controls.Forms;
using Controls.Interfaces;
using GD.Properties;
using Models.Enums;
using Models.Helpers;
using Models.Interfaces.Main;
using Models.Models.Core;
using Models.Models.Main;
using Models.ResourceFiles.Main;
using Sunny.UI;
using Models.ResourceFiles.Messages;
namespace GD.Homes;

public class gd_Homes_CaiDatChung : BaseForm
{
	public delegate void UpdateSuccess();

	private string _docFolderPath;

	private bool _enable;

	private IUserSetting _userSetting;

	private IMainService _mainservice;

	private FormHelper<SettingModel> _formHelper;

	private IMainStartupBusiness _mainStartupBusiness;

	public UpdateSuccess UpdateSuccessHandler;

	private IContainer components;

	private Button_5491 _btSave;

	private Button_5491 _bt_Close;

	private TextBox_MB _txtDocumentPath;
    private TextBox_MB txtSetupFileName;


    private Button_5491HS _btSelectFolder;

    //private CheckBox_Old cbHideMenuSync;
    private Btn_Switch cbHideMenuSync;

    private Btn_Switch cbReadTextSpecial;

	private Btn_Switch cbReadTextSpecial1;

	private Btn_Switch cbExportFileNameOption;

    private Btn_Switch cbAutoBackupTemp;

    private Btn_Switch _cbxChangeFolder;



    

	private Button_5491HS btnFileNameSetting;

    

	public gd_Homes_CaiDatChung(IMainService mainservice, IUserSetting userSetting, IMainStartupBusiness mainStartupBusiness)
	{
		InitializeComponent();
		_mainservice = mainservice;
		_userSetting = userSetting;
		_formHelper = new FormHelper<SettingModel>();
		_mainStartupBusiness = mainStartupBusiness;
	}

	private void f_main_setting_Load(object sender, EventArgs e)
	{
		_mainStartupBusiness.GetAppSetting(FormCore.User, delegate(SettingModel res)
		{
			if (res != null)
			{
				cbHideMenuSync.Checked = res.HideMenuSync;
				_formHelper.Model = res;
				cbReadTextSpecial.Checked = res.ReadTextSpecial;
				cbReadTextSpecial1.Checked = res.ReadTextSpecial1;
				cbExportFileNameOption.Checked = res.IsSetupFileName;
				txtSetupFileName.Text = res.SetupFileName;
				cbExportFileNameOption.Checked = res.IsSetupFileName;
			}
		});
		_txtDocumentPath.Text = _userSetting.DocsPath;
		if (!string.IsNullOrEmpty(_userSetting.DocsPath))
		{
			_cbxChangeFolder.Checked = true;
			_txtDocumentPath.Enabled = true;
		}
		cbAutoBackupTemp.Checked = GD.Properties.Main.Default.AutoBackupTemp;
	}

	private void _btSave_Click(object sender, EventArgs e)
	{
		SettingModel model = _formHelper.Model;
		GD.Properties.Main.Default.AutoBackupTemp = cbAutoBackupTemp.Checked;
		GD.Properties.Main.Default.Save();
		if (_cbxChangeFolder.Checked)
		{
			string text = _txtDocumentPath.Text;
			if (string.IsNullOrEmpty(text))
			{
				//ShowMessage(MainRes.FolderNotNull);
                this.ShowWarningTip(MainRes.FolderNotNull);
				return;
			}
			new DirectoryInfo(text);
			if (!Directory.Exists(text))
			{
				//ShowMessage(MainRes.FolderNotExists);
                this.ShowWarningTip(MainRes.FolderNotExists);
                return;
			}
			_userSetting.ChangeDocsPath(text);
		}
		else
		{
			string path = "";
			_userSetting.ChangeDocsPath(path);
		}
		model.HideMenuSync = cbHideMenuSync.Checked;
		model.ReadTextSpecial = cbReadTextSpecial.Checked;
		model.ReadTextSpecial1 = cbReadTextSpecial1.Checked;
		model.IsSetupFileName = cbExportFileNameOption.Checked;
		model.SetupFileName = txtSetupFileName.Text;
		_mainStartupBusiness.UpdateAppSetting(FormCore.User, model, delegate(ResponseModel res)
		{
			if (res.Status != Status.Success)
			{
				//ShowMessage(res.Message);
                this.ShowWarningTip(res.Message);
			}
			else
			{
                //ShowMessage(MainRes.UpdateSettingSucess);
                this.ShowSuccessDialog(Res_Messages.Complete, MainRes.UpdateSettingSucess, UIStyle.Green, true, 3000);
                //this.ShowSuccessDialog2("Thành công",MainRes.UpdateSettingSucess,true,3000);
                // Hiển thị dialog thành công
                //this.ShowSuccessDialog2("Thành công", MainRes.UpdateSettingSucess, false, 3000);

                // Tìm kiếm các thành phần trong dialog để thay đổi font chữ

                UpdateSuccessHandler?.Invoke();
				Close();
			}
		});
	}

	private void _btSelectFolder_Click(object sender, EventArgs e)
	{
		if (string.IsNullOrEmpty(_docFolderPath))
		{
            //_docFolderPath = PathHelper.MapPath("Documents");
            _docFolderPath = PathHelper.MapPath("HoSoKH");
            if (!Directory.Exists(_docFolderPath))
			{
				Directory.CreateDirectory(_docFolderPath);
			}
		}
		DirectoryInfo directoryInfo = new DirectoryInfo(_docFolderPath);
		FolderBrowserDialog folderBrowserDialog = new FolderBrowserDialog
		{
			SelectedPath = directoryInfo.FullName,
			ShowNewFolderButton = true
		};
		if (folderBrowserDialog.ShowDialog() == DialogResult.OK)
		{
			_txtDocumentPath.Text = folderBrowserDialog.SelectedPath;
		}
	}

	private void _cbxChangeFolder_CheckedChanged(object sender, EventArgs e)
	{
		_enable = !_enable;
		_txtDocumentPath.Enabled = _enable;
		_txtDocumentPath.ReadOnly = !_enable;
		_btSelectFolder.Enabled = _enable;
	}

	private void _bt_Close_Click(object sender, EventArgs e)
	{
		Close();
	}

	private void btnFileNameSetting_Click(object sender, EventArgs e)
	{
		GD_Homes_TenFileHS_Setting f_Main_PopupSetting = new GD_Homes_TenFileHS_Setting();
		f_Main_PopupSetting.TextOption = txtSetupFileName.Text;
		f_Main_PopupSetting.OKFunc = delegate(string fileOption)
		{
			txtSetupFileName.Text = fileOption;
		};
		f_Main_PopupSetting.ShowDialog();
	}

	private void cbExportFileNameOption_CheckedChanged(object sender, EventArgs e)
	{
		btnFileNameSetting.Enabled = cbExportFileNameOption.Checked;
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
            this._btSave = new Controls.Controls.Button_5491();
            this._bt_Close = new Controls.Controls.Button_5491();
            this._btSelectFolder = new Controls.Controls.Button_5491HS();
            this._cbxChangeFolder = new Controls.Controls.Btn_Switch();
            this._txtDocumentPath = new Controls.Controls.TextBox_MB();
            this.cbHideMenuSync = new Controls.Controls.Btn_Switch();
            this.cbReadTextSpecial = new Controls.Controls.Btn_Switch();
            this.cbReadTextSpecial1 = new Controls.Controls.Btn_Switch();
            this.cbExportFileNameOption = new Controls.Controls.Btn_Switch();
            this.txtSetupFileName = new Controls.Controls.TextBox_MB();
            this.btnFileNameSetting = new Controls.Controls.Button_5491HS();
            this.cbAutoBackupTemp = new Controls.Controls.Btn_Switch();
            this.SuspendLayout();
            // 
            // _btSave
            // 
            this._btSave.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this._btSave.ButtonType = global::Controls.Controls.ButtonType.None;
            this._btSave.Cursor = System.Windows.Forms.Cursors.Hand;
            this._btSave.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this._btSave.Location = new System.Drawing.Point(340, 293);
            this._btSave.MinimumSize = new System.Drawing.Size(1, 1);
            this._btSave.Name = "_btSave";
            this._btSave.Padding = new System.Windows.Forms.Padding(0, 0, 5, 0);
            this._btSave.Radius = 10;
            this._btSave.Size = new System.Drawing.Size(98, 32);
            this._btSave.Style = Sunny.UI.UIStyle.Custom;
            this._btSave.TabIndex = 1;
            this._btSave.Text = "&Lưu";
            this._btSave.TipsFont = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this._btSave.Click += new System.EventHandler(this._btSave_Click);
            // 
            // _bt_Close
            // 
            this._bt_Close.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this._bt_Close.ButtonType = global::Controls.Controls.ButtonType.None;
            this._bt_Close.Cursor = System.Windows.Forms.Cursors.Hand;
            this._bt_Close.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this._bt_Close.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(80)))), ((int)(((byte)(80)))));
            this._bt_Close.FillColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(80)))), ((int)(((byte)(80)))));
            this._bt_Close.FillHoverColor = System.Drawing.Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(115)))), ((int)(((byte)(115)))));
            this._bt_Close.FillPressColor = System.Drawing.Color.FromArgb(((int)(((byte)(184)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this._bt_Close.FillSelectedColor = System.Drawing.Color.FromArgb(((int)(((byte)(184)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this._bt_Close.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this._bt_Close.LightColor = System.Drawing.Color.FromArgb(((int)(((byte)(253)))), ((int)(((byte)(243)))), ((int)(((byte)(243)))));
            this._bt_Close.Location = new System.Drawing.Point(455, 293);
            this._bt_Close.MinimumSize = new System.Drawing.Size(1, 1);
            this._bt_Close.Name = "_bt_Close";
            this._bt_Close.Padding = new System.Windows.Forms.Padding(0, 0, 5, 0);
            this._bt_Close.Radius = 10;
            this._bt_Close.RectColor = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(80)))), ((int)(((byte)(80)))));
            this._bt_Close.RectHoverColor = System.Drawing.Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(115)))), ((int)(((byte)(115)))));
            this._bt_Close.RectPressColor = System.Drawing.Color.FromArgb(((int)(((byte)(184)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this._bt_Close.RectSelectedColor = System.Drawing.Color.FromArgb(((int)(((byte)(184)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this._bt_Close.Size = new System.Drawing.Size(98, 32);
            this._bt_Close.Style = Sunny.UI.UIStyle.Custom;
            this._bt_Close.Symbol = 361453;
            this._bt_Close.TabIndex = 1;
            this._bt_Close.Text = "Đón&g";
            this._bt_Close.TipsFont = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this._bt_Close.Click += new System.EventHandler(this._bt_Close_Click);
            // 
            // _btSelectFolder
            // 
            this._btSelectFolder.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            //this._btSelectFolder.ButtonType = CBase.Controls.ButtonType.None;
            this._btSelectFolder.Enabled = false;
            this._btSelectFolder.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this._btSelectFolder.Location = new System.Drawing.Point(520, 169);
            this._btSelectFolder.Name = "_btSelectFolder";
            this._btSelectFolder.Size = new System.Drawing.Size(34, 28);
            this._btSelectFolder.TabIndex = 13;
            this._btSelectFolder.Text = "...";
            //this._btSelectFolder.UseVisualStyleBackColor = true;
            this._btSelectFolder.Click += new System.EventHandler(this._btSelectFolder_Click);
            // 
            // _cbxChangeFolder
            // 
            this._cbxChangeFolder.Checked = false;
            this._cbxChangeFolder.Cursor = System.Windows.Forms.Cursors.Hand;
            this._cbxChangeFolder.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this._cbxChangeFolder.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(48)))), ((int)(((byte)(48)))));
            this._cbxChangeFolder.Label = "Thay đổi đường dẫn lưu trữ file tài liệu (Thư mục Hồ Sơ KH (HoSoKH))";
            this._cbxChangeFolder.Location = new System.Drawing.Point(12, 140);
            this._cbxChangeFolder.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this._cbxChangeFolder.MinimumSize = new System.Drawing.Size(1, 1);
            this._cbxChangeFolder.Name = "_cbxChangeFolder";
            this._cbxChangeFolder.Size = new System.Drawing.Size(541, 24);
            this._cbxChangeFolder.TabIndex = 12;
            this._cbxChangeFolder.CheckedChanged += new System.EventHandler(this._cbxChangeFolder_CheckedChanged);
            // 
            // _txtDocumentPath
            // 
            this._txtDocumentPath.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this._txtDocumentPath.Cursor = System.Windows.Forms.Cursors.IBeam;
            this._txtDocumentPath.Enabled = false;
            this._txtDocumentPath.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this._txtDocumentPath.Label = null;
            this._txtDocumentPath.Location = new System.Drawing.Point(12, 170);
            this._txtDocumentPath.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this._txtDocumentPath.MinimumSize = new System.Drawing.Size(1, 16);
            this._txtDocumentPath.Name = "_txtDocumentPath";
            this._txtDocumentPath.Padding = new System.Windows.Forms.Padding(5);
            this._txtDocumentPath.ReadOnly = true;
            this._txtDocumentPath.ShowText = false;
            this._txtDocumentPath.Size = new System.Drawing.Size(502, 26);
            this._txtDocumentPath.TabIndex = 6;
            this._txtDocumentPath.TextAlignment = System.Drawing.ContentAlignment.MiddleLeft;
            this._txtDocumentPath.Watermark = "";
            // 
            // cbHideMenuSync
            // 
            this.cbHideMenuSync.Checked = false;
            this.cbHideMenuSync.Cursor = System.Windows.Forms.Cursors.Hand;
            this.cbHideMenuSync.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.cbHideMenuSync.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(48)))), ((int)(((byte)(48)))));
            this.cbHideMenuSync.Label = "Ẩn menu Tạo bản cập nhật";
            this.cbHideMenuSync.Location = new System.Drawing.Point(12, 40);
            this.cbHideMenuSync.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.cbHideMenuSync.MinimumSize = new System.Drawing.Size(1, 1);
            this.cbHideMenuSync.Name = "cbHideMenuSync";
            this.cbHideMenuSync.Size = new System.Drawing.Size(470, 24);
            this.cbHideMenuSync.TabIndex = 14;
            // 
            // cbReadTextSpecial
            // 
            this.cbReadTextSpecial.Checked = false;
            this.cbReadTextSpecial.Cursor = System.Windows.Forms.Cursors.Hand;
            this.cbReadTextSpecial.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.cbReadTextSpecial.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(48)))), ((int)(((byte)(48)))));
            this.cbReadTextSpecial.Label = "Trong đọc số, thay \'linh\' bằng \'lẻ\'";
            this.cbReadTextSpecial.Location = new System.Drawing.Point(12, 65);
            this.cbReadTextSpecial.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.cbReadTextSpecial.MinimumSize = new System.Drawing.Size(1, 1);
            this.cbReadTextSpecial.Name = "cbReadTextSpecial";
            this.cbReadTextSpecial.Size = new System.Drawing.Size(470, 24);
            this.cbReadTextSpecial.TabIndex = 15;
            // 
            // cbReadTextSpecial1
            // 
            this.cbReadTextSpecial1.Checked = false;
            this.cbReadTextSpecial1.Cursor = System.Windows.Forms.Cursors.Hand;
            this.cbReadTextSpecial1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.cbReadTextSpecial1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(48)))), ((int)(((byte)(48)))));
            this.cbReadTextSpecial1.Label = "Trong đọc số, thay \'nghìn\' bằng \'ngàn\'";
            this.cbReadTextSpecial1.Location = new System.Drawing.Point(12, 90);
            this.cbReadTextSpecial1.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.cbReadTextSpecial1.MinimumSize = new System.Drawing.Size(1, 1);
            this.cbReadTextSpecial1.Name = "cbReadTextSpecial1";
            this.cbReadTextSpecial1.Size = new System.Drawing.Size(470, 24);
            this.cbReadTextSpecial1.TabIndex = 16;
            // 
            // cbExportFileNameOption
            // 
            this.cbExportFileNameOption.Checked = false;
            this.cbExportFileNameOption.Cursor = System.Windows.Forms.Cursors.Hand;
            this.cbExportFileNameOption.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.cbExportFileNameOption.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(48)))), ((int)(((byte)(48)))));
            this.cbExportFileNameOption.Label = "Tùy chọn tên file xuất ra từ mẫu biểu trong form hồ sơ";
            this.cbExportFileNameOption.Location = new System.Drawing.Point(12, 207);
            this.cbExportFileNameOption.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.cbExportFileNameOption.MinimumSize = new System.Drawing.Size(1, 1);
            this.cbExportFileNameOption.Name = "cbExportFileNameOption";
            this.cbExportFileNameOption.Size = new System.Drawing.Size(470, 24);
            this.cbExportFileNameOption.TabIndex = 18;
            this.cbExportFileNameOption.CheckedChanged += new System.EventHandler(this.cbExportFileNameOption_CheckedChanged);
            // 
            // txtSetupFileName
            // 
            this.txtSetupFileName.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtSetupFileName.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtSetupFileName.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtSetupFileName.Label = null;
            this.txtSetupFileName.Location = new System.Drawing.Point(12, 240);
            this.txtSetupFileName.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.txtSetupFileName.MinimumSize = new System.Drawing.Size(1, 16);
            this.txtSetupFileName.Name = "txtSetupFileName";
            this.txtSetupFileName.Padding = new System.Windows.Forms.Padding(5);
            this.txtSetupFileName.ReadOnly = true;
            this.txtSetupFileName.ShowText = false;
            this.txtSetupFileName.Size = new System.Drawing.Size(502, 26);
            this.txtSetupFileName.TabIndex = 17;
            this.txtSetupFileName.TextAlignment = System.Drawing.ContentAlignment.MiddleLeft;
            this.txtSetupFileName.Watermark = "";
            // 
            // btnFileNameSetting
            // 
            this.btnFileNameSetting.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            //this.btnFileNameSetting.ButtonType = CBase.Controls.ButtonType.None;
            this.btnFileNameSetting.Enabled = false;
            this.btnFileNameSetting.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnFileNameSetting.Location = new System.Drawing.Point(520, 239);
            this.btnFileNameSetting.Name = "btnFileNameSetting";
            this.btnFileNameSetting.Size = new System.Drawing.Size(34, 28);
            this.btnFileNameSetting.TabIndex = 19;
            this.btnFileNameSetting.Text = "...";
            //this.btnFileNameSetting.UseVisualStyleBackColor = true;
            this.btnFileNameSetting.Click += new System.EventHandler(this.btnFileNameSetting_Click);
            // 
            // cbAutoBackupTemp
            // 
            this.cbAutoBackupTemp.Checked = false;
            this.cbAutoBackupTemp.Cursor = System.Windows.Forms.Cursors.Hand;
            this.cbAutoBackupTemp.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.cbAutoBackupTemp.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(48)))), ((int)(((byte)(48)))));
            this.cbAutoBackupTemp.Label = "Tự động tạo bản Backup dữ liệu";
            this.cbAutoBackupTemp.Location = new System.Drawing.Point(12, 115);
            this.cbAutoBackupTemp.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.cbAutoBackupTemp.MinimumSize = new System.Drawing.Size(1, 1);
            this.cbAutoBackupTemp.Name = "cbAutoBackupTemp";
            this.cbAutoBackupTemp.Size = new System.Drawing.Size(547, 24);
            this.cbAutoBackupTemp.TabIndex = 20;
            // 
            // f_main_setting
            // 
            this.AcceptButton = this._btSave;
            // Scale theo DPI màn hình (trước đây None: không scale). Ở 100% hệ số = 1, không đổi gì.
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.CancelButton = this._bt_Close;
            this.ClientSize = new System.Drawing.Size(566, 333);
            this.Controls.Add(this.cbAutoBackupTemp);
            this.Controls.Add(this.btnFileNameSetting);
            this.Controls.Add(this.cbExportFileNameOption);
            this.Controls.Add(this.txtSetupFileName);
            this.Controls.Add(this.cbReadTextSpecial1);
            this.Controls.Add(this.cbReadTextSpecial);
            this.Controls.Add(this.cbHideMenuSync);
            this.Controls.Add(this._btSelectFolder);
            this.Controls.Add(this._cbxChangeFolder);
            this.Controls.Add(this._txtDocumentPath);
            this.Controls.Add(this._bt_Close);
            this.Controls.Add(this._btSave);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "f_main_setting";
            this.Text = "Cài đặt chung";
            this.ZoomScaleRect = new System.Drawing.Rectangle(15, 15, 566, 354);
            this.Load += new System.EventHandler(this.f_main_setting_Load);
            this.ResumeLayout(false);

	}
}
