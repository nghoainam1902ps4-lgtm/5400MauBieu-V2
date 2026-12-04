using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;

namespace Models.PhuongAn;

internal sealed class XlRangeVal
{
    public int Sheet;

    public int R1, C1, R2, C2;

    public int Rows => R2 - R1 + 1;

    public int Cols => C2 - C1 + 1;

    public bool IsSingle => R1 == R2 && C1 == C2;
}

internal sealed class XlArray
{
    public object[,] V;

    public int Rows => V.GetLength(0);

    public int Cols => V.GetLength(1);
}

internal sealed class XlMissing
{
    public static readonly XlMissing Instance = new XlMissing();
}

// Bộ tính sổ tính: tính lại toàn bộ, mỗi ô công thức tính một lần (nhớ kết quả), phát hiện vòng lặp.
public sealed class XlCalc
{
    private struct Ctx
    {
        public int Sheet;
        public int Row;
        public int Col;
        public bool Array;
    }

    private struct Pos
    {
        public int I;
        public int J;
    }

    private sealed class Condition
    {
        public XlRangeVal Range;
        public Func<object, bool> Match;
    }

    private const int MaxDepth = 40000;

    // Ngăn xếp (MB) ứng với MaxDepth.
    private const int FullStackMegabytes = 128;

    private const int MaxArrayCells = 2000000;

    private static int _globalStamp;

    private readonly PaWorkbook _book;

    private readonly List<PaWorksheet> _sheets;

    private readonly int _stamp;

    private readonly HashSet<int>[] _hidden;

    private readonly int[] _lastRow;

    private readonly int[] _lastCol;

    private readonly Dictionary<string, XlNode> _names = new Dictionary<string, XlNode>(StringComparer.OrdinalIgnoreCase);

    private int _depth;

    // Giới hạn độ sâu theo cỡ ngăn xếp của luồng đang tính (MaxDepth ứng với FullStackMegabytes).
    private int _maxDepth = MaxDepth;

    // Có ô chưa tính được chỉ vì quá giới hạn độ sâu (không phải vòng lặp thật).
    private bool _tooDeep;

    private static readonly CompareInfo Compare = CultureInfo.InvariantCulture.CompareInfo;

    // Ô dính vòng lặp ("Sheet!A1").
    public List<string> Cycles { get; } = new List<string>();

    private XlCalc(PaWorkbook book)
    {
        _book = book;
        _sheets = book.Sheets;
        _stamp = Interlocked.Increment(ref _globalStamp);
        _hidden = _sheets.Select(s => new HashSet<int>(s.HiddenRows)).ToArray();
        _lastRow = _sheets.Select(s => s.LastRow).ToArray();
        _lastCol = _sheets.Select(s => s.LastCol).ToArray();
    }

    // Tính lại toàn bộ sổ tính; kết quả ghi vào PaCell.Result. Chạy trên luồng riêng có ngăn xếp đủ cho chuỗi công thức
    // nối nhau. Bình thường chỉ xin 16 MB (app 32-bit: xin 128 MB liền một khối mỗi lần sửa ô dễ không được cấp khi bộ nhớ
    // đã phân mảnh); chỉ khi chuỗi công thức sâu hơn mức đó mới tính lại với 128 MB như trước.
    public static XlCalc Calculate(PaWorkbook book)
    {
        XlCalc calc = null;
        foreach (int megabytes in new[] { 16, 4, 1 })
        {
            calc = RunOnThread(book, megabytes);
            if (calc != null)
            {
                break;
            }
        }
        if (calc == null)
        {
            throw new InvalidOperationException("Lỗi khi tính bảng tính: máy không còn đủ bộ nhớ để tính.");
        }
        if (calc._tooDeep)
        {
            // Không xin được 128 MB thì giữ kết quả vừa tính: các ô quá sâu báo lỗi vòng lặp, phần còn lại vẫn đúng.
            calc = RunOnThread(book, FullStackMegabytes) ?? calc;
        }
        return calc;
    }

    // null = không tạo được luồng với ngăn xếp cỡ đó.
    private static XlCalc RunOnThread(PaWorkbook book, int megabytes)
    {
        XlCalc calc = new XlCalc(book) { _maxDepth = Math.Max(64, (int)((long)MaxDepth * megabytes / FullStackMegabytes)) };
        Exception error = null;
        Thread thread = new Thread(() =>
        {
            try
            {
                calc.Run();
            }
            catch (Exception ex)
            {
                error = ex;
            }
        }, megabytes * 1024 * 1024);
        try
        {
            thread.Start();
        }
        catch (OutOfMemoryException)
        {
            return null;
        }
        thread.Join();
        if (error != null)
        {
            throw new InvalidOperationException("Lỗi khi tính bảng tính: " + error.Message, error);
        }
        return calc;
    }

    private void Run()
    {
        for (int s = 0; s < _sheets.Count; s++)
        {
            foreach (long key in _sheets[s].Cells.Where(p => p.Value.Formula != null).Select(p => p.Key).OrderBy(k => k).ToList())
            {
                CellValue(s, PaWorksheet.Row(key), PaWorksheet.Col(key));
            }
        }
    }

    // ------------------------------------------------------------------ ô

    private object CellValue(int s, int r, int c)
    {
        PaCell cell = _sheets[s].Get(r, c);
        if (cell == null)
        {
            return null;
        }
        if (cell.Formula == null)
        {
            return cell.Value is string str && str.Length == 0 ? null : cell.Value;
        }
        if (cell.Stamp == _stamp)
        {
            return cell.Result;
        }
        if (cell.Busy || _depth > _maxDepth)
        {
            if (!cell.Busy)
            {
                _tooDeep = true;
            }
            string at = _sheets[s].Name + "!" + PaAddress.Cell(r, c);
            if (!Cycles.Contains(at))
            {
                Cycles.Add(at);
            }
            return XlError.Cycle;
        }
        cell.Busy = true;
        _depth++;
        object result;
        try
        {
            XlNode node = ParsedOf(cell);
            if (node == null)
            {
                result = XlError.Name;
            }
            else
            {
                Ctx ctx = new Ctx { Sheet = s, Row = r, Col = c };
                result = Final(Eval(node, ctx), ctx);
            }
        }
        finally
        {
            _depth--;
            cell.Busy = false;
        }
        cell.Result = result;
        cell.Stamp = _stamp;
        return result;
    }

    private static XlNode ParsedOf(PaCell cell)
    {
        if (cell.Parsed != null && ReferenceEquals(cell.ParsedText, cell.Formula))
        {
            return cell.Parsed;
        }
        cell.ParsedText = cell.Formula;
        try
        {
            cell.Parsed = XlFormula.Parse(cell.Formula);
            cell.FormulaError = null;
        }
        catch (XlFormulaException ex)
        {
            cell.Parsed = null;
            cell.FormulaError = ex.Message;
        }
        return cell.Parsed;
    }

    // Giá trị cuối cùng của ô: vùng -> giao ngầm định; ô trống được tham chiếu -> 0 (như Excel).
    private object Final(object v, Ctx ctx)
    {
        v = Scalar(v, ctx);
        if (v == null || v is XlMissing)
        {
            return 0d;
        }
        if (v is double d && (double.IsNaN(d) || double.IsInfinity(d)))
        {
            return XlError.Num;
        }
        return v;
    }

    private object Scalar(object v, Ctx ctx)
    {
        switch (v)
        {
            case XlRangeVal range:
                if (range.IsSingle)
                {
                    return CellValue(range.Sheet, range.R1, range.C1);
                }
                if (range.Cols == 1 && ctx.Row >= range.R1 && ctx.Row <= range.R2)
                {
                    return CellValue(range.Sheet, ctx.Row, range.C1);
                }
                if (range.Rows == 1 && ctx.Col >= range.C1 && ctx.Col <= range.C2)
                {
                    return CellValue(range.Sheet, range.R1, ctx.Col);
                }
                return XlError.Value;
            case XlArray array:
                return array.Rows > 0 && array.Cols > 0 ? array.V[0, 0] : XlError.Value;
            default:
                return v;
        }
    }

    private int SheetIndex(string name, int current)
    {
        if (name == null)
        {
            return current;
        }
        for (int i = 0; i < _sheets.Count; i++)
        {
            if (string.Equals(_sheets[i].Name, name, StringComparison.OrdinalIgnoreCase))
            {
                return i;
            }
        }
        return -1;
    }

    // ------------------------------------------------------------------ biểu thức

    private object Eval(XlNode node, Ctx ctx)
    {
        switch (node)
        {
            case XlConstNode k:
                return k.Value;
            case XlMissingNode _:
                return XlMissing.Instance;
            case XlRefNode r:
            {
                int s = SheetIndex(r.Sheet, ctx.Sheet);
                if (s < 0)
                {
                    return XlError.Ref;
                }
                return new XlRangeVal { Sheet = s, R1 = r.R1, C1 = r.C1, R2 = r.R2, C2 = r.C2 };
            }
            case XlNameNode n:
                return EvalName(n.Name, ctx);
            case XlUnaryNode u:
            {
                object a = Eval(u.A, ctx);
                if (ctx.Array && (a is XlRangeVal ra && !ra.IsSingle || a is XlArray))
                {
                    return Map(ToArray(a), x => UnaryScalar(u.Op, x));
                }
                return UnaryScalar(u.Op, Scalar(a, ctx));
            }
            case XlBinaryNode b:
            {
                object a = Eval(b.A, ctx);
                object c = Eval(b.B, ctx);
                if (ctx.Array && (IsMulti(a) || IsMulti(c)))
                {
                    return Elementwise(b.Op, ToArray(a), ToArray(c));
                }
                return BinaryScalar(b.Op, Scalar(a, ctx), Scalar(c, ctx));
            }
            case XlFuncNode f:
                return Call(f, ctx);
            default:
                return XlError.Value;
        }
    }

    private object EvalName(string name, Ctx ctx)
    {
        if (!_names.TryGetValue(name, out XlNode node))
        {
            node = null;
            if (_book.ExcelNames.TryGetValue(name, out string text) && !string.IsNullOrWhiteSpace(text))
            {
                try
                {
                    node = XlFormula.Parse(text.TrimStart('='));
                }
                catch (XlFormulaException)
                {
                    node = null;
                }
            }
            _names[name] = node;
        }
        if (node == null)
        {
            return XlError.Name;
        }
        return Eval(node, ctx);
    }

    private static bool IsMulti(object v) => v is XlArray || v is XlRangeVal r && !r.IsSingle;

    private XlArray ToArray(object v)
    {
        switch (v)
        {
            case XlArray a:
                return a;
            case XlRangeVal r:
            {
                int rows = r.Rows;
                int cols = r.Cols;
                if ((long)rows * cols > MaxArrayCells)
                {
                    // Cả cột/cả dòng: cắt theo vùng đang dùng của sheet.
                    rows = Math.Max(1, Math.Min(rows, _lastRow[r.Sheet] - r.R1 + 1));
                    cols = Math.Max(1, Math.Min(cols, _lastCol[r.Sheet] - r.C1 + 1));
                }
                object[,] values = new object[rows, cols];
                for (int i = 0; i < rows; i++)
                {
                    for (int j = 0; j < cols; j++)
                    {
                        values[i, j] = CellValue(r.Sheet, r.R1 + i, r.C1 + j);
                    }
                }
                return new XlArray { V = values };
            }
            default:
                return new XlArray { V = new object[1, 1] { { v is XlMissing ? null : v } } };
        }
    }

    private static XlArray Map(XlArray a, Func<object, object> f)
    {
        object[,] v = new object[a.Rows, a.Cols];
        for (int i = 0; i < a.Rows; i++)
        {
            for (int j = 0; j < a.Cols; j++)
            {
                v[i, j] = f(a.V[i, j]);
            }
        }
        return new XlArray { V = v };
    }

    private static XlArray Elementwise(string op, XlArray a, XlArray b)
    {
        int rows = Math.Max(a.Rows, b.Rows);
        int cols = Math.Max(a.Cols, b.Cols);
        object[,] v = new object[rows, cols];
        for (int i = 0; i < rows; i++)
        {
            for (int j = 0; j < cols; j++)
            {
                object x = Pick(a, i, j);
                object y = Pick(b, i, j);
                v[i, j] = BinaryScalar(op, x, y);
            }
        }
        return new XlArray { V = v };
    }

    // Phát rộng như Excel: mảng 1 dòng/1 cột lặp lại; ngoài kích thước -> #N/A.
    private static object Pick(XlArray a, int i, int j)
    {
        int ii = a.Rows == 1 ? 0 : i;
        int jj = a.Cols == 1 ? 0 : j;
        return ii < a.Rows && jj < a.Cols ? a.V[ii, jj] : XlError.NA;
    }

    private static object UnaryScalar(char op, object a)
    {
        if (a is XlError)
        {
            return a;
        }
        object n = ToNumber(a);
        if (n is XlError)
        {
            return n;
        }
        double d = (double)n;
        return op == '%' ? d / 100 : -d;
    }

    private static object BinaryScalar(string op, object a, object b)
    {
        if (a is XlMissing)
        {
            a = null;
        }
        if (b is XlMissing)
        {
            b = null;
        }
        if (a is XlError)
        {
            return a;
        }
        if (b is XlError)
        {
            return b;
        }
        switch (op)
        {
            case "&":
                return ToText(a) + ToText(b);
            case "=":
                return CompareValues(a, b) == 0;
            case "<>":
                return CompareValues(a, b) != 0;
            case "<":
                return CompareValues(a, b) < 0;
            case ">":
                return CompareValues(a, b) > 0;
            case "<=":
                return CompareValues(a, b) <= 0;
            case ">=":
                return CompareValues(a, b) >= 0;
        }
        object na = ToNumber(a);
        if (na is XlError)
        {
            return na;
        }
        object nb = ToNumber(b);
        if (nb is XlError)
        {
            return nb;
        }
        double x = (double)na;
        double y = (double)nb;
        switch (op)
        {
            case "+":
                return x + y;
            case "-":
                return x - y;
            case "*":
                return x * y;
            case "/":
                return y == 0 ? XlError.Div0 : (object)(x / y);
            case "^":
            {
                if (x == 0 && y == 0)
                {
                    return XlError.Num;
                }
                double p = Math.Pow(x, y);
                return double.IsNaN(p) || double.IsInfinity(p) ? XlError.Num : (object)p;
            }
        }
        return XlError.Value;
    }

    // ------------------------------------------------------------------ ép kiểu

    private static readonly NumberFormatInfo Invariant = CultureInfo.InvariantCulture.NumberFormat;

    // double hoặc XlError.
    internal static object ToNumber(object v)
    {
        switch (v)
        {
            case null:
            case XlMissing _:
                return 0d;
            case double d:
                return d;
            case bool b:
                return b ? 1d : 0d;
            case XlError e:
                return e;
            case string s:
                return ParseNumberText(s, out double parsed) ? parsed : (object)XlError.Value;
            default:
                return XlError.Value;
        }
    }

    // Chuỗi -> số như Excel máy kiểu Việt: "1500000", "1.500.000", "1,5", "12%", "1.5" (kiểu Anh), ngày "25/07/2027".
    public static bool ParseNumberText(string text, out double value)
    {
        value = 0;
        string s = (text ?? string.Empty).Trim();
        if (s.Length == 0)
        {
            return false;
        }
        bool percent = s.EndsWith("%", StringComparison.Ordinal);
        if (percent)
        {
            s = s.Substring(0, s.Length - 1).Trim();
        }
        bool negative = false;
        if (s.StartsWith("(", StringComparison.Ordinal) && s.EndsWith(")", StringComparison.Ordinal))
        {
            negative = true;
            s = s.Substring(1, s.Length - 2).Trim();
        }
        if (s.Length == 0)
        {
            return false;
        }
        if (s.IndexOf('/') > 0 && !percent && TryParseDate(s, out value))
        {
            return true;
        }
        string normalized = NormalizeNumber(s);
        if (normalized == null || !double.TryParse(normalized, NumberStyles.AllowLeadingSign | NumberStyles.AllowDecimalPoint | NumberStyles.AllowExponent, Invariant, out value))
        {
            return false;
        }
        if (negative)
        {
            value = -value;
        }
        if (percent)
        {
            value /= 100;
        }
        return true;
    }

    // Bỏ phân cách nghìn, đổi dấu thập phân về '.'; null nếu không giống số.
    private static string NormalizeNumber(string s)
    {
        s = s.Replace(" ", string.Empty).Replace(" ", string.Empty);
        int dots = s.Count(ch => ch == '.');
        int commas = s.Count(ch => ch == ',');
        if (dots > 0 && commas > 0)
        {
            // Dấu đứng sau cùng là dấu thập phân.
            return s.LastIndexOf(',') > s.LastIndexOf('.') ? s.Replace(".", string.Empty).Replace(',', '.') : s.Replace(",", string.Empty);
        }
        if (commas > 1)
        {
            return GroupsOk(s, ',') ? s.Replace(",", string.Empty) : null;
        }
        if (dots > 1)
        {
            return GroupsOk(s, '.') ? s.Replace(".", string.Empty) : null;
        }
        if (commas == 1)
        {
            // Một dấu phẩy: kiểu Việt là thập phân.
            return s.Replace(',', '.');
        }
        if (dots == 1)
        {
            // Một dấu chấm và đúng 3 chữ số phía sau ("1.500") -> phân cách nghìn kiểu Việt; còn lại là thập phân.
            int i = s.IndexOf('.');
            string after = s.Substring(i + 1);
            string before = s.Substring(0, i).TrimStart('-', '+');
            if (after.Length == 3 && after.All(char.IsDigit) && before.Length > 0 && before.Length <= 3 && before.All(char.IsDigit) && before != "0")
            {
                return s.Replace(".", string.Empty);
            }
        }
        return s;
    }

    private static bool GroupsOk(string s, char sep)
    {
        string[] parts = s.TrimStart('-', '+').Split(sep);
        return parts[0].Length >= 1 && parts[0].Length <= 3 && parts.Skip(1).All(p => p.Length == 3 && p.All(char.IsDigit));
    }

    public static bool TryParseDate(string s, out double serial)
    {
        serial = 0;
        string[] formats = { "d/M/yyyy", "d/M/yy", "d/M/yyyy H:mm", "d/M/yyyy H:mm:ss", "d-M-yyyy", "yyyy-M-d" };
        if (DateTime.TryParseExact(s.Trim(), formats, CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime date))
        {
            serial = date.ToOADate();
            return true;
        }
        return false;
    }

    internal static string ToText(object v)
    {
        switch (v)
        {
            case null:
            case XlMissing _:
                return string.Empty;
            case double d:
                return XlFormat.Text(d);
            case bool b:
                return b ? "TRUE" : "FALSE";
            case XlError e:
                return e.Text;
            default:
                return Convert.ToString(v, CultureInfo.InvariantCulture);
        }
    }

    // bool hoặc XlError.
    private static object ToBool(object v)
    {
        switch (v)
        {
            case null:
            case XlMissing _:
                return false;
            case bool b:
                return b;
            case double d:
                return d != 0;
            case XlError e:
                return e;
            case string s:
                if (string.Equals(s, "TRUE", StringComparison.OrdinalIgnoreCase))
                {
                    return true;
                }
                if (string.Equals(s, "FALSE", StringComparison.OrdinalIgnoreCase))
                {
                    return false;
                }
                return XlError.Value;
            default:
                return XlError.Value;
        }
    }

    private static int Rank(object v) => v is double ? 0 : v is string ? 1 : v is bool ? 2 : 3;

    // So sánh như Excel: số < chữ < đúng/sai; chữ không phân biệt hoa thường; số so ở 15 chữ số có nghĩa.
    internal static int CompareValues(object a, object b)
    {
        if (a == null && b == null)
        {
            return 0;
        }
        if (a == null)
        {
            a = b is string ? string.Empty : b is bool ? (object)false : 0d;
        }
        if (b == null)
        {
            b = a is string ? string.Empty : a is bool ? (object)false : 0d;
        }
        int ra = Rank(a);
        int rb = Rank(b);
        if (ra != rb)
        {
            return ra.CompareTo(rb);
        }
        switch (a)
        {
            case double x:
                return XlFormat.ToDecimal(x).CompareTo(XlFormat.ToDecimal((double)b));
            case string s:
                return Math.Sign(Compare.Compare(s, (string)b, CompareOptions.IgnoreCase));
            case bool p:
                return p.CompareTo((bool)b);
        }
        return 0;
    }

    // ------------------------------------------------------------------ duyệt vùng

    private bool IsHidden(int sheet, int row) => _hidden[sheet].Count > 0 && _hidden[sheet].Contains(row);

    // Giá trị các ô có dữ liệu trong vùng, theo thứ tự dòng rồi cột.
    private IEnumerable<object> RangeValues(XlRangeVal r, bool skipHidden = false, bool skipSubtotals = false)
    {
        PaWorksheet sheet = _sheets[r.Sheet];
        int r2 = Math.Min(r.R2, _lastRow[r.Sheet]);
        int c2 = Math.Min(r.C2, _lastCol[r.Sheet]);
        if (r2 < r.R1 || c2 < r.C1)
        {
            yield break;
        }
        long area = (long)(r2 - r.R1 + 1) * (c2 - r.C1 + 1);
        IEnumerable<long> keys;
        if (area <= Math.Max(4096, sheet.Cells.Count * 2L))
        {
            keys = Coordinates(r.R1, r.C1, r2, c2);
        }
        else
        {
            keys = sheet.Cells.Keys.Where(k => r.R1 <= PaWorksheet.Row(k) && PaWorksheet.Row(k) <= r2 && r.C1 <= PaWorksheet.Col(k) && PaWorksheet.Col(k) <= c2).OrderBy(k => k).ToList();
        }
        foreach (long key in keys)
        {
            if (!sheet.Cells.TryGetValue(key, out PaCell cell))
            {
                continue;
            }
            int row = PaWorksheet.Row(key);
            if (skipHidden && IsHidden(r.Sheet, row))
            {
                continue;
            }
            if (skipSubtotals && cell.Formula != null && IsSubtotalFormula(cell.Formula))
            {
                continue;
            }
            yield return CellValue(r.Sheet, row, PaWorksheet.Col(key));
        }
    }

    private static IEnumerable<long> Coordinates(int r1, int c1, int r2, int c2)
    {
        for (int row = r1; row <= r2; row++)
        {
            for (int col = c1; col <= c2; col++)
            {
                yield return PaWorksheet.Key(row, col);
            }
        }
    }

    private static bool IsSubtotalFormula(string formula)
    {
        string upper = formula.ToUpperInvariant();
        return upper.Contains("SUBTOTAL(") || upper.Contains("AGGREGATE(");
    }

    private sealed class NumberSet
    {
        public readonly List<double> Values = new List<double>();
        public XlError Error;
        public int CountA;
    }

    // Gom số từ các đối số như SUM/AVERAGE: trong vùng chỉ lấy ô số; đối số trực tiếp được ép kiểu.
    private NumberSet Numbers(XlNode[] args, int from, Ctx ctx, bool ignoreErrors = false, bool skipHidden = false, bool skipSubtotals = false, bool directTextIsError = true)
    {
        NumberSet set = new NumberSet();
        for (int i = from; i < args.Length; i++)
        {
            object v = Eval(args[i], ctx);
            if (v is XlRangeVal range)
            {
                foreach (object item in RangeValues(range, skipHidden, skipSubtotals))
                {
                    if (item == null)
                    {
                        continue;
                    }
                    set.CountA++;
                    if (item is double d)
                    {
                        set.Values.Add(d);
                    }
                    else if (item is XlError e && !ignoreErrors && set.Error == null)
                    {
                        set.Error = e;
                    }
                }
                continue;
            }
            if (v is XlArray array)
            {
                foreach (object item in array.V)
                {
                    if (item is double d)
                    {
                        set.Values.Add(d);
                        set.CountA++;
                    }
                    else if (item is XlError e && !ignoreErrors && set.Error == null)
                    {
                        set.Error = e;
                    }
                    else if (item != null)
                    {
                        set.CountA++;
                    }
                }
                continue;
            }
            if (v is XlMissing)
            {
                continue;
            }
            set.CountA++;
            if (v is XlError err)
            {
                if (!ignoreErrors && set.Error == null)
                {
                    set.Error = err;
                }
                continue;
            }
            object n = ToNumber(v);
            if (n is double nd)
            {
                set.Values.Add(nd);
            }
            else if (directTextIsError && set.Error == null)
            {
                set.Error = (XlError)n;
            }
        }
        return set;
    }

    // ------------------------------------------------------------------ hàm

    private object Arg(XlFuncNode f, int i, Ctx ctx)
    {
        if (i >= f.Args.Length)
        {
            return XlMissing.Instance;
        }
        return Scalar(Eval(f.Args[i], ctx), ctx);
    }

    private bool Has(XlFuncNode f, int i) => i < f.Args.Length && !(f.Args[i] is XlMissingNode);

    // Đối số số; err != null nếu lỗi.
    private double Num(XlFuncNode f, int i, Ctx ctx, out XlError err, double def = 0)
    {
        err = null;
        if (!Has(f, i))
        {
            return def;
        }
        object v = ToNumber(Arg(f, i, ctx));
        if (v is XlError e)
        {
            err = e;
            return 0;
        }
        return (double)v;
    }

    private string Str(XlFuncNode f, int i, Ctx ctx, out XlError err)
    {
        err = null;
        object v = Arg(f, i, ctx);
        if (v is XlError e)
        {
            err = e;
            return null;
        }
        return ToText(v);
    }

    private XlRangeVal RangeArg(XlFuncNode f, int i, Ctx ctx)
    {
        return i < f.Args.Length ? Eval(f.Args[i], ctx) as XlRangeVal : null;
    }

    private static readonly HashSet<string> Known = new HashSet<string>(StringComparer.Ordinal)
    {
        "SUM", "AVERAGE", "MIN", "MAX", "COUNT", "COUNTA", "COUNTBLANK", "PRODUCT", "LARGE", "SMALL", "MEDIAN",
        "SUMIF", "SUMIFS", "COUNTIF", "COUNTIFS", "AVERAGEIF", "AVERAGEIFS", "SUMPRODUCT", "SUBTOTAL", "AGGREGATE",
        "ROUND", "ROUNDUP", "ROUNDDOWN", "INT", "TRUNC", "ABS", "MOD", "POWER", "SQRT", "EXP", "LN", "LOG", "LOG10", "PI", "SIGN",
        "CEILING", "CEILING.MATH", "FLOOR", "FLOOR.MATH", "MROUND",
        "IF", "IFS", "IFERROR", "IFNA", "AND", "OR", "NOT", "XOR", "TRUE", "FALSE", "CHOOSE",
        "LEFT", "RIGHT", "MID", "LEN", "TRIM", "UPPER", "LOWER", "PROPER", "CONCATENATE", "CONCAT", "TEXTJOIN", "TEXT", "VALUE",
        "SUBSTITUTE", "REPLACE", "REPT", "FIND", "SEARCH", "EXACT", "T", "N",
        "ISNUMBER", "ISTEXT", "ISBLANK", "ISERROR", "ISERR", "ISNA", "ISLOGICAL", "ISNONTEXT", "NA",
        "DATE", "YEAR", "MONTH", "DAY", "TODAY", "NOW", "EDATE", "EOMONTH", "DAYS", "DATEDIF", "WEEKDAY",
        "VLOOKUP", "HLOOKUP", "INDEX", "MATCH", "ROW", "COLUMN", "ROWS", "COLUMNS",
        "PMT", "IPMT", "PPMT", "PV", "FV", "NPER", "NPV", "IRR", "RATE"
    };

    public static IEnumerable<string> SupportedFunctions => Known.OrderBy(q => q);

    private object Call(XlFuncNode f, Ctx ctx)
    {
        XlError err;
        switch (f.Name)
        {
            // ---------------------------------------------------- gom số
            case "SUM":
            {
                NumberSet set = Numbers(f.Args, 0, ctx);
                return set.Error ?? (object)set.Values.Sum();
            }
            case "AVERAGE":
            {
                NumberSet set = Numbers(f.Args, 0, ctx);
                return set.Error ?? (set.Values.Count == 0 ? XlError.Div0 : (object)set.Values.Average());
            }
            case "MIN":
            {
                NumberSet set = Numbers(f.Args, 0, ctx);
                return set.Error ?? (object)(set.Values.Count == 0 ? 0 : set.Values.Min());
            }
            case "MAX":
            {
                NumberSet set = Numbers(f.Args, 0, ctx);
                return set.Error ?? (object)(set.Values.Count == 0 ? 0 : set.Values.Max());
            }
            case "PRODUCT":
            {
                NumberSet set = Numbers(f.Args, 0, ctx);
                return set.Error ?? (object)(set.Values.Count == 0 ? 0 : set.Values.Aggregate(1d, (a, b) => a * b));
            }
            case "MEDIAN":
            {
                NumberSet set = Numbers(f.Args, 0, ctx);
                return set.Error ?? (set.Values.Count == 0 ? XlError.Num : (object)Median(set.Values));
            }
            case "COUNT":
            {
                NumberSet set = Numbers(f.Args, 0, ctx, ignoreErrors: true, directTextIsError: false);
                return (double)set.Values.Count;
            }
            case "COUNTA":
            {
                NumberSet set = Numbers(f.Args, 0, ctx, ignoreErrors: true, directTextIsError: false);
                return (double)set.CountA;
            }
            case "COUNTBLANK":
            {
                XlRangeVal r = RangeArg(f, 0, ctx);
                if (r == null)
                {
                    return XlError.Value;
                }
                long filled = RangeValues(r).Count(v => v != null && !(v is string s && s.Length == 0));
                return (double)((long)r.Rows * r.Cols - filled);
            }
            case "LARGE":
            case "SMALL":
            {
                NumberSet set = Numbers(new[] { f.Args[0] }, 0, ctx);
                double k = Num(f, 1, ctx, out err);
                if (set.Error != null || err != null)
                {
                    return set.Error ?? err;
                }
                return KthValue(set.Values, k, f.Name == "LARGE");
            }
            case "SUBTOTAL":
            {
                double fn = Num(f, 0, ctx, out err);
                if (err != null)
                {
                    return err;
                }
                int code = (int)fn;
                bool skipHidden = code > 100;
                return Aggregate(code % 100, f.Args, 1, ctx, false, skipHidden, true);
            }
            case "AGGREGATE":
            {
                double fn = Num(f, 0, ctx, out err);
                if (err != null)
                {
                    return err;
                }
                double option = Num(f, 1, ctx, out err);
                if (err != null)
                {
                    return err;
                }
                int opt = (int)option;
                bool ignoreHidden = opt == 1 || opt == 3 || opt == 5 || opt == 7;
                bool ignoreErrors = opt == 2 || opt == 3 || opt == 6 || opt == 7;
                bool ignoreNested = opt >= 0 && opt <= 3;
                return Aggregate((int)fn, f.Args, 2, ctx, ignoreErrors, ignoreHidden, ignoreNested);
            }
            case "SUMIF":
            case "AVERAGEIF":
            {
                XlRangeVal range = RangeArg(f, 0, ctx);
                if (range == null)
                {
                    return XlError.Value;
                }
                Func<object, bool> match = Criteria(Arg(f, 1, ctx));
                XlRangeVal sum = Has(f, 2) ? RangeArg(f, 2, ctx) : range;
                if (sum == null)
                {
                    return XlError.Value;
                }
                List<double> values = new List<double>();
                foreach (Pos pos in Matches(range, match))
                {
                    object v = CellValue(sum.Sheet, sum.R1 + pos.I, sum.C1 + pos.J);
                    if (v is XlError e)
                    {
                        return e;
                    }
                    if (v is double d)
                    {
                        values.Add(d);
                    }
                }
                if (f.Name == "SUMIF")
                {
                    return values.Sum();
                }
                return values.Count == 0 ? XlError.Div0 : (object)values.Average();
            }
            case "COUNTIF":
            {
                XlRangeVal range = RangeArg(f, 0, ctx);
                if (range == null)
                {
                    return XlError.Value;
                }
                return (double)Matches(range, Criteria(Arg(f, 1, ctx))).Count();
            }
            case "SUMIFS":
            case "AVERAGEIFS":
            case "COUNTIFS":
            {
                int first = f.Name == "COUNTIFS" ? 0 : 1;
                XlRangeVal target = f.Name == "COUNTIFS" ? null : RangeArg(f, 0, ctx);
                if (f.Name != "COUNTIFS" && target == null || (f.Args.Length - first) % 2 != 0 || f.Args.Length - first < 2)
                {
                    return XlError.Value;
                }
                List<Condition> conditions = new List<Condition>();
                for (int i = first; i + 1 < f.Args.Length; i += 2)
                {
                    XlRangeVal r = RangeArg(f, i, ctx);
                    if (r == null)
                    {
                        return XlError.Value;
                    }
                    conditions.Add(new Condition { Range = r, Match = Criteria(Arg(f, i + 1, ctx)) });
                }
                XlRangeVal shape = target ?? conditions[0].Range;
                int rows = Math.Min(shape.Rows, Math.Max(0, _lastRow[shape.Sheet] - shape.R1 + 1));
                int cols = Math.Min(shape.Cols, Math.Max(0, _lastCol[shape.Sheet] - shape.C1 + 1));
                if (conditions.Any(c => c.Range.Rows != shape.Rows || c.Range.Cols != shape.Cols))
                {
                    return XlError.Value;
                }
                // Ô trống trong vùng vẫn có thể khớp điều kiện "" -> duyệt theo toạ độ (giới hạn vùng đang dùng).
                rows = Math.Max(rows, conditions.Max(c => Math.Min(c.Range.Rows, Math.Max(0, _lastRow[c.Range.Sheet] - c.Range.R1 + 1))));
                cols = Math.Max(cols, conditions.Max(c => Math.Min(c.Range.Cols, Math.Max(0, _lastCol[c.Range.Sheet] - c.Range.C1 + 1))));
                List<double> values = new List<double>();
                double count = 0;
                for (int i = 0; i < rows; i++)
                {
                    for (int j = 0; j < cols; j++)
                    {
                        bool all = true;
                        foreach (Condition c in conditions)
                        {
                            if (!c.Match(CellValue(c.Range.Sheet, c.Range.R1 + i, c.Range.C1 + j)))
                            {
                                all = false;
                                break;
                            }
                        }
                        if (!all)
                        {
                            continue;
                        }
                        count++;
                        if (target != null)
                        {
                            object v = CellValue(target.Sheet, target.R1 + i, target.C1 + j);
                            if (v is XlError e)
                            {
                                return e;
                            }
                            if (v is double d)
                            {
                                values.Add(d);
                            }
                        }
                    }
                }
                if (f.Name == "COUNTIFS")
                {
                    return count;
                }
                if (f.Name == "SUMIFS")
                {
                    return values.Sum();
                }
                return values.Count == 0 ? XlError.Div0 : (object)values.Average();
            }
            case "SUMPRODUCT":
            {
                if (f.Args.Length == 0)
                {
                    return XlError.Value;
                }
                Ctx arrayCtx = ctx;
                arrayCtx.Array = true;
                List<XlArray> arrays = f.Args.Select(a => ToArray(Eval(a, arrayCtx))).ToList();
                int rows = arrays[0].Rows;
                int cols = arrays[0].Cols;
                if (arrays.Any(a => a.Rows != rows || a.Cols != cols))
                {
                    return XlError.Value;
                }
                double total = 0;
                for (int i = 0; i < rows; i++)
                {
                    for (int j = 0; j < cols; j++)
                    {
                        double product = 1;
                        foreach (XlArray a in arrays)
                        {
                            object v = a.V[i, j];
                            if (v is XlError e)
                            {
                                return e;
                            }
                            product *= v is double d ? d : v is bool b && arrays.Count == 1 ? (b ? 1 : 0) : 0;
                        }
                        total += product;
                    }
                }
                return total;
            }

            // ---------------------------------------------------- toán
            case "ROUND":
            case "ROUNDUP":
            case "ROUNDDOWN":
            {
                double x = Num(f, 0, ctx, out err);
                if (err != null)
                {
                    return err;
                }
                double digits = Num(f, 1, ctx, out err);
                if (err != null)
                {
                    return err;
                }
                return RoundExcel(x, (int)Math.Truncate(digits), f.Name == "ROUND" ? 0 : f.Name == "ROUNDUP" ? 1 : -1);
            }
            case "INT":
            {
                double x = Num(f, 0, ctx, out err);
                return err ?? (object)Math.Floor(x);
            }
            case "TRUNC":
            {
                double x = Num(f, 0, ctx, out err);
                if (err != null)
                {
                    return err;
                }
                double digits = Num(f, 1, ctx, out err);
                return err ?? RoundExcel(x, (int)digits, -1);
            }
            case "ABS":
            {
                double x = Num(f, 0, ctx, out err);
                return err ?? (object)Math.Abs(x);
            }
            case "SIGN":
            {
                double x = Num(f, 0, ctx, out err);
                return err ?? (object)(double)Math.Sign(x);
            }
            case "MOD":
            {
                double x = Num(f, 0, ctx, out err);
                if (err != null)
                {
                    return err;
                }
                double y = Num(f, 1, ctx, out err);
                if (err != null)
                {
                    return err;
                }
                if (y == 0)
                {
                    return XlError.Div0;
                }
                return x - y * Math.Floor(x / y);
            }
            case "POWER":
            {
                double x = Num(f, 0, ctx, out err);
                if (err != null)
                {
                    return err;
                }
                double y = Num(f, 1, ctx, out err);
                return err ?? BinaryScalar("^", x, y);
            }
            case "SQRT":
            {
                double x = Num(f, 0, ctx, out err);
                return err ?? (x < 0 ? XlError.Num : (object)Math.Sqrt(x));
            }
            case "EXP":
            {
                double x = Num(f, 0, ctx, out err);
                return err ?? (object)Math.Exp(x);
            }
            case "LN":
            {
                double x = Num(f, 0, ctx, out err);
                return err ?? (x <= 0 ? XlError.Num : (object)Math.Log(x));
            }
            case "LOG10":
            {
                double x = Num(f, 0, ctx, out err);
                return err ?? (x <= 0 ? XlError.Num : (object)Math.Log10(x));
            }
            case "LOG":
            {
                double x = Num(f, 0, ctx, out err);
                if (err != null)
                {
                    return err;
                }
                double b = Num(f, 1, ctx, out err, 10);
                return err ?? (x <= 0 || b <= 0 || b == 1 ? XlError.Num : (object)(Math.Log(x) / Math.Log(b)));
            }
            case "PI":
                return Math.PI;
            case "CEILING":
            case "CEILING.MATH":
            case "FLOOR":
            case "FLOOR.MATH":
            case "MROUND":
            {
                double x = Num(f, 0, ctx, out err);
                if (err != null)
                {
                    return err;
                }
                double sig = Num(f, 1, ctx, out err, x < 0 && f.Name.EndsWith(".MATH", StringComparison.Ordinal) ? -1 : 1);
                if (err != null)
                {
                    return err;
                }
                if (sig == 0)
                {
                    return f.Name == "FLOOR" ? XlError.Div0 : (object)0d;
                }
                if (f.Name == "MROUND")
                {
                    if (x * sig < 0)
                    {
                        return XlError.Num;
                    }
                    return (double)(Math.Round(XlFormat.ToDecimal(x / sig), 0, MidpointRounding.AwayFromZero) * XlFormat.ToDecimal(sig));
                }
                sig = Math.Abs(sig);
                double q = (double)XlFormat.ToDecimal(x / sig);
                bool up = f.Name.StartsWith("CEILING", StringComparison.Ordinal);
                // Số âm: CEILING làm tròn về 0, FLOOR làm tròn xa 0 (như Excel mặc định).
                double n = up ? (x >= 0 ? Math.Ceiling(q) : -Math.Floor(-q)) : (x >= 0 ? Math.Floor(q) : -Math.Ceiling(-q));
                return n * sig;
            }

            // ---------------------------------------------------- logic
            case "IF":
            {
                object cond = ToBool(Arg(f, 0, ctx));
                if (cond is XlError e)
                {
                    return e;
                }
                if ((bool)cond)
                {
                    return Has(f, 1) ? Eval(f.Args[1], ctx) : (f.Args.Length > 1 ? 0d : (object)true);
                }
                if (f.Args.Length < 3)
                {
                    return false;
                }
                return Has(f, 2) ? Eval(f.Args[2], ctx) : 0d;
            }
            case "IFS":
            {
                for (int i = 0; i + 1 < f.Args.Length; i += 2)
                {
                    object cond = ToBool(Arg(f, i, ctx));
                    if (cond is XlError e)
                    {
                        return e;
                    }
                    if ((bool)cond)
                    {
                        return Eval(f.Args[i + 1], ctx);
                    }
                }
                return XlError.NA;
            }
            case "IFERROR":
            case "IFNA":
            {
                object v = Arg(f, 0, ctx);
                bool replace = f.Name == "IFERROR" ? v is XlError : v == XlError.NA;
                if (replace)
                {
                    return Has(f, 1) ? Eval(f.Args[1], ctx) : 0d;
                }
                return v;
            }
            case "AND":
            case "OR":
            case "XOR":
            {
                bool? result = null;
                int trues = 0;
                foreach (XlNode node in f.Args)
                {
                    object v = Eval(node, ctx);
                    IEnumerable<object> items = v is XlRangeVal r ? RangeValues(r).Where(x => x is double || x is bool || x is XlError) : v is XlArray a ? a.V.Cast<object>() : new[] { v };
                    foreach (object item in items)
                    {
                        if (item == null || item is XlMissing)
                        {
                            continue;
                        }
                        object b = ToBool(item);
                        if (b is XlError e)
                        {
                            return e;
                        }
                        bool value = (bool)b;
                        if (value)
                        {
                            trues++;
                        }
                        result = f.Name == "AND" ? (result ?? true) && value : (result ?? false) || value;
                    }
                }
                if (result == null)
                {
                    return XlError.Value;
                }
                return f.Name == "XOR" ? trues % 2 == 1 : result.Value;
            }
            case "NOT":
            {
                object b = ToBool(Arg(f, 0, ctx));
                return b is XlError ? b : !(bool)b;
            }
            case "TRUE":
                return true;
            case "FALSE":
                return false;
            case "CHOOSE":
            {
                double index = Num(f, 0, ctx, out err);
                if (err != null)
                {
                    return err;
                }
                int k = (int)Math.Truncate(index);
                if (k < 1 || k >= f.Args.Length)
                {
                    return XlError.Value;
                }
                return Eval(f.Args[k], ctx);
            }

            // ---------------------------------------------------- chữ
            case "LEFT":
            case "RIGHT":
            {
                string s = Str(f, 0, ctx, out err);
                if (err != null)
                {
                    return err;
                }
                double n = Num(f, 1, ctx, out err, 1);
                if (err != null)
                {
                    return err;
                }
                if (n < 0)
                {
                    return XlError.Value;
                }
                int k = (int)Math.Min(s.Length, Math.Truncate(n));
                return f.Name == "LEFT" ? s.Substring(0, k) : s.Substring(s.Length - k);
            }
            case "MID":
            {
                string s = Str(f, 0, ctx, out err);
                if (err != null)
                {
                    return err;
                }
                double start = Num(f, 1, ctx, out err);
                if (err != null)
                {
                    return err;
                }
                double count = Num(f, 2, ctx, out err);
                if (err != null)
                {
                    return err;
                }
                if (start < 1 || count < 0)
                {
                    return XlError.Value;
                }
                int st = (int)start - 1;
                if (st >= s.Length)
                {
                    return string.Empty;
                }
                return s.Substring(st, (int)Math.Min(s.Length - st, Math.Truncate(count)));
            }
            case "LEN":
            {
                string s = Str(f, 0, ctx, out err);
                return err ?? (object)(double)s.Length;
            }
            case "TRIM":
            {
                string s = Str(f, 0, ctx, out err);
                return err ?? (object)Regex.Replace(s.Trim(' '), " {2,}", " ");
            }
            case "UPPER":
            {
                string s = Str(f, 0, ctx, out err);
                return err ?? (object)s.ToUpper(CultureInfo.InvariantCulture);
            }
            case "LOWER":
            {
                string s = Str(f, 0, ctx, out err);
                return err ?? (object)s.ToLower(CultureInfo.InvariantCulture);
            }
            case "PROPER":
            {
                string s = Str(f, 0, ctx, out err);
                if (err != null)
                {
                    return err;
                }
                StringBuilder sb = new StringBuilder(s.Length);
                bool start = true;
                foreach (char ch in s)
                {
                    sb.Append(start ? char.ToUpperInvariant(ch) : char.ToLowerInvariant(ch));
                    start = !char.IsLetter(ch);
                }
                return sb.ToString();
            }
            case "CONCATENATE":
            case "CONCAT":
            {
                StringBuilder sb = new StringBuilder();
                foreach (XlNode node in f.Args)
                {
                    object v = Eval(node, ctx);
                    IEnumerable<object> items = f.Name == "CONCAT" && v is XlRangeVal r ? RangeValues(r) : new[] { Scalar(v, ctx) };
                    foreach (object item in items)
                    {
                        if (item is XlError e)
                        {
                            return e;
                        }
                        sb.Append(ToText(item));
                    }
                }
                return sb.ToString();
            }
            case "TEXTJOIN":
            {
                string sep = Str(f, 0, ctx, out err);
                if (err != null)
                {
                    return err;
                }
                object ignore = ToBool(Arg(f, 1, ctx));
                if (ignore is XlError ie)
                {
                    return ie;
                }
                List<string> parts = new List<string>();
                for (int i = 2; i < f.Args.Length; i++)
                {
                    object v = Eval(f.Args[i], ctx);
                    IEnumerable<object> items = v is XlRangeVal r ? Enumerable.Range(0, r.Rows).SelectMany(a => Enumerable.Range(0, r.Cols).Select(b => CellValue(r.Sheet, r.R1 + a, r.C1 + b))) : new[] { Scalar(v, ctx) };
                    foreach (object item in items)
                    {
                        if (item is XlError e)
                        {
                            return e;
                        }
                        string text = ToText(item);
                        if (text.Length > 0 || !(bool)ignore)
                        {
                            parts.Add(text);
                        }
                    }
                }
                return string.Join(sep, parts);
            }
            case "TEXT":
            {
                object v = Arg(f, 0, ctx);
                if (v is XlError e)
                {
                    return e;
                }
                string code = Str(f, 1, ctx, out err);
                if (err != null)
                {
                    return err;
                }
                if (v is string s)
                {
                    if (!ParseNumberText(s, out double parsed))
                    {
                        return s;
                    }
                    v = parsed;
                }
                object n = ToNumber(v);
                if (n is XlError ne)
                {
                    return ne;
                }
                return XlFormat.Format((double)n, XlFormat.NormalizeTextCode(code));
            }
            case "VALUE":
            {
                object v = Arg(f, 0, ctx);
                if (v is XlError || v is double)
                {
                    return v;
                }
                if (v is string s)
                {
                    return ParseNumberText(s, out double d) ? d : (object)XlError.Value;
                }
                return v == null || v is XlMissing ? 0d : (object)XlError.Value;
            }
            case "SUBSTITUTE":
            {
                string s = Str(f, 0, ctx, out err);
                if (err != null)
                {
                    return err;
                }
                string oldText = Str(f, 1, ctx, out err);
                if (err != null)
                {
                    return err;
                }
                string newText = Str(f, 2, ctx, out err);
                if (err != null)
                {
                    return err;
                }
                if (oldText.Length == 0)
                {
                    return s;
                }
                if (!Has(f, 3))
                {
                    return s.Replace(oldText, newText);
                }
                double nth = Num(f, 3, ctx, out err);
                if (err != null)
                {
                    return err;
                }
                int index = -1;
                for (int k = 0; k < (int)nth; k++)
                {
                    index = s.IndexOf(oldText, index + 1, StringComparison.Ordinal);
                    if (index < 0)
                    {
                        return s;
                    }
                }
                return s.Substring(0, index) + newText + s.Substring(index + oldText.Length);
            }
            case "REPLACE":
            {
                string s = Str(f, 0, ctx, out err);
                if (err != null)
                {
                    return err;
                }
                double start = Num(f, 1, ctx, out err);
                if (err != null)
                {
                    return err;
                }
                double count = Num(f, 2, ctx, out err);
                if (err != null)
                {
                    return err;
                }
                string newText = Str(f, 3, ctx, out err);
                if (err != null)
                {
                    return err;
                }
                int st = Math.Min(s.Length, Math.Max(0, (int)start - 1));
                int len = Math.Min(s.Length - st, Math.Max(0, (int)count));
                return s.Substring(0, st) + newText + s.Substring(st + len);
            }
            case "REPT":
            {
                string s = Str(f, 0, ctx, out err);
                if (err != null)
                {
                    return err;
                }
                double n = Num(f, 1, ctx, out err);
                if (err != null)
                {
                    return err;
                }
                if (n < 0 || s.Length * n > 32767)
                {
                    return XlError.Value;
                }
                return new StringBuilder().Insert(0, s, (int)n).ToString();
            }
            case "FIND":
            case "SEARCH":
            {
                string find = Str(f, 0, ctx, out err);
                if (err != null)
                {
                    return err;
                }
                string within = Str(f, 1, ctx, out err);
                if (err != null)
                {
                    return err;
                }
                double start = Num(f, 2, ctx, out err, 1);
                if (err != null)
                {
                    return err;
                }
                if (start < 1 || start > within.Length + 1)
                {
                    return XlError.Value;
                }
                int index;
                if (f.Name == "FIND")
                {
                    index = within.IndexOf(find, (int)start - 1, StringComparison.Ordinal);
                }
                else
                {
                    Match m = Regex.Match(within.Substring((int)start - 1), WildcardPattern(find, anchored: false), RegexOptions.IgnoreCase);
                    index = m.Success ? m.Index + (int)start - 1 : -1;
                }
                return index < 0 ? XlError.Value : (object)(double)(index + 1);
            }
            case "EXACT":
            {
                string a = Str(f, 0, ctx, out err);
                if (err != null)
                {
                    return err;
                }
                string b = Str(f, 1, ctx, out err);
                return err ?? (object)string.Equals(a, b, StringComparison.Ordinal);
            }
            case "T":
            {
                object v = Arg(f, 0, ctx);
                return v is XlError ? v : v as string ?? string.Empty;
            }
            case "N":
            {
                object v = Arg(f, 0, ctx);
                return v is XlError ? v : v is double ? v : v is bool b ? (b ? 1d : 0d) : (object)0d;
            }

            // ---------------------------------------------------- thông tin
            case "ISNUMBER":
                return Arg(f, 0, ctx) is double;
            case "ISTEXT":
                return Arg(f, 0, ctx) is string;
            case "ISNONTEXT":
                return !(Arg(f, 0, ctx) is string);
            case "ISLOGICAL":
                return Arg(f, 0, ctx) is bool;
            case "ISBLANK":
            {
                object v = Arg(f, 0, ctx);
                return v == null || v is XlMissing;
            }
            case "ISERROR":
                return Arg(f, 0, ctx) is XlError;
            case "ISERR":
            {
                object v = Arg(f, 0, ctx);
                return v is XlError && v != XlError.NA;
            }
            case "ISNA":
                return Arg(f, 0, ctx) == XlError.NA;
            case "NA":
                return XlError.NA;

            // ---------------------------------------------------- ngày
            case "DATE":
            {
                double y = Num(f, 0, ctx, out err);
                if (err != null)
                {
                    return err;
                }
                double m = Num(f, 1, ctx, out err);
                if (err != null)
                {
                    return err;
                }
                double d = Num(f, 2, ctx, out err);
                if (err != null)
                {
                    return err;
                }
                int year = (int)y;
                if (year < 1900)
                {
                    year += 1900;
                }
                try
                {
                    DateTime date = new DateTime(year, 1, 1).AddMonths((int)m - 1).AddDays((int)d - 1);
                    return date.ToOADate();
                }
                catch (ArgumentOutOfRangeException)
                {
                    return XlError.Num;
                }
            }
            case "YEAR":
            case "MONTH":
            case "DAY":
            case "WEEKDAY":
            {
                object v = Arg(f, 0, ctx);
                if (!TryDate(v, out DateTime date, out err))
                {
                    return err;
                }
                switch (f.Name)
                {
                    case "YEAR":
                        return (double)date.Year;
                    case "MONTH":
                        return (double)date.Month;
                    case "DAY":
                        return (double)date.Day;
                    default:
                    {
                        double type = Num(f, 1, ctx, out err, 1);
                        if (err != null)
                        {
                            return err;
                        }
                        int dow = (int)date.DayOfWeek;
                        return type == 2 ? (double)(dow == 0 ? 7 : dow) : type == 3 ? (double)(dow == 0 ? 6 : dow - 1) : (double)(dow + 1);
                    }
                }
            }
            case "TODAY":
                return DateTime.Today.ToOADate();
            case "NOW":
                return DateTime.Now.ToOADate();
            case "EDATE":
            case "EOMONTH":
            {
                if (!TryDate(Arg(f, 0, ctx), out DateTime date, out err))
                {
                    return err;
                }
                double months = Num(f, 1, ctx, out err);
                if (err != null)
                {
                    return err;
                }
                DateTime result = date.AddMonths((int)Math.Truncate(months));
                if (f.Name == "EOMONTH")
                {
                    result = new DateTime(result.Year, result.Month, DateTime.DaysInMonth(result.Year, result.Month));
                }
                return result.Date.ToOADate();
            }
            case "DAYS":
            {
                if (!TryDate(Arg(f, 0, ctx), out DateTime end, out err) || !TryDate(Arg(f, 1, ctx), out DateTime start, out err))
                {
                    return err;
                }
                return Math.Floor(end.ToOADate()) - Math.Floor(start.ToOADate());
            }
            case "DATEDIF":
            {
                if (!TryDate(Arg(f, 0, ctx), out DateTime start, out err) || !TryDate(Arg(f, 1, ctx), out DateTime end, out err))
                {
                    return err;
                }
                string unit = (Str(f, 2, ctx, out err) ?? string.Empty).ToUpperInvariant();
                if (err != null)
                {
                    return err;
                }
                start = start.Date;
                end = end.Date;
                if (end < start)
                {
                    return XlError.Num;
                }
                int months = (end.Year - start.Year) * 12 + end.Month - start.Month - (end.Day < start.Day ? 1 : 0);
                switch (unit)
                {
                    case "Y":
                        return (double)(months / 12);
                    case "M":
                        return (double)months;
                    case "D":
                        return (end - start).TotalDays;
                    case "YM":
                        return (double)(months % 12);
                    case "MD":
                        return (end - start.AddMonths(months)).TotalDays;
                    case "YD":
                    {
                        DateTime shifted = start.AddYears(end.Year - start.Year);
                        if (shifted > end)
                        {
                            shifted = shifted.AddYears(-1);
                        }
                        return (end - shifted).TotalDays;
                    }
                    default:
                        return XlError.Num;
                }
            }

            // ---------------------------------------------------- tra cứu
            case "ROW":
            case "COLUMN":
            {
                if (f.Args.Length == 0)
                {
                    return (double)((f.Name == "ROW" ? ctx.Row : ctx.Col) + 1);
                }
                XlRangeVal r = RangeArg(f, 0, ctx);
                if (r == null)
                {
                    return XlError.Value;
                }
                return (double)((f.Name == "ROW" ? r.R1 : r.C1) + 1);
            }
            case "ROWS":
            case "COLUMNS":
            {
                object v = Eval(f.Args.Length > 0 ? f.Args[0] : new XlMissingNode(), ctx);
                if (v is XlRangeVal r)
                {
                    return (double)(f.Name == "ROWS" ? r.Rows : r.Cols);
                }
                if (v is XlArray a)
                {
                    return (double)(f.Name == "ROWS" ? a.Rows : a.Cols);
                }
                return v is XlError ? v : 1d;
            }
            case "INDEX":
            {
                XlRangeVal r = RangeArg(f, 0, ctx);
                if (r == null)
                {
                    return XlError.Value;
                }
                double row = Num(f, 1, ctx, out err);
                if (err != null)
                {
                    return err;
                }
                double col = Num(f, 2, ctx, out err);
                if (err != null)
                {
                    return err;
                }
                int ri = (int)row;
                int ci = (int)col;
                if (!Has(f, 2) && r.Rows == 1)
                {
                    ci = ri;
                    ri = 1;
                }
                if (ri < 0 || ci < 0 || ri > r.Rows || ci > r.Cols)
                {
                    return XlError.Ref;
                }
                return new XlRangeVal
                {
                    Sheet = r.Sheet,
                    R1 = ri == 0 ? r.R1 : r.R1 + ri - 1,
                    R2 = ri == 0 ? r.R2 : r.R1 + ri - 1,
                    C1 = ci == 0 ? r.C1 : r.C1 + ci - 1,
                    C2 = ci == 0 ? r.C2 : r.C1 + ci - 1
                };
            }
            case "MATCH":
            {
                object lookup = Arg(f, 0, ctx);
                if (lookup is XlError)
                {
                    return lookup;
                }
                XlRangeVal r = RangeArg(f, 1, ctx);
                if (r == null || r.Rows > 1 && r.Cols > 1)
                {
                    return XlError.NA;
                }
                double type = Num(f, 2, ctx, out err, 1);
                if (err != null)
                {
                    return err;
                }
                int count = r.Rows > 1 ? Math.Min(r.Rows, _lastRow[r.Sheet] - r.R1 + 1) : Math.Min(r.Cols, _lastCol[r.Sheet] - r.C1 + 1);
                int found = Lookup(lookup, count, k => r.Rows > 1 ? CellValue(r.Sheet, r.R1 + k, r.C1) : CellValue(r.Sheet, r.R1, r.C1 + k), (int)type);
                return found < 0 ? XlError.NA : (object)(double)(found + 1);
            }
            case "VLOOKUP":
            case "HLOOKUP":
            {
                object lookup = Arg(f, 0, ctx);
                if (lookup is XlError)
                {
                    return lookup;
                }
                XlRangeVal r = RangeArg(f, 1, ctx);
                if (r == null)
                {
                    return XlError.NA;
                }
                double index = Num(f, 2, ctx, out err);
                if (err != null)
                {
                    return err;
                }
                bool approx = true;
                if (Has(f, 3))
                {
                    object a = ToBool(Arg(f, 3, ctx));
                    if (a is XlError ae)
                    {
                        return ae;
                    }
                    approx = (bool)a;
                }
                bool vertical = f.Name == "VLOOKUP";
                int width = vertical ? r.Cols : r.Rows;
                if (index < 1)
                {
                    return XlError.Value;
                }
                if (index > width)
                {
                    return XlError.Ref;
                }
                int count = vertical ? Math.Min(r.Rows, _lastRow[r.Sheet] - r.R1 + 1) : Math.Min(r.Cols, _lastCol[r.Sheet] - r.C1 + 1);
                int found = Lookup(lookup, count, k => vertical ? CellValue(r.Sheet, r.R1 + k, r.C1) : CellValue(r.Sheet, r.R1, r.C1 + k), approx ? 1 : 0);
                if (found < 0)
                {
                    return XlError.NA;
                }
                object result = vertical ? CellValue(r.Sheet, r.R1 + found, r.C1 + (int)index - 1) : CellValue(r.Sheet, r.R1 + (int)index - 1, r.C1 + found);
                return result ?? 0d;
            }

            // ---------------------------------------------------- tài chính
            case "PMT":
            case "IPMT":
            case "PPMT":
            case "PV":
            case "FV":
            case "NPER":
                return Financial(f, ctx);
            case "NPV":
            {
                double rate = Num(f, 0, ctx, out err);
                if (err != null)
                {
                    return err;
                }
                NumberSet set = Numbers(f.Args, 1, ctx);
                if (set.Error != null)
                {
                    return set.Error;
                }
                double total = 0;
                for (int i = 0; i < set.Values.Count; i++)
                {
                    total += set.Values[i] / Math.Pow(1 + rate, i + 1);
                }
                return total;
            }
            case "IRR":
            {
                NumberSet set = Numbers(new[] { f.Args[0] }, 0, ctx);
                if (set.Error != null)
                {
                    return set.Error;
                }
                double guess = Num(f, 1, ctx, out err, 0.1);
                if (err != null)
                {
                    return err;
                }
                double? irr = Solve(r => set.Values.Select((v, i) => v / Math.Pow(1 + r, i)).Sum(), guess);
                return irr.HasValue ? (object)irr.Value : XlError.Num;
            }
            case "RATE":
            {
                double nper = Num(f, 0, ctx, out err);
                if (err != null)
                {
                    return err;
                }
                double pmt = Num(f, 1, ctx, out err);
                if (err != null)
                {
                    return err;
                }
                double pv = Num(f, 2, ctx, out err);
                if (err != null)
                {
                    return err;
                }
                double fv = Num(f, 3, ctx, out err);
                if (err != null)
                {
                    return err;
                }
                double type = Num(f, 4, ctx, out err);
                if (err != null)
                {
                    return err;
                }
                double guess = Num(f, 5, ctx, out err, 0.1);
                if (err != null)
                {
                    return err;
                }
                double? rate = Solve(r => FvOf(r, nper, pmt, pv, type) + fv, guess);
                return rate.HasValue ? (object)rate.Value : XlError.Num;
            }
        }
        return XlError.Name;
    }

    public static bool IsKnownFunction(string name) => Known.Contains(name);

    private static double Median(List<double> values)
    {
        List<double> sorted = values.OrderBy(v => v).ToList();
        int n = sorted.Count;
        return n % 2 == 1 ? sorted[n / 2] : (sorted[n / 2 - 1] + sorted[n / 2]) / 2;
    }

    private static object KthValue(List<double> values, double k, bool largest)
    {
        int index = (int)Math.Ceiling(k);
        if (index < 1 || index > values.Count)
        {
            return XlError.Num;
        }
        List<double> sorted = largest ? values.OrderByDescending(v => v).ToList() : values.OrderBy(v => v).ToList();
        return sorted[index - 1];
    }

    private object Aggregate(int fn, XlNode[] args, int from, Ctx ctx, bool ignoreErrors, bool skipHidden, bool skipNested)
    {
        bool kth = fn >= 14 && fn <= 19;
        XlNode[] refs = kth ? args.Skip(from).Take(Math.Max(0, args.Length - from - 1)).ToArray() : args.Skip(from).ToArray();
        NumberSet set = Numbers(refs, 0, ctx, ignoreErrors, skipHidden, skipNested);
        if (set.Error != null)
        {
            return set.Error;
        }
        List<double> v = set.Values;
        switch (fn)
        {
            case 1:
                return v.Count == 0 ? XlError.Div0 : (object)v.Average();
            case 2:
                return (double)v.Count;
            case 3:
                return (double)set.CountA;
            case 4:
                return v.Count == 0 ? 0d : v.Max();
            case 5:
                return v.Count == 0 ? 0d : v.Min();
            case 6:
                return v.Count == 0 ? 0d : v.Aggregate(1d, (a, b) => a * b);
            case 7:
            case 8:
            {
                if (v.Count < (fn == 7 ? 2 : 1))
                {
                    return XlError.Div0;
                }
                double mean = v.Average();
                double ss = v.Sum(x => (x - mean) * (x - mean));
                return Math.Sqrt(ss / (fn == 7 ? v.Count - 1 : v.Count));
            }
            case 9:
                return v.Sum();
            case 10:
            case 11:
            {
                if (v.Count < (fn == 10 ? 2 : 1))
                {
                    return XlError.Div0;
                }
                double mean = v.Average();
                return v.Sum(x => (x - mean) * (x - mean)) / (fn == 10 ? v.Count - 1 : v.Count);
            }
            case 12:
                return v.Count == 0 ? XlError.Num : (object)Median(v);
            case 14:
            case 15:
            {
                object k = ToNumber(Scalar(Eval(args[args.Length - 1], ctx), ctx));
                if (k is XlError e)
                {
                    return e;
                }
                return KthValue(v, (double)k, fn == 14);
            }
            default:
                return XlError.Value;
        }
    }

    // Làm tròn như Excel (theo số thập phân, nửa xa số 0). mode: 0 thường, 1 lên (xa 0), -1 xuống (về 0).
    public static object RoundExcel(double x, int digits, int mode)
    {
        if (Math.Abs(x) >= 7.9e27)
        {
            return x;
        }
        decimal d = XlFormat.ToDecimal(x);
        decimal factor = 1m;
        if (digits < 0)
        {
            if (digits < -27)
            {
                return 0d;
            }
            for (int i = 0; i < -digits; i++)
            {
                factor *= 10m;
            }
            d /= factor;
            digits = 0;
        }
        digits = Math.Min(digits, 27);
        decimal result;
        if (mode == 0)
        {
            result = Math.Round(d, digits, MidpointRounding.AwayFromZero);
        }
        else
        {
            decimal scale = 1m;
            for (int i = 0; i < digits; i++)
            {
                scale *= 10m;
            }
            decimal scaled = d * scale;
            decimal truncated = decimal.Truncate(scaled);
            if (mode > 0 && truncated != scaled)
            {
                truncated += Math.Sign(scaled);
            }
            result = truncated / scale;
        }
        return (double)(result * factor);
    }

    private static bool TryDate(object v, out DateTime date, out XlError err)
    {
        date = default;
        err = null;
        object n = v is string s && TryParseDate(s, out double parsed) ? parsed : ToNumber(v);
        if (n is XlError e)
        {
            err = e;
            return false;
        }
        double serial = (double)n;
        if (serial < 0 || serial > 2958465)
        {
            err = XlError.Num;
            return false;
        }
        date = DateTime.FromOADate(serial);
        return true;
    }

    // Tra vị trí (0..count-1) của giá trị; type 0 = khớp đúng (chữ có * ?), 1 = lớn nhất mà <=, -1 = nhỏ nhất mà >=.
    private static int Lookup(object lookup, int count, Func<int, object> at, int type)
    {
        if (lookup is XlMissing || lookup == null)
        {
            lookup = 0d;
        }
        if (type == 0)
        {
            Regex wildcard = lookup is string ls && (ls.Contains("*") || ls.Contains("?")) ? new Regex(WildcardPattern(ls, anchored: true), RegexOptions.IgnoreCase) : null;
            for (int k = 0; k < count; k++)
            {
                object v = at(k);
                if (wildcard != null ? v is string vs && wildcard.IsMatch(vs) : v != null && Rank(v) == Rank(lookup) && CompareValues(v, lookup) == 0)
                {
                    return k;
                }
            }
            return -1;
        }
        int best = -1;
        for (int k = 0; k < count; k++)
        {
            object v = at(k);
            if (v == null || Rank(v) != Rank(lookup))
            {
                continue;
            }
            int cmp = CompareValues(v, lookup);
            if (type > 0)
            {
                if (cmp <= 0)
                {
                    best = k;
                }
                else
                {
                    break;
                }
            }
            else
            {
                if (cmp >= 0)
                {
                    best = k;
                }
                else
                {
                    break;
                }
            }
        }
        return best;
    }

    private static string WildcardPattern(string text, bool anchored)
    {
        StringBuilder sb = new StringBuilder(anchored ? "^" : string.Empty);
        for (int i = 0; i < text.Length; i++)
        {
            char ch = text[i];
            if (ch == '~' && i + 1 < text.Length)
            {
                sb.Append(Regex.Escape(text[i + 1].ToString()));
                i++;
            }
            else if (ch == '*')
            {
                sb.Append(".*");
            }
            else if (ch == '?')
            {
                sb.Append('.');
            }
            else
            {
                sb.Append(Regex.Escape(ch.ToString()));
            }
        }
        if (anchored)
        {
            sb.Append('$');
        }
        return sb.ToString();
    }

    // Điều kiện kiểu SUMIF/COUNTIF: 5, ">5", "<>0", "=abc", "ab*", "" (ô trống).
    private static Func<object, bool> Criteria(object criteria)
    {
        if (criteria is XlMissing || criteria == null)
        {
            criteria = string.Empty;
        }
        if (criteria is double number)
        {
            return v => v is double d && CompareValues(d, number) == 0 || v is string s && ParseNumberText(s, out double p) && CompareValues(p, number) == 0;
        }
        if (criteria is bool flag)
        {
            return v => v is bool b && b == flag;
        }
        if (criteria is XlError error)
        {
            return v => v == error;
        }
        string text = (string)criteria;
        string op = "=";
        foreach (string candidate in new[] { ">=", "<=", "<>", ">", "<", "=" })
        {
            if (text.StartsWith(candidate, StringComparison.Ordinal))
            {
                op = candidate;
                text = text.Substring(candidate.Length);
                break;
            }
        }
        bool isNumber = ParseNumberText(text, out double target) && text.Trim().Length > 0;
        if (op == "=" || op == "<>")
        {
            bool negate = op == "<>";
            if (text.Length == 0)
            {
                // "=" hoặc "" -> ô trống; "<>" -> ô có dữ liệu.
                return v => (v == null || v is string s && s.Length == 0) != negate;
            }
            if (isNumber)
            {
                return v => (v is double d && CompareValues(d, target) == 0) != negate;
            }
            if (string.Equals(text, "TRUE", StringComparison.OrdinalIgnoreCase) || string.Equals(text, "FALSE", StringComparison.OrdinalIgnoreCase))
            {
                bool b = string.Equals(text, "TRUE", StringComparison.OrdinalIgnoreCase);
                return v => (v is bool x && x == b) != negate;
            }
            Regex regex = new Regex(WildcardPattern(text, anchored: true), RegexOptions.IgnoreCase | RegexOptions.Singleline);
            return v => (v is string s && regex.IsMatch(s)) != negate;
        }
        Func<int, bool> test = op switch
        {
            ">" => c => c > 0,
            "<" => c => c < 0,
            ">=" => c => c >= 0,
            _ => c => c <= 0
        };
        if (isNumber)
        {
            return v => v is double d && test(CompareValues(d, target));
        }
        return v => v is string s && test(CompareValues(s, text));
    }

    // Vị trí (i, j) trong vùng thoả điều kiện (gồm cả ô trống nếu điều kiện khớp ô trống, giới hạn vùng đang dùng).
    private IEnumerable<Pos> Matches(XlRangeVal r, Func<object, bool> match)
    {
        int rows = Math.Min(r.Rows, Math.Max(0, _lastRow[r.Sheet] - r.R1 + 1));
        int cols = Math.Min(r.Cols, Math.Max(0, _lastCol[r.Sheet] - r.C1 + 1));
        bool blankMatches = match(null);
        if (!blankMatches && (long)rows * cols > Math.Max(4096, _sheets[r.Sheet].Cells.Count * 2L))
        {
            foreach (long key in _sheets[r.Sheet].Cells.Keys.Where(k => PaWorksheet.Row(k) >= r.R1 && PaWorksheet.Row(k) < r.R1 + rows && PaWorksheet.Col(k) >= r.C1 && PaWorksheet.Col(k) < r.C1 + cols).OrderBy(k => k).ToList())
            {
                int row = PaWorksheet.Row(key);
                int col = PaWorksheet.Col(key);
                if (match(CellValue(r.Sheet, row, col)))
                {
                    yield return new Pos { I = row - r.R1, J = col - r.C1 };
                }
            }
            yield break;
        }
        for (int i = 0; i < rows; i++)
        {
            for (int j = 0; j < cols; j++)
            {
                if (match(CellValue(r.Sheet, r.R1 + i, r.C1 + j)))
                {
                    yield return new Pos { I = i, J = j };
                }
            }
        }
    }

    private static double FvOf(double rate, double nper, double pmt, double pv, double type)
    {
        if (rate == 0)
        {
            return -(pv + pmt * nper);
        }
        double f = Math.Pow(1 + rate, nper);
        return -(pv * f + pmt * (1 + rate * type) * (f - 1) / rate);
    }

    private object Financial(XlFuncNode f, Ctx ctx)
    {
        double[] a = new double[6];
        for (int i = 0; i < f.Args.Length && i < 6; i++)
        {
            a[i] = Num(f, i, ctx, out XlError err);
            if (err != null)
            {
                return err;
            }
        }
        double rate = a[0];
        switch (f.Name)
        {
            case "PMT":
            {
                double nper = a[1], pv = a[2], fv = a[3], type = a[4];
                if (nper == 0)
                {
                    return XlError.Num;
                }
                if (rate == 0)
                {
                    return -(pv + fv) / nper;
                }
                double p = Math.Pow(1 + rate, nper);
                return -(rate * (pv * p + fv)) / ((1 + rate * type) * (p - 1));
            }
            case "IPMT":
            case "PPMT":
            {
                double per = a[1], nper = a[2], pv = a[3], fv = a[4], type = a[5];
                if (per < 1 || per > nper)
                {
                    return XlError.Num;
                }
                double pmt = rate == 0 ? -(pv + fv) / nper : -(rate * (pv * Math.Pow(1 + rate, nper) + fv)) / ((1 + rate * type) * (Math.Pow(1 + rate, nper) - 1));
                // Lãi kỳ per = số dư đầu kỳ (theo quy ước dấu của FV) x lãi suất.
                double ipmt;
                if (type == 1)
                {
                    ipmt = per == 1 ? 0 : (FvOf(rate, per - 2, pmt, pv, 1) - pmt) * rate;
                }
                else
                {
                    ipmt = FvOf(rate, per - 1, pmt, pv, 0) * rate;
                }
                return f.Name == "IPMT" ? ipmt : pmt - ipmt;
            }
            case "PV":
            {
                double nper = a[1], pmt = a[2], fv = a[3], type = a[4];
                if (rate == 0)
                {
                    return -fv - pmt * nper;
                }
                double p = Math.Pow(1 + rate, nper);
                return -(fv + pmt * (1 + rate * type) * (p - 1) / rate) / p;
            }
            case "FV":
                return FvOf(rate, a[1], a[2], a[3], a[4]);
            case "NPER":
            {
                double pmt = a[1], pv = a[2], fv = a[3], type = a[4];
                if (rate == 0)
                {
                    return pmt == 0 ? XlError.Num : (object)(-(pv + fv) / pmt);
                }
                double num = pmt * (1 + rate * type) - fv * rate;
                double den = pv * rate + pmt * (1 + rate * type);
                if (num / den <= 0)
                {
                    return XlError.Num;
                }
                return Math.Log(num / den) / Math.Log(1 + rate);
            }
        }
        return XlError.Value;
    }

    // Tìm nghiệm f(r) = 0 bằng Newton (đạo hàm số), dùng cho IRR/RATE.
    private static double? Solve(Func<double, double> fn, double guess)
    {
        double r = guess;
        for (int i = 0; i < 100; i++)
        {
            double y = fn(r);
            if (Math.Abs(y) < 1e-7)
            {
                return r;
            }
            double h = Math.Max(1e-7, Math.Abs(r) * 1e-6);
            double dy = (fn(r + h) - y) / h;
            if (dy == 0 || double.IsNaN(dy))
            {
                return null;
            }
            double next = r - y / dy;
            if (next <= -1)
            {
                next = (r - 1) / 2;
            }
            if (Math.Abs(next - r) < 1e-12)
            {
                return next;
            }
            r = next;
        }
        return Math.Abs(fn(r)) < 1e-4 ? r : (double?)null;
    }
}
