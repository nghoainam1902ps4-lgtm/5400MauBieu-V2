using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Globalization;
using System.Resources;
using System.Runtime.CompilerServices;

namespace Models.ResourceFiles.Update;

[GeneratedCode("System.Resources.Tools.StronglyTypedResourceBuilder", "17.0.0.0")]
[DebuggerNonUserCode]
[CompilerGenerated]
public class UpdateRes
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
				resourceMan = new ResourceManager("Models.ResourceFiles.Update.UpdateRes", typeof(UpdateRes).Assembly);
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

	public static string App_LastUpdateTime => ResourceManager.GetString("App_LastUpdateTime", resourceCulture);

	public static string CantConnectUpdate => ResourceManager.GetString("CantConnectUpdate", resourceCulture);

	public static string CantDeleteUpdateFolder => ResourceManager.GetString("CantDeleteUpdateFolder", resourceCulture);

	public static string ConfirmImport => ResourceManager.GetString("ConfirmImport", resourceCulture);

	public static string CreateUpdateConfirm => ResourceManager.GetString("CreateUpdateConfirm", resourceCulture);

	public static string CreateUpdateSuccess => ResourceManager.GetString("CreateUpdateSuccess", resourceCulture);

	public static string CurrentIsLastest => ResourceManager.GetString("CurrentIsLastest", resourceCulture);

	public static string CurrentVersion => ResourceManager.GetString("CurrentVersion", resourceCulture);

	public static string DeleteAll => ResourceManager.GetString("DeleteAll", resourceCulture);

	public static string DeleteComplete => ResourceManager.GetString("DeleteComplete", resourceCulture);

	public static string InternalUpdateFound => ResourceManager.GetString("InternalUpdateFound", resourceCulture);

	public static string InvalidTime => ResourceManager.GetString("InvalidTime", resourceCulture);

	public static string NeedUpdateFolderPath => ResourceManager.GetString("NeedUpdateFolderPath", resourceCulture);

	public static string NewVersion => ResourceManager.GetString("NewVersion", resourceCulture);

	public static string NotFoundUpdateFolder => ResourceManager.GetString("NotFoundUpdateFolder", resourceCulture);

	public static string RequireRestart => ResourceManager.GetString("RequireRestart", resourceCulture);

	public static string UpdateAppSuccess => ResourceManager.GetString("UpdateAppSuccess", resourceCulture);

	public static string UpdateBranch => ResourceManager.GetString("UpdateBranch", resourceCulture);

	public static string UpdateClipboard => ResourceManager.GetString("UpdateClipboard", resourceCulture);

	public static string UpdateContentRequire => ResourceManager.GetString("UpdateContentRequire", resourceCulture);

	public static string UpdateDeny => ResourceManager.GetString("UpdateDeny", resourceCulture);

	public static string UpdateFolderAndDoc => ResourceManager.GetString("UpdateFolderAndDoc", resourceCulture);

	public static string UpdateGeneral => ResourceManager.GetString("UpdateGeneral", resourceCulture);

	public static string UpdateImExport => ResourceManager.GetString("UpdateImExport", resourceCulture);

	public static string UpdateInternalSuccess => ResourceManager.GetString("UpdateInternalSuccess", resourceCulture);

	public static string UpdatePersonal => ResourceManager.GetString("UpdatePersonal", resourceCulture);

	public static string UpdateQRCode => ResourceManager.GetString("UpdateQRCode", resourceCulture);

	public static string UpdatePhuongAn => ResourceManager.GetString("UpdatePhuongAn", resourceCulture);

	public static string UpdateReport => ResourceManager.GetString("UpdateReport", resourceCulture);

	public static string UpdateSuccess => ResourceManager.GetString("UpdateSuccess", resourceCulture);

	public static string UpdateToEnterConfirm => ResourceManager.GetString("UpdateToEnterConfirm", resourceCulture);

	public static string VersionInvalid => ResourceManager.GetString("VersionInvalid", resourceCulture);

	internal UpdateRes()
	{
	}
}
