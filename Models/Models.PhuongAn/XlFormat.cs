using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;

namespace Models.PhuongAn;

// Hiển thị giá trị theo mã định dạng số của Excel (mã gốc tiếng Anh: "#,##0.00", "0%", "dd/mm/yyyy"),
// nhưng dấu xuất ra theo kiểu Việt: phẩy thập phân, chấm phân cách nghìn.
// Cùng một hàm dùng cho lưới, hàm TEXT và giá trị điền Word -> in ra đúng như thấy trên màn hình.
public static class XlFormat
{
    private static readonly ConcurrentDictionary<string, Section[]> Cache = new ConcurrentDictionary<string, Section[]>();

    private static readonly string[] WeekDays = { "Chủ nhật", "Thứ hai", "Thứ ba", "Thứ tư", "Thứ năm", "Thứ sáu", "Thứ bảy" };

    private static readonly string[] WeekDaysShort = { "CN", "T2", "T3", "T4", "T5", "T6", "T7" };

    public static string Format(object value, string code)
    {
        switch (value)
        {
            case null:
                return string.Empty;
            case XlError error:
                return error.Text;
            case bool b:
                return b ? "TRUE" : "FALSE";
            case string s:
                return FormatText(s, code);
            case double d:
                return FormatNumber(d, code);
            default:
                return Convert.ToString(value, CultureInfo.InvariantCulture);
        }
    }

    public static bool IsGeneral(string code) => string.IsNullOrWhiteSpace(code) || string.Equals(code.Trim(), "General", StringComparison.OrdinalIgnoreCase);

    public static bool IsDate(string code)
    {
        if (IsGeneral(code))
        {
            return false;
        }
        Section[] sections = Parse(code);
        return sections.Length > 0 && sections[0].IsDate;
    }

    public static bool IsPercent(string code)
    {
        if (IsGeneral(code))
        {
            return false;
        }
        Section[] sections = Parse(code);
        return sections.Length > 0 && sections[0].Percent > 0;
    }

    // Số thập phân hiển thị của phần số dương (để cộng/trừ chữ số thập phân trên thanh công cụ).
    public static int Decimals(string code)
    {
        if (IsGeneral(code))
        {
            return -1;
        }
        Section[] sections = Parse(code);
        return sections.Length > 0 && !sections[0].IsDate && !sections[0].IsText ? sections[0].MaxDecimals : -1;
    }

    private static string FormatText(string s, string code)
    {
        if (IsGeneral(code))
        {
            return s;
        }
        Section[] sections = Parse(code);
        Section text = sections.Length >= 4 ? sections[3] : sections.FirstOrDefault(q => q.IsText);
        if (text == null)
        {
            return s;
        }
        StringBuilder sb = new StringBuilder();
        foreach (Part part in text.Parts)
        {
            sb.Append(part.Kind == PartKind.TextValue ? s : part.Literal);
        }
        return sb.ToString().Trim();
    }

    // Dạng General: tối đa khoảng 10 chữ số có nghĩa như ô Excel độ rộng chuẩn, bỏ số 0 thừa.
    public static string General(double d)
    {
        if (double.IsNaN(d) || double.IsInfinity(d))
        {
            return "#NUM!";
        }
        if (d == 0)
        {
            return "0";
        }
        double abs = Math.Abs(d);
        if (abs >= 1e15 || abs < 1e-9)
        {
            return Scientific(d, 2, 2);
        }
        int intDigits = abs < 1 ? 1 : (int)Math.Floor(Math.Log10(abs)) + 1;
        int decimals = Math.Max(0, 10 - intDigits);
        decimal m = Math.Round(ToDecimal(d), Math.Min(decimals, 28), MidpointRounding.AwayFromZero);
        return PaFormat.General(m);
    }

    // Dạng chuỗi khi nối bằng & hay đưa vào hàm chữ: tới 15 chữ số có nghĩa (như Excel).
    public static string Text(double d)
    {
        if (double.IsNaN(d) || double.IsInfinity(d))
        {
            return "#NUM!";
        }
        double abs = Math.Abs(d);
        if (abs >= 1e21 || abs != 0 && abs < 1e-20)
        {
            return Scientific(d, 14, 2).Replace("0E", "E");
        }
        return PaFormat.General(ToDecimal(d));
    }

    public static decimal ToDecimal(double d)
    {
        // Convert.ToDecimal giữ 15 chữ số có nghĩa: đúng như Excel hiển thị (0.1+0.2 -> 0.3).
        if (Math.Abs(d) >= 7.9e27)
        {
            return d > 0 ? decimal.MaxValue : decimal.MinValue;
        }
        return Convert.ToDecimal(d);
    }

    private static string Scientific(double d, int decimals, int expDigits)
    {
        string s = d.ToString((decimals > 0 ? "0." + new string('#', decimals) : "0") + "E+" + new string('0', expDigits), CultureInfo.InvariantCulture);
        return s.Replace('.', ',');
    }

    private static string FormatNumber(double d, string code)
    {
        if (double.IsNaN(d) || double.IsInfinity(d))
        {
            return "#NUM!";
        }
        if (IsGeneral(code))
        {
            return General(d);
        }
        Section[] sections = Parse(code);
        if (sections.Length == 0)
        {
            return General(d);
        }
        Section section;
        bool autoMinus;
        // Điều kiện kiểu [<0] hiếm gặp: bỏ qua, chọn phần theo dấu như thông thường.
        if (d < 0 && sections.Length >= 2 && !sections[1].IsText)
        {
            section = sections[1];
            d = -d;
            autoMinus = false;
        }
        else if (d == 0 && sections.Length >= 3 && !sections[2].IsText)
        {
            section = sections[2];
            autoMinus = false;
        }
        else
        {
            section = sections[0];
            autoMinus = d < 0;
            if (autoMinus)
            {
                d = -d;
            }
        }
        if (section.IsText)
        {
            return General(autoMinus ? -d : d);
        }
        string body = section.IsDate ? FormatDate(d, section) : FormatDigits(d, section, ref autoMinus);
        if (body == null)
        {
            return "#####";
        }
        return ((autoMinus ? "-" : string.Empty) + body).Trim();
    }

    // ------------------------------------------------------------------ số

    private static string FormatDigits(double d, Section s, ref bool minus)
    {
        if (s.General)
        {
            StringBuilder general = new StringBuilder();
            foreach (Part part in s.Parts)
            {
                general.Append(part.Kind == PartKind.Digits ? General(d) : part.Kind == PartKind.Literal ? part.Literal : string.Empty);
            }
            return general.ToString();
        }
        for (int i = 0; i < s.Percent; i++)
        {
            d *= 100;
        }
        for (int i = 0; i < s.Scale; i++)
        {
            d /= 1000;
        }
        string digits;
        if (s.Exponent)
        {
            int exp = d == 0 ? 0 : (int)Math.Floor(Math.Log10(d));
            // Phần nguyên giữ số chữ số theo mẫu (thường là 1).
            int intPlaces = Math.Max(1, s.IntPlaces);
            exp -= intPlaces - 1;
            double mant = d / Math.Pow(10, exp);
            decimal m = Math.Round(ToDecimal(mant), s.MaxDecimals, MidpointRounding.AwayFromZero);
            if (m >= (decimal)Math.Pow(10, intPlaces))
            {
                m /= 10;
                exp++;
            }
            digits = Digits(m, s) + "E" + (exp < 0 ? "-" : s.ExpPlus ? "+" : string.Empty) + Math.Abs(exp).ToString(new string('0', Math.Max(1, s.ExpDigits)), CultureInfo.InvariantCulture);
        }
        else
        {
            decimal m = Math.Round(ToDecimal(d), Math.Min(s.MaxDecimals, 28), MidpointRounding.AwayFromZero);
            if (m == 0)
            {
                // -0,00 hiển thị là 0,00 như Excel.
                minus = false;
            }
            digits = Digits(m, s);
        }
        StringBuilder sb = new StringBuilder();
        bool placed = false;
        foreach (Part part in s.Parts)
        {
            switch (part.Kind)
            {
                case PartKind.Literal:
                    sb.Append(part.Literal);
                    break;
                case PartKind.Digits:
                    if (!placed)
                    {
                        sb.Append(digits);
                        placed = true;
                    }
                    break;
            }
        }
        return sb.ToString();
    }

    private static string Digits(decimal m, Section s)
    {
        decimal intPart = Math.Truncate(m);
        decimal frac = m - intPart;
        string intText = intPart == 0 ? string.Empty : intPart.ToString("0", CultureInfo.InvariantCulture);
        if (intText.Length < s.IntZeros)
        {
            intText = new string('0', s.IntZeros - intText.Length) + intText;
        }
        if (intText.Length < s.IntZeros + s.IntSpaces)
        {
            intText = new string(' ', s.IntZeros + s.IntSpaces - intText.Length) + intText;
        }
        if (s.Group && intText.Trim().Length > 3)
        {
            string core = intText.TrimStart(' ');
            StringBuilder g = new StringBuilder();
            for (int i = 0; i < core.Length; i++)
            {
                if (i > 0 && (core.Length - i) % 3 == 0)
                {
                    g.Append('.');
                }
                g.Append(core[i]);
            }
            intText = g.ToString();
        }
        if (!s.HasDecimalPoint)
        {
            return intText;
        }
        string fracText = s.MaxDecimals == 0 ? string.Empty : frac.ToString("0." + new string('0', s.MaxDecimals), CultureInfo.InvariantCulture).Substring(2);
        int keep = fracText.Length;
        while (keep > s.MinDecimals && fracText[keep - 1] == '0')
        {
            keep--;
        }
        string optionalSpaces = new string(' ', Math.Max(0, Math.Min(s.SpaceDecimals, fracText.Length - keep)));
        fracText = fracText.Substring(0, keep) + optionalSpaces;
        return intText + "," + fracText;
    }

    // ------------------------------------------------------------------ ngày giờ

    private static string FormatDate(double serial, Section s)
    {
        if (serial < 0 || serial > 2958465)
        {
            return null;
        }
        DateTime date;
        try
        {
            date = DateTime.FromOADate(serial);
        }
        catch (ArgumentException)
        {
            return null;
        }
        if (!s.HasSeconds)
        {
            // Làm tròn giây như Excel trước khi hiển thị phút.
            date = date.AddMilliseconds(500);
        }
        StringBuilder sb = new StringBuilder();
        foreach (Part part in s.Parts)
        {
            if (part.Kind == PartKind.Literal)
            {
                sb.Append(part.Literal);
                continue;
            }
            if (part.Kind != PartKind.DatePart)
            {
                continue;
            }
            string t = part.Literal;
            int hour12 = date.Hour % 12 == 0 ? 12 : date.Hour % 12;
            switch (t)
            {
                case "yyyy":
                case "yyy":
                    sb.Append(date.Year.ToString("0000", CultureInfo.InvariantCulture));
                    break;
                case "yy":
                case "y":
                    sb.Append((date.Year % 100).ToString("00", CultureInfo.InvariantCulture));
                    break;
                case "m":
                    sb.Append(date.Month);
                    break;
                case "mm":
                    sb.Append(date.Month.ToString("00", CultureInfo.InvariantCulture));
                    break;
                case "mmm":
                    sb.Append("Thg " + date.Month);
                    break;
                case "mmmm":
                    sb.Append("Tháng " + date.Month);
                    break;
                case "mmmmm":
                    sb.Append(date.Month);
                    break;
                case "d":
                    sb.Append(date.Day);
                    break;
                case "dd":
                    sb.Append(date.Day.ToString("00", CultureInfo.InvariantCulture));
                    break;
                case "ddd":
                    sb.Append(WeekDaysShort[(int)date.DayOfWeek]);
                    break;
                case "dddd":
                    sb.Append(WeekDays[(int)date.DayOfWeek]);
                    break;
                case "h":
                    sb.Append(s.AmPm ? hour12 : date.Hour);
                    break;
                case "hh":
                    sb.Append((s.AmPm ? hour12 : date.Hour).ToString("00", CultureInfo.InvariantCulture));
                    break;
                case "M":
                    sb.Append(date.Minute);
                    break;
                case "MM":
                    sb.Append(date.Minute.ToString("00", CultureInfo.InvariantCulture));
                    break;
                case "s":
                    sb.Append(date.Second);
                    break;
                case "ss":
                    sb.Append(date.Second.ToString("00", CultureInfo.InvariantCulture));
                    break;
                case "AM/PM":
                    sb.Append(date.Hour < 12 ? "SA" : "CH");
                    break;
                case "A/P":
                    sb.Append(date.Hour < 12 ? "S" : "C");
                    break;
            }
        }
        return sb.ToString();
    }

    // ------------------------------------------------------------------ phân tích mã định dạng

    private enum PartKind
    {
        Literal,
        Digits,
        DatePart,
        TextValue
    }

    private sealed class Part
    {
        public PartKind Kind;

        public string Literal;
    }

    private sealed class Section
    {
        public readonly List<Part> Parts = new List<Part>();
        public bool IsDate;
        public bool IsText;
        public bool General;
        public bool HasSeconds;
        public bool AmPm;
        public int Percent;
        public int Scale;
        public bool Group;
        public bool HasDecimalPoint;
        public int IntZeros;
        public int IntSpaces;
        public int IntPlaces;
        public int MinDecimals;
        public int MaxDecimals;
        public int SpaceDecimals;
        public bool Exponent;
        public bool ExpPlus;
        public int ExpDigits;
    }

    private static Section[] Parse(string code)
    {
        return Cache.GetOrAdd(code, c => SplitSections(c).Select(ParseSection).ToArray());
    }

    private static List<string> SplitSections(string code)
    {
        List<string> list = new List<string>();
        StringBuilder sb = new StringBuilder();
        bool quoted = false;
        for (int i = 0; i < code.Length; i++)
        {
            char ch = code[i];
            if (ch == '"')
            {
                quoted = !quoted;
            }
            else if (!quoted && (ch == '\\' || ch == '_' || ch == '*') && i + 1 < code.Length)
            {
                sb.Append(ch).Append(code[i + 1]);
                i++;
                continue;
            }
            else if (!quoted && ch == ';')
            {
                list.Add(sb.ToString());
                sb.Clear();
                continue;
            }
            sb.Append(ch);
        }
        list.Add(sb.ToString());
        return list;
    }

    private static Section ParseSection(string code)
    {
        Section s = new Section();
        if (string.Equals(code.Trim(), "General", StringComparison.OrdinalIgnoreCase))
        {
            s.General = true;
            s.Parts.Add(new Part { Kind = PartKind.Digits });
            return s;
        }
        StringBuilder literal = new StringBuilder();
        void Flush()
        {
            if (literal.Length > 0)
            {
                s.Parts.Add(new Part { Kind = PartKind.Literal, Literal = literal.ToString() });
                literal.Clear();
            }
        }
        // Lần 1: nhận biết kiểu ngày giờ (có d/m/y/h/s ngoài nháy, ngoặc).
        string bare = StripLiterals(code);
        string lower = bare.ToLowerInvariant();
        s.IsDate = lower.IndexOfAny(new[] { 'd', 'y', 'h', 's' }) >= 0 || lower.Contains("m") && lower.IndexOfAny(new[] { '0', '#', '?' }) < 0;
        if (lower.Contains("general"))
        {
            s.General = true;
            s.IsDate = false;
        }
        s.IsText = bare.Contains("@") && bare.IndexOfAny(new[] { '0', '#', '?' }) < 0 && !s.IsDate;
        bool digitsStarted = false;
        bool afterPoint = false;
        bool inExponent = false;
        int i = 0;
        while (i < code.Length)
        {
            char ch = code[i];
            if (ch == '"')
            {
                int end = code.IndexOf('"', i + 1);
                if (end < 0)
                {
                    end = code.Length;
                }
                literal.Append(code.Substring(i + 1, Math.Max(0, end - i - 1)));
                i = end + 1;
                continue;
            }
            if (ch == '\\' && i + 1 < code.Length)
            {
                literal.Append(code[i + 1]);
                i += 2;
                continue;
            }
            if (ch == '_' && i + 1 < code.Length)
            {
                literal.Append(' ');
                i += 2;
                continue;
            }
            if (ch == '*' && i + 1 < code.Length)
            {
                i += 2;
                continue;
            }
            if (ch == '[')
            {
                int end = code.IndexOf(']', i);
                if (end < 0)
                {
                    end = code.Length - 1;
                }
                string inside = code.Substring(i + 1, end - i - 1);
                // [$₫-42A] -> ký hiệu tiền; [Red], [$-409], [<0] -> bỏ.
                if (inside.StartsWith("$", StringComparison.Ordinal))
                {
                    int dash = inside.IndexOf('-');
                    literal.Append(dash >= 0 ? inside.Substring(1, dash - 1) : inside.Substring(1));
                }
                i = end + 1;
                continue;
            }
            if (s.General)
            {
                if (string.Compare(code, i, "General", 0, 7, StringComparison.OrdinalIgnoreCase) == 0)
                {
                    Flush();
                    s.Parts.Add(new Part { Kind = PartKind.Digits });
                    i += 7;
                    continue;
                }
                literal.Append(ch);
                i++;
                continue;
            }
            if (s.IsText)
            {
                if (ch == '@')
                {
                    Flush();
                    s.Parts.Add(new Part { Kind = PartKind.TextValue });
                }
                else
                {
                    literal.Append(ch);
                }
                i++;
                continue;
            }
            if (s.IsDate)
            {
                char lc = char.ToLowerInvariant(ch);
                if (string.Compare(code, i, "AM/PM", 0, 5, StringComparison.OrdinalIgnoreCase) == 0)
                {
                    Flush();
                    s.AmPm = true;
                    s.Parts.Add(new Part { Kind = PartKind.DatePart, Literal = "AM/PM" });
                    i += 5;
                    continue;
                }
                if (string.Compare(code, i, "A/P", 0, 3, StringComparison.OrdinalIgnoreCase) == 0)
                {
                    Flush();
                    s.AmPm = true;
                    s.Parts.Add(new Part { Kind = PartKind.DatePart, Literal = "A/P" });
                    i += 3;
                    continue;
                }
                if (lc == 'y' || lc == 'm' || lc == 'd' || lc == 'h' || lc == 's')
                {
                    int j = i;
                    while (j < code.Length && char.ToLowerInvariant(code[j]) == lc)
                    {
                        j++;
                    }
                    Flush();
                    string token = new string(lc, Math.Min(j - i, lc == 'm' ? 5 : 4));
                    if (lc == 's')
                    {
                        s.HasSeconds = true;
                    }
                    s.Parts.Add(new Part { Kind = PartKind.DatePart, Literal = token });
                    i = j;
                    continue;
                }
                if (ch == '0' || ch == '.')
                {
                    // Phần lẻ của giây (ss.00): bỏ qua.
                    i++;
                    continue;
                }
                literal.Append(ch);
                i++;
                continue;
            }
            // Số
            if (ch == '0' || ch == '#' || ch == '?')
            {
                if (!digitsStarted)
                {
                    Flush();
                    s.Parts.Add(new Part { Kind = PartKind.Digits });
                    digitsStarted = true;
                }
                else if (literal.Length > 0)
                {
                    // Chữ xen giữa các chữ số (hiếm): bỏ để giữ số liền mạch.
                    literal.Clear();
                }
                if (inExponent)
                {
                    s.ExpDigits++;
                }
                else if (afterPoint)
                {
                    s.MaxDecimals++;
                    if (ch == '0')
                    {
                        s.MinDecimals = s.MaxDecimals;
                    }
                    else if (ch == '?')
                    {
                        s.SpaceDecimals++;
                    }
                }
                else
                {
                    s.IntPlaces++;
                    if (ch == '0')
                    {
                        s.IntZeros++;
                    }
                    else if (ch == '?')
                    {
                        s.IntSpaces++;
                    }
                }
                i++;
                continue;
            }
            if (ch == '.' && !afterPoint && !inExponent && (digitsStarted || NextIsPlaceholder(code, i + 1)))
            {
                if (!digitsStarted)
                {
                    Flush();
                    s.Parts.Add(new Part { Kind = PartKind.Digits });
                    digitsStarted = true;
                }
                afterPoint = true;
                s.HasDecimalPoint = true;
                i++;
                continue;
            }
            if (ch == ',' && digitsStarted && !inExponent)
            {
                // Dấu phẩy giữa các chữ số = phân cách nghìn; ngay sau chữ số cuối = chia 1000.
                if (NextIsPlaceholder(code, i + 1) && !afterPoint)
                {
                    s.Group = true;
                }
                else
                {
                    s.Scale++;
                }
                i++;
                continue;
            }
            if ((ch == 'E' || ch == 'e') && digitsStarted && i + 1 < code.Length && (code[i + 1] == '+' || code[i + 1] == '-'))
            {
                s.Exponent = true;
                s.ExpPlus = code[i + 1] == '+';
                inExponent = true;
                i += 2;
                continue;
            }
            if (ch == '%')
            {
                s.Percent++;
            }
            literal.Append(ch);
            i++;
        }
        Flush();
        if (!s.IsDate && !s.IsText && !s.General && !s.Parts.Any(p => p.Kind == PartKind.Digits))
        {
            // Phần chỉ có chữ (vd "-" cho số 0): hiển thị đúng chữ đó.
            return s;
        }
        // Chữ ở giữa ngày giờ: "m" đứng sau "h" hoặc trước "s" là phút.
        if (s.IsDate)
        {
            List<Part> parts = s.Parts.Where(p => p.Kind == PartKind.DatePart).ToList();
            for (int k = 0; k < parts.Count; k++)
            {
                if (parts[k].Literal == "m" || parts[k].Literal == "mm")
                {
                    bool afterHour = k > 0 && parts[k - 1].Literal.StartsWith("h", StringComparison.Ordinal);
                    bool beforeSecond = k + 1 < parts.Count && parts[k + 1].Literal.StartsWith("s", StringComparison.Ordinal);
                    if (afterHour || beforeSecond)
                    {
                        parts[k].Literal = parts[k].Literal.ToUpperInvariant();
                    }
                }
            }
        }
        return s;
    }

    private static bool NextIsPlaceholder(string code, int i)
    {
        return i < code.Length && (code[i] == '0' || code[i] == '#' || code[i] == '?');
    }

    private static string StripLiterals(string code)
    {
        StringBuilder sb = new StringBuilder();
        for (int i = 0; i < code.Length; i++)
        {
            char ch = code[i];
            if (ch == '"')
            {
                int end = code.IndexOf('"', i + 1);
                i = end < 0 ? code.Length : end;
                continue;
            }
            if ((ch == '\\' || ch == '_' || ch == '*') && i + 1 < code.Length)
            {
                i++;
                continue;
            }
            if (ch == '[')
            {
                int end = code.IndexOf(']', i);
                i = end < 0 ? code.Length : end;
                continue;
            }
            sb.Append(ch);
        }
        // "E+" trong định dạng khoa học không phải ngày.
        return sb.ToString().Replace("E+", string.Empty).Replace("e+", string.Empty).Replace("E-", string.Empty).Replace("e-", string.Empty);
    }

    // Mã định dạng trong hàm TEXT(): file Excel lập trên máy kiểu Việt ghi "0,0%", "#.##0" (phẩy thập phân, chấm nghìn),
    // máy kiểu Anh ghi "0.0%", "#,##0". Đoán theo mẫu rồi đổi về mã gốc tiếng Anh.
    public static string NormalizeTextCode(string code)
    {
        string bare = StripLiterals(code ?? string.Empty);
        int dot = bare.LastIndexOf('.');
        int comma = bare.LastIndexOf(',');
        bool local;
        if (dot >= 0 && comma >= 0)
        {
            local = comma > dot;
        }
        else if (comma >= 0)
        {
            // ",##0" / ",000" đúng 3 chữ số ở cuối phần số -> phân cách nghìn kiểu Anh; còn lại là phẩy thập phân kiểu Việt.
            local = !IsGroupPattern(bare, comma);
        }
        else if (dot >= 0)
        {
            local = IsGroupPattern(bare, dot) && dot > 0 && bare[dot - 1] == '#';
        }
        else
        {
            return code;
        }
        return local ? SwapSeparators(code) : code;
    }

    private static bool IsGroupPattern(string bare, int index)
    {
        int n = 0;
        int i = index + 1;
        while (i < bare.Length && (bare[i] == '0' || bare[i] == '#' || bare[i] == '?'))
        {
            n++;
            i++;
        }
        bool before = index > 0 && (bare[index - 1] == '0' || bare[index - 1] == '#');
        return n == 3 && before && (i >= bare.Length || bare[i] != '.' && bare[i] != ',');
    }

    private static string SwapSeparators(string code)
    {
        StringBuilder sb = new StringBuilder();
        bool quoted = false;
        for (int i = 0; i < code.Length; i++)
        {
            char ch = code[i];
            if (ch == '"')
            {
                quoted = !quoted;
            }
            else if (!quoted && ch == '\\' && i + 1 < code.Length)
            {
                sb.Append(ch).Append(code[i + 1]);
                i++;
                continue;
            }
            else if (!quoted && ch == '.')
            {
                ch = ',';
            }
            else if (!quoted && ch == ',')
            {
                ch = '.';
            }
            sb.Append(ch);
        }
        return sb.ToString();
    }
}
