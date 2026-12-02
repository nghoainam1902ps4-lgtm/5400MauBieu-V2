using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using Controls.Interfaces;
using Controls.Models;
using Models.Helpers;
using Models.Interfaces.Core;
using Models.Models.Core;
using Models.Models.User;
using Models.ResourceFiles.Messages;
using Sunny.UI;

namespace Controls.Forms;

//public class FormCore : Form, IForm, IFormOwner

public class FormCore : UIForm2, IForm, IFormOwner
{
	private static UserModel _user;

	private static UserChatModel _chatUser;

	private static ApcInfoModel _apcInfo;

	protected static IMainForm MainForm;

	private IContainer components;

	public static IAppSetting AppSetting { get; set; }
	//Bổ sung đoạn này để gọi mainform từ bất kỳ form nào
    public static IMainForm GetMainForm()
    {
        return MainForm;
    }
    //kết thúc Bổ sung
    protected static UserModel User
	{
		get
		{
			if (_user == null)
			{
				_user = new UserModel
				{
					SiteId = 0,
					Id = Guid.Parse("B62A28AB-01DB-48B0-A583-F47D1352241C")
				};
			}
			return _user;
		}
	}

	protected static UserChatModel ChatUser
	{
		get
		{
			if (_chatUser == null)
			{
				_chatUser = new UserChatModel
				{
					Id = HardwareInfoHelper.GetId() + new Random().Next(5)
				};
			}
			return _chatUser;
		}
	}

	protected static ApcInfoModel ApcInfoModel
	{
		get
		{
			if (_apcInfo == null)
			{
				_apcInfo = new ApcInfoModel
				{
					Days = 0
				};
			}
			return _apcInfo;
		}
		set
		{
			_apcInfo = value;
		}
	}

	public FormCore()
	{
		InitializeComponent();
		base.StartPosition = FormStartPosition.CenterScreen;
	}

	protected static UserClientModel GetUserInfo()
	{
		return null;
	}

	protected void UpdateCurrentUser(UserClientModel userInfo)
	{
	}

	protected bool HasPermissions(params string[] permissions)
	{
		return true;
	}

	public void ShowError(string mess, string title = "")
	{
		MessageBox.Show(mess, (title == "") ? Res_Warning.ErrorTitle : title, MessageBoxButtons.OK, MessageBoxIcon.Hand);
	}

	public void ShowMessage(string message)
	{
		MessageBox.Show(message, Text, MessageBoxButtons.OK);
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
		base.SuspendLayout();
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
		base.ClientSize = new System.Drawing.Size(284, 261);
		base.Name = "FormCore";
		this.Text = "FormCore";
		base.Font = new System.Drawing.Font("Microsoft Sans Serif", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		base.Resizable = true;
		UIStyles.GlobalFont	 = true;
		UIStyles.GlobalFontName = "Microsoft Sans Serif";
        base.ResumeLayout(false);
		UIStyles.CultureInfo = CultureInfos.en_US;
		

    }

	void IForm.Show()
	{
		Show();
	}
}
