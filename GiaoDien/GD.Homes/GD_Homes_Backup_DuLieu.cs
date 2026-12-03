using System;
using System.ComponentModel;
using System.Drawing;
using System.IO;
using System.Threading;
using System.Windows.Forms;
using Controls.Controls;
using Controls.Forms;
using Controls.Interfaces;
using Ninject;
using Ninject.Parameters;
using Models.Enums;
using Models.Helpers;
using Models.Interfaces.Core;
using Models.Interfaces.Main;
using Models.Models.Core;
using Models.ResourceFiles.Main;
using Sunny.UI;
namespace GD.Homes;

public class GD_Homes_Backup_DuLieu : BaseForm
{
	public delegate void BackupSuccess();

	private string _backupFolder;

	private ILocalSetting _localSetting;

	private IMainStartupBusiness _mainStartupBusiness;

	public BackupSuccess BackupSuccessHanlder;

	private IContainer components;

	private UISymbolButton _btBackup;

	private UISymbolButton _btClose;

	private UITextBox _txtDocumentPath;

	private LabelMB _lblProcess;

	private LabelMB _label1;

	public bool AutoBackup { get; set; }

	public GD_Homes_Backup_DuLieu(IMainStartupBusiness mainStartupBusiness, IUserSetting userSetting, ILocalSetting localSetting)
	{
		InitializeComponent();
		_localSetting = localSetting;
		_mainStartupBusiness = mainStartupBusiness;
		_backupFolder = localSetting.GetBackupFolder();
	}

	public bool IsNeedBackup()
	{
		if ((DateTime.Now - _localSetting.BackupLastTime).TotalDays >= 7.0)
		{
			return true;
		}
		return false;
	}

	public void Init(bool backup, bool clean)
	{
		_btBackup.Visible = false;
		_btClose.Visible = false;
		_lblProcess.Visible = true;
		_mainStartupBusiness.BackupAndClean(FormCore.User, _backupFolder, delegate(ResponseModel res)
		{
			if (!AutoBackup)
			{
				_btBackup.Visible = true;
				_btClose.Visible = true;
				_lblProcess.Visible = false;
			}
			if (res.Status == Status.Success && backup)
			{
				_localSetting.UpdateBackupLastTime(DateTime.Now);
				BackupSuccessHanlder?.Invoke();
			}
		}, backup, clean);
	}

	private void F_Main_Backup_Database_Load(object sender, EventArgs e)
	{
		_txtDocumentPath.Text = _backupFolder;
	}

	private void _btBackup_Click(object sender, EventArgs e)
	{
		BackUp();
	}

	private void _btClose_Click(object sender, EventArgs e)
	{
		Close();
	}

	private void BackUp()
	{
		_btBackup.Enabled = false;
		_btClose.Enabled = false;
		_lblProcess.Visible = true;
		if (!Directory.Exists(_backupFolder))
		{
			Directory.CreateDirectory(_backupFolder);
		}
		_mainStartupBusiness.BackupAndClean(FormCore.User, _backupFolder, delegate(ResponseModel res)
		{
			if (res.Status == Status.Success)
			{
				_btBackup.Enabled = true;
				_btClose.Enabled = true;
				_lblProcess.Visible = false;
				if (!AutoBackup)
				{
					ShowMessage(MainRes.BackupSuccess);
				}
				_localSetting.UpdateBackupLastTime(DateTime.Now);
				Close();
			}
		}, backup: true, clean: false);
	}

	private void F_Main_Backup_Database_Shown(object sender, EventArgs e)
	{
		if (AutoBackup)
		{
			_lblProcess.Visible = true;
			base.ControlBox = false;
			_btBackup.Visible = false;
			_btClose.Visible = false;
			_txtDocumentPath.Enabled = false;
			Refresh();
			ILoading loading = MauBieuIoc.Kernel.Get<ILoading>(new IParameter[0]).Init(this);
			loading.DoWork += delegate
			{
				Thread.Sleep(2000);
			};
			loading.RunWorkerCompleted += delegate
			{
				BackUp();
			};
			loading.RunWorkerAsync();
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
            this._btBackup = new Sunny.UI.UISymbolButton();
            this._btClose = new Sunny.UI.UISymbolButton();
            this._txtDocumentPath = new Sunny.UI.UITextBox();
            this._lblProcess = new Controls.Controls.LabelMB();
            this._label1 = new Controls.Controls.LabelMB();
            this.SuspendLayout();
            // 
            // _btBackup
            // 
            this._btBackup.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this._btBackup.Cursor = System.Windows.Forms.Cursors.Hand;
            this._btBackup.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(110)))), ((int)(((byte)(190)))), ((int)(((byte)(40)))));
            this._btBackup.FillColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(110)))), ((int)(((byte)(190)))), ((int)(((byte)(40)))));
            this._btBackup.FillHoverColor = System.Drawing.Color.FromArgb(((int)(((byte)(139)))), ((int)(((byte)(203)))), ((int)(((byte)(83)))));
            this._btBackup.FillPressColor = System.Drawing.Color.FromArgb(((int)(((byte)(88)))), ((int)(((byte)(152)))), ((int)(((byte)(32)))));
            this._btBackup.FillSelectedColor = System.Drawing.Color.FromArgb(((int)(((byte)(88)))), ((int)(((byte)(152)))), ((int)(((byte)(32)))));
            this._btBackup.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this._btBackup.LightColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(251)))), ((int)(((byte)(241)))));
            this._btBackup.Location = new System.Drawing.Point(12, 136);
            this._btBackup.MinimumSize = new System.Drawing.Size(1, 1);
            this._btBackup.Name = "_btBackup";
            this._btBackup.Padding = new System.Windows.Forms.Padding(0, 0, 5, 0);
            this._btBackup.Radius = 10;
            this._btBackup.RectColor = System.Drawing.Color.FromArgb(((int)(((byte)(110)))), ((int)(((byte)(190)))), ((int)(((byte)(40)))));
            this._btBackup.RectHoverColor = System.Drawing.Color.FromArgb(((int)(((byte)(139)))), ((int)(((byte)(203)))), ((int)(((byte)(83)))));
            this._btBackup.RectPressColor = System.Drawing.Color.FromArgb(((int)(((byte)(88)))), ((int)(((byte)(152)))), ((int)(((byte)(32)))));
            this._btBackup.RectSelectedColor = System.Drawing.Color.FromArgb(((int)(((byte)(88)))), ((int)(((byte)(152)))), ((int)(((byte)(32)))));
            this._btBackup.Size = new System.Drawing.Size(190, 32);
            this._btBackup.Style = Sunny.UI.UIStyle.Custom;
            this._btBackup.Symbol = 61515;
            this._btBackup.SymbolColor = System.Drawing.Color.RoyalBlue;
            this._btBackup.TabIndex = 0;
            this._btBackup.Text = "Bắt đầu sao lưu";
            this._btBackup.TipsFont = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this._btBackup.Click += new System.EventHandler(this._btBackup_Click);
            // 
            // _btClose
            // 
            this._btClose.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this._btClose.Cursor = System.Windows.Forms.Cursors.Hand;
            this._btClose.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(80)))), ((int)(((byte)(80)))));
            this._btClose.FillColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(80)))), ((int)(((byte)(80)))));
            this._btClose.FillHoverColor = System.Drawing.Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(115)))), ((int)(((byte)(115)))));
            this._btClose.FillPressColor = System.Drawing.Color.FromArgb(((int)(((byte)(184)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this._btClose.FillSelectedColor = System.Drawing.Color.FromArgb(((int)(((byte)(184)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this._btClose.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this._btClose.LightColor = System.Drawing.Color.FromArgb(((int)(((byte)(253)))), ((int)(((byte)(243)))), ((int)(((byte)(243)))));
            this._btClose.Location = new System.Drawing.Point(462, 136);
            this._btClose.MinimumSize = new System.Drawing.Size(1, 1);
            this._btClose.Name = "_btClose";
            this._btClose.Padding = new System.Windows.Forms.Padding(0, 0, 5, 0);
            this._btClose.Radius = 32;
            this._btClose.RectColor = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(80)))), ((int)(((byte)(80)))));
            this._btClose.RectHoverColor = System.Drawing.Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(115)))), ((int)(((byte)(115)))));
            this._btClose.RectPressColor = System.Drawing.Color.FromArgb(((int)(((byte)(184)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this._btClose.RectSelectedColor = System.Drawing.Color.FromArgb(((int)(((byte)(184)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this._btClose.Size = new System.Drawing.Size(95, 32);
            this._btClose.Style = Sunny.UI.UIStyle.Custom;
            this._btClose.Symbol = 361453;
            this._btClose.TabIndex = 2;
            this._btClose.Text = "Đóng";
            this._btClose.TipsFont = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this._btClose.Click += new System.EventHandler(this._btClose_Click);
            // 
            // _txtDocumentPath
            // 
            this._txtDocumentPath.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this._txtDocumentPath.Cursor = System.Windows.Forms.Cursors.IBeam;
            this._txtDocumentPath.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this._txtDocumentPath.Location = new System.Drawing.Point(12, 68);
            this._txtDocumentPath.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this._txtDocumentPath.MinimumSize = new System.Drawing.Size(1, 16);
            this._txtDocumentPath.Name = "_txtDocumentPath";
            this._txtDocumentPath.Padding = new System.Windows.Forms.Padding(5);
            this._txtDocumentPath.ReadOnly = true;
            this._txtDocumentPath.ShowText = false;
            this._txtDocumentPath.Size = new System.Drawing.Size(550, 26);
            this._txtDocumentPath.TabIndex = 14;
            this._txtDocumentPath.TextAlignment = System.Drawing.ContentAlignment.MiddleLeft;
            this._txtDocumentPath.Watermark = "";
            // 
            // _lblProcess
            // 
            this._lblProcess.AutoSize = true;
            this._lblProcess.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this._lblProcess.Location = new System.Drawing.Point(8, 101);
            this._lblProcess.Name = "_lblProcess";
            this._lblProcess.Size = new System.Drawing.Size(453, 20);
            this._lblProcess.TabIndex = 17;
            this._lblProcess.Text = "Đang trong quá trình sao lưu dữ liệu. Vui lòng chờ trong giây lát!";
            this._lblProcess.Visible = false;
            // 
            // _label1
            // 
            this._label1.AutoSize = true;
            this._label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this._label1.Location = new System.Drawing.Point(8, 41);
            this._label1.Name = "_label1";
            this._label1.Size = new System.Drawing.Size(129, 20);
            this._label1.TabIndex = 17;
            this._label1.Text = "Thư mục sao lưu:";
            // 
            // F_Main_Backup_Database
            // 
            // Scale theo DPI màn hình (trước đây None: không scale). Ở 100% hệ số = 1, không đổi gì.
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.ClientSize = new System.Drawing.Size(574, 180);
            this.Controls.Add(this._label1);
            this.Controls.Add(this._lblProcess);
            this.Controls.Add(this._txtDocumentPath);
            this.Controls.Add(this._btClose);
            this.Controls.Add(this._btBackup);
            this.Name = "F_Main_Backup_Database";
            this.Text = "Sao lưu dữ liệu";
            this.ZoomScaleRect = new System.Drawing.Rectangle(15, 15, 574, 155);
            this.Load += new System.EventHandler(this.F_Main_Backup_Database_Load);
            this.Shown += new System.EventHandler(this.F_Main_Backup_Database_Shown);
            this.ResumeLayout(false);
            this.PerformLayout();

	}
}
