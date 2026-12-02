using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Globalization;
using System.Resources;
using System.Runtime.CompilerServices;

namespace Models.ResourceFiles.User;

[GeneratedCode("System.Resources.Tools.StronglyTypedResourceBuilder", "17.0.0.0")]
[DebuggerNonUserCode]
[CompilerGenerated]
public class UserRes
{
	private static ResourceManager resourceMan;

	private static CultureInfo resourceCulture;

	[EditorBrowsable(EditorBrowsableState.Advanced)]
	public static ResourceManager ResourceManager
	{
		get
		{
			if (resourceMan == null)
			{
				resourceMan = new ResourceManager("Models.ResourceFiles.User.UserRes", typeof(UserRes).Assembly);
			}
			return resourceMan;
		}
	}

	[EditorBrowsable(EditorBrowsableState.Advanced)]
	public static CultureInfo Culture
	{
		get
		{
			return resourceCulture;
		}
		set
		{
			resourceCulture = value;
		}
	}

	public static string AppMode_Offline => ResourceManager.GetString("AppMode_Offline", resourceCulture);

	public static string AppMode_Online => ResourceManager.GetString("AppMode_Online", resourceCulture);

	public static string BigFileError => ResourceManager.GetString("BigFileError", resourceCulture);

	public static string CantAddUser => ResourceManager.GetString("CantAddUser", resourceCulture);

	public static string CantChangeAdminName => ResourceManager.GetString("CantChangeAdminName", resourceCulture);

	public static string CantChangeAdminRoleName => ResourceManager.GetString("CantChangeAdminRoleName", resourceCulture);

	public static string CantDeleteAdmin => ResourceManager.GetString("CantDeleteAdmin", resourceCulture);

	public static string CantDeleteAdminRole => ResourceManager.GetString("CantDeleteAdminRole", resourceCulture);

	public static Bitmap DefaultUser => (Bitmap)ResourceManager.GetObject("DefaultUser", resourceCulture);

	public static string DeleteUserConfirm => ResourceManager.GetString("DeleteUserConfirm", resourceCulture);

	public static string IncorrectCurrentPassword => ResourceManager.GetString("IncorrectCurrentPassword", resourceCulture);

	public static string NoUserSelected => ResourceManager.GetString("NoUserSelected", resourceCulture);

	public static string ResetPassword => ResourceManager.GetString("ResetPassword", resourceCulture);

	public static string ResetPasswordMustAdmin => ResourceManager.GetString("ResetPasswordMustAdmin", resourceCulture);

	public static string SaveSuccess => ResourceManager.GetString("SaveSuccess", resourceCulture);

	public static string UserExisted => ResourceManager.GetString("UserExisted", resourceCulture);

	public static string UserLocked => ResourceManager.GetString("UserLocked", resourceCulture);

	internal UserRes()
	{
	}
}
