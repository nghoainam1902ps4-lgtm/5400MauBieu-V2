using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Globalization;
using System.Resources;
using System.Runtime.CompilerServices;

namespace Models.ResourceFiles.Client;

[GeneratedCode("System.Resources.Tools.StronglyTypedResourceBuilder", "17.0.0.0")]
[DebuggerNonUserCode]
[CompilerGenerated]
public class ClientRes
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
				resourceMan = new ResourceManager("Models.ResourceFiles.Client.ClientRes", typeof(ClientRes).Assembly);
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

	public static string CheckConditionRequire => ResourceManager.GetString("CheckConditionRequire", resourceCulture);

	public static string ClientAttributeNotFound => ResourceManager.GetString("ClientAttributeNotFound", resourceCulture);

	public static string ConfirmDelete => ResourceManager.GetString("ConfirmDelete", resourceCulture);

	public static string ConfirmDeleteAssetAttribute => ResourceManager.GetString("ConfirmDeleteAssetAttribute", resourceCulture);

	public static string ConfirmDeleteClient => ResourceManager.GetString("ConfirmDeleteClient", resourceCulture);

	public static string ConfirmSaveChange => ResourceManager.GetString("ConfirmSaveChange", resourceCulture);

	public static string DeleteImprotCilentAttribute_Fail => ResourceManager.GetString("DeleteImprotCilentAttribute_Fail", resourceCulture);

	public static string ExportClient_Require => ResourceManager.GetString("ExportClient_Require", resourceCulture);

	public static string ExportClient_Success => ResourceManager.GetString("ExportClient_Success", resourceCulture);

	public static string ImportClient_NoData => ResourceManager.GetString("ImportClient_NoData", resourceCulture);

	public static string ImportClient_Nolumn => ResourceManager.GetString("ImportClient_Nolumn", resourceCulture);

	public static string ImportClient_NoSearch => ResourceManager.GetString("ImportClient_NoSearch", resourceCulture);

	public static string ImportClient_RemoveColumn => ResourceManager.GetString("ImportClient_RemoveColumn", resourceCulture);

	public static string ImportClientClickToChange => ResourceManager.GetString("ImportClientClickToChange", resourceCulture);

	public static string ImportClientConfirm => ResourceManager.GetString("ImportClientConfirm", resourceCulture);

	public static string ImportClientSuccess => ResourceManager.GetString("ImportClientSuccess", resourceCulture);

	public static string ImportNotImport => ResourceManager.GetString("ImportNotImport", resourceCulture);

	public static string MessClient_NotFoundAttributeImport => ResourceManager.GetString("MessClient_NotFoundAttributeImport", resourceCulture);

	public static string NoClient => ResourceManager.GetString("NoClient", resourceCulture);

	public static string NotFound_FileHelpClient => ResourceManager.GetString("NotFound_FileHelpClient", resourceCulture);

	public static string NotFoundClient => ResourceManager.GetString("NotFoundClient", resourceCulture);

	public static string ProccessWait => ResourceManager.GetString("ProccessWait", resourceCulture);

	public static string ReplaceAttributeConfirm => ResourceManager.GetString("ReplaceAttributeConfirm", resourceCulture);

	public static string ReplaceConfirm => ResourceManager.GetString("ReplaceConfirm", resourceCulture);

	public static string ReplaceRequire => ResourceManager.GetString("ReplaceRequire", resourceCulture);

	public static string ReplaceSuccess => ResourceManager.GetString("ReplaceSuccess", resourceCulture);

	public static string RequireData => ResourceManager.GetString("RequireData", resourceCulture);

	public static string RequireSameTitleDefault => ResourceManager.GetString("RequireSameTitleDefault", resourceCulture);

	public static string RequireSelectAttribute => ResourceManager.GetString("RequireSelectAttribute", resourceCulture);

	public static string RequireSelectFile => ResourceManager.GetString("RequireSelectFile", resourceCulture);

	public static string SearchValueLength => ResourceManager.GetString("SearchValueLength", resourceCulture);

	public static string SearchValueRequired => ResourceManager.GetString("SearchValueRequired", resourceCulture);

	public static string SelectGroupExportExcel => ResourceManager.GetString("SelectGroupExportExcel", resourceCulture);

	public static string TypeAssetCategoryRequire => ResourceManager.GetString("TypeAssetCategoryRequire", resourceCulture);

	public static string TypeNewTextRequire => ResourceManager.GetString("TypeNewTextRequire", resourceCulture);

	public static string TypeOldTextRequire => ResourceManager.GetString("TypeOldTextRequire", resourceCulture);

	public static string ValueBeUnique => ResourceManager.GetString("ValueBeUnique", resourceCulture);

	internal ClientRes()
	{
	}
}
