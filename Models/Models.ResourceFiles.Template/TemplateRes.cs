using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Globalization;
using System.Resources;
using System.Runtime.CompilerServices;

namespace Models.ResourceFiles.Template;

[GeneratedCode("System.Resources.Tools.StronglyTypedResourceBuilder", "17.0.0.0")]
[DebuggerNonUserCode]
[CompilerGenerated]
public class TemplateRes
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
				resourceMan = new ResourceManager("Models.ResourceFiles.Template.TemplateRes", typeof(TemplateRes).Assembly);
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

	public static string CantCopyToImportFolder => ResourceManager.GetString("CantCopyToImportFolder", resourceCulture);

	public static string CantNotEditContentFile => ResourceManager.GetString("CantNotEditContentFile", resourceCulture);

	public static string CantSaveMaxLength => ResourceManager.GetString("CantSaveMaxLength", resourceCulture);

	public static string ConfirmDeleteGroupExportExcel => ResourceManager.GetString("ConfirmDeleteGroupExportExcel", resourceCulture);

	public static string CopyAssetAttributeTotal => ResourceManager.GetString("CopyAssetAttributeTotal", resourceCulture);

	public static string CopyAssetNoAttribute => ResourceManager.GetString("CopyAssetNoAttribute", resourceCulture);

	public static string CopyFolderSuccess => ResourceManager.GetString("CopyFolderSuccess", resourceCulture);

	public static string ExportApcError => ResourceManager.GetString("ExportApcError", resourceCulture);

	public static string ExportDomError => ResourceManager.GetString("ExportDomError", resourceCulture);

	public static string FileError => ResourceManager.GetString("FileError", resourceCulture);

	public static string FileError2 => ResourceManager.GetString("FileError2", resourceCulture);

	public static string FileOpening => ResourceManager.GetString("FileOpening", resourceCulture);

	public static string ImportFolderNotFound => ResourceManager.GetString("ImportFolderNotFound", resourceCulture);

	public static string NameGroupRequire => ResourceManager.GetString("NameGroupRequire", resourceCulture);

	public static string NoHasFile => ResourceManager.GetString("NoHasFile", resourceCulture);

	public static string NoItemSelected => ResourceManager.GetString("NoItemSelected", resourceCulture);

	public static string NotFoundNewProperties => ResourceManager.GetString("NotFoundNewProperties", resourceCulture);

	public static string NotFoundTheFile => ResourceManager.GetString("NotFoundTheFile", resourceCulture);

	public static string NotFoundTheFile2 => ResourceManager.GetString("NotFoundTheFile2", resourceCulture);

	public static string NotSeletedFolder => ResourceManager.GetString("NotSeletedFolder", resourceCulture);

	public static string PropertiesNameRequired => ResourceManager.GetString("PropertiesNameRequired", resourceCulture);

	public static string TemplateAssetCategoryRequired => ResourceManager.GetString("TemplateAssetCategoryRequired", resourceCulture);

	public static string TemplateCategoryRequired => ResourceManager.GetString("TemplateCategoryRequired", resourceCulture);

	public static string TemplateFolderExists => ResourceManager.GetString("TemplateFolderExists", resourceCulture);

	public static string TemplateFolderRequired => ResourceManager.GetString("TemplateFolderRequired", resourceCulture);

	public static string TotalName => ResourceManager.GetString("TotalName", resourceCulture);

	public static string TotalNameString => ResourceManager.GetString("TotalNameString", resourceCulture);

	internal TemplateRes()
	{
	}
}
