using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Threading;
using System.Windows.Forms;
using Controls.Controls;
using Controls.Forms;
using Controls.Interfaces;
using Models.Enums;
using Models.Extensions;
using Models.Helpers;
using Models.Interfaces.Core;
using Models.Interfaces.Main;
using Models.Interfaces.Update;
using Models.Models.Core;
using Models.Models.Main;
using Models.Models.Update;
using Models.ResourceFiles.Update;
using Models.ResourceFiles.Messages;
using Sunny.UI;

namespace GD.CapNhat;

public class GD_CapNhat_Check : BaseForm
{
	private string _updateVersion;

	private IAppSetting _appSetting;

	private IUpdateBusiness _busniess;

	private IUpdateConfig _updateConfig;

	private IUserSetting _userSetting;

	private IMainStartupBusiness _mainStartupBusiness;

	private IContainer components;

	private TextBox_5491 txtUpdateTime;

	private Button_5491 btnUpdateTime;

	private Button_5491 btnSelectFolder;

	private Button_5491 btnCheck;

	private LabelMB _label1;

	private UIRichTextBox txtDesc;

	private Btn_Switch cbAllowCheckUpdate;

	private Button_5491 btnUpdate;

	private Button_5491 btnClose;

	private LabelMB _label2;

	private LabelMB _labelConfig;

	private TextBox_MB txtURL;

	private TableLayoutPanel tableLayoutPanel1;

	private Btn_Switch cbBranch;

	private Btn_Switch cbQRCode;

	private Btn_Switch cbPhuongAn;

	private Btn_Switch cbPersonal;

	private Btn_Switch cbClipboard;

	private Btn_Switch cbGeneral;

	private Btn_Switch cbFolderAndDoc;

	private Btn_Switch cbImExport;

	public bool ShowAlert { get; set; }

	public Action CloseCallback { get; set; }

	public GD_CapNhat_Check(IUpdateBusiness busniess, IAppSetting appSetting, IUpdateConfig updateConfig, IUserSetting userSetting, IMainStartupBusiness mainStartupBusiness)
	{
		InitializeComponent();
		_busniess = busniess;
		_appSetting = appSetting;
		_updateConfig = updateConfig;
		_userSetting = userSetting;
		_mainStartupBusiness = mainStartupBusiness;
	}

	private void F_Update_Check_Load(object sender, EventArgs e)
	{
		txtURL.Text = _appSetting.LinkUpdate;
		txtUpdateTime.Text = _userSetting.CheckUpdateTimer.ToString();
		cbAllowCheckUpdate.Checked = _appSetting.CheckUpdateInternal;
		CheckUpdate(ShowAlert);
	}

	private void CheckUpdate(bool showAlert)
	{
		_busniess.CheckInternalUpdate(this, FormCore.User, FormCore.AppSetting.AppVersion, txtURL.Text, delegate(ResponseModel<ContentUpdateVersion> rep)
		{
			if (rep.Status == Status.Success)
			{
				if (showAlert)
				{
					ShowMessage(UpdateRes.InternalUpdateFound);
					_busniess.UpdateFolderPath(this, FormCore.User, txtURL.Text);
				}
				CreateUpdateModel content = rep.Data.Content;
				cbBranch.Checked = content.Branch;
				cbBranch.Enabled = content.BranchCanEdit;
				cbFolderAndDoc.Checked = content.FolderAndDoc;
				cbFolderAndDoc.Enabled = content.FolderAndDocCanEdit;
				cbGeneral.Checked = content.General;
				cbGeneral.Enabled = content.GeneralCanEdit;
				cbImExport.Checked = content.ImExport;
				cbImExport.Enabled = content.ImExportCanEdit;
				cbPersonal.Checked = content.Personal;
				cbPersonal.Enabled = content.PersonalCanEdit;
				cbClipboard.Checked = content.Clipboard;
				cbClipboard.Enabled = content.ClipboardCanEdit;
				cbQRCode.Checked = content.QRCode;
				cbQRCode.Enabled = content.QRCodeCanEdit;
				cbPhuongAn.Checked = content.PhuongAn;
				cbPhuongAn.Enabled = content.PhuongAnCanEdit;
				_updateVersion = content.UpdateVersion;
				List<string> updateInfo = rep.Data.UpdateInfo;
				if ((updateInfo != null && updateInfo.Count > 0) || content.UpdateContent.IsNotNullAndWhiteSpace())
				{
					string text = string.Empty;
					if (!string.IsNullOrEmpty(rep.Data.Content.UpdateContent))
					{
						text = text + "\n" + rep.Data.Content.UpdateContent;
					}
					if (CheckUpdateVersion())
					{
						text = "Cập nhật phiên bản " + content.UpdateVersion + "\n" + text;
					}
					txtDesc.Text = text.Trim();
				}
			}
			else if (rep.Status == Status.NotFound)
			{
				if (showAlert)
				{
					//ShowMessage();
                    this.ShowWarningDialog(Res_Warning.ConfirmTitle, UpdateRes.CurrentIsLastest, UIStyle.Orange, true, 3000);
                }
			}
			else if (showAlert)
			{
				//ShowMessage();
                this.ShowWarningDialog(Res_Warning.ConfirmTitle, rep.Message, UIStyle.Orange, true, 3000);
            }
		});
	}

	private bool CheckUpdateVersion()
	{
		try
		{
			if (int.TryParse(_updateVersion.Replace(".", null).PadRight(4, '0'), out var result) && int.TryParse(_appSetting.AppVersion.Replace(".", null).PadRight(4, '0'), out var result2) && result > result2)
			{
				return true;
			}
			return false;
		}
		catch
		{
			return false;
		}
	}

	private void btnCheck_Click(object sender, EventArgs e)
	{
		CheckUpdate(showAlert: true);
	}

	private void btnUpdate_Click(object sender, EventArgs e)
	{
		CustomUpdateModel model = new CustomUpdateModel
		{
			Branch = cbBranch.Checked,
			Clipboard = cbClipboard.Checked,
			FolderAndDoc = cbFolderAndDoc.Checked,
			General = cbGeneral.Checked,
			ImExport = cbImExport.Checked,
			Personal = cbPersonal.Checked,
			QRCode = cbQRCode.Checked,
			PhuongAn = cbPhuongAn.Checked
		};
		if (CheckUpdateVersion())
		{
			_busniess.ProcessPackage(this, FormCore.User, model, _appSetting.AppVersion, _appSetting.LinkUpdate + "\\Files", delegate(ResponseModel<string> rep)
			{
				if (rep.Status == Status.Success)
				{
					Process.Start(PathHelper.MapPath("Update.exe"), rep.Data);
					Application.Exit();
				}
				else
				{
					//ShowMessage();
                    this.ShowWarningDialog(Res_Warning.ConfirmTitle, rep.Message, UIStyle.Orange, true, 3000);
                }
			});
		}
		else
		{
			// Cùng phiên bản: nhận dữ liệu ở lần khởi động sau. Ghi lựa chọn nhóm dữ liệu của người dùng
			// (trước đây bị bỏ qua) và xoá dấu "đã nhận" kể cả khi chưa có file phiên bản.
			File.WriteAllText(_updateConfig.FileUpdateCustom, JsonHelper.Serialize(model));
			if (File.Exists(_updateConfig.FileUpdateTime))
			{
				File.Delete(_updateConfig.FileUpdateTime);
			}
			//ShowMessage();
            this.ShowWarningDialog(Res_Warning.ConfirmTitle, UpdateRes.RequireRestart, UIStyle.Orange, true, 3000);
            Thread.Sleep(2000);
			Application.Restart();
		}
	}

	private void btnClose_Click(object sender, EventArgs e)
	{
		Close();
	}

	private void cbAllowCheckUpdate_CheckedChanged(object sender, EventArgs e)
	{
		new SettingModel().AllowUpdate = cbAllowCheckUpdate.Checked;
		_mainStartupBusiness.GetAppSetting(FormCore.User, delegate(SettingModel res)
		{
			if (res != null)
			{
				res.AllowUpdate = cbAllowCheckUpdate.Checked;
				_mainStartupBusiness.UpdateAppSetting(FormCore.User, res, delegate
				{
					_appSetting.CheckUpdateInternal = cbAllowCheckUpdate.Checked;
				});
			}
		});
	}

	private void btnSelectFolder_Click(object sender, EventArgs e)
	{
		FolderBrowserDialog folderBrowserDialog = new FolderBrowserDialog
		{
			ShowNewFolderButton = true,
			SelectedPath = txtURL.Text
		};
		if (folderBrowserDialog.ShowDialog() == DialogResult.OK)
		{
			txtURL.Text = folderBrowserDialog.SelectedPath;
		}
	}

	private void txtURL_TextChanged(object sender, EventArgs e)
	{
		if (Directory.Exists(txtURL.Text))
		{
			_busniess.UpdateFolderPath(this, FormCore.User, txtURL.Text);
			_appSetting.LinkUpdate = txtURL.Text;
		}
	}

	private void btnUpdateTime_Click(object sender, EventArgs e)
	{
		if (int.TryParse(txtUpdateTime.Text.ToString(), out var result))
		{
			_userSetting.UpdateCheckUpdateTimer(result);
			//ShowMessage(UpdateRes.UpdateSuccess);
			this.ShowSuccessTip(UpdateRes.UpdateSuccess);
		}
		else
		{
			//ShowMessage();
            this.ShowWarningDialog(Res_Warning.ConfirmTitle, UpdateRes.InvalidTime, UIStyle.Orange, true, 3000);
        }
	}

	private void F_Update_Check_FormClosed(object sender, FormClosedEventArgs e)
	{
		CloseCallback?.Invoke();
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
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(GD.CapNhat.GD_CapNhat_Check));
		this.txtUpdateTime = new Controls.Controls.TextBox_5491();
		this.btnUpdateTime = new Controls.Controls.Button_5491();
		this.btnSelectFolder = new Controls.Controls.Button_5491();
		this.btnCheck = new Controls.Controls.Button_5491();
		this._label1 = new Controls.Controls.LabelMB();
		this.txtDesc = new Sunny.UI.UIRichTextBox();
        this.cbAllowCheckUpdate = new Controls.Controls.Btn_Switch();
        this.btnUpdate = new Controls.Controls.Button_5491();
		this.btnClose = new Controls.Controls.Button_5491();
		this._label2 = new Controls.Controls.LabelMB();
		this._labelConfig = new Controls.Controls.LabelMB();
		this.txtURL = new Controls.Controls.TextBox_MB();
		this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
		this.cbBranch = new Controls.Controls.Btn_Switch();
        this.cbQRCode = new Controls.Controls.Btn_Switch();
        this.cbPhuongAn = new Controls.Controls.Btn_Switch();
		this.cbPersonal = new Controls.Controls.Btn_Switch();
		this.cbClipboard = new Controls.Controls.Btn_Switch();
		this.cbGeneral = new Controls.Controls.Btn_Switch();
		this.cbFolderAndDoc = new Controls.Controls.Btn_Switch();
		this.cbImExport = new Controls.Controls.Btn_Switch();
		this.tableLayoutPanel1.SuspendLayout();
		base.SuspendLayout();
		this.txtUpdateTime.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.txtUpdateTime.HideLabel = false;
		this.txtUpdateTime.Label = "Thời gian ứng dụng tự động kiểm tra thư mục cập nhật (phút)";
		this.txtUpdateTime.Location = new System.Drawing.Point(12, 35);
		this.txtUpdateTime.Name = "txtUpdateTime";
		this.txtUpdateTime.ReadOnly = false;
		this.txtUpdateTime.Size = new System.Drawing.Size(621, 60);
		this.txtUpdateTime.TabIndex = 0;
		this.txtUpdateTime.UseSystemPasswordChar = false;
		this.btnUpdateTime.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		this.btnUpdateTime.ButtonType = global::Controls.Controls.ButtonType.Done;
		this.btnUpdateTime.Font = new System.Drawing.Font("Microsoft Sans Serif", 11f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.btnUpdateTime.Location = new System.Drawing.Point(639, 65);
		this.btnUpdateTime.Name = "btnUpdateTime";
		this.btnUpdateTime.Padding = new System.Windows.Forms.Padding(0, 0, 5, 0);
		this.btnUpdateTime.Size = new System.Drawing.Size(73, 32);
		this.btnUpdateTime.TabIndex = 1;
		this.btnUpdateTime.Text = "Lưu";
		this.btnUpdateTime.Click += new System.EventHandler(btnUpdateTime_Click);
		this.btnSelectFolder.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		this.btnSelectFolder.ButtonType = global::Controls.Controls.ButtonType.OpenFolder;
		this.btnSelectFolder.Font = new System.Drawing.Font("Microsoft Sans Serif", 11f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.btnSelectFolder.Location = new System.Drawing.Point(465, 115);
		this.btnSelectFolder.Name = "btnSelectFolder";
		this.btnSelectFolder.Padding = new System.Windows.Forms.Padding(0, 0, 5, 0);
		this.btnSelectFolder.Size = new System.Drawing.Size(139, 32);
		this.btnSelectFolder.TabIndex = 3;
		this.btnSelectFolder.Text = "Chọn thư mục";
		this.btnSelectFolder.Click += new System.EventHandler(btnSelectFolder_Click);
		this.btnCheck.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		this.btnCheck.ButtonType = global::Controls.Controls.ButtonType.Check;
		this.btnCheck.Font = new System.Drawing.Font("Microsoft Sans Serif", 11f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.btnCheck.Location = new System.Drawing.Point(610, 115);
		this.btnCheck.Name = "btnCheck";
		this.btnCheck.Padding = new System.Windows.Forms.Padding(0, 0, 5, 0);
		this.btnCheck.Size = new System.Drawing.Size(102, 32);
		this.btnCheck.TabIndex = 4;
		this.btnCheck.Text = "Kiểm tra";
		this.btnCheck.Click += new System.EventHandler(btnCheck_Click);
		this._label1.AutoSize = true;
		this._label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._label1.Location = new System.Drawing.Point(13, 155);
		this._label1.Name = "_label1";
		this._label1.Size = new System.Drawing.Size(134, 20);
		this._label1.TabIndex = 5;
		this._label1.Text = "Nội dung cập nhật";
		this.txtDesc.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.txtDesc.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.txtDesc.Location = new System.Drawing.Point(12, 178);
		this.txtDesc.Name = "txtDesc";
		this.txtDesc.ReadOnly = true;
		this.txtDesc.Size = new System.Drawing.Size(700, 46);
		this.txtDesc.TabIndex = 6;
		this.txtDesc.Text = "";
		this.cbAllowCheckUpdate.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
		//this.cbAllowCheckUpdate.AutoSize = true;
		this.cbAllowCheckUpdate.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f);
		this.cbAllowCheckUpdate.Location = new System.Drawing.Point(12, 336);
		this.cbAllowCheckUpdate.Name = "cbAllowCheckUpdate";
		this.cbAllowCheckUpdate.Size = new System.Drawing.Size(340, 24);
		this.cbAllowCheckUpdate.TabIndex = 7;
		this.cbAllowCheckUpdate.Label = "Kiểm tra thư mục cập nhật khi mở ứng dụng";
		//this.cbAllowCheckUpdate.UseVisualStyleBackColor = true;
		this.cbAllowCheckUpdate.CheckedChanged += new System.EventHandler(cbAllowCheckUpdate_CheckedChanged);
		this.btnUpdate.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
		this.btnUpdate.ButtonType = global::Controls.Controls.ButtonType.Play;
		this.btnUpdate.Font = new System.Drawing.Font("Microsoft Sans Serif", 11f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.btnUpdate.Location = new System.Drawing.Point(10, 367);
		this.btnUpdate.Name = "btnUpdate";
		this.btnUpdate.Padding = new System.Windows.Forms.Padding(0, 0, 5, 0);
		this.btnUpdate.Size = new System.Drawing.Size(106, 32);
		this.btnUpdate.TabIndex = 8;
		this.btnUpdate.Text = "Thực hiện";
		this.btnUpdate.Click += new System.EventHandler(btnUpdate_Click);
		this.btnClose.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
		this.btnClose.ButtonType = global::Controls.Controls.ButtonType.Close;
		this.btnClose.Font = new System.Drawing.Font("Microsoft Sans Serif", 11f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.btnClose.Location = new System.Drawing.Point(627, 367);
		this.btnClose.Name = "btnClose";
		this.btnClose.Padding = new System.Windows.Forms.Padding(0, 0, 5, 0);
		this.btnClose.Size = new System.Drawing.Size(85, 32);
		this.btnClose.TabIndex = 9;
		this.btnClose.Text = "Đóng";
		this.btnClose.Click += new System.EventHandler(btnClose_Click);
		this._label2.AutoSize = true;
		this._label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._label2.Location = new System.Drawing.Point(12, 96);
		this._label2.Name = "_label2";
		this._label2.Size = new System.Drawing.Size(195, 20);
		this._label2.TabIndex = 10;
		this._label2.Text = "Thư mục chứa file cập nhật";
		// _labelConfig
		this._labelConfig.AutoSize = true;
		this._labelConfig.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._labelConfig.Location = new System.Drawing.Point(12, 231);
		this._labelConfig.Name = "_labelConfig";
		this._labelConfig.Size = new System.Drawing.Size(137, 20);
		this._labelConfig.TabIndex = 29;
		this._labelConfig.Text = "Cấu hình cập nhật";
		this.txtURL.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.txtURL.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.txtURL.Label = null;
		this.txtURL.Location = new System.Drawing.Point(12, 119);
		this.txtURL.Name = "txtURL";
		this.txtURL.Size = new System.Drawing.Size(447, 26);
		this.txtURL.TabIndex = 11;
		this.txtURL.TextChanged += new System.EventHandler(txtURL_TextChanged);
		this.tableLayoutPanel1.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.tableLayoutPanel1.ColumnCount = 3;
		this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.33333f));
		this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.33333f));
		this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.33333f));
		this.tableLayoutPanel1.Controls.Add(this.cbBranch, 0, 0);
		this.tableLayoutPanel1.Controls.Add(this.cbQRCode, 1, 2);
		this.tableLayoutPanel1.Controls.Add(this.cbPersonal, 1, 0);
		this.tableLayoutPanel1.Controls.Add(this.cbClipboard, 0, 2);
		this.tableLayoutPanel1.Controls.Add(this.cbGeneral, 2, 0);
		this.tableLayoutPanel1.Controls.Add(this.cbFolderAndDoc, 0, 1);
		this.tableLayoutPanel1.Controls.Add(this.cbImExport, 1, 1);
		this.tableLayoutPanel1.Controls.Add(this.cbPhuongAn, 2, 1);
		this.tableLayoutPanel1.Location = new System.Drawing.Point(14, 255);
		this.tableLayoutPanel1.Name = "tableLayoutPanel1";
		this.tableLayoutPanel1.RowCount = 3;
		this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 30f));
		this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 30f));
		this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 30f));
		this.tableLayoutPanel1.Size = new System.Drawing.Size(693, 90);
		this.tableLayoutPanel1.TabIndex = 30;
		//this.cbBranch.AutoSize = true;
		this.cbBranch.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f);
		this.cbBranch.Location = new System.Drawing.Point(3, 3);
		this.cbBranch.Name = "cbBranch";
		this.cbBranch.Size = new System.Drawing.Size(172, 24);
		this.cbBranch.TabIndex = 15;
		this.cbBranch.Label = "Thông tin chung";
		//this.cbBranch.UseVisualStyleBackColor = true;
		//this.cbQRCode.AutoSize = true;
		this.cbQRCode.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f);
		this.cbQRCode.Location = new System.Drawing.Point(234, 63);
		this.cbQRCode.Name = "cbQRCode";
		this.cbQRCode.Size = new System.Drawing.Size(188, 24);
		this.cbQRCode.TabIndex = 28;
		this.cbQRCode.Label = "Cấu hình QR code";
		this.cbPhuongAn.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f);
		this.cbPhuongAn.Location = new System.Drawing.Point(465, 33);
		this.cbPhuongAn.Name = "cbPhuongAn";
		this.cbPhuongAn.Size = new System.Drawing.Size(188, 24);
		this.cbPhuongAn.TabIndex = 29;
		this.cbPhuongAn.Label = "Phương án, dự án";
		//this.cbQRCode.UseVisualStyleBackColor = true;
		//this.cbPersonal.AutoSize = true;
		this.cbPersonal.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f);
		this.cbPersonal.Location = new System.Drawing.Point(234, 3);
		this.cbPersonal.Name = "cbPersonal";
		this.cbPersonal.Size = new System.Drawing.Size(210, 24);
		this.cbPersonal.TabIndex = 17;
		this.cbPersonal.Label = "Thông tin người dùng";
		//this.cbPersonal.UseVisualStyleBackColor = true;
		//this.cbClipboard.AutoSize = true;
		this.cbClipboard.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f);
		this.cbClipboard.Location = new System.Drawing.Point(3, 63);
		this.cbClipboard.Name = "cbClipboard";
		this.cbClipboard.Size = new System.Drawing.Size(192, 24);
		this.cbClipboard.TabIndex = 27;
		this.cbClipboard.Label = "Cấu hình Clipboard";
		//this.cbClipboard.UseVisualStyleBackColor = true;
		//this.cbGeneral.AutoSize = true;
		this.cbGeneral.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f);
		this.cbGeneral.Location = new System.Drawing.Point(465, 3);
		this.cbGeneral.Name = "cbGeneral";
		this.cbGeneral.Size = new System.Drawing.Size(210, 24);
		this.cbGeneral.TabIndex = 19;
		this.cbGeneral.Label = "Thông tin thông dụng";
		//this.cbGeneral.UseVisualStyleBackColor = true;
		//this.cbFolderAndDoc.AutoSize = true;
		this.cbFolderAndDoc.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f);
		this.cbFolderAndDoc.Location = new System.Drawing.Point(3, 33);
		this.cbFolderAndDoc.Name = "cbFolderAndDoc";
		this.cbFolderAndDoc.Size = new System.Drawing.Size(169, 24);
		this.cbFolderAndDoc.TabIndex = 16;
		this.cbFolderAndDoc.Label = "Hồ sơ mẫu biểu";
		//this.cbFolderAndDoc.UseVisualStyleBackColor = true;
		//this.cbImExport.AutoSize = true;
		this.cbImExport.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f);
		this.cbImExport.Location = new System.Drawing.Point(234, 33);
		this.cbImExport.Name = "cbImExport";
		this.cbImExport.Size = new System.Drawing.Size(225, 24);
		this.cbImExport.TabIndex = 20;
		this.cbImExport.Label = "Cấu hình import/export";
		//this.cbImExport.UseVisualStyleBackColor = true;
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
		base.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
		base.ClientSize = new System.Drawing.Size(719, 406);
		base.Controls.Add(this._labelConfig);
		base.Controls.Add(this.tableLayoutPanel1);
		base.Controls.Add(this.txtURL);
		base.Controls.Add(this._label2);
		base.Controls.Add(this.btnClose);
		base.Controls.Add(this.btnUpdate);
		base.Controls.Add(this.cbAllowCheckUpdate);
		base.Controls.Add(this.txtDesc);
		base.Controls.Add(this._label1);
		base.Controls.Add(this.btnCheck);
		base.Controls.Add(this.btnSelectFolder);
		base.Controls.Add(this.btnUpdateTime);
		base.Controls.Add(this.txtUpdateTime);
		base.Name = "F_Update_Check";
		this.Text = "Nhận bản cập nhật mẫu biểu";
		base.FormClosed += new System.Windows.Forms.FormClosedEventHandler(F_Update_Check_FormClosed);
		base.Load += new System.EventHandler(F_Update_Check_Load);
		this.tableLayoutPanel1.ResumeLayout(false);
		this.tableLayoutPanel1.PerformLayout();
		base.ResumeLayout(false);
		base.PerformLayout();
	}
}
