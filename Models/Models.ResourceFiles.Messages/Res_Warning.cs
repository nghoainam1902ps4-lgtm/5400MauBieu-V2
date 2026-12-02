using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Globalization;
using System.Resources;
using System.Runtime.CompilerServices;

namespace Models.ResourceFiles.Messages;

[GeneratedCode("System.Resources.Tools.StronglyTypedResourceBuilder", "17.0.0.0")]
[DebuggerNonUserCode]
[CompilerGenerated]
public class Res_Warning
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
				resourceMan = new ResourceManager("Models.ResourceFiles.Messages.Res_Warning", typeof(Res_Warning).Assembly);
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

	public static string AssetCategory_NeedSelectOne => ResourceManager.GetString("AssetCategory_NeedSelectOne", resourceCulture);

	public static string AssetType_CanDeleteAll => ResourceManager.GetString("AssetType_CanDeleteAll", resourceCulture);

	public static string AssetType_DeleteWillChange => ResourceManager.GetString("AssetType_DeleteWillChange", resourceCulture);

	public static string AssetType_NeedSave => ResourceManager.GetString("AssetType_NeedSave", resourceCulture);

	public static string AssetType_NoAsset => ResourceManager.GetString("AssetType_NoAsset", resourceCulture);

	public static string ConfirmExit => ResourceManager.GetString("ConfirmExit", resourceCulture);

	public static string ConfirmTitle => ResourceManager.GetString("ConfirmTitle", resourceCulture);

	public static string DeleteMessage => ResourceManager.GetString("DeleteMessage", resourceCulture);

	public static string DeleteMessageItems => ResourceManager.GetString("DeleteMessageItems", resourceCulture);

	public static string DeleteMessageTheField => ResourceManager.GetString("DeleteMessageTheField", resourceCulture);

	public static string DeleteTitle => ResourceManager.GetString("DeleteTitle", resourceCulture);

	public static string DocGuid_NotExistsFolder => ResourceManager.GetString("DocGuid_NotExistsFolder", resourceCulture);

	public static string DocGuide_NoSelected => ResourceManager.GetString("DocGuide_NoSelected", resourceCulture);

	public static string ErrorTitle => ResourceManager.GetString("ErrorTitle", resourceCulture);

	public static string SystemError => ResourceManager.GetString("SystemError", resourceCulture);

	internal Res_Warning()
	{
	}
}
