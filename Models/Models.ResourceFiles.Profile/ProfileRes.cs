using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Globalization;
using System.Resources;
using System.Runtime.CompilerServices;

namespace Models.ResourceFiles.Profile;

[GeneratedCode("System.Resources.Tools.StronglyTypedResourceBuilder", "17.0.0.0")]
[DebuggerNonUserCode]
[CompilerGenerated]
public class ProfileRes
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
				resourceMan = new ResourceManager("Models.ResourceFiles.Profile.ProfileRes", typeof(ProfileRes).Assembly);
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

	public static string AssetCount => ResourceManager.GetString("AssetCount", resourceCulture);

	public static string ClipboardEmpty => ResourceManager.GetString("ClipboardEmpty", resourceCulture);

	public static string ClipboardNotConfig => ResourceManager.GetString("ClipboardNotConfig", resourceCulture);

	public static string ConfirmCloseForm => ResourceManager.GetString("ConfirmCloseForm", resourceCulture);

	public static string ConfirmContinuesOpenButtonTemplate => ResourceManager.GetString("ConfirmContinuesOpenButtonTemplate", resourceCulture);

	public static string ConfirmDelete => ResourceManager.GetString("ConfirmDelete", resourceCulture);

	public static string ConfirmMoveFile => ResourceManager.GetString("ConfirmMoveFile", resourceCulture);

	public static string ConfirmSaveData => ResourceManager.GetString("ConfirmSaveData", resourceCulture);

	public static string ConvertPdfError => ResourceManager.GetString("ConvertPdfError", resourceCulture);

	public static string CopyAnoderPerson => ResourceManager.GetString("CopyAnoderPerson", resourceCulture);

	public static string CopyFormSearch => ResourceManager.GetString("CopyFormSearch", resourceCulture);

	public static string CopyProfile => ResourceManager.GetString("CopyProfile", resourceCulture);

	public static string Delete_Client => ResourceManager.GetString("Delete_Client", resourceCulture);

	public static string DocumentNotFound => ResourceManager.GetString("DocumentNotFound", resourceCulture);

	public static string Export_MustSave => ResourceManager.GetString("Export_MustSave", resourceCulture);

	public static string FileNameInvalid => ResourceManager.GetString("FileNameInvalid", resourceCulture);

	public static string FileNotFound => ResourceManager.GetString("FileNotFound", resourceCulture);

	public static string MustFileToMove => ResourceManager.GetString("MustFileToMove", resourceCulture);

	public static string MustSelectFile => ResourceManager.GetString("MustSelectFile", resourceCulture);

	public static string MustSelectFileDelete => ResourceManager.GetString("MustSelectFileDelete", resourceCulture);

	public static string NotSelected => ResourceManager.GetString("NotSelected", resourceCulture);

	public static string Search_NoColumn => ResourceManager.GetString("Search_NoColumn", resourceCulture);

	public static string SearchValueLength => ResourceManager.GetString("SearchValueLength", resourceCulture);

	public static string SearchValueRequired => ResourceManager.GetString("SearchValueRequired", resourceCulture);

	public static string TotalName => ResourceManager.GetString("TotalName", resourceCulture);

	public static string TotalNameString => ResourceManager.GetString("TotalNameString", resourceCulture);

	public static string TypeAssetRequire => ResourceManager.GetString("TypeAssetRequire", resourceCulture);

	internal ProfileRes()
	{
	}
}
