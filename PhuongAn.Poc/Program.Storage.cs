using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SQLite;
using System.IO;
using System.Linq;
using BUS.PhuongAn;
using Daos.PhuongAn;
using Dapper;
using Models.Helpers;
using Models.Entities;
using Models.Interfaces.Server;
using Models.Models.Core;
using Models.PhuongAn;
using MSel.PhuongAn;

namespace PhuongAn.Poc;

// Kiểm tra tầng lưu trữ trên một DB SQLite tạm (không đụng Data\DuLieu.db của app).
internal static partial class Program
{
    private sealed class TempConnection : IConnection
    {
        public TempConnection(string path)
        {
            SqliteName = path;
        }

        public string SqliteName { get; }

        public string GetSqliteCon() => "Data Source=" + SqliteName + ";Version=3";
    }

    // Sổ tính nhỏ: A1 = tiền vay (nhập), B1 = A1 * 2; ô B1 đặt tên "Tổng vốn" cho Word.
    private static PaWorkbook SmallBook(string loan)
    {
        PaWorkbook book = PaSheet.NewBook();
        PaWorksheet sheet = book.Sheets[0];
        PaSheetEdit.SetInput(book, sheet, 0, 0, loan);
        PaSheetEdit.SetInput(book, sheet, 0, 1, "=A1*2");
        book.Names.Add(new PaSheetName { Name = "Tổng vốn", Sheet = sheet.Name, Cell = "B1" });
        return book;
    }

    private static void WithTempDb(Action<TempConnection> test)
    {
        string dbPath = Path.Combine(Path.GetTempPath(), "pa-test-" + Guid.NewGuid().ToString("N") + ".db");
        SQLiteConnection.CreateFile(dbPath);
        try
        {
            test(new TempConnection(dbPath));
        }
        finally
        {
            SQLiteConnection.ClearAllPools();
            GC.Collect();
            GC.WaitForPendingFinalizers();
            try { File.Delete(dbPath); } catch (IOException) { }
        }
    }

    private static void Exec(TempConnection connection, string sql, object args = null)
    {
        using IDbConnection db = new SQLiteConnection(connection.GetSqliteCon());
        db.Open();
        db.Execute(sql, args);
    }

    private static void TestStorage()
    {
        Section("40. Lưu mẫu và phương án hồ sơ (DB tạm, chuỗi Repository → Service → Business)");
        WithTempDb(connection =>
        {
            PhuongAnBusiness business = new PhuongAnBusiness(new PhuongAnService(new PhuongAnRepository(connection)));
            UserModel user = new UserModel { SiteId = 0, Id = Guid.NewGuid() };

            PaTemplateModel model = business.NewSheetTemplate(user, SmallBook("100"), "Chăn nuôi bò");
            Guid folderA = Guid.NewGuid();
            model.FolderIds.Add(folderA);
            ResponseModel<PaTemplateModel> saved = business.SaveTemplate(user, model);
            Check("Tạo bảng tự động và lưu mẫu bảng tính mới", saved.IsSuccess && saved.Data.Id != Guid.Empty && saved.Data.Revision == 1, saved.Message);
            Guid templateId = saved.Data.Id;

            PaTemplateModel loaded = business.GetTemplate(user, templateId);
            Check("Đọc lại đúng mã, sổ tính và loại hồ sơ gán", loaded.Code == model.Code && loaded.FolderIds.SequenceEqual(new[] { folderA }) && PaSheet.Deserialize(loaded.Definition).Names.Count == 1, loaded.Code);

            loaded.Title = "Chăn nuôi bò (sửa)";
            ResponseModel<PaTemplateModel> updated = business.SaveTemplate(user, loaded);
            Check("Sửa mẫu tăng Revision lên 2", updated.IsSuccess && updated.Data.Revision == 2, updated.Message);

            PaTemplateModel duplicate = business.NewSheetTemplate(user, SmallBook("1"), "Chăn nuôi bò");
            Check("Mẫu mới trùng mã được đổi mã tự động", duplicate.Code == model.Code + "_2", duplicate.Code);
            duplicate.Code = model.Code;
            ResponseModel<PaTemplateModel> dupSaved = business.SaveTemplate(user, duplicate);
            Check("Lưu trùng mã bị từ chối", !dupSaved.IsSuccess && dupSaved.Message.Contains("đã có"), dupSaved.Message);

            PaWorkbook brokenBook = SmallBook("1");
            brokenBook.Names.Add(new PaSheetName { Name = "Ô lạc", Sheet = "Không có", Cell = "A1" });
            ResponseModel<PaTemplateModel> brokenSaved = business.SaveTemplate(user, business.NewSheetTemplate(user, brokenBook, "Hỏng"));
            Check("Lưu mẫu có tên ô trỏ sheet không có bị từ chối kèm lý do", !brokenSaved.IsSuccess && brokenSaved.Message.Contains("Ô lạc"), brokenSaved.Message);

            PaTemplateModel notSheet = business.NewSheetTemplate(user, SmallBook("1"), "Kiểu cũ");
            notSheet.Definition = "{\"code\":\"X\",\"tables\":[]}";
            Check("Không lưu được mẫu không phải bảng tính", !business.SaveTemplate(user, notSheet).IsSuccess, null);

            ResponseModel<PaTemplateModel> copy = business.CopyTemplate(user, templateId);
            Check("Sao chép mẫu: mã mới, Origin = máy này", copy.IsSuccess && copy.Data.Code == model.Code + "_2" && copy.Data.Origin == PaOrigin.Local, copy.Message);

            Check("Loại hồ sơ được gán: thấy mẫu gán cho nó (gốc + bản sao giữ gán)", business.GetTemplatesForFolder(user, folderA).Count == 2, null);
            Check("Loại hồ sơ khác: không thấy mẫu đã gán riêng cho loại A", business.GetTemplatesForFolder(user, Guid.NewGuid()).Count == 0, null);
            Guid generalId = business.SaveTemplate(user, business.NewSheetTemplate(user, SmallBook("1"), "Mẫu chung")).Data.Id;
            Check("Mẫu chưa gán loại hồ sơ dùng cho mọi loại hồ sơ", business.GetTemplatesForFolder(user, Guid.NewGuid()).Count == 1 && business.GetTemplatesForFolder(user, folderA).Count == 3 && business.GetTemplatesForFolder(user, null).Count == 1, null);
            business.DeleteTemplate(user, generalId);
            business.SetTemplateVisible(user, copy.Data.Id, false);
            Check("Ẩn mẫu: không còn trong danh sách đang hiện", business.GetTemplates(user, false).Count == 1 && business.GetTemplates(user, true).Count == 2, null);

            // Dữ liệu kiểu cũ (3 bước / Excel) còn trong DB: bỏ qua, không làm hỏng danh sách.
            Exec(connection, "INSERT INTO PA_Templates (Id, SiteId, Code, Title, Definition, SchemaVersion, Revision, Origin, IsShow, CreatedTime, CreatedBy) VALUES (@id, 0, 'CU', 'Mẫu kiểu cũ', '{\"code\":\"CU\"}', 1, 1, 0, 1, @now, @by)",
                new { id = Guid.NewGuid(), now = DateTime.Now, by = user.Id });
            Check("Mẫu kiểu cũ trong DB không hiện ở danh sách", business.GetTemplates(user, true).Count == 2 && business.GetTemplates(user, true).All(t => PaSheet.IsSheet(t.Definition)), null);

            Exec(connection, "UPDATE PA_Templates SET Origin = 1 WHERE Id = @p0", new { p0 = templateId });
            PaTemplateModel synced = business.GetTemplate(user, templateId);
            Check("Mẫu đồng bộ được đánh dấu Nhận đồng bộ", synced.IsSynced, null);
            synced.Description = "Sửa tại máy nhận";
            ResponseModel<PaTemplateModel> syncedSave = business.SaveTemplate(user, synced);
            synced = business.GetTemplate(user, templateId);
            Check("Sửa thẳng mẫu nhận đồng bộ được, vẫn là mẫu Nhận đồng bộ", syncedSave.IsSuccess && synced.IsSynced && synced.Description == "Sửa tại máy nhận", syncedSave.Message);
            Check("Xoá mẫu đồng bộ bị từ chối (lần nhận sau sẽ có lại, nên ẩn)", !business.DeleteTemplate(user, templateId).IsSuccess, null);
            Check("Xoá mẫu riêng được", business.DeleteTemplate(user, copy.Data.Id).IsSuccess && business.GetTemplate(user, copy.Data.Id) == null, null);

            Guid clientId = Guid.NewGuid();
            PaInstanceModel first = business.NewInstance(user, clientId, null, synced);
            first.Title = "Phương án 1";
            ResponseModel<PaInstanceModel> firstSaved = business.SaveInstance(user, first);
            Check("Lưu phương án cho hồ sơ", firstSaved.IsSuccess && firstSaved.Data.Id != Guid.Empty, firstSaved.Message);
            Dictionary<string, string> cache = JsonHelper.Deserialize<Dictionary<string, string>>(firstSaved.Data.Result);
            Check("Lưu kèm giá trị ô đặt tên (cache)", cache != null && cache.TryGetValue("[Tổng vốn]", out string total) && total == "200", firstSaved.Data.Result);

            PaInstanceModel second = business.NewInstance(user, clientId, null, synced);
            second.Title = "Phương án 2";
            PaWorkbook edited = PaSheet.Deserialize(second.DefinitionSnapshot);
            PaSheetEdit.SetInput(edited, edited.Sheets[0], 0, 0, "1500000");
            second.DefinitionSnapshot = PaSheet.Serialize(edited);
            business.SaveInstance(user, second);
            List<PaInstanceModel> instances = business.GetInstances(user, clientId, null);
            Check("Mỗi hồ sơ chỉ một phương án đang dùng", instances.Count == 2 && instances.Count(i => i.IsActive) == 1 && business.GetActiveInstance(user, clientId, null).Title == "Phương án 2", null);
            Check("Phương án biết tên và Revision hiện tại của mẫu", instances.All(i => i.TemplateTitle == synced.Title && i.CurrentTemplateRevision == synced.Revision), null);

            PaDocxData docx = business.BuildDocxData(user, clientId);
            Check("Khoá Word lấy từ phương án đang dùng", docx != null && docx.Properties.Any(p => p.Key == "[PA.TenPhuongAn]" && p.Value == "Phương án 2"), null);
            Check("Số liệu sửa riêng cho hồ sơ được tính lại (1500000 × 2, ô không định dạng)", docx.Properties.Any(p => p.Key == "[Tổng vốn]" && p.Value == "3000000"), string.Join(" | ", docx.Properties.Select(p => p.Key + "=" + p.Value).ToArray()));
            Check("Hồ sơ không có phương án: không sinh khoá", business.BuildDocxData(user, Guid.NewGuid()) == null, null);

            // Mẫu đặt thêm tên ô / bảng sau khi hồ sơ đã lập phương án: hồ sơ nhận thêm, giữ số liệu của hồ sơ.
            PaTemplateModel later = business.GetTemplate(user, templateId);
            PaWorkbook laterBook = PaSheet.Deserialize(later.Definition);
            string sheetName = laterBook.Sheets[0].Name;
            laterBook.Names.Add(new PaSheetName { Name = "Tiền vay", Sheet = sheetName, Cell = "A1" });
            laterBook.Tables.Add(new PaSheetTable { Name = "Vốn", Sheet = sheetName, Range = "A1:B1", HeaderRows = 0 });
            laterBook.Names.First(n => n.Name == "Tổng vốn").Cell = "A1";
            later.Definition = PaSheet.Serialize(laterBook);
            ResponseModel<PaTemplateModel> laterSaved = business.SaveTemplate(user, later);
            Check("Lưu mẫu đặt thêm tên", laterSaved.IsSuccess, laterSaved.Message);
            PaInstanceModel active = business.GetActiveInstance(user, clientId, null);
            PaWorkbook activeBook = PaSheet.Deserialize(active.DefinitionSnapshot);
            PaNameSync sync = business.SyncTemplateNames(user, active, activeBook);
            int added = sync.Added;
            Check("Mẫu có bản mới: hồ sơ nhận thêm 2 tên mới (ô Tiền vay, bảng Vốn); ô Tổng vốn mẫu đổi chỗ nhưng dòng không có nhãn để xác nhận: giữ như hồ sơ",
                added == 2 && sync.Kept.Contains("Tổng vốn") && activeBook.Names.Count(n => n.Name.Equals("Tổng vốn", StringComparison.OrdinalIgnoreCase)) == 1 && activeBook.Names.First(n => n.Name.Equals("Tổng vốn", StringComparison.OrdinalIgnoreCase)).Cell == "B1", "thêm " + added);
            PaDocxData laterDocx = business.BuildDocxData(user, clientId);
            Check("In Word khi chưa mở lại phương án: có khoá mới, số liệu vẫn của hồ sơ", laterDocx.Properties.Any(p => p.Key == "[Tiền vay]" && p.Value == "1500000") && laterDocx.Blocks.Any(b => b.Key == "[Bảng.Vốn]"),
                string.Join(" | ", laterDocx.Properties.Select(p => p.Key + "=" + p.Value).ToArray()));
            Check("Phương án lập từ bản mẫu mới nhất: không thêm gì", business.SyncTemplateNames(user, business.NewInstance(user, clientId, null, business.GetTemplate(user, templateId)), PaSheet.NewBook()).Changed == 0, null);

            Guid oldClient = Guid.NewGuid();
            Exec(connection, "INSERT INTO Client_PhuongAn (Id, SiteId, ClientId, TemplateId, Title, DefinitionSnapshot, TemplateRevision, IsActive, CreatedTime, CreatedBy) VALUES (@id, 0, @c, @t, 'PA kiểu cũ', '{\"code\":\"CU\"}', 1, 1, @now, @by)",
                new { id = Guid.NewGuid(), c = oldClient, t = templateId, now = DateTime.Now, by = user.Id });
            Check("Hồ sơ chỉ có phương án kiểu cũ: không thấy phương án, không sinh khoá, không lỗi",
                business.GetInstances(user, oldClient, null).Count == 0 && business.GetActiveInstance(user, oldClient, null) == null && business.BuildDocxData(user, oldClient) == null, null);

            Check("Xoá phương án", business.DeleteInstance(user, firstSaved.Data.Id).IsSuccess && business.GetInstances(user, clientId, null).Count == 1, null);

            Guid copyId = Guid.NewGuid();
            using (IDbConnection db = new SQLiteConnection(connection.GetSqliteCon()))
            {
                db.Open();
                db.Execute("CREATE TABLE Client_ClientInfo (Id uniqueidentifier NOT NULL PRIMARY KEY)");
                db.Execute("INSERT INTO Client_ClientInfo (Id) VALUES (@a), (@b)", new { a = clientId, b = copyId });
                using (IDbTransaction tran = db.BeginTransaction())
                {
                    PhuongAnSchema.CopyInstances(db, tran, clientId, copyId, user.Id, 0);
                    tran.Commit();
                }
            }
            List<PaInstanceModel> copied = business.GetInstances(user, copyId, null);
            Check("Sao chép hồ sơ: phương án được sao chép sang hồ sơ mới (Id mới)", copied.Count == 1 && copied[0].Title == "Phương án 2" && copied[0].Id != business.GetActiveInstance(user, clientId, null).Id, null);
            using (IDbConnection db = new SQLiteConnection(connection.GetSqliteCon()))
            {
                db.Open();
                db.Execute("DELETE FROM Client_ClientInfo WHERE Id = @a", new { a = clientId });
                PhuongAnSchema.DeleteOrphanInstances(db);
            }
            Check("Xoá hồ sơ: phương án của hồ sơ bị xoá theo, hồ sơ khác còn nguyên", business.GetInstances(user, clientId, null).Count == 0 && business.GetInstances(user, copyId, null).Count == 1, null);
        });
    }

    private static void TestSyncMerge()
    {
        Section("41. Nhận đồng bộ mẫu phương án: trộn theo Id, ghi đè mẫu đã sửa tại máy nhận, giữ mẫu riêng");
        WithTempDb(connection =>
        {
            PhuongAnRepository repository = new PhuongAnRepository(connection);
            PhuongAnBusiness business = new PhuongAnBusiness(new PhuongAnService(repository));
            UserModel user = new UserModel { SiteId = 0, Id = Guid.NewGuid() };
            Guid knownFolder = Guid.NewGuid();
            // Mở DB một lần qua repository để tạo bảng phương án.
            business.GetTemplates(user, true);
            Exec(connection, "CREATE TABLE Template_Folders (Id uniqueidentifier NOT NULL PRIMARY KEY)");
            Exec(connection, "INSERT INTO Template_Folders (Id) VALUES (@p0)", new { p0 = knownFolder });
            string senderJson = PaSheet.Serialize(SmallBook("100"));
            Func<string, PaTemplateModel> make = title => business.NewSheetTemplate(user, SmallBook("1"), title);
            Guid localId = business.SaveTemplate(user, make("RIENG")).Data.Id;
            Guid syncedA = business.SaveTemplate(user, make("A")).Data.Id;
            Guid syncedB = business.SaveTemplate(user, make("B")).Data.Id;
            Exec(connection, "UPDATE PA_Templates SET Origin = 1 WHERE Id IN (@a, @b)", new { a = syncedA, b = syncedB });
            Exec(connection, "UPDATE PA_Templates SET IsShow = 0 WHERE Id = @a", new { a = syncedA });
            // Người dùng máy nhận đã sửa thẳng mẫu A nhiều lần (Revision lên 9, cao hơn bản máy gửi).
            Exec(connection, "UPDATE PA_Templates SET Revision = 9, Title = 'A sửa tại máy nhận' WHERE Id = @a", new { a = syncedA });

            DateTime now = DateTime.Now;
            Func<Guid, string, string, PA_TemplateEntity> incoming = (id, code, definition) => new PA_TemplateEntity
            {
                Id = id, SiteId = 0, Code = code, Title = code + " (máy gửi)", Definition = definition, SchemaVersion = 1, Revision = 7,
                Origin = PaOrigin.Local, IsShow = true, CreatedTime = now, CreatedBy = Guid.NewGuid()
            };
            Guid newC = Guid.NewGuid();
            Guid oldKind = Guid.NewGuid();
            Func<List<PA_TemplateEntity>> package = () => new List<PA_TemplateEntity>
            {
                incoming(syncedA, "A", senderJson), incoming(newC, "C", senderJson), incoming(localId, "RIENG", senderJson),
                incoming(oldKind, "CU", "{\"code\":\"CU\",\"tables\":[]}")
            };
            List<PA_TemplateFolderEntity> folders = new List<PA_TemplateFolderEntity>
            {
                new PA_TemplateFolderEntity { Id = Guid.NewGuid(), TemplateId = syncedA, FolderId = knownFolder, Position = 0 },
                new PA_TemplateFolderEntity { Id = Guid.NewGuid(), TemplateId = newC, FolderId = Guid.NewGuid(), Position = 0 }
            };
            ResponseModel<PaMergeReport> merged = repository.MergeSynced(user, package(), folders);
            PaMergeReport r = merged.Data;
            Check("Trộn thành công: thêm 1, cập nhật 1, xoá 1, giữ 1 mẫu riêng, 1 mẫu gán toàn loại hồ sơ lạ",
                merged.IsSuccess && r.Added == 1 && r.Updated == 1 && r.Removed == 1 && r.KeptLocal == 1 && r.SkippedFolders == 1 && r.UnassignedTemplates == 1,
                merged.Message + $" +{r.Added} ~{r.Updated} -{r.Removed} giữ {r.KeptLocal} bỏ {r.SkippedFolders}");
            PaTemplateModel a = business.GetTemplate(user, syncedA);
            Check("Mẫu đã sửa tại máy nhận bị ghi đè bằng bản máy gửi", a.Title == "A (máy gửi)" && a.Definition == senderJson && a.IsSynced, a.Title);
            Check("Revision không lùi mà tăng lên 10 để hồ sơ lập từ bản cũ biết mẫu đã đổi", a.Revision == 10, "Revision " + a.Revision);
            Check("Giữ lựa chọn ẩn mẫu của máy nhận", !a.IsShow, null);
            Check("Gán loại hồ sơ có ở máy nhận được nhận", a.FolderIds.SequenceEqual(new[] { knownFolder }), null);
            PaTemplateModel c = business.GetTemplate(user, newC);
            Check("Mẫu mới nhận về là mẫu Nhận đồng bộ, giữ Revision máy gửi; chỉ gán loại hồ sơ lạ thì giữ gán (không thành mẫu cho mọi loại)",
                c != null && c.IsSynced && c.Revision == 7 && c.FolderIds.Count == 1 && !business.GetTemplatesForFolder(user, knownFolder).Any(q => q.Id == newC), null);
            Check("Mẫu kiểu cũ trong gói không được nhận", business.GetTemplate(user, oldKind) == null && business.GetTemplates(user, true).Count == 3, null);
            Check("Mẫu đồng bộ máy gửi đã xoá thì máy nhận cũng xoá", business.GetTemplate(user, syncedB) == null, null);
            PaTemplateModel local = business.GetTemplate(user, localId);
            Check("Mẫu do máy nhận tạo không bị ghi đè hay xoá", local != null && local.Title == "RIENG" && !local.IsSynced, local?.Title);
            ResponseModel<PaMergeReport> again = repository.MergeSynced(user, package(), folders);
            int revisionAgain = business.GetTemplate(user, syncedA).Revision;
            Check("Nhận lại cùng gói: không đổi số mẫu, Revision giữ 10", again.IsSuccess && business.GetTemplates(user, true).Count == 3 && revisionAgain == 10, "Revision " + revisionAgain);
            ResponseModel<PaMergeReport> empty = repository.MergeSynced(user, new List<PA_TemplateEntity>(), new List<PA_TemplateFolderEntity>());
            Check("Gói rỗng xoá hết mẫu đồng bộ, còn mẫu riêng", empty.IsSuccess && business.GetTemplates(user, true).Select(t => t.Id).SequenceEqual(new[] { localId }), null);
        });
    }
}
