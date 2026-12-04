using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using DocxLibrary;
using DocxLibrary.Documents;
using Models.Helpers;
using Models.Models.Core;
using Models.PhuongAn;

namespace PhuongAn.Poc;

// Bảng tính trong phần mềm: đọc file Excel mẫu, bộ tính công thức kiểu Excel, định dạng hiển thị kiểu Việt.
internal static partial class Program
{
    private static void TestSheet()
    {
        Section("30. Bảng tính: đọc file Excel mẫu CNBoSS.xlsx và tính lại toàn bộ");
        byte[] bytes = File.ReadAllBytes(Path.Combine(DataDir, "CNBoSS.xlsx"));
        Stopwatch sw = Stopwatch.StartNew();
        PaXlsxImport import = PaXlsxReader.Read(bytes, "CNBoSS.xlsx");
        long readMs = sw.ElapsedMilliseconds;
        PaWorkbook book = import.Workbook;
        Check("Đọc 12 sheet, mọi công thức đều tính được trong phần mềm", book.Sheets.Count == 12 && import.Frozen == 0,
            book.Sheets.Count + " sheet, " + import.Frozen + " ô phải giữ số Excel | " + string.Join(" | ", import.Warnings.ToArray()));
        Check("Tự đặt tên 45 ô (KhoaWord) và 10 bảng (Bang_)", book.Names.Count == 45 && book.Tables.Count == 10, book.Names.Count + " ô, " + book.Tables.Count + " bảng");
        sw.Restart();
        XlCalc calc = XlCalc.Calculate(book);
        long calcMs = sw.ElapsedMilliseconds;
        sw.Restart();
        XlCalc.Calculate(book);
        long calcMs2 = sw.ElapsedMilliseconds;
        Line("   Đọc file " + readMs + " ms, tính lần đầu " + calcMs + " ms (gồm phân tích công thức), tính lại " + calcMs2 + " ms");
        Check("Không có vòng lặp công thức", calc.Cycles.Count == 0, string.Join(", ", calc.Cycles.ToArray()));
        int same = 0;
        List<string> diffs = new List<string>();
        foreach (KeyValuePair<string, object> item in import.Cached)
        {
            string[] parts = item.Key.Split('!');
            PaWorksheet sheet = book.Sheet(parts[0]);
            PaAddress.TryParseCell(parts[1], out int r, out int c);
            PaCell cell = sheet.Get(r, c);
            object actual = cell.Current;
            object expected = item.Value;
            bool ok;
            if (expected is double d)
            {
                ok = actual is double a && Math.Abs(a - d) <= Math.Max(1e-7, Math.Abs(d) * 1e-12);
            }
            else if (expected == null || expected is string s && s.Length == 0)
            {
                ok = actual == null || actual is string t && t.Length == 0;
            }
            else
            {
                ok = Equals(actual, expected) || actual is XlError e && e.Text == expected as string;
            }
            if (ok)
            {
                same++;
            }
            else
            {
                diffs.Add(item.Key + " =" + cell.Formula + " Excel=" + Show(expected) + " PM=" + Show(actual) + (cell.FormulaError != null ? " (" + cell.FormulaError + ")" : string.Empty));
            }
        }
        Check("Khớp giá trị Excel đã tính ở " + import.Cached.Count + " ô công thức", diffs.Count == 0, same + "/" + import.Cached.Count + " khớp; " + string.Join(" | ", diffs.Take(12).ToArray()));

        Section("31. Hiển thị theo định dạng ô (dấu kiểu Việt) — giống Excel máy tiếng Việt");
        PaWorksheet main = book.Sheet("CNBoSS");
        Dictionary<string, string> shown = new Dictionary<string, string>();
        foreach (string a in new[] { "F37", "I5", "E179", "H28", "C10" })
        {
            PaAddress.TryParseCell(a, out int r, out int c);
            PaCell cell = main.Get(r, c);
            shown[a] = XlFormat.Format(cell?.Current, book.Style(cell?.Style ?? 0).NumberFormat);
        }
        Line("   " + string.Join(" ; ", shown.Select(p => p.Key + " = \"" + p.Value + "\"").ToArray()));
        CheckText("Tổng vốn F37", shown["F37"], "1.505.000.000");
        CheckText("Chuỗi ghép có TEXT(…;\"0,0%\") E179", shown["E179"], "90,0% (1 con/ lứa, 1 lứa/năm)");
        CheckText("#,##0", XlFormat.Format(1234567.5, "#,##0"), "1.234.568");
        CheckText("#,##0.00 số âm", XlFormat.Format(-1234.5, "#,##0.00"), "-1.234,50");
        CheckText("0.0%", XlFormat.Format(0.33554817, "0.0%"), "33,6%");
        CheckText("Kế toán: số 0 hiện \"-\"", XlFormat.Format(0d, "_(* #,##0_);_(* \\(#,##0\\);_(* \"-\"??_);_(@_)"), "-");
        CheckText("Kế toán: số âm trong ngoặc", XlFormat.Format(-1500d, "_(* #,##0_);_(* \\(#,##0\\);_(* \"-\"??_);_(@_)"), "(1.500)");
        CheckText("Chữ đơn vị \"đ\"", XlFormat.Format(2500000d, "#,##0 \"đ\""), "2.500.000 đ");
        CheckText("Ngày dd/mm/yyyy", XlFormat.Format(new DateTime(2027, 7, 25).ToOADate(), "dd/mm/yyyy"), "25/07/2027");
        CheckText("General 1/3 (như ô Excel độ rộng chuẩn)", XlFormat.Format(1d / 3, null), "0,333333333");
        CheckText("General số lớn", XlFormat.Format(1505000000d, null), "1505000000");
        CheckText("Chia nghìn #,##0,", XlFormat.Format(1505000000d, "#,##0,"), "1.505.000");

        Section("32. Công thức: hàm, ép kiểu, lỗi, vòng lặp");
        CheckCalc("ROUND nửa xa số 0", "=ROUND(2.5,0)+ROUND(-2.5,0)*10", -27d);
        CheckCalc("ROUND số thực 1.005", "=ROUND(1.005,2)", 1.01d);
        CheckCalc("ROUNDUP/ROUNDDOWN", "=ROUNDUP(1.231,2)*1000+ROUNDDOWN(-1.239,2)", 1240 - 1.23);
        CheckCalc("Dấu âm ưu tiên hơn luỹ thừa", "=-2^2", 4d);
        CheckCalc("Phần trăm", "=50%*200", 100d);
        CheckCalc("Chữ số ép thành số", "=RIGHT(\"Năm 2\",1)-1", 1d);
        CheckCalc("Nối chuỗi số thập phân kiểu Việt", "=\"x\"&0.5", "x0,5");
        CheckCalc("So sánh chữ không phân biệt hoa thường", "=IF(\"a\"=\"A\",1,0)", 1d);
        CheckCalc("0.1+0.2=0.3 như Excel", "=IF(0.1+0.2=0.3,1,0)", 1d);
        CheckCalc("Chia 0", "=1/0", XlError.Div0);
        CheckCalc("IFERROR", "=IFERROR(1/0,7)", 7d);
        CheckCalc("Hàm không có", "=KHONGCO(1)", XlError.Name);
        CheckCalc("Dấu ; ngăn đối số", "=SUM(1;2;3)", 6d);
        CheckCalc("PMT vay 100 triệu 60 tháng 10%/năm", "=ROUND(PMT(10%/12,60,-100000000),0)", 2124704d);
        CheckCalc("IPMT kỳ 1", "=ROUND(IPMT(1%,1,12,1000),6)", -10d);
        CheckCalc("NPV", "=ROUND(NPV(10%,100,100,100),4)", 248.6852d);
        CheckCalc("IRR", "=ROUND(IRR(B1:B4),6)", 0.088963d, "B1", -1000d, "B2", 300d, "B3", 400d, "B4", 500d);
        CheckCalc("SUMIF / COUNTIF", "=SUMIF(B1:B4,\">300\")+COUNTIF(B1:B4,\"<>400\")", 903d, "B1", -1000d, "B2", 300d, "B3", 400d, "B4", 500d);
        CheckCalc("SUMIFS chữ có *", "=SUMIFS(C1:C3,B1:B3,\"Phân*\")", 30d, "B1", "Phân NPK", "B2", "Vôi", "B3", "Phân kali", "C1", 10d, "C2", 20d, "C3", 20d);
        CheckCalc("VLOOKUP chính xác", "=VLOOKUP(\"vôi\",B1:C3,2,FALSE)", 20d, "B1", "Phân NPK", "B2", "Vôi", "B3", "Phân kali", "C1", 10d, "C2", 20d, "C3", 20d);
        CheckCalc("INDEX/MATCH", "=INDEX(C1:C3,MATCH(\"Phân kali\",B1:B3,0))", 20d, "B1", "Phân NPK", "B2", "Vôi", "B3", "Phân kali", "C1", 10d, "C2", 20d, "C3", 20d);
        CheckCalc("SUMPRODUCT có điều kiện", "=SUMPRODUCT((B1:B3>1)*C1:C3)", 50d, "B1", 1d, "B2", 2d, "B3", 3d, "C1", 10d, "C2", 20d, "C3", 30d);
        CheckCalc("AGGREGATE bỏ dòng ẩn", "=AGGREGATE(9,5,B1:B3)", 4d, "B1", 1d, "B2", 2d, "B3", 3d, "hide", 1);
        CheckCalc("TEXT kiểu Việt và kiểu Anh", "=TEXT(1234.5,\"#.##0,00\")&\"|\"&TEXT(1234.5,\"#,##0.00\")", "1.234,50|1.234,50");
        CheckCalc("DATE/EDATE/YEAR", "=YEAR(EDATE(DATE(2026,12,3),13))", 2028d);
        CheckCalc("Tham chiếu sheet có dấu cách", "='Số liệu'!A1*2", 42d, "'Số liệu'!A1", 21d);
        CheckCalc("Vòng lặp được báo, không treo", "=A2", XlError.Cycle, "A2", "=A1");

        Section("33. Viết lại tham chiếu khi chèn/xoá dòng cột, chép ô, đổi tên sheet");
        CheckText("Chèn 2 dòng tại dòng 5", XlFormula.InsertDelete("SUM(A1:A10)+A3+$B$7+Khac!A7", "S", "S", true, 4, 2), "SUM(A1:A12)+A3+$B$9+Khac!A7");
        CheckText("Xoá dòng 3..4", XlFormula.InsertDelete("SUM(A1:A10)+A3+B7", "S", "S", true, 2, -2), "SUM(A1:A8)+#REF!+B5");
        CheckText("Chèn cột B (sheet khác trỏ tới)", XlFormula.InsertDelete("S!A1+'S'!C2:D3+A1", "T", "S", false, 1, 1), "S!A1+S!D2:E3+A1");
        CheckText("Chép xuống 1 dòng, sang 1 cột", XlFormula.Shift("A$2+$A3+SUM(B1:B3)", 1, 1), "B$2+$A4+SUM(C2:C4)");
        CheckText("Chép lên quá dòng 1", XlFormula.Shift("A1+1", -1, 0), "#REF!+1");
        CheckText("Đổi tên sheet", XlFormula.RenameSheet("Bang!A1+'Bang'!B2+A1", "Bang", "Số liệu"), "'Số liệu'!A1+'Số liệu'!B2+A1");
        CheckText("Hàm có số trong tên không bị coi là ô", string.Join("|", XlFormula.Tokenize("LOG10(A1)").Select(t => t.Type.ToString()).ToArray()), "Func|LParen|Ref|RParen");
        Check("Báo lỗi cú pháp rõ ràng", XlFormula.Validate("SUM(A1") != null && XlFormula.Validate("1+") != null && XlFormula.Validate("SUM(A1,B2)") == null, XlFormula.Validate("SUM(A1"));

        Section("34. Lưu/đọc JSON giữ nguyên công thức, định dạng, tên");
        string json = PaSheet.Serialize(book);
        PaWorkbook back = PaSheet.Deserialize(json);
        XlCalc.Calculate(back);
        PaAddress.TryParseCell("F37", out int fr, out int fc);
        Check("Định nghĩa JSON nhận ra là bảng tính", PaSheet.IsSheet(json), json.Substring(0, 60));
        Check("Đọc lại và tính lại ra cùng tổng vốn", back.Sheet("CNBoSS").Get(fr, fc).Current is double v && Math.Abs(v - 1505000000) < 0.5, Show(back.Sheet("CNBoSS").Get(fr, fc).Current));
        Check("Giữ tên ô, bảng, kiểu, ô gộp", back.Names.Count == 45 && back.Tables.Count == 10 && back.Styles.Count == book.Styles.Count && back.Sheets.Sum(s => s.Merges.Count) == book.Sheets.Sum(s => s.Merges.Count), back.Styles.Count + " kiểu");
        Line("   Kích thước JSON: " + (json.Length / 1024) + " KB");
        TestSheetWord(book);
        TestSheetEdit(book);
    }

    private static void TestSheetWord(PaWorkbook book)
    {
        Section("35. Word từ bảng tính: [Tên ô], [Bảng.Tên] chèn nguyên bảng, dòng mẫu [Tên.STT]");
        PaDocxData data = PaSheetDocx.Build(book, "Bò sinh sản - cà phê");
        Dictionary<string, string> outputs = PaSheetDocx.Outputs(book);
        string capital = outputs.FirstOrDefault(p => p.Value == "1.505.000.000").Key;
        Check("Có ô đặt tên mang tổng vốn 1.505.000.000", capital != null, string.Join(" | ", outputs.Take(6).Select(p => p.Key + "=" + p.Value).ToArray()));
        Check("Ô số có thêm khoá bằng chữ", capital != null && outputs.ContainsKey(capital + PaSheetDocx.WordsSuffix) && outputs[capital + PaSheetDocx.WordsSuffix].Length > 10, capital == null ? null : outputs[capital + PaSheetDocx.WordsSuffix]);
        PaSheetTableData dauTu = PaSheetDocx.TableData(book, book.Tables.First(t => t.Name == "DauTu"));
        Line("   Bảng DauTu: " + dauTu.Range + ", tiêu đề " + dauTu.HeaderRows.Count + " dòng, giữ " + dauTu.DataRows.Count + " dòng; cột: " + string.Join(", ", dauTu.ColumnNames.ToArray()));
        List<string> keys = PaSheetDocx.ListKeys(book);
        Check("Danh sách khoá có [Bảng.DauTu], [DauTu.STT], khoá ô", keys.Contains("[Bảng.DauTu]") && keys.Contains("[DauTu.STT]") && keys.Contains("[" + capital + "]"), keys.Count + " khoá");
        // Bảng có cột tiêu đề "STT": [Tên.STT] lấy đúng chữ cột đó (I, 1, 2..., II), không tự đánh lại.
        PaSheetTable sttTable = new PaSheetTable { Name = "DauTuSTT", Sheet = "CNBoSS", Range = "A27:F37", HeaderRows = 1, SkipColumn = -1 };
        PaSheetTableData sttData = PaSheetDocx.TableData(book, sttTable);
        List<string> sttValues = sttData.Error != null ? new List<string>() : PaSheetDocx.RowTemplate(book, sttData).Rows.Select(row => row.Properties.First(p => p.Key == "[DauTuSTT.STT]").Value).ToList();
        Check("Cột STT của bảng được giữ nguyên trong dòng mẫu", sttData.SttColumn == 0 && sttValues.FirstOrDefault() == "I" && sttValues.Contains("1") && sttValues.Contains("II"), sttData.Error ?? string.Join(",", sttValues.ToArray()) + " | cột: " + string.Join(", ", sttData.ColumnNames.ToArray()));
        Check("Tiêu đề bảng chèn Word không dính khoảng trắng hai đầu", sttData.Error == null && PaSheetDocx.Block(book, sttData).Rows[0].All(c => c.Text == c.Text.Trim()), null);
        // Lấy số từ file Excel: giữ tên / bảng đặt thêm trên phần mềm mà file không có; tên có trong file thì theo file.
        PaWorkbook edited = PaSheet.Deserialize(PaSheet.Serialize(book));
        edited.Tables.Add(sttTable.Clone());
        edited.Names.Add(new PaSheetName { Name = "Số tiền vay", Sheet = "cnboss", Cell = "H5" });
        edited.Names.Add(new PaSheetName { Name = "Ô sheet đã xoá", Sheet = "KhongCo", Cell = "A1" });
        PaWorkbook fromFile = PaSheet.Deserialize(PaSheet.Serialize(book));
        int before = fromFile.Names.Count + fromFile.Tables.Count;
        int kept = PaSheetEdit.KeepNames(fromFile, edited);
        // File .xls đời cũ (OLE, bắt đầu D0 CF 11 E0): báo cách lưu lại thành .xlsx, không văng lỗi lạ.
        string xlsMessage = null;
        try
        {
            PaXlsxReader.Read(new byte[] { 0xD0, 0xCF, 0x11, 0xE0, 0xA1, 0xB1, 0x1A, 0xE1, 0, 0 }, "cu.xls");
        }
        catch (FormatException ex)
        {
            xlsMessage = ex.Message;
        }
        Check("File .xls cũ: báo lưu lại thành .xlsx", xlsMessage != null && xlsMessage.Contains(".xlsx"), xlsMessage);
        string plain = PaSheet.Serialize(book);
        Check("JSON bảng tính không kèm LastRow / LastCol", !plain.Contains("LastRow") && !plain.Contains("LastCol"), plain.Length / 1024 + " KB");
        Check("Lấy số từ Excel giữ tên/bảng tự thêm, bỏ tên trỏ sheet không còn", kept == 2 && fromFile.Names.Count + fromFile.Tables.Count == before + 2 && fromFile.Tables.Any(t => t.Name == "DauTuSTT") && fromFile.Names.Any(n => n.Name == "Số tiền vay" && n.Sheet == "CNBoSS") && !fromFile.Names.Any(n => n.Name == "Ô sheet đã xoá"), "giữ " + kept);

        string template = Path.Combine(BaseDir, "Mau_BangTinh_POC.docx");
        string output = Path.Combine(BaseDir, "KetQua_BangTinh_POC.docx");
        string col2 = "[DauTu." + dauTu.ColumnNames[1] + "]";
        using (Docx doc = Docx.Create(template, DocumentTypes.Document))
        {
            doc.InsertParagraph("PHƯƠNG ÁN: [PA.TenPhuongAn]");
            doc.InsertParagraph("Tổng nhu cầu vốn: [" + capital + "] đồng (bằng chữ: [" + capital + " bằng chữ]).");
            doc.InsertParagraph("1. Bảng đầu tư (chèn nguyên bảng):");
            doc.InsertParagraph("[Bảng.DauTu]").FontSize(12).Font("Times New Roman");
            doc.InsertParagraph("2. Doanh thu: [Bảng.DoanhThu]");
            doc.InsertParagraph("3. Bảng đầu tư theo dòng mẫu tự kẻ:");
            Table t = doc.AddTable(2, 2);
            t.Rows[0].Cells[0].Paragraphs[0].Append("STT");
            t.Rows[0].Cells[1].Paragraphs[0].Append(dauTu.ColumnNames[1]);
            t.Rows[1].Cells[0].Paragraphs[0].Append("[DauTu.STT]");
            t.Rows[1].Cells[1].Paragraphs[0].Append(col2);
            doc.InsertTable(t);
            doc.InsertParagraph("4. Bảng lồng trong ô:");
            Table outer = doc.AddTable(1, 1);
            outer.Rows[0].Cells[0].Paragraphs[0].Append("[Bảng.TraNo]");
            doc.InsertTable(outer);
            doc.Save();
        }
        File.Copy(template, output, true);
        ResponseModel response = DocxHelper.Generate(new FileGenerateInfo<DocxKeyValue>
        {
            FilePath = output,
            Properties = data.Properties,
            Tables = data.Tables,
            Blocks = data.Blocks
        });
        Check("DocxHelper.Generate chạy thành công", response.IsSuccess, response.Message);
        using (Docx doc = Docx.Load(output))
        {
            string text = string.Join(Environment.NewLine, doc.Paragraphs.Select(p => p.Text).ToArray());
            List<string> left = Regex.Matches(text, "\\[[^\\]]+\\]").Cast<Match>().Select(m => m.Value).Distinct().ToList();
            Check("Không còn khoá [..] chưa điền", left.Count == 0, string.Join(", ", left.ToArray()));
            Check("Có tổng vốn và tên phương án", text.Contains("1.505.000.000") && text.Contains("Bò sinh sản - cà phê"), null);
            Check("Đoạn chỉ có khoá [Bảng.DauTu] được thay bằng bảng (không để lại dòng trống)", !doc.Paragraphs.Any(p => p.Text == "[Bảng.DauTu]") && doc.Paragraphs.Any(p => p.Text.StartsWith("2. Doanh thu:", StringComparison.Ordinal)), null);
            int expectedRows = dauTu.HeaderRows.Count + dauTu.DataRows.Count;
            List<Table> tables = doc.Tables;
            Table block = tables.FirstOrDefault(q => q.RowCount == expectedRows && q.ColumnCount == dauTu.Columns.Count);
            Check("Bảng DauTu chèn đủ " + expectedRows + " dòng x " + dauTu.Columns.Count + " cột", block != null, string.Join(", ", tables.Select(q => q.RowCount + "x" + q.ColumnCount).ToArray()));
            Check("Dòng tiêu đề lặp lại khi sang trang, chữ đậm", block != null && block.Rows[0].TableHeader, null);
            Table rowTemplate = tables.FirstOrDefault(q => q.Rows[0].Cells[0].Paragraphs[0].Text == "STT");
            Check("Dòng mẫu [DauTu.STT] nhân đủ " + dauTu.DataRows.Count + " dòng", rowTemplate != null && rowTemplate.RowCount == dauTu.DataRows.Count + 1, rowTemplate?.RowCount.ToString());
            Check("Bảng lồng trong ô được chèn", doc.Paragraphs.Count(p => p.ParentContainer == ContainerType.Cell) > 10, null);
        }
        Line("   File mẫu: " + template);
        Line("   File kết quả: " + output);
    }

    private static string Cur(PaWorkbook book, string sheet, string address)
    {
        PaAddress.TryParseCell(address, out int r, out int c);
        return PaSheetDocx.Display(book, book.Sheet(sheet), r, c);
    }

    private static void TestSheetEdit(PaWorkbook original)
    {
        Section("36. Sửa bảng tính: nhập ô, chèn/xoá dòng cột, dán từ Excel, đổi tên sheet");
        PaWorkbook b = PaSheet.NewBook();
        PaWorksheet s = b.Sheets[0];
        Check("Nhập \"1.500.000\" -> số, tự định dạng #,##0", PaSheetEdit.SetInput(b, s, 0, 0, "1.500.000") == null && s.Get(0, 0).Value is double v1 && v1 == 1500000 && b.Style(s.Get(0, 0).Style).NumberFormat == "#,##0", Show(s.Get(0, 0).Value));
        PaSheetEdit.SetInput(b, s, 1, 0, "12,5%");
        Check("Nhập \"12,5%\" -> 0,125 định dạng 0.0%", s.Get(1, 0).Value is double v2 && Math.Abs(v2 - 0.125) < 1e-12 && b.Style(s.Get(1, 0).Style).NumberFormat == "0.0%", Show(s.Get(1, 0).Value));
        CheckText("Sửa lại ô % hiện đúng chữ nhập", PaSheetEdit.InputText(b, s, 1, 0), "12,5%");
        Check("Công thức gõ dấu ; được chuẩn hoá", PaSheetEdit.SetInput(b, s, 2, 0, "=sum(A1;A2)") == null && s.Get(2, 0).Formula == "SUM(A1,A2)", s.Get(2, 0).Formula);
        Check("Công thức sai bị từ chối, ô giữ nguyên", PaSheetEdit.SetInput(b, s, 2, 0, "=SUM(A1") != null && s.Get(2, 0).Formula == "SUM(A1,A2)", null);
        Check("=B3*0,5 (thập phân kiểu Việt) -> B3*0.5", PaSheetEdit.NormalizeFormula("B3*0,5") == "B3*0.5", PaSheetEdit.NormalizeFormula("B3*0,5"));
        Check("=ROUND(A1*1,5;0) -> ROUND(A1*1.5,0)", PaSheetEdit.NormalizeFormula("round(A1*1,5;0)") == "ROUND(A1*1.5,0)", PaSheetEdit.NormalizeFormula("round(A1*1,5;0)"));
        Check("=MAX(1,2) giữ là hai đối số", PaSheetEdit.NormalizeFormula("MAX(1,2)") == "MAX(1,2)", PaSheetEdit.NormalizeFormula("MAX(1,2)"));
        Check("=ROUND(A1,2) giữ nguyên", PaSheetEdit.NormalizeFormula("ROUND(A1,2)") == "ROUND(A1,2)", PaSheetEdit.NormalizeFormula("ROUND(A1,2)"));
        PaSheetEdit.SetInput(b, s, 3, 0, "'0123");
        Check("Dấu ' giữ số dạng chữ", s.Get(3, 0).Value as string == "0123", Show(s.Get(3, 0).Value));
        PaSheetEdit.SetInput(b, s, 4, 0, "25/07/2027");
        Check("Nhập ngày", b.Style(s.Get(4, 0).Style).NumberFormat == "dd/mm/yyyy" && Cur(b, "Sheet1", "A5") == "25/07/2027", Cur(b, "Sheet1", "A5"));
        XlCalc.Calculate(b);
        CheckText("Tổng sau khi nhập", Cur(b, "Sheet1", "A3"), "1500000,125");

        PaRange pasted = PaSheetEdit.PasteText(b, s, 0, 2, "Khoản mục\tSố tiền\tTỷ lệ\r\nVôi bột\t1,500,000\t2.5%\r\n\"Phân\nNPK\"\t2.000.000 đ\t\r\n", out List<string> errors);
        XlCalc.Calculate(b);
        Check("Dán từ Excel: 3 dòng x 3 cột", pasted.ToString() == "C1:E3" && errors.Count == 0, pasted.ToString());
        Check("Số kiểu Anh 1,500,000 và kiểu Việt 2.000.000 đ đều thành số", s.Get(1, 3).Value is double p1 && p1 == 1500000 && s.Get(2, 3).Value is double p2 && p2 == 2000000, Show(s.Get(1, 3).Value) + " / " + Show(s.Get(2, 3).Value));
        Check("Ô có xuống dòng trong ngoặc kép giữ nguyên", s.Get(2, 2).Value as string == "Phân\nNPK", Show(s.Get(2, 2).Value));
        CheckText("Tỷ lệ 2.5% hiển thị", Cur(b, "Sheet1", "E2"), "2,5%");

        PaSheetEdit.SetInput(b, s, 5, 0, "=A1*2");
        PaClip clip = PaSheetEdit.Copy(b, s, new PaRange(5, 0, 5, 0));
        PaSheetEdit.Paste(b, s, new PaRange(6, 1, 7, 1), clip);
        Check("Chép công thức =A1*2 xuống B7:B8 -> =B2*2, =B3*2", s.Get(6, 1).Formula == "B2*2" && s.Get(7, 1).Formula == "B3*2", s.Get(6, 1).Formula + ", " + s.Get(7, 1)?.Formula);

        PaWorkbook book = original.Clone();
        XlCalc.Calculate(book);
        Dictionary<string, string> before = PaSheetDocx.Outputs(book);
        PaWorksheet main = book.Sheet("CNBoSS");
        PaSheetEdit.InsertRows(book, main, 9, 2);
        XlCalc.Calculate(book);
        Dictionary<string, string> afterInsert = PaSheetDocx.Outputs(book);
        Check("Chèn 2 dòng giữa sheet CNBoSS: mọi khoá Word giữ nguyên giá trị", before.All(p => afterInsert.TryGetValue(p.Key, out string v) && v == p.Value),
            string.Join(" | ", before.Where(p => !afterInsert.ContainsKey(p.Key) || afterInsert[p.Key] != p.Value).Take(3).Select(p => p.Key + ": " + p.Value + " -> " + (afterInsert.ContainsKey(p.Key) ? afterInsert[p.Key] : "?")).ToArray()));
        CheckText("Tổng vốn dời xuống F39", Cur(book, "CNBoSS", "F39"), "1.505.000.000");
        PaSheetEdit.DeleteRows(book, main, 9, 2);
        XlCalc.Calculate(book);
        Check("Xoá lại 2 dòng: trở về như cũ", PaSheetDocx.Outputs(book).All(p => before.TryGetValue(p.Key, out string v) && v == p.Value) && Cur(book, "CNBoSS", "F37") == "1.505.000.000", Cur(book, "CNBoSS", "F37"));
        PaWorksheet dauTu = book.Sheet("Bang_DauTu");
        PaSheetEdit.InsertRows(book, dauTu, 3, 1);
        Check("Chèn dòng giữa bảng DauTu: vùng bảng nở ra A1:E10", book.Tables.First(t => t.Name == "DauTu").Range == "A1:E10", book.Tables.First(t => t.Name == "DauTu").Range);
        Check("Tên sheet hợp lệ / trùng / ký tự cấm", PaSheetEdit.CheckSheetName(book, dauTu, "Đầu tư") == null && PaSheetEdit.CheckSheetName(book, dauTu, "CNBoSS") != null && PaSheetEdit.CheckSheetName(book, dauTu, "a/b") != null, null);
        PaSheetEdit.RenameSheet(book, dauTu, "Đầu tư");
        XlCalc.Calculate(book);
        Check("Đổi tên sheet: bảng đi theo, số không đổi", book.Tables.First(t => t.Name == "DauTu").Sheet == "Đầu tư" && PaSheetDocx.Outputs(book).All(p => before.TryGetValue(p.Key, out string v) && v == p.Value), null);
        Check("Sổ tính sau khi sửa không có lỗi tên/bảng", PaSheetDocx.Validate(book).Count == 0, string.Join(" | ", PaSheetDocx.Validate(book).ToArray()));
    }

    private static string Show(object v)
    {
        return v == null ? "(trống)" : v is double d ? d.ToString("R", CultureInfo.InvariantCulture) : v is XlError e ? e.Text : "\"" + v + "\"";
    }

    // Tính công thức trong ô A1 của một sổ tính nhỏ; extra: cặp địa chỉ/giá trị ("hide", số dòng = ẩn dòng đó).
    private static void CheckCalc(string name, string formula, object expected, params object[] extra)
    {
        PaWorkbook book = PaSheet.NewBook();
        PaWorksheet sheet = book.Sheets[0];
        for (int i = 0; i + 1 < extra.Length; i += 2)
        {
            string address = (string)extra[i];
            if (address == "hide")
            {
                sheet.HiddenRows.Add((int)extra[i + 1]);
                continue;
            }
            PaWorksheet target = sheet;
            if (address.Contains("!"))
            {
                string sheetName = address.Substring(0, address.LastIndexOf('!')).Trim('\'');
                target = book.Sheet(sheetName) ?? book.AddSheet(sheetName);
                address = address.Substring(address.LastIndexOf('!') + 1);
            }
            PaAddress.TryParseCell(address, out int r, out int c);
            PaCell cell = target.GetOrAdd(r, c);
            if (extra[i + 1] is string s && s.StartsWith("=", StringComparison.Ordinal))
            {
                cell.Formula = s.Substring(1);
            }
            else
            {
                cell.Value = extra[i + 1];
            }
        }
        PaCell a1 = sheet.GetOrAdd(0, 0);
        a1.Formula = formula.Substring(1);
        XlCalc.Calculate(book);
        object actual = a1.Current;
        bool ok = expected is double d ? actual is double a && Math.Abs(a - d) < 1e-9 : Equals(actual, expected);
        Check(name, ok, "kỳ vọng " + Show(expected) + ", nhận " + Show(actual) + (a1.FormulaError != null ? " (" + a1.FormulaError + ")" : string.Empty));
    }
}
