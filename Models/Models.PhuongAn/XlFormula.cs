using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;

namespace Models.PhuongAn;

// Công thức kiểu Excel cho bảng tính trong phần mềm.
// Cú pháp như Excel bản tiếng Anh: dấu phẩy ngăn đối số (chấp nhận cả dấu chấm phẩy), dấu chấm thập phân.
// Công thức được cất nguyên chữ; khi chèn/xoá dòng cột, chép ô, đổi tên sheet thì chỉ viết lại các token tham chiếu.

public sealed class XlError
{
    public static readonly XlError Null = new XlError("#NULL!");
    public static readonly XlError Div0 = new XlError("#DIV/0!");
    public static readonly XlError Value = new XlError("#VALUE!");
    public static readonly XlError Ref = new XlError("#REF!");
    public static readonly XlError Name = new XlError("#NAME?");
    public static readonly XlError Num = new XlError("#NUM!");
    public static readonly XlError NA = new XlError("#N/A");
    // Công thức tự tham chiếu vòng (Excel báo cảnh báo và cho 0; ở đây báo rõ cho người dùng).
    public static readonly XlError Cycle = new XlError("#VÒNG!");

    private static readonly XlError[] All = { Null, Div0, Value, Ref, Name, Num, NA, Cycle };

    public string Text { get; }

    private XlError(string text)
    {
        Text = text;
    }

    public static XlError Parse(string text)
    {
        return All.FirstOrDefault(e => string.Equals(e.Text, text, StringComparison.OrdinalIgnoreCase));
    }

    public static IEnumerable<string> Texts => All.Select(e => e.Text);

    public override string ToString() => Text;
}

public class XlFormulaException : Exception
{
    public XlFormulaException(string message) : base(message)
    {
    }
}

public enum XlTokenType
{
    Number,
    String,
    Bool,
    Error,
    Ref,
    Func,
    Name,
    Op,
    LParen,
    RParen,
    Sep,
    Space
}

public enum XlRefKind
{
    Cell,
    Range,
    Cols,
    Rows
}

public sealed class XlToken
{
    public XlTokenType Type;

    public string Text;

    // Với tham chiếu: tên sheet (null = sheet của chính ô), toạ độ đếm từ 0, cờ $ (tuyệt đối).
    public string Sheet;

    public XlRefKind Kind;

    public int R1, C1, R2, C2;

    public bool AbsR1, AbsC1, AbsR2, AbsC2;

    // Tham chiếu đã hỏng (#REF!) sau khi xoá dòng/cột.
    public bool Broken;

    public override string ToString() => Text;
}

internal abstract class XlNode
{
}

internal sealed class XlConstNode : XlNode
{
    public object Value;
}

internal sealed class XlMissingNode : XlNode
{
}

internal sealed class XlRefNode : XlNode
{
    public string Sheet;

    public int R1, C1, R2, C2;

    public bool IsRange;
}

internal sealed class XlNameNode : XlNode
{
    public string Name;
}

internal sealed class XlUnaryNode : XlNode
{
    public char Op;

    public XlNode A;
}

internal sealed class XlBinaryNode : XlNode
{
    public string Op;

    public XlNode A;

    public XlNode B;
}

internal sealed class XlFuncNode : XlNode
{
    public string Name;

    public XlNode[] Args;
}

public static class XlFormula
{
    // ------------------------------------------------------------------ tách token

    public static List<XlToken> Tokenize(string formula)
    {
        List<XlToken> tokens = new List<XlToken>();
        string f = formula ?? string.Empty;
        int i = 0;
        while (i < f.Length)
        {
            char ch = f[i];
            int start = i;
            if (char.IsWhiteSpace(ch))
            {
                while (i < f.Length && char.IsWhiteSpace(f[i]))
                {
                    i++;
                }
                tokens.Add(new XlToken { Type = XlTokenType.Space, Text = f.Substring(start, i - start) });
                continue;
            }
            if (ch == '"')
            {
                i++;
                StringBuilder sb = new StringBuilder();
                while (true)
                {
                    if (i >= f.Length)
                    {
                        throw new XlFormulaException("Thiếu dấu \" đóng chuỗi.");
                    }
                    if (f[i] == '"')
                    {
                        if (i + 1 < f.Length && f[i + 1] == '"')
                        {
                            sb.Append('"');
                            i += 2;
                            continue;
                        }
                        i++;
                        break;
                    }
                    sb.Append(f[i]);
                    i++;
                }
                tokens.Add(new XlToken { Type = XlTokenType.String, Text = f.Substring(start, i - start), Sheet = sb.ToString() });
                continue;
            }
            if (ch == '#')
            {
                string error = XlError.Texts.FirstOrDefault(e => string.Compare(f, i, e, 0, e.Length, StringComparison.OrdinalIgnoreCase) == 0);
                if (error == null)
                {
                    throw new XlFormulaException("Giá trị lỗi không hợp lệ ở vị trí " + (i + 1) + ".");
                }
                i += error.Length;
                tokens.Add(new XlToken { Type = XlTokenType.Error, Text = f.Substring(start, error.Length) });
                continue;
            }
            if (ch == '(')
            {
                tokens.Add(new XlToken { Type = XlTokenType.LParen, Text = "(" });
                i++;
                continue;
            }
            if (ch == ')')
            {
                tokens.Add(new XlToken { Type = XlTokenType.RParen, Text = ")" });
                i++;
                continue;
            }
            if (ch == ',' || ch == ';')
            {
                tokens.Add(new XlToken { Type = XlTokenType.Sep, Text = ch.ToString() });
                i++;
                continue;
            }
            if (ch == '{' || ch == '}')
            {
                throw new XlFormulaException("Chưa hỗ trợ hằng mảng {...} trong công thức.");
            }
            if (ch == '<' || ch == '>')
            {
                if (i + 1 < f.Length && (f[i + 1] == '=' || ch == '<' && f[i + 1] == '>'))
                {
                    tokens.Add(new XlToken { Type = XlTokenType.Op, Text = f.Substring(i, 2) });
                    i += 2;
                }
                else
                {
                    tokens.Add(new XlToken { Type = XlTokenType.Op, Text = ch.ToString() });
                    i++;
                }
                continue;
            }
            if ("+-*/^&=%".IndexOf(ch) >= 0)
            {
                tokens.Add(new XlToken { Type = XlTokenType.Op, Text = ch.ToString() });
                i++;
                continue;
            }
            // Tham chiếu có tên sheet trong nháy: 'Tên sheet'!A1
            if (ch == '\'')
            {
                int j = i + 1;
                StringBuilder sb = new StringBuilder();
                while (true)
                {
                    if (j >= f.Length)
                    {
                        throw new XlFormulaException("Thiếu dấu ' đóng tên sheet.");
                    }
                    if (f[j] == '\'')
                    {
                        if (j + 1 < f.Length && f[j + 1] == '\'')
                        {
                            sb.Append('\'');
                            j += 2;
                            continue;
                        }
                        break;
                    }
                    sb.Append(f[j]);
                    j++;
                }
                if (j + 1 >= f.Length || f[j + 1] != '!')
                {
                    throw new XlFormulaException("Sau tên sheet '" + sb + "' phải có dấu !");
                }
                XlToken token = MatchRef(f, j + 2, out int end) ?? throw new XlFormulaException("Tham chiếu sau sheet '" + sb + "' không hợp lệ.");
                token.Sheet = sb.ToString();
                token.Text = f.Substring(start, end - start);
                tokens.Add(token);
                i = end;
                continue;
            }
            if (char.IsDigit(ch) || ch == '.' || ch == '$' || char.IsLetter(ch) || ch == '_' || ch == '\\')
            {
                // Tên sheet không nháy: Sheet1!A1
                if (char.IsLetter(ch) || ch == '_')
                {
                    int j = i;
                    while (j < f.Length && (char.IsLetterOrDigit(f[j]) || f[j] == '_' || f[j] == '.'))
                    {
                        j++;
                    }
                    if (j < f.Length && f[j] == '!')
                    {
                        XlToken token = MatchRef(f, j + 1, out int end) ?? throw new XlFormulaException("Tham chiếu sau sheet " + f.Substring(i, j - i) + " không hợp lệ.");
                        token.Sheet = f.Substring(i, j - i);
                        token.Text = f.Substring(start, end - start);
                        tokens.Add(token);
                        i = end;
                        continue;
                    }
                }
                XlToken plain = MatchRef(f, i, out int refEnd);
                if (plain != null && !NextIsParen(f, refEnd) && (refEnd >= f.Length || !IsNameChar(f[refEnd])))
                {
                    plain.Text = f.Substring(start, refEnd - start);
                    tokens.Add(plain);
                    i = refEnd;
                    continue;
                }
                if (char.IsDigit(ch) || ch == '.')
                {
                    int j = i;
                    while (j < f.Length && char.IsDigit(f[j]))
                    {
                        j++;
                    }
                    if (j < f.Length && f[j] == '.')
                    {
                        j++;
                        while (j < f.Length && char.IsDigit(f[j]))
                        {
                            j++;
                        }
                    }
                    if (j < f.Length && (f[j] == 'e' || f[j] == 'E'))
                    {
                        int k = j + 1;
                        if (k < f.Length && (f[k] == '+' || f[k] == '-'))
                        {
                            k++;
                        }
                        if (k < f.Length && char.IsDigit(f[k]))
                        {
                            j = k;
                            while (j < f.Length && char.IsDigit(f[j]))
                            {
                                j++;
                            }
                        }
                    }
                    string number = f.Substring(i, j - i);
                    if (!double.TryParse(number, NumberStyles.Float, CultureInfo.InvariantCulture, out _))
                    {
                        throw new XlFormulaException("Số không hợp lệ: " + number);
                    }
                    tokens.Add(new XlToken { Type = XlTokenType.Number, Text = number });
                    i = j;
                    continue;
                }
                if (ch == '$')
                {
                    throw new XlFormulaException("Tham chiếu không hợp lệ ở vị trí " + (i + 1) + ".");
                }
                {
                    int j = i;
                    while (j < f.Length && IsNameChar(f[j]))
                    {
                        j++;
                    }
                    string name = f.Substring(i, j - i);
                    if (NextIsParen(f, j))
                    {
                        tokens.Add(new XlToken { Type = XlTokenType.Func, Text = name });
                    }
                    else if (string.Equals(name, "TRUE", StringComparison.OrdinalIgnoreCase) || string.Equals(name, "FALSE", StringComparison.OrdinalIgnoreCase))
                    {
                        tokens.Add(new XlToken { Type = XlTokenType.Bool, Text = name });
                    }
                    else
                    {
                        tokens.Add(new XlToken { Type = XlTokenType.Name, Text = name });
                    }
                    i = j;
                    continue;
                }
            }
            throw new XlFormulaException("Ký tự không hợp lệ trong công thức: " + ch);
        }
        return tokens;
    }

    private static bool IsNameChar(char ch) => char.IsLetterOrDigit(ch) || ch == '_' || ch == '.' || ch == '\\';

    private static bool NextIsParen(string f, int i)
    {
        while (i < f.Length && f[i] == ' ')
        {
            i++;
        }
        return i < f.Length && f[i] == '(';
    }

    // Đọc phần tham chiếu (không gồm tên sheet) bắt đầu ở i: A1, $A$1, A1:B2, A:B, 1:3.
    private static XlToken MatchRef(string f, int i, out int end)
    {
        end = i;
        if (ParseCellPart(f, i, out int r1, out int c1, out bool ar1, out bool ac1, out int j))
        {
            XlToken token = new XlToken { Type = XlTokenType.Ref, Kind = XlRefKind.Cell, R1 = r1, C1 = c1, R2 = r1, C2 = c1, AbsR1 = ar1, AbsC1 = ac1, AbsR2 = ar1, AbsC2 = ac1 };
            if (j < f.Length && f[j] == ':' && ParseCellPart(f, j + 1, out int r2, out int c2, out bool ar2, out bool ac2, out int k))
            {
                token.Kind = XlRefKind.Range;
                token.R2 = r2;
                token.C2 = c2;
                token.AbsR2 = ar2;
                token.AbsC2 = ac2;
                j = k;
            }
            end = j;
            return token;
        }
        // Cả cột: A:C
        if (ParseColPart(f, i, out c1, out ac1, out j) && j < f.Length && f[j] == ':' && ParseColPart(f, j + 1, out int cc2, out bool acc2, out int kk)
            && (kk >= f.Length || !IsNameChar(f[kk])))
        {
            end = kk;
            return new XlToken { Type = XlTokenType.Ref, Kind = XlRefKind.Cols, R1 = 0, R2 = PaWorksheet.MaxRows - 1, C1 = c1, C2 = cc2, AbsC1 = ac1, AbsC2 = acc2, AbsR1 = true, AbsR2 = true };
        }
        // Cả dòng: 1:3
        if (ParseRowPart(f, i, out r1, out ar1, out j) && j < f.Length && f[j] == ':' && ParseRowPart(f, j + 1, out int rr2, out bool arr2, out int kr)
            && (kr >= f.Length || !IsNameChar(f[kr])))
        {
            end = kr;
            return new XlToken { Type = XlTokenType.Ref, Kind = XlRefKind.Rows, C1 = 0, C2 = PaWorksheet.MaxCols - 1, R1 = r1, R2 = rr2, AbsR1 = ar1, AbsR2 = arr2, AbsC1 = true, AbsC2 = true };
        }
        return null;
    }

    private static bool ParseColPart(string f, int i, out int col, out bool abs, out int end)
    {
        col = -1;
        abs = false;
        end = i;
        int j = i;
        if (j < f.Length && f[j] == '$')
        {
            abs = true;
            j++;
        }
        int s = j;
        while (j < f.Length && j - s < 4 && (f[j] >= 'A' && f[j] <= 'Z' || f[j] >= 'a' && f[j] <= 'z'))
        {
            j++;
        }
        if (j == s || j - s > 3)
        {
            return false;
        }
        col = PaAddress.ParseColumn(f.Substring(s, j - s));
        end = j;
        return col >= 0;
    }

    private static bool ParseRowPart(string f, int i, out int row, out bool abs, out int end)
    {
        row = -1;
        abs = false;
        end = i;
        int j = i;
        if (j < f.Length && f[j] == '$')
        {
            abs = true;
            j++;
        }
        int s = j;
        while (j < f.Length && char.IsDigit(f[j]))
        {
            j++;
        }
        if (j == s || j - s > 7 || !int.TryParse(f.Substring(s, j - s), NumberStyles.None, CultureInfo.InvariantCulture, out int r) || r < 1 || r > PaWorksheet.MaxRows)
        {
            return false;
        }
        row = r - 1;
        end = j;
        return true;
    }

    private static bool ParseCellPart(string f, int i, out int row, out int col, out bool absRow, out bool absCol, out int end)
    {
        row = -1;
        absRow = false;
        end = i;
        if (!ParseColPart(f, i, out col, out absCol, out int j))
        {
            return false;
        }
        if (!ParseRowPart(f, j, out row, out absRow, out int k))
        {
            return false;
        }
        end = k;
        return true;
    }

    // ------------------------------------------------------------------ dựng cây

    internal static XlNode Parse(string formula)
    {
        List<XlToken> tokens = Tokenize(formula).Where(t => t.Type != XlTokenType.Space).ToList();
        if (tokens.Count == 0)
        {
            throw new XlFormulaException("Công thức trống.");
        }
        Parser parser = new Parser(tokens);
        XlNode node = parser.Compare();
        if (parser.Pos < tokens.Count)
        {
            throw new XlFormulaException("Thừa \"" + tokens[parser.Pos].Text + "\" trong công thức.");
        }
        return node;
    }

    // Kiểm tra cú pháp; trả null nếu hợp lệ, ngược lại là thông báo lỗi.
    public static string Validate(string formula)
    {
        try
        {
            Parse(formula);
            return null;
        }
        catch (XlFormulaException ex)
        {
            return ex.Message;
        }
    }

    private sealed class Parser
    {
        private readonly List<XlToken> _t;

        public int Pos;

        public Parser(List<XlToken> tokens)
        {
            _t = tokens;
        }

        private XlToken Peek => Pos < _t.Count ? _t[Pos] : null;

        private bool IsOp(params string[] ops) => Peek != null && Peek.Type == XlTokenType.Op && ops.Contains(Peek.Text);

        public XlNode Compare()
        {
            XlNode left = Concat();
            while (IsOp("=", "<>", "<", ">", "<=", ">="))
            {
                string op = _t[Pos++].Text;
                left = new XlBinaryNode { Op = op, A = left, B = Concat() };
            }
            return left;
        }

        private XlNode Concat()
        {
            XlNode left = Additive();
            while (IsOp("&"))
            {
                Pos++;
                left = new XlBinaryNode { Op = "&", A = left, B = Additive() };
            }
            return left;
        }

        private XlNode Additive()
        {
            XlNode left = Multiplicative();
            while (IsOp("+", "-"))
            {
                string op = _t[Pos++].Text;
                left = new XlBinaryNode { Op = op, A = left, B = Multiplicative() };
            }
            return left;
        }

        private XlNode Multiplicative()
        {
            XlNode left = Power();
            while (IsOp("*", "/"))
            {
                string op = _t[Pos++].Text;
                left = new XlBinaryNode { Op = op, A = left, B = Power() };
            }
            return left;
        }

        private XlNode Power()
        {
            XlNode left = Unary();
            while (IsOp("^"))
            {
                Pos++;
                left = new XlBinaryNode { Op = "^", A = left, B = Unary() };
            }
            return left;
        }

        // Excel: dấu âm đứng trước ưu tiên hơn luỹ thừa (=-2^2 bằng 4).
        private XlNode Unary()
        {
            if (IsOp("-", "+"))
            {
                char op = _t[Pos++].Text[0];
                XlNode inner = Unary();
                return op == '+' ? inner : new XlUnaryNode { Op = '-', A = inner };
            }
            XlNode node = Primary();
            while (IsOp("%"))
            {
                Pos++;
                node = new XlUnaryNode { Op = '%', A = node };
            }
            return node;
        }

        private XlNode Primary()
        {
            XlToken t = Peek ?? throw new XlFormulaException("Công thức thiếu phần cuối.");
            Pos++;
            switch (t.Type)
            {
                case XlTokenType.Number:
                    return new XlConstNode { Value = double.Parse(t.Text, NumberStyles.Float, CultureInfo.InvariantCulture) };
                case XlTokenType.String:
                    return new XlConstNode { Value = t.Sheet };
                case XlTokenType.Bool:
                    return new XlConstNode { Value = string.Equals(t.Text, "TRUE", StringComparison.OrdinalIgnoreCase) };
                case XlTokenType.Error:
                    return new XlConstNode { Value = XlError.Parse(t.Text) };
                case XlTokenType.Ref:
                    return new XlRefNode { Sheet = t.Sheet, R1 = t.R1, C1 = t.C1, R2 = t.R2, C2 = t.C2, IsRange = t.Kind != XlRefKind.Cell };
                case XlTokenType.Name:
                    return new XlNameNode { Name = t.Text };
                case XlTokenType.LParen:
                {
                    XlNode inner = Compare();
                    Expect(XlTokenType.RParen, ")");
                    return inner;
                }
                case XlTokenType.Func:
                {
                    string name = t.Text.ToUpperInvariant();
                    foreach (string prefix in new[] { "_XLFN._XLWS.", "_XLFN.", "_XLWS." })
                    {
                        if (name.StartsWith(prefix, StringComparison.Ordinal))
                        {
                            name = name.Substring(prefix.Length);
                        }
                    }
                    Expect(XlTokenType.LParen, "(");
                    List<XlNode> args = new List<XlNode>();
                    if (Peek != null && Peek.Type == XlTokenType.RParen)
                    {
                        Pos++;
                        return new XlFuncNode { Name = name, Args = args.ToArray() };
                    }
                    while (true)
                    {
                        if (Peek != null && (Peek.Type == XlTokenType.Sep || Peek.Type == XlTokenType.RParen))
                        {
                            args.Add(new XlMissingNode());
                        }
                        else
                        {
                            args.Add(Compare());
                        }
                        XlToken next = Peek ?? throw new XlFormulaException("Thiếu dấu ) của hàm " + name + ".");
                        Pos++;
                        if (next.Type == XlTokenType.RParen)
                        {
                            break;
                        }
                        if (next.Type != XlTokenType.Sep)
                        {
                            throw new XlFormulaException("Thiếu dấu phẩy giữa các đối số của hàm " + name + ".");
                        }
                    }
                    return new XlFuncNode { Name = name, Args = args.ToArray() };
                }
                default:
                    throw new XlFormulaException("Không hiểu \"" + t.Text + "\" trong công thức.");
            }
        }

        private void Expect(XlTokenType type, string text)
        {
            if (Peek == null || Peek.Type != type)
            {
                throw new XlFormulaException("Thiếu \"" + text + "\" trong công thức.");
            }
            Pos++;
        }
    }

    // ------------------------------------------------------------------ viết lại tham chiếu

    public static string RefText(XlToken t)
    {
        string sheet = t.Sheet == null ? string.Empty : PaAddress.QuoteSheet(t.Sheet) + "!";
        if (t.Broken)
        {
            return sheet + "#REF!";
        }
        switch (t.Kind)
        {
            case XlRefKind.Cols:
                return sheet + (t.AbsC1 ? "$" : "") + PaAddress.ColumnName(t.C1) + ":" + (t.AbsC2 ? "$" : "") + PaAddress.ColumnName(t.C2);
            case XlRefKind.Rows:
                return sheet + (t.AbsR1 ? "$" : "") + (t.R1 + 1) + ":" + (t.AbsR2 ? "$" : "") + (t.R2 + 1);
            default:
                string a = (t.AbsC1 ? "$" : "") + PaAddress.ColumnName(t.C1) + (t.AbsR1 ? "$" : "") + (t.R1 + 1).ToString(CultureInfo.InvariantCulture);
                if (t.Kind == XlRefKind.Cell)
                {
                    return sheet + a;
                }
                return sheet + a + ":" + (t.AbsC2 ? "$" : "") + PaAddress.ColumnName(t.C2) + (t.AbsR2 ? "$" : "") + (t.R2 + 1).ToString(CultureInfo.InvariantCulture);
        }
    }

    // Đổi từng token tham chiếu (map trả false = giữ nguyên chữ cũ); các token khác giữ nguyên.
    public static string Rewrite(string formula, Func<XlToken, bool> map)
    {
        List<XlToken> tokens = Tokenize(formula);
        StringBuilder sb = new StringBuilder();
        bool changed = false;
        foreach (XlToken t in tokens)
        {
            if (t.Type == XlTokenType.Ref && map(t))
            {
                sb.Append(RefText(t));
                changed = true;
            }
            else
            {
                sb.Append(t.Text);
            }
        }
        return changed ? sb.ToString() : formula;
    }

    // Chép công thức sang ô lệch (dr, dc): phần tương đối dời theo, phần có $ giữ nguyên (như Excel).
    public static string Shift(string formula, int dr, int dc)
    {
        if (dr == 0 && dc == 0)
        {
            return formula;
        }
        return Rewrite(formula, t =>
        {
            if (t.Kind != XlRefKind.Cols)
            {
                if (!t.AbsR1) t.R1 += dr;
                if (!t.AbsR2) t.R2 += dr;
            }
            if (t.Kind != XlRefKind.Rows)
            {
                if (!t.AbsC1) t.C1 += dc;
                if (!t.AbsC2) t.C2 += dc;
            }
            if (t.R1 < 0 || t.C1 < 0 || t.R2 < 0 || t.C2 < 0 || t.R2 >= PaWorksheet.MaxRows || t.C2 >= PaWorksheet.MaxCols || t.R1 >= PaWorksheet.MaxRows || t.C1 >= PaWorksheet.MaxCols)
            {
                t.Broken = true;
            }
            return true;
        });
    }

    // Chèn (count > 0) hoặc xoá (count < 0) dòng/cột trên sheet target, công thức nằm trên sheet own.
    public static string InsertDelete(string formula, string ownSheet, string targetSheet, bool rows, int index, int count)
    {
        return Rewrite(formula, t =>
        {
            string sheet = t.Sheet ?? ownSheet;
            if (!string.Equals(sheet, targetSheet, StringComparison.OrdinalIgnoreCase))
            {
                return false;
            }
            if (rows && t.Kind == XlRefKind.Cols || !rows && t.Kind == XlRefKind.Rows)
            {
                return false;
            }
            int a = rows ? t.R1 : t.C1;
            int b = rows ? t.R2 : t.C2;
            if (!AdjustSpan(ref a, ref b, index, count, t.Kind == XlRefKind.Cell))
            {
                t.Broken = true;
                return true;
            }
            if (a == (rows ? t.R1 : t.C1) && b == (rows ? t.R2 : t.C2))
            {
                return false;
            }
            if (rows)
            {
                t.R1 = a;
                t.R2 = b;
            }
            else
            {
                t.C1 = a;
                t.C2 = b;
            }
            return true;
        });
    }

    // Cắt – dán vùng src của sheet srcSheet sang sheet destSheet, lệch (dr, dc): tham chiếu tới ô trong vùng dời theo
    // (như Excel); tham chiếu vùng chỉ dời khi nằm trọn trong vùng cắt, cả cột / cả dòng thì không.
    // origSheet: sheet mà tham chiếu không ghi tên sheet đang hiểu theo; ownSheet: sheet công thức nằm sau khi dán
    // (công thức vừa bị cắt sang sheet khác thì hai sheet này khác nhau: tham chiếu cũ được ghi rõ tên sheet).
    public static string MoveRefs(string formula, string origSheet, string ownSheet, string srcSheet, PaRange src, string destSheet, int dr, int dc)
    {
        return Rewrite(formula, t =>
        {
            if (t.Broken)
            {
                return false;
            }
            string resolved = t.Sheet ?? origSheet;
            if (resolved == null)
            {
                return false;
            }
            bool changed = false;
            if ((t.Kind == XlRefKind.Cell || t.Kind == XlRefKind.Range) && string.Equals(resolved, srcSheet, StringComparison.OrdinalIgnoreCase)
                && src.Contains(t.R1, t.C1) && src.Contains(t.R2, t.C2))
            {
                changed = dr != 0 || dc != 0 || !string.Equals(srcSheet, destSheet, StringComparison.OrdinalIgnoreCase);
                t.R1 += dr;
                t.R2 += dr;
                t.C1 += dc;
                t.C2 += dc;
                if (t.R1 < 0 || t.C1 < 0 || t.R2 < 0 || t.C2 < 0 || t.R1 >= PaWorksheet.MaxRows || t.R2 >= PaWorksheet.MaxRows || t.C1 >= PaWorksheet.MaxCols || t.C2 >= PaWorksheet.MaxCols)
                {
                    t.Broken = true;
                }
                resolved = destSheet;
            }
            bool own = string.Equals(resolved, ownSheet, StringComparison.OrdinalIgnoreCase);
            if (t.Sheet == null ? !own : !string.Equals(t.Sheet, resolved, StringComparison.OrdinalIgnoreCase))
            {
                t.Sheet = resolved;
                changed = true;
            }
            return changed;
        });
    }

    // Dời đoạn [a, b] khi chèn/xoá |count| vị trí tại index. false = đoạn bị xoá hết.
    // Chèn vào giữa vùng thì vùng nở ra (như Excel); chèn ngay trên vùng thì cả vùng dời xuống.
    public static bool AdjustSpan(ref int a, ref int b, int index, int count, bool single)
    {
        if (count > 0)
        {
            if (a >= index)
            {
                a += count;
                b += count;
            }
            else if (b >= index && !single)
            {
                b += count;
            }
            return true;
        }
        int n = -count;
        int delEnd = index + n - 1;
        if (b < index)
        {
            return true;
        }
        if (a > delEnd)
        {
            a -= n;
            b -= n;
            return true;
        }
        // Có giao với vùng xoá.
        if (a >= index && b <= delEnd)
        {
            return false;
        }
        int newA = a < index ? a : index;
        int newB = b > delEnd ? b - n : index - 1;
        a = newA;
        b = newB;
        return b >= a;
    }

    public static string RenameSheet(string formula, string oldName, string newName)
    {
        return Rewrite(formula, t =>
        {
            if (t.Sheet != null && string.Equals(t.Sheet, oldName, StringComparison.OrdinalIgnoreCase))
            {
                t.Sheet = newName;
                return true;
            }
            return false;
        });
    }

    // Công thức có nhắc tới sheet này không (để cảnh báo trước khi xoá sheet).
    public static bool UsesSheet(string formula, string sheet)
    {
        try
        {
            return Tokenize(formula).Any(t => t.Type == XlTokenType.Ref && t.Sheet != null && string.Equals(t.Sheet, sheet, StringComparison.OrdinalIgnoreCase));
        }
        catch (XlFormulaException)
        {
            return false;
        }
    }
}
