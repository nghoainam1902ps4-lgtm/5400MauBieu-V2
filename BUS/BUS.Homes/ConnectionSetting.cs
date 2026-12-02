using Models.Helpers;
using Models.Interfaces.Server;

namespace BUS.Homes;

public class ConnectionSetting : IConnection
{
	public string SqliteName => PathHelper.MapPath("Data\\DuLieu.db");

	public string GetSqliteCon()
	{
		return "Data Source=" + SqliteName + ";Version=3";
	}
}
