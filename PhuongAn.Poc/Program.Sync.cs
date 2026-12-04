using System.Linq;
using Models.PhuongAn;

namespace PhuongAn.Poc;

// Hồ sơ nhận tên ô / bảng (thêm mới và vùng đã sửa) từ bản mới của mẫu.
internal static partial class Program
{
    private static void TestSyncNames()
    {
        Section("37. Hồ sơ nhận vùng bảng / ô mẫu đã sửa");
        PaWorkbook v1 = PaSheet.NewBook();
        PaWorksheet s = v1.Sheets[0];
        string[][] rows =
        {
            new[] { "STT", "Khoản mục", "Tiền" },
            new[] { "1", "Máy", "100" },
            new[] { "2", "Bò", "200" },
            new[] { "", "Tổng", "=SUM(C2:C3)" },
            new[] { "", "", "" },
            new[] { "", "Tổng vốn", "=C4" },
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

        // Hồ sơ lập từ bản 1; người dùng tự đặt thêm một ô.
        PaWorkbook inst = v1.Clone();
        inst.Names.Add(new PaSheetName { Name = "Riêng hồ sơ", Sheet = s.Name, Cell = "C2" });

        // Bản 2 của mẫu: bảng lấy cả dòng Tổng, ô Tổng vốn trỏ sang C6, thêm bảng mới.
        PaWorkbook v2 = v1.Clone();
        v2.Tables[0].Range = "A1:C4";
        v2.Names[0].Cell = "C6";
        v2.Tables.Add(new PaSheetTable { Name = "Đối tượng đầu tư", Sheet = s.Name, Range = "A1:C4", HeaderRows = 1 });

        PaNameSync sync = PaSheetEdit.SyncNames(inst, v2);
        Check("Bố cục như mẫu: thêm bảng mới, cập nhật vùng bảng và ô theo mẫu", sync.Added == 1 && sync.Updated == 2 && sync.Kept.Count == 0,
            "thêm " + sync.Added + ", cập nhật " + sync.Updated + ", giữ " + string.Join(",", sync.Kept.ToArray()));
        Check("Bảng DauTu thành A1:C4, ô Tổng vốn thành C6", inst.Tables.First(t => t.Name == "DauTu").Range == "A1:C4" && inst.Names.First(n => n.Name == "Tổng vốn").Cell == "C6", null);
        Check("Ô người dùng tự đặt trên hồ sơ giữ nguyên", inst.Names.Any(n => n.Name == "Riêng hồ sơ" && n.Cell == "C2"), null);
        Check("Đồng bộ lần nữa không đổi gì", PaSheetEdit.SyncNames(inst, v2).Changed == 0, null);

        // Hồ sơ chèn thêm 2 dòng vào bảng: vùng của hồ sơ đã khác bố cục mẫu, giữ của hồ sơ.
        PaWorkbook grown = v1.Clone();
        PaSheetEdit.InsertRows(grown, grown.Sheets[0], 2, 2);
        string grownRange = grown.Tables[0].Range;
        string grownCell = grown.Names[0].Cell;
        PaNameSync kept = PaSheetEdit.SyncNames(grown, v2);
        Check("Hồ sơ chèn thêm dòng vào bảng: giữ vùng bảng của hồ sơ (không cắt dòng), báo lại tên", grown.Tables.First(t => t.Name == "DauTu").Range == grownRange && grown.Names[0].Cell == grownCell
            && kept.Kept.Contains("DauTu"), grownRange + " " + grownCell + " | giữ " + string.Join(",", kept.Kept.ToArray()));

        // Hồ sơ chèn một dòng trên cùng: cả bảng và ô đều lệch so với mẫu, giữ của hồ sơ.
        PaWorkbook shifted = v1.Clone();
        PaSheetEdit.InsertRows(shifted, shifted.Sheets[0], 0, 1);
        PaNameSync both = PaSheetEdit.SyncNames(shifted, v2);
        Check("Hồ sơ chèn dòng phía trên: giữ cả vùng bảng (A2:C4) và ô (C5) của hồ sơ", both.Updated == 0 && both.Kept.Count == 2
            && shifted.Tables.First(t => t.Name == "DauTu").Range == "A2:C4" && shifted.Names[0].Cell == "C5",
            shifted.Tables[0].Range + " " + shifted.Names[0].Cell + " | giữ " + string.Join(",", both.Kept.ToArray()));
    }
}
