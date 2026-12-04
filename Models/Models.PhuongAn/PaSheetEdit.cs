using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;

namespace Models.PhuongAn;

// Kết quả nhận tên ô / bảng từ bản mới của mẫu (PaSheetEdit.SyncNames).
public sealed class PaNameSync
{
    // Tên mẫu mới đặt, hồ sơ chưa có: đã thêm.
    public int Added { get; set; }

    // Tên hồ sơ đã có, mẫu đổi vùng / tiêu đề / tên cột: đã lấy theo mẫu.
    public int Updated { get; set; }

    // Tên mẫu đổi vùng nhưng bố cục trên hồ sơ đã khác mẫu: giữ của hồ sơ.
    public List<string> Kept { get; } = new List<string>();

    public int Changed => Added + Updated;
}

// Vùng đã chép (Ctrl+C / Ctrl+X) trong bảng tính.
public sealed class PaClip
{
    public string Sheet { get; set; }

    public int Row { get; set; }

    public int Col { get; set; }

    public int Rows { get; set; }

    public int Cols { get; set; }

    // [dòng, cột] tương đối; null = ô trống.
    public PaCell[,] Cells { get; set; }

    public List<PaRange> Merges { get; } = new List<PaRange>();

    public bool Cut { get; set; }

    // Chữ dạng tab (để dán sang Excel / ứng dụng khác).
    public string Text { get; set; }
}

// Các thao tác sửa sổ tính (nhập ô, chèn/xoá dòng cột, chép/dán, định dạng). Giao diện chỉ gọi các hàm này rồi vẽ lại.
public static class PaSheetEdit
{
    // ------------------------------------------------------------------ nhập ô

    // Chữ người dùng gõ -> nội dung ô. Trả thông báo lỗi (công thức sai) hoặc null.
    // "=..." công thức; "'..." chữ; số kiểu Việt/Anh; "12%"; ngày "25/07/2027"; TRUE/FALSE.
    public static string SetInput(PaWorkbook book, PaWorksheet sheet, int row, int col, string text)
    {
        string s = text ?? string.Empty;
        PaCell existing = sheet.Get(row, col);
        if (s.Length == 0)
        {
            if (existing != null)
            {
                existing.Formula = null;
                existing.Value = null;
                if (existing.Style == 0)
                {
                    sheet.Remove(row, col);
                }
            }
            return null;
        }
        if (s.StartsWith("=", StringComparison.Ordinal) && s.Trim().Length > 1)
        {
            string formula;
            try
            {
                formula = NormalizeFormula(s.Substring(1).Trim());
            }
            catch (XlFormulaException ex)
            {
                return ex.Message;
            }
            string error = XlFormula.Validate(formula);
            if (error != null)
            {
                return error;
            }
            PaCell cell = sheet.GetOrAdd(row, col);
            cell.Formula = formula;
            cell.Value = null;
            return null;
        }
        PaCell target = sheet.GetOrAdd(row, col);
        target.Formula = null;
        if (s.StartsWith("'", StringComparison.Ordinal))
        {
            target.Value = s.Substring(1);
            return null;
        }
        target.Value = ParseConstant(book, target, s);
        return null;
    }

    // Công thức chuẩn hoá: dấu ; ngăn đối số đổi thành dấu phẩy, tên hàm viết hoa.
    public static string NormalizeFormula(string formula)
    {
        List<XlToken> tokens = XlFormula.Tokenize(formula).ToList();
        // Kiểu Excel tiếng Việt: ";" ngăn đối số, "," là dấu thập phân (=ROUND(B3*0,5;0)).
        // Không có ";" thì "," là ngăn đối số, trừ khi nằm ngoài mọi dấu ngoặc giữa hai số (=B3*0,5): khi đó vẫn là thập phân.
        bool vietnamese = tokens.Any(t => t.Type == XlTokenType.Sep && t.Text == ";");
        StringBuilder sb = new StringBuilder();
        int depth = 0;
        for (int i = 0; i < tokens.Count; i++)
        {
            XlToken t = tokens[i];
            if (t.Type == XlTokenType.LParen)
            {
                depth++;
            }
            else if (t.Type == XlTokenType.RParen)
            {
                depth = Math.Max(0, depth - 1);
            }
            if (t.Type == XlTokenType.Sep && t.Text == "," && (vietnamese || depth == 0)
                && i > 0 && i + 1 < tokens.Count && tokens[i - 1].Type == XlTokenType.Number && tokens[i + 1].Type == XlTokenType.Number
                && tokens[i - 1].Text.IndexOf('.') < 0 && IsDigits(tokens[i + 1].Text))
            {
                sb.Append('.');
            }
            else if (t.Type == XlTokenType.Sep)
            {
                sb.Append(',');
            }
            else if (t.Type == XlTokenType.Func || t.Type == XlTokenType.Bool)
            {
                sb.Append(t.Text.ToUpperInvariant());
            }
            else
            {
                sb.Append(t.Text);
            }
        }
        return sb.ToString();
    }

    private static bool IsDigits(string text)
    {
        return text.Length > 0 && text.All(char.IsDigit);
    }

    // Hằng từ chữ; ô đang để General thì tự gán định dạng hợp lý (%, ngày, phân cách nghìn) như Excel.
    private static object ParseConstant(PaWorkbook book, PaCell cell, string text)
    {
        string s = text.Trim();
        if (string.Equals(s, "TRUE", StringComparison.OrdinalIgnoreCase))
        {
            return true;
        }
        if (string.Equals(s, "FALSE", StringComparison.OrdinalIgnoreCase))
        {
            return false;
        }
        string number = StripCurrency(s);
        if (!XlCalc.ParseNumberText(number, out double value))
        {
            return text;
        }
        PaCellStyle style = book.Style(cell.Style);
        if (style.IsGeneralFormat)
        {
            string code = null;
            if (number.EndsWith("%", StringComparison.Ordinal))
            {
                int decimals = DecimalsTyped(number.TrimEnd('%'));
                code = "0" + (decimals > 0 ? "." + new string('0', decimals) : string.Empty) + "%";
            }
            else if (number.IndexOf('/') > 0)
            {
                code = "dd/mm/yyyy";
            }
            else if (LooksGrouped(number) || number != s)
            {
                int decimals = DecimalsTyped(number);
                code = "#,##0" + (decimals > 0 ? "." + new string('0', decimals) : string.Empty);
            }
            if (code != null)
            {
                PaCellStyle changed = style.Clone();
                changed.NumberFormat = code;
                cell.Style = book.AddStyle(changed);
            }
        }
        return value;
    }

    private static string StripCurrency(string s)
    {
        foreach (string unit in new[] { "VNĐ", "VND", "vnđ", "vnd", "đồng", "₫", "đ" })
        {
            if (s.EndsWith(unit, StringComparison.Ordinal) && s.Length > unit.Length)
            {
                return s.Substring(0, s.Length - unit.Length).Trim();
            }
        }
        return s;
    }

    // Có phân cách nghìn ("1.500.000", "1,500,000", "1.500,5").
    private static bool LooksGrouped(string s)
    {
        string t = s.TrimStart('-', '+', '(').TrimEnd(')');
        int dots = t.Count(ch => ch == '.');
        int commas = t.Count(ch => ch == ',');
        if (dots > 0 && commas > 0 || dots > 1 || commas > 1)
        {
            return true;
        }
        int i = t.IndexOf('.');
        return dots == 1 && t.Length - i - 1 == 3 && i > 0 && i <= 3 && t.Substring(0, i) != "0";
    }

    // Số chữ số thập phân người dùng gõ (theo dấu thập phân đoán được).
    private static int DecimalsTyped(string s)
    {
        string t = s.Trim().TrimEnd(')');
        int dot = t.LastIndexOf('.');
        int comma = t.LastIndexOf(',');
        int sep;
        if (dot >= 0 && comma >= 0)
        {
            sep = Math.Max(dot, comma);
        }
        else if (comma >= 0)
        {
            sep = t.Count(ch => ch == ',') == 1 ? comma : -1;
        }
        else
        {
            sep = dot >= 0 && !LooksGrouped(t) ? dot : -1;
        }
        return sep < 0 ? 0 : Math.Min(10, t.Length - sep - 1);
    }

    // Chữ hiện trong ô khi bắt đầu sửa / trên thanh công thức.
    public static string InputText(PaWorkbook book, PaWorksheet sheet, int row, int col)
    {
        PaCell cell = sheet.Get(row, col);
        if (cell == null)
        {
            return string.Empty;
        }
        if (cell.Formula != null)
        {
            return "=" + cell.Formula;
        }
        string code = book.Style(cell.Style).NumberFormat;
        switch (cell.Value)
        {
            case double d:
                if (XlFormat.IsDate(code))
                {
                    DateTime date = DateTime.FromOADate(d);
                    return date.TimeOfDay == TimeSpan.Zero ? date.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture) : date.ToString("dd/MM/yyyy HH:mm", CultureInfo.InvariantCulture);
                }
                if (XlFormat.IsPercent(code))
                {
                    return XlFormat.Text(d * 100) + "%";
                }
                return XlFormat.Text(d);
            case bool b:
                return b ? "TRUE" : "FALSE";
            case string s:
                return s.StartsWith("=", StringComparison.Ordinal) || s.StartsWith("'", StringComparison.Ordinal) || XlCalc.ParseNumberText(s, out _) ? "'" + s : s;
            default:
                return string.Empty;
        }
    }

    // ------------------------------------------------------------------ chèn / xoá dòng, cột

    public static void InsertRows(PaWorkbook book, PaWorksheet sheet, int index, int count) => Shift(book, sheet, true, index, count);

    public static void DeleteRows(PaWorkbook book, PaWorksheet sheet, int index, int count) => Shift(book, sheet, true, index, -count);

    public static void InsertCols(PaWorkbook book, PaWorksheet sheet, int index, int count) => Shift(book, sheet, false, index, count);

    public static void DeleteCols(PaWorkbook book, PaWorksheet sheet, int index, int count) => Shift(book, sheet, false, index, -count);

    private static void Shift(PaWorkbook book, PaWorksheet sheet, bool rows, int index, int count)
    {
        if (count == 0)
        {
            return;
        }
        int n = Math.Abs(count);
        // 1. Ô của sheet: dời / xoá.
        Dictionary<long, PaCell> moved = new Dictionary<long, PaCell>();
        foreach (KeyValuePair<long, PaCell> item in sheet.Cells)
        {
            int r = PaWorksheet.Row(item.Key);
            int c = PaWorksheet.Col(item.Key);
            int p = rows ? r : c;
            if (count > 0)
            {
                if (p >= index)
                {
                    p += n;
                }
            }
            else if (p >= index && p < index + n)
            {
                continue;
            }
            else if (p >= index + n)
            {
                p -= n;
            }
            if (rows && p >= PaWorksheet.MaxRows || !rows && p >= PaWorksheet.MaxCols)
            {
                continue;
            }
            moved[rows ? PaWorksheet.Key(p, c) : PaWorksheet.Key(r, p)] = item.Value;
        }
        sheet.SetCells(moved);
        // Dòng/cột chèn thêm mang định dạng của dòng/cột phía trước (như Excel).
        if (count > 0 && index > 0)
        {
            List<KeyValuePair<long, PaCell>> source = sheet.Cells.Where(q => (rows ? PaWorksheet.Row(q.Key) : PaWorksheet.Col(q.Key)) == index - 1 && q.Value.Style != 0).ToList();
            foreach (KeyValuePair<long, PaCell> item in source)
            {
                for (int k = 0; k < n; k++)
                {
                    int r = rows ? index + k : PaWorksheet.Row(item.Key);
                    int c = rows ? PaWorksheet.Col(item.Key) : index + k;
                    sheet.GetOrAdd(r, c).Style = item.Value.Style;
                }
            }
        }
        // 2. Công thức của mọi sheet trỏ tới sheet này.
        foreach (PaWorksheet other in book.Sheets)
        {
            foreach (PaCell cell in other.Cells.Values)
            {
                if (cell.Formula != null)
                {
                    try
                    {
                        cell.Formula = XlFormula.InsertDelete(cell.Formula, other.Name, sheet.Name, rows, index, count);
                    }
                    catch (XlFormulaException)
                    {
                        // Công thức đang lỗi cú pháp: để nguyên.
                    }
                }
            }
        }
        foreach (string key in book.ExcelNames.Keys.ToList())
        {
            try
            {
                book.ExcelNames[key] = XlFormula.InsertDelete(book.ExcelNames[key], null, sheet.Name, rows, index, count);
            }
            catch (XlFormulaException)
            {
            }
        }
        // 3. Độ rộng/cao, dòng/cột ẩn, cố định.
        if (rows)
        {
            sheet.RowHeights = ShiftKeys(sheet.RowHeights, index, count);
            sheet.HiddenRows = ShiftList(sheet.HiddenRows, index, count);
            sheet.RowCount = Math.Max(1, Math.Min(PaWorksheet.MaxRows, sheet.RowCount + count));
            if (sheet.FrozenRows > index)
            {
                sheet.FrozenRows = count > 0 ? sheet.FrozenRows + n : Math.Max(index, sheet.FrozenRows - n);
            }
        }
        else
        {
            sheet.ColWidths = ShiftKeys(sheet.ColWidths, index, count);
            sheet.HiddenCols = ShiftList(sheet.HiddenCols, index, count);
            sheet.ColCount = Math.Max(1, Math.Min(PaWorksheet.MaxCols, sheet.ColCount + count));
            if (sheet.FrozenCols > index)
            {
                sheet.FrozenCols = count > 0 ? sheet.FrozenCols + n : Math.Max(index, sheet.FrozenCols - n);
            }
        }
        // 4. Ô gộp, bảng và ô đặt tên trên sheet này.
        List<string> merges = new List<string>();
        foreach (PaRange m in sheet.MergeRanges())
        {
            PaRange? adjusted = ShiftRange(m, rows, index, count, single: false);
            if (adjusted.HasValue && !adjusted.Value.IsSingle)
            {
                merges.Add(adjusted.Value.ToString());
            }
        }
        sheet.Merges = merges;
        foreach (PaSheetTable table in book.Tables.Where(t => string.Equals(t.Sheet, sheet.Name, StringComparison.OrdinalIgnoreCase)))
        {
            if (PaRange.TryParse(table.Range, out PaRange range))
            {
                PaRange? adjusted = ShiftRange(range, rows, index, count, single: false);
                table.Range = adjusted.HasValue ? adjusted.Value.ToString() : "#REF!";
                if (adjusted.HasValue)
                {
                    ShiftTableLayout(table, range, adjusted.Value, rows, index, count);
                }
            }
        }
        foreach (PaSheetName name in book.Names.Where(t => string.Equals(t.Sheet, sheet.Name, StringComparison.OrdinalIgnoreCase)))
        {
            if (PaAddress.TryParseCell(name.Cell, out int r, out int c))
            {
                PaRange? adjusted = ShiftRange(new PaRange(r, c, r, c), rows, index, count, single: true);
                name.Cell = adjusted.HasValue ? PaAddress.Cell(adjusted.Value.Row1, adjusted.Value.Col1) : "#REF!";
            }
        }
    }

    // Cột lọc dòng và tên cột của bảng tính theo vị trí trong vùng: chèn / xoá cột thì dời theo đúng cột cũ
    // (cột lọc bị xoá thì thôi lọc); xoá dòng tiêu đề thì bớt số dòng tiêu đề.
    private static void ShiftTableLayout(PaSheetTable table, PaRange before, PaRange after, bool rows, int index, int count)
    {
        if (rows)
        {
            if (count < 0 && table.HeaderRows > 0)
            {
                int kept = 0;
                for (int h = 0; h < table.HeaderRows && h < before.Rows; h++)
                {
                    if (ShiftIndex(before.Row1 + h, index, count) >= 0)
                    {
                        kept++;
                    }
                }
                table.HeaderRows = kept;
            }
            return;
        }
        if (table.SkipColumn >= 0)
        {
            int p = table.SkipColumn < before.Cols ? ShiftIndex(before.Col1 + table.SkipColumn, index, count) : -1;
            table.SkipColumn = p >= after.Col1 && p <= after.Col2 ? p - after.Col1 : -1;
        }
        if (table.ColumnNames != null)
        {
            string[] names = new string[after.Cols];
            for (int k = 0; k < table.ColumnNames.Count && k < before.Cols; k++)
            {
                int p = ShiftIndex(before.Col1 + k, index, count);
                if (p >= after.Col1 && p <= after.Col2)
                {
                    names[p - after.Col1] = table.ColumnNames[k];
                }
            }
            table.ColumnNames = names.Select(n => n ?? string.Empty).ToList();
        }
    }

    private static PaRange? ShiftRange(PaRange range, bool rows, int index, int count, bool single)
    {
        int a = rows ? range.Row1 : range.Col1;
        int b = rows ? range.Row2 : range.Col2;
        if (!XlFormula.AdjustSpan(ref a, ref b, index, count, single))
        {
            return null;
        }
        return rows ? new PaRange(a, range.Col1, b, range.Col2) : new PaRange(range.Row1, a, range.Row2, b);
    }

    private static Dictionary<int, int> ShiftKeys(Dictionary<int, int> map, int index, int count)
    {
        Dictionary<int, int> result = new Dictionary<int, int>();
        foreach (KeyValuePair<int, int> item in map)
        {
            int p = ShiftIndex(item.Key, index, count);
            if (p >= 0)
            {
                result[p] = item.Value;
            }
        }
        return result;
    }

    private static List<int> ShiftList(List<int> list, int index, int count)
    {
        return list.Select(p => ShiftIndex(p, index, count)).Where(p => p >= 0).Distinct().OrderBy(p => p).ToList();
    }

    // Vị trí mới; -1 nếu bị xoá.
    private static int ShiftIndex(int p, int index, int count)
    {
        if (count > 0)
        {
            return p >= index ? p + count : p;
        }
        int n = -count;
        if (p >= index && p < index + n)
        {
            return -1;
        }
        return p >= index + n ? p - n : p;
    }

    // ------------------------------------------------------------------ thay sổ tính bằng file Excel

    // Sổ mới lấy từ file Excel: giữ thêm các ô / bảng đặt tên của sổ cũ mà file chưa có (so theo tên),
    // miễn sheet của chúng vẫn còn trong sổ mới. Tên có trong file (sheet KhoaWord / Bang_...) thì theo file.
    // Trả số tên đã giữ.
    public static int KeepNames(PaWorkbook target, PaWorkbook old)
    {
        if (target == null || old == null)
        {
            return 0;
        }
        int kept = 0;
        HashSet<string> names = new HashSet<string>(target.Names.Select(n => n.Name ?? string.Empty), StringComparer.OrdinalIgnoreCase);
        foreach (PaSheetName name in old.Names)
        {
            PaWorksheet sheet = string.IsNullOrWhiteSpace(name.Name) ? null : target.Sheet(name.Sheet);
            if (sheet != null && names.Add(name.Name))
            {
                PaSheetName copy = name.Clone();
                copy.Sheet = sheet.Name;
                target.Names.Add(copy);
                kept++;
            }
        }
        HashSet<string> tables = new HashSet<string>(target.Tables.Select(t => t.Name ?? string.Empty), StringComparer.OrdinalIgnoreCase);
        foreach (PaSheetTable table in old.Tables)
        {
            PaWorksheet sheet = string.IsNullOrWhiteSpace(table.Name) ? null : target.Sheet(table.Sheet);
            if (sheet != null && tables.Add(table.Name))
            {
                PaSheetTable copy = table.Clone();
                copy.Sheet = sheet.Name;
                target.Tables.Add(copy);
                kept++;
            }
        }
        return kept;
    }

    // ------------------------------------------------------------------ nhận tên ô / bảng từ bản mới của mẫu

    // Đồng bộ ô / bảng đặt tên từ mẫu sang sổ tính của hồ sơ (so theo tên):
    // - mẫu có tên mà hồ sơ chưa có: thêm;
    // - hồ sơ đã có nhưng mẫu đã đổi vùng / dòng tiêu đề / tên cột: lấy theo mẫu, miễn bố cục quanh đó trên sổ tính
    //   của hồ sơ vẫn như mẫu (bảng: dòng tiêu đề và dòng ngay dưới bảng giống mẫu; ô: nhãn chữ cùng dòng giống mẫu).
    //   Bố cục đã lệch (vd hồ sơ chèn thêm dòng vào bảng) thì giữ của hồ sơ để không cắt mất dòng, ghi vào Kept.
    // Tên chỉ hồ sơ có (người dùng tự đặt) giữ nguyên.
    // Sổ tính của hồ sơ có ghi tên của mẫu ở lần nhận trước (TemplateNames): tên nào mẫu không đổi từ lần đó thì
    // chỗ khác nhau là do hồ sơ tự chỉnh, giữ của hồ sơ (mẫu lưu lại vì việc khác không ghi đè lên).
    public static PaNameSync SyncNames(PaWorkbook target, PaWorkbook template)
    {
        PaNameSync report = new PaNameSync();
        if (target == null || template == null)
        {
            return report;
        }
        Dictionary<string, string> baseline = target.TemplateNames;
        target.TemplateNames = NameBaseline(template);
        foreach (PaSheetName name in template.Names)
        {
            PaWorksheet sheet = string.IsNullOrWhiteSpace(name.Name) ? null : target.Sheet(name.Sheet);
            if (sheet == null)
            {
                continue;
            }
            PaSheetName own = target.Names.FirstOrDefault(n => string.Equals(n.Name, name.Name, StringComparison.OrdinalIgnoreCase));
            if (own == null)
            {
                PaSheetName copy = name.Clone();
                copy.Sheet = sheet.Name;
                target.Names.Add(copy);
                report.Added++;
            }
            else if (!string.Equals(own.Sheet, sheet.Name, StringComparison.OrdinalIgnoreCase) || !string.Equals(own.Cell, name.Cell, StringComparison.OrdinalIgnoreCase))
            {
                if (Unchanged(baseline, BaselineKey('N', name.Name), NameSignature(name)))
                {
                    continue;
                }
                PaWorksheet source = template.Sheet(name.Sheet);
                if (source != null && PaAddress.TryParseCell(name.Cell, out int row, out _) && SameLabels(source, sheet, row))
                {
                    own.Sheet = sheet.Name;
                    own.Cell = name.Cell;
                    report.Updated++;
                }
                else
                {
                    report.Kept.Add(name.Name);
                }
            }
        }
        foreach (PaSheetTable table in template.Tables)
        {
            PaWorksheet sheet = string.IsNullOrWhiteSpace(table.Name) ? null : target.Sheet(table.Sheet);
            if (sheet == null)
            {
                continue;
            }
            int index = target.Tables.FindIndex(t => string.Equals(t.Name, table.Name, StringComparison.OrdinalIgnoreCase));
            PaSheetTable copy = table.Clone();
            copy.Sheet = sheet.Name;
            if (index < 0)
            {
                target.Tables.Add(copy);
                report.Added++;
            }
            else if (!SameTable(target.Tables[index], copy))
            {
                if (Unchanged(baseline, BaselineKey('T', table.Name), TableSignature(table)))
                {
                    continue;
                }
                PaWorksheet source = template.Sheet(table.Sheet);
                if (source != null && PaRange.TryParse(table.Range, out PaRange range) && SameFrame(source, sheet, range, table.HeaderRows))
                {
                    copy.Name = target.Tables[index].Name;
                    target.Tables[index] = copy;
                    report.Updated++;
                }
                else
                {
                    report.Kept.Add(table.Name);
                }
            }
        }
        return report;
    }

    // Ô / bảng đặt tên của mẫu, gói thành "tên -> vị trí" để ghi vào sổ tính của hồ sơ (PaWorkbook.TemplateNames).
    public static Dictionary<string, string> NameBaseline(PaWorkbook template)
    {
        Dictionary<string, string> result = new Dictionary<string, string>();
        if (template == null)
        {
            return result;
        }
        foreach (PaSheetName name in template.Names.Where(n => !string.IsNullOrWhiteSpace(n.Name)))
        {
            result[BaselineKey('N', name.Name)] = NameSignature(name);
        }
        foreach (PaSheetTable table in template.Tables.Where(t => !string.IsNullOrWhiteSpace(t.Name)))
        {
            result[BaselineKey('T', table.Name)] = TableSignature(table);
        }
        return result;
    }

    private static string BaselineKey(char kind, string name) => kind + ":" + name.Trim().ToUpperInvariant();

    private static string NameSignature(PaSheetName name) => ((name.Sheet ?? string.Empty) + "!" + (name.Cell ?? string.Empty)).ToUpperInvariant();

    private static string TableSignature(PaSheetTable table)
    {
        return ((table.Sheet ?? string.Empty) + "|" + (table.Range ?? string.Empty)).ToUpperInvariant() + "|" + table.HeaderRows + "|" + table.SkipColumn
            + "|" + string.Join("\u001f", (table.ColumnNames ?? new List<string>()).ToArray());
    }

    private static bool Unchanged(Dictionary<string, string> baseline, string key, string signature)
    {
        return baseline != null && baseline.TryGetValue(key, out string old) && old == signature;
    }

    private static bool SameTable(PaSheetTable a, PaSheetTable b)
    {
        return string.Equals(a.Sheet, b.Sheet, StringComparison.OrdinalIgnoreCase)
            && string.Equals(a.Range, b.Range, StringComparison.OrdinalIgnoreCase)
            && a.HeaderRows == b.HeaderRows
            && a.SkipColumn == b.SkipColumn
            && (a.ColumnNames ?? new List<string>()).SequenceEqual(b.ColumnNames ?? new List<string>());
    }

    // Dòng tiêu đề của bảng và dòng ngay dưới bảng (trong các cột của bảng) giống nhau giữa mẫu và hồ sơ.
    private static bool SameFrame(PaWorksheet template, PaWorksheet target, PaRange range, int headerRows)
    {
        int last = range.Row1 + Math.Max(headerRows, 1) - 1;
        for (int r = range.Row1; r <= last; r++)
        {
            if (!SameRow(template, target, r, range.Col1, range.Col2))
            {
                return false;
            }
        }
        return SameRow(template, target, range.Row2 + 1, range.Col1, range.Col2);
    }

    private static bool SameRow(PaWorksheet template, PaWorksheet target, int row, int col1, int col2)
    {
        for (int c = col1; c <= col2; c++)
        {
            if (Shape(template.Get(row, c)) != Shape(target.Get(row, c)))
            {
                return false;
            }
        }
        return true;
    }

    // Nhãn chữ (hằng chữ) của dòng trong mẫu đều có y nguyên ở cùng chỗ trên hồ sơ; dòng không có nhãn thì không xác nhận được.
    private static bool SameLabels(PaWorksheet template, PaWorksheet target, int row)
    {
        List<KeyValuePair<long, PaCell>> labels = template.Cells.Where(q => PaWorksheet.Row(q.Key) == row && Shape(q.Value).Length > 1).ToList();
        return labels.Count > 0 && labels.All(q => Shape(target.Get(row, PaWorksheet.Col(q.Key))) == Shape(q.Value));
    }

    // "" ô trống, "#" số / công thức / đúng sai, "'chữ" hằng chữ.
    private static string Shape(PaCell cell)
    {
        if (cell == null || cell.IsEmpty)
        {
            return string.Empty;
        }
        if (cell.Formula == null && cell.Value is string text)
        {
            string t = text.Trim();
            return t.Length == 0 ? string.Empty : "'" + t;
        }
        return "#";
    }

    // ------------------------------------------------------------------ sheet

    // Trả lỗi hoặc null.
    public static string CheckSheetName(PaWorkbook book, PaWorksheet sheet, string name)
    {
        string n = (name ?? string.Empty).Trim();
        if (n.Length == 0)
        {
            return "Tên sheet không được để trống.";
        }
        if (n.Length > 31)
        {
            return "Tên sheet tối đa 31 ký tự.";
        }
        if (n.IndexOfAny(new[] { ':', '\\', '/', '?', '*', '[', ']', '!' }) >= 0 || n.StartsWith("'", StringComparison.Ordinal) || n.EndsWith("'", StringComparison.Ordinal))
        {
            return "Tên sheet không được có các ký tự : \\ / ? * [ ] ! và không bắt đầu/kết thúc bằng dấu '.";
        }
        PaWorksheet same = book.Sheet(n);
        if (same != null && !ReferenceEquals(same, sheet))
        {
            return "Đã có sheet tên \"" + n + "\".";
        }
        return null;
    }

    public static void RenameSheet(PaWorkbook book, PaWorksheet sheet, string newName)
    {
        string old = sheet.Name;
        newName = newName.Trim();
        foreach (PaWorksheet other in book.Sheets)
        {
            foreach (PaCell cell in other.Cells.Values)
            {
                if (cell.Formula != null)
                {
                    try
                    {
                        cell.Formula = XlFormula.RenameSheet(cell.Formula, old, newName);
                    }
                    catch (XlFormulaException)
                    {
                    }
                }
            }
        }
        foreach (string key in book.ExcelNames.Keys.ToList())
        {
            try
            {
                book.ExcelNames[key] = XlFormula.RenameSheet(book.ExcelNames[key], old, newName);
            }
            catch (XlFormulaException)
            {
            }
        }
        foreach (PaSheetTable table in book.Tables.Where(t => string.Equals(t.Sheet, old, StringComparison.OrdinalIgnoreCase)))
        {
            table.Sheet = newName;
        }
        foreach (PaSheetName name in book.Names.Where(t => string.Equals(t.Sheet, old, StringComparison.OrdinalIgnoreCase)))
        {
            name.Sheet = newName;
        }
        sheet.Name = newName;
    }

    // Số ô ở sheet khác có công thức trỏ tới sheet này, số bảng/ô đặt tên nằm trên sheet này.
    public static string DescribeUsage(PaWorkbook book, PaWorksheet sheet)
    {
        int formulas = book.Sheets.Where(s => !ReferenceEquals(s, sheet)).SelectMany(s => s.Cells.Values).Count(c => c.Formula != null && XlFormula.UsesSheet(c.Formula, sheet.Name));
        int tables = book.Tables.Count(t => string.Equals(t.Sheet, sheet.Name, StringComparison.OrdinalIgnoreCase));
        int names = book.Names.Count(t => string.Equals(t.Sheet, sheet.Name, StringComparison.OrdinalIgnoreCase));
        List<string> parts = new List<string>();
        if (formulas > 0)
        {
            parts.Add(formulas + " ô công thức ở sheet khác đang dùng số liệu sheet này (sẽ báo #REF!)");
        }
        if (tables > 0)
        {
            parts.Add(tables + " bảng đặt tên");
        }
        if (names > 0)
        {
            parts.Add(names + " ô đặt tên");
        }
        return string.Join("; ", parts);
    }

    public static void DeleteSheet(PaWorkbook book, PaWorksheet sheet)
    {
        book.Tables.RemoveAll(t => string.Equals(t.Sheet, sheet.Name, StringComparison.OrdinalIgnoreCase));
        book.Names.RemoveAll(t => string.Equals(t.Sheet, sheet.Name, StringComparison.OrdinalIgnoreCase));
        book.Sheets.Remove(sheet);
        if (book.Sheets.Count == 0)
        {
            book.AddSheet("Sheet1");
        }
        book.ActiveSheet = Math.Min(book.ActiveSheet, book.Sheets.Count - 1);
    }

    // ------------------------------------------------------------------ chép / dán

    public static PaClip Copy(PaWorkbook book, PaWorksheet sheet, PaRange range, bool cut = false)
    {
        PaClip clip = new PaClip { Sheet = sheet.Name, Row = range.Row1, Col = range.Col1, Rows = range.Rows, Cols = range.Cols, Cut = cut, Cells = new PaCell[range.Rows, range.Cols] };
        StringBuilder text = new StringBuilder();
        for (int i = 0; i < range.Rows; i++)
        {
            for (int j = 0; j < range.Cols; j++)
            {
                PaCell cell = sheet.Get(range.Row1 + i, range.Col1 + j);
                clip.Cells[i, j] = cell?.Clone();
                if (j > 0)
                {
                    text.Append('\t');
                }
                string shown = cell == null ? string.Empty : XlFormat.Format(cell.Current, book.Style(cell.Style).NumberFormat);
                text.Append(shown.IndexOfAny(new[] { '\t', '\n', '"' }) >= 0 ? "\"" + shown.Replace("\"", "\"\"") + "\"" : shown);
            }
            text.Append("\r\n");
        }
        clip.Text = text.ToString();
        foreach (PaRange m in sheet.MergeRanges())
        {
            if (range.Contains(m.Row1, m.Col1) && range.Contains(m.Row2, m.Col2))
            {
                clip.Merges.Add(new PaRange(m.Row1 - range.Row1, m.Col1 - range.Col1, m.Row2 - range.Row1, m.Col2 - range.Col1));
            }
        }
        return clip;
    }

    // Dán vùng đã chép tại (row, col); chọn vùng lớn hơn ô đã chép 1 ô thì điền cả vùng. Trả vùng đã dán.
    public static PaRange Paste(PaWorkbook book, PaWorksheet sheet, PaRange target, PaClip clip)
    {
        int rows = clip.Rows;
        int cols = clip.Cols;
        int repeatR = 1;
        int repeatC = 1;
        // Cắt là dời ô đi: chỉ dán một lần (không lặp ra cả vùng chọn).
        if (!clip.Cut && !target.IsSingle && target.Rows % rows == 0 && target.Cols % cols == 0)
        {
            repeatR = target.Rows / rows;
            repeatC = target.Cols / cols;
        }
        PaWorksheet source = book.Sheet(clip.Sheet);
        for (int tr = 0; tr < repeatR; tr++)
        {
            for (int tc = 0; tc < repeatC; tc++)
            {
                int baseRow = target.Row1 + tr * rows;
                int baseCol = target.Col1 + tc * cols;
                for (int i = 0; i < rows; i++)
                {
                    for (int j = 0; j < cols; j++)
                    {
                        int r = baseRow + i;
                        int c = baseCol + j;
                        if (r >= PaWorksheet.MaxRows || c >= PaWorksheet.MaxCols)
                        {
                            continue;
                        }
                        PaCell from = clip.Cells[i, j];
                        if (from == null)
                        {
                            sheet.Remove(r, c);
                            continue;
                        }
                        PaCell cell = from.Clone();
                        if (cell.Formula != null && !clip.Cut)
                        {
                            try
                            {
                                cell.Formula = XlFormula.Shift(cell.Formula, r - (clip.Row + i), c - (clip.Col + j));
                            }
                            catch (XlFormulaException)
                            {
                            }
                        }
                        PaCell dest = sheet.GetOrAdd(r, c);
                        dest.Formula = cell.Formula;
                        dest.Value = cell.Value;
                        dest.Style = cell.Style;
                    }
                }
                foreach (PaRange m in clip.Merges)
                {
                    PaRange placed = new PaRange(m.Row1 + baseRow, m.Col1 + baseCol, m.Row2 + baseRow, m.Col2 + baseCol);
                    Unmerge(sheet, placed);
                    sheet.Merges.Add(placed.ToString());
                }
            }
        }
        PaRange pasted = new PaRange(target.Row1, target.Col1, target.Row1 + rows * repeatR - 1, target.Col1 + cols * repeatC - 1);
        // Cắt: xoá ô nguồn không nằm trong vùng đích.
        if (clip.Cut && source != null)
        {
            for (int i = 0; i < rows; i++)
            {
                for (int j = 0; j < cols; j++)
                {
                    int r = clip.Row + i;
                    int c = clip.Col + j;
                    if (!ReferenceEquals(source, sheet) || !pasted.Contains(r, c))
                    {
                        source.Remove(r, c);
                    }
                }
            }
            MoveReferences(book, source, sheet, new PaRange(clip.Row, clip.Col, clip.Row + rows - 1, clip.Col + cols - 1), target.Row1 - clip.Row, target.Col1 - clip.Col);
        }
        return pasted;
    }

    // Cắt – dán là dời ô: ô / bảng đặt tên cho Word nằm trong vùng cắt và mọi công thức trỏ tới vùng đó dời theo sang chỗ mới
    // (như Excel). Không dời thì tên ô trỏ vào ô đã trống, Word và hồ sơ nhận giá trị rỗng mà không báo gì.
    private static void MoveReferences(PaWorkbook book, PaWorksheet source, PaWorksheet dest, PaRange src, int dr, int dc)
    {
        bool sameSheet = ReferenceEquals(source, dest);
        if (sameSheet && dr == 0 && dc == 0)
        {
            return;
        }
        PaRange placed = new PaRange(src.Row1 + dr, src.Col1 + dc, src.Row2 + dr, src.Col2 + dc);
        foreach (PaWorksheet other in book.Sheets)
        {
            foreach (KeyValuePair<long, PaCell> item in other.Cells)
            {
                if (item.Value.Formula == null)
                {
                    continue;
                }
                // Công thức vừa dời sang sheet khác: tham chiếu không ghi tên sheet vẫn là của sheet cũ.
                bool moved = !sameSheet && ReferenceEquals(other, dest) && placed.Contains(PaWorksheet.Row(item.Key), PaWorksheet.Col(item.Key));
                try
                {
                    item.Value.Formula = XlFormula.MoveRefs(item.Value.Formula, moved ? source.Name : other.Name, other.Name, source.Name, src, dest.Name, dr, dc);
                }
                catch (XlFormulaException)
                {
                    // Công thức đang lỗi cú pháp: để nguyên.
                }
            }
        }
        foreach (string key in book.ExcelNames.Keys.ToList())
        {
            try
            {
                book.ExcelNames[key] = XlFormula.MoveRefs(book.ExcelNames[key], null, null, source.Name, src, dest.Name, dr, dc);
            }
            catch (XlFormulaException)
            {
            }
        }
        foreach (PaSheetName name in book.Names.Where(n => string.Equals(n.Sheet, source.Name, StringComparison.OrdinalIgnoreCase)))
        {
            if (PaAddress.TryParseCell(name.Cell, out int r, out int c) && src.Contains(r, c))
            {
                bool inside = r + dr < PaWorksheet.MaxRows && c + dc < PaWorksheet.MaxCols;
                name.Sheet = dest.Name;
                name.Cell = inside ? PaAddress.Cell(r + dr, c + dc) : "#REF!";
            }
        }
        foreach (PaSheetTable table in book.Tables.Where(t => string.Equals(t.Sheet, source.Name, StringComparison.OrdinalIgnoreCase)))
        {
            if (PaRange.TryParse(table.Range, out PaRange range) && src.Contains(range.Row1, range.Col1) && src.Contains(range.Row2, range.Col2)
                && range.Row2 + dr < PaWorksheet.MaxRows && range.Col2 + dc < PaWorksheet.MaxCols)
            {
                table.Sheet = dest.Name;
                table.Range = new PaRange(range.Row1 + dr, range.Col1 + dc, range.Row2 + dr, range.Col2 + dc).ToString();
            }
        }
    }

    // Dán chữ từ Excel / ứng dụng khác (các ô ngăn bằng tab, dòng ngăn bằng xuống dòng). Trả vùng đã dán.
    public static PaRange PasteText(PaWorkbook book, PaWorksheet sheet, int row, int col, string text, out List<string> errors)
    {
        errors = new List<string>();
        List<List<string>> table = ParseTabText(text);
        int maxCols = 0;
        for (int i = 0; i < table.Count; i++)
        {
            maxCols = Math.Max(maxCols, table[i].Count);
            for (int j = 0; j < table[i].Count; j++)
            {
                string value = table[i][j];
                string error = SetInput(book, sheet, row + i, col + j, value);
                if (error != null)
                {
                    // Công thức dán vào không hợp lệ: giữ nguyên dạng chữ.
                    sheet.GetOrAdd(row + i, col + j).Value = value;
                    sheet.Get(row + i, col + j).Formula = null;
                    errors.Add(PaAddress.Cell(row + i, col + j) + ": " + error);
                }
            }
        }
        return new PaRange(row, col, row + Math.Max(0, table.Count - 1), col + Math.Max(0, maxCols - 1));
    }

    public static List<List<string>> ParseTabText(string text)
    {
        List<List<string>> rows = new List<List<string>>();
        List<string> current = new List<string>();
        StringBuilder field = new StringBuilder();
        string s = (text ?? string.Empty).Replace("\r\n", "\n").Replace('\r', '\n');
        bool quoted = false;
        bool fieldStart = true;
        for (int i = 0; i < s.Length; i++)
        {
            char ch = s[i];
            if (quoted)
            {
                if (ch == '"')
                {
                    if (i + 1 < s.Length && s[i + 1] == '"')
                    {
                        field.Append('"');
                        i++;
                    }
                    else
                    {
                        quoted = false;
                    }
                }
                else
                {
                    field.Append(ch);
                }
                continue;
            }
            if (ch == '"' && fieldStart)
            {
                quoted = true;
                fieldStart = false;
                continue;
            }
            fieldStart = false;
            if (ch == '\t')
            {
                current.Add(field.ToString());
                field.Clear();
                fieldStart = true;
            }
            else if (ch == '\n')
            {
                current.Add(field.ToString());
                field.Clear();
                rows.Add(current);
                current = new List<string>();
                fieldStart = true;
            }
            else
            {
                field.Append(ch);
            }
        }
        if (field.Length > 0 || current.Count > 0)
        {
            current.Add(field.ToString());
            rows.Add(current);
        }
        return rows;
    }

    public static void Clear(PaWorksheet sheet, PaRange range)
    {
        foreach (long key in sheet.Cells.Keys.ToList())
        {
            int r = PaWorksheet.Row(key);
            int c = PaWorksheet.Col(key);
            if (!range.Contains(r, c))
            {
                continue;
            }
            PaCell cell = sheet.Cells[key];
            cell.Formula = null;
            cell.Value = null;
            if (cell.Style == 0)
            {
                sheet.Cells.Remove(key);
            }
        }
    }

    // ------------------------------------------------------------------ định dạng

    public static void ApplyStyle(PaWorkbook book, PaWorksheet sheet, PaRange range, Action<PaCellStyle> change)
    {
        Dictionary<int, int> map = new Dictionary<int, int>();
        for (int r = range.Row1; r <= range.Row2; r++)
        {
            for (int c = range.Col1; c <= range.Col2; c++)
            {
                PaCell cell = sheet.Get(r, c);
                int old = cell?.Style ?? 0;
                if (!map.TryGetValue(old, out int index))
                {
                    PaCellStyle style = book.Style(old).Clone();
                    change(style);
                    index = book.AddStyle(style);
                    map[old] = index;
                }
                if (cell == null && index == 0)
                {
                    continue;
                }
                (cell ?? sheet.GetOrAdd(r, c)).Style = index;
            }
        }
    }

    // Kẻ viền: all = mọi cạnh mọi ô; ngược lại chỉ viền ngoài của vùng. style 0 = xoá.
    public static void SetBorders(PaWorkbook book, PaWorksheet sheet, PaRange range, bool all, int style)
    {
        for (int r = range.Row1; r <= range.Row2; r++)
        {
            for (int c = range.Col1; c <= range.Col2; c++)
            {
                bool top = all || r == range.Row1;
                bool bottom = all || r == range.Row2;
                bool left = all || c == range.Col1;
                bool right = all || c == range.Col2;
                if (!(top || bottom || left || right))
                {
                    continue;
                }
                ApplyStyle(book, sheet, new PaRange(r, c, r, c), s =>
                {
                    if (top) s.BorderTop = style;
                    if (bottom) s.BorderBottom = style;
                    if (left) s.BorderLeft = style;
                    if (right) s.BorderRight = style;
                });
            }
        }
    }

    public static void Merge(PaWorksheet sheet, PaRange range)
    {
        if (range.IsSingle)
        {
            return;
        }
        Unmerge(sheet, range);
        sheet.Merges.Add(range.ToString());
    }

    // Bỏ mọi ô gộp giao với vùng.
    public static void Unmerge(PaWorksheet sheet, PaRange range)
    {
        sheet.Merges = sheet.MergeRanges().Where(m => !m.Intersects(range)).Select(m => m.ToString()).ToList();
    }

    // Đổi số chữ số thập phân (delta = +1 / -1) của định dạng ô.
    public static string ChangeDecimals(PaWorkbook book, PaWorksheet sheet, int row, int col, int delta)
    {
        PaCell cell = sheet.Get(row, col);
        string code = book.Style(cell?.Style ?? 0).NumberFormat;
        bool percent = XlFormat.IsPercent(code);
        int decimals = XlFormat.Decimals(code);
        if (decimals < 0)
        {
            // General: lấy theo số đang có.
            decimals = 0;
            if (cell?.Current is double d)
            {
                string shown = XlFormat.General(percent ? d * 100 : d);
                int comma = shown.IndexOf(',');
                decimals = comma < 0 ? 0 : shown.Length - comma - 1;
            }
        }
        decimals = Math.Max(0, Math.Min(10, decimals + delta));
        bool group = code == null ? cell?.Current is double v && Math.Abs(v) >= 1000 : code.Contains("#,##");
        return (percent ? "0" : group ? "#,##0" : "0") + (decimals > 0 ? "." + new string('0', decimals) : string.Empty) + (percent ? "%" : string.Empty);
    }
}
