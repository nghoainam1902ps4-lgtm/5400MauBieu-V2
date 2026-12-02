using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Globalization;
using System.Resources;
using System.Runtime.CompilerServices;

namespace Models.ResourceFiles.Main;

[GeneratedCode("System.Resources.Tools.StronglyTypedResourceBuilder", "17.0.0.0")]
[DebuggerNonUserCode]
[CompilerGenerated]
public class MainRes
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
				resourceMan = new ResourceManager("Models.ResourceFiles.Main.MainRes", typeof(MainRes).Assembly);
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

	public static string APCFolderAppdata => ResourceManager.GetString("APCFolderAppdata", resourceCulture);

	public static string APCOldFiles => ResourceManager.GetString("APCOldFiles", resourceCulture);

	public static string MauBieuVersion => ResourceManager.GetString("MauBieuVersion", resourceCulture);

	public static string AppAndDataNotEqual => ResourceManager.GetString("AppAndDataNotEqual", resourceCulture);

	public static string AppInfoNotFound => ResourceManager.GetString("AppInfoNotFound", resourceCulture);

	public static string AppSetting_AppTitle => ResourceManager.GetString("AppSetting_AppTitle", resourceCulture);

	public static string AppSetting_AutoUpdate => ResourceManager.GetString("AppSetting_AutoUpdate", resourceCulture);

	public static string AppSetting_ChatConfig => ResourceManager.GetString("AppSetting_ChatConfig", resourceCulture);

	public static string AppSetting_CheckUpdateInternal => ResourceManager.GetString("AppSetting_CheckUpdateInternal", resourceCulture);

	public static string AppSetting_CheckUpdateTimer => ResourceManager.GetString("AppSetting_CheckUpdateTimer", resourceCulture);

	public static string AppSetting_HideMenuSync => ResourceManager.GetString("AppSetting_HideMenuSync", resourceCulture);

	public static string AppSetting_IsAutoPrint => ResourceManager.GetString("AppSetting_IsAutoPrint", resourceCulture);

	public static string AppSetting_IsSetupFileName => ResourceManager.GetString("AppSetting_IsSetupFileName", resourceCulture);

	public static string AppSetting_LastAccess => ResourceManager.GetString("AppSetting_LastAccess", resourceCulture);

	public static string AppSetting_LinkUpdate => ResourceManager.GetString("AppSetting_LinkUpdate", resourceCulture);

	public static string AppSetting_NumberOfOpenApp => ResourceManager.GetString("AppSetting_NumberOfOpenApp", resourceCulture);

	public static string AppSetting_PrinterListConfig => ResourceManager.GetString("AppSetting_PrinterListConfig", resourceCulture);

	public static string AppSetting_ProfileSize => ResourceManager.GetString("AppSetting_ProfileSize", resourceCulture);

	public static string AppSetting_ReadTextSpecial => ResourceManager.GetString("AppSetting_ReadTextSpecial", resourceCulture);

	public static string AppSetting_ReadTextSpecial1 => ResourceManager.GetString("AppSetting_ReadTextSpecial1", resourceCulture);

	public static string AppSetting_SetupFileName => ResourceManager.GetString("AppSetting_SetupFileName", resourceCulture);

	public static string AppSetting_ShowAgreementForm => ResourceManager.GetString("AppSetting_ShowAgreementForm", resourceCulture);

	public static string AppSetting_ShowTab => ResourceManager.GetString("AppSetting_ShowTab", resourceCulture);

	public static string AppSetting_SiteIdSelected => ResourceManager.GetString("AppSetting_SiteIdSelected", resourceCulture);

	public static string AppSetting_TimeForClean => ResourceManager.GetString("AppSetting_TimeForClean", resourceCulture);

	public static string AppSetting_UpdateTime => ResourceManager.GetString("AppSetting_UpdateTime", resourceCulture);

	public static string BackupSuccess => ResourceManager.GetString("BackupSuccess", resourceCulture);

	public static string BranchImportSuccess => ResourceManager.GetString("BranchImportSuccess", resourceCulture);

	public static string CantConnect => ResourceManager.GetString("CantConnect", resourceCulture);

	public static string CantOpenFile => ResourceManager.GetString("CantOpenFile", resourceCulture);

	public static string ChatTemplate => ResourceManager.GetString("ChatTemplate", resourceCulture);

	public static string ConfirmDelete => ResourceManager.GetString("ConfirmDelete", resourceCulture);

	public static string ConfirmImport => ResourceManager.GetString("ConfirmImport", resourceCulture);

	public static string ConnectSuccess => ResourceManager.GetString("ConnectSuccess", resourceCulture);

	public static string DataNull => ResourceManager.GetString("DataNull", resourceCulture);

	public static string ErrorTime => ResourceManager.GetString("ErrorTime", resourceCulture);

	public static string FileNotFound => ResourceManager.GetString("FileNotFound", resourceCulture);

	public static string FolderNotExists => ResourceManager.GetString("FolderNotExists", resourceCulture);

	public static string FolderNotNull => ResourceManager.GetString("FolderNotNull", resourceCulture);

	public static string FolerNotFound => ResourceManager.GetString("FolerNotFound", resourceCulture);

	public static string ImportNotSuccess => ResourceManager.GetString("ImportNotSuccess", resourceCulture);

	public static string ImportSuccess => ResourceManager.GetString("ImportSuccess", resourceCulture);

	public static string InValid => ResourceManager.GetString("InValid", resourceCulture);

	public static string InvalidKey => ResourceManager.GetString("InvalidKey", resourceCulture);

	public static string InvalidKeyTime => ResourceManager.GetString("InvalidKeyTime", resourceCulture);

	public static string JsonNameAppdata => ResourceManager.GetString("JsonNameAppdata", resourceCulture);

	public static string KeyExpired => ResourceManager.GetString("KeyExpired", resourceCulture);

	public static string KeyNotFound => ResourceManager.GetString("KeyNotFound", resourceCulture);

	public static string NeedRestart => ResourceManager.GetString("NeedRestart", resourceCulture);

	public static string NoteImportSuccess => ResourceManager.GetString("NoteImportSuccess", resourceCulture);

	public static string NotFoundFolder => ResourceManager.GetString("NotFoundFolder", resourceCulture);

	public static string Processing => ResourceManager.GetString("Processing", resourceCulture);

	public static string ProfileImportSuccess => ResourceManager.GetString("ProfileImportSuccess", resourceCulture);

	public static string RemainDays => ResourceManager.GetString("RemainDays", resourceCulture);

	public static string RemainDaysPopup => ResourceManager.GetString("RemainDaysPopup", resourceCulture);

	public static string RequireCheckbox => ResourceManager.GetString("RequireCheckbox", resourceCulture);

	public static string RequireSelectDataDelete => ResourceManager.GetString("RequireSelectDataDelete", resourceCulture);

	public static string RequireSelectFolder => ResourceManager.GetString("RequireSelectFolder", resourceCulture);

	public static string RequireVersion => ResourceManager.GetString("RequireVersion", resourceCulture);

	public static string StatusBarAppVersion => ResourceManager.GetString("StatusBarAppVersion", resourceCulture);

	public static string StatusBarDate => ResourceManager.GetString("StatusBarDate", resourceCulture);

	public static string StatusBarUser => ResourceManager.GetString("StatusBarUser", resourceCulture);

	public static string StopProcess => ResourceManager.GetString("StopProcess", resourceCulture);

	public static string UpdateQuestion => ResourceManager.GetString("UpdateQuestion", resourceCulture);

	public static string UpdateSettingSucess => ResourceManager.GetString("UpdateSettingSucess", resourceCulture);

	public static string UpdateSuccess => ResourceManager.GetString("UpdateSuccess", resourceCulture);

	public static string UploadFileSuccess => ResourceManager.GetString("UploadFileSuccess", resourceCulture);

	public static string ValidKey => ResourceManager.GetString("ValidKey", resourceCulture);

	internal MainRes()
	{
	}
}
