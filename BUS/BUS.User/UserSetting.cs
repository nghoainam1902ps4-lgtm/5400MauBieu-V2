using System;
using System.IO;
using Controls.Interfaces;
using Models.Helpers;

namespace BUS.User;

public class UserSetting : IUserSetting
{
	private static IUserSetting _userSetting;

	public string DocsPath { get; set; }

	public string UpdateFolderPath { get; set; }

	public string Key { get; set; }

	public string ClientId { get; set; }

	public bool ReadAgreement { get; set; }

	public bool ShowAgreementForm { get; set; }

	public int CheckUpdateTimer { get; set; }

	public UserSetting()
	{
		CheckUpdateTimer = 3600000;
		ShowAgreementForm = true;
	}

	public static IUserSetting Init()
	{
		if (_userSetting == null)
		{
			_userSetting = GetUserSetting();
			if (_userSetting == null)
			{
				_userSetting = new UserSetting();
			}
		}
		return _userSetting;
	}

	public void ChangeDocsPath(string path)
	{
		_userSetting.DocsPath = path;
		UpdateUserSetting(_userSetting);
	}

	public void SaveKey(string clientId, string key)
	{
		_userSetting.Key = key;
		_userSetting.ClientId = clientId;
		UpdateUserSetting(_userSetting);
	}

	private static void UpdateUserSetting(IUserSetting setting)
	{
		using StreamWriter streamWriter = new StreamWriter(new FileInfo(GetFilePath()).FullName, append: false);
		streamWriter.Write(JsonHelper.Serialize(setting));
	}

	private static IUserSetting GetUserSetting()
	{
		FileInfo fileInfo = new FileInfo(GetFilePath());
		if (fileInfo.Exists)
		{
			using StreamReader streamReader = new StreamReader(fileInfo.FullName);
			string text = streamReader.ReadToEnd();
			if (!string.IsNullOrEmpty(text))
			{
				return JsonHelper.Deserialize<UserSetting>(text);
			}
		}
		return null;
	}

	private static string GetFilePath()
	{
		DirectoryInfo directoryInfo = new DirectoryInfo(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData) + "\\APC");
		if (!directoryInfo.Exists)
		{
			directoryInfo.Create();
		}
		return directoryInfo.FullName + "\\info.maubieu";
	}

	public void UpdateShowAgreementForm(bool value)
	{
		_userSetting.ShowAgreementForm = value;
		UpdateUserSetting(_userSetting);
	}

	public void UpdateCheckUpdateTimer(int timer)
	{
		_userSetting.CheckUpdateTimer = timer;
		UpdateUserSetting(_userSetting);
	}
}
