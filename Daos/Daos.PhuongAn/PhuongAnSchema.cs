using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Daos.PhuongAn;

// Bảng của tính năng Phương án/Dự án. Gọi từ UpdateRepository.UpdateColumnsAndTables (chạy khi đổi phiên bản)
// và từ PhuongAnRepository lần đầu mở DB, để DB chưa migrate vẫn dùng được ngay.
public static class PhuongAnSchema
{
	private static readonly HashSet<string> Ensured = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

	private static readonly object Sync = new object();

	public static void Ensure(IDbConnection db, string connectionKey)
	{
		lock (Sync)
		{
			if (Ensured.Contains(connectionKey ?? string.Empty))
			{
				return;
			}
			Ensure(db);
			Ensured.Add(connectionKey ?? string.Empty);
		}
	}

	// Phương án của hồ sơ chứa số liệu khách hàng: xoá theo khi hồ sơ bị xoá.
	public static void DeleteOrphanInstances(IDbConnection db, IDbTransaction tran = null)
	{
		EnsureTables(db, tran);
		db.Execute("DELETE FROM [Client_PhuongAn] WHERE ClientId NOT IN (SELECT Id FROM [Client_ClientInfo])", null, tran, null, null);
	}

	// Hồ sơ vừa ghi xong các tab danh sách: phương án của tab không còn trong hồ sơ (tab đã xoá, hoặc tab mới
	// lập phương án rồi không lưu) xoá theo, không để số liệu khách hàng nằm lại mà không màn hình nào mở được.
	// Chỉ gọi khi lưu hồ sơ: lúc khác tab mới của hồ sơ đang mở có thể chưa được ghi.
	public static void DeleteOrphanTabInstances(IDbConnection db, IDbTransaction tran, Guid clientId)
	{
		EnsureTables(db, tran);
		db.Execute("DELETE FROM [Client_PhuongAn] WHERE ClientId = @p0 AND AssetId IS NOT NULL AND AssetId NOT IN (SELECT Id FROM [Client_Assets] WHERE ClientId = @p0)", new { p0 = clientId }, tran, null, null);
	}

	// Sắp xoá các tab danh sách do một người dùng tạo (khi xoá người dùng): xoá trước phương án của các tab đó.
	// Chỉ đúng các tab sắp xoá, không quét mọi tab mồ côi (tab mới của hồ sơ đang mở có thể chưa được ghi).
	public static void DeleteInstancesOfUserAssets(IDbConnection db, IDbTransaction tran, int siteId, Guid userId)
	{
		EnsureTables(db, tran);
		db.Execute("DELETE FROM [Client_PhuongAn] WHERE AssetId IN (SELECT Id FROM [Client_Assets] WHERE SiteId = @p0 AND CreatedBy = @p1)", new { p0 = siteId, p1 = userId }, tran, null, null);
	}

	// Hồ sơ được sao chép thành hồ sơ mới: sao chép kèm phương án. Phương án của tab danh sách đi theo tab mới
	// (assetMap: Id tab cũ -> Id tab mới); tab không có trong assetMap thì bỏ phương án của nó.
	public static void CopyInstances(IDbConnection db, IDbTransaction tran, Guid fromClientId, Guid toClientId, Guid userId, int siteId, IDictionary<Guid, Guid> assetMap = null)
	{
		EnsureTables(db, tran);
		foreach (InstanceKey row in db.Query<InstanceKey>("SELECT Id, AssetId FROM [Client_PhuongAn] WHERE ClientId = @p0", new { p0 = fromClientId }, tran, buffered: true, null, null).ToList())
		{
			Guid? asset = null;
			if (row.AssetId.HasValue)
			{
				if (assetMap == null || !assetMap.TryGetValue(row.AssetId.Value, out Guid mapped))
				{
					continue;
				}
				asset = mapped;
			}
			db.Execute("INSERT INTO [Client_PhuongAn] (Id, SiteId, ClientId, AssetId, TemplateId, Title, DefinitionSnapshot, TemplateRevision, Data, Result, IsActive, CreatedTime, UpdatedTime, CreatedBy) SELECT @newId, @site, @to, @asset, TemplateId, Title, DefinitionSnapshot, TemplateRevision, Data, Result, IsActive, @now, NULL, @user FROM [Client_PhuongAn] WHERE Id = @id",
				new { newId = Guid.NewGuid(), site = siteId, to = toClientId, asset, now = DateTime.Now, user = userId, id = row.Id }, tran, null, null);
		}
	}

	private sealed class InstanceKey
	{
		public Guid Id { get; set; }

		public Guid? AssetId { get; set; }
	}

	public static void Ensure(IDbConnection db)
	{
		EnsureTables(db, null);
	}

	private static void EnsureTables(IDbConnection db, IDbTransaction tran)
	{
		db.Execute(@"
CREATE TABLE IF NOT EXISTS [PA_Templates] (
  [Id] uniqueidentifier NOT NULL
, [SiteId] INTEGER NOT NULL
, [Code] TEXT(100) NULL
, [Title] TEXT(500) NULL
, [GroupName] TEXT(200) NULL
, [Description] TEXT(4000) NULL
, [Definition] TEXT NULL
, [SchemaVersion] INTEGER NOT NULL DEFAULT 1
, [Revision] INTEGER NOT NULL DEFAULT 1
, [Origin] INTEGER NOT NULL DEFAULT 0
, [IsShow] bit NOT NULL DEFAULT 1
, [Position] INTEGER NULL
, [CreatedTime] datetime NOT NULL
, [UpdatedTime] datetime NULL
, [CreatedBy] uniqueidentifier NOT NULL
, CONSTRAINT [PK_PA_Templates] PRIMARY KEY ([Id])
);
CREATE TABLE IF NOT EXISTS [PA_TemplateFolders] (
  [Id] uniqueidentifier NOT NULL
, [TemplateId] uniqueidentifier NOT NULL
, [FolderId] uniqueidentifier NOT NULL
, [Position] INTEGER NULL
, CONSTRAINT [PK_PA_TemplateFolders] PRIMARY KEY ([Id])
);
CREATE TABLE IF NOT EXISTS [Client_PhuongAn] (
  [Id] uniqueidentifier NOT NULL
, [SiteId] INTEGER NOT NULL
, [ClientId] uniqueidentifier NOT NULL
, [TemplateId] uniqueidentifier NOT NULL
, [Title] TEXT(500) NULL
, [DefinitionSnapshot] TEXT NULL
, [TemplateRevision] INTEGER NOT NULL DEFAULT 0
, [Data] TEXT NULL
, [Result] TEXT NULL
, [IsActive] bit NOT NULL DEFAULT 0
, [CreatedTime] datetime NOT NULL
, [UpdatedTime] datetime NULL
, [CreatedBy] uniqueidentifier NOT NULL
, CONSTRAINT [PK_Client_PhuongAn] PRIMARY KEY ([Id])
);
CREATE INDEX IF NOT EXISTS [IX_PA_TemplateFolders_TemplateId] ON [PA_TemplateFolders] (TemplateId);
CREATE INDEX IF NOT EXISTS [IX_PA_TemplateFolders_FolderId] ON [PA_TemplateFolders] (FolderId);
CREATE INDEX IF NOT EXISTS [IX_Client_PhuongAn_ClientId] ON [Client_PhuongAn] (ClientId);
CREATE INDEX IF NOT EXISTS [IX_Client_PhuongAn_TemplateId] ON [Client_PhuongAn] (TemplateId);
", null, tran, null, null);
		// Phương án theo tab danh sách (vd mỗi hợp đồng tín dụng một phương án): cột thêm sau, DB cũ tự bổ sung.
		if (!db.Query<string>("SELECT name FROM pragma_table_info('Client_PhuongAn')", null, tran, buffered: true, null, null).Any(n => string.Equals(n, "AssetId", StringComparison.OrdinalIgnoreCase)))
		{
			db.Execute("ALTER TABLE [Client_PhuongAn] ADD [AssetId] uniqueidentifier NULL", null, tran, null, null);
		}
		db.Execute("CREATE INDEX IF NOT EXISTS [IX_Client_PhuongAn_AssetId] ON [Client_PhuongAn] (AssetId)", null, tran, null, null);
	}
}
