using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Models.Helpers;
using Models.Models.Core;

namespace Models.PhuongAn;

// Dữ liệu một bảng đặt tên sau khi lọc: dòng tiêu đề, dòng dữ liệu được giữ (bỏ dòng ẩn, dòng trống, dòng 0 theo cột lọc), cột không ẩn.
public sealed class PaSheetTableData
{
    public PaSheetTable Table { get; set; }

    public PaWorksheet Sheet { get; set; }

    public PaRange Range { get; set; }

    public List<int> Columns { get; } = new List<int>();

    public List<int> HeaderRows { get; } = new List<int>();

    public List<int> DataRows { get; } = new List<int>();

    // Tên cột dùng cho khoá dòng mẫu [Tên.<tiêu đề cột>] (lấy chữ ở dòng tiêu đề cuối).
    public List<string> ColumnNames { get; } = new List<string>();

    // Vị trí (trong Columns) của cột có tiêu đề "STT": [Tên.STT] lấy đúng chữ của cột đó (giữ I, II, 1, 2...);
    // -1 nếu bảng không có cột STT, khi đó [Tên.STT] tự đánh 1, 2, 3...
    public int SttColumn { get; set; } = -1;

    // Lỗi (sheet/vùng không còn) — null nếu dùng được.
    public string Error { get; set; }
}

// Chuyển sổ tính đã tính thành khoá điền Word:
//   ô đặt tên       -> [Tên], [Tên bằng chữ] (ô số): điền vào dòng hồ sơ cùng Tên dữ liệu, Word lấy từ dòng hồ sơ
//   bảng đặt tên    -> [Bảng.Tên] (chèn nguyên bảng), hoặc dòng mẫu [Tên.STT] + [Tên.<tiêu đề cột>] / [Tên.1], [Tên.2]...
// Chữ đưa vào Word đúng như hiển thị trên bảng tính (theo định dạng ô).
public static class PaSheetDocx
{
    // Ô số đặt tên "X" có thêm khoá "[X bằng chữ]".
    public const string WordsSuffix = " bằng chữ";

    public static string Display(PaWorkbook book, PaWorksheet sheet, int row, int col)
    {
        PaCell cell = sheet.Get(row, col);
        if (cell == null)
        {
            return string.Empty;
        }
        return XlFormat.Format(cell.Current, book.Style(cell.Style).NumberFormat);
    }

    // Ô đặt tên -> (sheet, dòng, cột); false nếu tên trỏ tới sheet/ô không còn.
    public static bool Locate(PaWorkbook book, PaSheetName name, out PaWorksheet sheet, out int row, out int col)
    {
        sheet = book.Sheet(name.Sheet);
        row = col = -1;
        return sheet != null && PaAddress.TryParseCell(name.Cell, out row, out col);
    }

    public static string Words(PaWorkbook book, PaWorksheet sheet, int row, int col, string shown)
    {
        PaCell cell = sheet.Get(row, col);
        string code = cell == null ? null : book.Style(cell.Style).NumberFormat;
        if (!(cell?.Current is double d) || XlFormat.IsPercent(code) || XlFormat.IsDate(code))
        {
            return null;
        }
        int decimals = XlFormat.Decimals(code);
        decimal value = Math.Round(XlFormat.ToDecimal(d), decimals < 0 ? 2 : Math.Min(decimals, 10), MidpointRounding.AwayFromZero);
        return NumberHelper.ReadNumber(value);
    }

    // Khoá lẻ (không kèm ngoặc) -> chữ; gồm cả "… bằng chữ" cho ô số.
    public static Dictionary<string, string> Outputs(PaWorkbook book)
    {
        Dictionary<string, string> outputs = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        foreach (PaSheetName name in book.Names)
        {
            if (string.IsNullOrWhiteSpace(name.Name) || !Locate(book, name, out PaWorksheet sheet, out int row, out int col))
            {
                continue;
            }
            string shown = Display(book, sheet, row, col);
            outputs[name.Name] = shown;
            string words = Words(book, sheet, row, col, shown);
            if (words != null)
            {
                outputs[name.Name + PaSheetDocx.WordsSuffix] = words;
            }
        }
        return outputs;
    }

    public static PaSheetTableData TableData(PaWorkbook book, PaSheetTable table)
    {
        PaSheetTableData data = new PaSheetTableData { Table = table, Sheet = book.Sheet(table.Sheet) };
        if (data.Sheet == null)
        {
            data.Error = "Bảng \"" + table.Name + "\": không còn sheet " + table.Sheet + ".";
            return data;
        }
        if (!PaRange.TryParse(table.Range, out PaRange range))
        {
            data.Error = "Bảng \"" + table.Name + "\": vùng " + table.Range + " không hợp lệ.";
            return data;
        }
        data.Range = range;
        PaWorksheet sheet = data.Sheet;
        HashSet<int> hiddenCols = new HashSet<int>(sheet.HiddenCols);
        HashSet<int> hiddenRows = new HashSet<int>(sheet.HiddenRows);
        for (int c = range.Col1; c <= range.Col2; c++)
        {
            if (!hiddenCols.Contains(c))
            {
                data.Columns.Add(c);
            }
        }
        int headerEnd = range.Row1 + Math.Max(0, Math.Min(table.HeaderRows, range.Rows)) - 1;
        for (int r = range.Row1; r <= range.Row2; r++)
        {
            if (r <= headerEnd)
            {
                if (!hiddenRows.Contains(r))
                {
                    data.HeaderRows.Add(r);
                }
                continue;
            }
            if (hiddenRows.Contains(r))
            {
                continue;
            }
            if (data.Columns.All(c => Display(book, sheet, r, c).Trim().Length == 0))
            {
                continue;
            }
            if (table.SkipColumn >= 0 && table.SkipColumn < range.Cols)
            {
                int c = range.Col1 + table.SkipColumn;
                PaCell cell = sheet.Get(r, c);
                object v = cell?.Current;
                if (v == null || v is string s && s.Trim().Length == 0 || v is double d && d == 0)
                {
                    continue;
                }
            }
            data.DataRows.Add(r);
        }
        int nameRow = data.HeaderRows.Count > 0 ? data.HeaderRows[data.HeaderRows.Count - 1] : -1;
        HashSet<string> used = new HashSet<string>(StringComparer.OrdinalIgnoreCase) { "STT" };
        for (int k = 0; k < data.Columns.Count; k++)
        {
            int offset = data.Columns[k] - range.Col1;
            string name = nameRow >= 0 ? PaSheet.CleanName(HeaderText(book, sheet, nameRow, data.Columns[k]))
                : table.ColumnNames != null && offset < table.ColumnNames.Count ? PaSheet.CleanName(table.ColumnNames[offset] ?? string.Empty) : string.Empty;
            if (data.SttColumn < 0 && string.Equals(name, "STT", StringComparison.OrdinalIgnoreCase))
            {
                data.SttColumn = k;
                data.ColumnNames.Add("STT");
                continue;
            }
            if (name.Length == 0 || !used.Add(name))
            {
                name = (k + 1).ToString(CultureInfo.InvariantCulture);
            }
            data.ColumnNames.Add(name);
        }
        return data;
    }

    // Chữ tiêu đề cột; ô nằm trong vùng gộp thì lấy chữ ô đầu vùng gộp.
    private static string HeaderText(PaWorkbook book, PaWorksheet sheet, int row, int col)
    {
        string text = Display(book, sheet, row, col);
        if (text.Trim().Length > 0)
        {
            return text;
        }
        foreach (PaRange merge in sheet.MergeRanges())
        {
            if (merge.Contains(row, col))
            {
                return Display(book, sheet, merge.Row1, merge.Col1);
            }
        }
        return text;
    }

    public static DocxBlockTable Block(PaWorkbook book, PaSheetTableData data)
    {
        DocxBlockTable block = new DocxBlockTable { Key = "[" + PaSheet.TablePrefix + data.Table.Name + "]", HeaderRows = data.HeaderRows.Count };
        if (data.Error != null)
        {
            return block;
        }
        PaWorksheet sheet = data.Sheet;
        List<int> rows = data.HeaderRows.Concat(data.DataRows).ToList();
        HashSet<int> headers = new HashSet<int>(data.HeaderRows);
        foreach (int c in data.Columns)
        {
            block.Widths.Add(sheet.ColWidth(c));
        }
        foreach (int r in rows)
        {
            List<DocxBlockCell> cells = new List<DocxBlockCell>();
            foreach (int c in data.Columns)
            {
                PaCell cell = sheet.Get(r, c);
                PaCellStyle style = book.Style(cell?.Style ?? 0);
                object value = cell?.Current;
                int align = style.HAlign == "center" ? 1 : style.HAlign == "right" ? 2 : style.HAlign == "left" ? 0 : value is double ? 2 : value is bool ? 1 : 0;
                // Ô căn giữa / phải: khoảng trắng đầu không có nghĩa thụt dòng, cắt luôn.
                cells.Add(new DocxBlockCell { Text = CellText(book, sheet, r, c, headers.Contains(r) || align != 0), Bold = style.Bold, Italic = style.Italic, Align = align });
            }
            block.Rows.Add(cells);
        }
        // Ô gộp nằm trọn trong bảng và không dính dòng bị bỏ.
        Dictionary<int, int> rowIndex = rows.Select((r, i) => new { r, i }).ToDictionary(q => q.r, q => q.i);
        Dictionary<int, int> colIndex = data.Columns.Select((c, i) => new { c, i }).ToDictionary(q => q.c, q => q.i);
        foreach (PaRange merge in sheet.MergeRanges())
        {
            if (!data.Range.Contains(merge.Row1, merge.Col1) || !data.Range.Contains(merge.Row2, merge.Col2))
            {
                continue;
            }
            bool allRows = Enumerable.Range(merge.Row1, merge.Rows).All(rowIndex.ContainsKey) && rowIndex[merge.Row2] - rowIndex[merge.Row1] == merge.Rows - 1;
            bool allCols = Enumerable.Range(merge.Col1, merge.Cols).All(colIndex.ContainsKey);
            if (!allRows || !allCols)
            {
                continue;
            }
            block.Merges.Add(new DocxBlockMerge { Row1 = rowIndex[merge.Row1], Col1 = colIndex[merge.Col1], Row2 = rowIndex[merge.Row2], Col2 = colIndex[merge.Col2] });
        }
        return block;
    }

    // Chữ ô đưa vào Word: luôn bỏ khoảng trắng cuối; bỏ cả khoảng trắng đầu khi không cần giữ thụt dòng
    // (dòng tiêu đề, ô căn giữa / phải, cột STT).
    private static string CellText(PaWorkbook book, PaWorksheet sheet, int row, int col, bool trimStart)
    {
        string text = Display(book, sheet, row, col);
        return trimStart ? text.Trim() : text.TrimEnd();
    }

    // Bảng theo kiểu dòng mẫu trong Word: dòng có [Tên.STT] ở ô đầu được nhân lên theo số dòng dữ liệu.
    public static FileTableInfo<DocxKeyValue> RowTemplate(PaWorkbook book, PaSheetTableData data)
    {
        string prefix = "[" + data.Table.Name + ".";
        FileTableInfo<DocxKeyValue> info = new FileTableInfo<DocxKeyValue>
        {
            Names = new List<string> { prefix + "STT]" },
            Rows = new List<FileTableRowInfo<DocxKeyValue>>()
        };
        int stt = 0;
        foreach (int r in data.DataRows)
        {
            FileTableRowInfo<DocxKeyValue> row = new FileTableRowInfo<DocxKeyValue> { Properties = new List<DocxKeyValue>() };
            string sttText = data.SttColumn >= 0 ? CellText(book, data.Sheet, r, data.Columns[data.SttColumn], trimStart: true) : (++stt).ToString(CultureInfo.InvariantCulture);
            row.Properties.Add(new DocxKeyValue(prefix + "STT]", sttText));
            for (int k = 0; k < data.Columns.Count; k++)
            {
                string text = CellText(book, data.Sheet, r, data.Columns[k], trimStart: false);
                if (k != data.SttColumn)
                {
                    row.Properties.Add(new DocxKeyValue(prefix + data.ColumnNames[k] + "]", text));
                }
                string index = (k + 1).ToString(CultureInfo.InvariantCulture);
                if (data.ColumnNames[k] != index)
                {
                    row.Properties.Add(new DocxKeyValue(prefix + index + "]", text));
                }
            }
            info.Rows.Add(row);
        }
        info.NeedToKeep = info.Rows.Count > 0;
        return info;
    }

    // Sổ tính phải được tính (XlCalc.Calculate) trước khi gọi.
    public static PaDocxData Build(PaWorkbook book, string title)
    {
        PaDocxData data = new PaDocxData();
        Dictionary<string, string> outputs = Outputs(book);
        if (!outputs.ContainsKey("PA.TenPhuongAn"))
        {
            data.Properties.Add(new DocxKeyValue("[PA.TenPhuongAn]", title ?? string.Empty));
        }
        foreach (KeyValuePair<string, string> item in outputs)
        {
            data.Properties.Add(new DocxKeyValue("[" + item.Key + "]", item.Value));
        }
        foreach (PaSheetTable table in book.Tables)
        {
            if (string.IsNullOrWhiteSpace(table.Name))
            {
                continue;
            }
            PaSheetTableData tableData = TableData(book, table);
            if (tableData.Error != null)
            {
                continue;
            }
            data.Blocks.Add(Block(book, tableData));
            data.Tables.Add(RowTemplate(book, tableData));
        }
        return data;
    }

    // Mọi khoá có thể viết trong file Word mẫu. Khoá ô chỉ vào Word khi hồ sơ có dòng cùng Tên dữ liệu
    // (không có khoá nào phương án tự điền thẳng ngoài khoá bảng, nên không liệt kê [PA.TenPhuongAn]).
    public static List<string> ListKeys(PaWorkbook book)
    {
        List<string> keys = new List<string>();
        foreach (PaSheetName name in book.Names)
        {
            if (string.IsNullOrWhiteSpace(name.Name))
            {
                continue;
            }
            keys.Add("[" + name.Name + "]");
            if (Locate(book, name, out PaWorksheet sheet, out int row, out int col) && Words(book, sheet, row, col, null) != null)
            {
                keys.Add("[" + name.Name + PaSheetDocx.WordsSuffix + "]");
            }
        }
        keys.AddRange(ListTableKeys(book));
        return keys.Distinct(StringComparer.OrdinalIgnoreCase).ToList();
    }

    // Khoá bảng: phương án tự chèn vào Word khi in, không cần dòng hồ sơ cùng tên.
    public static List<string> ListTableKeys(PaWorkbook book)
    {
        List<string> keys = new List<string>();
        foreach (PaSheetTable table in book.Tables)
        {
            if (string.IsNullOrWhiteSpace(table.Name))
            {
                continue;
            }
            keys.Add("[" + PaSheet.TablePrefix + table.Name + "]");
            PaSheetTableData data = TableData(book, table);
            keys.Add("[" + table.Name + ".STT]");
            for (int k = 0; k < data.ColumnNames.Count; k++)
            {
                keys.Add("[" + table.Name + "." + data.ColumnNames[k] + "]");
                keys.Add("[" + table.Name + "." + (k + 1).ToString(CultureInfo.InvariantCulture) + "]");
            }
        }
        return keys.Distinct(StringComparer.OrdinalIgnoreCase).ToList();
    }

    // Đọc định nghĩa JSON, tính, trả sổ tính (dùng cho lưu/in).
    public static PaWorkbook Load(string definition)
    {
        PaWorkbook book = PaSheet.Deserialize(definition);
        try
        {
            XlCalc.Calculate(book);
        }
        catch (InvalidOperationException ex)
        {
            throw new PaFormulaException(ex.Message);
        }
        return book;
    }

    // Kiểm tra trước khi lưu mẫu: tên trùng, tên trỏ tới sheet/ô không còn. Trả danh sách vấn đề (trống = ổn).
    public static List<string> Validate(PaWorkbook book)
    {
        List<string> problems = new List<string>();
        HashSet<string> names = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        foreach (PaSheetName name in book.Names)
        {
            if (string.IsNullOrWhiteSpace(name.Name))
            {
                problems.Add("Có ô đặt tên nhưng tên trống.");
            }
            else if (!names.Add(name.Name))
            {
                problems.Add("Tên ô \"" + name.Name + "\" bị trùng.");
            }
            if (!Locate(book, name, out _, out _, out _))
            {
                problems.Add("Tên ô \"" + name.Name + "\" trỏ tới " + name.Sheet + "!" + name.Cell + " không còn.");
            }
        }
        HashSet<string> tables = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        foreach (PaSheetTable table in book.Tables)
        {
            if (string.IsNullOrWhiteSpace(table.Name))
            {
                problems.Add("Có bảng đặt tên nhưng tên trống.");
            }
            else if (!tables.Add(table.Name))
            {
                problems.Add("Tên bảng \"" + table.Name + "\" bị trùng.");
            }
            string error = TableData(book, table).Error;
            if (error != null)
            {
                problems.Add(error);
            }
        }
        return problems;
    }
}
