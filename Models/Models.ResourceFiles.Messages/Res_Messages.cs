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
public class Res_Messages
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
				resourceMan = new ResourceManager("Models.ResourceFiles.Messages.Res_Messages", typeof(Res_Messages).Assembly);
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

	public static string APCEnterNeedUpdate => ResourceManager.GetString("APCEnterNeedUpdate", resourceCulture);

	public static string AssetTotalCount => ResourceManager.GetString("AssetTotalCount", resourceCulture);

	public static string Complete => ResourceManager.GetString("Complete", resourceCulture);

	public static string DeleteSuccess => ResourceManager.GetString("DeleteSuccess", resourceCulture);

	public static string LoadMenuSuccess => ResourceManager.GetString("LoadMenuSuccess", resourceCulture);

	public static string NoData => ResourceManager.GetString("NoData", resourceCulture);

	public static string NoDataSelected => ResourceManager.GetString("NoDataSelected", resourceCulture);

	public static string NotFound => ResourceManager.GetString("NotFound", resourceCulture);

	public static string SaveClient => ResourceManager.GetString("SaveClient", resourceCulture);

	public static string TabSelected => ResourceManager.GetString("TabSelected", resourceCulture);

	public static string Total => ResourceManager.GetString("Total", resourceCulture);

	public static string UpdateSuccess => ResourceManager.GetString("UpdateSuccess", resourceCulture);

	internal Res_Messages()
	{
	}
}
