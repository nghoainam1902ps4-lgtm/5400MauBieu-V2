using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;

namespace Models.PhuongAn;

// Kết quả gộp sheet phụ về sheet tính.
public sealed class PaFoldReport
{
    public int Names { get; set; }

    public int Tables { get; set; }

    public List<string> RemovedSheets { get; } = new List<string>();

    // Tên ô / bảng không gộp được (ô có công thức tính riêng, không chỉ chép số), giữ nguyên trên sheet phụ.
    public List<string> Kept { get; } = new List<string>();

    public bool Changed => Names + Tables + RemovedSheets.Count > 0;
}

// File Excel mẫu kiểu cũ có sheet phụ "KhoaWord" (cột B = công thức chép số từ sheet tính) và "Bang_Ten"
// (mỗi bảng một sheet, từng ô chép lại một ô của sheet tính). Sửa mẫu phải sửa ở hai nơi nên rất khó.
// Gộp: ô / bảng đặt tên trỏ thẳng vào vùng gốc trên sheet tính, rồi bỏ các sheet phụ không còn dùng.
public static class PaSheetFold
{
    private const string RefPattern = @"(?:'(?:[^']|'')+'|[^\s!'(),=+\-*/&<>""]+)!\$?[A-Za-z]{1,3}\$?\d+";

    private static readonly Regex PlainRef = new Regex(@"^\s*(" + RefPattern + @")\s*$", RegexOptions.CultureInvariant);

    // =IF(X="","",X): chép ô, ô trống thì để trống (không hiện 0).
    private static readonly Regex BlankIfRef = new Regex(@"^\s*IF\s*\(\s*(" + RefPattern + @")\s*=\s*""""\s*,\s*""""\s*,\s*(" + RefPattern + @")\s*\)\s*$", RegexOptions.CultureInvariant | RegexOptions.IgnoreCase);

    public static bool IsHelperSheet(string name)
    {
        return name != null && (string.Equals(name, PaExcelFile.KeySheet, StringComparison.OrdinalIgnoreCase)
            || (name.StartsWith(PaExcelFile.TablePrefix, StringComparison.OrdinalIgnoreCase) && name.Length > PaExcelFile.TablePrefix.Length));
    }

    public static bool HasHelperSheets(PaWorkbook book)
    {
        return book != null && book.Sheets.Count > 1 && book.Sheets.Any(s => IsHelperSheet(s.Name));
    }

    public static PaFoldReport Fold(PaWorkbook book)
    {
        PaFoldReport report = new PaFoldReport();
        if (!HasHelperSheets(book))
        {
            return report;
        }
        // Gọi mỗi lần mở mẫu / phương án: sổ tính lỗi (vòng tham chiếu...) thì để nguyên, không chặn việc mở.
        try
        {
            XlCalc.Calculate(book);
        }
        catch (InvalidOperationException)
        {
            return report;
        }
        foreach (PaSheetName name in book.Names.Where(n => IsHelperSheet(n.Sheet)))
        {
            PaWorksheet helper = book.Sheet(name.Sheet);
            if (helper != null && PaAddress.TryParseCell(name.Cell, out int row, out int col) && TrySource(book, helper, row, col, out PaWorksheet source, out int sr, out int sc))
            {
                name.Sheet = source.Name;
                name.Cell = PaAddress.Cell(sr, sc);
                report.Names++;
            }
            else
            {
                report.Kept.Add("ô \"" + name.Name + "\"");
            }
        }
        foreach (PaSheetTable table in book.Tables.Where(t => IsHelperSheet(t.Sheet)))
        {
            if (FoldTable(book, table))
            {
                report.Tables++;
            }
            else
            {
                report.Kept.Add("bảng \"" + table.Name + "\"");
            }
        }
        RemoveUnusedHelpers(book, report);
        if (report.Changed)
        {
            try
            {
                XlCalc.Calculate(book);
            }
            catch (InvalidOperationException)
            {
            }
        }
        return report;
    }

    // Ô của sheet phụ chỉ chép một ô ở sheet tính khác (=Sheet!A1 hoặc =IF(Sheet!A1="","",Sheet!A1)).
    private static bool TrySource(PaWorkbook book, PaWorksheet helper, int row, int col, out PaWorksheet source, out int sr, out int sc)
    {
        source = null;
        sr = sc = -1;
        string formula = helper.Get(row, col)?.Formula;
        if (string.IsNullOrWhiteSpace(formula))
        {
            return false;
        }
        formula = formula.Trim().TrimStart('=');
        string reference;
        Match plain = PlainRef.Match(formula);
        if (plain.Success)
        {
            reference = plain.Groups[1].Value;
        }
        else
        {
            Match blank = BlankIfRef.Match(formula);
            if (!blank.Success || !string.Equals(blank.Groups[1].Value.Replace("$", string.Empty), blank.Groups[2].Value.Replace("$", string.Empty), StringComparison.OrdinalIgnoreCase))
            {
                return false;
            }
            reference = blank.Groups[1].Value;
        }
        List<XlToken> tokens;
        try
        {
            tokens = XlFormula.Tokenize(reference).Where(t => t.Type != XlTokenType.Space).ToList();
        }
        catch (XlFormulaException)
        {
            return false;
        }
        if (tokens.Count != 1 || tokens[0].Type != XlTokenType.Ref || tokens[0].Kind != XlRefKind.Cell || tokens[0].Broken || tokens[0].Sheet == null)
        {
            return false;
        }
        source = book.Sheet(tokens[0].Sheet);
        if (source == null || ReferenceEquals(source, helper) || IsHelperSheet(source.Name))
        {
            return false;
        }
        sr = tokens[0].R1;
        sc = tokens[0].C1;
        return true;
    }

    // Mọi ô dữ liệu của bảng chép từ cùng một sheet tính, dòng liền nhau, mỗi cột chép một cột gốc (theo thứ tự tăng):
    // chuyển bảng sang vùng đó, kèm dòng tiêu đề ngay phía trên (nếu có) và cột STT bên trái (nếu có).
    // Không thấy dòng tiêu đề thì giữ tên cột cũ (dòng 1 của sheet Bang_) để khoá [Tên.Cột] trong Word không đổi.
    private static bool FoldTable(PaWorkbook book, PaSheetTable table)
    {
        PaWorksheet helper = book.Sheet(table.Sheet);
        if (helper == null || !PaRange.TryParse(table.Range, out PaRange range))
        {
            return false;
        }
        int headerRows = Math.Max(0, Math.Min(table.HeaderRows, range.Rows));
        int firstData = range.Row1 + headerRows;
        if (firstData > range.Row2)
        {
            return false;
        }
        PaWorksheet source = null;
        int? dr = null;
        Dictionary<int, int> columnMap = new Dictionary<int, int>();
        for (int r = firstData; r <= range.Row2; r++)
        {
            for (int c = range.Col1; c <= range.Col2; c++)
            {
                PaCell cell = helper.Get(r, c);
                if (cell == null || (cell.Formula == null && (cell.Value == null || cell.Value is string s && s.Trim().Length == 0)))
                {
                    continue;
                }
                if (!TrySource(book, helper, r, c, out PaWorksheet src, out int sr, out int sc))
                {
                    return false;
                }
                if (source == null)
                {
                    source = src;
                    dr = sr - r;
                }
                if (!ReferenceEquals(source, src) || sr - r != dr || (columnMap.TryGetValue(c, out int mapped) && mapped != sc))
                {
                    return false;
                }
                columnMap[c] = sc;
            }
        }
        if (source == null)
        {
            return false;
        }
        // Thứ tự cột phải giữ nguyên; cột chen giữa ở sheet tính (vd ô gộp) cũng nằm trong vùng mới.
        List<int> ordered = columnMap.OrderBy(p => p.Key).Select(p => p.Value).ToList();
        for (int i = 1; i < ordered.Count; i++)
        {
            if (ordered[i] <= ordered[i - 1])
            {
                return false;
            }
        }
        int top = firstData + dr.Value;
        int bottom = range.Row2 + dr.Value;
        int left = ordered[0];
        int right = ordered[ordered.Count - 1];
        if (top < 0 || left < 0)
        {
            return false;
        }
        // Cột của sheet Bang_ -> cột trong vùng mới (để chuyển cột bỏ dòng và tên cột).
        Func<int, int> newOffset = c => columnMap.TryGetValue(c, out int m) ? m - left : -1;
        int header = FindHeaderRow(book, source, top, left, right);
        bool stt = header >= 0 && left > 0 && string.Equals(PaSheetDocx.Display(book, source, header, left - 1).Trim(), "STT", StringComparison.OrdinalIgnoreCase);
        int shift = stt ? 1 : 0;
        if (table.SkipColumn >= 0)
        {
            int skip = newOffset(range.Col1 + table.SkipColumn);
            table.SkipColumn = skip < 0 ? -1 : skip + shift;
        }
        table.ColumnNames = null;
        if (header < 0 && headerRows > 0)
        {
            List<string> names = Enumerable.Repeat(string.Empty, right - left + 1).ToList();
            for (int c = range.Col1; c <= range.Col2; c++)
            {
                int k = newOffset(c);
                if (k >= 0)
                {
                    names[k] = PaSheetDocx.Display(book, helper, range.Row1 + headerRows - 1, c).Trim().TrimStart('*').Trim();
                }
            }
            table.ColumnNames = names;
        }
        table.Sheet = source.Name;
        table.Range = new PaRange(header >= 0 ? header : top, left - shift, bottom, right).ToString();
        table.HeaderRows = header >= 0 ? 1 : 0;
        return true;
    }

    // Dòng tiêu đề: trong 3 dòng ngay trên khối, dòng gần nhất mà mọi cột của khối đều có chữ.
    private static int FindHeaderRow(PaWorkbook book, PaWorksheet sheet, int top, int left, int right)
    {
        for (int r = top - 1; r >= Math.Max(0, top - 3); r--)
        {
            bool all = true;
            for (int c = left; c <= right && all; c++)
            {
                PaCell cell = sheet.Get(r, c);
                all = cell != null && cell.Formula == null && cell.Value is string s && s.Trim().Length > 0
                    || sheet.MergeRanges().Any(m => m.Contains(r, c) && sheet.Get(m.Row1, m.Col1)?.Value is string t && t.Trim().Length > 0);
            }
            if (all)
            {
                return r;
            }
        }
        return -1;
    }

    // Bỏ sheet phụ không còn ô / bảng đặt tên và không bị sheet nào còn lại tham chiếu tới.
    private static void RemoveUnusedHelpers(PaWorkbook book, PaFoldReport report)
    {
        HashSet<string> removable = new HashSet<string>(
            book.Sheets.Where(s => IsHelperSheet(s.Name)
                && !book.Names.Any(n => string.Equals(n.Sheet, s.Name, StringComparison.OrdinalIgnoreCase))
                && !book.Tables.Any(t => string.Equals(t.Sheet, s.Name, StringComparison.OrdinalIgnoreCase)))
            .Select(s => s.Name), StringComparer.OrdinalIgnoreCase);
        bool changed = true;
        while (changed)
        {
            changed = false;
            foreach (string name in removable.ToList())
            {
                bool used = book.Sheets.Where(s => !removable.Contains(s.Name))
                    .SelectMany(s => s.Cells.Values)
                    .Any(c => c.Formula != null && XlFormula.UsesSheet(c.Formula, name));
                if (used)
                {
                    removable.Remove(name);
                    changed = true;
                }
            }
        }
        foreach (PaWorksheet sheet in book.Sheets.Where(s => removable.Contains(s.Name)).ToList())
        {
            PaSheetEdit.DeleteSheet(book, sheet);
            report.RemovedSheets.Add(sheet.Name);
        }
        if (report.RemovedSheets.Count > 0)
        {
            book.ActiveSheet = 0;
        }
    }
}
