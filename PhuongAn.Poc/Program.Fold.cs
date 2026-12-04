using System.IO;
using System.Linq;
using Models.PhuongAn;

namespace PhuongAn.Poc;

// Gộp sheet phụ KhoaWord / Bang_... về sheet tính.
internal static partial class Program
{
    private static void TestFold()
    {
        Section("35. Gộp sheet phụ KhoaWord / Bang_... về sheet tính CNBoSS");
        PaWorkbook book = PaXlsxReader.Read(File.ReadAllBytes(Path.Combine(DataDir, "CNBoSS.xlsx")), "CNBoSS.xlsx").Workbook;
        PaWorkbook before = book.Clone();
        XlCalc.Calculate(before);
        var outBefore = PaSheetDocx.Outputs(before);
        PaFoldReport report = PaSheetFold.Fold(book);
        Line("   Gộp " + report.Names + " ô, " + report.Tables + " bảng; bỏ sheet: " + string.Join(", ", report.RemovedSheets.ToArray()) + (report.Kept.Count > 0 ? "; giữ: " + string.Join(", ", report.Kept.ToArray()) : string.Empty));
        foreach (PaSheetTable t in book.Tables)
        {
            PaSheetTableData data = PaSheetDocx.TableData(book, t);
            Line("   bảng " + t.Name + ": " + t.Sheet + "!" + t.Range + " tiêu đề " + t.HeaderRows + " bỏ dòng 0 ở cột " + t.SkipColumn + " | cột: " + string.Join(", ", data.ColumnNames.ToArray()) + " | " + data.DataRows.Count + " dòng");
        }
        Check("Chỉ còn sheet tính CNBoSS", book.Sheets.Count == 1 && book.Sheets[0].Name == "CNBoSS", string.Join(", ", book.Sheets.Select(s => s.Name).ToArray()));
        Check("45 ô và 10 bảng đều trỏ vào CNBoSS", book.Names.Count == 45 && book.Tables.Count == 10 && book.Names.All(n => n.Sheet == "CNBoSS") && book.Tables.All(t => t.Sheet == "CNBoSS"), report.Kept.Count + " giữ");
        var outAfter = PaSheetDocx.Outputs(book);
        var diff = outBefore.Where(p => !outAfter.TryGetValue(p.Key, out string v) || v != p.Value).Select(p => p.Key + ": " + p.Value + " → " + (outAfter.TryGetValue(p.Key, out string v2) ? v2 : "(mất)")).ToList();
        Check("Giá trị ô đặt tên đưa vào Word không đổi sau khi gộp", diff.Count == 0, string.Join(" | ", diff.Take(6).ToArray()));
        PaSheetTable dauTu = book.Tables.First(t => t.Name == "DauTu");
        PaSheetTableData dauTuData = PaSheetDocx.TableData(book, dauTu);
        Check("Bảng DauTu thành CNBoSS!A27:F36, tiêu đề dòng 27, có cột STT, bỏ dòng 0 đồng", dauTu.Range == "A27:F36" && dauTu.HeaderRows == 1 && dauTuData.SttColumn == 0 && dauTuData.DataRows.Count == 5, dauTu.Range + " " + dauTuData.DataRows.Count + " dòng");
        var rowDiff = before.Tables.Select(t => new { t.Name, Before = PaSheetDocx.TableData(before, t).DataRows.Count, After = PaSheetDocx.TableData(book, book.Tables.First(x => x.Name == t.Name)).DataRows.Count })
            .Where(x => x.Before != x.After).Select(x => x.Name + " " + x.Before + "→" + x.After).ToList();
        // Khác do dòng đang ẩn trên CNBoSS (bảng trên sheet tính bỏ dòng ẩn) và dòng mục lớn nằm giữa tiêu đề và dữ liệu.
        Line("   Số dòng vào Word đổi so với sheet Bang_: " + (rowDiff.Count == 0 ? "không" : string.Join(", ", rowDiff.ToArray())));
        PaSheetTable cpgt = book.Tables.First(t => t.Name == "CPGT");
        Check("Bảng không có dòng tiêu đề giữ tên cột cũ cho khoá [CPGT.TenKM]", cpgt.HeaderRows == 0 && PaSheetDocx.TableData(book, cpgt).ColumnNames.SequenceEqual(new[] { "TenKM", "DVT", "TyLe", "CoSo", "ThanhTien" }), null);
        Check("Gộp lần nữa không đổi gì", !PaSheetFold.Fold(book).Changed, null);
    }
}
