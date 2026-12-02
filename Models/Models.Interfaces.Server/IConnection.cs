namespace Models.Interfaces.Server;

public interface IConnection
{
	string SqliteName { get; }

	string GetSqliteCon();
}
