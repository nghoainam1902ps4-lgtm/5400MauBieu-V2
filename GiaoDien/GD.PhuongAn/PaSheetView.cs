using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;
using Controls.Controls;
using Controls.Helpers;
using Models.PhuongAn;
using unvell.ReoGrid;
using unvell.ReoGrid.Events;
using unvell.ReoGrid.Graphics;
using Size = System.Drawing.Size;
using Point = System.Drawing.Point;

namespace GD.PhuongAn;

// Bảng tính trong phần mềm: lưới ReoGrid chỉ để hiển thị/nhập; dữ liệu, công thức, cách tính và định dạng do PaWorkbook giữ.
// ReoGrid không bao giờ giữ công thức: mỗi ô trên lưới chỉ là chữ đã định dạng sẵn.
public sealed class PaSheetView : UserControl
{
    private const int UndoLimit = 60;

    private readonly ReoGridControl _grid;

    private readonly TextBox _formula;

    private readonly Label _address;

    private readonly Label _status;

    // Khoá Word chia hai tab: Bảng (chèn cả bảng) và Ô (điền vào dòng hồ sơ cùng tên).
    private ListView _tablesList;

    private ListView _cellsList;

    private TabControl _nameTabs;

    private Panel _namesPanel;

    private Splitter _namesSplitter;

    private Label _namesHint;

    private Button_5491 _btNewName;

    private ToolStripButton _toggleNames;

    // Ẩn / hiện khung khoá Word nhớ trong lần chạy (mở bảng tính khác vẫn giữ như lần trước).
    private static bool s_namesHidden;

    private ListView _names => _nameTabs.SelectedIndex <= 0 ? _tablesList : _cellsList;

    private readonly ToolStrip _tools;

    private readonly Dictionary<Worksheet, Dictionary<long, string>> _shown = new Dictionary<Worksheet, Dictionary<long, string>>();

    private readonly Dictionary<Worksheet, Dictionary<long, ReoGridHorAlign>> _align = new Dictionary<Worksheet, Dictionary<long, ReoGridHorAlign>>();

    private readonly HashSet<Worksheet> _hooked = new HashSet<Worksheet>();

    private readonly List<UndoStep> _undo = new List<UndoStep>();

    private readonly List<UndoStep> _redo = new List<UndoStep>();

    // Một bước hoàn tác: chụp cả sổ tính (Json) cho thao tác đổi nhiều thứ, hoặc chỉ nội dung cũ của một ô khi người dùng
    // gõ vào ô (gõ liên tục không phải tuần tự hoá cả sổ tính sau mỗi ô, 60 bước hoàn tác không giữ 60 bản sổ tính).
    private sealed class UndoStep
    {
        public string Json;

        public string Sheet;

        public int Row;

        public int Col;

        // Nội dung ô trước khi sửa; null = ô trống.
        public PaCell Cell;

        public static UndoStep OfCell(PaWorksheet sheet, int row, int col)
        {
            return new UndoStep { Sheet = sheet.Name, Row = row, Col = col, Cell = sheet.Get(row, col)?.Clone() };
        }
    }

    private PaClip _clip;

    private bool _sync;

    private bool _formulaDirty;

    private List<string> _cycles = new List<string>();

    public PaWorkbook Book { get; private set; }

    public bool Dirty { get; set; }

    // Người dùng vừa sửa sổ tính.
    public event EventHandler Changed;

    public PaSheetView()
    {
        Font = new Font("Microsoft Sans Serif", 10f);
        _grid = new ReoGridControl { Dock = DockStyle.Fill, SheetTabNewButtonVisible = false };
        // Thanh tên sheet chiếm nửa bề ngang (mặc định quá hẹp, không thấy tên sheet).
        _grid.Resize += delegate { _grid.SheetTabWidth = Math.Max(DpiScale(200), _grid.Width * 3 / 5); };
        _tools = BuildToolbar();
        _toggleNames = new ToolStripButton { Alignment = ToolStripItemAlignment.Right, DisplayStyle = ToolStripItemDisplayStyle.Text, ToolTipText = "Ẩn / hiện khung Bảng và Ô đặt tên cho Word bên phải" };
        _toggleNames.Click += delegate { SetNamesVisible(!_namesPanel.Visible); };
        _tools.Items.Add(_toggleNames);
        Panel bar = new Panel { Dock = DockStyle.Top, Height = DpiScale(30), Padding = new Padding(2) };
        _address = new Label { Dock = DockStyle.Left, Width = DpiScale(90), TextAlign = ContentAlignment.MiddleCenter, BorderStyle = BorderStyle.FixedSingle, Font = new Font("Microsoft Sans Serif", 10f, FontStyle.Bold) };
        Label fx = new Label { Dock = DockStyle.Left, Width = DpiScale(30), Text = "fx", TextAlign = ContentAlignment.MiddleCenter, Font = new Font("Times New Roman", 11f, FontStyle.Italic) };
        _formula = new TextBox { Dock = DockStyle.Fill, Font = new Font("Microsoft Sans Serif", 11f) };
        bar.Controls.Add(_formula);
        bar.Controls.Add(fx);
        bar.Controls.Add(_address);
        _status = new Label { Dock = DockStyle.Bottom, Height = DpiScale(24), TextAlign = ContentAlignment.MiddleLeft, Padding = new Padding(4, 0, 0, 0), BackColor = SystemColors.Control };
        _namesPanel = BuildNamesPanel();
        _namesSplitter = new Splitter { Dock = DockStyle.Right, Width = DpiScale(5), MinSize = DpiScale(260), BackColor = SystemColors.Control };
        Controls.Add(_grid);
        Controls.Add(_namesSplitter);
        Controls.Add(_namesPanel);
        SetNamesVisible(!s_namesHidden);
        Controls.Add(bar);
        Controls.Add(_tools);
        Controls.Add(_status);
        _formula.KeyDown += Formula_KeyDown;
        _formula.TextChanged += delegate
        {
            if (!_sync)
            {
                _formulaDirty = true;
            }
        };
        _formula.Leave += delegate
        {
            if (_formulaDirty)
            {
                CommitFormulaBar(moveDown: false);
            }
        };
        _grid.CurrentWorksheetChanged += delegate
        {
            if (!_sync)
            {
                PaWorksheet sheet = ModelOf(_grid.CurrentWorksheet);
                if (sheet != null)
                {
                    Book.ActiveSheet = Book.Sheets.IndexOf(sheet);
                }
                UpdateFormulaBar();
            }
        };
        _grid.ContextMenuStrip = BuildCellMenu();
        _grid.RowHeaderContextMenuStrip = BuildRowMenu();
        _grid.ColumnHeaderContextMenuStrip = BuildColumnMenu();
        _grid.SheetTabContextMenuStrip = BuildSheetMenu();
    }

    private static int DpiScale(int value)
    {
        return DpiHelper.Scale(value);
    }

    // ================================================================== nạp / vẽ

    public void LoadBook(PaWorkbook book)
    {
        Book = book;
        _undo.Clear();
        _redo.Clear();
        Dirty = false;
        Recalculate();
        RenderAll();
        RefreshNames();
    }

    // Thay cả sổ tính (nhập file Excel, làm lại từ mẫu); Hoàn tác lấy lại được sổ cũ.
    public void ReplaceBook(PaWorkbook book)
    {
        EndEdit();
        if (Book != null)
        {
            Snapshot();
        }
        Book = book;
        Recalculate();
        RenderAll();
        RefreshNames();
        MarkChanged();
    }

    private void Recalculate()
    {
        try
        {
            _cycles = XlCalc.Calculate(Book).Cycles;
        }
        catch (InvalidOperationException ex)
        {
            _cycles = new List<string>();
            _status.Text = ex.Message;
        }
    }

    private PaWorksheet ModelOf(Worksheet ws)
    {
        return ws == null ? null : Book?.Sheet(ws.Name);
    }

    private Worksheet ViewOf(PaWorksheet sheet)
    {
        return _grid.Worksheets.FirstOrDefault(w => string.Equals(w.Name, sheet.Name, StringComparison.OrdinalIgnoreCase));
    }

    private void RenderAll()
    {
        _sync = true;
        try
        {
            // Dùng lại các worksheet đang có (đổi tên tạm trước để không trùng tên), thêm/bớt cho đủ số sheet.
            List<Worksheet> old = _grid.Worksheets.ToList();
            _shown.Clear();
            _align.Clear();
            for (int i = 0; i < old.Count; i++)
            {
                old[i].Name = "~" + Guid.NewGuid().ToString("N");
            }
            for (int i = 0; i < Book.Sheets.Count; i++)
            {
                PaWorksheet sheet = Book.Sheets[i];
                Worksheet ws;
                if (i < old.Count)
                {
                    ws = old[i];
                    ws.Name = sheet.Name;
                }
                else
                {
                    ws = _grid.CreateWorksheet(sheet.Name);
                    _grid.AddWorksheet(ws);
                }
                if (_hooked.Add(ws))
                {
                    Hook(ws);
                }
                RenderSheet(ws, sheet);
            }
            for (int i = Book.Sheets.Count; i < old.Count; i++)
            {
                _hooked.Remove(old[i]);
                _grid.RemoveWorksheet(old[i]);
            }
            int active = Math.Max(0, Math.Min(Book.ActiveSheet, _grid.Worksheets.Count - 1));
            _grid.CurrentWorksheet = _grid.Worksheets[active];
            _grid.ClearActionHistory();
        }
        finally
        {
            _sync = false;
        }
        UpdateFormulaBar();
    }

    // Vẽ lại một sheet tại chỗ (sau chèn/xoá dòng cột, gộp ô...), giữ vị trí ô đang chọn.
    private void Rerender(PaWorksheet sheet)
    {
        Worksheet ws = ViewOf(sheet);
        if (ws == null)
        {
            RenderAll();
            return;
        }
        RangePosition selection = ws.SelectionRange;
        _sync = true;
        try
        {
            RenderSheet(ws, sheet);
            if (!selection.IsEmpty)
            {
                ws.SelectRange(Clamp(selection, ws));
                ws.ScrollToCell(Math.Min(selection.Row, ws.RowCount - 1), Math.Min(selection.Col, ws.ColumnCount - 1));
            }
            _grid.ClearActionHistory();
        }
        finally
        {
            _sync = false;
        }
        UpdateFormulaBar();
    }

    private static RangePosition Clamp(RangePosition r, Worksheet ws)
    {
        int row = Math.Min(r.Row, ws.RowCount - 1);
        int col = Math.Min(r.Col, ws.ColumnCount - 1);
        return new RangePosition(row, col, Math.Max(1, Math.Min(r.Rows, ws.RowCount - row)), Math.Max(1, Math.Min(r.Cols, ws.ColumnCount - col)));
    }

    private void Hook(Worksheet ws)
    {
        Configure(ws);
        ws.BeforeCellEdit += Ws_BeforeCellEdit;
        ws.AfterCellEdit += Ws_AfterCellEdit;
        ws.BeforeCellKeyDown += Ws_BeforeCellKeyDown;
        ws.BeforeCopy += (s, e) =>
        {
            e.IsCancelled = true;
            CopySelection(cut: false);
        };
        ws.BeforeCut += (s, e) =>
        {
            e.IsCancelled = true;
            CopySelection(cut: true);
        };
        ws.BeforePaste += (s, e) =>
        {
            e.IsCancelled = true;
            PasteClipboard();
        };
        ws.FocusPosChanged += (s, e) => UpdateFormulaBar();
        ws.SelectionRangeChanged += (s, e) => UpdateFormulaBar();
        ws.ColumnsWidthChanged += (s, e) =>
        {
            if (_sync)
            {
                return;
            }
            PaWorksheet sheet = ModelOf(ws);
            for (int c = e.Index; c < e.Index + e.Count; c++)
            {
                sheet.ColWidths[c] = e.Width;
            }
            MarkChanged();
        };
        ws.RowsHeightChanged += (s, e) =>
        {
            if (_sync)
            {
                return;
            }
            PaWorksheet sheet = ModelOf(ws);
            for (int r = e.Row; r < e.Row + e.Count; r++)
            {
                sheet.RowHeights[r] = e.Height;
            }
            MarkChanged();
        };
    }

    // Lưới chỉ hiện chữ đã định dạng sẵn: tắt mọi tự định dạng / tự tính / kéo thả của ReoGrid.
    private static void Configure(Worksheet ws)
    {
        ws.DisableSettings(WorksheetSettings.Edit_AutoFormatCell | WorksheetSettings.Edit_FriendlyPercentInput | WorksheetSettings.Edit_DragSelectionToFillSerial
            | WorksheetSettings.Edit_DragSelectionToMoveCells | WorksheetSettings.Behavior_DragToMoveCells | WorksheetSettings.Edit_AutoAdjustRowHeight
            | WorksheetSettings.Edit_AutoExpandRowHeight | WorksheetSettings.Edit_AutoExpandColumnWidth | WorksheetSettings.Edit_AutoAdjustColumnWidth
            | WorksheetSettings.Formula_AutoUpdateReferenceCell | WorksheetSettings.Formula_AutoFormat | WorksheetSettings.Formula_AutoPickingCellAddress
            | WorksheetSettings.Behavior_MouseWheelToZoom);
        // Giống Excel: Enter xuống ô dưới (mặc định của ReoGrid là sang phải), Tab sang phải.
        ws.SelectionForwardDirection = SelectionForwardDirection.Down;
    }

    private void RenderSheet(Worksheet ws, PaWorksheet sheet)
    {
        ws.SuspendUIUpdates();
        try
        {
            int rows = Math.Max(sheet.RowCount, sheet.LastRow + 1);
            int cols = Math.Max(sheet.ColCount, sheet.LastCol + 1);
            foreach (PaRange m in sheet.MergeRanges())
            {
                rows = Math.Max(rows, m.Row2 + 1);
                cols = Math.Max(cols, m.Col2 + 1);
            }
            ws.Reset(Math.Max(rows, 1), Math.Max(cols, 1));
            // Reset trả cài đặt về mặc định: tắt lại, nếu không ReoGrid tự đổi chữ "1.000.000" thành số và hiện "1000000".
            Configure(ws);
            ws.SetRangeStyles(RangePosition.EntireRange, new WorksheetRangeStyle
            {
                Flag = PlainStyleFlag.FontName | PlainStyleFlag.FontSize | PlainStyleFlag.VerticalAlign,
                FontName = Book.DefaultFontName,
                FontSize = Book.DefaultFontSize,
                VAlign = ReoGridVerAlign.Bottom
            });
            ws.SetColumnsWidth(0, cols, (ushort)Math.Max(1, sheet.DefaultColWidth));
            ws.SetRowsHeight(0, rows, (ushort)Math.Max(1, sheet.DefaultRowHeight));
            foreach (KeyValuePair<int, int> w in sheet.ColWidths.Where(q => q.Key < cols))
            {
                ws.SetColumnsWidth(w.Key, 1, (ushort)Math.Max(0, w.Value));
            }
            foreach (KeyValuePair<int, int> h in sheet.RowHeights.Where(q => q.Key < rows))
            {
                ws.SetRowsHeight(h.Key, 1, (ushort)Math.Max(0, h.Value));
            }
            foreach (int r in sheet.HiddenRows.Where(q => q < rows))
            {
                ws.HideRows(r, 1);
            }
            foreach (int c in sheet.HiddenCols.Where(q => q < cols))
            {
                ws.HideColumns(c, 1);
            }
            Dictionary<long, string> shown = new Dictionary<long, string>();
            Dictionary<long, ReoGridHorAlign> align = new Dictionary<long, ReoGridHorAlign>();
            _shown[ws] = shown;
            _align[ws] = align;
            foreach (KeyValuePair<long, PaCell> item in sheet.Cells)
            {
                int r = PaWorksheet.Row(item.Key);
                int c = PaWorksheet.Col(item.Key);
                PaCell cell = item.Value;
                PaCellStyle style = Book.Style(cell.Style);
                if (cell.Style != 0)
                {
                    ApplyStyle(ws, r, c, style, cell.Current, align, item.Key);
                    ApplyBorders(ws, r, c, style);
                }
                else
                {
                    ApplyAlign(ws, r, c, style, cell.Current, align, item.Key);
                }
                string text = XlFormat.Format(cell.Current, style.NumberFormat);
                if (text.Length > 0)
                {
                    ws.SetCellData(r, c, Safe(text));
                    shown[item.Key] = text;
                }
            }
            foreach (PaRange m in sheet.MergeRanges())
            {
                try
                {
                    ws.MergeRange(m.Row1, m.Col1, m.Rows, m.Cols);
                }
                catch (Exception)
                {
                    // Vùng gộp chồng nhau trong file gốc: bỏ qua.
                }
            }
            if (sheet.FrozenRows > 0 || sheet.FrozenCols > 0)
            {
                ws.FreezeToCell(Math.Min(sheet.FrozenRows, rows - 1), Math.Min(sheet.FrozenCols, cols - 1));
            }
        }
        finally
        {
            ws.ResumeUIUpdates();
        }
    }

    // ReoGrid coi chữ bắt đầu bằng "=" là công thức: chèn ký tự rỗng để luôn là chữ.
    private static string Safe(string text)
    {
        return text.StartsWith("=", StringComparison.Ordinal) ? "​" + text : text;
    }

    private static ReoGridHorAlign Align(PaCellStyle style, object value)
    {
        switch (style.HAlign)
        {
            case "left":
                return ReoGridHorAlign.Left;
            case "center":
                return ReoGridHorAlign.Center;
            case "right":
                return ReoGridHorAlign.Right;
        }
        return value is double || value is XlError ? ReoGridHorAlign.Right : value is bool ? ReoGridHorAlign.Center : ReoGridHorAlign.Left;
    }

    private static void ApplyAlign(Worksheet ws, int r, int c, PaCellStyle style, object value, Dictionary<long, ReoGridHorAlign> cache, long key)
    {
        ReoGridHorAlign align = Align(style, value);
        if (cache.TryGetValue(key, out ReoGridHorAlign old) ? old == align : align == ReoGridHorAlign.Left)
        {
            return;
        }
        ws.SetRangeStyles(r, c, 1, 1, new WorksheetRangeStyle { Flag = PlainStyleFlag.HorizontalAlign, HAlign = align });
        cache[key] = align;
    }

    private void ApplyStyle(Worksheet ws, int r, int c, PaCellStyle style, object value, Dictionary<long, ReoGridHorAlign> cache, long key)
    {
        WorksheetRangeStyle rs = new WorksheetRangeStyle
        {
            Flag = PlainStyleFlag.FontStyleAll | PlainStyleFlag.HorizontalAlign | PlainStyleFlag.VerticalAlign | PlainStyleFlag.TextWrap | PlainStyleFlag.FontName | PlainStyleFlag.FontSize,
            Bold = style.Bold,
            Italic = style.Italic,
            Underline = style.Underline,
            Strikethrough = style.Strike,
            HAlign = Align(style, value),
            VAlign = style.VAlign == "top" ? ReoGridVerAlign.Top : style.VAlign == "middle" ? ReoGridVerAlign.Middle : ReoGridVerAlign.Bottom,
            TextWrapMode = style.Wrap ? TextWrapMode.WordBreak : TextWrapMode.NoWrap,
            FontName = style.FontName ?? Book.DefaultFontName,
            FontSize = style.FontSize > 0 ? style.FontSize : Book.DefaultFontSize
        };
        if (style.FontColor != null)
        {
            rs.Flag |= PlainStyleFlag.TextColor;
            rs.TextColor = new SolidColor(style.FontColor);
        }
        if (style.Fill != null)
        {
            rs.Flag |= PlainStyleFlag.BackColor;
            rs.BackColor = new SolidColor(style.Fill);
        }
        if (style.Indent > 0)
        {
            rs.Flag |= PlainStyleFlag.Indent;
            rs.Indent = (ushort)style.Indent;
        }
        ws.SetRangeStyles(r, c, 1, 1, rs);
        cache[key] = rs.HAlign;
    }

    private static BorderLineStyle LineStyle(int style)
    {
        switch (style)
        {
            case 2:
                return BorderLineStyle.BoldSolid;
            case 3:
                return BorderLineStyle.DoubleLine;
            case 4:
                return BorderLineStyle.Dashed;
            default:
                return BorderLineStyle.Solid;
        }
    }

    private static void ApplyBorders(Worksheet ws, int r, int c, PaCellStyle style)
    {
        void Side(int s, BorderPositions pos)
        {
            if (s > 0)
            {
                ws.SetRangeBorders(r, c, 1, 1, pos, new RangeBorderStyle(SolidColor.Black, LineStyle(s)));
            }
        }
        Side(style.BorderLeft, BorderPositions.Left);
        Side(style.BorderTop, BorderPositions.Top);
        Side(style.BorderRight, BorderPositions.Right);
        Side(style.BorderBottom, BorderPositions.Bottom);
    }

    // Vẽ lại kiểu của một vùng (sau khi đổi định dạng), gồm cả viền chung với ô bên cạnh.
    private void RestyleRange(PaWorksheet sheet, PaRange range)
    {
        Worksheet ws = ViewOf(sheet);
        if (ws == null)
        {
            return;
        }
        _sync = true;
        ws.SuspendUIUpdates();
        try
        {
            RangePosition pos = new RangePosition(range.Row1, range.Col1, range.Rows, range.Cols);
            ws.RemoveRangeStyles(pos, PlainStyleFlag.All);
            ws.SetRangeStyles(pos, new WorksheetRangeStyle
            {
                Flag = PlainStyleFlag.FontName | PlainStyleFlag.FontSize | PlainStyleFlag.VerticalAlign,
                FontName = Book.DefaultFontName,
                FontSize = Book.DefaultFontSize,
                VAlign = ReoGridVerAlign.Bottom
            });
            int r1 = Math.Max(0, range.Row1 - 1);
            int c1 = Math.Max(0, range.Col1 - 1);
            int r2 = Math.Min(ws.RowCount - 1, range.Row2 + 1);
            int c2 = Math.Min(ws.ColumnCount - 1, range.Col2 + 1);
            ws.RemoveRangeBorders(pos, BorderPositions.All);
            Dictionary<long, ReoGridHorAlign> align = _align[ws];
            for (int r = range.Row1; r <= range.Row2; r++)
            {
                for (int c = range.Col1; c <= range.Col2; c++)
                {
                    long key = PaWorksheet.Key(r, c);
                    align.Remove(key);
                    PaCell cell = sheet.Get(r, c);
                    if (cell == null)
                    {
                        continue;
                    }
                    PaCellStyle style = Book.Style(cell.Style);
                    if (cell.Style != 0)
                    {
                        ApplyStyle(ws, r, c, style, cell.Current, align, key);
                    }
                    else
                    {
                        ApplyAlign(ws, r, c, style, cell.Current, align, key);
                    }
                }
            }
            // Viền: vẽ lại cả vòng ô xung quanh để cạnh chung không bị mất.
            for (int r = r1; r <= r2; r++)
            {
                for (int c = c1; c <= c2; c++)
                {
                    PaCell cell = sheet.Get(r, c);
                    if (cell != null && cell.Style != 0)
                    {
                        ApplyBorders(ws, r, c, Book.Style(cell.Style));
                    }
                }
            }
        }
        finally
        {
            ws.ResumeUIUpdates();
            _sync = false;
        }
        RefreshValues();
    }

    // Sau khi tính lại: chỉ đổi chữ các ô có giá trị hiển thị khác trước.
    private void RefreshValues()
    {
        _sync = true;
        try
        {
            foreach (Worksheet ws in _grid.Worksheets)
            {
                PaWorksheet sheet = ModelOf(ws);
                if (sheet == null || !_shown.TryGetValue(ws, out Dictionary<long, string> shown))
                {
                    continue;
                }
                Dictionary<long, ReoGridHorAlign> align = _align[ws];
                HashSet<long> seen = new HashSet<long>();
                foreach (KeyValuePair<long, PaCell> item in sheet.Cells)
                {
                    int r = PaWorksheet.Row(item.Key);
                    int c = PaWorksheet.Col(item.Key);
                    if (r >= ws.RowCount || c >= ws.ColumnCount)
                    {
                        ws.Resize(Math.Max(ws.RowCount, r + 1), Math.Max(ws.ColumnCount, c + 1));
                    }
                    PaCellStyle style = Book.Style(item.Value.Style);
                    string text = XlFormat.Format(item.Value.Current, style.NumberFormat);
                    seen.Add(item.Key);
                    if (!shown.TryGetValue(item.Key, out string old) || old != text)
                    {
                        ws.SetCellData(r, c, Safe(text));
                        shown[item.Key] = text;
                    }
                    ApplyAlign(ws, r, c, style, item.Value.Current, align, item.Key);
                }
                foreach (long key in shown.Keys.Where(k => !seen.Contains(k)).ToList())
                {
                    ws.SetCellData(PaWorksheet.Row(key), PaWorksheet.Col(key), null);
                    shown.Remove(key);
                }
            }
        }
        finally
        {
            _sync = false;
        }
        RefreshNames();
        UpdateFormulaBar();
    }

    // ================================================================== sửa ô

    private PaWorksheet CurrentSheet => ModelOf(_grid.CurrentWorksheet);

    private PaRange Selection
    {
        get
        {
            RangePosition r = _grid.CurrentWorksheet.SelectionRange;
            if (r.IsEmpty)
            {
                CellPosition p = _grid.CurrentWorksheet.FocusPos;
                return new PaRange(p.Row, p.Col, p.Row, p.Col);
            }
            int rows = Math.Min(r.Rows, _grid.CurrentWorksheet.RowCount - r.Row);
            int cols = Math.Min(r.Cols, _grid.CurrentWorksheet.ColumnCount - r.Col);
            return new PaRange(r.Row, r.Col, r.Row + Math.Max(1, rows) - 1, r.Col + Math.Max(1, cols) - 1);
        }
    }

    private void Snapshot()
    {
        _undo.Add(new UndoStep { Json = PaSheet.Serialize(Book) });
        if (_undo.Count > UndoLimit)
        {
            _undo.RemoveAt(0);
        }
        _redo.Clear();
    }

    private void MarkChanged()
    {
        Dirty = true;
        Changed?.Invoke(this, EventArgs.Empty);
    }

    private void Ws_BeforeCellEdit(object sender, CellBeforeEditEventArgs e)
    {
        if (_sync)
        {
            return;
        }
        Worksheet ws = (Worksheet)sender;
        PaWorksheet sheet = ModelOf(ws);
        CellPosition pos = ws.FocusPos;
        _shown[ws].TryGetValue(PaWorksheet.Key(pos.Row, pos.Col), out string shown);
        // Sửa ô (F2 / nhấp đúp): hiện công thức / số gốc. Gõ thẳng ký tự: giữ ký tự vừa gõ.
        if (e.EditText == null || e.EditText == (shown ?? string.Empty) || e.EditText == Safe(shown ?? string.Empty))
        {
            e.EditText = PaSheetEdit.InputText(Book, sheet, pos.Row, pos.Col);
        }
    }

    private void Ws_AfterCellEdit(object sender, CellAfterEditEventArgs e)
    {
        if (_sync || e.EndReason == EndEditReason.Cancel)
        {
            return;
        }
        Worksheet ws = (Worksheet)sender;
        PaWorksheet sheet = ModelOf(ws);
        CellPosition pos = ws.FocusPos;
        string text = Convert.ToString(e.NewData, CultureInfo.InvariantCulture) ?? string.Empty;
        string before = PaSheetEdit.InputText(Book, sheet, pos.Row, pos.Col);
        _shown[ws].TryGetValue(PaWorksheet.Key(pos.Row, pos.Col), out string oldShown);
        if (text == before)
        {
            e.NewData = Safe(oldShown ?? string.Empty);
            return;
        }
        string error = Apply(sheet, pos.Row, pos.Col, text);
        if (error != null)
        {
            e.NewData = Safe(oldShown ?? string.Empty);
            BeginInvoke((Action)(() => MessageBox.Show(FindForm(), "Công thức chưa đúng: " + error + "\r\n\r\nCông thức viết như Excel: =SUM(B2:B10), =ROUND(C5*D5,0), dấu phẩy hoặc chấm phẩy ngăn các đối số.", "Bảng tính", MessageBoxButtons.OK, MessageBoxIcon.Warning)));
            return;
        }
        PaCell cell = sheet.Get(pos.Row, pos.Col);
        string shownNow = cell == null ? string.Empty : XlFormat.Format(cell.Current, Book.Style(cell.Style).NumberFormat);
        _shown[ws][PaWorksheet.Key(pos.Row, pos.Col)] = shownNow;
        e.NewData = Safe(shownNow);
    }

    // Ghi chữ vào ô (đã chụp hoàn tác), tính lại, vẽ lại các ô đổi giá trị.
    private string Apply(PaWorksheet sheet, int row, int col, string text)
    {
        // Nhập một ô chỉ đổi đúng ô đó: giữ nội dung cũ của ô là đủ để hoàn tác.
        UndoStep undo = UndoStep.OfCell(sheet, row, col);
        int styleBefore = sheet.Get(row, col)?.Style ?? 0;
        string error = PaSheetEdit.SetInput(Book, sheet, row, col, text);
        if (error != null)
        {
            return error;
        }
        _undo.Add(undo);
        if (_undo.Count > UndoLimit)
        {
            _undo.RemoveAt(0);
        }
        _redo.Clear();
        Recalculate();
        if ((sheet.Get(row, col)?.Style ?? 0) != styleBefore)
        {
            BeginInvoke((Action)(() => RestyleRange(sheet, new PaRange(row, col, row, col))));
        }
        BeginInvoke((Action)RefreshValues);
        MarkChanged();
        return null;
    }

    private void Ws_BeforeCellKeyDown(object sender, BeforeCellKeyDownEventArgs e)
    {
        Keys key = (Keys)(int)e.KeyCode;
        Keys code = key & Keys.KeyCode;
        bool ctrl = (key & Keys.Control) == Keys.Control;
        if (code == Keys.Delete && !ctrl)
        {
            e.IsCancelled = true;
            ClearSelection();
        }
        else if (ctrl && code == Keys.Z)
        {
            e.IsCancelled = true;
            Undo();
        }
        else if (ctrl && code == Keys.Y)
        {
            e.IsCancelled = true;
            Redo();
        }
        else if (ctrl && code == Keys.B)
        {
            e.IsCancelled = true;
            Format(s => s.Bold = !CurrentStyle().Bold);
        }
        else if (ctrl && code == Keys.I)
        {
            e.IsCancelled = true;
            Format(s => s.Italic = !CurrentStyle().Italic);
        }
        else if (ctrl && code == Keys.U)
        {
            e.IsCancelled = true;
            Format(s => s.Underline = !CurrentStyle().Underline);
        }
        else if (ctrl && (code == Keys.D9 || code == Keys.NumPad9))
        {
            // Như Excel: Ctrl+9 ẩn các dòng đang chọn, Ctrl+Shift+9 hiện lại.
            e.IsCancelled = true;
            HideRows((key & Keys.Shift) != Keys.Shift);
        }
        else if (ctrl && (code == Keys.D0 || code == Keys.NumPad0))
        {
            e.IsCancelled = true;
            HideCols((key & Keys.Shift) != Keys.Shift);
        }
    }

    private PaCellStyle CurrentStyle()
    {
        CellPosition p = _grid.CurrentWorksheet.FocusPos;
        return Book.Style(CurrentSheet.Get(p.Row, p.Col)?.Style ?? 0);
    }

    // Kết thúc ô đang sửa (gọi trước khi lưu).
    public void EndEdit()
    {
        if (_grid.CurrentWorksheet != null && _grid.CurrentWorksheet.IsEditing)
        {
            _grid.CurrentWorksheet.EndEdit(EndEditReason.NormalFinish);
        }
        if (_formulaDirty)
        {
            CommitFormulaBar(moveDown: false);
        }
    }

    // ================================================================== thanh công thức, trạng thái

    private void UpdateFormulaBar()
    {
        if (Book == null || _grid.CurrentWorksheet == null || _sync)
        {
            return;
        }
        Worksheet ws = _grid.CurrentWorksheet;
        PaWorksheet sheet = ModelOf(ws);
        if (sheet == null)
        {
            return;
        }
        CellPosition pos = ws.FocusPos;
        PaRange sel = Selection;
        _address.Text = sel.IsSingle ? PaAddress.Cell(pos.Row, pos.Col) : sel.ToString();
        _sync = true;
        _formula.Text = PaSheetEdit.InputText(Book, sheet, pos.Row, pos.Col);
        _sync = false;
        _formulaDirty = false;
        List<string> parts = new List<string>();
        PaCell cell = sheet.Get(pos.Row, pos.Col);
        if (cell?.FormulaError != null)
        {
            parts.Add("Lỗi công thức: " + cell.FormulaError);
        }
        else if (cell?.Current is XlError err)
        {
            parts.Add(ErrorHint(err));
        }
        if (!sel.IsSingle)
        {
            double sum = 0;
            int count = 0;
            foreach (KeyValuePair<long, PaCell> item in sheet.Cells)
            {
                if (sel.Contains(PaWorksheet.Row(item.Key), PaWorksheet.Col(item.Key)) && item.Value.Current is double d)
                {
                    sum += d;
                    count++;
                }
            }
            if (count > 0)
            {
                parts.Add("Tổng: " + XlFormat.Format(sum, "#,##0.##") + "   Số ô có số: " + count);
            }
        }
        string name = Book.Names.FirstOrDefault(n => string.Equals(n.Sheet, sheet.Name, StringComparison.OrdinalIgnoreCase) && string.Equals(n.Cell, PaAddress.Cell(pos.Row, pos.Col), StringComparison.OrdinalIgnoreCase))?.Name;
        if (name != null)
        {
            parts.Add("Ô này điền vào dòng hồ sơ «" + name + "»");
        }
        if (_cycles.Count > 0)
        {
            parts.Add("Có công thức vòng lặp: " + string.Join(", ", _cycles.Take(3).ToArray()));
        }
        _status.Text = string.Join("     |     ", parts.ToArray());
        _status.ForeColor = cell?.FormulaError != null || cell?.Current is XlError || _cycles.Count > 0 ? Color.Firebrick : SystemColors.ControlText;
    }

    private static string ErrorHint(XlError err)
    {
        if (err == XlError.Div0)
        {
            return "#DIV/0!: chia cho 0 (ô mẫu số đang trống hoặc bằng 0).";
        }
        if (err == XlError.Name)
        {
            return "#NAME?: hàm hoặc tên không có trong phần mềm.";
        }
        if (err == XlError.Ref)
        {
            return "#REF!: công thức trỏ tới ô đã bị xoá.";
        }
        if (err == XlError.Value)
        {
            return "#VALUE!: phép tính gặp chữ thay vì số.";
        }
        if (err == XlError.NA)
        {
            return "#N/A: không tìm thấy giá trị cần tra.";
        }
        if (err == XlError.Cycle)
        {
            return "#VÒNG!: công thức tự trỏ vòng về chính nó.";
        }
        return err.Text;
    }

    private void Formula_KeyDown(object sender, KeyEventArgs e)
    {
        if (e.KeyCode == Keys.Enter)
        {
            e.SuppressKeyPress = true;
            CommitFormulaBar(moveDown: true);
        }
        else if (e.KeyCode == Keys.Escape)
        {
            e.SuppressKeyPress = true;
            UpdateFormulaBar();
            _grid.Focus();
        }
    }

    private void CommitFormulaBar(bool moveDown)
    {
        _formulaDirty = false;
        Worksheet ws = _grid.CurrentWorksheet;
        PaWorksheet sheet = ModelOf(ws);
        if (sheet == null)
        {
            return;
        }
        CellPosition pos = ws.FocusPos;
        if (_formula.Text != PaSheetEdit.InputText(Book, sheet, pos.Row, pos.Col))
        {
            string error = Apply(sheet, pos.Row, pos.Col, _formula.Text);
            if (error != null)
            {
                MessageBox.Show(FindForm(), "Công thức chưa đúng: " + error, "Bảng tính", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                _formula.Focus();
                return;
            }
        }
        if (moveDown)
        {
            _grid.Focus();
            ws.MoveSelectionDown(false);
        }
    }

    // ================================================================== thao tác vùng

    // Làm một thao tác trên sổ tính: chụp hoàn tác, tính lại; vẽ lại cả sheet nếu đổi cấu trúc.
    private void Mutate(Action action, bool structural, PaRange? restyle = null)
    {
        if (_grid.CurrentWorksheet.IsEditing)
        {
            _grid.CurrentWorksheet.EndEdit(EndEditReason.NormalFinish);
        }
        PaWorksheet sheet = CurrentSheet;
        Snapshot();
        action();
        Recalculate();
        if (structural)
        {
            Rerender(sheet);
            RefreshValues();
        }
        else if (restyle.HasValue)
        {
            RestyleRange(sheet, restyle.Value);
        }
        else
        {
            RefreshValues();
        }
        MarkChanged();
    }

    private void ClearSelection()
    {
        PaRange sel = Selection;
        Mutate(() => PaSheetEdit.Clear(CurrentSheet, sel), structural: false);
    }

    private void Format(Action<PaCellStyle> change)
    {
        PaRange sel = Selection;
        Mutate(() => PaSheetEdit.ApplyStyle(Book, CurrentSheet, sel, change), structural: false, restyle: sel);
    }

    private void Borders(bool all, int style)
    {
        PaRange sel = Selection;
        Mutate(() =>
        {
            if (style == 0)
            {
                PaSheetEdit.ApplyStyle(Book, CurrentSheet, sel, s => s.BorderLeft = s.BorderTop = s.BorderRight = s.BorderBottom = 0);
            }
            else
            {
                PaSheetEdit.SetBorders(Book, CurrentSheet, sel, all, style);
            }
        }, structural: false, restyle: sel);
    }

    private void CopySelection(bool cut)
    {
        PaRange sel = Selection;
        _clip = PaSheetEdit.Copy(Book, CurrentSheet, sel, cut);
        try
        {
            Clipboard.SetText(_clip.Text.Length == 0 ? " " : _clip.Text);
        }
        catch (System.Runtime.InteropServices.ExternalException)
        {
        }
        _status.Text = (cut ? "Đã cắt " : "Đã chép ") + sel + ". Chọn ô đích rồi bấm Ctrl+V.";
    }

    private void PasteClipboard()
    {
        string text;
        try
        {
            text = Clipboard.ContainsText() ? Clipboard.GetText() : null;
        }
        catch (System.Runtime.InteropServices.ExternalException)
        {
            text = null;
        }
        PaRange sel = Selection;
        if (_clip != null && (text == null || text == _clip.Text || text == " " && _clip.Text.Length == 0))
        {
            PaClip clip = _clip;
            Mutate(() => PaSheetEdit.Paste(Book, CurrentSheet, sel, clip), structural: true);
            if (clip.Cut)
            {
                _clip = null;
            }
            return;
        }
        if (string.IsNullOrEmpty(text))
        {
            return;
        }
        List<string> errors = null;
        Mutate(() => PaSheetEdit.PasteText(Book, CurrentSheet, sel.Row1, sel.Col1, text, out errors), structural: true);
        if (errors != null && errors.Count > 0)
        {
            _status.Text = "Một số ô dán vào có dạng công thức không hợp lệ, đã giữ dạng chữ: " + string.Join("; ", errors.Take(3).ToArray());
        }
    }

    private void InsertRows(bool below)
    {
        PaRange sel = Selection;
        int index = below ? sel.Row2 + 1 : sel.Row1;
        Mutate(() => PaSheetEdit.InsertRows(Book, CurrentSheet, index, sel.Rows), structural: true);
    }

    private void DeleteRows()
    {
        PaRange sel = Selection;
        Mutate(() => PaSheetEdit.DeleteRows(Book, CurrentSheet, sel.Row1, sel.Rows), structural: true);
    }

    private void InsertCols(bool right)
    {
        PaRange sel = Selection;
        int index = right ? sel.Col2 + 1 : sel.Col1;
        Mutate(() => PaSheetEdit.InsertCols(Book, CurrentSheet, index, sel.Cols), structural: true);
    }

    private void DeleteCols()
    {
        PaRange sel = Selection;
        Mutate(() => PaSheetEdit.DeleteCols(Book, CurrentSheet, sel.Col1, sel.Cols), structural: true);
    }

    private void HideRows(bool hide)
    {
        PaRange sel = Selection;
        Mutate(() =>
        {
            for (int r = sel.Row1; r <= sel.Row2; r++)
            {
                CurrentSheet.HiddenRows.Remove(r);
                if (hide)
                {
                    CurrentSheet.HiddenRows.Add(r);
                }
            }
        }, structural: true);
    }

    private void ShowAllRows()
    {
        if (CurrentSheet.HiddenRows.Count == 0)
        {
            return;
        }
        Mutate(() => CurrentSheet.HiddenRows.Clear(), structural: true);
    }

    private void HideCols(bool hide)
    {
        PaRange sel = Selection;
        Mutate(() =>
        {
            for (int c = sel.Col1; c <= sel.Col2; c++)
            {
                CurrentSheet.HiddenCols.Remove(c);
                if (hide)
                {
                    CurrentSheet.HiddenCols.Add(c);
                }
            }
        }, structural: true);
    }

    private void MergeSelection(bool merge)
    {
        PaRange sel = Selection;
        if (merge && sel.IsSingle)
        {
            return;
        }
        Mutate(() =>
        {
            if (merge)
            {
                PaSheetEdit.Merge(CurrentSheet, sel);
            }
            else
            {
                PaSheetEdit.Unmerge(CurrentSheet, sel);
            }
        }, structural: true);
    }

    private void Freeze()
    {
        CellPosition p = _grid.CurrentWorksheet.FocusPos;
        Mutate(() =>
        {
            PaWorksheet sheet = CurrentSheet;
            bool same = sheet.FrozenRows == p.Row && sheet.FrozenCols == p.Col;
            sheet.FrozenRows = same ? 0 : p.Row;
            sheet.FrozenCols = same ? 0 : p.Col;
        }, structural: true);
    }

    public void Undo()
    {
        if (_undo.Count == 0)
        {
            return;
        }
        UndoStep step = _undo[_undo.Count - 1];
        _undo.RemoveAt(_undo.Count - 1);
        UndoStep back = Restore(step);
        if (back != null)
        {
            _redo.Add(back);
        }
    }

    public void Redo()
    {
        if (_redo.Count == 0)
        {
            return;
        }
        UndoStep step = _redo[_redo.Count - 1];
        _redo.RemoveAt(_redo.Count - 1);
        UndoStep back = Restore(step);
        if (back != null)
        {
            _undo.Add(back);
        }
    }

    // Đưa sổ tính về trạng thái của bước; trả bước ngược lại (để làm lại / hoàn tác tiếp).
    private UndoStep Restore(UndoStep step)
    {
        if (step.Json != null)
        {
            UndoStep whole = new UndoStep { Json = PaSheet.Serialize(Book) };
            RestoreSnapshot(step.Json);
            return whole;
        }
        PaWorksheet sheet = Book.Sheet(step.Sheet);
        if (sheet == null)
        {
            return null;
        }
        UndoStep back = UndoStep.OfCell(sheet, step.Row, step.Col);
        if (step.Cell == null)
        {
            sheet.Remove(step.Row, step.Col);
        }
        else
        {
            PaCell cell = sheet.GetOrAdd(step.Row, step.Col);
            cell.Formula = step.Cell.Formula;
            cell.Value = step.Cell.Value;
            cell.Style = step.Cell.Style;
        }
        Recalculate();
        RestyleRange(sheet, new PaRange(step.Row, step.Col, step.Row, step.Col));
        RefreshValues();
        MarkChanged();
        return back;
    }

    private void RestoreSnapshot(string json)
    {
        string current = _grid.CurrentWorksheet?.Name;
        CellPosition pos = _grid.CurrentWorksheet?.FocusPos ?? new CellPosition(0, 0);
        Book = PaSheet.Deserialize(json);
        int index = Book.SheetIndex(current ?? string.Empty);
        if (index >= 0)
        {
            Book.ActiveSheet = index;
        }
        Recalculate();
        RenderAll();
        RefreshNames();
        if (_grid.CurrentWorksheet != null)
        {
            _grid.CurrentWorksheet.FocusPos = new CellPosition(Math.Min(pos.Row, _grid.CurrentWorksheet.RowCount - 1), Math.Min(pos.Col, _grid.CurrentWorksheet.ColumnCount - 1));
        }
        MarkChanged();
    }

    // ================================================================== sheet

    private void AddSheet()
    {
        string name = Book.NewSheetName();
        Snapshot();
        Book.AddSheet(name);
        Book.ActiveSheet = Book.Sheets.Count - 1;
        RenderAll();
        MarkChanged();
    }

    private void RenameSheet()
    {
        PaWorksheet sheet = CurrentSheet;
        string name = GD_PhuongAn_DatTen.AskText(FindForm(), "Đổi tên sheet", "Tên sheet mới:", sheet.Name, text => PaSheetEdit.CheckSheetName(Book, sheet, text));
        if (name == null || name == sheet.Name)
        {
            return;
        }
        Snapshot();
        PaSheetEdit.RenameSheet(Book, sheet, name);
        Recalculate();
        RenderAll();
        RefreshNames();
        MarkChanged();
    }

    private void DeleteSheet()
    {
        PaWorksheet sheet = CurrentSheet;
        string usage = PaSheetEdit.DescribeUsage(Book, sheet);
        string message = "Xoá sheet \"" + sheet.Name + "\"?" + (usage.Length > 0 ? "\r\n\r\nSheet này đang có: " + usage + "." : string.Empty) + "\r\n\r\nCó thể bấm Hoàn tác (Ctrl+Z) nếu xoá nhầm.";
        if (MessageBox.Show(FindForm(), message, "Xoá sheet", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) != DialogResult.Yes)
        {
            return;
        }
        Snapshot();
        PaSheetEdit.DeleteSheet(Book, sheet);
        Recalculate();
        RenderAll();
        RefreshNames();
        MarkChanged();
    }

    // ================================================================== tên ô / bảng cho Word

    private Panel BuildNamesPanel()
    {
        Panel panel = new Panel { Dock = DockStyle.Right, Width = DpiScale(340), Padding = new Padding(6, 4, 0, 0) };
        _namesHint = new Label { Dock = DockStyle.Top, Height = DpiScale(40), Font = AppTheme.Fonts.Regular9, ForeColor = Color.DimGray };
        _nameTabs = new TabControl { Dock = DockStyle.Fill, Font = AppTheme.Fonts.Regular10, Padding = new Point(DpiScale(10), DpiScale(4)) };
        _tablesList = NewNameList();
        _cellsList = NewNameList();
        TabPage tables = new TabPage("Bảng") { Padding = new Padding(2), UseVisualStyleBackColor = true };
        TabPage cells = new TabPage("Ô") { Padding = new Padding(2), UseVisualStyleBackColor = true };
        tables.Controls.Add(_tablesList);
        cells.Controls.Add(_cellsList);
        _nameTabs.TabPages.Add(tables);
        _nameTabs.TabPages.Add(cells);
        _nameTabs.SelectedIndexChanged += delegate { UpdateNamesTab(); };

        // Nút theo kiểu chung của app; nút đầu đổi theo tab (Bảng: tạo bảng, Ô: đặt tên ô).
        FlowLayoutPanel buttons = new FlowLayoutPanel { Dock = DockStyle.Bottom, Height = DpiScale(84), FlowDirection = FlowDirection.LeftToRight, WrapContents = true, Padding = new Padding(0, DpiScale(6), 0, 0) };
        _btNewName = PaGridHelper.Button("Tạo bảng từ vùng chọn…", 210, ButtonType.AddBox);
        _btNewName.Click += delegate
        {
            if (_nameTabs.SelectedIndex <= 0)
            {
                NameTable(null);
            }
            else
            {
                NameCell();
            }
        };
        Button_5491 edit = PaGridHelper.Button("Sửa…", 90, ButtonType.Edit);
        edit.Click += delegate { EditSelectedName(); };
        Button_5491 delete = PaGridHelper.Button("Xoá tên", 110, ButtonType.Delete);
        delete.Click += delegate { DeleteSelectedName(); };
        Button_5491 copy = PaGridHelper.Button("Chép khoá", 130, ButtonType.Copy);
        copy.Click += delegate { CopySelectedKey(); };
        buttons.Controls.Add(_btNewName);
        buttons.Controls.Add(edit);
        buttons.Controls.Add(delete);
        buttons.Controls.Add(copy);
        panel.Controls.Add(_nameTabs);
        panel.Controls.Add(buttons);
        panel.Controls.Add(_namesHint);
        UpdateNamesTab();
        return panel;
    }

    private ListView NewNameList()
    {
        ListView list = new ListView { Dock = DockStyle.Fill, View = View.Details, FullRowSelect = true, HideSelection = false, MultiSelect = false, ShowItemToolTips = true, Font = AppTheme.Fonts.Regular9, BorderStyle = BorderStyle.None };
        list.Columns.Add("Khoá Word", DpiScale(170));
        list.Columns.Add("Ở đâu", DpiScale(80));
        list.Columns.Add("Giá trị", DpiScale(110));
        list.DoubleClick += delegate { GoToSelectedName(); };
        list.SelectedIndexChanged += delegate
        {
            if (list.SelectedItems.Count == 1)
            {
                GoToSelectedName();
            }
        };
        return list;
    }

    private void UpdateNamesTab()
    {
        // Trước khi tab có handle, SelectedIndex = -1: coi như tab đầu (Bảng).
        bool tables = _nameTabs.SelectedIndex <= 0;
        _namesHint.Text = tables
            ? "[Bảng.Tên]: chèn cả bảng vào Word (dòng trống / 0 tự bỏ theo cột đã chọn)."
            : "[Tên ô]: giá trị ô điền vào cột Dữ liệu của dòng hồ sơ cùng Tên dữ liệu.";
        _btNewName.Text = tables ? "Tạo bảng từ vùng chọn…" : "Đặt tên ô đang chọn…";
        _btNewName.ButtonType = tables ? ButtonType.AddBox : ButtonType.Add;
        _btNewName.Font = AppTheme.Fonts.Regular11;
    }

    private void SetNamesVisible(bool visible)
    {
        _namesPanel.Visible = visible;
        _namesSplitter.Visible = visible;
        s_namesHidden = !visible;
        _toggleNames.Text = visible ? "Ẩn khoá Word ▸" : "◂ Hiện khoá Word";
    }

    private void RefreshNames()
    {
        if (Book == null)
        {
            return;
        }
        object selected = _names.SelectedItems.Count == 1 ? _names.SelectedItems[0].Tag : null;
        _tablesList.BeginUpdate();
        _cellsList.BeginUpdate();
        _tablesList.Items.Clear();
        _cellsList.Items.Clear();
        foreach (PaSheetTable table in Book.Tables)
        {
            PaSheetTableData data = PaSheetDocx.TableData(Book, table);
            ListViewItem item = new ListViewItem(new[]
            {
                "[" + PaSheet.TablePrefix + table.Name + "]",
                table.Sheet + "!" + table.Range,
                data.Error != null ? "Lỗi" : data.DataRows.Count + " dòng"
            }) { Tag = table };
            if (data.Error != null)
            {
                item.ForeColor = Color.Firebrick;
                item.ToolTipText = data.Error;
            }
            _tablesList.Items.Add(item);
            if (ReferenceEquals(table, selected))
            {
                item.Selected = true;
            }
        }
        foreach (PaSheetName name in Book.Names)
        {
            bool ok = PaSheetDocx.Locate(Book, name, out PaWorksheet sheet, out int r, out int c);
            ListViewItem item = new ListViewItem(new[]
            {
                "[" + name.Name + "]",
                name.Sheet + "!" + name.Cell,
                ok ? PaSheetDocx.Display(Book, sheet, r, c) : "Lỗi"
            }) { Tag = name };
            if (!ok)
            {
                item.ForeColor = Color.Firebrick;
            }
            _cellsList.Items.Add(item);
            if (ReferenceEquals(name, selected))
            {
                item.Selected = true;
            }
        }
        _cellsList.EndUpdate();
        _tablesList.EndUpdate();
        _nameTabs.TabPages[0].Text = "Bảng (" + Book.Tables.Count + ")";
        _nameTabs.TabPages[1].Text = "Ô (" + Book.Names.Count + ")";
    }

    private void GoToSelectedName()
    {
        if (_names.SelectedItems.Count != 1)
        {
            return;
        }
        object tag = _names.SelectedItems[0].Tag;
        string sheetName;
        PaRange range;
        if (tag is PaSheetTable table)
        {
            sheetName = table.Sheet;
            if (!PaRange.TryParse(table.Range, out range))
            {
                return;
            }
        }
        else if (tag is PaSheetName name && PaAddress.TryParseCell(name.Cell, out int r, out int c))
        {
            sheetName = name.Sheet;
            range = new PaRange(r, c, r, c);
        }
        else
        {
            return;
        }
        PaWorksheet sheet = Book.Sheet(sheetName);
        Worksheet ws = sheet == null ? null : ViewOf(sheet);
        if (ws == null)
        {
            return;
        }
        if (!ReferenceEquals(_grid.CurrentWorksheet, ws))
        {
            _grid.CurrentWorksheet = ws;
        }
        RangePosition pos = Clamp(new RangePosition(range.Row1, range.Col1, range.Rows, range.Cols), ws);
        ws.SelectRange(pos);
        ws.ScrollToCell(pos.Row, pos.Col);
    }

    // Tên gợi ý: chữ ở ô bên trái (nhãn của chỉ tiêu), bỏ dấu ":".
    private string SuggestName(PaWorksheet sheet, int row, int col)
    {
        for (int c = col - 1; c >= 0 && c >= col - 3; c--)
        {
            PaCell cell = sheet.Get(row, c);
            if (cell?.Current is string s && s.Trim().Length > 0)
            {
                return PaSheet.CleanName(s);
            }
        }
        return string.Empty;
    }

    // Lấy Tên dữ liệu có sẵn của loại hồ sơ (form gắn vào); null = không có nguồn, đặt tên tự do như cũ.
    public Func<IList<string>> DataNameSource { get; set; }

    private IList<string> DataNames()
    {
        try
        {
            IList<string> names = DataNameSource?.Invoke();
            return names != null && names.Count > 0 ? names : null;
        }
        catch (Exception)
        {
            return null;
        }
    }

    private string AskCellName(string title, string prompt, string initial, PaSheetName except)
    {
        IList<string> names = DataNames();
        return names == null
            ? GD_PhuongAn_DatTen.AskText(FindForm(), title, prompt, initial, text => CheckName(text, except))
            : GD_PhuongAn_DatTen.AskDataName(FindForm(), title, prompt, initial, text => CheckName(text, except), names);
    }

    // table: tên bảng không được có dấu chấm ([Bảng.Cột]); tên ô thì được (Tên dữ liệu của hồ sơ có thể có dấu chấm).
    private string CheckName(string name, object except, bool table = false)
    {
        string n = PaSheet.CleanName(name);
        if (n.Length == 0)
        {
            return "Nhập tên.";
        }
        if (n.StartsWith(PaSheet.TablePrefix, StringComparison.OrdinalIgnoreCase))
        {
            return "Tên không bắt đầu bằng \"" + PaSheet.TablePrefix + "\" (phần mềm tự thêm cho bảng).";
        }
        if (table && n.Contains("."))
        {
            return "Tên không chứa dấu chấm (dấu chấm dùng để ngăn tên bảng với tên cột).";
        }
        if (Book.Names.Any(q => !ReferenceEquals(q, except) && string.Equals(q.Name, n, StringComparison.OrdinalIgnoreCase))
            || Book.Tables.Any(q => !ReferenceEquals(q, except) && string.Equals(q.Name, n, StringComparison.OrdinalIgnoreCase)))
        {
            return "Đã có ô/bảng tên \"" + n + "\".";
        }
        return null;
    }

    private void NameCell()
    {
        PaWorksheet sheet = CurrentSheet;
        CellPosition p = _grid.CurrentWorksheet.FocusPos;
        string address = PaAddress.Cell(p.Row, p.Col);
        PaSheetName existing = Book.Names.FirstOrDefault(n => string.Equals(n.Sheet, sheet.Name, StringComparison.OrdinalIgnoreCase) && string.Equals(n.Cell, address, StringComparison.OrdinalIgnoreCase));
        string suggestion = existing?.Name ?? SuggestName(sheet, p.Row, p.Col);
        string name = AskCellName("Đặt tên ô",
            "Ô " + sheet.Name + "!" + address + " (đang là \"" + PaSheetDocx.Display(Book, sheet, p.Row, p.Col) + "\").\r\nTên ô = «Tên dữ liệu» của hồ sơ: giá trị ô điền vào cột Dữ liệu của dòng đó.",
            suggestion, existing);
        if (name == null)
        {
            return;
        }
        Snapshot();
        if (existing != null)
        {
            existing.Name = PaSheet.CleanName(name);
        }
        else
        {
            Book.Names.Add(new PaSheetName { Name = PaSheet.CleanName(name), Sheet = sheet.Name, Cell = address });
        }
        _nameTabs.SelectedIndex = 1;
        RefreshNames();
        UpdateFormulaBar();
        MarkChanged();
    }

    // resume: hộp đang khai báo dở, mở lại sau khi quét chọn vùng trên sheet.
    private void NameTable(PaSheetTable existing, PaSheetTable resume = null)
    {
        if (Book == null || (existing != null && !Book.Tables.Contains(existing)))
        {
            return;
        }
        PaWorksheet sheet = existing == null ? CurrentSheet : Book.Sheet(existing.Sheet) ?? CurrentSheet;
        PaSheetTable draft = resume ?? existing?.Clone() ?? new PaSheetTable { Sheet = sheet.Name, Range = Selection.ToString(), HeaderRows = 1, SkipColumn = -1 };
        if (resume == null && existing == null && Selection.IsSingle)
        {
            MessageBox.Show(FindForm(), "Hãy quét chọn cả vùng bảng trên lưới (gồm dòng tiêu đề) rồi bấm lại.", "Tạo bảng", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }
        if (resume == null && existing != null)
        {
            // Tô vùng bảng đang có trên sheet để thấy bảng nằm đâu.
            ShowRange(draft.Sheet, draft.Range);
        }
        switch (GD_PhuongAn_DatTen.AskTable(FindForm(), Book, draft, text => CheckName(text, existing, table: true), canPick: true))
        {
            case PaTableAnswer.PickRange:
                PickTableRange(existing, draft);
                return;
            case PaTableAnswer.Cancel:
                return;
        }
        Snapshot();
        if (existing != null)
        {
            existing.Name = draft.Name;
            existing.Sheet = draft.Sheet;
            existing.Range = draft.Range;
            existing.HeaderRows = draft.HeaderRows;
            existing.SkipColumn = draft.SkipColumn;
            existing.ColumnNames = draft.ColumnNames;
        }
        else
        {
            Book.Tables.Add(draft);
        }
        _nameTabs.SelectedIndex = 0;
        RefreshNames();
        MarkChanged();
    }

    // Chọn sheet và tô vùng trên lưới.
    private void ShowRange(string sheetName, string range)
    {
        PaWorksheet target = Book.Sheet(sheetName);
        if (target == null || !PaRange.TryParse(range, out PaRange r))
        {
            return;
        }
        Worksheet ws = ViewOf(target);
        if (ws == null)
        {
            return;
        }
        if (!ReferenceEquals(_grid.CurrentWorksheet, ws))
        {
            _grid.CurrentWorksheet = ws;
        }
        ws.SelectRange(Clamp(new RangePosition(r.Row1, r.Col1, r.Rows, r.Cols), ws));
        ws.ScrollToCell(Math.Min(r.Row1, ws.RowCount - 1), Math.Min(r.Col1, ws.ColumnCount - 1));
    }

    // Như ô chọn vùng của Excel: hộp khai báo bảng tạm đóng, thanh nhỏ nổi trên bảng tính hiện vùng đang quét;
    // «Xong» lấy vùng đó, «Huỷ» giữ vùng cũ — rồi mở lại hộp với những gì đã gõ.
    private void PickTableRange(PaSheetTable existing, PaSheetTable draft)
    {
        Form owner = FindForm();
        if (owner == null)
        {
            return;
        }
        ShowRange(draft.Sheet, draft.Range);
        PaDialog bar = new PaDialog("Chọn vùng bảng" + (string.IsNullOrEmpty(draft.Name) ? string.Empty : " " + draft.Name), 480, 128)
        {
            StartPosition = FormStartPosition.Manual
        };
        Label hint = new Label { Dock = DockStyle.Top, Height = DpiScale(26), Text = "Quét chuột chọn vùng bảng trên sheet (gồm dòng tiêu đề)." };
        TextBox_MB box = PaGridHelper.TextBox(null, 11f);
        box.Dock = DockStyle.Top;
        box.Height = DpiScale(32);
        box.ReadOnly = true;
        FlowLayoutPanel buttons = new FlowLayoutPanel { Dock = DockStyle.Bottom, FlowDirection = FlowDirection.RightToLeft, Height = DpiScale(40), Padding = new Padding(0, DpiScale(4), 0, 0) };
        Button_5491 cancel = PaGridHelper.Button("Huỷ", 90);
        Button_5491 ok = PaGridHelper.Button("Xong", 90, ButtonType.Done);
        buttons.Controls.Add(cancel);
        buttons.Controls.Add(ok);
        bar.Controls.Add(box);
        bar.Controls.Add(hint);
        bar.Controls.Add(buttons);
        bar.AcceptButton = ok;
        bar.CancelButton = cancel;
        System.Windows.Forms.Timer timer = new System.Windows.Forms.Timer { Interval = 150 };
        timer.Tick += delegate
        {
            if (Book != null && _grid.CurrentWorksheet != null)
            {
                string text = CurrentSheet?.Name + "!" + Selection;
                if (box.Text != text)
                {
                    box.Text = text;
                }
            }
        };
        ok.Click += delegate
        {
            if (Book != null && CurrentSheet != null)
            {
                draft.Sheet = CurrentSheet.Name;
                draft.Range = Selection.ToString();
            }
            bar.Close();
        };
        cancel.Click += delegate { bar.Close(); };
        bar.FormClosed += (s, e) =>
        {
            timer.Stop();
            timer.Dispose();
            // Đóng màn hình bảng tính khi đang chọn: thôi, không mở lại hộp.
            if (e.CloseReason == CloseReason.FormOwnerClosing || owner.IsDisposed || IsDisposed)
            {
                return;
            }
            BeginInvoke((Action)(() => NameTable(existing, draft)));
        };
        // Góc dưới bên phải (trên khung khoá Word), không che thanh công cụ và lưới.
        Point corner = owner.PointToScreen(new Point(owner.ClientSize.Width - DpiScale(16), owner.ClientSize.Height - DpiScale(70)));
        bar.Location = new Point(Math.Max(0, corner.X - bar.Width), Math.Max(0, corner.Y - bar.Height));
        timer.Start();
        bar.Show(owner);
        _grid.Focus();
    }

    private void EditSelectedName()
    {
        if (_names.SelectedItems.Count != 1)
        {
            return;
        }
        object tag = _names.SelectedItems[0].Tag;
        if (tag is PaSheetTable table)
        {
            NameTable(table);
        }
        else if (tag is PaSheetName name)
        {
            string newName = AskCellName("Đổi tên ô", "Ô " + name.Sheet + "!" + name.Cell + ".\r\nTên ô = «Tên dữ liệu» của hồ sơ: giá trị ô điền vào cột Dữ liệu của dòng đó.", name.Name, name);
            if (newName != null)
            {
                Snapshot();
                name.Name = PaSheet.CleanName(newName);
                RefreshNames();
                MarkChanged();
            }
        }
    }

    private void DeleteSelectedName()
    {
        if (_names.SelectedItems.Count != 1)
        {
            return;
        }
        object tag = _names.SelectedItems[0].Tag;
        Snapshot();
        if (tag is PaSheetTable table)
        {
            Book.Tables.Remove(table);
        }
        else if (tag is PaSheetName name)
        {
            Book.Names.Remove(name);
        }
        RefreshNames();
        MarkChanged();
    }

    private void CopySelectedKey()
    {
        if (_names.SelectedItems.Count != 1)
        {
            return;
        }
        string key = _names.SelectedItems[0].Text;
        try
        {
            Clipboard.SetText(key);
            _status.Text = "Đã chép " + key + " — dán vào file Word mẫu tại chỗ cần điền.";
        }
        catch (System.Runtime.InteropServices.ExternalException)
        {
        }
    }

    // ================================================================== thanh công cụ, menu

    private ToolStrip BuildToolbar()
    {
        ToolStrip tools = new ToolStrip { Dock = DockStyle.Top, GripStyle = ToolStripGripStyle.Hidden, ImageScalingSize = new Size(DpiScale(16), DpiScale(16)), Font = new Font("Microsoft Sans Serif", 9.5f) };
        tools.Items.Add(Tool("Hoàn tác", "Hoàn tác (Ctrl+Z)", Undo));
        tools.Items.Add(Tool("Làm lại", "Làm lại (Ctrl+Y)", Redo));
        tools.Items.Add(new ToolStripSeparator());
        tools.Items.Add(Tool("Cắt", "Cắt (Ctrl+X)", () => CopySelection(cut: true)));
        tools.Items.Add(Tool("Chép", "Chép (Ctrl+C)", () => CopySelection(cut: false)));
        tools.Items.Add(Tool("Dán", "Dán (Ctrl+V) — dán được cả vùng chép từ Excel", PasteClipboard));
        tools.Items.Add(new ToolStripSeparator());
        ToolStripButton bold = Tool("B", "Chữ đậm (Ctrl+B)", () => Format(s => s.Bold = !CurrentStyle().Bold));
        bold.Font = new Font(tools.Font, FontStyle.Bold);
        tools.Items.Add(bold);
        ToolStripButton italic = Tool("I", "Chữ nghiêng (Ctrl+I)", () => Format(s => s.Italic = !CurrentStyle().Italic));
        italic.Font = new Font(tools.Font, FontStyle.Italic);
        tools.Items.Add(italic);
        tools.Items.Add(Tool("≡←", "Canh trái", () => Format(s => s.HAlign = "left")));
        tools.Items.Add(Tool("≡", "Canh giữa", () => Format(s => s.HAlign = "center")));
        tools.Items.Add(Tool("→≡", "Canh phải", () => Format(s => s.HAlign = "right")));
        tools.Items.Add(Tool("Gộp ô", "Gộp các ô đang chọn (bấm lại để bỏ gộp)", () => MergeSelection(!CurrentSheet.MergeRanges().Any(m => m.Intersects(Selection)))));
        ToolStripDropDownButton border = new ToolStripDropDownButton("Viền") { ToolTipText = "Kẻ khung" };
        border.DropDownItems.Add("Kẻ khung tất cả các ô", null, delegate { Borders(true, 1); });
        border.DropDownItems.Add("Viền ngoài", null, delegate { Borders(false, 1); });
        border.DropDownItems.Add("Viền ngoài đậm", null, delegate { Borders(false, 2); });
        border.DropDownItems.Add("Bỏ viền", null, delegate { Borders(true, 0); });
        tools.Items.Add(border);
        ToolStripDropDownButton fill = new ToolStripDropDownButton("Tô nền") { ToolTipText = "Màu nền ô" };
        foreach (KeyValuePair<string, string> color in new Dictionary<string, string>
        {
            { "Không tô", null }, { "Vàng nhạt (ô nhập)", "#FFF2CC" }, { "Xanh nhạt", "#DDEBF7" }, { "Xanh lá nhạt", "#E2EFDA" }, { "Xám nhạt", "#EDEDED" }, { "Cam nhạt", "#FCE4D6" }
        })
        {
            string hex = color.Value;
            fill.DropDownItems.Add(color.Key, null, delegate { Format(s => s.Fill = hex); });
        }
        tools.Items.Add(fill);
        tools.Items.Add(new ToolStripSeparator());
        ToolStripDropDownButton number = new ToolStripDropDownButton("Định dạng số") { ToolTipText = "Cách hiển thị số (cũng là cách điền vào Word)" };
        foreach (KeyValuePair<string, string> fmt in new Dictionary<string, string>
        {
            { "Chung", null }, { "Số nguyên 1.234.567", "#,##0" }, { "Số 1.234,56", "#,##0.00" }, { "Phần trăm 12%", "0%" }, { "Phần trăm 12,5%", "0.0%" },
            { "Phần trăm 12,50%", "0.00%" }, { "Ngày 25/07/2027", "dd/mm/yyyy" }, { "Tiền 1.234.567 đ", "#,##0 \"đ\"" }, { "Chữ (giữ nguyên)", "@" }
        })
        {
            string code = fmt.Value;
            number.DropDownItems.Add(fmt.Key, null, delegate { Format(s => s.NumberFormat = code); });
        }
        tools.Items.Add(number);
        tools.Items.Add(Tool(",0+", "Thêm chữ số thập phân", () => ChangeDecimals(1)));
        tools.Items.Add(Tool(",0−", "Bớt chữ số thập phân", () => ChangeDecimals(-1)));
        tools.Items.Add(new ToolStripSeparator());
        tools.Items.Add(Tool("+ Dòng", "Chèn dòng phía trên dòng đang chọn", () => InsertRows(below: false)));
        tools.Items.Add(Tool("− Dòng", "Xoá các dòng đang chọn", DeleteRows));
        tools.Items.Add(Tool("+ Cột", "Chèn cột bên trái cột đang chọn", () => InsertCols(right: false)));
        tools.Items.Add(Tool("− Cột", "Xoá các cột đang chọn", DeleteCols));
        tools.Items.Add(new ToolStripSeparator());
        tools.Items.Add(Tool("Đặt tên ô", "Đặt tên ô đang chọn trùng Tên dữ liệu của hồ sơ để điền vào dòng đó", NameCell));
        tools.Items.Add(Tool("Tạo bảng", "Đặt tên vùng đang chọn để chèn cả bảng vào Word: [Bảng.Tên]", () => NameTable(null)));
        return tools;
    }

    private static ToolStripButton Tool(string text, string tip, Action action)
    {
        ToolStripButton button = new ToolStripButton(text) { ToolTipText = tip, DisplayStyle = ToolStripItemDisplayStyle.Text };
        button.Click += delegate { action(); };
        return button;
    }

    private void ChangeDecimals(int delta)
    {
        CellPosition p = _grid.CurrentWorksheet.FocusPos;
        string code = PaSheetEdit.ChangeDecimals(Book, CurrentSheet, p.Row, p.Col, delta);
        Format(s => s.NumberFormat = code);
    }

    private ContextMenuStrip BuildCellMenu()
    {
        ContextMenuStrip menu = new ContextMenuStrip();
        menu.Items.Add("Cắt", null, delegate { CopySelection(cut: true); });
        menu.Items.Add("Chép", null, delegate { CopySelection(cut: false); });
        menu.Items.Add("Dán", null, delegate { PasteClipboard(); });
        menu.Items.Add(new ToolStripSeparator());
        menu.Items.Add("Chèn dòng phía trên", null, delegate { InsertRows(below: false); });
        menu.Items.Add("Chèn dòng phía dưới", null, delegate { InsertRows(below: true); });
        menu.Items.Add("Xoá dòng", null, delegate { DeleteRows(); });
        menu.Items.Add("Chèn cột bên trái", null, delegate { InsertCols(right: false); });
        menu.Items.Add("Xoá cột", null, delegate { DeleteCols(); });
        menu.Items.Add(new ToolStripSeparator());
        menu.Items.Add("Xoá nội dung (Delete)", null, delegate { ClearSelection(); });
        menu.Items.Add("Gộp ô", null, delegate { MergeSelection(true); });
        menu.Items.Add("Bỏ gộp ô", null, delegate { MergeSelection(false); });
        menu.Items.Add("Cố định dòng/cột phía trên-trái ô này", null, delegate { Freeze(); });
        menu.Items.Add(new ToolStripSeparator());
        menu.Items.Add("Ẩn các dòng đang chọn (Ctrl+9)", null, delegate { HideRows(true); });
        menu.Items.Add("Hiện dòng ẩn trong vùng chọn (Ctrl+Shift+9)", null, delegate { HideRows(false); });
        menu.Items.Add("Ẩn các cột đang chọn (Ctrl+0)", null, delegate { HideCols(true); });
        menu.Items.Add("Hiện cột ẩn trong vùng chọn", null, delegate { HideCols(false); });
        menu.Items.Add(new ToolStripSeparator());
        menu.Items.Add("Đặt tên ô này (trùng Tên dữ liệu hồ sơ)…", null, delegate { NameCell(); });
        menu.Items.Add("Tạo bảng cho Word từ vùng chọn…", null, delegate { NameTable(null); });
        return menu;
    }

    private ContextMenuStrip BuildRowMenu()
    {
        ContextMenuStrip menu = new ContextMenuStrip();
        menu.Items.Add("Chèn dòng phía trên", null, delegate { InsertRows(below: false); });
        menu.Items.Add("Chèn dòng phía dưới", null, delegate { InsertRows(below: true); });
        menu.Items.Add("Xoá dòng", null, delegate { DeleteRows(); });
        menu.Items.Add(new ToolStripSeparator());
        menu.Items.Add("Ẩn các dòng đang chọn (Ctrl+9)", null, delegate { HideRows(true); });
        menu.Items.Add("Hiện dòng ẩn trong vùng chọn (Ctrl+Shift+9)", null, delegate { HideRows(false); });
        menu.Items.Add("Hiện mọi dòng ẩn của sheet", null, delegate { ShowAllRows(); });
        return menu;
    }

    private ContextMenuStrip BuildColumnMenu()
    {
        ContextMenuStrip menu = new ContextMenuStrip();
        menu.Items.Add("Chèn cột bên trái", null, delegate { InsertCols(right: false); });
        menu.Items.Add("Chèn cột bên phải", null, delegate { InsertCols(right: true); });
        menu.Items.Add("Xoá cột", null, delegate { DeleteCols(); });
        menu.Items.Add(new ToolStripSeparator());
        menu.Items.Add("Ẩn các cột đang chọn (Ctrl+0)", null, delegate { HideCols(true); });
        menu.Items.Add("Hiện cột ẩn trong vùng chọn", null, delegate { HideCols(false); });
        return menu;
    }

    private ContextMenuStrip BuildSheetMenu()
    {
        ContextMenuStrip menu = new ContextMenuStrip();
        menu.Items.Add("Thêm sheet", null, delegate { AddSheet(); });
        menu.Items.Add("Đổi tên sheet…", null, delegate { RenameSheet(); });
        menu.Items.Add("Xoá sheet…", null, delegate { DeleteSheet(); });
        return menu;
    }

    // Thêm sheet / đổi tên / xoá từ nút ngoài (form chứa có thể gọi).
    public void ShowSheetMenu(Control anchor)
    {
        _grid.SheetTabContextMenuStrip.Show(anchor, new Point(0, anchor.Height));
    }
}
