using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Globalization;
using System.Resources;
using System.Runtime.CompilerServices;

namespace Models.ResourceFiles.FileManager;

[GeneratedCode("System.Resources.Tools.StronglyTypedResourceBuilder", "17.0.0.0")]
[DebuggerNonUserCode]
[CompilerGenerated]
public class FileManagerRes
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
				resourceMan = new ResourceManager("Models.ResourceFiles.FileManager.FileManagerRes", typeof(FileManagerRes).Assembly);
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

	public static string CantOverWrite => ResourceManager.GetString("CantOverWrite", resourceCulture);

	public static string DeleteFiles => ResourceManager.GetString("DeleteFiles", resourceCulture);

	public static string DeleteFolder => ResourceManager.GetString("DeleteFolder", resourceCulture);

	public static string DeleteFolderNotFound => ResourceManager.GetString("DeleteFolderNotFound", resourceCulture);

	public static string EditFolderNotFound => ResourceManager.GetString("EditFolderNotFound", resourceCulture);

	public static string FileError => ResourceManager.GetString("FileError", resourceCulture);

	public static string FileOpening => ResourceManager.GetString("FileOpening", resourceCulture);

	public static string FindIn => ResourceManager.GetString("FindIn", resourceCulture);

	public static string KeySearchLengthInvalid => ResourceManager.GetString("KeySearchLengthInvalid", resourceCulture);

	public static string NoFileSelected => ResourceManager.GetString("NoFileSelected", resourceCulture);

	public static string NoFolderSelected => ResourceManager.GetString("NoFolderSelected", resourceCulture);

	public static string NoHasFile => ResourceManager.GetString("NoHasFile", resourceCulture);

	public static string NotFileClean => ResourceManager.GetString("NotFileClean", resourceCulture);

	public static string NotFoundTheFile => ResourceManager.GetString("NotFoundTheFile", resourceCulture);

	internal FileManagerRes()
	{
	}
}
