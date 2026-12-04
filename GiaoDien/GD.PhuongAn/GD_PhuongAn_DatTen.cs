using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using Controls.Controls;
using Controls.Helpers;
using Models.PhuongAn;
using Sunny.UI;

namespace GD.PhuongAn;

// Kết quả hộp khai báo bảng: Đồng ý, Huỷ, hoặc người dùng muốn quét chọn vùng trên sheet (hộp tạm đóng).
public enum PaTableAnswer
{
    Cancel,
    Ok,
    PickRange
}

// Hộp nhỏ của bảng tính: hỏi một tên (ô, sheet) hoặc khai báo bảng chèn vào Word.
// Hộp theo kiểu form chung của app (PaDialog), ShowDialog(owner) để luôn nổi trên màn hình bảng tính đang mở.
public static class GD_PhuongAn_DatTen
{
    private static PaDialog NewDialog(string title, int width, int height)
    {
        return new PaDialog(title, width, height);
    }

    // Ô nhập theo kiểu app (TextBox_MB), cao bằng nút.
    private static TextBox_MB NewTextBox(string text)
    {
        TextBox_MB box = PaGridHelper.TextBox(text, 11f);
        box.Height = DpiHelper.Scale(32);
        return box;
    }

    // Hộp chọn theo kiểu app (UIComboBox, chỉ chọn không gõ).
    private static UIComboBox NewComboBox()
    {
        return new UIComboBox
        {
            DropDownStyle = UIDropDownStyle.DropDownList,
            Font = new Font(AppTheme.FontName, 10.5f),
            Height = DpiHelper.Scale(32),
            MinimumSize = new Size(1, 1),
            MaxDropDownItems = 12
        };
    }

    private static FlowLayoutPanel Buttons(Form form, out Button_5491 ok)
    {
        FlowLayoutPanel panel = new FlowLayoutPanel { Dock = DockStyle.Bottom, FlowDirection = FlowDirection.RightToLeft, Height = DpiHelper.Scale(44), Padding = new Padding(0, DpiHelper.Scale(6), 0, 0) };
        Button_5491 cancel = PaGridHelper.Button("Huỷ", 90);
        cancel.DialogResult = DialogResult.Cancel;
        ok = PaGridHelper.Button("Đồng ý", 100, ButtonType.Check);
        panel.Controls.Add(cancel);
        panel.Controls.Add(ok);
        form.AcceptButton = ok;
        form.CancelButton = cancel;
        return panel;
    }

    // Tự xử lý Ctrl+V / Shift+Insert / Ctrl+A: chữ chép từ Excel/Word thường kèm xuống dòng, tab — gộp thành một dòng.
    // Không trông vào phím tắt sẵn có của TextBox vì bộ gõ / hook bàn phím đôi khi nuốt mất.
    private static void EnablePaste(UITextBox box)
    {
        box.KeyDown += (s, e) =>
        {
            if ((e.Control && e.KeyCode == Keys.V) || (e.Shift && e.KeyCode == Keys.Insert))
            {
                e.Handled = true;
                e.SuppressKeyPress = true;
                string text;
                try
                {
                    text = Clipboard.ContainsText() ? Clipboard.GetText() : null;
                }
                catch (System.Runtime.InteropServices.ExternalException)
                {
                    text = null;
                }
                if (!string.IsNullOrEmpty(text))
                {
                    box.SelectedText = string.Join(" ", text.Split(new[] { '\r', '\n', '\t' }, StringSplitOptions.RemoveEmptyEntries)).Trim();
                }
            }
            else if (e.Control && e.KeyCode == Keys.A)
            {
                e.Handled = true;
                e.SuppressKeyPress = true;
                box.SelectAll();
            }
        };
    }

    // Trả tên đã nhập (đã kiểm tra) hoặc null nếu bấm Huỷ. validate trả câu báo lỗi, null = hợp lệ.
    public static string AskText(IWin32Window owner, string title, string prompt, string initial, Func<string, string> validate)
    {
        using Form form = NewDialog(title, 520, 190);
        Label label = new Label { Dock = DockStyle.Top, Text = prompt, Height = DpiHelper.Scale(64) };
        TextBox_MB box = NewTextBox(initial);
        box.Dock = DockStyle.Top;
        EnablePaste(box);
        Label error = new Label { Dock = DockStyle.Top, ForeColor = Color.Firebrick, Height = DpiHelper.Scale(40), Padding = new Padding(0, DpiHelper.Scale(4), 0, 0) };
        FlowLayoutPanel buttons = Buttons(form, out Button_5491 ok);
        form.Controls.Add(error);
        form.Controls.Add(box);
        form.Controls.Add(label);
        form.Controls.Add(buttons);
        string result = null;
        ok.Click += delegate
        {
            string message = validate?.Invoke(box.Text);
            if (message != null)
            {
                error.Text = message;
                box.Focus();
                return;
            }
            result = box.Text.Trim();
            form.DialogResult = DialogResult.OK;
        };
        box.TextChanged += delegate { error.Text = string.Empty; };
        form.Shown += delegate
        {
            box.Focus();
            box.SelectAll();
        };
        return form.ShowDialog(owner) == DialogResult.OK ? result : null;
    }

    // So khớp không dấu, không phân biệt hoa thường (gõ "nhu cau von" vẫn ra "Tổng nhu cầu vốn").
    internal static string Fold(string text)
    {
        string d = (text ?? string.Empty).Replace('đ', 'd').Replace('Đ', 'D').Normalize(System.Text.NormalizationForm.FormD);
        System.Text.StringBuilder sb = new System.Text.StringBuilder(d.Length);
        foreach (char ch in d)
        {
            if (System.Globalization.CharUnicodeInfo.GetUnicodeCategory(ch) != System.Globalization.UnicodeCategory.NonSpacingMark)
            {
                sb.Append(char.ToLowerInvariant(ch));
            }
        }
        return string.Join(" ", sb.ToString().Split(new[] { ' ', '\t' }, StringSplitOptions.RemoveEmptyEntries));
    }

    // Đặt tên ô: chọn một Tên dữ liệu có sẵn của hồ sơ (gõ để lọc, nháy đúp để chọn) hoặc gõ tên khác.
    // Giá trị ô sẽ điền vào cột Dữ liệu của dòng hồ sơ cùng tên. Trả tên hoặc null nếu Huỷ.
    public static string AskDataName(IWin32Window owner, string title, string prompt, string initial, Func<string, string> validate, IList<string> dataNames)
    {
        using Form form = NewDialog(title, 600, 520);
        Label label = new Label { Dock = DockStyle.Top, Text = prompt, Height = DpiHelper.Scale(64) };
        TextBox_MB box = NewTextBox(initial);
        box.Dock = DockStyle.Top;
        EnablePaste(box);
        Label match = new Label { Dock = DockStyle.Top, Height = DpiHelper.Scale(26), Padding = new Padding(0, DpiHelper.Scale(4), 0, 0) };
        Label listTitle = new Label { Dock = DockStyle.Top, Height = DpiHelper.Scale(24), ForeColor = Color.DimGray };
        ListBox list = new ListBox { Dock = DockStyle.Fill, IntegralHeight = false, Font = new Font(AppTheme.FontName, 10.5f), BorderStyle = BorderStyle.FixedSingle };
        Label error = new Label { Dock = DockStyle.Bottom, ForeColor = Color.Firebrick, Height = DpiHelper.Scale(30), Padding = new Padding(0, DpiHelper.Scale(4), 0, 0) };
        FlowLayoutPanel buttons = Buttons(form, out Button_5491 ok);
        form.Controls.Add(list);
        form.Controls.Add(listTitle);
        form.Controls.Add(match);
        form.Controls.Add(box);
        form.Controls.Add(label);
        form.Controls.Add(error);
        form.Controls.Add(buttons);
        List<KeyValuePair<string, string>> folded = dataNames.Select(n => new KeyValuePair<string, string>(n, Fold(n))).ToList();
        bool picking = false;

        string allTitle = "Tên dữ liệu có sẵn trong hồ sơ (" + dataNames.Count + ") — gõ để lọc, nháy đúp để chọn:";
        void Refill()
        {
            string key = Fold(box.Text);
            List<string> shown = folded.Where(item => key.Length == 0 || item.Value.Contains(key)).Select(item => item.Key).ToList();
            // Chữ gõ (hoặc tên gợi ý lấy từ ô bên cạnh) không khớp tên nào: hiện cả danh sách để chọn, không để trống.
            bool none = shown.Count == 0;
            listTitle.Text = none
                ? "Không tên nào chứa chữ đang gõ — hiện cả " + dataNames.Count + " tên, nháy đúp để chọn:"
                : allTitle;
            list.BeginUpdate();
            list.Items.Clear();
            list.Items.AddRange((none ? dataNames : shown).Cast<object>().ToArray());
            list.EndUpdate();
        }

        void ShowMatch()
        {
            string n = PaSheet.CleanName(box.Text);
            bool found = n.Length > 0 && dataNames.Any(d => string.Equals(d, n, StringComparison.OrdinalIgnoreCase));
            match.ForeColor = found ? Color.SeaGreen : Color.DarkOrange;
            match.Text = n.Length == 0 ? string.Empty
                : found ? "✓ Có dòng hồ sơ «" + n + "»: giá trị ô sẽ điền vào cột Dữ liệu của dòng đó."
                : "Chưa có dòng hồ sơ tên này: sẽ không điền được (chọn một tên trong danh sách).";
        }

        string result = null;
        void Accept()
        {
            string message = validate?.Invoke(box.Text);
            if (message != null)
            {
                error.Text = message;
                box.Focus();
                return;
            }
            result = PaSheet.CleanName(box.Text);
            form.DialogResult = DialogResult.OK;
        }

        box.TextChanged += delegate
        {
            error.Text = string.Empty;
            ShowMatch();
            if (!picking)
            {
                Refill();
            }
        };
        box.KeyDown += (s, e) =>
        {
            if (e.KeyCode == Keys.Down && list.Items.Count > 0)
            {
                e.Handled = true;
                list.Focus();
                list.SelectedIndex = 0;
            }
        };
        list.SelectedIndexChanged += delegate
        {
            if (list.Focused && list.SelectedItem is string picked)
            {
                // Chọn trong danh sách: điền vào ô tên, giữ nguyên danh sách đang lọc.
                picking = true;
                box.Text = picked;
                picking = false;
            }
        };
        list.DoubleClick += delegate
        {
            if (list.SelectedItem is string picked)
            {
                picking = true;
                box.Text = picked;
                picking = false;
                Accept();
            }
        };
        ok.Click += delegate { Accept(); };
        Refill();
        ShowMatch();
        form.Shown += delegate
        {
            box.Focus();
            box.SelectAll();
        };
        return form.ShowDialog(owner) == DialogResult.OK ? result : null;
    }

    // Khai báo bảng chèn vào Word: tên, sheet, vùng, số dòng tiêu đề, cột dùng để bỏ dòng trống/0.
    // Sửa trực tiếp draft khi bấm Đồng ý. canPick: có nút «Chọn trên sheet…» (trả PickRange, draft giữ các ô đang gõ).
    public static PaTableAnswer AskTable(IWin32Window owner, PaWorkbook book, PaSheetTable draft, Func<string, string> validateName, bool canPick = false)
    {
        using Form form = NewDialog("Bảng chèn vào Word", 700, 440);
        TableLayoutPanel grid = new TableLayoutPanel { Dock = DockStyle.Top, ColumnCount = 2, AutoSize = true };
        // Cột nhãn tự rộng theo chữ dài nhất để không bị cắt khi màn hình phóng to (125%, 150%).
        grid.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        grid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        TextBox_MB name = NewTextBox(draft.Name);
        name.Dock = DockStyle.Fill;
        UIComboBox sheet = NewComboBox();
        sheet.Dock = DockStyle.Fill;
        foreach (PaWorksheet ws in book.Sheets)
        {
            sheet.Items.Add(ws.Name);
        }
        sheet.SelectedItem = book.Sheet(draft.Sheet)?.Name ?? book.Sheets.FirstOrDefault()?.Name;
        TextBox_MB range = NewTextBox(draft.Range);
        range.Dock = DockStyle.Fill;
        EnablePaste(range);
        Button_5491 pick = PaGridHelper.Button("Chọn trên sheet…", 170, ButtonType.Search);
        pick.Dock = DockStyle.Right;
        pick.Visible = canPick;
        // Ô vùng + nút chọn vùng nằm chung một hàng, cùng chiều cao (như ô chọn vùng của Excel).
        Panel rangeRow = new Panel { Dock = DockStyle.Fill, Height = DpiHelper.Scale(32), Margin = new Padding(0) };
        rangeRow.Controls.Add(range);
        rangeRow.Controls.Add(new Panel { Dock = DockStyle.Right, Width = DpiHelper.Scale(8), Visible = canPick });
        rangeRow.Controls.Add(pick);
        UIIntegerUpDown header = new UIIntegerUpDown { Width = DpiHelper.Scale(120), Height = DpiHelper.Scale(32), MinimumSize = new Size(1, 1), Font = new Font(AppTheme.FontName, 10.5f), Minimum = 0, Maximum = 10, Margin = new Padding(0) };
        header.Value = Math.Max(0, Math.Min(10, draft.HeaderRows));
        UIComboBox skip = NewComboBox();
        skip.Dock = DockStyle.Fill;
        void Row(string text, Control control)
        {
            // Mỗi hàng cao bằng ô nhập (32) + khoảng cách đều 4 trên / dưới; nhãn canh giữa theo chiều dọc.
            grid.RowStyles.Add(new RowStyle(SizeType.Absolute, DpiHelper.Scale(40)));
            grid.Controls.Add(new Label { Text = text, AutoSize = true, Anchor = AnchorStyles.Left, TextAlign = ContentAlignment.MiddleLeft, Margin = new Padding(0, 0, DpiHelper.Scale(10), 0) });
            control.Margin = new Padding(0, DpiHelper.Scale(4), 0, DpiHelper.Scale(4));
            grid.Controls.Add(control);
            if (control is TextBox_MB box && !ReferenceEquals(box, range))
            {
                EnablePaste(box);
            }
        }
        Row("Tên bảng:", name);
        Row("Sheet:", sheet);
        Row("Vùng (vd A3:F20):", rangeRow);
        Row("Số dòng tiêu đề:", header);
        Row("Bỏ dòng khi cột này trống/0:", skip);
        Label preview = new Label { Dock = DockStyle.Fill, ForeColor = Color.DimGray, Padding = new Padding(0, DpiHelper.Scale(8), 0, 0) };
        Label error = new Label { Dock = DockStyle.Bottom, ForeColor = Color.Firebrick, Height = DpiHelper.Scale(40) };
        FlowLayoutPanel buttons = Buttons(form, out Button_5491 ok);
        form.Controls.Add(preview);
        form.Controls.Add(grid);
        form.Controls.Add(error);
        form.Controls.Add(buttons);

        bool loading = true;
        int wantedSkip = draft.SkipColumn;

        PaSheetTable Current()
        {
            string text = (range.Text ?? string.Empty).Trim().Replace("$", string.Empty).ToUpperInvariant();
            return new PaSheetTable
            {
                Name = PaSheet.CleanName(name.Text),
                Sheet = sheet.SelectedItem as string ?? draft.Sheet,
                Range = text,
                HeaderRows = (int)header.Value,
                SkipColumn = skip.SelectedIndex <= 0 ? -1 : skip.SelectedIndex - 1,
                // Tên cột giữ sẵn (bảng không có dòng tiêu đề) chỉ còn đúng khi vùng vẫn đủ ngần ấy cột.
                ColumnNames = draft.ColumnNames != null && PaRange.TryParse(text, out PaRange r) && r.Cols == draft.ColumnNames.Count ? draft.ColumnNames : null
            };
        }

        void FillSkip()
        {
            int keep = loading ? wantedSkip : skip.SelectedIndex - 1;
            skip.Items.Clear();
            skip.Items.Add("(không — chỉ bỏ dòng trống hẳn)");
            PaSheetTable t = Current();
            PaWorksheet ws = book.Sheet(t.Sheet);
            if (ws != null && PaRange.TryParse(t.Range, out PaRange r))
            {
                int headerRow = r.Row1 + Math.Max(0, Math.Min(t.HeaderRows, r.Rows)) - 1;
                for (int c = r.Col1; c <= r.Col2; c++)
                {
                    string title = t.HeaderRows > 0 ? PaSheetDocx.Display(book, ws, headerRow, c).Trim() : string.Empty;
                    skip.Items.Add(PaAddress.ColumnName(c) + (title.Length > 0 ? " — " + title : string.Empty));
                }
            }
            skip.SelectedIndex = keep >= 0 && keep + 1 < skip.Items.Count ? keep + 1 : 0;
        }

        void UpdatePreview()
        {
            PaSheetTable t = Current();
            List<string> lines = new List<string> { "Khoá chèn cả bảng vào Word:   [" + PaSheet.TablePrefix + (t.Name.Length > 0 ? t.Name : "Tên") + "]" };
            if (t.Name.Length > 0)
            {
                PaSheetTableData data = PaSheetDocx.TableData(book, t);
                if (data.Error != null)
                {
                    lines.Add(data.Error);
                }
                else
                {
                    lines.Add("Hiện có " + data.HeaderRows.Count + " dòng tiêu đề, " + data.DataRows.Count + " dòng số liệu, " + data.Columns.Count + " cột.");
                    lines.Add(string.Empty);
                    lines.Add("Nếu muốn tự trình bày bảng trong Word: kẻ một dòng mẫu chứa");
                    List<string> others = data.ColumnNames.Where((n, k) => k != data.SttColumn).ToList();
                    lines.Add("[" + t.Name + ".STT]  " + string.Join("  ", others.Take(6).Select(n => "[" + t.Name + "." + n + "]").ToArray()) + (others.Count > 6 ? " …" : string.Empty));
                    lines.Add("— phần mềm nhân dòng đó theo số dòng số liệu.");
                    lines.Add(data.SttColumn >= 0 ? "[" + t.Name + ".STT] lấy đúng cột STT của bảng (I, 1, 2, II...)." : "[" + t.Name + ".STT] tự đánh số 1, 2, 3...");
                }
            }
            preview.Text = string.Join("\r\n", lines.ToArray());
        }

        name.TextChanged += delegate
        {
            error.Text = string.Empty;
            UpdatePreview();
        };
        sheet.SelectedIndexChanged += delegate
        {
            if (!loading)
            {
                FillSkip();
                UpdatePreview();
            }
        };
        range.TextChanged += delegate
        {
            if (!loading)
            {
                FillSkip();
                UpdatePreview();
            }
        };
        header.ValueChanged += (s, v) =>
        {
            if (!loading)
            {
                FillSkip();
                UpdatePreview();
            }
        };
        skip.SelectedIndexChanged += delegate
        {
            if (!loading)
            {
                UpdatePreview();
            }
        };
        FillSkip();
        loading = false;
        UpdatePreview();

        pick.Click += delegate
        {
            // Giữ những gì đang gõ để mở lại hộp sau khi chọn vùng xong.
            PaSheetTable t = Current();
            draft.Name = t.Name;
            draft.Sheet = t.Sheet;
            draft.Range = t.Range;
            draft.HeaderRows = t.HeaderRows;
            draft.SkipColumn = t.SkipColumn;
            form.DialogResult = DialogResult.Retry;
        };

        ok.Click += delegate
        {
            PaSheetTable t = Current();
            string message = validateName?.Invoke(t.Name);
            if (message == null)
            {
                if (book.Sheet(t.Sheet) == null)
                {
                    message = "Chọn sheet.";
                }
                else if (!PaRange.TryParse(t.Range, out PaRange r))
                {
                    message = "Vùng chưa đúng, viết như A3:F20.";
                }
                else if (r.Rows <= t.HeaderRows)
                {
                    message = "Vùng phải có ít nhất một dòng dưới các dòng tiêu đề.";
                }
            }
            if (message != null)
            {
                error.Text = message;
                return;
            }
            draft.Name = t.Name;
            draft.Sheet = book.Sheet(t.Sheet).Name;
            draft.Range = PaRange.TryParse(t.Range, out PaRange parsed) ? parsed.ToString() : t.Range;
            draft.HeaderRows = t.HeaderRows;
            draft.SkipColumn = t.SkipColumn;
            draft.ColumnNames = t.ColumnNames;
            form.DialogResult = DialogResult.OK;
        };
        form.Shown += delegate
        {
            name.Focus();
            name.SelectAll();
        };
        DialogResult result = form.ShowDialog(owner);
        return result == DialogResult.OK ? PaTableAnswer.Ok : result == DialogResult.Retry ? PaTableAnswer.PickRange : PaTableAnswer.Cancel;
    }
}
