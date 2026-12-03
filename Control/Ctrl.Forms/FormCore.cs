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

	/// <summary>
	/// Chạy hàm trên UI thread. Dialog SunnyUI là Form nên không được tạo từ thread nền
	/// (MessageBox.Show cũ thì chịu được), vì vậy các helper hộp thoại đều đi qua đây.
	/// </summary>
	protected T InvokeOnUi<T>(Func<T> func)
	{
		if (InvokeRequired)
		{
			return (T)Invoke(func);
		}
		return func();
	}

	protected void InvokeOnUi(Action action)
	{
		InvokeOnUi(() =>
		{
			action();
			return true;
		});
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
		InvokeOnUi(() => this.ShowErrorDialog(string.IsNullOrEmpty(title) ? Res_Warning.ErrorTitle : title, mess, UIStyle.Red));
	}

	public void ShowMessage(string message)
	{
		InvokeOnUi(() => this.ShowInfoDialog(Text, message, UIStyle.Blue));
	}

	// Khi form tự scale theo DPI (125%...): scale bổ sung control nằm trong UIPanel/UIGroupBox
	// (WinForms bỏ qua vì SunnyUI đặt AutoScaleMode = None cho các container này). Ở 100% không chạy.
	// Bỏ qua lần scale lúc form còn trống (UIBaseForm tự scale theo font trong InitializeComponent của nó).
	private bool _sunnyContainersScaled;

	protected override void ScaleControl(SizeF factor, BoundsSpecified specified)
	{
		base.ScaleControl(factor, specified);
		if (!_sunnyContainersScaled && Controls.Count > 0 && (factor.Width != 1f || factor.Height != 1f) && !global::Controls.Helpers.DpiHelper.IsManualScaling)
		{
			_sunnyContainersScaled = true;
			global::Controls.Helpers.DpiHelper.ScaleInsideSunnyContainers(this, factor);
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
		base.SuspendLayout();
		// LƯU Ý cho form con: vì ở đây là None, form con PHẢI đặt AutoScaleMode = Dpi TRƯỚC rồi mới đặt
		// AutoScaleDimensions = new SizeF(96F, 96F). Đặt ngược thứ tự (kiểu designer sinh ra) thì
		// WinForms bỏ qua AutoScaleDimensions => form không scale theo DPI (ở 125% bị title bar che).
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
		base.ClientSize = new System.Drawing.Size(284, 261);
		base.Name = "FormCore";
		this.Text = "FormCore";
		base.Font = new System.Drawing.Font("Microsoft Sans Serif", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		base.Resizable = true;
		// PHẢI đặt lại font toàn cục mỗi lần tạo form (không chuyển sang static/chạy một lần):
		// form chính GD_Homes_Main cũng đặt GlobalFontName qua UIStyleManager (hiện cũng là
		// "Microsoft Sans Serif"); dòng dưới đảm bảo mọi form con luôn dùng font chung này.
		UIStyles.GlobalFont = true;
		UIStyles.GlobalFontName = "Microsoft Sans Serif";
		base.ResumeLayout(false);
		UIStyles.CultureInfo = CultureInfos.en_US;
		// SunnyUI không có sẵn tiếng Việt: ghi đè chữ trên nút của các hộp thoại (OK/Cancel).
		// Bộ chuỗi en_US là một instance dùng chung nên gán ở đây áp dụng cho mọi dialog SunnyUI.
		UIStyles.CurrentResources.OK = "Đồng ý";
		UIStyles.CurrentResources.Cancel = "Hủy";
	}

	void IForm.Show()
	{
		Show();
	}
}
