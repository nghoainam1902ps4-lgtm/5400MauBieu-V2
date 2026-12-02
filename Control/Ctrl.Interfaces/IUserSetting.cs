namespace Controls.Interfaces;

public interface IUserSetting
{
	string DocsPath { get; set; }

	string Key { get; set; }

	string ClientId { get; set; }

	bool ShowAgreementForm { get; set; }

	int CheckUpdateTimer { get; set; }

	void ChangeDocsPath(string path);

	void SaveKey(string clientId, string key);

	void UpdateShowAgreementForm(bool value);

	void UpdateCheckUpdateTimer(int timer);
}
