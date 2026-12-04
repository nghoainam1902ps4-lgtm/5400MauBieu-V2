using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SQLite;
using System.Linq;
using BUS.PhuongAn;
using Daos.PhuongAn;
using Dapper;
using Models.Models.Core;
using Models.PhuongAn;
using MSel.PhuongAn;

namespace PhuongAn.Poc;

// Phương án theo tab danh sách (mỗi tab một hợp đồng tín dụng) và chép phương án từ khách hàng khác.
internal static partial class Program
{
    // Sổ tính có bảng đặt tên: Word chèn khối [Bảng.<tableName>].
    private static PaWorkbook TableBook(string loan, string tableName)
    {
        PaWorkbook book = SmallBook(loan);
        book.Tables.Add(new PaSheetTable { Name = tableName, Sheet = book.Sheets[0].Name, Range = "A1:B1", HeaderRows = 0 });
        return book;
    }

    private static PaInstanceModel SaveScoped(PhuongAnBusiness business, UserModel user, PaTemplateModel template, Guid clientId, Guid? assetId, string title, PaWorkbook book)
    {
        PaInstanceModel instance = business.NewInstance(user, clientId, assetId, template);
        instance.Title = title;
        instance.DefinitionSnapshot = PaSheet.Serialize(book);
        ResponseModel<PaInstanceModel> saved = business.SaveInstance(user, instance);
        if (!saved.IsSuccess)
        {
            throw new InvalidOperationException(saved.Message);
        }
        return saved.Data;
    }

    private static void TestAssetScope()
    {
        Section("42. Phương án theo tab danh sách (hợp đồng tín dụng) và chép phương án từ khách hàng khác");
        WithTempDb(connection =>
        {
            PhuongAnBusiness business = new PhuongAnBusiness(new PhuongAnService(new PhuongAnRepository(connection)));
            UserModel user = new UserModel { SiteId = 0, Id = Guid.NewGuid() };
            PaTemplateModel template = business.SaveTemplate(user, business.NewSheetTemplate(user, SmallBook("100"), "Mẫu HĐTD")).Data;

            Guid clientA = Guid.NewGuid();
            Guid clientB = Guid.NewGuid();
            Guid category = Guid.NewGuid();
            Guid tab1 = Guid.NewGuid();
            Guid tab2 = Guid.NewGuid();
            Guid tabB = Guid.NewGuid();
            Exec(connection, "CREATE TABLE Client_ClientInfo (Id uniqueidentifier NOT NULL PRIMARY KEY, Title TEXT NULL, SiteId INTEGER NOT NULL DEFAULT 0, CreatedBy uniqueidentifier NULL)");
            Exec(connection, "CREATE TABLE Template_AssetCategories (Id uniqueidentifier NOT NULL PRIMARY KEY, Title TEXT NULL)");
            Exec(connection, "CREATE TABLE Client_Assets (Id uniqueidentifier NOT NULL PRIMARY KEY, CategoryId uniqueidentifier NULL, ClientId uniqueidentifier NULL, Title TEXT NULL)");
            Exec(connection, "INSERT INTO Client_ClientInfo (Id, Title, CreatedBy) VALUES (@a, 'Khách A', @by), (@b, 'Khách B', @by)", new { a = clientA, b = clientB, by = user.Id });
            Exec(connection, "INSERT INTO Template_AssetCategories (Id, Title) VALUES (@g, 'Hợp đồng tín dụng')", new { g = category });
            Exec(connection, "INSERT INTO Client_Assets (Id, CategoryId, ClientId, Title) VALUES (@t1, @g, @a, 'HĐ số 1'), (@t2, @g, @a, 'HĐ số 2'), (@tb, @g, @b, 'HĐ của B')",
                new { t1 = tab1, t2 = tab2, tb = tabB, g = category, a = clientA, b = clientB });

            PaInstanceModel main = SaveScoped(business, user, template, clientA, null, "PA hồ sơ", TableBook("10", "Chung"));
            PaInstanceModel first = SaveScoped(business, user, template, clientA, tab1, "PA HĐ1", TableBook("100", "Vốn"));
            SaveScoped(business, user, template, clientA, tab2, "PA HĐ2", TableBook("200", "Vốn"));

            Check("Mỗi tab một phương án riêng, không lẫn với phương án của cả hồ sơ",
                business.GetInstances(user, clientA, null).Select(i => i.Title).SequenceEqual(new[] { "PA hồ sơ" })
                && business.GetInstances(user, clientA, tab1).Select(i => i.Title).SequenceEqual(new[] { "PA HĐ1" })
                && business.GetInstances(user, clientA, tab2).Select(i => i.Title).SequenceEqual(new[] { "PA HĐ2" })
                && business.GetInstances(user, clientA, Guid.NewGuid()).Count == 0, null);
            Check("Phương án đọc lại giữ mã tab", business.GetInstance(user, first.Id).AssetId == tab1 && business.GetInstance(user, main.Id).AssetId == null, null);

            PaInstanceModel firstAgain = SaveScoped(business, user, template, clientA, tab1, "PA HĐ1 lần 2", TableBook("150", "Vốn"));
            Check("Lập thêm phương án cho tab 1: chỉ đổi phương án đang dùng của tab 1",
                business.GetActiveInstance(user, clientA, tab1).Id == firstAgain.Id
                && business.GetActiveInstance(user, clientA, tab2).Title == "PA HĐ2"
                && business.GetActiveInstance(user, clientA, null).Id == main.Id
                && business.GetInstances(user, clientA, tab1).Count(i => i.IsActive) == 1, null);

            PaDocxData onlyMain = business.BuildDocxData(user, clientA);
            Check("In Word không chọn tab nào: chỉ phương án của cả hồ sơ", onlyMain.Blocks.Select(b => b.Key).SequenceEqual(new[] { "[Bảng.Chung]" }), string.Join(",", onlyMain.Blocks.Select(b => b.Key).ToArray()));
            PaDocxData withTab = business.BuildDocxData(user, clientA, new List<Guid> { tab2 });
            Check("In Word với tab 2 đang chọn: có bảng của tab 2 và của hồ sơ",
                withTab.Blocks.Any(b => b.Key == "[Bảng.Vốn]") && withTab.Blocks.Any(b => b.Key == "[Bảng.Chung]"), null);
            Check("Bảng trùng tên ở nhiều tab đang chọn: lấy của tab đứng trước (một khối)",
                business.BuildDocxData(user, clientA, new List<Guid> { tab2, tab1 }).Blocks.Count(b => b.Key == "[Bảng.Vốn]") == 1
                && business.BuildDocxData(user, clientA, new List<Guid> { tab2, tab1 }).Properties.Any(p => p.Key == "[PA.TenPhuongAn]" && p.Value == "PA HĐ2"), null);
            Check("Tab chưa có phương án: bỏ qua (khách chưa có phương án nào: không sinh gì)",
                business.BuildDocxData(user, clientB, new List<Guid> { tabB }) == null
                && business.BuildDocxData(user, clientA, new List<Guid> { Guid.NewGuid() }).Blocks.Count == 1, null);

            Exec(connection, "INSERT INTO Client_PhuongAn (Id, SiteId, ClientId, TemplateId, Title, DefinitionSnapshot, TemplateRevision, IsActive, CreatedTime, CreatedBy) VALUES (@id, 0, @c, @t, 'PA kiểu cũ', '{\"code\":\"CU\"}', 1, 1, @now, @by)",
                new { id = Guid.NewGuid(), c = clientB, t = template.Id, now = DateTime.Now, by = user.Id });
            Exec(connection, "INSERT INTO Client_PhuongAn (Id, SiteId, ClientId, TemplateId, Title, DefinitionSnapshot, TemplateRevision, IsActive, CreatedTime, CreatedBy) VALUES (@id, 0, @c, @t, 'PA file Excel', '{\"kind\":\"excel\",\"file\":\"UEsDB\"}', 1, 0, @now, @by)",
                new { id = Guid.NewGuid(), c = clientB, t = template.Id, now = DateTime.Now, by = user.Id });
            List<PaInstanceSource> sources = business.GetInstanceSources(user);
            PaInstanceSource src2 = sources.FirstOrDefault(s => s.Title == "PA HĐ2");
            Check("Danh sách phương án để chép: đủ 4 phương án bảng tính, bỏ kiểu cũ và kiểu file Excel", sources.Count == 4 && sources.All(s => s.Title != "PA kiểu cũ" && s.Title != "PA file Excel"), sources.Count.ToString());
            Check("Danh sách để chép có tên khách hàng, tên tab và tên danh sách",
                src2 != null && src2.ClientTitle == "Khách A" && src2.AssetTitle == "HĐ số 2" && src2.CategoryTitle == "Hợp đồng tín dụng" && src2.AssetId == tab2 && src2.TemplateTitle == "Mẫu HĐTD"
                && sources.Single(s => s.Title == "PA hồ sơ").AssetId == null, null);

            // Khách hàng của người dùng khác cùng máy: phương án không hiện trong danh sách để chép.
            Guid clientOther = Guid.NewGuid();
            UserModel otherUser = new UserModel { SiteId = 0, Id = Guid.NewGuid() };
            Exec(connection, "INSERT INTO Client_ClientInfo (Id, Title, CreatedBy) VALUES (@c, 'Khách của người khác', @by)", new { c = clientOther, by = otherUser.Id });
            SaveScoped(business, otherUser, template, clientOther, null, "PA của người khác", TableBook("5", "Riêng"));
            Check("Danh sách để chép chỉ có khách hàng của người dùng đang đăng nhập",
                business.GetInstanceSources(user).Count == 4 && business.GetInstanceSources(user).All(s => s.Title != "PA của người khác")
                && business.GetInstanceSources(otherUser).Select(s => s.Title).SequenceEqual(new[] { "PA của người khác" }), business.GetInstanceSources(user).Count.ToString());

            PaInstanceModel copy = business.CopyInstance(user, src2.Id, clientB, tabB);
            Check("Chép phương án sang tab của khách B: bản mới chưa lưu, đúng khách / tab, cùng bảng tính",
                copy != null && copy.Id == Guid.Empty && copy.ClientId == clientB && copy.AssetId == tabB && copy.Title == "PA HĐ2" && copy.TemplateId == template.Id
                && copy.DefinitionSnapshot == business.GetInstance(user, src2.Id).DefinitionSnapshot, null);
            ResponseModel<PaInstanceModel> copySaved = business.SaveInstance(user, copy);
            Check("Lưu bản chép: khách B có phương án ở tab của B, khách A giữ nguyên",
                copySaved.IsSuccess && business.GetInstances(user, clientB, tabB).Count == 1 && business.GetInstances(user, clientA, tab2).Count == 1
                && business.GetActiveInstance(user, clientA, tab2).Id == src2.Id, copySaved.Message);
            Check("Bản chép tính lại số liệu như phương án nguồn", business.BuildDocxData(user, clientB, new List<Guid> { tabB }).Properties.Any(p => p.Key == "[Tổng vốn]" && p.Value == "400"), null);
            Check("Chép phương án không còn: trả null", business.CopyInstance(user, Guid.NewGuid(), clientB, null) == null, null);

            // Sao chép cả hồ sơ: phương án theo tab đi theo tab mới; tab không chép thì bỏ phương án của tab đó.
            Guid clientC = Guid.NewGuid();
            Guid tabC1 = Guid.NewGuid();
            using (IDbConnection db = new SQLiteConnection(connection.GetSqliteCon()))
            {
                db.Open();
                using IDbTransaction tran = db.BeginTransaction();
                PhuongAnSchema.CopyInstances(db, tran, clientA, clientC, user.Id, 0, new Dictionary<Guid, Guid> { [tab1] = tabC1 });
                tran.Commit();
            }
            Check("Sao chép hồ sơ: phương án hồ sơ + tab được ánh xạ; tab không ánh xạ bỏ qua",
                business.GetInstances(user, clientC, null).Count == 1 && business.GetInstances(user, clientC, tabC1).Count == 2
                && business.GetActiveInstance(user, clientC, tabC1).Title == "PA HĐ1 lần 2"
                && business.GetInstances(user, clientC, tab1).Count == 0 && business.GetInstances(user, clientC, tab2).Count == 0, null);
        });

        // DB của bản cũ: bảng Client_PhuongAn chưa có cột AssetId -> tự thêm, phương án cũ là phương án của cả hồ sơ.
        WithTempDb(connection =>
        {
            Guid client = Guid.NewGuid();
            Exec(connection, "CREATE TABLE Client_PhuongAn (Id uniqueidentifier NOT NULL PRIMARY KEY, SiteId INTEGER NOT NULL, ClientId uniqueidentifier NOT NULL, TemplateId uniqueidentifier NOT NULL, Title TEXT NULL, DefinitionSnapshot TEXT NULL, TemplateRevision INTEGER NOT NULL DEFAULT 1, Data TEXT NULL, Result TEXT NULL, IsActive bit NOT NULL DEFAULT 1, CreatedTime datetime NOT NULL, UpdatedTime datetime NULL, CreatedBy uniqueidentifier NOT NULL)");
            Exec(connection, "INSERT INTO Client_PhuongAn (Id, SiteId, ClientId, TemplateId, Title, DefinitionSnapshot, IsActive, CreatedTime, CreatedBy) VALUES (@id, 0, @c, @t, 'PA cũ', @def, 1, @now, @by)",
                new { id = Guid.NewGuid(), c = client, t = Guid.NewGuid(), def = PaSheet.Serialize(SmallBook("5")), now = DateTime.Now, by = Guid.NewGuid() });
            PhuongAnBusiness business = new PhuongAnBusiness(new PhuongAnService(new PhuongAnRepository(connection)));
            UserModel user = new UserModel { SiteId = 0, Id = Guid.NewGuid() };
            List<PaInstanceModel> old = business.GetInstances(user, client, null);
            using IDbConnection db = new SQLiteConnection(connection.GetSqliteCon());
            db.Open();
            bool hasColumn = db.Query<string>("SELECT name FROM pragma_table_info('Client_PhuongAn')").Contains("AssetId");
            Check("DB bản cũ: tự thêm cột AssetId, phương án cũ thuộc cả hồ sơ", hasColumn && old.Count == 1 && old[0].Title == "PA cũ" && old[0].AssetId == null && business.GetInstances(user, client, Guid.NewGuid()).Count == 0, null);
        });
    }
}
