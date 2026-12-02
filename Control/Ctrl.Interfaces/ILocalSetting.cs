using System;

namespace Controls.Interfaces;

public interface ILocalSetting
{
	DateTime BackupLastTime { get; }

	string GetBackupFolder();

	void UpdateBackupLastTime(DateTime time);
}
