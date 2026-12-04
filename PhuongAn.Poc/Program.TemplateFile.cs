using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using BUS.PhuongAn;
using Daos.PhuongAn;
using Models.Entities;
using Models.Models.Core;
using Models.PhuongAn;
using MSel.PhuongAn;

namespace PhuongAn.Poc;

// Xuất / nhập file mẫu (.pamau) và trùng mã khi nhận đồng bộ.
internal static partial class Program
{
    private static void TestTemplateFile()
    {
        Section("43. Xuất / nhập file mẫu phương án (.pamau), mẫu trùng mã khi nhận đồng bộ");
        Guid folderX = Guid.NewGuid();
        PaTemplateFile file = null;
        Guid exportedId = Guid.Empty;
        // Máy xuất: hai mẫu, một mẫu gán loại hồ sơ X.
        WithTempDb(connection =>
        {
            PhuongAnBusiness business = new PhuongAnBusiness(new PhuongAnService(new PhuongAnRepository(connection)));
            UserModel user = new UserModel { SiteId = 0, Id = Guid.NewGuid() };
            business.GetTemplates(user, true);
            Exec(connection, "CREATE TABLE Template_Folders (Id uniqueidentifier NOT NULL PRIMARY KEY, Title TEXT, CategoryId uniqueidentifier NULL, Position INTEGER NULL)");
            Exec(connection, "CREATE TABLE Template_Categories (Id uniqueidentifier NOT NULL PRIMARY KEY, Title TEXT, GroupId uniqueidentifier NULL)");
            Exec(connection, "CREATE TABLE Template_Groups (Id uniqueidentifier NOT NULL PRIMARY KEY, Title TEXT)");
            Exec(connection, "INSERT INTO Template_Folders (Id, Title) VALUES (@p0, 'Vay tiêu dùng')", new { p0 = folderX });
            PaTemplateModel a = business.NewSheetTemplate(user, SmallBook("100"), "Mẫu A");
            a.GroupName = "Nhóm 1";
            a.FolderIds = new List<Guid> { folderX };
            exportedId = business.SaveTemplate(user, a).Data.Id;
            business.SaveTemplate(user, business.NewSheetTemplate(user, SmallBook("5"), "Mẫu B"));
            file = business.ExportTemplates(user, business.GetTemplates(user, true).Select(t => t.Id));
        });
        byte[] bytes = file.ToBytes();
        PaTemplateFile read = PaTemplateFile.FromBytes(bytes);
        Check("Xuất 2 mẫu ra file nén, đọc lại đủ nội dung và loại hồ sơ kèm tên", read.Templates.Count == 2 && read.Templates[0].Definition == file.Templates[0].Definition
            && read.Templates.First(t => t.Code == "MauA").Folders.Single().Title == "Vay tiêu dùng", bytes.Length + " byte");
        bool rejected;
        try { PaTemplateFile.FromBytes(System.Text.Encoding.UTF8.GetBytes("{\"x\":1}")); rejected = false; } catch (InvalidDataException) { rejected = true; }
        Check("File không phải .pamau bị từ chối", rejected, null);

        // Máy nhập: đã có mẫu riêng mã "MauA" và loại hồ sơ cùng tên (khác Id).
        WithTempDb(connection =>
        {
            PhuongAnRepository repository = new PhuongAnRepository(connection);
            PhuongAnBusiness business = new PhuongAnBusiness(new PhuongAnService(repository));
            UserModel user = new UserModel { SiteId = 0, Id = Guid.NewGuid() };
            business.GetTemplates(user, true);
            Exec(connection, "CREATE TABLE Template_Folders (Id uniqueidentifier NOT NULL PRIMARY KEY, Title TEXT, CategoryId uniqueidentifier NULL, Position INTEGER NULL)");
            Exec(connection, "CREATE TABLE Template_Categories (Id uniqueidentifier NOT NULL PRIMARY KEY, Title TEXT, GroupId uniqueidentifier NULL)");
            Exec(connection, "CREATE TABLE Template_Groups (Id uniqueidentifier NOT NULL PRIMARY KEY, Title TEXT)");
            Guid folderHere = Guid.NewGuid();
            Exec(connection, "INSERT INTO Template_Folders (Id, Title) VALUES (@p0, 'Vay tiêu dùng')", new { p0 = folderHere });
            PaTemplateModel own = business.NewSheetTemplate(user, SmallBook("1"), "Mẫu A");
            Guid ownId = business.SaveTemplate(user, own).Data.Id;

            PaImportReport skip = business.ImportTemplates(user, read.Templates, PaImportDuplicate.Skip);
            Check("Bỏ qua mẫu trùng mã: chỉ thêm mẫu B", skip.Added == 1 && skip.Skipped == 1 && business.GetTemplates(user, true).Count == 2, $"+{skip.Added} bỏ {skip.Skipped}");

            PaImportReport add = business.ImportTemplates(user, read.Templates.Where(t => t.Code == "MauA"), PaImportDuplicate.AddNew);
            PaTemplateModel added = business.GetTemplate(user, add.ImportedIds.Single());
            Check("Thêm mẫu trùng thành mẫu riêng mới: đổi mã MauA_2, tên thêm «(nhập từ file)», Id mới",
                added.Code == "MauA_2" && added.Title == "Mẫu A (nhập từ file)" && !added.IsSynced && added.Id != exportedId, added.Code + " / " + added.Title);
            Check("Loại hồ sơ khác Id nhưng cùng tên được gán đúng", added.FolderIds.SequenceEqual(new[] { folderHere }), null);
            Check("Mẫu riêng sẵn có không bị đổi", business.GetTemplate(user, ownId).Code == "MauA" && business.GetTemplate(user, ownId).Definition == own.Definition, null);

            business.SetTemplateVisible(user, ownId, false);
            PaImportReport over = business.ImportTemplates(user, read.Templates.Where(t => t.Code == "MauA"), PaImportDuplicate.Overwrite);
            PaTemplateModel overwritten = business.GetTemplate(user, ownId);
            Check("Ghi đè mẫu trùng: nội dung theo file, giữ mã, giữ ẩn, tăng bản", over.Overwritten == 1 && overwritten.Code == "MauA" && !overwritten.IsShow
                && overwritten.Definition == read.Templates.First(t => t.Code == "MauA").Definition && overwritten.Revision == 2, "bản " + overwritten.Revision);

            // Nhận đồng bộ một mẫu mới có mã "MauB" trùng mẫu riêng vừa nhập: mẫu nhận về đổi mã, cả hai vẫn sửa / lưu được.
            DateTime now = DateTime.Now;
            Guid syncedId = Guid.NewGuid();
            PA_TemplateEntity incoming = new PA_TemplateEntity { Id = syncedId, Code = "MauB", Title = "Mẫu B (người gửi)", Definition = PaSheet.Serialize(SmallBook("9")), SchemaVersion = 1, Revision = 3, IsShow = true, CreatedTime = now, CreatedBy = Guid.NewGuid() };
            ResponseModel<PaMergeReport> merged = repository.MergeSynced(user, new List<PA_TemplateEntity> { incoming }, new List<PA_TemplateFolderEntity>());
            PaTemplateModel synced = business.GetTemplate(user, syncedId);
            Check("Mẫu nhận đồng bộ trùng mã mẫu riêng: đổi mã thành MauB_2, mẫu riêng giữ MauB", merged.IsSuccess && merged.Data.RenamedCodes == 1 && synced.Code == "MauB_2"
                && business.GetTemplates(user, true).Count(t => t.Code == "MauB") == 1, synced?.Code);
            PaTemplateModel localB = business.GetTemplates(user, true).First(t => t.Code == "MauB");
            Check("Sau đồng bộ, lưu lại mẫu riêng và mẫu nhận về đều được (không báo trùng mã)", business.SaveTemplate(user, localB).IsSuccess && business.SaveTemplate(user, business.GetTemplate(user, syncedId)).IsSuccess, null);
            ResponseModel<PaMergeReport> again = repository.MergeSynced(user, new List<PA_TemplateEntity> { incoming }, new List<PA_TemplateFolderEntity>());
            Check("Nhận lại cùng gói: mã vẫn MauB_2, mẫu riêng vẫn còn", again.IsSuccess && business.GetTemplate(user, syncedId).Code == "MauB_2" && business.GetTemplates(user, true).Count == 4, null);
        });
    }
}
