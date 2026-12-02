namespace Models.Interfaces.Server;

public interface IServerSetting
{
	int Port { get; set; }

	string ServerAddress { get; set; }

	string DatabaseName { get; set; }

	int Method { get; set; }

	string UserName { get; set; }

	string Password { get; set; }

	string ServerVersion { get; set; }

	bool AutoStart { get; set; }

	void Save();
}
