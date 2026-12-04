using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using Newtonsoft.Json;

namespace Models.PhuongAn;

// Phương án kiểu "bảng tính trong phần mềm": một sổ tính (nhiều sheet) do phần mềm tự tính, không cần Excel.
// Cất dạng JSON {"kind":"sheet",...} trong cột Definition (mẫu) / DefinitionSnapshot (bản riêng của hồ sơ).
// Toạ độ trong bộ nhớ đều đếm từ 0; địa chỉ chữ (A1, B3:F20) theo kiểu Excel.
public sealed class PaWorkbook
{
    [JsonProperty("kind", Order = 0)] public string Kind { get; set; } = PaSheet.Kind;

    [JsonProperty("source", Order = 1, NullValueHandling = NullValueHandling.Ignore)] public string SourceFileName { get; set; }

    [JsonProperty("active", Order = 2)] public int ActiveSheet { get; set; }

    // Phông mặc định của sổ tính (lấy từ file Excel; mặc định như Excel tiếng Việt thường dùng).
    [JsonProperty("font", Order = 2)] public string DefaultFontName { get; set; } = "Times New Roman";

    [JsonProperty("fsize", Order = 2)] public float DefaultFontSize { get; set; } = 12f;

    [JsonProperty("styles", Order = 3, ObjectCreationHandling = ObjectCreationHandling.Replace)] public List<PaCellStyle> Styles { get; set; } = new List<PaCellStyle> { new PaCellStyle() };

    [JsonProperty("tables", Order = 4, ObjectCreationHandling = ObjectCreationHandling.Replace)] public List<PaSheetTable> Tables { get; set; } = new List<PaSheetTable>();

    [JsonProperty("names", Order = 5, ObjectCreationHandling = ObjectCreationHandling.Replace)] public List<PaSheetName> Names { get; set; } = new List<PaSheetName>();

    // Tên vùng (Defined Names) mang theo từ file Excel: tên -> tham chiếu, dùng được trong công thức.
    [JsonProperty("xlnames", Order = 6, ObjectCreationHandling = ObjectCreationHandling.Replace)] public Dictionary<string, string> ExcelNames { get; set; } = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);

    [JsonProperty("sheets", Order = 7, ObjectCreationHandling = ObjectCreationHandling.Replace)] public List<PaWorksheet> Sheets { get; set; } = new List<PaWorksheet>();

    // Chỉ ở sổ tính của hồ sơ: ô / bảng đặt tên của mẫu ở lần nhận gần nhất (PaSheetEdit.NameBaseline), để lần sau
    // biết tên nào mẫu thật sự đổi; tên mẫu không đổi mà hồ sơ đã tự chỉnh thì giữ của hồ sơ. null = chưa ghi.
    [JsonProperty("tplnames", Order = 8, NullValueHandling = NullValueHandling.Ignore)] public Dictionary<string, string> TemplateNames { get; set; }


    [OnDeserialized]
    private void OnDeserialized(StreamingContext context)
    {
        if (Styles == null || Styles.Count == 0)
        {
            Styles = new List<PaCellStyle> { new PaCellStyle() };
        }
        Tables ??= new List<PaSheetTable>();
        Names ??= new List<PaSheetName>();
        Sheets ??= new List<PaWorksheet>();
        ExcelNames = new Dictionary<string, string>(ExcelNames ?? new Dictionary<string, string>(), StringComparer.OrdinalIgnoreCase);
    }

    public PaWorksheet Sheet(string name)
    {
        return Sheets.FirstOrDefault(s => string.Equals(s.Name, name, StringComparison.OrdinalIgnoreCase));
    }

    public int SheetIndex(string name)
    {
        return Sheets.FindIndex(s => string.Equals(s.Name, name, StringComparison.OrdinalIgnoreCase));
    }

    public PaCellStyle Style(int index)
    {
        return index > 0 && index < Styles.Count ? Styles[index] : Styles[0];
    }

    // Trả chỉ số kiểu trong bảng kiểu (thêm mới nếu chưa có kiểu giống hệt).
    public int AddStyle(PaCellStyle style)
    {
        if (style == null || style.IsDefault)
        {
            return 0;
        }
        string key = style.Key();
        for (int i = 0; i < Styles.Count; i++)
        {
            if (Styles[i].Key() == key)
            {
                return i;
            }
        }
        Styles.Add(style);
        return Styles.Count - 1;
    }

    public PaWorkbook Clone()
    {
        return PaSheet.Deserialize(PaSheet.Serialize(this));
    }

    public PaWorksheet AddSheet(string name)
    {
        PaWorksheet sheet = new PaWorksheet { Name = name };
        Sheets.Add(sheet);
        return sheet;
    }

    // Tên sheet mới chưa trùng: "Sheet1", "Sheet2"...
    public string NewSheetName(string prefix = "Sheet")
    {
        for (int i = 1; ; i++)
        {
            string name = prefix + i.ToString(CultureInfo.InvariantCulture);
            if (Sheet(name) == null)
            {
                return name;
            }
        }
    }
}

public sealed class PaWorksheet
{
    public const int MaxRows = 1048576;

    public const int MaxCols = 16384;

    [JsonProperty("name", Order = 0)] public string Name { get; set; }

    // Số dòng/cột hiển thị (ít nhất bằng vùng đang dùng).
    [JsonProperty("rows", Order = 1)] public int RowCount { get; set; } = 100;

    [JsonProperty("cols", Order = 2)] public int ColCount { get; set; } = 26;

    // Độ rộng/cao mặc định, đơn vị điểm ảnh ở 96 dpi.
    [JsonProperty("dw", Order = 3)] public int DefaultColWidth { get; set; } = 72;

    [JsonProperty("dh", Order = 4)] public int DefaultRowHeight { get; set; } = 20;

    [JsonProperty("cw", Order = 5, ObjectCreationHandling = ObjectCreationHandling.Replace)] public Dictionary<int, int> ColWidths { get; set; } = new Dictionary<int, int>();

    [JsonProperty("rh", Order = 6, ObjectCreationHandling = ObjectCreationHandling.Replace)] public Dictionary<int, int> RowHeights { get; set; } = new Dictionary<int, int>();

    [JsonProperty("hr", Order = 7, ObjectCreationHandling = ObjectCreationHandling.Replace)] public List<int> HiddenRows { get; set; } = new List<int>();

    [JsonProperty("hc", Order = 8, ObjectCreationHandling = ObjectCreationHandling.Replace)] public List<int> HiddenCols { get; set; } = new List<int>();

    [JsonProperty("merge", Order = 9, ObjectCreationHandling = ObjectCreationHandling.Replace)] public List<string> Merges { get; set; } = new List<string>();

    [JsonProperty("fr", Order = 10)] public int FrozenRows { get; set; }

    [JsonProperty("fc", Order = 11)] public int FrozenCols { get; set; }

    [JsonIgnore] public Dictionary<long, PaCell> Cells { get; private set; } = new Dictionary<long, PaCell>();

    [JsonProperty("cells", Order = 12, ObjectCreationHandling = ObjectCreationHandling.Replace)]
    public List<PaCellJson> CellsJson
    {
        get
        {
            return Cells.OrderBy(p => p.Key).Where(p => !p.Value.IsEmpty || p.Value.Style != 0).Select(p => PaCellJson.From(Row(p.Key), Col(p.Key), p.Value)).ToList();
        }
        set
        {
            Cells = new Dictionary<long, PaCell>();
            foreach (PaCellJson item in value ?? new List<PaCellJson>())
            {
                Cells[Key(item.Row, item.Col)] = item.ToCell();
            }
        }
    }

    [OnDeserialized]
    private void OnDeserialized(StreamingContext context)
    {
        ColWidths ??= new Dictionary<int, int>();
        RowHeights ??= new Dictionary<int, int>();
        HiddenRows ??= new List<int>();
        HiddenCols ??= new List<int>();
        Merges ??= new List<string>();
    }

    // Thay toàn bộ ô (dùng khi chèn/xoá dòng cột).
    public void SetCells(Dictionary<long, PaCell> cells)
    {
        Cells = cells ?? new Dictionary<long, PaCell>();
    }

    public static long Key(int row, int col) => ((long)row << 14) | (uint)col;

    public static int Row(long key) => (int)(key >> 14);

    public static int Col(long key) => (int)(key & 0x3FFF);

    public PaCell Get(int row, int col)
    {
        return Cells.TryGetValue(Key(row, col), out PaCell cell) ? cell : null;
    }

    public PaCell GetOrAdd(int row, int col)
    {
        long key = Key(row, col);
        if (!Cells.TryGetValue(key, out PaCell cell))
        {
            cell = new PaCell();
            Cells[key] = cell;
            if (row >= RowCount)
            {
                RowCount = row + 1;
            }
            if (col >= ColCount)
            {
                ColCount = col + 1;
            }
        }
        return cell;
    }

    public void Remove(int row, int col)
    {
        Cells.Remove(Key(row, col));
    }

    public int ColWidth(int col) => ColWidths.TryGetValue(col, out int w) ? w : DefaultColWidth;

    public int RowHeight(int row) => RowHeights.TryGetValue(row, out int h) ? h : DefaultRowHeight;

    public bool IsRowHidden(int row) => HiddenRows.Contains(row);

    // Vùng đang có dữ liệu (dòng/cột cuối cùng có ô, đếm từ 0); -1 nếu sheet trống.
    // Tính từ ô, không ghi vào JSON (trước đây bị ghi kèm, mỗi lần lưu phải quét lại mọi ô).
    [JsonIgnore] public int LastRow => Cells.Count == 0 ? -1 : Cells.Keys.Max(k => Row(k));

    [JsonIgnore] public int LastCol => Cells.Count == 0 ? -1 : Cells.Keys.Max(k => Col(k));

    public List<PaRange> MergeRanges()
    {
        List<PaRange> list = new List<PaRange>();
        foreach (string text in Merges)
        {
            if (PaRange.TryParse(text, out PaRange range))
            {
                list.Add(range);
            }
        }
        return list;
    }

    public override string ToString() => Name;
}

public sealed class PaCell
{
    // Công thức không kèm dấu "=" (null nếu là hằng).
    public string Formula { get; set; }

    // Hằng: double, string, bool; null = ô trống.
    public object Value { get; set; }

    public int Style { get; set; }

    // Kết quả tính của ô công thức (double, string, bool, XlError, null).
    [JsonIgnore] public object Result { get; set; }

    [JsonIgnore] internal XlNode Parsed { get; set; }

    [JsonIgnore] internal string ParsedText { get; set; }

    // Lỗi cú pháp của công thức (null nếu không lỗi); ô khi đó có kết quả #NAME?.
    [JsonIgnore] public string FormulaError { get; internal set; }

    [JsonIgnore] internal int Stamp { get; set; }

    [JsonIgnore] internal bool Busy { get; set; }

    [JsonIgnore] public bool IsFormula => Formula != null;

    [JsonIgnore] public bool IsEmpty => Formula == null && (Value == null || Value is string s && s.Length == 0);

    // Giá trị để tính/hiển thị: kết quả của công thức, hoặc hằng.
    [JsonIgnore] public object Current => Formula != null ? Result : Value;

    public PaCell Clone()
    {
        return new PaCell { Formula = Formula, Value = Value, Style = Style };
    }
}

// Dạng gọn của một ô khi cất JSON.
public sealed class PaCellJson
{
    [JsonProperty("r", Order = 0)] public int Row { get; set; }

    [JsonProperty("c", Order = 1)] public int Col { get; set; }

    [JsonProperty("f", Order = 2, NullValueHandling = NullValueHandling.Ignore)] public string Formula { get; set; }

    [JsonProperty("n", Order = 3, NullValueHandling = NullValueHandling.Ignore)] public double? Number { get; set; }

    [JsonProperty("t", Order = 4, NullValueHandling = NullValueHandling.Ignore)] public string Text { get; set; }

    [JsonProperty("b", Order = 5, NullValueHandling = NullValueHandling.Ignore)] public bool? Bool { get; set; }

    [JsonProperty("s", Order = 6, DefaultValueHandling = DefaultValueHandling.Ignore)] public int Style { get; set; }

    public static PaCellJson From(int row, int col, PaCell cell)
    {
        PaCellJson json = new PaCellJson { Row = row, Col = col, Formula = cell.Formula, Style = cell.Style };
        if (cell.Formula == null)
        {
            switch (cell.Value)
            {
                case double d:
                    json.Number = d;
                    break;
                case bool b:
                    json.Bool = b;
                    break;
                case string s:
                    json.Text = s;
                    break;
            }
        }
        return json;
    }

    public PaCell ToCell()
    {
        PaCell cell = new PaCell { Formula = Formula, Style = Style };
        if (Formula == null)
        {
            cell.Value = Number.HasValue ? Number.Value : Bool.HasValue ? Bool.Value : (object)Text;
        }
        return cell;
    }
}

public sealed class PaCellStyle
{
    // Định dạng số kiểu Excel (mã gốc tiếng Anh: "#,##0", "0.0%", "dd/mm/yyyy"); null = General.
    [JsonProperty("fmt", NullValueHandling = NullValueHandling.Ignore)] public string NumberFormat { get; set; }

    [JsonProperty("b", DefaultValueHandling = DefaultValueHandling.Ignore)] public bool Bold { get; set; }

    [JsonProperty("i", DefaultValueHandling = DefaultValueHandling.Ignore)] public bool Italic { get; set; }

    [JsonProperty("u", DefaultValueHandling = DefaultValueHandling.Ignore)] public bool Underline { get; set; }

    [JsonProperty("st", DefaultValueHandling = DefaultValueHandling.Ignore)] public bool Strike { get; set; }

    [JsonProperty("font", NullValueHandling = NullValueHandling.Ignore)] public string FontName { get; set; }

    [JsonProperty("size", DefaultValueHandling = DefaultValueHandling.Ignore)] public float FontSize { get; set; }

    // Màu "#RRGGBB"; null = mặc định.
    [JsonProperty("color", NullValueHandling = NullValueHandling.Ignore)] public string FontColor { get; set; }

    [JsonProperty("fill", NullValueHandling = NullValueHandling.Ignore)] public string Fill { get; set; }

    // "left" / "center" / "right"; null = theo kiểu giá trị (số canh phải, chữ canh trái).
    [JsonProperty("ha", NullValueHandling = NullValueHandling.Ignore)] public string HAlign { get; set; }

    // "top" / "middle" / "bottom"; null = dưới (như Excel).
    [JsonProperty("va", NullValueHandling = NullValueHandling.Ignore)] public string VAlign { get; set; }

    [JsonProperty("wrap", DefaultValueHandling = DefaultValueHandling.Ignore)] public bool Wrap { get; set; }

    [JsonProperty("ind", DefaultValueHandling = DefaultValueHandling.Ignore)] public int Indent { get; set; }

    // Viền: 0 không, 1 mảnh, 2 đậm, 3 đôi, 4 nét đứt.
    [JsonProperty("bl", DefaultValueHandling = DefaultValueHandling.Ignore)] public int BorderLeft { get; set; }

    [JsonProperty("bt", DefaultValueHandling = DefaultValueHandling.Ignore)] public int BorderTop { get; set; }

    [JsonProperty("br", DefaultValueHandling = DefaultValueHandling.Ignore)] public int BorderRight { get; set; }

    [JsonProperty("bb", DefaultValueHandling = DefaultValueHandling.Ignore)] public int BorderBottom { get; set; }

    [JsonIgnore] public bool IsDefault => Key() == DefaultKey;

    private static readonly string DefaultKey = new PaCellStyle().Key();

    public string Key()
    {
        StringBuilder sb = new StringBuilder();
        sb.Append(NumberFormat).Append('|').Append(Bold ? 1 : 0).Append(Italic ? 1 : 0).Append(Underline ? 1 : 0).Append(Strike ? 1 : 0)
            .Append('|').Append(FontName).Append('|').Append(FontSize.ToString(CultureInfo.InvariantCulture))
            .Append('|').Append(FontColor).Append('|').Append(Fill).Append('|').Append(HAlign).Append('|').Append(VAlign)
            .Append('|').Append(Wrap ? 1 : 0).Append('|').Append(Indent)
            .Append('|').Append(BorderLeft).Append(BorderTop).Append(BorderRight).Append(BorderBottom);
        return sb.ToString();
    }

    public PaCellStyle Clone()
    {
        return (PaCellStyle)MemberwiseClone();
    }

    [JsonIgnore] public bool IsGeneralFormat => string.IsNullOrEmpty(NumberFormat) || string.Equals(NumberFormat, "General", StringComparison.OrdinalIgnoreCase);
}

// Vùng ô đặt tên để chèn cả bảng vào Word bằng khoá [Bảng.Tên], hoặc dòng mẫu [Tên.STT] / [Tên.<tiêu đề cột>].
public sealed class PaSheetTable
{
    [JsonProperty("name", Order = 0)] public string Name { get; set; }

    [JsonProperty("sheet", Order = 1)] public string Sheet { get; set; }

    [JsonProperty("range", Order = 2)] public string Range { get; set; }

    // Số dòng tiêu đề ở đầu vùng (in đậm, lặp lại khi sang trang).
    [JsonProperty("header", Order = 3)] public int HeaderRows { get; set; } = 1;

    // Cột (đếm từ 0, tính trong vùng) dùng để bỏ dòng: dòng nào ô cột này trống hoặc bằng 0 thì không đưa vào Word.
    // -1: chỉ bỏ dòng trống hoàn toàn.
    [JsonProperty("skip", Order = 4)] public int SkipColumn { get; set; } = -1;

    // Tên cột cho dòng mẫu [Tên.Cột] khi vùng không có dòng tiêu đề (theo thứ tự cột trong vùng); null = đánh số 1, 2...
    [JsonProperty("cols", Order = 5, NullValueHandling = NullValueHandling.Ignore)] public List<string> ColumnNames { get; set; }

    public PaSheetTable Clone()
    {
        PaSheetTable copy = (PaSheetTable)MemberwiseClone();
        copy.ColumnNames = ColumnNames?.ToList();
        return copy;
    }
}

// Ô đặt tên để điền Word bằng khoá [Tên] (số có thêm [Tên bằng chữ]).
public sealed class PaSheetName
{
    [JsonProperty("name", Order = 0)] public string Name { get; set; }

    [JsonProperty("sheet", Order = 1)] public string Sheet { get; set; }

    [JsonProperty("cell", Order = 2)] public string Cell { get; set; }

    public PaSheetName Clone() => (PaSheetName)MemberwiseClone();
}

// Vùng chữ nhật (đếm từ 0, gồm cả hai đầu).
public struct PaRange
{
    public int Row1;

    public int Col1;

    public int Row2;

    public int Col2;

    public PaRange(int row1, int col1, int row2, int col2)
    {
        Row1 = Math.Min(row1, row2);
        Row2 = Math.Max(row1, row2);
        Col1 = Math.Min(col1, col2);
        Col2 = Math.Max(col1, col2);
    }

    public int Rows => Row2 - Row1 + 1;

    public int Cols => Col2 - Col1 + 1;

    public bool IsSingle => Row1 == Row2 && Col1 == Col2;

    public bool Contains(int row, int col) => row >= Row1 && row <= Row2 && col >= Col1 && col <= Col2;

    public bool Intersects(PaRange other) => !(other.Row2 < Row1 || other.Row1 > Row2 || other.Col2 < Col1 || other.Col1 > Col2);

    public override string ToString()
    {
        string a = PaAddress.Cell(Row1, Col1);
        return IsSingle ? a : a + ":" + PaAddress.Cell(Row2, Col2);
    }

    public static bool TryParse(string text, out PaRange range)
    {
        range = default;
        if (string.IsNullOrWhiteSpace(text))
        {
            return false;
        }
        string[] parts = text.Replace("$", string.Empty).Trim().Split(':');
        if (parts.Length > 2 || !PaAddress.TryParseCell(parts[0], out int r1, out int c1))
        {
            return false;
        }
        int r2 = r1, c2 = c1;
        if (parts.Length == 2 && !PaAddress.TryParseCell(parts[1], out r2, out c2))
        {
            return false;
        }
        range = new PaRange(r1, c1, r2, c2);
        return true;
    }
}

public static class PaAddress
{
    public static string ColumnName(int col)
    {
        StringBuilder sb = new StringBuilder();
        int n = col + 1;
        while (n > 0)
        {
            int m = (n - 1) % 26;
            sb.Insert(0, (char)('A' + m));
            n = (n - 1) / 26;
        }
        return sb.ToString();
    }

    public static string Cell(int row, int col) => ColumnName(col) + (row + 1).ToString(CultureInfo.InvariantCulture);

    // "-1" nếu không phải tên cột hợp lệ.
    public static int ParseColumn(string letters)
    {
        if (string.IsNullOrEmpty(letters) || letters.Length > 3)
        {
            return -1;
        }
        int n = 0;
        foreach (char ch in letters.ToUpperInvariant())
        {
            if (ch < 'A' || ch > 'Z')
            {
                return -1;
            }
            n = n * 26 + (ch - 'A' + 1);
        }
        return n - 1 < PaWorksheet.MaxCols ? n - 1 : -1;
    }

    public static bool TryParseCell(string text, out int row, out int col)
    {
        row = col = -1;
        string s = (text ?? string.Empty).Replace("$", string.Empty).Trim();
        int i = 0;
        while (i < s.Length && char.IsLetter(s[i]))
        {
            i++;
        }
        if (i == 0 || i == s.Length)
        {
            return false;
        }
        col = ParseColumn(s.Substring(0, i));
        if (col < 0 || !int.TryParse(s.Substring(i), NumberStyles.None, CultureInfo.InvariantCulture, out int r) || r < 1 || r > PaWorksheet.MaxRows)
        {
            return false;
        }
        row = r - 1;
        return true;
    }

    // Tên sheet trong công thức: thêm nháy đơn khi có dấu cách / ký tự đặc biệt / bắt đầu bằng số.
    public static string QuoteSheet(string name)
    {
        bool plain = name.Length > 0 && !char.IsDigit(name[0]) && name.All(ch => char.IsLetterOrDigit(ch) || ch == '_' || ch == '.')
            && !TryParseCell(name, out _, out _);
        return plain ? name : "'" + name.Replace("'", "''") + "'";
    }
}

public static class PaSheet
{
    public const string Kind = "sheet";

    // Cột SchemaVersion của mẫu / phương án.
    public const int SchemaVersion = 1;

    public const string TablePrefix = "Bảng.";

    public static bool IsSheet(string definition)
    {
        if (string.IsNullOrEmpty(definition))
        {
            return false;
        }
        // Đọc nhanh phần đầu thay vì phân tích cả JSON (bản có thể lớn).
        int index = definition.IndexOf("\"kind\"", StringComparison.Ordinal);
        if (index < 0 || index > 200)
        {
            return false;
        }
        int colon = definition.IndexOf(':', index);
        int quote1 = colon < 0 ? -1 : definition.IndexOf('"', colon);
        int quote2 = quote1 < 0 ? -1 : definition.IndexOf('"', quote1 + 1);
        return quote2 > 0 && definition.Substring(quote1 + 1, quote2 - quote1 - 1) == Kind;
    }

    public static string Serialize(PaWorkbook book)
    {
        return JsonConvert.SerializeObject(book, Formatting.None);
    }

    public static PaWorkbook Deserialize(string json)
    {
        PaWorkbook book;
        try
        {
            book = JsonConvert.DeserializeObject<PaWorkbook>(json);
        }
        catch (JsonException ex)
        {
            throw new PaFormulaException("Dữ liệu bảng tính bị hỏng, không đọc được: " + ex.Message);
        }
        if (book == null || book.Kind != Kind)
        {
            throw new PaFormulaException("Không phải dữ liệu bảng tính.");
        }
        if (book.Sheets.Count == 0)
        {
            book.AddSheet("Sheet1");
        }
        return book;
    }

    // Sổ tính trống một sheet.
    public static PaWorkbook NewBook()
    {
        PaWorkbook book = new PaWorkbook();
        book.AddSheet("Sheet1");
        return book;
    }

    // Tên bảng/ô cho Word: bỏ ngoặc vuông, dấu chấm đầu/cuối, khoảng trắng thừa.
    public static string CleanName(string name)
    {
        string s = string.Join(" ", (name ?? string.Empty).Replace('[', ' ').Replace(']', ' ').Split(new[] { ' ', '\t', '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries));
        return s.Trim('.', ' ', ':');
    }
}
