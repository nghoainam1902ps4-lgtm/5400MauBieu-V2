using System;
using System.IO;
using Controls.Interfaces;
using Models.Helpers;

namespace BUS.Homes;

public class LocalSettingBusiness : ILocalSetting
{
	private static LocalSettingBusiness _settingBusiness;

	public DateTime BackupLastTime { get; set; }

	public static ILocalSetting Instance
	{
		get
		{
			if (_settingBusiness == null)
			{
				_settingBusiness = new LocalSettingBusiness();
				string path = PathHelper.MapPath("LocalSetting.5491");
				if (File.Exists(path))
				{
					using StreamReader streamReader = new StreamReader(path);
					string json = streamReader.ReadToEnd();
					try
					{
						LocalSettingBusiness localSettingBusiness = JsonHelper.Deserialize<LocalSettingBusiness>(json);
						if (localSettingBusiness != null)
						{
							_settingBusiness = localSettingBusiness;
						}
					}
					catch (Exception)
					{
					}
				}
			}
			return _settingBusiness;
		}
	}

	public string GetBackupFolder()
	{
		return PathHelper.MapPath("Backup");
	}

	public void Save()
	{
		using StreamWriter streamWriter = new StreamWriter(PathHelper.MapPath("LocalSetting.5491"));
		string value = JsonHelper.Serialize(this);
		streamWriter.Write(value);
	}

	public DateTime GetBackupLastTime()
	{
		return BackupLastTime;
	}

	public void UpdateBackupLastTime(DateTime time)
	{
		BackupLastTime = time;
		Save();
	}
}
