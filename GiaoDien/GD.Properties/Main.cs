using System.CodeDom.Compiler;
using System.Configuration;
using System.Diagnostics;
using System.Runtime.CompilerServices;

namespace GD.Properties;

[CompilerGenerated]
[GeneratedCode("Microsoft.VisualStudio.Editors.SettingsDesigner.SettingsSingleFileGenerator", "17.4.0.0")]
internal sealed class Main : ApplicationSettingsBase
{
	private static Main defaultInstance = (Main)SettingsBase.Synchronized(new Main());

	public static Main Default => defaultInstance;

	[UserScopedSetting]
	[DebuggerNonUserCode]
	[DefaultSettingValue("False")]
	public bool HideRemainWarning
	{
		get
		{
			return (bool)this["HideRemainWarning"];
		}
		set
		{
			this["HideRemainWarning"] = value;
		}
	}

	[UserScopedSetting]
	[DebuggerNonUserCode]
	[DefaultSettingValue("True")]
	public bool AutoBackupTemp
	{
		get
		{
			return (bool)this["AutoBackupTemp"];
		}
		set
		{
			this["AutoBackupTemp"] = value;
		}
	}

	[UserScopedSetting]
	[DebuggerNonUserCode]
	[DefaultSettingValue("True")]
	public bool ShowChatPopup
	{
		get
		{
			return (bool)this["ShowChatPopup"];
		}
		set
		{
			this["ShowChatPopup"] = value;
		}
	}

	[UserScopedSetting]
	[DebuggerNonUserCode]
	[DefaultSettingValue("False")]
	public bool AutoConnectWebcam
	{
		get
		{
			return (bool)this["AutoConnectWebcam"];
		}
		set
		{
			this["AutoConnectWebcam"] = value;
		}
	}
}
