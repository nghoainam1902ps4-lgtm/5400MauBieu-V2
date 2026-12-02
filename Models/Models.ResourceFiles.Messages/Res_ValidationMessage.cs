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
public class Res_ValidationMessage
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
				resourceMan = new ResourceManager("Models.ResourceFiles.Messages.Res_ValidationMessage", typeof(Res_ValidationMessage).Assembly);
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

	public static string InvalidInfo => ResourceManager.GetString("InvalidInfo", resourceCulture);

	public static string MustBeNumber => ResourceManager.GetString("MustBeNumber", resourceCulture);

	public static string MustBeUniqueInfo => ResourceManager.GetString("MustBeUniqueInfo", resourceCulture);

	public static string MustEnterClientFirst => ResourceManager.GetString("MustEnterClientFirst", resourceCulture);

	public static string MustNotEmpty => ResourceManager.GetString("MustNotEmpty", resourceCulture);

	public static string MustUnique => ResourceManager.GetString("MustUnique", resourceCulture);

	public static string NotFoundData => ResourceManager.GetString("NotFoundData", resourceCulture);

	internal Res_ValidationMessage()
	{
	}
}
