using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using Controls.Controls;
using Controls.Forms;
using Models.Enums;
using Models.Helpers;
using Models.Interfaces.Update;
using Models.Models.Core;
using Models.Models.Update;
using Models.ResourceFiles.Messages;
using Sunny.UI;
using Dpi = Controls.Helpers.DpiHelper;

namespace GD.CapNhat;

public class GD_CapNhat_Checking : BaseForm
{
	private string _unzipFolderPath;

	private IUpdateBusiness _updateBusniess;

	private IContainer components;

	private Button_5491 _btClose;

	private Button_5491 _bt_Update;

	private TextBox_MB _txtUpdateContent;

	private TextBox _txt_FilePath;

	private Button_5491 _bt_Select;

	private Label _lb_help;

	private LinkLabel _link;

	private Label _lb_Path;

	private Panel _panel;

	private Label label1;

	public GD_CapNhat_Checking(IUpdateBusiness updateBusniess)
	{
		InitializeComponent();
		_updateBusniess = updateBusniess;
	}

	private void F_Update_Checking_Load(object sender, EventArgs e)
	{
		LabelUpdate(null);
	}

	private void _bt_Select_Click(object sender, EventArgs e)
	{
		OpenFileDialog openFileDialog = new OpenFileDialog
		{
			Multiselect = false,
			RestoreDirectory = true,
			Filter = "Update Maubieu (*.zip)|*.zip"
		};
		if (openFileDialog.ShowDialog(this) != DialogResult.OK)
            {
			return;
		}
		_txt_FilePath.Text = openFileDialog.FileName;
		_updateBusniess.SelectPackage(this, openFileDialog.FileName, delegate(ResponseModel<ZipPackageModel, string> rep)
		{
			if (rep.Status != Status.Success)
			{
				this.ShowErrorDialog(Res_Warning.ErrorTitle, rep.Message, UIStyle.Red, true, 3000);
            }
			else
			{
				_bt_Update.Enabled = true;
				_unzipFolderPath = rep.Data2;
				_txtUpdateContent.Text = rep.Data1.Content;
			}
		});
	}

	private void _btUpdate_Click(object sender, EventArgs e)
	{
		_updateBusniess.UpdateFromZip(this, FormCore.User, _unzipFolderPath, FormCore.AppSetting.AppVersion, delegate(ResponseModel<string> rep)
		{
			if (rep.Status == Status.Success)
			{
				string text = PathHelper.MapPath("Update.exe");
				if (File.Exists(_unzipFolderPath + "\\Update.exe"))
				{
					File.WriteAllText(PathHelper.MapPath("Log\\UpdateLog.txt"), rep.Data);
					File.Copy(_unzipFolderPath + "\\Update.exe", text, overwrite: true);
				}
				Process.Start(text, rep.Data);
				Application.Exit();
			}
			else
			{
				this.ShowErrorDialog(Res_Warning.ErrorTitle, rep.Message, UIStyle.Red, true, 3000);
            }
		});
	}

	private void _link_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
	{
		if (_link.Tag != null)
		{
			Process.Start(_link.Tag.ToString());
		}
		else
		{
            this.ShowErrorDialog(Res_Warning.ErrorTitle, Res_ValidationMessage.NotFoundData, UIStyle.Red, true, 3000);
        }
	}

	private void _btClose_Click(object sender, EventArgs e)
	{
		Close();
	}

	private void CheckUpdate()
	{
		if (!string.IsNullOrEmpty(FormCore.AppSetting.LinkUpdate))
		{
			_txtUpdateContent.Text = null;
			_updateBusniess.CheckUpdate(this, FormCore.User, FormCore.AppSetting.LinkUpdate, FormCore.ApcInfoModel.ClientInfo, FormCore.AppSetting.AppVersion, delegate(ResponseModel<UpdateInfoModel> rep)
			{
				LabelUpdate(rep.Data);
			});
		}
	}

	private void ProcessComplete(ResponseModel<string> rep)
	{
		if (rep.Status == Status.Success)
		{
			FileInfo fileInfo = new FileInfo(PathHelper.MapPath("Update.exe"));
			if (fileInfo.Exists)
			{
				Process.Start(fileInfo.FullName, rep.Data);
				Application.Exit();
			}
		}
		else
		{
            this.ShowErrorDialog(Res_Warning.ErrorTitle, rep.Message, UIStyle.Red, true, 3000);
        }
	}

	private void LabelUpdate(UpdateInfoModel info)
	{
		if (info != null && info.HasUpdate)
		{
			_panel.Height = Dpi.Scale(348);
			_link.Tag = info.Link;
			_txtUpdateContent.Height = Dpi.Scale(284);
			_panel.Location = new Point(Dpi.Scale(2), Dpi.Scale(35));
			_link.Text = "Update " + info.Version + " (" + info.Link + ")";
		}
		else
		{
			_panel.Height = Dpi.Scale(371);
			_txtUpdateContent.Height = Dpi.Scale(307);
			_panel.Location = new Point(Dpi.Scale(2), Dpi.Scale(35));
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
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(GD.CapNhat.GD_CapNhat_Checking));
		this._btClose = new Controls.Controls.Button_5491();
		this._bt_Update = new Controls.Controls.Button_5491();
		this._txtUpdateContent = new Controls.Controls.TextBox_MB();
        this._txt_FilePath = new System.Windows.Forms.TextBox();
		this._bt_Select = new Controls.Controls.Button_5491();
        this._lb_help = new System.Windows.Forms.Label();
		this._link = new System.Windows.Forms.LinkLabel();
		this._lb_Path = new System.Windows.Forms.Label();
		this._panel = new System.Windows.Forms.Panel();
        this.label1 = new System.Windows.Forms.Label();
		this._panel.SuspendLayout();
		base.SuspendLayout();
		this._btClose.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
		this._btClose.ButtonType = global::Controls.Controls.ButtonType.Close;
		this._btClose.DialogResult = System.Windows.Forms.DialogResult.Cancel;
		this._btClose.Font = new System.Drawing.Font("Microsoft Sans Serif", 11f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._btClose.Location = new System.Drawing.Point(615, 467);
		this._btClose.Name = "_btClose";
		this._btClose.Padding = new System.Windows.Forms.Padding(0, 0, 5, 0);
		this._btClose.Size = new System.Drawing.Size(84, 32);
		this._btClose.TabIndex = 3;
		this._btClose.Text = "Đón&g";
		this._btClose.Click += new System.EventHandler(_btClose_Click);
		this._bt_Update.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
		this._bt_Update.ButtonType = global::Controls.Controls.ButtonType.Done;
		this._bt_Update.Enabled = false;
		this._bt_Update.Font = new System.Drawing.Font("Microsoft Sans Serif", 11f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._bt_Update.Location = new System.Drawing.Point(11, 467);
		this._bt_Update.Name = "_bt_Update";
		this._bt_Update.Padding = new System.Windows.Forms.Padding(0, 0, 5, 0);
		this._bt_Update.Size = new System.Drawing.Size(110, 32);
		this._bt_Update.TabIndex = 2;
		this._bt_Update.Text = "&Cập nhật";
		this._bt_Update.Click += new System.EventHandler(_btUpdate_Click);
		this._txtUpdateContent.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this._txtUpdateContent.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		//this._txtUpdateContent.Label = null;
		this._txtUpdateContent.Location = new System.Drawing.Point(9, 52);
		this._txtUpdateContent.Multiline = true;
		this._txtUpdateContent.Name = "_txtUpdateContent";
		this._txtUpdateContent.ReadOnly = true;
		//this._txtUpdateContent.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
		this._txtUpdateContent.Size = new System.Drawing.Size(688, 284);
		this._txtUpdateContent.TabIndex = 5;
		this._txt_FilePath.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this._txt_FilePath.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._txt_FilePath.Location = new System.Drawing.Point(9, 22);
		this._txt_FilePath.Name = "_txt_FilePath";
		this._txt_FilePath.Size = new System.Drawing.Size(572, 24);
		this._txt_FilePath.TabIndex = 6;
		this._bt_Select.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		this._bt_Select.ButtonType = global::Controls.Controls.ButtonType.Attach_File;
        this._bt_Select.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._bt_Select.Location = new System.Drawing.Point(587, 21);
		this._bt_Select.Name = "_bt_Select";
		this._bt_Select.Padding = new System.Windows.Forms.Padding(5, 0, 5, 0);
		this._bt_Select.Size = new System.Drawing.Size(110, 26);
		this._bt_Select.TabIndex = 7;
		this._bt_Select.Text = "&Chọn file";
		this._bt_Select.Click += new System.EventHandler(_bt_Select_Click);
        this._lb_help.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
        this._lb_help.AutoSize = true;
		this._lb_help.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._lb_help.ForeColor = System.Drawing.Color.Red;
		this._lb_help.Location = new System.Drawing.Point(8, 35);
		this._lb_help.Name = "_lb_help";
		this._lb_help.Size = new System.Drawing.Size(306, 18);
		this._lb_help.TabIndex = 8;
		this._lb_help.Text = "Tìm thấy cập nhật mới, bấm vào link để tải về:";
		this._link.AutoSize = true;
		this._link.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._link.Location = new System.Drawing.Point(320, 9);
		this._link.Name = "_link";
		this._link.Size = new System.Drawing.Size(265, 18);
		this._link.TabIndex = 9;
		this._link.TabStop = true;
		//this._link.Text = "Update 0.0.0.0 (https://goo.gl/GqwwxP)";
		this._link.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
		this._link.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(_link_LinkClicked);
		this._lb_Path.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right; //
        this._lb_Path.AutoSize = true;
		this._lb_Path.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._lb_Path.Location = new System.Drawing.Point(6, 1);
		this._lb_Path.Name = "_lb_Path";
		this._lb_Path.Size = new System.Drawing.Size(223, 18);
		this._lb_Path.TabIndex = 8;
		this._lb_Path.Text = "Đường dẫn tới file cập nhật (.zip):";
		this._panel.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right | System.Windows.Forms.AnchorStyles.Bottom;
		this._panel.Controls.Add(this._lb_Path);
		this._panel.Controls.Add(this._txt_FilePath);
		this._panel.Controls.Add(this._bt_Select);
		this._panel.Controls.Add(this._txtUpdateContent);
		this._panel.Location = new System.Drawing.Point(2, 35);
		this._panel.Name = "_panel";
		this._panel.Size = new System.Drawing.Size(705, 348);
		this._panel.TabIndex = 10;
		this.label1.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
		this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.label1.Location = new System.Drawing.Point(10, 383);
		this.label1.Name = "label1";
		this.label1.Size = new System.Drawing.Size(689, 81);
		this.label1.TabIndex = 11;
		this.label1.Text = resources.GetString("label1.Text");
		base.AcceptButton = this._bt_Update;
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
		base.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
		base.CancelButton = this._btClose;
		base.ClientSize = new System.Drawing.Size(711, 511);
		base.Controls.Add(this.label1);
		base.Controls.Add(this._panel);
		base.Controls.Add(this._link);
		base.Controls.Add(this._lb_help);
		base.Controls.Add(this._bt_Update);
		base.Controls.Add(this._btClose);
		base.Name = "F_Update_Checking";
		this.Text = "Cập nhật ứng dụng";
		base.Load += new System.EventHandler(F_Update_Checking_Load);
		this._panel.ResumeLayout(false);
		this._panel.PerformLayout();
		base.ResumeLayout(false);
		base.PerformLayout();
	}
}
