using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SQLite;
using System.IO;
using System.Linq;
using System.Reflection;
using Dapper;
using Dapper.Contrib.Extensions;
using Models.Entities;
using Models.Enums;
using Models.Extensions;
using Models.Helpers;
using Models.Interfaces.Core;
using Models.Interfaces.Server;
using Models.Interfaces.Update;
using Models.Models.Core;
using Models.Models.Update;
using Models.ResourceFiles.Main;
using Models.ResourceFiles.Messages;
using Models.ResourceFiles.Update;

namespace Daos.CapNhat;

public class UpdateRepository : BaseRepository, IUpdateRepository, IClientSearchSetupRepo
{
	private class SearchCustomerAttribute
	{
		public Guid AttributeId { get; set; }

		public string Title { get; set; }
	}

	private IConnection _connection;

	public UpdateRepository(IConnection connection)
		: base(connection)
	{
		_connection = connection;
	}

	public ResponseModel<CheckingUpdateModel> CheckUpdate(UserModel user)
	{
		ResponseModel<CheckingUpdateModel> responseModel = new ResponseModel<CheckingUpdateModel>();
		if (BaseRepository.IsProcessing)
		{
			responseModel.Status = Status.Existed;
			responseModel.Message = "Có một luồng khác đang thực thi dữ liệu, câu lệnh tạm hoãn thực thi!";
			return responseModel;
		}
		using (IDbConnection cnn = OpenDb())
		{
			CheckingUpdateModel checkingUpdateModel = cnn.QueryFirstOrDefault<CheckingUpdateModel>("\r\n                select uv.Version as Version, uv.Note as Note\r\n                from Update_Versions uv\r\n                order by uv.Id desc\r\n                limit 1\r\n                ", user.SiteId, null, null, null);
			if (checkingUpdateModel != null)
			{
				responseModel.Status = Status.Success;
				responseModel.Data = checkingUpdateModel;
			}
			else
			{
				responseModel.Status = Status.NotFound;
				responseModel.Message = "Không tìm thấy thông tin phiên bản APC!";
			}
		}
		return responseModel;
	}

	public void ScriptUpdate(string appVersion = null)
	{
		try
		{
			BaseRepository.IsProcessing = true;
			using (IDbConnection db = OpenDb())
			{
				UpdateColumnsAndTables(db);
			}
			using (IDbConnection db2 = OpenDb())
			{
				UpdateDatabase(db2, appVersion);
			}
			BaseRepository.IsProcessing = false;
		}
		catch
		{
			BaseRepository.IsProcessing = false;
		}
	}

	public ResponseModel RunScript(UserModel user, string script)
	{
		ResponseModel responseModel = new ResponseModel();
		using IDbConnection cnn = OpenDb();
		try
		{
			cnn.Execute(script, null, null, null, null);
			responseModel.Status = Status.Success;
		}
		catch (Exception ex)
		{
			responseModel.Status = Status.Fail;
			responseModel.Message = ex.Message;
		}
		return responseModel;
	}

	public ResponseModel RunScript(UserModel user, string currentVersion, string typeName, string filePath)
	{
		ResponseModel responseModel = new ResponseModel();
		try
		{
			_ = Assembly.LoadFile(filePath).CreateInstance(typeName, ignoreCase: true) is IRunScript;
		}
		catch (Exception ex)
		{
			responseModel.Status = Status.Fail;
			responseModel.Message = ex.Message;
		}
		return responseModel;
	}

	public IEnumerable<RecentUpdateDocumentModel> GetRecentUpdateDocuments(UserModel user, DateTime lastTime)
	{
		using IDbConnection cnn = OpenDb();
		return cnn.Query<RecentUpdateDocumentModel>("\r\n                select td.FileId, td.Title, td.FileName, td.Title,\r\n                    IFNULL(td.UpdatedTime, td.CreatedTime) as UpdatedDate\r\n                from Template_Documents td\r\n                where UpdatedDate > @p0\r\n                order by UpdatedDate desc \r\n                --limit 100\r\n                 ", new
		{
			p0 = lastTime
		}, null, buffered: true, null, null);
	}

	public ResponseModel<ProcessUpdateModel> ProcessUpdate(UserModel user, Action<string> report)
	{
		ResponseModel<ProcessUpdateModel> responseModel = new ResponseModel<ProcessUpdateModel>
		{
			Data = new ProcessUpdateModel()
		};
		try
		{
			if (!File.Exists(_connection.SqliteName))
			{
				responseModel.Status = Status.Fail;
				responseModel.Message = "Không tìm thấy database!";
				return responseModel;
			}
			BaseRepository.IsProcessing = true;
			using (IDbConnection db = OpenDb())
			{
				UpdateColumnsAndTables(db);
			}
			using (IDbConnection db2 = OpenDb())
			{
				UpdateDatabase(db2);
			}
			AddSearchAttributeIfNotExists(user);
			responseModel.Status = Status.Success;
			BaseRepository.IsProcessing = false;
		}
		catch (Exception ex)
		{
			BaseRepository.IsProcessing = false;
			responseModel.Status = Status.Fail;
			responseModel.Message = ex.Message;
		}
		return responseModel;
	}

	public void UpdateColumnsAndTables(IDbConnection db)
	{
		IDbTransaction param = null;
		if (!HasTable(db, "Client_Import_Attributes"))
		{
			db.Execute("CREATE TABLE [Client_Import_Attributes] (\r\n                          [Id] uniqueidentifier NOT NULL\r\n                        , [SiteId] INTEGER  NOT NULL\r\n                        , [AttributeTitle] TEXT(4000)  NULL\r\n                        , [ColumnName] TEXT(4000)  NULL\r\n                        , [Position] INTEGER  NULL\r\n                        , [CreatedTime] datetime NOT NULL\r\n                        , [UpdatedTime] datetime NULL\r\n                        , [CreatedBy] uniqueidentifier NOT NULL\r\n                        , CONSTRAINT [PK_dbo.Client_Import_Attributes] PRIMARY KEY ([Id])\r\n                    );\r\n                ", param, null, null, null);
		}
		if (!HasTable(db, "Import_Excel_Templates"))
		{
			db.Execute("\r\n                    CREATE TABLE [Import_Excel_Templates] (\r\n                      [Id] uniqueidentifier NOT NULL\r\n                    , [SiteId] INTEGER NOT NULL\r\n                    , [Title] TEXT(4000) NULL\r\n                    , [FileId] TEXT(4000) NULL\r\n                    , [Position] INTEGER NULL\r\n                    , [CreatedTime] datetime NOT NULL\r\n                    , [UpdatedTime] datetime NULL\r\n                    , [CreatedBy] uniqueidentifier NOT NULL\r\n                    , CONSTRAINT [PK_dbo.Import_Excel_Templates] PRIMARY KEY ([Id])\r\n                    );\r\n                ", param, null, null, null);
		}
		if (!HasFiled(db, "Client_Assets", "IsSelected"))
		{
			db.Execute("ALTER TABLE Client_Assets ADD IsSelected bit", param, null, null, null);
		}
		if (!HasTable(db, "Client_Money"))
		{
			db.Execute("CREATE TABLE [Client_Money](\r\n\t\t\t            [Id] [uniqueidentifier] NOT NULL,\r\n\t\t\t            [SiteId] INTEGER NOT NULL,\r\n\t\t\t            [ClientName] TEXT(150) NOT NULL,\r\n\t\t\t            [IdentityNumber] TEXT(50) NULL,\r\n\t\t\t            [IdentityDate] [date] NULL,\r\n\t\t\t            [IdentityPlace] TEXT(150) NULL,\r\n\t\t\t            [Phone] TEXT(50) NULL,\r\n\t\t\t            [Address] TEXT(350) NULL,\r\n\t\t\t            [ContentText] TEXT(500) NULL,\r\n\t\t\t            [IsInput] [bit] NOT NULL,\r\n\t\t\t            [T_500_000] INTEGER DEFAULT 0 NOT NULL,\r\n\t\t\t            [T_200_000] INTEGER DEFAULT 0 NOT NULL,\r\n\t\t\t            [T_100_000] INTEGER DEFAULT 0 NOT NULL,\r\n\t\t\t            [T_50_000] INTEGER DEFAULT 0 NOT NULL,\r\n\t\t\t            [T_20_000] INTEGER DEFAULT 0 NOT NULL,\r\n\t\t\t            [T_10_000] INTEGER DEFAULT 0 NOT NULL,\r\n\t\t\t            [T_5_000] INTEGER DEFAULT 0 NOT NULL,\r\n\t\t\t            [T_2_000] INTEGER DEFAULT 0 NOT NULL,\r\n\t\t\t            [T_1_000] INTEGER DEFAULT 0 NOT NULL,\r\n\t\t\t            [T_500] INTEGER DEFAULT 0 NOT NULL,\r\n\t\t\t            [T_200] INTEGER DEFAULT 0 NOT NULL,\r\n\t\t\t            [T_100] INTEGER DEFAULT 0 NOT NULL,\r\n\t\t\t            [CreatedTime] [datetime] NOT NULL,\r\n\t\t\t            [UpdatedTime] [datetime] NULL,\r\n\t\t\t            [CreatedBy] [uniqueidentifier] NOT NULL,\r\n\t\t                 CONSTRAINT [PK_Client_Money] PRIMARY KEY ([Id]));", param, null, null, null);
		}
		if (!HasFiled(db, "Client_Assets", "Title"))
		{
			db.Execute("ALTER TABLE Client_Assets ADD Title TEXT(500) NULL", param, null, null, null);
		}
		if (!HasFiled(db, "Template_Folders", "IsShowCategoryType"))
		{
			db.Execute("ALTER TABLE Template_Folders ADD [IsShowCategoryType] BIT NULL", param, null, null, null);
		}
		if (!HasFiled(db, "Template_Folders", "SelectedFolderId"))
		{
			db.Execute("ALTER TABLE Template_Folders ADD [SelectedFolderId] UNIQUEIDENTIFIER NULL", param, null, null, null);
		}
		if (!HasTable(db, "App_ClipboardGroupOption"))
		{
			db.Execute("CREATE TABLE [App_ClipboardGroupOption](\r\n\t                                [Id] INTEGER NOT NULL,\r\n\t                                [GroupCode] TEXT(50) NOT NULL,\r\n\t                                [GroupName] TEXT(150) NOT NULL,\r\n                                 CONSTRAINT [PK_App_ClipboardGroupOption] PRIMARY KEY ([Id] ASC))", param, null, null, null);
			db.Execute("INSERT INTO [App_ClipboardGroupOption] ([Id], [GroupCode], [GroupName])\r\n\t                    VALUES (1, 'Profile', 'Form Hồ Sơ')", param, null, null, null);
		}
		if (!HasTable(db, "App_QRCodeGroupOption"))
		{
			db.Execute("CREATE TABLE [App_QRCodeGroupOption](\r\n\t                                [Id] INTEGER NOT NULL,\r\n\t                                [GroupName] TEXT(150) NOT NULL,\r\n                                 CONSTRAINT [PK_App_QRCodeGroupOption] PRIMARY KEY ([Id] ASC))", param, null, null, null);
		}
		if (!HasTable(db, "App_ClipboardOption"))
		{
			db.Execute("CREATE TABLE [App_ClipboardOption](\r\n\t                                [Id] INTEGER NOT NULL,\r\n\t                                [GroupId] INTEGER NOT NULL,\r\n\t                                [OutSiteCode] TEXT(128) NOT NULL,\r\n\t                                [InsiteCode] TEXT(128) NOT NULL,\r\n\t                                [UpdatedTime] DATETIME NOT NULL,\r\n                                 CONSTRAINT [PK_App_ClipboardOption] PRIMARY KEY ([Id] ASC))", param, null, null, null);
			db.Execute("INSERT INTO [App_ClipboardOption] ([Id], [GroupId], [OutSiteCode], [InsiteCode], [UpdatedTime]) VALUES (1, 1, 'nmloc', 'Tên khách hàng', '2021-08-01 00:00:00.000')", param, null, null, null);
			db.Execute("INSERT INTO [App_ClipboardOption] ([Id], [GroupId], [OutSiteCode], [InsiteCode], [UpdatedTime]) VALUES (2, 1, 'nm', 'Tên khách hàng in hoa', '2021-08-01 00:00:00.000')", param, null, null, null);
			db.Execute("INSERT INTO [App_ClipboardOption] ([Id], [GroupId], [OutSiteCode], [InsiteCode], [UpdatedTime]) VALUES (3, 1, 'custno', 'Mã khách hàng', '2021-08-01 00:00:00.000')", param, null, null, null);
			db.Execute("INSERT INTO [App_ClipboardOption] ([Id], [GroupId], [OutSiteCode], [InsiteCode], [UpdatedTime]) VALUES (4, 1, 'name_1', 'Năm sinh', '2021-08-01 00:00:00.000')", param, null, null, null);
			db.Execute("INSERT INTO [App_ClipboardOption] ([Id], [GroupId], [OutSiteCode], [InsiteCode], [UpdatedTime]) VALUES (5, 1, 'name_4', 'Số điện thoại', '2021-08-01 00:00:00.000')", param, null, null, null);
			db.Execute("INSERT INTO [App_ClipboardOption] ([Id], [GroupId], [OutSiteCode], [InsiteCode], [UpdatedTime]) VALUES (6, 1, 'regno', 'CMND', '2021-08-01 00:00:00.000')", param, null, null, null);
			db.Execute("INSERT INTO [App_ClipboardOption] ([Id], [GroupId], [OutSiteCode], [InsiteCode], [UpdatedTime]) VALUES (7, 1, 'issuedt1', 'Ngày cấp', '2021-08-01 00:00:00.000')", param, null, null, null);
			db.Execute("INSERT INTO [App_ClipboardOption] ([Id], [GroupId], [OutSiteCode], [InsiteCode], [UpdatedTime]) VALUES (8, 1, 'addr1', 'Địa chỉ', '2021-08-01 00:00:00.000')", param, null, null, null);
			db.Execute("INSERT INTO [App_ClipboardOption] ([Id], [GroupId], [OutSiteCode], [InsiteCode], [UpdatedTime]) VALUES (9, 1, 'addr2', 'Địa chỉ 2', '2021-08-01 00:00:00.000')", param, null, null, null);
			db.Execute("INSERT INTO [App_ClipboardOption] ([Id], [GroupId], [OutSiteCode], [InsiteCode], [UpdatedTime]) VALUES (10, 1, 'addr3', 'Địa chỉ 3', '2021-08-01 00:00:00.000')", param, null, null, null);
		}
		if (!HasTable(db, "App_QRCodeOption"))
		{
			db.Execute("CREATE TABLE [App_QRCodeOption](\r\n\t                                [Id] INTEGER NOT NULL,\r\n\t                                [GroupId] INTEGER NOT NULL,\r\n\t                                [OutSiteCode] TEXT(128) NOT NULL,\r\n\t                                [InsiteCode] TEXT(128) NOT NULL,\r\n\t                                [UpdatedTime] [datetime] NOT NULL,\r\n                                 CONSTRAINT [PK_App_QRCodeOption] PRIMARY KEY ([Id] ASC))", param, null, null, null);
		}
		if (!HasTable(db, "Info_Sites"))
		{
			db.Execute("CREATE TABLE Info_Sites (\r\n\t                            Id INTEGER,\r\n\t                            Title TEXT(100),\r\n\t                            CreatedTime DateTime,\r\n\t                            UpdatedTime DateTime,\r\n\t                            CreatedBy TEXT(50),\r\n\t                            CONSTRAINT Info_Sites_PK PRIMARY KEY (Id)\r\n                            )", param, null, null, null);
			db.Execute("INSERT INTO Info_Sites (Id,Title,CreatedTime,UpdatedTime,CreatedBy) VALUES (0,'Mặc định','2023-04-30 00:00:00.000',NULL,'B62A28AB-01DB-48B0-A583-F47D1352241C')", param, null, null, null);
		}
		if (!HasFiled(db, "Template_Documents", "IsShowBreakLine"))
		{
			db.Execute("ALTER TABLE Template_Documents ADD [IsShowBreakLine] BIT NULL", param, null, null, null);
		}
		if (!HasFiled(db, "Template_Categories", "IsShowBreakLine"))
		{
			db.Execute("ALTER TABLE Template_Categories ADD [IsShowBreakLine] BIT NULL", param, null, null, null);
		}
		if (!HasFiled(db, "Template_Folders", "IsShowBreakLine"))
		{
			db.Execute("ALTER TABLE Template_Folders ADD [IsShowBreakLine] BIT NULL", param, null, null, null);
		}
		if (!HasFiled(db, "Template_Attributes", "FontColor"))
		{
			db.Execute("ALTER TABLE Template_Attributes ADD [FontColor] TEXT(500)", param, null, null, null);
		}
		if (!HasFiled(db, "Template_AssetAttributes", "FontColor"))
		{
			db.Execute("ALTER TABLE Template_AssetAttributes ADD [FontColor] TEXT(500)", param, null, null, null);
		}
		if (!HasFiled(db, "Template_Documents", "FromFileType"))
		{
			db.Execute("ALTER TABLE Template_Documents ADD FromFileType INTEGER NULL", param, null, null, null);
			db.Execute("UPDATE Template_Documents SET FromFileType = IFNULL(IsFromServer,0) WHERE FromFileType IS NULL", param, null, null, null);
		}
		if (!HasFiled(db, "Template_Attributes", "AutoFormular"))
		{
			db.Execute("ALTER TABLE Template_Attributes ADD [AutoFormular] TEXT(100)", param, null, null, null);
		}
		if (!HasFiled(db, "Template_AssetAttributes", "AutoFormular"))
		{
			db.Execute("ALTER TABLE Template_AssetAttributes ADD [AutoFormular] TEXT(100)", param, null, null, null);
		}
		if (!HasFiled(db, "Template_Documents", "IsMultiPrint"))
		{
			db.Execute("ALTER TABLE Template_Documents ADD [IsMultiPrint] BIT NULL", param, null, null, null);
		}
		if (!HasFiled(db, "Template_Documents", "MultiPrintAssetCode"))
		{
			db.Execute("ALTER TABLE Template_Documents ADD [MultiPrintAssetCode] TEXT(100)", param, null, null, null);
		}
		if (!HasFiled(db, "Template_Attributes", "AttrReference"))
		{
			db.Execute("ALTER TABLE Template_Attributes ADD [AttrReference] uniqueidentifier", param, null, null, null);
		}
		if (!HasFiled(db, "Template_AssetAttributes", "AttrReference"))
		{
			db.Execute("ALTER TABLE Template_AssetAttributes ADD [AttrReference] uniqueidentifier", param, null, null, null);
		}
		if (!HasFiled(db, "Info_Ref_Branches", "AttrReference"))
		{
			db.Execute("ALTER TABLE Info_Ref_Branches ADD [AttrReference] uniqueidentifier", param, null, null, null);
		}
		if (!HasFiled(db, "Info_Ref_Personals", "AttrReference"))
		{
			db.Execute("ALTER TABLE Info_Ref_Personals ADD [AttrReference] uniqueidentifier", param, null, null, null);
		}
		if (!HasFiled(db, "Info_Ref_Branches", "IsAllowEditInProfile"))
		{
			db.Execute("ALTER TABLE Info_Ref_Branches ADD [IsAllowEditInProfile] BIT NULL", param, null, null, null);
		}
		if (!HasFiled(db, "Info_Ref_Personals", "IsAllowEditInProfile"))
		{
			db.Execute("ALTER TABLE Info_Ref_Personals ADD [IsAllowEditInProfile] BIT NULL", param, null, null, null);
		}
		if (HasFiled(db, "App_QRCodeGroupOption", "GroupCode"))
		{
			db.Execute("ALTER TABLE App_QRCodeGroupOption DROP COLUMN GroupCode", param, null, null, null);
		}
		db.Execute("UPDATE Template_Attributes SET Formular = REPLACE(Formular,'][','.') WHERE Formular LIKE '=dstc(%'", param, null, null, null);
		db.Execute("UPDATE Template_AssetAttributes SET Formular = REPLACE(Formular,'][','.') WHERE Formular LIKE '=dstc(%'", param, null, null, null);
		if (!HasTable(db, "Template_FolderRoles"))
		{
			db.Execute("\r\n                CREATE TABLE Template_FolderRoles (\r\n\t                FolderId UNIQUEIDENTIFIER NOT NULL,\r\n\t                UserId UNIQUEIDENTIFIER NOT NULL,\r\n\t                IsAutoPrint BIT NOT NULL,\r\n\t                CONSTRAINT Template_FolderRoles_PK PRIMARY KEY (FolderId,UserId)\r\n                );", param, null, null, null);
		}
		Daos.PhuongAn.PhuongAnSchema.Ensure(db);
		// Cũng chạy sau khi khôi phục bản sao lưu (ScriptUpdate), vì DB cũ chưa có index.
		EnsurePerformanceIndexes(db);
	}

	private void UpdateDatabase(IDbConnection db, string appVersion = null)
	{
		if (db.QueryFirstOrDefault<int?>("SELECT 1 FROM [Template_Folders] WHERE Id = @p0", new
		{
			p0 = new Guid("7130616E-82F0-4EE6-BD50-F39186758D8C")
		}, null, null, null).HasValue)
		{
			db.Execute("DELETE FROM Template_Folders WHERE Id = @p0", new
			{
				p0 = new Guid("7130616E-82F0-4EE6-BD50-F39186758D8C")
			}, null, null, null);
			db.Execute("DELETE FROM [Template_Attributes] WHERE SiteId = 0 AND FolderId = @p0;", new
			{
				p0 = new Guid("7130616E-82F0-4EE6-BD50-F39186758D8C")
			}, null, null, null);
			db.Execute("DELETE FROM Client_Attributes WHERE Id IN (SELECT T.AttributeId FROM Template_Attributes T INNER JOIN Client_Attributes C ON C.Id = T.AttributeId WHERE T.SiteId = 0 AND T.FolderId = @p0);", new
			{
				p0 = new Guid("7130616E-82F0-4EE6-BD50-F39186758D8C")
			}, null, null, null);
			db.Execute("UPDATE Template_Documents SET FolderId = @p0 WHERE FolderId = @p1", new
			{
				p0 = Guid.Empty,
				p1 = new Guid("7130616E-82F0-4EE6-BD50-F39186758D8C")
			}, null, null, null);
		}
		if (db.QueryFirstOrDefault<int?>("SELECT COUNT(*) FROM [Template_Attributes] WHERE SiteId = 0 AND FolderId = @p0", new
		{
			p0 = new Guid("00000000-0000-0000-0000-000000000000")
		}, null, null, null) != 39)
		{
			db.Execute("DELETE FROM [Template_Attributes] WHERE SiteId = 0 AND FolderId = @p0;", new
			{
				p0 = new Guid("00000000-0000-0000-0000-000000000000")
			}, null, null, null);
			db.Execute("INSERT OR REPLACE INTO [Template_Attributes] ([Id], [SiteId], [FolderId], [DataType], [Formular], [Color], [Position], [IsShow], [CreatedTime], [UpdatedTime], [CreatedBy], [IsSearch], [AttributeId], [Note], [IsPrimary])\r\n                    VALUES (@p0, 0, @p1, 0, '', '', 1, 1, '2019-10-08 01:03:10.490', NULL, @p2, 0, @p3, 'Tên của khách hàng giao dịch', 0)", new
			{
				p0 = new Guid("70334ECB-8CC9-46F5-B13D-9F0E9BE262D8"),
				p1 = new Guid("00000000-0000-0000-0000-000000000000"),
				p2 = new Guid("00000000-0000-0000-0000-000000000000"),
				p3 = new Guid("49FF1F0E-6717-4127-B60A-AF3034DE588A")
			}, null, null, null);
			db.Execute("INSERT OR REPLACE INTO [Template_Attributes] ([Id], [SiteId], [FolderId], [DataType], [Formular], [Color], [Position], [IsShow], [CreatedTime], [UpdatedTime], [CreatedBy], [IsSearch], [AttributeId], [Note], [IsPrimary])\r\n                    VALUES (@p0, 0, @p1, 0, '', '', 2, 1, '2019-10-08 01:02:42.430', NULL, @p2, 0, @p3, 'CMND của khách hàng giao dịch', 0)", new
			{
				p0 = new Guid("6BAAD2C9-76B3-4CC8-963A-618CC8F37B3B"),
				p1 = new Guid("00000000-0000-0000-0000-000000000000"),
				p2 = new Guid("00000000-0000-0000-0000-000000000000"),
				p3 = new Guid("03D2780D-2458-4474-915F-C36F99784137")
			}, null, null, null);
			db.Execute("INSERT OR REPLACE INTO [Template_Attributes] ([Id], [SiteId], [FolderId], [DataType], [Formular], [Color], [Position], [IsShow], [CreatedTime], [UpdatedTime], [CreatedBy], [IsSearch], [AttributeId], [Note], [IsPrimary])\r\n                    VALUES (@p0, 0, @p1, 0, '', '', 3, 1, '2019-10-08 01:04:32.160', NULL, @p2, 0, @p3, 'Ngày cấp của CMND khách hàng giao dịch', 0)", new
			{
				p0 = new Guid("55F93933-E010-4DE3-ACD9-13808C35419F"),
				p1 = new Guid("00000000-0000-0000-0000-000000000000"),
				p2 = new Guid("00000000-0000-0000-0000-000000000000"),
				p3 = new Guid("856562A6-DDA1-4EE6-8616-DD11169157C3")
			}, null, null, null);
			db.Execute("INSERT OR REPLACE INTO [Template_Attributes] ([Id], [SiteId], [FolderId], [DataType], [Formular], [Color], [Position], [IsShow], [CreatedTime], [UpdatedTime], [CreatedBy], [IsSearch], [AttributeId], [Note], [IsPrimary])\r\n                    VALUES (@p0, 0, @p1, 0, '', '', 4, 1, '2019-10-08 01:04:48.733', NULL, @p2, 0, @p3, 'Nơi cấp CMND khách hàng giao dịch', 0)", new
			{
				p0 = new Guid("D00C95D2-75DC-49F4-80C9-F522D67AC8BF"),
				p1 = new Guid("00000000-0000-0000-0000-000000000000"),
				p2 = new Guid("00000000-0000-0000-0000-000000000000"),
				p3 = new Guid("255D0D76-DCBF-40E4-A292-2527425E4A89")
			}, null, null, null);
			db.Execute("INSERT OR REPLACE INTO [Template_Attributes] ([Id], [SiteId], [FolderId], [DataType], [Formular], [Color], [Position], [IsShow], [CreatedTime], [UpdatedTime], [CreatedBy], [IsSearch], [AttributeId], [Note], [IsPrimary])\r\n                    VALUES (@p0, 0, @p1, 0, '', '', 5, 1, '2019-10-08 14:43:58.340', NULL, @p2, 0, @p3, 'Số điện thoại của khách hàng giao dịch', 0)", new
			{
				p0 = new Guid("9C975E6C-AF7C-425A-B5D3-F4909CFA9C32"),
				p1 = new Guid("00000000-0000-0000-0000-000000000000"),
				p2 = new Guid("00000000-0000-0000-0000-000000000000"),
				p3 = new Guid("F4175893-5EA5-4550-AF44-67D5D110F87B")
			}, null, null, null);
			db.Execute("INSERT OR REPLACE INTO [Template_Attributes] ([Id], [SiteId], [FolderId], [DataType], [Formular], [Color], [Position], [IsShow], [CreatedTime], [UpdatedTime], [CreatedBy], [IsSearch], [AttributeId], [Note], [IsPrimary])\r\n                    VALUES (@p0, 0, @p1, 0, '', '', 6, 1, '2019-10-08 01:04:59.910', NULL, @p2, 0, @p3, 'Địa chỉ của khách hàng giao dịch', 0)", new
			{
				p0 = new Guid("FFE25461-8E18-45A1-9A9C-8CAD77E1F4CA"),
				p1 = new Guid("00000000-0000-0000-0000-000000000000"),
				p2 = new Guid("00000000-0000-0000-0000-000000000000"),
				p3 = new Guid("E0F8ADAF-998B-4CA4-90E6-C8822E7E5C42")
			}, null, null, null);
			db.Execute("INSERT OR REPLACE INTO [Template_Attributes] ([Id], [SiteId], [FolderId], [DataType], [Formular], [Color], [Position], [IsShow], [CreatedTime], [UpdatedTime], [CreatedBy], [IsSearch], [AttributeId], [Note], [IsPrimary])\r\n                    VALUES (@p0, 0, @p1, 0, '', '', 7, 1, '2019-10-08 01:05:24.137', NULL, @p2, 0, @p3, 'Nội dung của giao dịch', 0)", new
			{
				p0 = new Guid("BCF0270D-F6B1-42FF-836A-E7B150EE9087"),
				p1 = new Guid("00000000-0000-0000-0000-000000000000"),
				p2 = new Guid("00000000-0000-0000-0000-000000000000"),
				p3 = new Guid("083B0D87-DB74-4689-B340-ECFB68749638")
			}, null, null, null);
			db.Execute("INSERT OR REPLACE INTO [Template_Attributes] ([Id], [SiteId], [FolderId], [DataType], [Formular], [Color], [Position], [IsShow], [CreatedTime], [UpdatedTime], [CreatedBy], [IsSearch], [AttributeId], [Note], [IsPrimary])\r\n                    VALUES (@p0, 0, @p1, 0, '', '', 8, 1, '2019-10-08 01:06:22.827', NULL, @p2, 0, @p3, 'Số tờ 500.000', 0)", new
			{
				p0 = new Guid("4DD6C5A7-CCAE-4530-AC47-51B2CFE78771"),
				p1 = new Guid("00000000-0000-0000-0000-000000000000"),
				p2 = new Guid("00000000-0000-0000-0000-000000000000"),
				p3 = new Guid("7C722CCD-02EF-4C48-8FC6-1813FCA4E1D5")
			}, null, null, null);
			db.Execute("INSERT OR REPLACE INTO [Template_Attributes] ([Id], [SiteId], [FolderId], [DataType], [Formular], [Color], [Position], [IsShow], [CreatedTime], [UpdatedTime], [CreatedBy], [IsSearch], [AttributeId], [Note], [IsPrimary])\r\n                    VALUES (@p0, 0, @p1, 0, '', '', 9, 1, '2019-10-08 01:06:35.270', NULL, @p2, 0, @p3, 'Số tờ 200.000', 0)", new
			{
				p0 = new Guid("4049D31E-FF54-4DBF-8C4F-7094D2AD82C5"),
				p1 = new Guid("00000000-0000-0000-0000-000000000000"),
				p2 = new Guid("00000000-0000-0000-0000-000000000000"),
				p3 = new Guid("BF1ACB8C-A47F-4A82-BF71-F40530AF5AF6")
			}, null, null, null);
			db.Execute("INSERT OR REPLACE INTO [Template_Attributes] ([Id], [SiteId], [FolderId], [DataType], [Formular], [Color], [Position], [IsShow], [CreatedTime], [UpdatedTime], [CreatedBy], [IsSearch], [AttributeId], [Note], [IsPrimary])\r\n                    VALUES (@p0, 0, @p1, 0, '', '', 10, 1, '2019-10-08 01:06:40.683', NULL, @p2, 0, @p3, 'Số tờ 100.000', 0)", new
			{
				p0 = new Guid("91189B4B-E85B-4EB0-8379-4FD203CB5FA0"),
				p1 = new Guid("00000000-0000-0000-0000-000000000000"),
				p2 = new Guid("00000000-0000-0000-0000-000000000000"),
				p3 = new Guid("DCDDE877-71D6-4F5F-9ED4-579E77DCFED5")
			}, null, null, null);
			db.Execute("INSERT OR REPLACE INTO [Template_Attributes] ([Id], [SiteId], [FolderId], [DataType], [Formular], [Color], [Position], [IsShow], [CreatedTime], [UpdatedTime], [CreatedBy], [IsSearch], [AttributeId], [Note], [IsPrimary])\r\n                    VALUES (@p0, 0, @p1, 0, '', '', 11, 1, '2019-10-08 01:06:46.537', NULL, @p2, 0, @p3, 'Số tờ 50.000', 0)", new
			{
				p0 = new Guid("89298EA8-A266-4E86-810E-AE23A5090C83"),
				p1 = new Guid("00000000-0000-0000-0000-000000000000"),
				p2 = new Guid("00000000-0000-0000-0000-000000000000"),
				p3 = new Guid("A04CE600-6BF0-48B2-B340-584579839AAA")
			}, null, null, null);
			db.Execute("INSERT OR REPLACE INTO [Template_Attributes] ([Id], [SiteId], [FolderId], [DataType], [Formular], [Color], [Position], [IsShow], [CreatedTime], [UpdatedTime], [CreatedBy], [IsSearch], [AttributeId], [Note], [IsPrimary])\r\n                    VALUES (@p0, 0, @p1, 0, '', '', 12, 1, '2019-10-08 01:06:54.700', NULL, @p2, 0, @p3, 'Số tờ 20.000', 0)", new
			{
				p0 = new Guid("B748F439-6C05-4D16-B051-F338F46E0715"),
				p1 = new Guid("00000000-0000-0000-0000-000000000000"),
				p2 = new Guid("00000000-0000-0000-0000-000000000000"),
				p3 = new Guid("82E85ECE-6FE2-4397-8E14-CF19AD20C684")
			}, null, null, null);
			db.Execute("INSERT OR REPLACE INTO [Template_Attributes] ([Id], [SiteId], [FolderId], [DataType], [Formular], [Color], [Position], [IsShow], [CreatedTime], [UpdatedTime], [CreatedBy], [IsSearch], [AttributeId], [Note], [IsPrimary])\r\n                    VALUES (@p0, 0, @p1, 0, '', '', 13, 1, '2019-10-08 01:07:01.663', NULL, @p2, 0, @p3, 'Số tờ 10.000', 0)", new
			{
				p0 = new Guid("8B1FE5B4-DE35-4157-A0D5-000537F5A10E"),
				p1 = new Guid("00000000-0000-0000-0000-000000000000"),
				p2 = new Guid("00000000-0000-0000-0000-000000000000"),
				p3 = new Guid("235D70AD-5F6D-42D0-A7FC-2DFBE0F488EF")
			}, null, null, null);
			db.Execute("INSERT OR REPLACE INTO [Template_Attributes] ([Id], [SiteId], [FolderId], [DataType], [Formular], [Color], [Position], [IsShow], [CreatedTime], [UpdatedTime], [CreatedBy], [IsSearch], [AttributeId], [Note], [IsPrimary])\r\n                    VALUES (@p0, 0, @p1, 0, '', '', 14, 1, '2019-10-08 01:07:10.083', NULL, @p2, 0, @p3, 'Số tờ 5.000', 0)", new
			{
				p0 = new Guid("E120555B-B439-4DFD-93EB-1EB0BF94F61C"),
				p1 = new Guid("00000000-0000-0000-0000-000000000000"),
				p2 = new Guid("00000000-0000-0000-0000-000000000000"),
				p3 = new Guid("D328128A-91D2-4C82-BE4D-E2D376E3877F")
			}, null, null, null);
			db.Execute("INSERT OR REPLACE INTO [Template_Attributes] ([Id], [SiteId], [FolderId], [DataType], [Formular], [Color], [Position], [IsShow], [CreatedTime], [UpdatedTime], [CreatedBy], [IsSearch], [AttributeId], [Note], [IsPrimary])\r\n                    VALUES (@p0, 0, @p1, 0, '', '', 15, 1, '2019-10-08 01:07:15.347', NULL, @p2, 0, @p3, 'Số tờ 2.000', 0)", new
			{
				p0 = new Guid("7F70F132-3371-497C-8BD7-769C6A8ABDA9"),
				p1 = new Guid("00000000-0000-0000-0000-000000000000"),
				p2 = new Guid("00000000-0000-0000-0000-000000000000"),
				p3 = new Guid("EB410A17-CAAE-4C6B-8D87-34307F9B557A")
			}, null, null, null);
			db.Execute("INSERT OR REPLACE INTO [Template_Attributes] ([Id], [SiteId], [FolderId], [DataType], [Formular], [Color], [Position], [IsShow], [CreatedTime], [UpdatedTime], [CreatedBy], [IsSearch], [AttributeId], [Note], [IsPrimary])\r\n                    VALUES (@p0, 0, @p1, 0, '', '', 16, 1, '2019-10-08 01:07:22.280', NULL, @p2, 0, @p3, 'Số tờ 1.000', 0)", new
			{
				p0 = new Guid("BC31D54C-12AC-4A77-8CEC-411F0B1B4A7B"),
				p1 = new Guid("00000000-0000-0000-0000-000000000000"),
				p2 = new Guid("00000000-0000-0000-0000-000000000000"),
				p3 = new Guid("3724D1D6-FE9C-470F-9347-2100972AC4D9")
			}, null, null, null);
			db.Execute("INSERT OR REPLACE INTO [Template_Attributes] ([Id], [SiteId], [FolderId], [DataType], [Formular], [Color], [Position], [IsShow], [CreatedTime], [UpdatedTime], [CreatedBy], [IsSearch], [AttributeId], [Note], [IsPrimary])\r\n                    VALUES (@p0, 0, @p1, 0, '', '', 17, 1, '2019-10-08 01:07:31.727', NULL, @p2, 0, @p3, 'Số tờ 500', 0)", new
			{
				p0 = new Guid("2866B9AA-5714-4819-925D-93F4CBDDE807"),
				p1 = new Guid("00000000-0000-0000-0000-000000000000"),
				p2 = new Guid("00000000-0000-0000-0000-000000000000"),
				p3 = new Guid("CCD08876-0606-422B-BB35-9CE4538C4C13")
			}, null, null, null);
			db.Execute("INSERT OR REPLACE INTO [Template_Attributes] ([Id], [SiteId], [FolderId], [DataType], [Formular], [Color], [Position], [IsShow], [CreatedTime], [UpdatedTime], [CreatedBy], [IsSearch], [AttributeId], [Note], [IsPrimary])\r\n                    VALUES (@p0, 0, @p1, 0, '', '', 18, 1, '2019-10-08 01:07:38.393', NULL, @p2, 0, @p3, 'Số tờ 200', 0)", new
			{
				p0 = new Guid("A0E42617-4FF8-4801-9618-E7BB652AF42C"),
				p1 = new Guid("00000000-0000-0000-0000-000000000000"),
				p2 = new Guid("00000000-0000-0000-0000-000000000000"),
				p3 = new Guid("E6830F11-FCF3-400F-836B-8B6E38BBEBF2")
			}, null, null, null);
			db.Execute("INSERT OR REPLACE INTO [Template_Attributes] ([Id], [SiteId], [FolderId], [DataType], [Formular], [Color], [Position], [IsShow], [CreatedTime], [UpdatedTime], [CreatedBy], [IsSearch], [AttributeId], [Note], [IsPrimary])\r\n                    VALUES (@p0, 0, @p1, 0, '', '', 19, 1, '2019-10-08 01:07:46.207', NULL, @p2, 0, @p3, 'Số tờ 100', 0)", new
			{
				p0 = new Guid("8C08AFF8-4E3C-4B89-8A11-E2CABD406CEC"),
				p1 = new Guid("00000000-0000-0000-0000-000000000000"),
				p2 = new Guid("00000000-0000-0000-0000-000000000000"),
				p3 = new Guid("CD4452F1-227B-4D6B-905D-83D83A28B670")
			}, null, null, null);
			db.Execute("INSERT OR REPLACE INTO [Template_Attributes] ([Id], [SiteId], [FolderId], [DataType], [Formular], [Color], [Position], [IsShow], [CreatedTime], [UpdatedTime], [CreatedBy], [IsSearch], [AttributeId], [Note], [IsPrimary])\r\n                    VALUES (@p0, 0, @p1, 0, '', '', 20, 1, '2019-10-08 01:08:10.550', NULL, @p2, 0, @p3, 'Thành tiền 500.000', 0)", new
			{
				p0 = new Guid("21FF01A6-A81B-4C98-8AA9-EDB217C11976"),
				p1 = new Guid("00000000-0000-0000-0000-000000000000"),
				p2 = new Guid("00000000-0000-0000-0000-000000000000"),
				p3 = new Guid("04C530C1-9491-47DB-87B3-E0BDBAC34553")
			}, null, null, null);
			db.Execute("INSERT OR REPLACE INTO [Template_Attributes] ([Id], [SiteId], [FolderId], [DataType], [Formular], [Color], [Position], [IsShow], [CreatedTime], [UpdatedTime], [CreatedBy], [IsSearch], [AttributeId], [Note], [IsPrimary])\r\n                    VALUES (@p0, 0, @p1, 0, '', '', 21, 1, '2019-10-08 01:08:16.347', NULL, @p2, 0, @p3, 'Thành tiền 200.000', 0)", new
			{
				p0 = new Guid("53C8E2DF-53D7-4A86-966B-9185FAD6C3B8"),
				p1 = new Guid("00000000-0000-0000-0000-000000000000"),
				p2 = new Guid("00000000-0000-0000-0000-000000000000"),
				p3 = new Guid("C8DE7AFA-EDA6-4477-8586-A4496AB8F3D5")
			}, null, null, null);
			db.Execute("INSERT OR REPLACE INTO [Template_Attributes] ([Id], [SiteId], [FolderId], [DataType], [Formular], [Color], [Position], [IsShow], [CreatedTime], [UpdatedTime], [CreatedBy], [IsSearch], [AttributeId], [Note], [IsPrimary])\r\n                     VALUES (@p0, 0, @p1, 0, '', '', 22, 1, '2019-10-08 01:08:22.407', NULL, @p2, 0, @p3, 'Thành tiền 100.000', 0)", new
			{
				p0 = new Guid("8ED1F09B-18FF-48C7-99AD-F44DAB78F0D7"),
				p1 = new Guid("00000000-0000-0000-0000-000000000000"),
				p2 = new Guid("00000000-0000-0000-0000-000000000000"),
				p3 = new Guid("CA8DC240-AFA1-4C97-84C7-24A3321A85DE")
			}, null, null, null);
			db.Execute("INSERT OR REPLACE INTO [Template_Attributes] ([Id], [SiteId], [FolderId], [DataType], [Formular], [Color], [Position], [IsShow], [CreatedTime], [UpdatedTime], [CreatedBy], [IsSearch], [AttributeId], [Note], [IsPrimary])\r\n                     VALUES (@p0, 0, @p1, 0, '', '', 23, 1, '2019-10-08 01:08:30.523', NULL, @p2, 0, @p3, 'Thành tiền 50.000', 0)", new
			{
				p0 = new Guid("25111D5D-26FC-45AD-BB93-A0B963BCE919"),
				p1 = new Guid("00000000-0000-0000-0000-000000000000"),
				p2 = new Guid("00000000-0000-0000-0000-000000000000"),
				p3 = new Guid("B92443B4-FBA4-4AED-A294-6A74D25EC5BF")
			}, null, null, null);
			db.Execute("INSERT OR REPLACE INTO [Template_Attributes] ([Id], [SiteId], [FolderId], [DataType], [Formular], [Color], [Position], [IsShow], [CreatedTime], [UpdatedTime], [CreatedBy], [IsSearch], [AttributeId], [Note], [IsPrimary])\r\n                     VALUES (@p0, 0, @p1, 0, '', '', 24, 1, '2019-10-08 01:08:39.200', NULL, @p2, 0, @p3, 'Thành tiền 20.000', 0)", new
			{
				p0 = new Guid("15440D5D-8311-4AC0-9D01-3452C9497A1F"),
				p1 = new Guid("00000000-0000-0000-0000-000000000000"),
				p2 = new Guid("00000000-0000-0000-0000-000000000000"),
				p3 = new Guid("E1E8ABC8-922B-49F0-AA91-7259AB4532B3")
			}, null, null, null);
			db.Execute("INSERT OR REPLACE INTO [Template_Attributes] ([Id], [SiteId], [FolderId], [DataType], [Formular], [Color], [Position], [IsShow], [CreatedTime], [UpdatedTime], [CreatedBy], [IsSearch], [AttributeId], [Note], [IsPrimary])\r\n                     VALUES (@p0, 0, @p1, 0, '', '', 25, 1, '2019-10-08 01:08:44.657', NULL, @p2, 0, @p3, 'Thành tiền 10.000', 0)", new
			{
				p0 = new Guid("47BE6212-0919-44ED-A4C3-1836B71D71C1"),
				p1 = new Guid("00000000-0000-0000-0000-000000000000"),
				p2 = new Guid("00000000-0000-0000-0000-000000000000"),
				p3 = new Guid("7668C382-8646-4B98-A488-A7B58C90EE8F")
			}, null, null, null);
			db.Execute("INSERT OR REPLACE INTO [Template_Attributes] ([Id], [SiteId], [FolderId], [DataType], [Formular], [Color], [Position], [IsShow], [CreatedTime], [UpdatedTime], [CreatedBy], [IsSearch], [AttributeId], [Note], [IsPrimary])\r\n                     VALUES (@p0, 0, @p1, 0, '', '', 26, 1, '2019-10-08 01:08:51.653', NULL, @p2, 0, @p3, 'Thành tiền 5.000', 0)", new
			{
				p0 = new Guid("8469DAC8-87BD-4BFC-980B-5ED31451E883"),
				p1 = new Guid("00000000-0000-0000-0000-000000000000"),
				p2 = new Guid("00000000-0000-0000-0000-000000000000"),
				p3 = new Guid("80E1F24E-0DF8-4873-8852-9E03A1CE99AF")
			}, null, null, null);
			db.Execute("INSERT OR REPLACE INTO [Template_Attributes] ([Id], [SiteId], [FolderId], [DataType], [Formular], [Color], [Position], [IsShow], [CreatedTime], [UpdatedTime], [CreatedBy], [IsSearch], [AttributeId], [Note], [IsPrimary])\r\n                     VALUES (@p0, 0, @p1, 0, '', '', 27, 1, '2019-10-08 01:08:57.567', NULL, @p2, 0, @p3, 'Thành tiền 2.000', 0)", new
			{
				p0 = new Guid("6A8A48C7-ED4F-4845-B31F-DD2258161872"),
				p1 = new Guid("00000000-0000-0000-0000-000000000000"),
				p2 = new Guid("00000000-0000-0000-0000-000000000000"),
				p3 = new Guid("28F3607F-B6C4-4EB6-AF52-BAAD90656C68")
			}, null, null, null);
			db.Execute("INSERT OR REPLACE INTO [Template_Attributes] ([Id], [SiteId], [FolderId], [DataType], [Formular], [Color], [Position], [IsShow], [CreatedTime], [UpdatedTime], [CreatedBy], [IsSearch], [AttributeId], [Note], [IsPrimary])\r\n                     VALUES (@p0, 0, @p1, 0, '', '', 28, 1, '2019-10-08 01:09:03.037', NULL, @p2, 0, @p3, 'Thành tiền 1.000', 0)", new
			{
				p0 = new Guid("0AB41025-0C57-459B-AE31-A10AF7829F24"),
				p1 = new Guid("00000000-0000-0000-0000-000000000000"),
				p2 = new Guid("00000000-0000-0000-0000-000000000000"),
				p3 = new Guid("B74DC86B-6CAE-48D8-B31A-A2E06D44EB94")
			}, null, null, null);
			db.Execute("INSERT OR REPLACE INTO [Template_Attributes] ([Id], [SiteId], [FolderId], [DataType], [Formular], [Color], [Position], [IsShow], [CreatedTime], [UpdatedTime], [CreatedBy], [IsSearch], [AttributeId], [Note], [IsPrimary])\r\n                     VALUES (@p0, 0, @p1, 0, '', '', 29, 1, '2019-10-08 01:09:10.167', NULL, @p2, 0, @p3, 'Thành tiền 500', 0)", new
			{
				p0 = new Guid("FE6FD01C-4303-4DF4-AF13-7DD10BE44B0D"),
				p1 = new Guid("00000000-0000-0000-0000-000000000000"),
				p2 = new Guid("00000000-0000-0000-0000-000000000000"),
				p3 = new Guid("AE8EF908-2D4C-4CC9-96DE-D890665C6530")
			}, null, null, null);
			db.Execute("INSERT OR REPLACE INTO [Template_Attributes] ([Id], [SiteId], [FolderId], [DataType], [Formular], [Color], [Position], [IsShow], [CreatedTime], [UpdatedTime], [CreatedBy], [IsSearch], [AttributeId], [Note], [IsPrimary])\r\n                     VALUES (@p0, 0, @p1, 0, '', '', 30, 1, '2019-10-08 01:09:18.330', NULL, @p2, 0, @p3, 'Thành tiền 200', 0)", new
			{
				p0 = new Guid("4BFBB50C-7009-4C30-A65C-5244BA65581E"),
				p1 = new Guid("00000000-0000-0000-0000-000000000000"),
				p2 = new Guid("00000000-0000-0000-0000-000000000000"),
				p3 = new Guid("08A75028-5125-45AF-9DE4-DF81288C9DE0")
			}, null, null, null);
			db.Execute("INSERT OR REPLACE INTO [Template_Attributes] ([Id], [SiteId], [FolderId], [DataType], [Formular], [Color], [Position], [IsShow], [CreatedTime], [UpdatedTime], [CreatedBy], [IsSearch], [AttributeId], [Note], [IsPrimary])\r\n                     VALUES (@p0, 0, @p1, 0, '', '', 31, 1, '2019-10-08 01:09:25.320', NULL, @p2, 0, @p3, 'Thành tiền 100', 0)", new
			{
				p0 = new Guid("EA07ADBC-9AF2-45C5-AE63-8BCAD36DA778"),
				p1 = new Guid("00000000-0000-0000-0000-000000000000"),
				p2 = new Guid("00000000-0000-0000-0000-000000000000"),
				p3 = new Guid("685D9DDE-341F-48AD-AC7B-AD4B354A8F50")
			}, null, null, null);
			db.Execute("INSERT OR REPLACE INTO [Template_Attributes] ([Id], [SiteId], [FolderId], [DataType], [Formular], [Color], [Position], [IsShow], [CreatedTime], [UpdatedTime], [CreatedBy], [IsSearch], [AttributeId], [Note], [IsPrimary])\r\n                     VALUES (@p0, 0, @p1, 0, '', '', 32, 1, '2019-10-09 20:29:53.570', NULL, @p2, 0, @p3, 'Tổng số tiền thu, chi', 0)", new
			{
				p0 = new Guid("F77D5335-7E46-4ABD-8AC5-49B319D496C8"),
				p1 = new Guid("00000000-0000-0000-0000-000000000000"),
				p2 = new Guid("00000000-0000-0000-0000-000000000000"),
				p3 = new Guid("D2963825-EF00-4F19-8E42-D3F8802828CA")
			}, null, null, null);
			db.Execute("INSERT OR REPLACE INTO [Template_Attributes] ([Id], [SiteId], [FolderId], [DataType], [Formular], [Color], [Position], [IsShow], [CreatedTime], [UpdatedTime], [CreatedBy], [IsSearch], [AttributeId], [Note], [IsPrimary])\r\n                     VALUES (@p0, 0, @p1, 0, '', '', 33, 1, '2019-10-09 20:30:12.090', NULL, @p2, 0, @p3, 'Số tiền ở dòng tổng cộng thu hoặc chi', 0)", new
			{
				p0 = new Guid("4BB74BD7-97F6-4D65-AA2E-19EDD66E620D"),
				p1 = new Guid("00000000-0000-0000-0000-000000000000"),
				p2 = new Guid("00000000-0000-0000-0000-000000000000"),
				p3 = new Guid("75DD1B32-EE85-4F98-B788-5A2C9DAE808B")
			}, null, null, null);
			db.Execute("INSERT OR REPLACE INTO [Template_Attributes] ([Id], [SiteId], [FolderId], [DataType], [Formular], [Color], [Position], [IsShow], [CreatedTime], [UpdatedTime], [CreatedBy], [IsSearch], [AttributeId], [Note], [IsPrimary])\r\n                     VALUES (@p0, 0, @p1, 0, '', '', 34, 1, '2019-10-09 20:30:12.090', NULL, @p2, 0, @p3, 'Ngày hiện tại', 0)", new
			{
				p0 = new Guid("75E3641B-A613-4342-8B21-275A199034A2"),
				p1 = new Guid("00000000-0000-0000-0000-000000000000"),
				p2 = new Guid("00000000-0000-0000-0000-000000000000"),
				p3 = new Guid("95A13867-59A0-4EF8-B2B0-5F9DD89D282D")
			}, null, null, null);
			db.Execute("INSERT OR REPLACE INTO [Template_Attributes] ([Id], [SiteId], [FolderId], [DataType], [Formular], [Color], [Position], [IsShow], [CreatedTime], [UpdatedTime], [CreatedBy], [IsSearch], [AttributeId], [Note], [IsPrimary])\r\n                     VALUES (@p0, 0, @p1, 0, '', '', 35, 1, '2019-10-09 20:30:12.090', NULL, @p2, 0, @p3, 'Tháng hiện tại', 0)", new
			{
				p0 = new Guid("E4147456-4AA6-4FC3-BD02-6FB36E9AF622"),
				p1 = new Guid("00000000-0000-0000-0000-000000000000"),
				p2 = new Guid("00000000-0000-0000-0000-000000000000"),
				p3 = new Guid("9B13DD08-93BA-41EF-A624-77407A388164")
			}, null, null, null);
			db.Execute("INSERT OR REPLACE INTO [Template_Attributes] ([Id], [SiteId], [FolderId], [DataType], [Formular], [Color], [Position], [IsShow], [CreatedTime], [UpdatedTime], [CreatedBy], [IsSearch], [AttributeId], [Note], [IsPrimary])\r\n                     VALUES (@p0, 0, @p1, 0, '', '', 36, 1, '2019-10-09 20:30:12.090', NULL, @p2, 0, @p3, 'Năm hiện tại', 0)", new
			{
				p0 = new Guid("F2749D40-83BD-437B-A2FA-4E1927277E47"),
				p1 = new Guid("00000000-0000-0000-0000-000000000000"),
				p2 = new Guid("00000000-0000-0000-0000-000000000000"),
				p3 = new Guid("7AAA935D-48A7-4CA8-BDEB-6E872EFAB40D")
			}, null, null, null);
			db.Execute("INSERT OR REPLACE INTO [Template_Attributes] ([Id], [SiteId], [FolderId], [DataType], [Formular], [Color], [Position], [IsShow], [CreatedTime], [UpdatedTime], [CreatedBy], [IsSearch], [AttributeId], [Note], [IsPrimary])\r\n                     VALUES (@p0, 0, @p1, 0, '', '', 37, 1, '2019-10-09 20:30:12.090', NULL, @p2, 0, @p3, 'Chênh lệch', 0)", new
			{
				p0 = new Guid("42411995-4BD1-4EA5-B654-506505515709"),
				p1 = new Guid("00000000-0000-0000-0000-000000000000"),
				p2 = new Guid("00000000-0000-0000-0000-000000000000"),
				p3 = new Guid("14C7F974-6483-480C-855F-D13FADBE1F4D")
			}, null, null, null);
			db.Execute("INSERT OR REPLACE INTO [Template_Attributes] ([Id], [SiteId], [FolderId], [DataType], [Formular], [Color], [Position], [IsShow], [CreatedTime], [UpdatedTime], [CreatedBy], [IsSearch], [AttributeId], [Note], [IsPrimary])\r\n                     VALUES (@p0, 0, @p1, 0, '', '', 38, 1, '2019-10-09 20:30:12.090', NULL, @p2, 0, @p3, 'Nhập số tiền phải thu', 0)", new
			{
				p0 = new Guid("44E3B296-8904-4BCB-BA31-CA694160E60A"),
				p1 = new Guid("00000000-0000-0000-0000-000000000000"),
				p2 = new Guid("00000000-0000-0000-0000-000000000000"),
				p3 = new Guid("69CFFCB0-42B9-49B3-86C8-58DF4047A0E8")
			}, null, null, null);
			db.Execute("INSERT OR REPLACE INTO [Template_Attributes] ([Id], [SiteId], [FolderId], [DataType], [Formular], [Color], [Position], [IsShow], [CreatedTime], [UpdatedTime], [CreatedBy], [IsSearch], [AttributeId], [Note], [IsPrimary])\r\n                     VALUES (@p0, 0, @p1, 0, '', '', 39, 1, '2019-10-09 20:30:12.090', NULL, @p2, 0, @p3, 'Nhập số tiền phải chi', 0)", new
			{
				p0 = new Guid("1EF674A3-72E7-4610-80B0-6837077FC3FD"),
				p1 = new Guid("00000000-0000-0000-0000-000000000000"),
				p2 = new Guid("00000000-0000-0000-0000-000000000000"),
				p3 = new Guid("7F5D9930-E5D6-4EDC-BD69-0E9B49632D9C")
			}, null, null, null);
		}
		if (db.QueryFirstOrDefault<int?>("SELECT COUNT(*) FROM Template_Attributes T INNER JOIN Client_Attributes C ON C.Id = T.AttributeId WHERE T.SiteId = 0 AND T.FolderId = @p0", new
		{
			p0 = new Guid("00000000-0000-0000-0000-000000000000")
		}, null, null, null) != 39)
		{
			db.Execute("DELETE FROM Client_Attributes WHERE Id IN (SELECT T.AttributeId FROM Template_Attributes T INNER JOIN Client_Attributes C ON C.Id = T.AttributeId WHERE T.SiteId = 0 AND T.FolderId = @p0);", new
			{
				p0 = new Guid("00000000-0000-0000-0000-000000000000")
			}, null, null, null);
			db.Execute("INSERT OR REPLACE INTO [Client_Attributes] ([Id], [SiteId], [Title], [CreatedTime], [UpdatedTime], [CreatedBy])\r\n                VALUES (@p0, 0, 'Số tờ 10 000', '2019-10-08 01:07:01.660', NULL, @p1)", new
			{
				p0 = new Guid("235D70AD-5F6D-42D0-A7FC-2DFBE0F488EF"),
				p1 = new Guid("00000000-0000-0000-0000-000000000000")
			}, null, null, null);
			db.Execute("INSERT OR REPLACE INTO [Client_Attributes] ([Id], [SiteId], [Title], [CreatedTime], [UpdatedTime], [CreatedBy])\r\n                VALUES (@p0, 0, 'Ngày cấp', '2017-09-12 21:13:22.643', NULL, @p1)", new
			{
				p0 = new Guid("856562A6-DDA1-4EE6-8616-DD11169157C3"),
				p1 = new Guid("00000000-0000-0000-0000-000000000000")
			}, null, null, null);
			db.Execute("INSERT OR REPLACE INTO [Client_Attributes] ([Id], [SiteId], [Title], [CreatedTime], [UpdatedTime], [CreatedBy])\r\n                VALUES (@p0, 0, 'Thành tiền 10 000', '2019-10-08 01:08:44.657', NULL, @p1)", new
			{
				p0 = new Guid("7668C382-8646-4B98-A488-A7B58C90EE8F"),
				p1 = new Guid("00000000-0000-0000-0000-000000000000")
			}, null, null, null);
			db.Execute("INSERT OR REPLACE INTO [Client_Attributes] ([Id], [SiteId], [Title], [CreatedTime], [UpdatedTime], [CreatedBy])\r\n                VALUES (@p0, 0, 'Bằng chữ', '2017-09-12 21:13:15.750', NULL, @p1)", new
			{
				p0 = new Guid("75DD1B32-EE85-4F98-B788-5A2C9DAE808B"),
				p1 = new Guid("00000000-0000-0000-0000-000000000000")
			}, null, null, null);
			db.Execute("INSERT OR REPLACE INTO [Client_Attributes] ([Id], [SiteId], [Title], [CreatedTime], [UpdatedTime], [CreatedBy])\r\n                VALUES (@p0, 0, 'Số tờ 5 000', '2019-10-08 01:07:10.077', NULL, @p1)", new
			{
				p0 = new Guid("D328128A-91D2-4C82-BE4D-E2D376E3877F"),
				p1 = new Guid("00000000-0000-0000-0000-000000000000")
			}, null, null, null);
			db.Execute("INSERT OR REPLACE INTO [Client_Attributes] ([Id], [SiteId], [Title], [CreatedTime], [UpdatedTime], [CreatedBy])\r\n                VALUES (@p0, 0, 'Thành tiền 20 000', '2019-10-08 01:08:39.193', NULL, @p1)", new
			{
				p0 = new Guid("E1E8ABC8-922B-49F0-AA91-7259AB4532B3"),
				p1 = new Guid("00000000-0000-0000-0000-000000000000")
			}, null, null, null);
			db.Execute("INSERT OR REPLACE INTO [Client_Attributes] ([Id], [SiteId], [Title], [CreatedTime], [UpdatedTime], [CreatedBy])\r\n                VALUES (@p0, 0, 'Số tờ 1 000', '2019-10-08 01:07:22.277', NULL, @p1)", new
			{
				p0 = new Guid("3724D1D6-FE9C-470F-9347-2100972AC4D9"),
				p1 = new Guid("00000000-0000-0000-0000-000000000000")
			}, null, null, null);
			db.Execute("INSERT OR REPLACE INTO [Client_Attributes] ([Id], [SiteId], [Title], [CreatedTime], [UpdatedTime], [CreatedBy])\r\n                VALUES (@p0, 0, 'Tổng cộng', '2019-10-09 20:29:53.533', NULL, @p1)", new
			{
				p0 = new Guid("D2963825-EF00-4F19-8E42-D3F8802828CA"),
				p1 = new Guid("00000000-0000-0000-0000-000000000000")
			}, null, null, null);
			db.Execute("INSERT OR REPLACE INTO [Client_Attributes] ([Id], [SiteId], [Title], [CreatedTime], [UpdatedTime], [CreatedBy])\r\n                VALUES (@p0, 0, 'Số tờ 100 000', '2019-10-08 01:06:40.680', NULL, @p1)", new
			{
				p0 = new Guid("DCDDE877-71D6-4F5F-9ED4-579E77DCFED5"),
				p1 = new Guid("00000000-0000-0000-0000-000000000000")
			}, null, null, null);
			db.Execute("INSERT OR REPLACE INTO [Client_Attributes] ([Id], [SiteId], [Title], [CreatedTime], [UpdatedTime], [CreatedBy])\r\n                VALUES (@p0, 0, 'Số tờ 500 000', '2019-10-08 01:06:22.823', NULL, @p1)", new
			{
				p0 = new Guid("7C722CCD-02EF-4C48-8FC6-1813FCA4E1D5"),
				p1 = new Guid("00000000-0000-0000-0000-000000000000")
			}, null, null, null);
			db.Execute("INSERT OR REPLACE INTO [Client_Attributes] ([Id], [SiteId], [Title], [CreatedTime], [UpdatedTime], [CreatedBy])\r\n                VALUES (@p0, 0, 'Thành tiền 200', '2019-10-08 01:09:18.327', NULL, @p1)", new
			{
				p0 = new Guid("08A75028-5125-45AF-9DE4-DF81288C9DE0"),
				p1 = new Guid("00000000-0000-0000-0000-000000000000")
			}, null, null, null);
			db.Execute("INSERT OR REPLACE INTO [Client_Attributes] ([Id], [SiteId], [Title], [CreatedTime], [UpdatedTime], [CreatedBy])\r\n                VALUES (@p0, 0, 'Thành tiền 5 000', '2019-10-08 01:08:51.650', NULL, @p1)", new
			{
				p0 = new Guid("80E1F24E-0DF8-4873-8852-9E03A1CE99AF"),
				p1 = new Guid("00000000-0000-0000-0000-000000000000")
			}, null, null, null);
			db.Execute("INSERT OR REPLACE INTO [Client_Attributes] ([Id], [SiteId], [Title], [CreatedTime], [UpdatedTime], [CreatedBy])\r\n                VALUES (@p0, 0, 'CMND', '2017-09-12 21:13:21.810', NULL, @p1)", new
			{
				p0 = new Guid("03D2780D-2458-4474-915F-C36F99784137"),
				p1 = new Guid("00000000-0000-0000-0000-000000000000")
			}, null, null, null);
			db.Execute("INSERT OR REPLACE INTO [Client_Attributes] ([Id], [SiteId], [Title], [CreatedTime], [UpdatedTime], [CreatedBy])\r\n                VALUES (@p0, 0, 'Số tờ 200 000', '2019-10-08 01:06:35.267', NULL, @p1)", new
			{
				p0 = new Guid("BF1ACB8C-A47F-4A82-BF71-F40530AF5AF6"),
				p1 = new Guid("00000000-0000-0000-0000-000000000000")
			}, null, null, null);
			db.Execute("INSERT OR REPLACE INTO [Client_Attributes] ([Id], [SiteId], [Title], [CreatedTime], [UpdatedTime], [CreatedBy])\r\n                VALUES (@p0, 0, 'Số tờ 2 000', '2019-10-08 01:07:15.343', NULL, @p1)", new
			{
				p0 = new Guid("EB410A17-CAAE-4C6B-8D87-34307F9B557A"),
				p1 = new Guid("00000000-0000-0000-0000-000000000000")
			}, null, null, null);
			db.Execute("INSERT OR REPLACE INTO [Client_Attributes] ([Id], [SiteId], [Title], [CreatedTime], [UpdatedTime], [CreatedBy])\r\n                VALUES (@p0, 0, 'Thành tiền 500', '2019-10-08 01:09:10.163', NULL, @p1)", new
			{
				p0 = new Guid("AE8EF908-2D4C-4CC9-96DE-D890665C6530"),
				p1 = new Guid("00000000-0000-0000-0000-000000000000")
			}, null, null, null);
			db.Execute("INSERT OR REPLACE INTO [Client_Attributes] ([Id], [SiteId], [Title], [CreatedTime], [UpdatedTime], [CreatedBy])\r\n                VALUES (@p0, 0, 'Thành tiền 100', '2019-10-08 01:09:25.313', NULL, @p1)", new
			{
				p0 = new Guid("685D9DDE-341F-48AD-AC7B-AD4B354A8F50"),
				p1 = new Guid("00000000-0000-0000-0000-000000000000")
			}, null, null, null);
			db.Execute("INSERT OR REPLACE INTO [Client_Attributes] ([Id], [SiteId], [Title], [CreatedTime], [UpdatedTime], [CreatedBy])\r\n                VALUES (@p0, 0, 'Địa chỉ', '2017-09-12 21:13:22.080', NULL, @p1)", new
			{
				p0 = new Guid("E0F8ADAF-998B-4CA4-90E6-C8822E7E5C42"),
				p1 = new Guid("00000000-0000-0000-0000-000000000000")
			}, null, null, null);
			db.Execute("INSERT OR REPLACE INTO [Client_Attributes] ([Id], [SiteId], [Title], [CreatedTime], [UpdatedTime], [CreatedBy])\r\n                VALUES (@p0, 0, 'Thành tiền 200 000', '2019-10-08 01:08:16.337', NULL, @p1)", new
			{
				p0 = new Guid("C8DE7AFA-EDA6-4477-8586-A4496AB8F3D5"),
				p1 = new Guid("00000000-0000-0000-0000-000000000000")
			}, null, null, null);
			db.Execute("INSERT OR REPLACE INTO [Client_Attributes] ([Id], [SiteId], [Title], [CreatedTime], [UpdatedTime], [CreatedBy])\r\n                VALUES (@p0, 0, 'Số tờ 500', '2019-10-08 01:07:31.720', NULL, @p1)", new
			{
				p0 = new Guid("CCD08876-0606-422B-BB35-9CE4538C4C13"),
				p1 = new Guid("00000000-0000-0000-0000-000000000000")
			}, null, null, null);
			db.Execute("INSERT OR REPLACE INTO [Client_Attributes] ([Id], [SiteId], [Title], [CreatedTime], [UpdatedTime], [CreatedBy])\r\n                VALUES (@p0, 0, 'Tên khách hàng', '2017-09-12 21:13:20.990', NULL, @p1)", new
			{
				p0 = new Guid("49FF1F0E-6717-4127-B60A-AF3034DE588A"),
				p1 = new Guid("00000000-0000-0000-0000-000000000000")
			}, null, null, null);
			db.Execute("INSERT OR REPLACE INTO [Client_Attributes] ([Id], [SiteId], [Title], [CreatedTime], [UpdatedTime], [CreatedBy])\r\n                VALUES (@p0, 0, 'Thành tiền 50 000', '2019-10-08 01:08:30.517', NULL, @p1)", new
			{
				p0 = new Guid("B92443B4-FBA4-4AED-A294-6A74D25EC5BF"),
				p1 = new Guid("00000000-0000-0000-0000-000000000000")
			}, null, null, null);
			db.Execute("INSERT OR REPLACE INTO [Client_Attributes] ([Id], [SiteId], [Title], [CreatedTime], [UpdatedTime], [CreatedBy])\r\n                VALUES (@p0, 0, 'Thành tiền 1 000', '2019-10-08 01:09:03.033', NULL, @p1)", new
			{
				p0 = new Guid("B74DC86B-6CAE-48D8-B31A-A2E06D44EB94"),
				p1 = new Guid("00000000-0000-0000-0000-000000000000")
			}, null, null, null);
			db.Execute("INSERT OR REPLACE INTO [Client_Attributes] ([Id], [SiteId], [Title], [CreatedTime], [UpdatedTime], [CreatedBy])\r\n                VALUES (@p0, 0, 'Số tờ 50 000', '2019-10-08 01:06:46.533', NULL, @p1)", new
			{
				p0 = new Guid("A04CE600-6BF0-48B2-B340-584579839AAA"),
				p1 = new Guid("00000000-0000-0000-0000-000000000000")
			}, null, null, null);
			db.Execute("INSERT OR REPLACE INTO [Client_Attributes] ([Id], [SiteId], [Title], [CreatedTime], [UpdatedTime], [CreatedBy])\r\n                VALUES (@p0, 0, 'Thành tiền 2 000', '2019-10-08 01:08:57.563', NULL, @p1)", new
			{
				p0 = new Guid("28F3607F-B6C4-4EB6-AF52-BAAD90656C68"),
				p1 = new Guid("00000000-0000-0000-0000-000000000000")
			}, null, null, null);
			db.Execute("INSERT OR REPLACE INTO [Client_Attributes] ([Id], [SiteId], [Title], [CreatedTime], [UpdatedTime], [CreatedBy])\r\n                VALUES (@p0, 0, 'Số tờ 100', '2019-10-08 01:07:46.203', NULL, @p1)", new
			{
				p0 = new Guid("CD4452F1-227B-4D6B-905D-83D83A28B670"),
				p1 = new Guid("00000000-0000-0000-0000-000000000000")
			}, null, null, null);
			db.Execute("INSERT OR REPLACE INTO [Client_Attributes] ([Id], [SiteId], [Title], [CreatedTime], [UpdatedTime], [CreatedBy])\r\n                VALUES (@p0, 0, 'Nội dung', '2019-10-08 01:05:24.130', NULL, @p1)", new
			{
				p0 = new Guid("083B0D87-DB74-4689-B340-ECFB68749638"),
				p1 = new Guid("00000000-0000-0000-0000-000000000000")
			}, null, null, null);
			db.Execute("INSERT OR REPLACE INTO [Client_Attributes] ([Id], [SiteId], [Title], [CreatedTime], [UpdatedTime], [CreatedBy])\r\n                VALUES (@p0, 0, 'Số tờ 200', '2019-10-08 01:07:38.390', NULL, @p1)", new
			{
				p0 = new Guid("E6830F11-FCF3-400F-836B-8B6E38BBEBF2"),
				p1 = new Guid("00000000-0000-0000-0000-000000000000")
			}, null, null, null);
			db.Execute("INSERT OR REPLACE INTO [Client_Attributes] ([Id], [SiteId], [Title], [CreatedTime], [UpdatedTime], [CreatedBy])\r\n                VALUES (@p0, 0, 'Thành tiền 500 000', '2019-10-08 01:08:10.547', NULL, @p1)", new
			{
				p0 = new Guid("04C530C1-9491-47DB-87B3-E0BDBAC34553"),
				p1 = new Guid("00000000-0000-0000-0000-000000000000")
			}, null, null, null);
			db.Execute("INSERT OR REPLACE INTO [Client_Attributes] ([Id], [SiteId], [Title], [CreatedTime], [UpdatedTime], [CreatedBy])\r\n                VALUES (@p0, 0, 'Số tờ 20 000', '2019-10-08 01:06:54.697', NULL, @p1)", new
			{
				p0 = new Guid("82E85ECE-6FE2-4397-8E14-CF19AD20C684"),
				p1 = new Guid("00000000-0000-0000-0000-000000000000")
			}, null, null, null);
			db.Execute("INSERT OR REPLACE INTO [Client_Attributes] ([Id], [SiteId], [Title], [CreatedTime], [UpdatedTime], [CreatedBy])\r\n                VALUES (@p0, 0, 'Thành tiền 100 000', '2019-10-08 01:08:22.400', NULL, @p1)", new
			{
				p0 = new Guid("CA8DC240-AFA1-4C97-84C7-24A3321A85DE"),
				p1 = new Guid("00000000-0000-0000-0000-000000000000")
			}, null, null, null);
			db.Execute("INSERT OR REPLACE INTO [Client_Attributes] ([Id], [SiteId], [Title], [CreatedTime], [UpdatedTime], [CreatedBy])\r\n                VALUES (@p0, 0, 'Số điện thoại', '2017-09-12 21:13:16.427', NULL, @p1)", new
			{
				p0 = new Guid("F4175893-5EA5-4550-AF44-67D5D110F87B"),
				p1 = new Guid("00000000-0000-0000-0000-000000000000")
			}, null, null, null);
			db.Execute("INSERT OR REPLACE INTO [Client_Attributes] ([Id], [SiteId], [Title], [CreatedTime], [UpdatedTime], [CreatedBy])\r\n                VALUES (@p0, 0, 'Nơi cấp', '2017-09-12 21:13:13.037', NULL, @p1)", new
			{
				p0 = new Guid("255D0D76-DCBF-40E4-A292-2527425E4A89"),
				p1 = new Guid("00000000-0000-0000-0000-000000000000")
			}, null, null, null);
			db.Execute("INSERT OR REPLACE INTO [Client_Attributes] ([Id], [SiteId], [Title], [CreatedTime], [UpdatedTime], [CreatedBy])\r\n                VALUES (@p0, 0, 'Ngày', '2017-09-12 21:13:13.037', NULL, @p1)", new
			{
				p0 = new Guid("95A13867-59A0-4EF8-B2B0-5F9DD89D282D"),
				p1 = new Guid("00000000-0000-0000-0000-000000000000")
			}, null, null, null);
			db.Execute("INSERT OR REPLACE INTO [Client_Attributes] ([Id], [SiteId], [Title], [CreatedTime], [UpdatedTime], [CreatedBy])\r\n                VALUES (@p0, 0, 'Tháng', '2017-09-12 21:13:13.037', NULL, @p1)", new
			{
				p0 = new Guid("9B13DD08-93BA-41EF-A624-77407A388164"),
				p1 = new Guid("00000000-0000-0000-0000-000000000000")
			}, null, null, null);
			db.Execute("INSERT OR REPLACE INTO [Client_Attributes] ([Id], [SiteId], [Title], [CreatedTime], [UpdatedTime], [CreatedBy])\r\n                VALUES (@p0, 0, 'Năm', '2017-09-12 21:13:13.037', NULL, @p1)", new
			{
				p0 = new Guid("7AAA935D-48A7-4CA8-BDEB-6E872EFAB40D"),
				p1 = new Guid("00000000-0000-0000-0000-000000000000")
			}, null, null, null);
			db.Execute("INSERT OR REPLACE INTO [Client_Attributes] ([Id], [SiteId], [Title], [CreatedTime], [UpdatedTime], [CreatedBy])\r\n                VALUES (@p0, 0, 'Chênh lệch', '2017-09-12 21:13:13.037', NULL, @p1)", new
			{
				p0 = new Guid("14C7F974-6483-480C-855F-D13FADBE1F4D"),
				p1 = new Guid("00000000-0000-0000-0000-000000000000")
			}, null, null, null);
			db.Execute("INSERT OR REPLACE INTO [Client_Attributes] ([Id], [SiteId], [Title], [CreatedTime], [UpdatedTime], [CreatedBy])\r\n                VALUES (@p0, 0, 'Nhập số tiền phải thu', '2017-09-12 21:13:13.037', NULL, @p1)", new
			{
				p0 = new Guid("69CFFCB0-42B9-49B3-86C8-58DF4047A0E8"),
				p1 = new Guid("00000000-0000-0000-0000-000000000000")
			}, null, null, null);
			db.Execute("INSERT OR REPLACE INTO [Client_Attributes] ([Id], [SiteId], [Title], [CreatedTime], [UpdatedTime], [CreatedBy])\r\n                VALUES (@p0, 0, 'Nhập số tiền phải chi', '2017-09-12 21:13:13.037', NULL, @p1)", new
			{
				p0 = new Guid("7F5D9930-E5D6-4EDC-BD69-0E9B49632D9C"),
				p1 = new Guid("00000000-0000-0000-0000-000000000000")
			}, null, null, null);
		}
		db.Execute("UPDATE Client_Attributes SET Title = @p0 WHERE Id = @p1 AND Title = @p2", new
		{
			p0 = "Chênh lệch",
			p1 = new Guid("14C7F974-6483-480C-855F-D13FADBE1F4D"),
			p2 = "Chệnh lệch"
		}, null, null, null);
		IEnumerable<object> enumerable = db.Query<object>("select FileName, min(CreatedTime) MinCreatedTime, count(FileName) Record from Template_Documents\r\n                where IsFromServer = 1\r\n\t\t\t\tGroup by FileName\r\n\t\t\t\tHAVING count(FileName)>1 AND COUNT(DISTINCT FileId)>1\r\n\t\t\t\tORDER BY FileName", null, null, buffered: true, null, null);
		if (enumerable.Count() > 0)
		{
			foreach (dynamic item in enumerable)
			{
				string fileId = db.QueryFirstOrDefault<TemplateDocumentEntity>("\r\n                    select td.*\r\n                    from Template_Documents td\r\n                     WHERE FileName = @p0 AND IsFromServer = 1 AND CreatedTime = @p1\r\n                ", new
				{
					p0 = (object)item.FileName,
					p1 = (object)item.MinCreatedTime
				}, null, null, null).FileId;
				db.Execute("\r\n                            update Template_Documents set FileId = @p0\r\n                            WHERE FileName = @p1 AND IsFromServer = 1\r\n                        ", new
				{
					p0 = fileId,
					p1 = (object)item.FileName
				}, null, null, null);
			}
		}
		if (!db.QueryFirstOrDefault<int?>("SELECT 1 FROM App_Settings WHERE KEY = 'App_Time'", null, null, null, null).HasValue)
		{
			db.Execute("INSERT INTO [App_Settings] ([Id], [SiteId], [Key], [Value], [Description], [CreatedBy], [CreatedTime])\r\n                        VALUES (@p0, 0, 'App_Time', '43200', NULL, @p1, @p2)\r\n                    ", new
			{
				p0 = Guid.NewGuid(),
				p1 = Guid.Empty,
				p2 = DateTime.Now
			}, null, null, null);
		}
		if (!db.QueryFirstOrDefault<int?>("SELECT 1 FROM App_Settings WHERE KEY = 'App_ReadTextSpecial'", null, null, null, null).HasValue)
		{
			db.Execute("INSERT INTO [App_Settings] ([Id], [SiteId], [Key], [Value], [Description], [CreatedBy], [CreatedTime])\r\n                        VALUES (@p0, 0, 'App_ReadTextSpecial', '0', NULL, @p1, @p2)\r\n                    ", new
			{
				p0 = Guid.NewGuid(),
				p1 = Guid.Empty,
				p2 = DateTime.Now
			}, null, null, null);
		}
		if (!db.QueryFirstOrDefault<int?>("SELECT 1 FROM App_Settings WHERE KEY = 'App_HideMenuSync'", null, null, null, null).HasValue)
		{
			db.Execute("INSERT INTO [App_Settings] ([Id], [SiteId], [Key], [Value], [Description], [CreatedBy], [CreatedTime])\r\n                        VALUES (@p0, 0, 'App_HideMenuSync', '0', NULL, @p1, @p2)\r\n                    ", new
			{
				p0 = Guid.NewGuid(),
				p1 = Guid.Empty,
				p2 = DateTime.Now
			}, null, null, null);
		}
		if (!db.QueryFirstOrDefault<int?>("SELECT 1 FROM App_Settings WHERE KEY = 'App_SetupFileName'", null, null, null, null).HasValue)
		{
			db.Execute("INSERT INTO [App_Settings] ([Id], [SiteId], [Key], [Value], [Description], [CreatedBy], [CreatedTime])\r\n                        VALUES (@p0, 0, 'App_IsSetupFileName', '0', NULL, @p1, @p2)\r\n                    ", new
			{
				p0 = Guid.NewGuid(),
				p1 = Guid.Empty,
				p2 = DateTime.Now
			}, null, null, null);
		}
		if (!db.QueryFirstOrDefault<int?>("SELECT 1 FROM App_Settings WHERE KEY = 'App_SetupFileName'", null, null, null, null).HasValue)
		{
			db.Execute("INSERT INTO [App_Settings] ([Id], [SiteId], [Key], [Value], [Description], [CreatedBy], [CreatedTime])\r\n                        VALUES (@p0, 0, 'App_SetupFileName', '', NULL, @p1, @p2)\r\n                    ", new
			{
				p0 = Guid.NewGuid(),
				p1 = Guid.Empty,
				p2 = DateTime.Now
			}, null, null, null);
		}
		List<InforModel> list = db.Query<InforModel>("select \r\n                    g.Id\r\n                    , ref.Id as RefId\r\n                    , ref.Title as [Name]\r\n                    , g.Value as [Value]\r\n                    , ref.[Default] as RefValue\r\n                    from Info_Ref_Generals ref \r\n                    left join Info_Generals g on ref.Id = g.RefId\r\n                    where trim(trim(g.[Value]),'|') like '%_|_%'", null, null, buffered: true, null, null).ToList();
		if (list.Count > 0)
		{
			foreach (InforModel item2 in list)
			{
				string text = item2.Value.Trim().Split('|').FirstOrDefault((string q) => string.IsNullOrWhiteSpace(q));
				if (string.IsNullOrWhiteSpace(text))
				{
					db.Execute("update Info_Generals set [Value] = @p0 where Id = @p1", new
					{
						p0 = text,
						p1 = item2.Id
					}, null, null, null);
				}
				if (item2.RefValue != item2.Value)
				{
					db.Execute("update Info_Ref_Generals set [Default] = @p0 where Id = @p1", new
					{
						p0 = item2.Value,
						p1 = item2.RefId
					}, null, null, null);
				}
			}
		}
		list = db.Query<InforModel>("select \r\n                    g.Id\r\n                    , ref.Id as RefId\r\n                    , ref.Title as [Name]\r\n                    , g.Value as [Value]\r\n                    , ref.[Default] as RefValue\r\n                    from Info_Ref_Generals ref \r\n                    left join Info_Generals g on ref.Id = g.RefId\r\n\t\t\t\t\twhere trim(trim(ref.[Default]),'|') not like '%|%' and trim(trim(g.[Value]),'|') != trim(trim(ref.[Default]),'|')", null, null, buffered: true, null, null).ToList();
		if (list.Count > 0)
		{
			foreach (InforModel item3 in list)
			{
				if (!string.IsNullOrWhiteSpace(item3.Value))
				{
					db.Execute("update Info_Generals set [Value] = @p0 where Id = @p1", new
					{
						p0 = item3.RefValue,
						p1 = item3.Id
					}, null, null, null);
				}
			}
		}
		list = db.Query<InforModel>("select \r\n                    g.Id\r\n                    , rf.Id as RefId\r\n                    , rf.Title as Name\r\n                    , g.Value as Value\r\n                    , rf.\"Default\" as RefValue\r\n                    from Info_Ref_Generals rf \r\n                    inner join Info_Generals g on rf.Id = g.RefId\r\n\t\t\t\t\twhere rf.\"Default\" like '%|%' and (g.Value like '%|%' or g.Value is null)", null, null, buffered: true, null, null).ToList();
		if (list.Count > 0)
		{
			foreach (InforModel item4 in list)
			{
				string p = item4.RefValue.Trim().Split('|').FirstOrDefault();
				db.Execute("update Info_Generals set [Value] = @p0 where Id = @p1", new
				{
					p0 = p,
					p1 = item4.Id
				}, null, null, null);
			}
		}
		list = db.Query<InforModel>("select \r\n                    g.Id\r\n                    , ref.Id as RefId\r\n                    , ref.Title as [Name]\r\n                    , g.Value as [Value]\r\n                    , ref.[Default] as RefValue\r\n                    from Info_Ref_Branches ref\r\n                    left join Info_Branches g on ref.Id = g.RefId\r\n                    where trim(trim(g.[Value]),'|') like '%_|_%'", null, null, buffered: true, null, null).ToList();
		if (list.Count > 0)
		{
			foreach (InforModel item5 in list)
			{
				string text2 = item5.Value.Trim().Split('|').FirstOrDefault((string q) => string.IsNullOrWhiteSpace(q));
				if (string.IsNullOrWhiteSpace(text2))
				{
					db.Execute("update Info_Branches set [Value] = @p0 where Id = @p1", new
					{
						p0 = text2,
						p1 = item5.Id
					}, null, null, null);
				}
				if (item5.RefValue != item5.Value)
				{
					db.Execute("update Info_Ref_Branches set [Default] = @p0 where Id = @p1", new
					{
						p0 = item5.Value,
						p1 = item5.RefId
					}, null, null, null);
				}
			}
		}
		list = db.Query<InforModel>("select \r\n                    g.Id\r\n                    , ref.Id as RefId\r\n                    , ref.Title as [Name]\r\n                    , g.Value as [Value]\r\n                    , ref.[Default] as RefValue\r\n                    from Info_Ref_Branches ref\r\n                    left join Info_Branches g on ref.Id = g.RefId\r\n                    where trim(trim(ref.[Default]),'|') not like '%_|_%' and trim(trim(g.[Value]),'|') != trim(trim(ref.[Default]),'|')", null, null, buffered: true, null, null).ToList();
		if (list.Count > 0)
		{
			foreach (InforModel item6 in list)
			{
				if (!string.IsNullOrWhiteSpace(item6.Value))
				{
					db.Execute("update Info_Branches set [Value] = @p0 where Id = @p1", new
					{
						p0 = item6.RefValue,
						p1 = item6.Id
					}, null, null, null);
				}
			}
		}
		list = db.Query<InforModel>("select \r\n                    g.Id\r\n                    , ref.Id as RefId\r\n                    , ref.Title as [Name]\r\n                    , g.Value as [Value]\r\n                    , ref.[Default] as RefValue\r\n                    from Info_Ref_Personals ref \r\n                    left join Info_Personals g on ref.Id = g.RefId \r\n                    where trim(trim(g.[Value]),'|') like '%_|_%'", null, null, buffered: true, null, null).ToList();
		if (list.Count > 0)
		{
			foreach (InforModel item7 in list)
			{
				string text3 = item7.Value.Trim().Split('|').FirstOrDefault((string q) => string.IsNullOrWhiteSpace(q));
				if (string.IsNullOrWhiteSpace(text3))
				{
					db.Execute("update Info_Personals set [Value] = @p0 where Id = @p1", new
					{
						p0 = text3,
						p1 = item7.Id
					}, null, null, null);
				}
				if (item7.RefValue != item7.Value)
				{
					db.Execute("update Info_Ref_Personals set [Default] = @p0 where Id = @p1", new
					{
						p0 = item7.Value,
						p1 = item7.RefId
					}, null, null, null);
				}
			}
		}
		list = db.Query<InforModel>("select \r\n                    g.Id\r\n                    , ref.Id as RefId\r\n                    , ref.Title as [Name]\r\n                    , g.Value as [Value]\r\n                    , ref.[Default] as RefValue\r\n                    from Info_Ref_Personals ref \r\n                    left join Info_Personals g on ref.Id = g.RefId \r\n                    where trim(trim(ref.[Default]),'|') not like '%_|_%' and trim(trim(g.[Value]),'|') != trim(trim(ref.[Default]),'|')", null, null, buffered: true, null, null).ToList();
		if (list.Count > 0)
		{
			foreach (InforModel item8 in list)
			{
				if (!string.IsNullOrWhiteSpace(item8.Value))
				{
					db.Execute("update Info_Personals set [Value] = @p0 where Id = @p1", new
					{
						p0 = item8.RefValue,
						p1 = item8.Id
					}, null, null, null);
				}
			}
		}
		if (db.QueryFirstOrDefault<int?>("SELECT COUNT(*) FROM App_QRCodeOption WHERE GroupId = 2", null, null, null, null) != 7)
		{
			db.Execute("DELETE FROM App_QRCodeOption WHERE GroupId = 2", null, null, null, null);
			db.Execute("INSERT INTO [App_QRCodeOption] ([Id], [GroupId], [OutSiteCode], [InsiteCode], [UpdatedTime]) VALUES (8, 2, 'Căn cước công dân', 'CMND', '2023-02-25 00:00:00.000')", null, null, null, null);
			db.Execute("INSERT INTO [App_QRCodeOption] ([Id], [GroupId], [OutSiteCode], [InsiteCode], [UpdatedTime]) VALUES (9, 2, 'Chứng minh nhân dân', '', '2023-02-25 00:00:00.000')", null, null, null, null);
			db.Execute("INSERT INTO [App_QRCodeOption] ([Id], [GroupId], [OutSiteCode], [InsiteCode], [UpdatedTime]) VALUES (10, 2, 'Họ và tên', 'Họ và tên', '2023-02-25 00:00:00.000')", null, null, null, null);
			db.Execute("INSERT INTO [App_QRCodeOption] ([Id], [GroupId], [OutSiteCode], [InsiteCode], [UpdatedTime]) VALUES (11, 2, 'Ngày sinh', 'Năm sinh', '2023-02-25 00:00:00.000')", null, null, null, null);
			db.Execute("INSERT INTO [App_QRCodeOption] ([Id], [GroupId], [OutSiteCode], [InsiteCode], [UpdatedTime]) VALUES (12, 2, 'Giới tính', 'Giới tính', '2023-02-25 00:00:00.000')", null, null, null, null);
			db.Execute("INSERT INTO [App_QRCodeOption] ([Id], [GroupId], [OutSiteCode], [InsiteCode], [UpdatedTime]) VALUES (13, 2, 'Nơi thường trú', 'Địa chỉ hiện tại', '2023-02-25 00:00:00.000')", null, null, null, null);
			db.Execute("INSERT INTO [App_QRCodeOption] ([Id], [GroupId], [OutSiteCode], [InsiteCode], [UpdatedTime]) VALUES (14, 2, 'Ngày cấp', 'Ngày cấp', '2023-02-25 00:00:00.000')", null, null, null, null);
		}
		if (db.QueryFirstOrDefault<int?>("SELECT 1 FROM Template_Folders WHERE IsShowProjectButton = 1 AND IFNULL(IsShowCategoryType, 0) = 0 LIMIT 1", null, null, null, null).HasValue)
		{
			foreach (TemplateFolderEntity item9 in db.Query<TemplateFolderEntity>("SELECT * FROM Template_Folders WHERE IsShowProjectButton = 1 AND IFNULL(IsShowCategoryType, 0) = 0", null, null, buffered: true, null, null).ToList())
			{
				TemplateDocumentEntity templateDocumentEntity = new TemplateDocumentEntity
				{
					FolderId = item9.Id,
					Id = Guid.NewGuid(),
					Color = null,
					CreatedBy = item9.CreatedBy,
					CreatedTime = item9.CreatedTime,
					FileId = item9.SelectedFolderId.GetValueOrDefault().ToString(),
					FileName = "Tất cả thư mục",
					FromFileType = 2,
					IsMultiPrint = false,
					IsPdf = false,
					IsShow = true,
					IsShowBreakLine = false,
					MultiPrintAssetCode = null,
					Note = null,
					Position = db.QueryFirstOrDefault<int?>("SELECT MAX(\"Position\") FROM Template_Documents td WHERE td.FolderId = @p0", new
					{
						p0 = item9.Id
					}, null, null, null).GetValueOrDefault() + 1,
					SiteId = 0,
					Title = "Mẫu biểu chung"
				};
				if (item9.SelectedFolderId.GetValueOrDefault() != Guid.Empty)
				{
					File_FolderEntity file_FolderEntity = db.QueryFirstOrDefault<File_FolderEntity>("SELECT * FROM File_Folders ff WHERE ff.Id = @p0", new
					{
						p0 = item9.SelectedFolderId.Value
					}, null, null, null);
					if (file_FolderEntity != null)
					{
						templateDocumentEntity.FileName = file_FolderEntity.Title;
						templateDocumentEntity.Title = file_FolderEntity.Title;
					}
				}
				if (!db.QueryFirstOrDefault<int?>("SELECT 1 FROM Template_Documents \r\n                        WHERE FromFileType = @p0 \r\n                        AND FolderId = @p1 \r\n                        AND Title = @p2 \r\n                        AND FileName  = @p3 \r\n                        AND FileId = @p4", new
				{
					p0 = 2,
					p1 = templateDocumentEntity.FolderId,
					p2 = templateDocumentEntity.Title,
					p3 = templateDocumentEntity.FileName,
					p4 = templateDocumentEntity.FileId
				}, null, null, null).HasValue)
				{
					db.Insert(templateDocumentEntity, null, null);
				}
				item9.IsShowProjectButton = false;
				item9.SelectedFolderId = null;
				db.Update(item9, null, null);
			}
		}
		db.Execute("UPDATE Template_Folders SET IsShowProjectButton = 0 WHERE IsShowProjectButton = 1 AND IFNULL(IsShowCategoryType, 0) = 1", null, null, null, null);
		if (!string.IsNullOrWhiteSpace(appVersion))
		{
			db.Execute("delete from Update_Versions", null, null, null, null);
			Update_VersionEntity entityToInsert = new Update_VersionEntity
			{
				Id = Guid.Empty,
				CreatedBy = Guid.Empty,
				CreatedTime = DateTime.Now,
				Note = "APC Update Data",
				SiteId = 0,
				Content = "APC Update Data",
				VerNumber = VersionHelper.ToLegacyNumber(appVersion),
				Version = appVersion
			};
			db.Insert(entityToInsert, null, null);
		}
	}

	public byte[] GetUpdateDb(UserModel user, CreateUpdateModel createUpdate)
	{
		byte[] result = null;
		FileInfo fileInfo = new FileInfo(_connection.SqliteName);
		if (!fileInfo.Exists)
		{
			return null;
		}
		HashSet<string> allowedTables = GetUpdateDbAllowedTables(createUpdate);
		string text = $"{fileInfo.DirectoryName}\\{DateTime.Now.ToFileTime()}.db";
		try
		{
			// Sao chép nhất quán (an toàn cả khi DB đang mở) thay cho File.Copy.
			using (SQLiteConnection source = new SQLiteConnection(_connection.GetSqliteCon()))
			using (SQLiteConnection sQLiteConnection = new SQLiteConnection("Data Source=" + text + ";Version=3;Pooling=False"))
			{
				source.Open();
				if (createUpdate.PhuongAn)
				{
					// DB chưa từng mở tính năng Phương án vẫn có bảng rỗng trong gói (máy nhận hiểu là "không có mẫu nào").
					Daos.PhuongAn.PhuongAnSchema.Ensure(source);
				}
				sQLiteConnection.Open();
				source.BackupDatabase(sQLiteConnection, "main", "main", -1, null, 0);
				// Whitelist: xoá MỌI bảng không nằm trong danh sách được phép phát hành,
				// để bảng mới (vd. Client_Money chứa CCCD/SĐT khách hàng) không bao giờ lọt vào gói.
				List<string> tables = sQLiteConnection.Query<string>("select name from sqlite_master where type = 'table' and name not like 'sqlite_%'", null, null, buffered: true, null, null).ToList();
				foreach (string table in tables)
				{
					if (!allowedTables.Contains(table))
					{
						sQLiteConnection.Execute("drop table [" + table.Replace("]", "]]") + "]", null, null, null, null);
					}
				}
				sQLiteConnection.Execute("vacuum", null, null, null, null);
			}
			result = FileHelper.ReadFile(text, out var _);
		}
		finally
		{
			try
			{
				if (File.Exists(text))
				{
					File.Delete(text);
				}
			}
			catch (Exception ex)
			{
				ApcLog.Logger.Error(ex);
			}
		}
		return result;
	}

	private static HashSet<string> GetUpdateDbAllowedTables(CreateUpdateModel createUpdate)
	{
		// Phải khớp với danh sách bảng mà UpdateBusiness.InternalUpdate đọc từ Update.db.
		HashSet<string> hashSet = new HashSet<string>(StringComparer.OrdinalIgnoreCase) { "Update_Versions" };
		if (createUpdate.Branch)
		{
			hashSet.UnionWith(new string[3] { "Info_Sites", "Info_Ref_Branches", "Info_Branches" });
		}
		if (createUpdate.General)
		{
			hashSet.UnionWith(new string[2] { "Info_Ref_Generals", "Info_Generals" });
		}
		if (createUpdate.Personal)
		{
			hashSet.UnionWith(new string[2] { "Info_Ref_Personals", "Info_Personals" });
		}
		if (createUpdate.ImExport)
		{
			hashSet.UnionWith(new string[3] { "Export_Templates", "Client_Import_Attributes", "Import_Excel_Templates" });
		}
		if (createUpdate.FolderAndDoc)
		{
			hashSet.UnionWith(new string[14]
			{
				"Utility_Letters", "Template_Groups", "Template_Folders", "Template_Documents", "Template_Categories", "Template_Attributes", "Template_Assets", "Template_AssetCategories", "Template_AssetAttributes", "File_Folders",
				"File_Files", "Client_AttributeSearchs", "Client_Attributes", "Client_AssetAttributes"
			});
		}
		if (createUpdate.Clipboard)
		{
			hashSet.UnionWith(new string[2] { "App_ClipboardGroupOption", "App_ClipboardOption" });
		}
		if (createUpdate.QRCode)
		{
			hashSet.UnionWith(new string[2] { "App_QRCodeGroupOption", "App_QRCodeOption" });
		}
		if (createUpdate.PhuongAn)
		{
			// Client_PhuongAn (phương án của từng hồ sơ) KHÔNG đồng bộ.
			hashSet.UnionWith(new string[2] { "PA_Templates", "PA_TemplateFolders" });
		}
		return hashSet;
	}

	private static readonly HashSet<string> UpdatableTables = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
	{
		"Info_Sites", "Info_Ref_Branches", "Info_Branches", "Info_Ref_Generals", "Info_Generals", "Info_Ref_Personals", "Info_Personals", "Export_Templates", "Client_Import_Attributes", "Import_Excel_Templates",
		"Utility_Letters", "Template_Groups", "Template_Folders", "Template_Documents", "Template_Categories", "Template_Attributes", "Template_Assets", "Template_AssetCategories", "Template_AssetAttributes", "File_Folders",
		"File_Files", "Client_AttributeSearchs", "Client_Attributes", "Client_AssetAttributes", "App_ClipboardGroupOption", "App_ClipboardOption", "App_QRCodeGroupOption", "App_QRCodeOption"
	};

	private static void EnsureUpdatableTable(string table)
	{
		if (table == null || !UpdatableTables.Contains(table))
		{
			throw new ArgumentException("Bảng không được phép cập nhật: " + table);
		}
	}

	public ResponseModel UpdateData<T>(UserModel user, string table, List<T> data) where T : class
	{
		ResponseModel responseModel = new ResponseModel
		{
			Status = Status.Success
		};
		if (data == null || table.IsNullOrEmpty())
		{
			return responseModel;
		}
		try
		{
			EnsureUpdatableTable(table);
			BaseRepository.IsProcessing = true;
			using IDbConnection dbConnection = OpenDb();
			using IDbTransaction dbTransaction = dbConnection.BeginTransaction();
			dbConnection.Execute("delete from [" + table + "];", null, dbTransaction, null, null);
			dbConnection.Insert(data, dbTransaction, null);
			dbTransaction.Commit();
			return new ResponseModel
			{
				Status = Status.Success
			};
		}
		catch (Exception ex)
		{
			ApcLog.Logger.Error(ex);
			responseModel.Status = Status.Fail;
			responseModel.Message = ex.Message;
			return responseModel;
		}
		finally
		{
			BaseRepository.IsProcessing = false;
		}
	}

	public ResponseModel UpdateDataForPersonalRef(UserModel user, string table, IEnumerable<Info_Ref_PersonalEntity> data)
	{
		try
		{
		EnsureUpdatableTable(table);
		BaseRepository.IsProcessing = true;
		using IDbConnection dbConnection = OpenDb();
		using IDbTransaction dbTransaction = dbConnection.BeginTransaction();
		List<Info_Ref_PersonalEntity> source = dbConnection.Query<Info_Ref_PersonalEntity>("Select * from [" + table + "]", null, dbTransaction, buffered: true, null, null).ToList();
		List<Info_Ref_PersonalEntity> list = new List<Info_Ref_PersonalEntity>();
		foreach (Info_Ref_PersonalEntity item in data)
		{
			Info_Ref_PersonalEntity info_Ref_PersonalEntity = source.FirstOrDefault((Info_Ref_PersonalEntity p) => p.Title == item.Title);
			if (info_Ref_PersonalEntity != null)
			{
				list.Add(info_Ref_PersonalEntity);
			}
			else
			{
				list.Add(item);
			}
		}
		dbConnection.Execute("delete from [" + table + "];", null, dbTransaction, null, null);
		dbConnection.Insert(list, dbTransaction, null);
		dbTransaction.Commit();
		return new ResponseModel
		{
			Status = Status.Success
		};
		}
		catch (Exception ex)
		{
			ApcLog.Logger.Error(ex);
			return new ResponseModel
			{
				Status = Status.Fail,
				Message = ex.Message
			};
		}
		finally
		{
			BaseRepository.IsProcessing = false;
		}
	}

	public ResponseModel UpdateDataForPersonal(UserModel user, string table, IEnumerable<Info_PersonalEntity> data)
	{
		try
		{
		EnsureUpdatableTable(table);
		BaseRepository.IsProcessing = true;
		using IDbConnection dbConnection = OpenDb();
		using IDbTransaction dbTransaction = dbConnection.BeginTransaction();
		List<Info_PersonalEntity> source = dbConnection.Query<Info_PersonalEntity>("Select * from [" + table + "]", null, dbTransaction, buffered: true, null, null).ToList();
		List<Info_PersonalEntity> list = new List<Info_PersonalEntity>();
		foreach (Info_PersonalEntity item in data)
		{
			Info_PersonalEntity info_PersonalEntity = source.FirstOrDefault((Info_PersonalEntity p) => p.RefId == item.RefId);
			if (info_PersonalEntity != null)
			{
				list.Add(info_PersonalEntity);
			}
			else
			{
				list.Add(item);
			}
		}
		dbConnection.Execute("delete from [" + table + "];", null, dbTransaction, null, null);
		dbConnection.Insert(list, dbTransaction, null);
		dbTransaction.Commit();
		return new ResponseModel
		{
			Status = Status.Success
		};
		}
		catch (Exception ex)
		{
			ApcLog.Logger.Error(ex);
			return new ResponseModel
			{
				Status = Status.Fail,
				Message = ex.Message
			};
		}
		finally
		{
			BaseRepository.IsProcessing = false;
		}
	}

	public DateTime? GetLastUpdate(UserModel user)
	{
		using IDbConnection cnn = OpenDb();
		return cnn.QueryFirstOrDefault<DateTime?>("\r\n                select [CreatedTime] from App_Settings \r\n                where [Key] = @p0 limit 1\r\n            ", new
		{
			p0 = UpdateRes.App_LastUpdateTime
		}, null, null, null);
	}

	public void ChangeLastUpdate(UserModel user, DateTime now)
	{
		using IDbConnection dbConnection = OpenDb();
		dbConnection.Execute("delete from App_Settings where [Key] = @p0", new
		{
			p0 = UpdateRes.App_LastUpdateTime
		}, null, null, null);
		dbConnection.Insert(new App_SettingEnity
		{
			CreatedBy = user.Id,
			Id = Guid.NewGuid(),
			CreatedTime = DateTime.Now,
			Key = UpdateRes.App_LastUpdateTime,
			Value = DateTime.Now.ToFileTime().ToString()
		}, null, null);
	}

	public void UpdateFolderPath(UserModel user, string updateFolderPath)
	{
		using IDbConnection dbConnection = OpenDb();
		App_SettingEnity app_SettingEnity = dbConnection.QueryFirstOrDefault<App_SettingEnity>("\r\n                select * from App_Settings where [Key] = @p0 limit 1\r\n            ", new
		{
			p0 = MainRes.AppSetting_LinkUpdate
		}, null, null, null);
		if (app_SettingEnity == null)
		{
			dbConnection.Insert(new App_SettingEnity
			{
				Id = Guid.NewGuid(),
				SiteId = user.SiteId,
				Key = MainRes.AppSetting_LinkUpdate,
				Value = updateFolderPath,
				CreatedBy = user.Id,
				CreatedTime = DateTime.Now
			}, null, null);
		}
		else
		{
			app_SettingEnity.Value = updateFolderPath;
			app_SettingEnity.UpdatedTime = DateTime.Now;
			dbConnection.Update(app_SettingEnity, null, null);
		}
	}

	public void AddSearchAttributeIfNotExists(UserModel user)
	{
		using IDbConnection dbConnection = OpenDb();
		if (dbConnection.QueryFirstOrDefault<int?>("SELECT 1 FROM Client_AttributeSearchs", null, null, null, null).HasValue)
		{
			return;
		}
		List<SearchCustomerAttribute> list = dbConnection.Query<SearchCustomerAttribute>("\r\n                        SELECT ta.AttributeId,ca.Title,ta.position from Client_Attributes ca\r\n                        INNER JOIN Template_Attributes ta on ca.Id=ta.AttributeId\r\n                        WHERE ta.IsSearch=1 AND DataType <> 2\r\n                        GROUP BY ta.AttributeId,ca.Title,ta.Position \r\n                        ORDER BY  ta.Position LIMIT 50\r\n                    ", null, null, buffered: true, null, null).ToList();
		if (list == null || list.Count <= 0)
		{
			return;
		}
		using IDbTransaction dbTransaction = dbConnection.BeginTransaction();
		int num = 1;
		List<Guid> list2 = new List<Guid>();
		foreach (SearchCustomerAttribute item in list)
		{
			if (!list2.Contains(item.AttributeId))
			{
				dbConnection.Insert(new ClientAttributeSearchEntity
				{
					AttributeId = item.AttributeId,
					CreatedBy = user.Id,
					CreatedTime = DateTime.Now,
					Id = Guid.NewGuid(),
					IsShow = true,
					Position = num,
					SiteId = user.SiteId,
					Title = item.Title,
					UpdatedTime = DateTime.Now
				}, dbTransaction, null);
				list2.Add(item.AttributeId);
			}
			if (list2.Count == 10)
			{
				break;
			}
			num++;
		}
		dbTransaction.Commit();
	}

	private string GetSchema()
	{
		return "\r\n                CREATE TABLE [Utility_Notes] (\r\n                  [Id] uniqueidentifier NOT NULL\r\n                , [SiteId] INTEGER  NOT NULL\r\n                , [Content] TEXT(4000)  NULL\r\n                , [CreatedBy] uniqueidentifier NOT NULL\r\n                , [CreatedTime] datetime NOT NULL\r\n                , [UpdatedTime] datetime NULL\r\n                , CONSTRAINT [PK_dbo.Utility_Notes] PRIMARY KEY ([Id])\r\n                );\r\n                CREATE TABLE [Utility_Letters] (\r\n                  [Id] uniqueidentifier NOT NULL\r\n                , [SiteId] INTEGER  NOT NULL\r\n                , [Title] TEXT(4000)  NULL\r\n                , [FileName] TEXT(4000)  NULL\r\n                , [FileId] TEXT(4000)  NULL\r\n                , [Position] INTEGER  NULL\r\n                , [IsShow] bit NOT NULL\r\n                , [Note] TEXT(4000)  NULL\r\n                , [CreatedBy] uniqueidentifier NOT NULL\r\n                , [CreatedTime] datetime NOT NULL\r\n                , [UpdatedTime] datetime NULL\r\n                , CONSTRAINT [PK_dbo.Utility_Letters] PRIMARY KEY ([Id])\r\n                );\r\n                CREATE TABLE [Users_Users] (\r\n                  [Id] uniqueidentifier NOT NULL\r\n                , [SiteId] INTEGER  NOT NULL\r\n                , [FullName] TEXT(4000)  NULL\r\n                , [UserName] TEXT(4000)  NULL\r\n                , [Password] TEXT(4000)  NULL\r\n                , [RoleId] uniqueidentifier NOT NULL\r\n                , [IsLocked] bit NULL\r\n                , [CreatedTime] datetime NOT NULL\r\n                , [UpdatedTime] datetime NULL\r\n                , [CreatedBy] uniqueidentifier NOT NULL\r\n                , CONSTRAINT [PK_dbo.Users_Users] PRIMARY KEY ([Id])\r\n                );\r\n                CREATE TABLE [Users_Roles] (\r\n                  [Id] uniqueidentifier NOT NULL\r\n                , [SiteId] INTEGER  NOT NULL\r\n                , [Title] TEXT(4000)  NULL\r\n                , [Position] INTEGER  NULL\r\n                , [CreatedTime] datetime NOT NULL\r\n                , [UpdatedTime] datetime NULL\r\n                , [CreatedBy] uniqueidentifier NOT NULL\r\n                , CONSTRAINT [PK_dbo.Users_Roles] PRIMARY KEY ([Id])\r\n                );\r\n                CREATE TABLE [Users_RolePermissions] (\r\n                  [Id] uniqueidentifier NOT NULL\r\n                , [SiteId] INTEGER  NOT NULL\r\n                , [RoleId] uniqueidentifier NOT NULL\r\n                , [PermissionId] uniqueidentifier NOT NULL\r\n                , [CreatedTime] datetime NOT NULL\r\n                , [UpdatedTime] datetime NULL\r\n                , [CreatedBy] uniqueidentifier NOT NULL\r\n                , CONSTRAINT [PK_dbo.Users_RolePermissions] PRIMARY KEY ([Id])\r\n                );\r\n                CREATE TABLE [Users_Permissions] (\r\n                  [Id] uniqueidentifier NOT NULL\r\n                , [SiteId] INTEGER  NOT NULL\r\n                , [Title] TEXT(4000)  NULL\r\n                , [Code] TEXT(4000)  NULL\r\n                , CONSTRAINT [PK_dbo.Users_Permissions] PRIMARY KEY ([Id])\r\n                );\r\n                CREATE TABLE [Users_Login] (\r\n                  [Id] uniqueidentifier NOT NULL\r\n                , [UserId] uniqueidentifier NOT NULL\r\n                , [SiteId] INTEGER  NOT NULL\r\n                , [Token] TEXT(4000)  NULL\r\n                , [CreatedBy] uniqueidentifier NOT NULL\r\n                , [CreatedTime] datetime NOT NULL\r\n                , [UpdatedTime] datetime NULL\r\n                , CONSTRAINT [PK_dbo.Users_Login] PRIMARY KEY ([Id],[UserId])\r\n                );\r\n                CREATE TABLE [Update_Versions] (\r\n                  [Id] uniqueidentifier NOT NULL\r\n                , [SiteId] INTEGER  NOT NULL\r\n                , [Version] TEXT(4000)  NULL\r\n                , [VerNumber] INTEGER  NOT NULL\r\n                , [Content] TEXT(4000)  NULL\r\n                , [Note] TEXT(4000)  NULL\r\n                , [CreatedTime] datetime NOT NULL\r\n                , [CreatedBy] uniqueidentifier NOT NULL\r\n                , CONSTRAINT [PK_dbo.Update_Versions] PRIMARY KEY ([Id])\r\n                );\r\n                CREATE TABLE [Template_Groups] (\r\n                  [Id] uniqueidentifier NOT NULL\r\n                , [SiteId] INTEGER  NOT NULL\r\n                , [Title] TEXT(4000)  NULL\r\n                , [Code] TEXT(4000)  NULL\r\n                , [Permission] TEXT(4000)  NULL\r\n                , [Position] INTEGER  NULL\r\n                , [IsShow] bit NOT NULL\r\n                , [CreatedTime] datetime NOT NULL\r\n                , [UpdatedTime] datetime NULL\r\n                , [CreatedBy] uniqueidentifier NOT NULL\r\n                , CONSTRAINT [PK_dbo.Template_Groups] PRIMARY KEY ([Id])\r\n                );\r\n                CREATE TABLE [Template_Folders] (\r\n                  [Id] uniqueidentifier NOT NULL\r\n                , [SiteId] INTEGER  NOT NULL\r\n                , [CategoryId] uniqueidentifier NOT NULL\r\n                , [Title] TEXT(4000)  NULL\r\n                , [IsShowAssetButton] bit NOT NULL\r\n                , [IsShowProjectButton] bit NOT NULL\r\n                , [IsHideBranchAttributes] bit NULL\r\n                , [IsHideFolderAttributes] bit NULL\r\n                , [IsHidePersonalAttributes] bit NULL\r\n                , [Position] INTEGER  NULL\r\n                , [IsShow] bit NOT NULL\r\n                , [CreatedTime] datetime NOT NULL\r\n                , [UpdatedTime] datetime NULL\r\n                , [CreatedBy] uniqueidentifier NOT NULL\r\n                , CONSTRAINT [PK_dbo.Template_Folders] PRIMARY KEY ([Id])\r\n                );\r\n                CREATE TABLE [Template_Documents] (\r\n                  [Id] uniqueidentifier NOT NULL\r\n                , [SiteId] INTEGER  NOT NULL\r\n                , [FolderId] uniqueidentifier NOT NULL\r\n                , [Title] TEXT(4000)  NULL\r\n                , [FileName] TEXT(4000)  NULL\r\n                , [FileId] TEXT(4000)  NULL\r\n                , [Position] INTEGER  NULL\r\n                , [Color] TEXT(4000)  NULL\r\n                , [IsShow] bit NOT NULL\r\n                , [IsFromServer] bit NULL\r\n                , [IsPdf] bit NOT NULL\r\n                , [Note] TEXT(4000)  NULL\r\n                , [CreatedTime] datetime NOT NULL\r\n                , [UpdatedTime] datetime NULL\r\n                , [CreatedBy] uniqueidentifier NOT NULL\r\n                , CONSTRAINT [PK_dbo.Template_Documents] PRIMARY KEY ([Id])\r\n                );\r\n                CREATE TABLE [Template_Categories] (\r\n                  [Id] uniqueidentifier NOT NULL\r\n                , [SiteId] INTEGER  NOT NULL\r\n                , [Title] TEXT(4000)  NULL\r\n                , [Position] INTEGER  NULL\r\n                , [IsShow] bit NOT NULL\r\n                , [GroupId] uniqueidentifier NOT NULL\r\n                , [CreatedTime] datetime NOT NULL\r\n                , [UpdatedTime] datetime NULL\r\n                , [CreatedBy] uniqueidentifier NOT NULL\r\n                , CONSTRAINT [PK_dbo.Template_Categories] PRIMARY KEY ([Id])\r\n                );\r\n                CREATE TABLE [Template_Attributes] (\r\n                  [Id] uniqueidentifier NOT NULL\r\n                , [SiteId] INTEGER  NOT NULL\r\n                , [FolderId] uniqueidentifier NOT NULL\r\n                , [AttributeId] uniqueidentifier NOT NULL\r\n                , [DataType] INTEGER  NOT NULL\r\n                , [Formular] TEXT(4000)  NULL\r\n                , [Color] TEXT(4000)  NULL\r\n                , [Position] INTEGER  NULL\r\n                , [IsShow] bit NOT NULL\r\n                , [IsSearch] bit NOT NULL\r\n                , [Note] TEXT(4000)  NULL\r\n                , [CreatedTime] datetime NOT NULL\r\n                , [UpdatedTime] datetime NULL\r\n                , [CreatedBy] uniqueidentifier NOT NULL\r\n                , [IsPrimary] bit NOT NULL\r\n                , CONSTRAINT [PK_dbo.Template_Attributes] PRIMARY KEY ([Id])\r\n                );\r\n                CREATE TABLE [Template_Assets] (\r\n                  [Id] uniqueidentifier NOT NULL\r\n                , [SiteId] INTEGER  NOT NULL\r\n                , [FolderId] uniqueidentifier NOT NULL\r\n                , [CategoryId] uniqueidentifier NOT NULL\r\n                , [IsShow] bit NOT NULL\r\n                , [Position] INTEGER  NULL\r\n                , [CreatedTime] datetime NOT NULL\r\n                , [UpdatedTime] datetime NULL\r\n                , [CreatedBy] uniqueidentifier NOT NULL\r\n                , CONSTRAINT [PK_dbo.Template_Assets] PRIMARY KEY ([Id])\r\n                );\r\n                CREATE TABLE [Template_AssetCategories] (\r\n                  [Id] uniqueidentifier NOT NULL\r\n                , [SiteId] INTEGER  NOT NULL\r\n                , [Title] TEXT(4000)  NULL\r\n                , [Code] TEXT(4000)  NULL\r\n                , [Position] INTEGER  NULL\r\n                , [CreatedTime] datetime NOT NULL\r\n                , [UpdatedTime] datetime NULL\r\n                , [CreatedBy] uniqueidentifier NOT NULL\r\n                , CONSTRAINT [PK_dbo.Template_AssetCategories] PRIMARY KEY ([Id])\r\n                );\r\n                CREATE TABLE [Template_AssetAttributes] (\r\n                  [Id] uniqueidentifier NOT NULL\r\n                , [SiteId] INTEGER  NOT NULL\r\n                , [FolderId] uniqueidentifier NOT NULL\r\n                , [CategoryId] uniqueidentifier NOT NULL\r\n                , [AttributeName] TEXT(4000)  NULL\r\n                , [ClientAssetAttributeId] uniqueidentifier NOT NULL\r\n                , [DataType] INTEGER  NOT NULL\r\n                , [Formular] TEXT(4000)  NULL\r\n                , [Color] TEXT(4000)  NULL\r\n                , [Position] INTEGER  NULL\r\n                , [IsShow] bit NOT NULL\r\n                , [HasTotal] bit NOT NULL\r\n                , [Extension] TEXT(4000)  NULL\r\n                , [Note] TEXT(4000)  NULL\r\n                , [CreatedTime] datetime NOT NULL\r\n                , [UpdatedTime] datetime NULL\r\n                , [CreatedBy] uniqueidentifier NOT NULL\r\n                , CONSTRAINT [PK_dbo.Template_AssetAttributes] PRIMARY KEY ([Id])\r\n                );\r\n                CREATE TABLE [Task_Tasks] (\r\n                  [Id] uniqueidentifier NOT NULL\r\n                , [Title] TEXT(500)  NULL\r\n                , [CreatedTime] datetime NOT NULL\r\n                , [UpdatedTime] datetime NULL\r\n                , [CreatedBy] uniqueidentifier NOT NULL\r\n                , CONSTRAINT [PK_dbo.Task_Tasks] PRIMARY KEY ([Id])\r\n                );\r\n                CREATE TABLE [SearchClient_Temp] (\r\n                  [Id] uniqueidentifier NOT NULL\r\n                , [SiteId] INTEGER  NULL\r\n                , [UpdatedTime] datetime NULL\r\n                , [CreatedTime] datetime NOT NULL\r\n                , [CreatedBy] uniqueidentifier NOT NULL\r\n                , CONSTRAINT [PK__SearchClient_Temp__0000000000000313] PRIMARY KEY ([Id])\r\n                );\r\n                CREATE TABLE [Message_Messages] (\r\n                  [Id] uniqueidentifier NOT NULL\r\n                , [SiteId] INTEGER  NOT NULL\r\n                , [ToId] uniqueidentifier NULL\r\n                , [Message] TEXT(4000)  NULL\r\n                , [CreatedBy] uniqueidentifier NOT NULL\r\n                , [CreatedTime] datetime NOT NULL\r\n                , [UpdatedTime] datetime NULL\r\n                , CONSTRAINT [PK_dbo.Message_Messages] PRIMARY KEY ([Id])\r\n                );\r\n                CREATE TABLE [Menu_Menus] (\r\n                  [Id] uniqueidentifier NOT NULL\r\n                , [SiteId] INTEGER  NOT NULL\r\n                , [Title] TEXT(4000)  NULL\r\n                , [Name] TEXT(4000)  NULL\r\n                , [FormName] TEXT(4000)  NULL\r\n                , [ParrentId] uniqueidentifier NULL\r\n                , [IsShow] bit NOT NULL\r\n                , [Position] INTEGER  NULL\r\n                , [Permission] TEXT(4000)  NULL\r\n                , [Data] TEXT(4000)  NULL\r\n                , [MenuType] INTEGER  NOT NULL\r\n                , [ShowSeparatorAfter] bit NOT NULL\r\n                , CONSTRAINT [PK_dbo.Menu_Menus] PRIMARY KEY ([Id])\r\n                );\r\n                CREATE TABLE [Licence_Licences] (\r\n                  [Id] uniqueidentifier NOT NULL\r\n                , [Key] TEXT(4000)  NULL\r\n                , [Checksum] TEXT(4000)  NULL\r\n                , [CreatedTime] datetime NOT NULL\r\n                , [UpdatedTime] datetime NULL\r\n                , [ClientId] TEXT(4000)  NULL\r\n                , CONSTRAINT [PK_dbo.Licence_Licences] PRIMARY KEY ([Id])\r\n                );\r\n                CREATE TABLE [Info_Ref_Personals] (\r\n                  [Id] uniqueidentifier NOT NULL\r\n                , [SiteId] INTEGER  NOT NULL\r\n                , [Title] TEXT(4000)  NULL\r\n                , [Default] TEXT(4000)  NULL\r\n                , [Note] TEXT(4000)  NULL\r\n                , [Position] INTEGER  NULL\r\n                , [CreatedTime] datetime NOT NULL\r\n                , [UpdatedTime] datetime NULL\r\n                , [CreatedBy] uniqueidentifier NOT NULL\r\n                , CONSTRAINT [PK_dbo.Info_Ref_Personals] PRIMARY KEY ([Id])\r\n                );\r\n                CREATE TABLE [Info_Ref_Generals] (\r\n                  [Id] uniqueidentifier NOT NULL\r\n                , [SiteId] INTEGER  NOT NULL\r\n                , [Title] TEXT(4000)  NULL\r\n                , [Default] TEXT(4000)  NULL\r\n                , [Note] TEXT(4000)  NULL\r\n                , [Position] INTEGER  NULL\r\n                , [CreatedTime] datetime NOT NULL\r\n                , [UpdatedTime] datetime NULL\r\n                , [CreatedBy] uniqueidentifier NOT NULL\r\n                , CONSTRAINT [PK_dbo.Info_Ref_Generals] PRIMARY KEY ([Id])\r\n                );\r\n                CREATE TABLE [Info_Ref_Branches] (\r\n                  [Id] uniqueidentifier NOT NULL\r\n                , [SiteId] INTEGER  NOT NULL\r\n                , [Title] TEXT(4000)  NULL\r\n                , [Default] TEXT(4000)  NULL\r\n                , [Note] TEXT(4000)  NULL\r\n                , [Position] INTEGER  NULL\r\n                , [CreatedTime] datetime NOT NULL\r\n                , [UpdatedTime] datetime NULL\r\n                , [CreatedBy] uniqueidentifier NOT NULL\r\n                , CONSTRAINT [PK_dbo.Info_Ref_Branches] PRIMARY KEY ([Id])\r\n                );\r\n                CREATE TABLE [Info_Personals] (\r\n                  [Id] uniqueidentifier NOT NULL\r\n                , [SiteId] INTEGER  NOT NULL\r\n                , [RefId] uniqueidentifier NOT NULL\r\n                , [Value] TEXT(4000)  NULL\r\n                , [CreatedTime] datetime NOT NULL\r\n                , [UpdatedTime] datetime NULL\r\n                , [CreatedBy] uniqueidentifier NOT NULL\r\n                , CONSTRAINT [PK_dbo.Info_Personals] PRIMARY KEY ([Id])\r\n                );\r\n                CREATE TABLE [Info_Generals] (\r\n                  [Id] uniqueidentifier NOT NULL\r\n                , [SiteId] INTEGER  NOT NULL\r\n                , [RefId] uniqueidentifier NOT NULL\r\n                , [Value] TEXT(4000)  NULL\r\n                , [CreatedTime] datetime NOT NULL\r\n                , [UpdatedTime] datetime NULL\r\n                , [CreatedBy] uniqueidentifier NOT NULL\r\n                , CONSTRAINT [PK_dbo.Info_Generals] PRIMARY KEY ([Id])\r\n                );\r\n                CREATE TABLE [Info_Branches] (\r\n                  [Id] uniqueidentifier NOT NULL\r\n                , [SiteId] INTEGER  NOT NULL\r\n                , [RefId] uniqueidentifier NOT NULL\r\n                , [Value] TEXT(4000)  NULL\r\n                , [CreatedTime] datetime NOT NULL\r\n                , [UpdatedTime] datetime NULL\r\n                , [CreatedBy] uniqueidentifier NOT NULL\r\n                , CONSTRAINT [PK_dbo.Info_Branches] PRIMARY KEY ([Id])\r\n                );\r\n                CREATE TABLE [File_Folders] (\r\n                  [Id] uniqueidentifier NOT NULL\r\n                , [SiteId] INTEGER  NOT NULL\r\n                , [Title] TEXT(4000)  NULL\r\n                , [ParentId] uniqueidentifier NULL\r\n                , [Position] INTEGER  NULL\r\n                , [CreatedTime] datetime NOT NULL\r\n                , [UpdatedTime] datetime NULL\r\n                , [CreatedBy] uniqueidentifier NOT NULL\r\n                , CONSTRAINT [PK_dbo.File_Folders] PRIMARY KEY ([Id])\r\n                );\r\n                CREATE TABLE [File_Files] (\r\n                  [Id] uniqueidentifier NOT NULL\r\n                , [SiteId] INTEGER  NOT NULL\r\n                , [Title] TEXT(4000)  NULL\r\n                , [FileId] TEXT(4000)  NULL\r\n                , [FolderId] uniqueidentifier NOT NULL\r\n                , [CreatedTime] datetime NOT NULL\r\n                , [UpdatedTime] datetime NULL\r\n                , [CreatedBy] uniqueidentifier NOT NULL\r\n                , CONSTRAINT [PK_dbo.File_Files] PRIMARY KEY ([Id])\r\n                );\r\n                CREATE TABLE [Export_Templates] (\r\n                  [Id] uniqueidentifier NOT NULL\r\n                , [SiteId] INTEGER  NOT NULL\r\n                , [Title] TEXT(200)  NULL\r\n                , [Value] TEXT(4000)  NULL\r\n                , [CreatedTime] datetime NOT NULL\r\n                , [UpdatedTime] datetime NULL\r\n                , [CreatedBy] uniqueidentifier NOT NULL\r\n                , CONSTRAINT [PK_dbo.Export_Templates] PRIMARY KEY ([Id])\r\n                );\r\n                CREATE TABLE [Client_ClientInfo] (\r\n                  [Id] uniqueidentifier NOT NULL\r\n                , [SiteId] INTEGER  NOT NULL\r\n                , [Title] TEXT(4000)  NULL\r\n                , [CreatedTime] datetime NOT NULL\r\n                , [UpdatedTime] datetime NULL\r\n                , [CreatedBy] uniqueidentifier NOT NULL\r\n                , CONSTRAINT [PK_dbo.Client_ClientInfo] PRIMARY KEY ([Id])\r\n                );\r\n                CREATE TABLE [Client_AttributeValues] (\r\n                  [Id] uniqueidentifier NOT NULL\r\n                , [SiteId] INTEGER  NOT NULL\r\n                , [ClientId] uniqueidentifier NOT NULL\r\n                , [AttributeId] uniqueidentifier NOT NULL\r\n                , [Value] TEXT(4000)  NULL\r\n                , [CreatedTime] datetime NOT NULL\r\n                , [UpdatedTime] datetime NULL\r\n                , [CreatedBy] uniqueidentifier NOT NULL\r\n                , CONSTRAINT [PK_dbo.Client_AttributeValues] PRIMARY KEY ([Id])\r\n                );\r\n                CREATE TABLE [Client_AttributeSearchs] (\r\n                  [Id] uniqueidentifier NOT NULL\r\n                , [SiteId] INTEGER  NOT NULL\r\n                , [AttributeId] uniqueidentifier NOT NULL\r\n                , [Title] TEXT(4000)  NULL\r\n                , [Position] INTEGER  NULL\r\n                , [IsShow] bit NOT NULL\r\n                , [CreatedBy] uniqueidentifier NOT NULL\r\n                , [CreatedTime] datetime NOT NULL\r\n                , [UpdatedTime] datetime NULL\r\n                , CONSTRAINT [PK_dbo.Client_AttributeSearchs] PRIMARY KEY ([Id])\r\n                );\r\n                CREATE TABLE [Client_Attributes] (\r\n                  [Id] uniqueidentifier NOT NULL\r\n                , [SiteId] INTEGER  NOT NULL\r\n                , [Title] TEXT(4000)  NULL\r\n                , [CreatedTime] datetime NOT NULL\r\n                , [UpdatedTime] datetime NULL\r\n                , [CreatedBy] uniqueidentifier NOT NULL\r\n                , CONSTRAINT [PK_dbo.Client_Attributes] PRIMARY KEY ([Id])\r\n                );\r\n                CREATE TABLE [Client_Assets] (\r\n                  [Id] uniqueidentifier NOT NULL\r\n                , [SiteId] INTEGER  NOT NULL\r\n                , [CategoryId] uniqueidentifier NOT NULL\r\n                , [ClientId] uniqueidentifier NOT NULL\r\n                , [Position] INTEGER  NULL\r\n                , [CreatedTime] datetime NOT NULL\r\n                , [UpdatedTime] datetime NULL\r\n                , [CreatedBy] uniqueidentifier NOT NULL\r\n                , CONSTRAINT [PK_dbo.Client_Assets] PRIMARY KEY ([Id])\r\n                );\r\n                CREATE TABLE [Client_AssetAttributeValues] (\r\n                  [Id] uniqueidentifier NOT NULL\r\n                , [SiteId] INTEGER  NOT NULL\r\n                , [Value] TEXT(4000)  NULL\r\n                , [AttributeId] uniqueidentifier NOT NULL\r\n                , [AssetId] uniqueidentifier NOT NULL\r\n                , [CreatedTime] datetime NOT NULL\r\n                , [UpdatedTime] datetime NULL\r\n                , [CreatedBy] uniqueidentifier NOT NULL\r\n                , CONSTRAINT [PK_dbo.Client_AssetAttributeValues] PRIMARY KEY ([Id])\r\n                );\r\n                CREATE TABLE [Client_AssetAttributes] (\r\n                  [Id] uniqueidentifier NOT NULL\r\n                , [SiteId] INTEGER  NOT NULL\r\n                , [Title] TEXT(500)  NULL\r\n                , [AssetCategoryId] uniqueidentifier NOT NULL\r\n                , [CreatedTime] datetime NOT NULL\r\n                , [UpdatedTime] datetime NULL\r\n                , [CreatedBy] uniqueidentifier NOT NULL\r\n                , CONSTRAINT [PK_dbo.Client_AssetAttributes] PRIMARY KEY ([Id])\r\n                );\r\n                CREATE TABLE [App_Settings] (\r\n                  [Id] uniqueidentifier NOT NULL\r\n                , [SiteId] INTEGER  NOT NULL\r\n                , [Key] TEXT(500)  NULL\r\n                , [Value] TEXT(4000)  NULL\r\n                , [Description] TEXT(500)  NULL\r\n                , [CreatedBy] uniqueidentifier NOT NULL\r\n                , [CreatedTime] datetime NOT NULL\r\n                , [UpdatedTime] datetime NULL\r\n                , CONSTRAINT [PK_dbo.App_Settings] PRIMARY KEY ([Id])\r\n                );\r\n                CREATE TABLE [Client_Import_Attributes] (\r\n                  [Id] uniqueidentifier NOT NULL\r\n                , [SiteId] INTEGER  NOT NULL\r\n                , [AttributeTitle] TEXT(4000)  NULL\r\n                , [ColumnName] TEXT(4000)  NULL\r\n                , [Position] INTEGER  NULL\r\n                , [CreatedTime] datetime NOT NULL\r\n                , [UpdatedTime] datetime NULL\r\n                , [CreatedBy] uniqueidentifier NOT NULL\r\n                , CONSTRAINT [PK_dbo.Client_Import_Attributes] PRIMARY KEY ([Id])\r\n                );\r\n            ";
	}

	// Index cho các cột lọc/JOIN chính (DB gốc chỉ có khoá chính): tìm KH, xem KH, mở form tạo hồ sơ
	// nhanh hơn 10-30 lần. Không bật WAL vì DB có thể nằm trên thư mục mạng (UNC) và người dùng
	// hay sao chép riêng file DuLieu.db.
	private static readonly string[][] PerformanceIndexes = new string[][]
	{
		new string[] { "IX_Client_AttributeValues_ClientId_AttributeId", "Client_AttributeValues", "ClientId, AttributeId" },
		new string[] { "IX_Client_AttributeValues_AttributeId", "Client_AttributeValues", "AttributeId" },
		new string[] { "IX_Client_Assets_ClientId", "Client_Assets", "ClientId" },
		new string[] { "IX_Client_AssetAttributeValues_AssetId", "Client_AssetAttributeValues", "AssetId" },
		new string[] { "IX_Template_Attributes_FolderId", "Template_Attributes", "FolderId" },
		new string[] { "IX_Template_AssetAttributes_FolderId", "Template_AssetAttributes", "FolderId, CategoryId" },
		new string[] { "IX_Template_Documents_FolderId", "Template_Documents", "FolderId" },
		new string[] { "IX_Template_Assets_FolderId", "Template_Assets", "FolderId" }
	};

	public void EnsurePerformanceIndexes()
	{
		try
		{
			using IDbConnection db = OpenDb();
			EnsurePerformanceIndexes(db);
		}
		catch (Exception ex)
		{
			// Thiếu index chỉ làm chậm, không được chặn khởi động.
			ApcLog.Logger?.Error(ex);
		}
	}

	private void EnsurePerformanceIndexes(IDbConnection db)
	{
		HashSet<string> existing = new HashSet<string>(db.Query<string>("SELECT name FROM sqlite_master WHERE type='index'", null, null, buffered: true, null, null), StringComparer.OrdinalIgnoreCase);
		bool created = false;
		foreach (string[] index in PerformanceIndexes)
		{
			if (existing.Contains(index[0]) || !HasTable(db, index[1]))
			{
				continue;
			}
			bool hasColumns = true;
			foreach (string column in index[2].Split(','))
			{
				hasColumns &= HasFiled(db, index[1], column.Trim());
			}
			if (hasColumns)
			{
				db.Execute("CREATE INDEX IF NOT EXISTS [" + index[0] + "] ON [" + index[1] + "] (" + index[2] + ")", null, null, null, null);
				created = true;
			}
		}
		if (created)
		{
			db.Execute("ANALYZE", null, null, null, null);
		}
	}

	private bool HasTable(IDbConnection db, string tableName)
	{
		return db.QueryFirstOrDefault<int?>("\r\n                SELECT 1 FROM sqlite_master WHERE type='table' AND name=@p0;\r\n            ", new
		{
			p0 = tableName
		}, null, null, null) == 1;
	}

	private bool HasFiled(IDbConnection db, string tableName, string filedName)
	{
		return db.QueryFirstOrDefault<int?>("\r\n                SELECT 1 FROM pragma_table_info(@p0) \r\n                WHERE name=@p1 LIMIT 1", new
		{
			p0 = tableName,
			p1 = filedName
		}, null, null, null) == 1;
	}
}
