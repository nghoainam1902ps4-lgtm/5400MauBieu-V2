using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Xml.Linq;
using ICSharpCode.SharpZipLib.Zip;

namespace Models.PhuongAn;

public sealed class PaXlsxImport
{
    public PaWorkbook Workbook { get; set; }

    public List<string> Warnings { get; } = new List<string>();

    // Giá trị Excel đã tính sẵn trong file ("Sheet!A1" -> double/string/bool), dùng để đối chiếu.
    public Dictionary<string, object> Cached { get; } = new Dictionary<string, object>(StringComparer.OrdinalIgnoreCase);

    // Số ô công thức không tính được trong phần mềm, đã thay bằng giá trị Excel tính sẵn.
    public int Frozen { get; set; }
}

// Đọc file Excel .xlsx thành sổ tính của phần mềm: giá trị, công thức, định dạng số, phông/màu/viền/canh lề,
// độ rộng cột, chiều cao dòng, dòng/cột ẩn, ô gộp, cố định dòng/cột. Không cần cài Excel.
public static class PaXlsxReader
{
    private static readonly XNamespace S = "http://schemas.openxmlformats.org/spreadsheetml/2006/main";

    private static readonly XNamespace R = "http://schemas.openxmlformats.org/officeDocument/2006/relationships";

    private static readonly XNamespace Pr = "http://schemas.openxmlformats.org/package/2006/relationships";

    private static readonly XNamespace A = "http://schemas.openxmlformats.org/drawingml/2006/main";

    public static PaXlsxImport Read(byte[] bytes, string fileName = null)
    {
        if (bytes == null || bytes.Length < 4 || bytes[0] != 'P' || bytes[1] != 'K')
        {
            if (bytes != null && bytes.Length >= 8 && bytes[0] == 0xD0 && bytes[1] == 0xCF)
            {
                throw new FormatException("File Excel dạng cũ (.xls). Hãy mở bằng Excel, chọn Lưu thành (Save As) kiểu \"Excel Workbook (*.xlsx)\" rồi nhập lại.");
            }
            throw new FormatException("Không phải file Excel .xlsx.");
        }
        using MemoryStream stream = new MemoryStream(bytes);
        using ZipFile zip = new ZipFile(stream);
        Package package = new Package(zip);
        return new Reader(package, fileName).Run();
    }

    private sealed class Package
    {
        private readonly ZipFile _zip;

        public Package(ZipFile zip)
        {
            _zip = zip;
        }

        public XDocument Load(string path)
        {
            if (path == null)
            {
                return null;
            }
            ZipEntry entry = _zip.GetEntry(path.TrimStart('/'));
            if (entry == null)
            {
                return null;
            }
            using Stream s = _zip.GetInputStream(entry);
            return XDocument.Load(s);
        }

        // Quan hệ (rels) của một phần: Id -> đường dẫn đầy đủ.
        public Dictionary<string, string> Rels(string partPath)
        {
            string dir = Dir(partPath);
            string relsPath = (dir.Length > 0 ? dir + "/" : string.Empty) + "_rels/" + partPath.Substring(partPath.LastIndexOf('/') + 1) + ".rels";
            XDocument doc = Load(relsPath);
            Dictionary<string, string> map = new Dictionary<string, string>();
            if (doc == null)
            {
                return map;
            }
            foreach (XElement rel in doc.Root.Elements(Pr + "Relationship"))
            {
                string target = (string)rel.Attribute("Target") ?? string.Empty;
                map[(string)rel.Attribute("Id")] = Combine(dir, target);
            }
            return map;
        }

        public string FindByType(string partPath, string typeSuffix)
        {
            string dir = Dir(partPath);
            string relsPath = (dir.Length > 0 ? dir + "/" : string.Empty) + "_rels/" + partPath.Substring(partPath.LastIndexOf('/') + 1) + ".rels";
            XDocument doc = Load(relsPath);
            XElement rel = doc?.Root.Elements(Pr + "Relationship").FirstOrDefault(q => ((string)q.Attribute("Type") ?? string.Empty).EndsWith(typeSuffix, StringComparison.Ordinal));
            return rel == null ? null : Combine(dir, (string)rel.Attribute("Target"));
        }

        private static string Dir(string path)
        {
            int slash = (path ?? string.Empty).LastIndexOf('/');
            return slash < 0 ? string.Empty : path.Substring(0, slash);
        }

        private static string Combine(string dir, string target)
        {
            if (target.StartsWith("/", StringComparison.Ordinal))
            {
                return target.TrimStart('/');
            }
            List<string> parts = (dir.Length > 0 ? dir.Split('/') : new string[0]).ToList();
            foreach (string part in target.Split('/'))
            {
                if (part == "..")
                {
                    if (parts.Count > 0)
                    {
                        parts.RemoveAt(parts.Count - 1);
                    }
                }
                else if (part != "." && part.Length > 0)
                {
                    parts.Add(part);
                }
            }
            return string.Join("/", parts);
        }
    }

    private sealed class Reader
    {
        private readonly Package _p;

        private readonly PaXlsxImport _result = new PaXlsxImport();

        private readonly PaWorkbook _book = new PaWorkbook();

        private readonly List<string> _shared = new List<string>();

        private readonly List<string> _theme = new List<string>();

        private readonly Dictionary<int, string> _numFmts = new Dictionary<int, string>();

        private readonly List<int> _xfStyle = new List<int>();

        private readonly Dictionary<string, int> _unknownFunctions = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);

        public Reader(Package package, string fileName)
        {
            _p = package;
            _book.SourceFileName = fileName == null ? null : Path.GetFileName(fileName);
            _result.Workbook = _book;
        }

        public PaXlsxImport Run()
        {
            string workbookPath = _p.FindByType("", "/officeDocument") ?? "xl/workbook.xml";
            XDocument workbook = _p.Load(workbookPath) ?? throw new FormatException("File Excel thiếu phần workbook.");
            Dictionary<string, string> rels = _p.Rels(workbookPath);
            ReadTheme(_p.FindByType(workbookPath, "/theme"));
            ReadSharedStrings(_p.FindByType(workbookPath, "/sharedStrings"));
            ReadStyles(_p.FindByType(workbookPath, "/styles"));
            List<XElement> sheets = workbook.Root.Element(S + "sheets")?.Elements(S + "sheet").ToList() ?? new List<XElement>();
            foreach (XElement sheet in sheets)
            {
                string name = (string)sheet.Attribute("name");
                string id = (string)sheet.Attribute(R + "id");
                if (id == null || !rels.TryGetValue(id, out string path))
                {
                    continue;
                }
                XDocument doc = _p.Load(path);
                if (doc == null || doc.Root.Name != S + "worksheet")
                {
                    // Sheet biểu đồ / macro: bỏ qua.
                    _result.Warnings.Add("Bỏ qua sheet \"" + name + "\" (không phải bảng tính thường).");
                    continue;
                }
                ReadSheet(name, doc);
            }
            if (_book.Sheets.Count == 0)
            {
                throw new FormatException("File Excel không có sheet nào đọc được.");
            }
            ReadDefinedNames(workbook);
            int active = (int?)workbook.Root.Element(S + "bookViews")?.Element(S + "workbookView")?.Attribute("activeTab") ?? 0;
            _book.ActiveSheet = Math.Max(0, Math.Min(active, _book.Sheets.Count - 1));
            ConvertKeySheets();
            if (_unknownFunctions.Count > 0)
            {
                _result.Warnings.Add("Hàm chưa hỗ trợ (các ô dùng hàm này giữ nguyên số Excel đã tính, không tự tính lại): "
                    + string.Join(", ", _unknownFunctions.OrderByDescending(q => q.Value).Select(q => q.Key + " (" + q.Value + " ô)")) + ".");
            }
            return _result;
        }

        // ------------------------------------------------------------ chuỗi, màu, kiểu

        private void ReadSharedStrings(string path)
        {
            XDocument doc = _p.Load(path);
            if (doc == null)
            {
                return;
            }
            foreach (XElement si in doc.Root.Elements(S + "si"))
            {
                _shared.Add(RichText(si));
            }
        }

        // Chữ của <si>/<is>: <t> trực tiếp hoặc các đoạn <r><t>; bỏ phần phiên âm <rPh>.
        private static string RichText(XElement si)
        {
            XElement t = si.Element(S + "t");
            if (t != null)
            {
                return t.Value;
            }
            return string.Concat(si.Elements(S + "r").Select(r => (string)r.Element(S + "t") ?? string.Empty));
        }

        private void ReadTheme(string path)
        {
            XDocument doc = _p.Load(path);
            XElement scheme = doc?.Descendants(A + "clrScheme").FirstOrDefault();
            if (scheme == null)
            {
                return;
            }
            List<string> colors = scheme.Elements().Select(e =>
            {
                XElement c = e.Elements().FirstOrDefault();
                if (c == null)
                {
                    return "000000";
                }
                return (string)c.Attribute("lastClr") ?? (string)c.Attribute("val") ?? "000000";
            }).ToList();
            // Thứ tự trong file: dk1 lt1 dk2 lt2 accent1..6 hlink folHlink; chỉ số theme của Excel: lt1 dk1 lt2 dk2 ...
            if (colors.Count >= 4)
            {
                _theme.AddRange(new[] { colors[1], colors[0], colors[3], colors[2] });
                _theme.AddRange(colors.Skip(4));
            }
        }

        private string Color(XElement color)
        {
            if (color == null || (string)color.Attribute("auto") == "1")
            {
                return null;
            }
            string rgb = null;
            string attr = (string)color.Attribute("rgb");
            if (attr != null && attr.Length >= 6)
            {
                rgb = attr.Substring(attr.Length - 6);
            }
            else if (color.Attribute("theme") != null)
            {
                int index = (int)color.Attribute("theme");
                rgb = index >= 0 && index < _theme.Count ? _theme[index] : null;
            }
            else if (color.Attribute("indexed") != null)
            {
                int index = (int)color.Attribute("indexed");
                rgb = index >= 0 && index < Indexed.Length ? Indexed[index] : null;
            }
            if (rgb == null)
            {
                return null;
            }
            double tint = (double?)color.Attribute("tint") ?? 0;
            if (tint != 0)
            {
                rgb = ApplyTint(rgb, tint);
            }
            return "#" + rgb.ToUpperInvariant();
        }

        private static string ApplyTint(string rgb, double tint)
        {
            int r = int.Parse(rgb.Substring(0, 2), NumberStyles.HexNumber);
            int g = int.Parse(rgb.Substring(2, 2), NumberStyles.HexNumber);
            int b = int.Parse(rgb.Substring(4, 2), NumberStyles.HexNumber);
            double rf = r / 255.0, gf = g / 255.0, bf = b / 255.0;
            double max = Math.Max(rf, Math.Max(gf, bf));
            double min = Math.Min(rf, Math.Min(gf, bf));
            double h = 0, s, l = (max + min) / 2;
            if (max == min)
            {
                s = 0;
            }
            else
            {
                double d = max - min;
                s = l > 0.5 ? d / (2 - max - min) : d / (max + min);
                h = max == rf ? (gf - bf) / d + (gf < bf ? 6 : 0) : max == gf ? (bf - rf) / d + 2 : (rf - gf) / d + 4;
                h /= 6;
            }
            l = tint < 0 ? l * (1 + tint) : l * (1 - tint) + tint;
            double q = l < 0.5 ? l * (1 + s) : l + s - l * s;
            double p = 2 * l - q;
            double Hue(double t)
            {
                if (t < 0) t += 1;
                if (t > 1) t -= 1;
                if (t < 1.0 / 6) return p + (q - p) * 6 * t;
                if (t < 0.5) return q;
                if (t < 2.0 / 3) return p + (q - p) * (2.0 / 3 - t) * 6;
                return p;
            }
            if (s == 0)
            {
                rf = gf = bf = l;
            }
            else
            {
                rf = Hue(h + 1.0 / 3);
                gf = Hue(h);
                bf = Hue(h - 1.0 / 3);
            }
            return ((int)Math.Round(rf * 255)).ToString("X2") + ((int)Math.Round(gf * 255)).ToString("X2") + ((int)Math.Round(bf * 255)).ToString("X2");
        }

        private sealed class FontInfo
        {
            public bool Bold, Italic, Underline, Strike;
            public string Name;
            public float Size;
            public string Color;
        }

        private static bool Flag(XElement e)
        {
            if (e == null)
            {
                return false;
            }
            string v = (string)e.Attribute("val");
            return v == null || v == "1" || string.Equals(v, "true", StringComparison.OrdinalIgnoreCase) || e.Name.LocalName == "u" && v != "none";
        }

        private static int BorderStyle(XElement e)
        {
            string style = (string)e?.Attribute("style");
            switch (style)
            {
                case null:
                case "none":
                    return 0;
                case "thin":
                case "hair":
                    return 1;
                case "medium":
                case "thick":
                    return 2;
                case "double":
                    return 3;
                default:
                    return 4;
            }
        }

        private void ReadStyles(string path)
        {
            XDocument doc = _p.Load(path);
            if (doc == null)
            {
                _xfStyle.Add(0);
                return;
            }
            XElement root = doc.Root;
            foreach (XElement fmt in root.Element(S + "numFmts")?.Elements(S + "numFmt") ?? Enumerable.Empty<XElement>())
            {
                _numFmts[(int)fmt.Attribute("numFmtId")] = (string)fmt.Attribute("formatCode");
            }
            List<FontInfo> fonts = (root.Element(S + "fonts")?.Elements(S + "font") ?? Enumerable.Empty<XElement>()).Select(f => new FontInfo
            {
                Bold = Flag(f.Element(S + "b")),
                Italic = Flag(f.Element(S + "i")),
                Underline = Flag(f.Element(S + "u")),
                Strike = Flag(f.Element(S + "strike")),
                Name = (string)f.Element(S + "name")?.Attribute("val"),
                Size = (float?)f.Element(S + "sz")?.Attribute("val") ?? 0,
                Color = Color(f.Element(S + "color"))
            }).ToList();
            FontInfo baseFont = fonts.FirstOrDefault();
            if (baseFont != null)
            {
                if (!string.IsNullOrEmpty(baseFont.Name))
                {
                    _book.DefaultFontName = baseFont.Name;
                }
                if (baseFont.Size > 0)
                {
                    _book.DefaultFontSize = baseFont.Size;
                }
            }
            List<string> fills = (root.Element(S + "fills")?.Elements(S + "fill") ?? Enumerable.Empty<XElement>()).Select(f =>
            {
                XElement pattern = f.Element(S + "patternFill");
                string type = (string)pattern?.Attribute("patternType");
                return type == null || type == "none" ? null : Color(pattern.Element(S + "fgColor")) ?? Color(pattern.Element(S + "bgColor"));
            }).ToList();
            List<int[]> borders = (root.Element(S + "borders")?.Elements(S + "border") ?? Enumerable.Empty<XElement>()).Select(b => new[]
            {
                BorderStyle(b.Element(S + "left") ?? b.Element(S + "start")),
                BorderStyle(b.Element(S + "top")),
                BorderStyle(b.Element(S + "right") ?? b.Element(S + "end")),
                BorderStyle(b.Element(S + "bottom"))
            }).ToList();
            foreach (XElement xf in root.Element(S + "cellXfs")?.Elements(S + "xf") ?? Enumerable.Empty<XElement>())
            {
                PaCellStyle style = new PaCellStyle();
                int numFmtId = (int?)xf.Attribute("numFmtId") ?? 0;
                string code = NumberFormat(numFmtId);
                style.NumberFormat = XlFormat.IsGeneral(code) ? null : code;
                int fontId = (int?)xf.Attribute("fontId") ?? 0;
                if (fontId >= 0 && fontId < fonts.Count)
                {
                    FontInfo font = fonts[fontId];
                    style.Bold = font.Bold;
                    style.Italic = font.Italic;
                    style.Underline = font.Underline;
                    style.Strike = font.Strike;
                    style.FontName = font.Name != null && !string.Equals(font.Name, _book.DefaultFontName, StringComparison.OrdinalIgnoreCase) ? font.Name : null;
                    style.FontSize = font.Size > 0 && Math.Abs(font.Size - _book.DefaultFontSize) > 0.01 ? font.Size : 0;
                    style.FontColor = font.Color == "#000000" ? null : font.Color;
                }
                int fillId = (int?)xf.Attribute("fillId") ?? 0;
                if (fillId >= 0 && fillId < fills.Count)
                {
                    style.Fill = fills[fillId] == "#FFFFFF" ? null : fills[fillId];
                }
                int borderId = (int?)xf.Attribute("borderId") ?? 0;
                if (borderId >= 0 && borderId < borders.Count)
                {
                    style.BorderLeft = borders[borderId][0];
                    style.BorderTop = borders[borderId][1];
                    style.BorderRight = borders[borderId][2];
                    style.BorderBottom = borders[borderId][3];
                }
                XElement align = xf.Element(S + "alignment");
                if (align != null)
                {
                    switch ((string)align.Attribute("horizontal"))
                    {
                        case "left":
                        case "fill":
                        case "justify":
                        case "distributed":
                            style.HAlign = "left";
                            break;
                        case "center":
                        case "centerContinuous":
                            style.HAlign = "center";
                            break;
                        case "right":
                            style.HAlign = "right";
                            break;
                    }
                    switch ((string)align.Attribute("vertical"))
                    {
                        case "top":
                            style.VAlign = "top";
                            break;
                        case "center":
                        case "justify":
                        case "distributed":
                            style.VAlign = "middle";
                            break;
                    }
                    style.Wrap = Flag(align.Attribute("wrapText") == null ? null : new XElement("w", new XAttribute("val", (string)align.Attribute("wrapText"))));
                    style.Indent = (int?)align.Attribute("indent") ?? 0;
                }
                _xfStyle.Add(_book.AddStyle(style));
            }
            if (_xfStyle.Count == 0)
            {
                _xfStyle.Add(0);
            }
        }

        private string NumberFormat(int id)
        {
            if (_numFmts.TryGetValue(id, out string code))
            {
                return code;
            }
            switch (id)
            {
                case 1: return "0";
                case 2: return "0.00";
                case 3: return "#,##0";
                case 4: return "#,##0.00";
                case 5: return "#,##0 \"₫\";-#,##0 \"₫\"";
                case 6: return "#,##0 \"₫\";[Red]-#,##0 \"₫\"";
                case 7: return "#,##0.00 \"₫\";-#,##0.00 \"₫\"";
                case 8: return "#,##0.00 \"₫\";[Red]-#,##0.00 \"₫\"";
                case 9: return "0%";
                case 10: return "0.00%";
                case 11: return "0.00E+00";
                case 12: return "# ?/?";
                case 13: return "# ??/??";
                case 14: return "dd/mm/yyyy";
                case 15: return "d-mmm-yy";
                case 16: return "d-mmm";
                case 17: return "mmm-yy";
                case 18: return "h:mm AM/PM";
                case 19: return "h:mm:ss AM/PM";
                case 20: return "h:mm";
                case 21: return "h:mm:ss";
                case 22: return "dd/mm/yyyy h:mm";
                case 37: return "#,##0 ;(#,##0)";
                case 38: return "#,##0 ;[Red](#,##0)";
                case 39: return "#,##0.00;(#,##0.00)";
                case 40: return "#,##0.00;[Red](#,##0.00)";
                case 41: return "_(* #,##0_);_(* \\(#,##0\\);_(* \"-\"_);_(@_)";
                case 42: return "_(\"$\"* #,##0_);_(\"$\"* \\(#,##0\\);_(\"$\"* \"-\"_);_(@_)";
                case 43: return "_(* #,##0.00_);_(* \\(#,##0.00\\);_(* \"-\"??_);_(@_)";
                case 44: return "_(\"$\"* #,##0.00_);_(\"$\"* \\(#,##0.00\\);_(\"$\"* \"-\"??_);_(@_)";
                case 45: return "mm:ss";
                case 46: return "[h]:mm:ss";
                case 47: return "mm:ss.0";
                case 48: return "##0.0E+0";
                case 49: return "@";
                default: return null;
            }
        }

        // ------------------------------------------------------------ sheet

        private void ReadSheet(string name, XDocument doc)
        {
            PaWorksheet sheet = _book.AddSheet(name);
            XElement root = doc.Root;
            XElement format = root.Element(S + "sheetFormatPr");
            double? defaultWidth = (double?)format?.Attribute("defaultColWidth");
            double? baseWidth = (double?)format?.Attribute("baseColWidth");
            sheet.DefaultColWidth = defaultWidth.HasValue ? WidthToPixels(defaultWidth.Value) : baseWidth.HasValue ? (int)Math.Round(baseWidth.Value * 7 + 5) : 64;
            double? defaultHeight = (double?)format?.Attribute("defaultRowHeight");
            sheet.DefaultRowHeight = defaultHeight.HasValue ? PointsToPixels(defaultHeight.Value) : 20;
            foreach (XElement col in root.Element(S + "cols")?.Elements(S + "col") ?? Enumerable.Empty<XElement>())
            {
                int min = ((int?)col.Attribute("min") ?? 1) - 1;
                int max = Math.Min(((int?)col.Attribute("max") ?? 1) - 1, PaWorksheet.MaxCols - 1);
                double? width = (double?)col.Attribute("width");
                bool hidden = Flag(col.Attribute("hidden") == null ? null : new XElement("h", new XAttribute("val", (string)col.Attribute("hidden"))));
                // Khai báo cho cả nghìn cột (tới XFD): chỉ giữ phần gần vùng dữ liệu.
                for (int c = min; c <= max && c < min + 512; c++)
                {
                    if (width.HasValue && WidthToPixels(width.Value) != sheet.DefaultColWidth)
                    {
                        sheet.ColWidths[c] = WidthToPixels(width.Value);
                    }
                    if (hidden)
                    {
                        sheet.HiddenCols.Add(c);
                    }
                }
            }
            XElement pane = root.Element(S + "sheetViews")?.Element(S + "sheetView")?.Element(S + "pane");
            string paneState = (string)pane?.Attribute("state");
            if (pane != null && (paneState == "frozen" || paneState == "frozenSplit"))
            {
                sheet.FrozenCols = (int)((double?)pane.Attribute("xSplit") ?? 0);
                sheet.FrozenRows = (int)((double?)pane.Attribute("ySplit") ?? 0);
            }
            Dictionary<string, SharedFormula> shared = new Dictionary<string, SharedFormula>();
            int lastRow = -1;
            int lastCol = -1;
            int nextRow = 0;
            foreach (XElement row in root.Element(S + "sheetData")?.Elements(S + "row") ?? Enumerable.Empty<XElement>())
            {
                int r = ((int?)row.Attribute("r") ?? nextRow + 1) - 1;
                nextRow = r + 1;
                double? height = (double?)row.Attribute("ht");
                if (height.HasValue && Flag(row.Attribute("customHeight") == null ? null : new XElement("c", new XAttribute("val", (string)row.Attribute("customHeight")))))
                {
                    sheet.RowHeights[r] = PointsToPixels(height.Value);
                }
                if (Flag(row.Attribute("hidden") == null ? null : new XElement("h", new XAttribute("val", (string)row.Attribute("hidden")))))
                {
                    sheet.HiddenRows.Add(r);
                }
                int nextCol = 0;
                foreach (XElement c in row.Elements(S + "c"))
                {
                    int rr = r;
                    int cc = nextCol;
                    string reference = (string)c.Attribute("r");
                    if (reference != null && !PaAddress.TryParseCell(reference, out rr, out cc))
                    {
                        continue;
                    }
                    nextCol = cc + 1;
                    if (ReadCell(sheet, name, rr, cc, c, shared))
                    {
                        lastRow = Math.Max(lastRow, rr);
                        lastCol = Math.Max(lastCol, cc);
                    }
                }
            }
            foreach (XElement merge in root.Element(S + "mergeCells")?.Elements(S + "mergeCell") ?? Enumerable.Empty<XElement>())
            {
                if (PaRange.TryParse((string)merge.Attribute("ref"), out PaRange range) && !range.IsSingle)
                {
                    sheet.Merges.Add(range.ToString());
                    lastRow = Math.Max(lastRow, range.Row2);
                    lastCol = Math.Max(lastCol, range.Col2);
                }
            }
            sheet.RowCount = Math.Max(lastRow + 101, 200);
            sheet.ColCount = Math.Max(lastCol + 6, 26);
        }

        private sealed class SharedFormula
        {
            public string Text;
            public int Row;
            public int Col;
        }

        // true nếu ô có dữ liệu hoặc kiểu khác mặc định.
        private bool ReadCell(PaWorksheet sheet, string sheetName, int r, int c, XElement x, Dictionary<string, SharedFormula> shared)
        {
            int xf = (int?)x.Attribute("s") ?? 0;
            int style = xf >= 0 && xf < _xfStyle.Count ? _xfStyle[xf] : 0;
            string type = (string)x.Attribute("t") ?? "n";
            string raw = (string)x.Element(S + "v");
            object value = null;
            switch (type)
            {
                case "s":
                    if (int.TryParse(raw, NumberStyles.Integer, CultureInfo.InvariantCulture, out int index) && index >= 0 && index < _shared.Count)
                    {
                        value = _shared[index];
                    }
                    break;
                case "str":
                    value = raw ?? string.Empty;
                    break;
                case "inlineStr":
                    value = x.Element(S + "is") == null ? raw : RichText(x.Element(S + "is"));
                    break;
                case "b":
                    value = raw == "1";
                    break;
                case "e":
                    value = (object)XlError.Parse(raw) ?? raw;
                    break;
                case "d":
                    if (DateTime.TryParse(raw, CultureInfo.InvariantCulture, DateTimeStyles.RoundtripKind, out DateTime date))
                    {
                        value = date.ToOADate();
                    }
                    break;
                default:
                    if (raw != null && double.TryParse(raw, NumberStyles.Float, CultureInfo.InvariantCulture, out double number))
                    {
                        value = number;
                    }
                    break;
            }
            string formula = null;
            XElement f = x.Element(S + "f");
            if (f != null)
            {
                string fType = (string)f.Attribute("t");
                string si = (string)f.Attribute("si");
                if (fType == "shared" && si != null)
                {
                    if (f.Value.Length > 0)
                    {
                        shared[si] = new SharedFormula { Text = f.Value, Row = r, Col = c };
                        formula = f.Value;
                    }
                    else if (shared.TryGetValue(si, out SharedFormula master))
                    {
                        try
                        {
                            formula = XlFormula.Shift(master.Text, r - master.Row, c - master.Col);
                        }
                        catch (XlFormulaException)
                        {
                            formula = null;
                        }
                    }
                }
                else if (f.Value.Length > 0)
                {
                    formula = f.Value;
                }
            }
            string address = sheetName + "!" + PaAddress.Cell(r, c);
            if (formula != null)
            {
                _result.Cached[address] = value is XlError e ? e.Text : value;
                string problem = Unsupported(formula);
                if (problem != null)
                {
                    // Không tính được: giữ số Excel đã tính để bảng vẫn đúng như file gốc.
                    _result.Frozen++;
                    formula = null;
                }
            }
            if (formula == null && value == null && style == 0)
            {
                return false;
            }
            PaCell cell = sheet.GetOrAdd(r, c);
            cell.Style = style;
            if (formula != null)
            {
                cell.Formula = formula;
                cell.Result = value;
            }
            else
            {
                cell.Value = value is XlError err ? err.Text : value;
            }
            return true;
        }

        // Lý do công thức không tính được trong phần mềm; null nếu tính được.
        private string Unsupported(string formula)
        {
            List<XlToken> tokens;
            try
            {
                tokens = XlFormula.Tokenize(formula);
                XlFormula.Parse(formula);
            }
            catch (XlFormulaException ex)
            {
                Count("(cú pháp: " + ex.Message.TrimEnd('.') + ")");
                return ex.Message;
            }
            foreach (XlToken t in tokens)
            {
                if (t.Type == XlTokenType.Func)
                {
                    string name = t.Text.ToUpperInvariant();
                    foreach (string prefix in new[] { "_XLFN._XLWS.", "_XLFN.", "_XLWS." })
                    {
                        if (name.StartsWith(prefix, StringComparison.Ordinal))
                        {
                            name = name.Substring(prefix.Length);
                        }
                    }
                    if (!XlCalc.IsKnownFunction(name))
                    {
                        Count(name);
                        return name;
                    }
                }
            }
            return null;
        }

        private void Count(string key)
        {
            _unknownFunctions[key] = _unknownFunctions.TryGetValue(key, out int n) ? n + 1 : 1;
        }

        private void ReadDefinedNames(XDocument workbook)
        {
            foreach (XElement dn in workbook.Root.Element(S + "definedNames")?.Elements(S + "definedName") ?? Enumerable.Empty<XElement>())
            {
                string name = (string)dn.Attribute("name");
                if (string.IsNullOrEmpty(name) || name.StartsWith("_xlnm.", StringComparison.OrdinalIgnoreCase) || dn.Attribute("localSheetId") != null)
                {
                    continue;
                }
                string text = dn.Value;
                if (text.Contains("#REF!"))
                {
                    continue;
                }
                _book.ExcelNames[name] = text;
            }
        }

        private static int WidthToPixels(double width)
        {
            return (int)Math.Truncate((256 * width + Math.Truncate(128.0 / 7)) / 256 * 7);
        }

        private static int PointsToPixels(double points)
        {
            return (int)Math.Round(points * 96 / 72);
        }

        // ------------------------------------------------------------ file theo quy ước KhoaWord / Bang_

        // File làm cho bản "phương án kiểu Excel" (sheet KhoaWord, Bang_<Mã>): tự đặt tên ô / bảng tương ứng.
        private void ConvertKeySheets()
        {
            foreach (PaWorksheet sheet in _book.Sheets)
            {
                if (string.Equals(sheet.Name, PaExcelFile.KeySheet, StringComparison.OrdinalIgnoreCase))
                {
                    int last = sheet.LastRow;
                    for (int r = 1; r <= last; r++)
                    {
                        PaCell nameCell = sheet.Get(r, 0);
                        PaCell valueCell = sheet.Get(r, 1);
                        string keyName = PaSheet.CleanName(nameCell?.Value as string);
                        if (keyName.Length == 0 || valueCell == null || valueCell.IsEmpty)
                        {
                            continue;
                        }
                        if (_book.Names.Any(n => string.Equals(n.Name, keyName, StringComparison.OrdinalIgnoreCase)))
                        {
                            continue;
                        }
                        _book.Names.Add(new PaSheetName { Name = keyName, Sheet = sheet.Name, Cell = PaAddress.Cell(r, 1) });
                    }
                }
                else if (sheet.Name.StartsWith(PaExcelFile.TablePrefix, StringComparison.OrdinalIgnoreCase) && sheet.Name.Length > PaExcelFile.TablePrefix.Length)
                {
                    int lastRow = sheet.LastRow;
                    int lastCol = -1;
                    // Các cột tiêu đề liền nhau từ cột A (ô ghi chú đặt sau một cột trống không thuộc bảng).
                    for (int c = 0; c <= sheet.LastCol; c++)
                    {
                        PaCell header = sheet.Get(0, c);
                        if (header == null || header.IsEmpty)
                        {
                            break;
                        }
                        lastCol = c;
                    }
                    if (lastRow < 0 || lastCol < 0)
                    {
                        continue;
                    }
                    PaSheetTable table = new PaSheetTable
                    {
                        Name = PaSheet.CleanName(sheet.Name.Substring(PaExcelFile.TablePrefix.Length)),
                        Sheet = sheet.Name,
                        Range = new PaRange(0, 0, lastRow, lastCol).ToString(),
                        HeaderRows = 1
                    };
                    for (int c = 0; c <= lastCol; c++)
                    {
                        PaCell header = sheet.Get(0, c);
                        if (header?.Value is string text && text.TrimStart().StartsWith("*", StringComparison.Ordinal))
                        {
                            header.Value = text.TrimStart().Substring(1).Trim();
                            if (table.SkipColumn < 0)
                            {
                                table.SkipColumn = c;
                            }
                        }
                    }
                    if (!_book.Tables.Any(t => string.Equals(t.Name, table.Name, StringComparison.OrdinalIgnoreCase)))
                    {
                        _book.Tables.Add(table);
                    }
                }
            }
            // Số ô / bảng đã đặt tên là thông tin, không phải cảnh báo: màn hình nhập tự nêu trong dòng tóm tắt.
        }

        // Bảng màu "indexed" chuẩn của Excel.
        private static readonly string[] Indexed =
        {
            "000000", "FFFFFF", "FF0000", "00FF00", "0000FF", "FFFF00", "FF00FF", "00FFFF",
            "000000", "FFFFFF", "FF0000", "00FF00", "0000FF", "FFFF00", "FF00FF", "00FFFF",
            "800000", "008000", "000080", "808000", "800080", "008080", "C0C0C0", "808080",
            "9999FF", "993366", "FFFFCC", "CCFFFF", "660066", "FF8080", "0066CC", "CCCCFF",
            "000080", "FF00FF", "FFFF00", "00FFFF", "800080", "800000", "008080", "0000FF",
            "00CCFF", "CCFFFF", "CCFFCC", "FFFF99", "99CCFF", "FF99CC", "CC99FF", "FFCC99",
            "3366FF", "33CCCC", "99CC00", "FFCC00", "FF9900", "FF6600", "666699", "969696",
            "003366", "339966", "003300", "333300", "993300", "993366", "333399", "333333"
        };
    }
}
