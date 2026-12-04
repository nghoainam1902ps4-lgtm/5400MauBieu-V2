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

// Các lỗi tìm ra khi rà lại tính năng: cột lọc của bảng, cắt – dán, hồ sơ tự chỉnh tên ô, xoá phương án đang dùng,
// phương án của tab đã xoá, mẫu gán loại hồ sơ máy này chưa có.
internal static partial class Program
{
    private static void TestReviewFixes()
    {
        Section("44. Chèn / xoá cột trong bảng cho Word: cột lọc dòng và tên cột dời theo");
        PaWorkbook book = PaSheet.NewBook();
        PaWorksheet sheet = book.Sheets[0];
        book.Tables.Add(new PaSheetTable { Name = "T", Sheet = sheet.Name, Range = "B1:E5", HeaderRows = 0, SkipColumn = 3, ColumnNames = new List<string> { "a", "b", "c", "d" } });
        PaSheetEdit.InsertCols(book, sheet, 2, 1);
        PaSheetTable t = book.Tables[0];
        Check("Chèn cột vào giữa bảng: vùng nở ra, cột lọc vẫn là cột cũ, cột mới chưa có tên",
            t.Range == "B1:F5" && t.SkipColumn == 4 && t.ColumnNames.SequenceEqual(new[] { "a", "", "b", "c", "d" }), t.Range + " lọc " + t.SkipColumn + " [" + string.Join(",", t.ColumnNames.ToArray()) + "]");
        PaSheetEdit.InsertCols(book, sheet, 0, 2);
        Check("Chèn cột bên trái bảng: cột lọc tính trong vùng không đổi", t.Range == "D1:H5" && t.SkipColumn == 4 && t.ColumnNames.Count == 5, t.Range + " lọc " + t.SkipColumn);
        PaSheetEdit.DeleteCols(book, sheet, 3, 1);
        Check("Xoá cột đầu bảng: cột lọc và tên cột lùi theo", t.Range == "D1:G5" && t.SkipColumn == 3 && t.ColumnNames.SequenceEqual(new[] { "", "b", "c", "d" }), t.Range + " lọc " + t.SkipColumn + " [" + string.Join(",", t.ColumnNames.ToArray()) + "]");
        PaSheetEdit.DeleteCols(book, sheet, 6, 1);
        Check("Xoá đúng cột lọc: bảng thôi lọc theo cột", t.Range == "D1:F5" && t.SkipColumn == -1 && t.ColumnNames.SequenceEqual(new[] { "", "b", "c" }), t.Range + " lọc " + t.SkipColumn);
        book.Tables.Add(new PaSheetTable { Name = "H", Sheet = sheet.Name, Range = "A10:C13", HeaderRows = 2 });
        PaSheetEdit.DeleteRows(book, sheet, 9, 1);
        Check("Xoá một dòng tiêu đề của bảng: còn 1 dòng tiêu đề", book.Tables[1].Range == "A10:C12" && book.Tables[1].HeaderRows == 1, book.Tables[1].Range + " tiêu đề " + book.Tables[1].HeaderRows);

        Section("45. Cắt – dán ô: tên ô, bảng và công thức trỏ tới dời theo (như Excel)");
        book = PaSheet.NewBook();
        sheet = book.Sheets[0];
        PaSheetEdit.SetInput(book, sheet, 0, 0, "5");
        PaSheetEdit.SetInput(book, sheet, 1, 0, "7");
        PaSheetEdit.SetInput(book, sheet, 0, 1, "=A1*2");
        PaSheetEdit.SetInput(book, sheet, 0, 2, "=SUM(A1:A2)+SUM(A1:A9)+$A$2");
        book.Names.Add(new PaSheetName { Name = "X", Sheet = sheet.Name, Cell = "A1" });
        book.Names.Add(new PaSheetName { Name = "Y", Sheet = sheet.Name, Cell = "B1" });
        book.Tables.Add(new PaSheetTable { Name = "T", Sheet = sheet.Name, Range = "A1:A2", HeaderRows = 0 });
        PaClip clip = PaSheetEdit.Copy(book, sheet, new PaRange(0, 0, 1, 0), cut: true);
        PaSheetEdit.Paste(book, sheet, new PaRange(4, 3, 4, 3), clip);
        Check("Ô nguồn trống, ô đích nhận giá trị", sheet.Get(0, 0) == null && Equals(sheet.Get(4, 3)?.Value, 5d) && Equals(sheet.Get(5, 3)?.Value, 7d), null);
        Check("Công thức trỏ tới ô đã cắt dời theo; vùng chỉ dời khi nằm trọn trong vùng cắt",
            sheet.Get(0, 1).Formula == "D5*2" && sheet.Get(0, 2).Formula == "SUM(D5:D6)+SUM(A1:A9)+$D$6", sheet.Get(0, 1).Formula + " | " + sheet.Get(0, 2).Formula);
        Check("Tên ô và bảng trong vùng cắt dời theo, tên ngoài vùng giữ nguyên",
            book.Names[0].Cell == "D5" && book.Names[1].Cell == "B1" && book.Tables[0].Range == "D5:D6", book.Names[0].Cell + " " + book.Names[1].Cell + " " + book.Tables[0].Range);
        // Cắt công thức sang sheet khác: tham chiếu không ghi tên sheet vẫn chỉ sheet cũ; nơi khác trỏ tới nó thì theo sang sheet mới.
        PaWorksheet second = book.AddSheet("S2");
        PaSheetEdit.SetInput(book, sheet, 2, 2, "=B1+1");
        clip = PaSheetEdit.Copy(book, sheet, new PaRange(0, 1, 0, 1), cut: true);
        PaSheetEdit.Paste(book, second, new PaRange(0, 0, 0, 0), clip);
        string own = PaAddress.QuoteSheet(sheet.Name);
        Check("Cắt sang sheet khác: công thức được ghi rõ sheet cũ, công thức trỏ tới nó và tên ô theo sang sheet mới",
            second.Get(0, 0).Formula == own + "!D5*2" && sheet.Get(2, 2).Formula == PaAddress.QuoteSheet("S2") + "!A1+1" && book.Names[1].Sheet == "S2" && book.Names[1].Cell == "A1",
            second.Get(0, 0).Formula + " | " + sheet.Get(2, 2).Formula + " | " + book.Names[1].Sheet + "!" + book.Names[1].Cell);
        clip = PaSheetEdit.Copy(book, sheet, new PaRange(4, 3, 4, 3));
        PaRange pasted = PaSheetEdit.Paste(book, sheet, new PaRange(7, 0, 8, 1), clip);
        Check("Chép (không cắt) vẫn điền cả vùng chọn và không dời tên", pasted.Rows == 2 && pasted.Cols == 2 && book.Names[0].Cell == "D5", null);

        Section("46. Mẫu lưu lại mà không đổi tên ô / bảng: giữ chỗ hồ sơ tự chỉnh");
        PaWorkbook v1 = PaSheet.NewBook();
        PaWorksheet s = v1.Sheets[0];
        string[][] rows =
        {
            new[] { "STT", "Khoản mục", "Tiền" },
            new[] { "1", "Máy", "100" },
            new[] { "2", "Bò", "200" },
            new[] { "", "Tổng", "=SUM(C2:C3)" },
        };
        for (int r = 0; r < rows.Length; r++)
        {
            for (int c = 0; c < 3; c++)
            {
                if (rows[r][c].Length > 0)
                {
                    PaSheetEdit.SetInput(v1, s, r, c, rows[r][c]);
                }
            }
        }
        v1.Tables.Add(new PaSheetTable { Name = "DauTu", Sheet = s.Name, Range = "A1:C3", HeaderRows = 1 });
        v1.Names.Add(new PaSheetName { Name = "Tổng vốn", Sheet = s.Name, Cell = "C4" });
        // Hồ sơ lập từ bản 1 (đã ghi tên của mẫu), rồi tự trỏ ô sang B4 và cho bảng lấy cả dòng Tổng.
        PaWorkbook inst = v1.Clone();
        inst.TemplateNames = PaSheetEdit.NameBaseline(v1);
        inst.Names[0].Cell = "B4";
        inst.Tables[0].Range = "A1:C4";
        inst = PaSheet.Deserialize(PaSheet.Serialize(inst));
        Check("Tên của mẫu ở lần nhận trước được lưu cùng sổ tính của hồ sơ", inst.TemplateNames != null && inst.TemplateNames.Count == 2, null);
        // Bản 2 của mẫu: chỉ đặt thêm một ô, không đụng tới bảng và ô cũ.
        PaWorkbook v2 = v1.Clone();
        v2.Names.Add(new PaSheetName { Name = "Máy", Sheet = s.Name, Cell = "C2" });
        PaNameSync sync = PaSheetEdit.SyncNames(inst, v2);
        Check("Mẫu chỉ thêm tên mới: hồ sơ nhận tên mới, ô và bảng đã tự chỉnh giữ nguyên",
            sync.Added == 1 && sync.Updated == 0 && sync.Kept.Count == 0 && inst.Names[0].Cell == "B4" && inst.Tables[0].Range == "A1:C4",
            "thêm " + sync.Added + ", cập nhật " + sync.Updated + " | " + inst.Names[0].Cell + " " + inst.Tables[0].Range);
        // Bản 3 của mẫu: bảng thật sự đổi vùng -> hồ sơ lấy theo mẫu như trước.
        PaWorkbook v3 = v2.Clone();
        v3.Tables[0].Range = "A1:C2";
        sync = PaSheetEdit.SyncNames(inst, v3);
        Check("Mẫu thật sự đổi vùng bảng: hồ sơ lấy theo mẫu, ô không đổi ở mẫu vẫn giữ của hồ sơ",
            sync.Updated == 1 && inst.Tables[0].Range == "A1:C2" && inst.Names[0].Cell == "B4", "cập nhật " + sync.Updated + " | " + inst.Tables[0].Range + " " + inst.Names[0].Cell);
        // Hồ sơ lập từ bản phần mềm cũ (chưa ghi tên của mẫu): như trước, lấy theo mẫu rồi ghi lại.
        PaWorkbook old = v1.Clone();
        old.Names[0].Cell = "B4";
        sync = PaSheetEdit.SyncNames(old, v2);
        Check("Hồ sơ cũ chưa ghi tên của mẫu: nhận như trước, rồi ghi lại để lần sau so", sync.Updated == 1 && old.Names[0].Cell == "C4" && old.TemplateNames != null, null);

        WithTempDb(connection =>
        {
            PhuongAnBusiness business = new PhuongAnBusiness(new PhuongAnService(new PhuongAnRepository(connection)));
            UserModel user = new UserModel { SiteId = 0, Id = Guid.NewGuid() };
            PaTemplateModel template = business.SaveTemplate(user, business.NewSheetTemplate(user, SmallBook("100"), "Mẫu A")).Data;
            Guid client = Guid.NewGuid();
            PaInstanceModel fresh = business.NewInstance(user, client, null, template);
            PaWorkbook own2 = PaSheet.Deserialize(fresh.DefinitionSnapshot);
            PaNameSync first = business.SyncTemplateNames(user, fresh, own2);
            Check("Phương án mới lập: ghi tên của đúng bản mẫu đang dùng, không đổi gì", first.Changed == 0 && own2.TemplateNames != null && own2.TemplateNames.Count == 1, null);
            own2.Names[0].Cell = "A1";
            fresh.DefinitionSnapshot = PaSheet.Serialize(own2);
            Guid id = business.SaveInstance(user, fresh).Data.Id;
            template.Description = "sửa mô tả";
            business.SaveTemplate(user, template);
            PaInstanceModel reopened = business.GetInstance(user, id);
            PaWorkbook again = PaSheet.Deserialize(reopened.DefinitionSnapshot);
            PaNameSync second2 = business.SyncTemplateNames(user, reopened, again);
            Check("Mẫu lưu lại (tăng bản) mà không đổi tên ô: mở lại hồ sơ vẫn giữ ô đã tự chỉnh",
                reopened.CurrentTemplateRevision > reopened.TemplateRevision && second2.Changed == 0 && again.Names[0].Cell == "A1", again.Names[0].Cell);

            Section("47. Xoá phương án đang «Dùng cho Word»: phương án còn lại được dùng");
            PaInstanceModel older = SaveScoped(business, user, template, client, null, "PA cũ", TableBook("10", "Vốn"));
            Guid tab = Guid.NewGuid();
            PaInstanceModel tabOnly = SaveScoped(business, user, template, client, tab, "PA của tab", TableBook("20", "Vốn"));
            PaInstanceModel newest = SaveScoped(business, user, template, client, null, "PA mới", TableBook("30", "Vốn"));
            Check("Trước khi xoá: phương án lưu sau cùng đang dùng cho Word", business.GetActiveInstance(user, client, null).Id == newest.Id, null);
            business.DeleteInstance(user, newest.Id);
            PaInstanceModel active = business.GetActiveInstance(user, client, null);
            Check("Xoá phương án đang dùng: phương án sửa gần nhất còn lại của hồ sơ được dùng, không lấy của tab",
                active != null && active.AssetId == null && active.Id != tabOnly.Id && business.BuildDocxData(user, client) != null, active?.Title);
            Check("Phương án của tab không bị đụng tới", business.GetActiveInstance(user, client, tab).Id == tabOnly.Id, null);
            PaInstanceModel unused = business.GetInstances(user, client, null).First(i => i.Id != active.Id);
            business.DeleteInstance(user, unused.Id);
            Check("Xoá phương án không dùng: phương án đang dùng giữ nguyên", !unused.IsActive && business.GetActiveInstance(user, client, null).Id == active.Id && older.Id != Guid.Empty, null);

            Section("48. Lưu hồ sơ: xoá phương án của tab không còn trong hồ sơ");
            Guid otherClient = Guid.NewGuid();
            Guid goneTab = Guid.NewGuid();
            Guid otherTab = Guid.NewGuid();
            Exec(connection, "CREATE TABLE Client_Assets (Id uniqueidentifier NOT NULL PRIMARY KEY, ClientId uniqueidentifier NULL)");
            Exec(connection, "INSERT INTO Client_Assets (Id, ClientId) VALUES (@t, @c)", new { t = tab, c = client });
            SaveScoped(business, user, template, client, goneTab, "PA của tab đã xoá", TableBook("40", "Vốn"));
            SaveScoped(business, user, template, otherClient, otherTab, "PA tab mới của hồ sơ khác đang mở", TableBook("50", "Vốn"));
            using (IDbConnection db = new SQLiteConnection(connection.GetSqliteCon()))
            {
                db.Open();
                using IDbTransaction tran = db.BeginTransaction();
                PhuongAnSchema.DeleteOrphanTabInstances(db, tran, client);
                tran.Commit();
            }
            Check("Phương án của tab đã xoá bị xoá theo; của tab còn, của cả hồ sơ và của hồ sơ khác giữ nguyên",
                business.GetInstances(user, client, goneTab).Count == 0 && business.GetInstances(user, client, tab).Count == 1
                && business.GetInstances(user, client, null).Count == 1 && business.GetInstances(user, otherClient, otherTab).Count == 1, null);
        });

        Section("50. Tính lại với ngăn xếp nhỏ: chuỗi công thức dài vẫn ra đúng");
        foreach (int length in new[] { 3000, 9000 })
        {
            // Chuỗi ngược: A1 = A2+1, A2 = A3+1, ... ô cuối = 1; tính A1 trước nên phải đi sâu hết chuỗi.
            PaWorkbook chain = PaSheet.NewBook();
            PaWorksheet cs = chain.Sheets[0];
            for (int r = 0; r < length - 1; r++)
            {
                cs.GetOrAdd(r, 0).Formula = "A" + (r + 2) + "+1";
            }
            cs.GetOrAdd(length - 1, 0).Value = 1d;
            XlCalc deep = XlCalc.Calculate(chain);
            Check("Chuỗi " + length + " công thức nối ngược: ra " + length + ", không báo vòng lặp", Equals(cs.Get(0, 0).Result, (double)length) && deep.Cycles.Count == 0,
                cs.Get(0, 0).Result + " | vòng lặp " + deep.Cycles.Count);
        }
        PaWorkbook loop = PaSheet.NewBook();
        loop.Sheets[0].GetOrAdd(0, 0).Formula = "B1+1";
        loop.Sheets[0].GetOrAdd(0, 1).Formula = "A1+1";
        Check("Vòng lặp thật vẫn được báo", XlCalc.Calculate(loop).Cycles.Count > 0 && Equals(loop.Sheets[0].Get(0, 0).Result, XlError.Cycle), null);

        Section("49. Nhập mẫu gán loại hồ sơ máy này chưa có: không thành mẫu dùng cho mọi loại");
        WithTempDb(connection =>
        {
            PhuongAnBusiness business = new PhuongAnBusiness(new PhuongAnService(new PhuongAnRepository(connection)));
            UserModel user = new UserModel { SiteId = 0, Id = Guid.NewGuid() };
            business.GetTemplates(user, true);
            Exec(connection, "CREATE TABLE Template_Folders (Id uniqueidentifier NOT NULL PRIMARY KEY, Title TEXT, CategoryId uniqueidentifier NULL, Position INTEGER NULL)");
            Exec(connection, "CREATE TABLE Template_Categories (Id uniqueidentifier NOT NULL PRIMARY KEY, Title TEXT, GroupId uniqueidentifier NULL)");
            Exec(connection, "CREATE TABLE Template_Groups (Id uniqueidentifier NOT NULL PRIMARY KEY, Title TEXT)");
            Guid here = Guid.NewGuid();
            Exec(connection, "INSERT INTO Template_Folders (Id, Title) VALUES (@p0, 'Vay kinh doanh')", new { p0 = here });
            Guid strange = Guid.NewGuid();
            PaTemplateFileItem item = new PaTemplateFileItem
            {
                Id = Guid.NewGuid(), Code = "Rieng", Title = "Mẫu chỉ cho một loại", Definition = PaSheet.Serialize(SmallBook("1")), SchemaVersion = 1,
                Folders = new List<PaTemplateFileFolder> { new PaTemplateFileFolder { Id = strange, Title = "Vay tiêu dùng" } }
            };
            PaImportReport report = business.ImportTemplates(user, new[] { item }, PaImportDuplicate.AddNew);
            PaTemplateModel imported = business.GetTemplate(user, report.ImportedIds.Single());
            Check("Mẫu nhập về giữ giới hạn loại hồ sơ, có báo để người dùng chọn lại",
                report.Added == 1 && report.UnassignedTemplates == 1 && imported.FolderIds.SequenceEqual(new[] { strange }), "gán " + imported.FolderIds.Count);
            Check("Mẫu đó chưa hiện ở loại hồ sơ nào của máy này", business.GetTemplatesForFolder(user, here).Count == 0 && business.GetTemplatesForFolder(user, null).Count == 0, null);
            imported.FolderIds = new List<Guid> { here };
            business.SaveTemplate(user, imported);
            item.Definition = PaSheet.Serialize(SmallBook("2"));
            PaImportReport over = business.ImportTemplates(user, new[] { item }, PaImportDuplicate.Overwrite);
            Check("Ghi đè bằng file gán loại hồ sơ lạ: giữ loại hồ sơ mẫu đang có ở máy này",
                over.Overwritten == 1 && business.GetTemplate(user, imported.Id).FolderIds.SequenceEqual(new[] { here }) && business.GetTemplatesForFolder(user, here).Count == 1, null);
        });

        Section("51. Khoá Word: ô đặt tên đi qua dòng hồ sơ, chỉ khoá bảng là phương án tự điền");
        PaWorkbook keyBook = TableBook("10", "Vốn");
        XlCalc.Calculate(keyBook);
        List<string> allKeys = PaSheetDocx.ListKeys(keyBook);
        List<string> tableKeys = PaKeys.List(PaSheet.Serialize(keyBook));
        Check("«Chép khoá» không còn [PA.TenPhuongAn], vẫn có khoá ô và khoá bảng",
            !allKeys.Contains("[PA.TenPhuongAn]") && allKeys.Contains("[Tổng vốn]") && allKeys.Contains("[Bảng.Vốn]") && allKeys.Contains("[Vốn.STT]"), string.Join(" ", allKeys.ToArray()));
        Check("Kiểm tra file mẫu biểu chỉ nhận khoá bảng của phương án (khoá ô thiếu dòng hồ sơ thì báo đỏ)",
            tableKeys.Contains("[Bảng.Vốn]") && tableKeys.Contains("[Vốn.STT]") && !tableKeys.Contains("[Tổng vốn]") && !tableKeys.Contains("[PA.TenPhuongAn]"), string.Join(" ", tableKeys.ToArray()));

        Section("52. File .pamau có phần tử rỗng: bỏ qua phần tử đó");
        PaTemplateFile holed = new PaTemplateFile { ExportedTime = DateTime.Now };
        holed.Templates.Add(null);
        holed.Templates.Add(new PaTemplateFileItem { Id = Guid.NewGuid(), Code = "ConLai", Title = "Còn lại", Definition = PaSheet.Serialize(SmallBook("1")), SchemaVersion = 1 });
        PaTemplateFile readBack = PaTemplateFile.FromBytes(holed.ToBytes());
        Check("Đọc file: còn đúng mẫu hợp lệ", readBack.Templates.Count == 1 && readBack.Templates[0].Title == "Còn lại", readBack.Templates.Count.ToString());

        Section("53. Xoá người dùng: phương án của tab người đó tạo xoá theo");
        WithTempDb(connection =>
        {
            PhuongAnBusiness business = new PhuongAnBusiness(new PhuongAnService(new PhuongAnRepository(connection)));
            UserModel user = new UserModel { SiteId = 0, Id = Guid.NewGuid() };
            UserModel leaving = new UserModel { SiteId = 0, Id = Guid.NewGuid() };
            PaTemplateModel template = business.SaveTemplate(user, business.NewSheetTemplate(user, SmallBook("1"), "Mẫu")).Data;
            Guid client = Guid.NewGuid();
            Guid tabMine = Guid.NewGuid();
            Guid tabTheirs = Guid.NewGuid();
            Exec(connection, "CREATE TABLE Client_Assets (Id uniqueidentifier NOT NULL PRIMARY KEY, SiteId INTEGER NOT NULL DEFAULT 0, ClientId uniqueidentifier NULL, CreatedBy uniqueidentifier NULL)");
            Exec(connection, "INSERT INTO Client_Assets (Id, ClientId, CreatedBy) VALUES (@m, @c, @me), (@t, @c, @them)", new { m = tabMine, t = tabTheirs, c = client, me = user.Id, them = leaving.Id });
            SaveScoped(business, user, template, client, null, "PA hồ sơ", SmallBook("1"));
            SaveScoped(business, user, template, client, tabMine, "PA tab của tôi", SmallBook("2"));
            SaveScoped(business, user, template, client, tabTheirs, "PA tab của người sắp xoá", SmallBook("3"));
            using (IDbConnection db = new SQLiteConnection(connection.GetSqliteCon()))
            {
                db.Open();
                PhuongAnSchema.DeleteInstancesOfUserAssets(db, null, 0, leaving.Id);
            }
            Check("Chỉ phương án của tab người bị xoá tạo mất theo; tab khác và phương án của cả hồ sơ giữ nguyên",
                business.GetInstances(user, client, tabTheirs).Count == 0 && business.GetInstances(user, client, tabMine).Count == 1 && business.GetInstances(user, client, null).Count == 1, null);
        });
    }
}
