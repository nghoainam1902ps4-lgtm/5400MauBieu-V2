using System;
using System.Data;
using System.Data.SQLite;
using Models.Interfaces.Server;
using Models.Models.Core;

namespace Daos;

public abstract class BaseRepository
{
	private IConnection _connection;

	private static UserModel _user;

	private static volatile bool _isProcessing;

	protected static UserModel User
	{
		get
		{
			if (_user == null)
			{
				_user = new UserModel
				{
					SiteId = 0,
					Id = Guid.Parse("B62A28AB-01DB-48B0-A583-F47D1352241C")
				};
			}
			return _user;
		}
	}

	/// <summary>Cờ báo đang ghi đè dữ liệu hàng loạt (cập nhật/đồng bộ). Luôn đặt lại trong finally.</summary>
	protected static bool IsProcessing
	{
		get
		{
			return _isProcessing;
		}
		set
		{
			_isProcessing = value;
		}
	}

	protected BaseRepository(IConnection connection)
	{
		_connection = connection;
	}

	protected IDbConnection OpenDb()
	{
		SQLiteConnection sQLiteConnection = new SQLiteConnection(_connection.GetSqliteCon());
		sQLiteConnection.Open();
		return sQLiteConnection;
	}
}
