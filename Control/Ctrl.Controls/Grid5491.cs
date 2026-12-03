using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using Controls.Helpers;
using Models.Enums;
using Models.Helpers;
using Models.Interfaces.Core;
using Models.Models.Core;
using Sunny.UI;

namespace Controls.Controls;

//public class Grid5491 : DataGridView
public class Grid5491 : UIDataGridView
{
    private Dictionary<string, FormulaAttributeRowEx> _formulaRows = new Dictionary<string, FormulaAttributeRowEx>();

    private int _columnNameIndex;

    private int _columnValueIndex = 1;

    private int _maxPosition;

    public Dictionary<ExtFormulaName, Func<string, DataType, string>> ExtensionFormulas;

    public Grid5491()
    {
        base.BackgroundColor = Color.White;
        base.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
        base.ColumnHeadersDefaultCellStyle = new DataGridViewCellStyle
        {
            Alignment = DataGridViewContentAlignment.MiddleLeft,
            Font = FontHelper.GetFont(FontType.GridView),
            ForeColor = Color.FromArgb(51, 65, 85),
            BackColor = Color.White,
            SelectionBackColor = Color.FromArgb(232, 244, 255),
            SelectionForeColor = Color.FromArgb(51, 65, 85),
            WrapMode = DataGridViewTriState.True
        };
        base.RowTemplate.Height = 48;
        base.RowsDefaultCellStyle = new DataGridViewCellStyle
        {
            Font = FontHelper.GetFont(FontType.GridView),
            BackColor = Color.White,
            ForeColor = Color.FromArgb(15, 23, 42),
            SelectionBackColor = Color.FromArgb(232, 244, 255),
            SelectionForeColor = Color.FromArgb(15, 23, 42),
            Padding = new Padding(12, 8, 12, 8)
        };

        // Trước ApplyModernStyle: phần tô nền dưới thanh cuộn phải vẽ TRƯỚC viền bo tròn (Grid5491_Paint)
        KeepScrollBarsInsideBorder();
        ApplyModernStyle();

        base.DataError += ApcGrid_DataError;
        base.Resize += apcGrid_Resize;
    }

    // Viền bo tròn (Grid5491_Paint) vẽ trên mặt lưới, nhưng SunnyUI đặt thanh cuộn của nó (VBar/HBar, là control con
    // của lưới) sát mép phải/dưới, đè lên viền và góc bo; bên dưới còn thanh cuộn gốc của DataGridView.
    // Lùi thanh cuộn SunnyUI vào trong viền và ẩn thanh cuộn gốc (chỉ dùng để giữ giá trị cuộn) để viền hiện đủ.
    private const int ScrollBarInset = 2;

    private Control _vBar;
    private Control _hBar;
    private bool _placingBars;

    private void KeepScrollBarsInsideBorder()
    {
        System.Reflection.BindingFlags flags = System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic;
        _vBar = typeof(UIDataGridView).GetField("VBar", flags)?.GetValue(this) as Control;
        _hBar = typeof(UIDataGridView).GetField("HBar", flags)?.GetValue(this) as Control;
        if (_vBar == null || _hBar == null)
        {
            return;
        }
        // SunnyUI đặt lại vị trí thanh cuộn ở nhiều chỗ (đổi cỡ, thêm/xoá dòng/cột): đặt lại theo sau mỗi lần
        _vBar.LocationChanged += ScrollBar_BoundsChanged;
        _vBar.SizeChanged += ScrollBar_BoundsChanged;
        _vBar.VisibleChanged += ScrollBar_BoundsChanged;
        _hBar.LocationChanged += ScrollBar_BoundsChanged;
        _hBar.SizeChanged += ScrollBar_BoundsChanged;
        _hBar.VisibleChanged += ScrollBar_BoundsChanged;
        HideNativeScrollBar(base.VerticalScrollBar);
        HideNativeScrollBar(base.HorizontalScrollBar);
        base.Paint += FillUnderNativeScrollBars;
        PlaceScrollBars();
    }

    /// <summary>
    /// Tô bằng màu nền lưới: vùng dưới thanh cuộn gốc (DataGridView không tự tô vì thanh cuộn gốc che) và khe giữa
    /// thanh cuộn SunnyUI với viền (nếu không, lộ ra một chấm/gạch của ô tiêu đề hoặc vạch kẻ cột).
    /// </summary>
    private void FillUnderNativeScrollBars(object sender, PaintEventArgs e)
    {
        using SolidBrush brush = new SolidBrush(base.BackgroundColor);
        foreach (ScrollBar bar in new ScrollBar[] { base.VerticalScrollBar, base.HorizontalScrollBar })
        {
            if (bar != null && bar.Visible)
            {
                e.Graphics.FillRectangle(brush, bar.Bounds);
            }
        }
        if (_vBar != null && _vBar.Visible)
        {
            e.Graphics.FillRectangle(brush, _vBar.Left, 0, base.Width - _vBar.Left, base.Height);
        }
        if (_hBar != null && _hBar.Visible)
        {
            e.Graphics.FillRectangle(brush, 0, _hBar.Top, base.Width, base.Height - _hBar.Top);
        }
    }

    private static void HideNativeScrollBar(ScrollBar bar)
    {
        if (bar != null)
        {
            // Region rỗng: không vẽ, không nhận chuột (giá trị cuộn vẫn dùng bình thường)
            bar.Region = new Region(Rectangle.Empty);
        }
    }

    private void ScrollBar_BoundsChanged(object sender, EventArgs e)
    {
        PlaceScrollBars();
    }

    private void PlaceScrollBars()
    {
        if (_placingBars || base.IsDisposed || base.Disposing || _vBar == null || _hBar == null)
        {
            return;
        }
        _placingBars = true;
        try
        {
            int inset = ScrollBarInset;
            if (_vBar.Visible)
            {
                _vBar.Bounds = new Rectangle(base.Width - _vBar.Width - inset, inset, _vBar.Width, Math.Max(0, base.Height - inset * 2));
            }
            if (_hBar.Visible)
            {
                int right = _vBar.Visible ? _vBar.Left : base.Width - inset;
                _hBar.Bounds = new Rectangle(inset, base.Height - _hBar.Height - inset, Math.Max(0, right - inset), _hBar.Height);
            }
        }
        finally
        {
            _placingBars = false;
        }
    }

    // DataGridView.Dispose() gán thanh cuộn = null; SunnyUI vẫn gọi SetScrollInfo() khi thêm/xoá
    // cột/dòng -> NullReferenceException (lỗi phổ biến nhất trong Log.txt) khi callback tải dữ liệu
    // chạy sau khi người dùng đã đóng form/tab. Bỏ qua các sự kiện này trên lưới đã huỷ.
    private bool IsGone => base.IsDisposed || base.Disposing;

    protected override void OnColumnAdded(DataGridViewColumnEventArgs e)
    {
        if (!IsGone) base.OnColumnAdded(e);
    }

    protected override void OnColumnRemoved(DataGridViewColumnEventArgs e)
    {
        if (!IsGone) base.OnColumnRemoved(e);
    }

    protected override void OnColumnStateChanged(DataGridViewColumnStateChangedEventArgs e)
    {
        if (!IsGone) base.OnColumnStateChanged(e);
    }

    protected override void OnRowsAdded(DataGridViewRowsAddedEventArgs e)
    {
        if (!IsGone) base.OnRowsAdded(e);
    }

    protected override void OnRowsRemoved(DataGridViewRowsRemovedEventArgs e)
    {
        if (!IsGone) base.OnRowsRemoved(e);
    }

    protected override void OnDataSourceChanged(EventArgs e)
    {
        if (!IsGone) base.OnDataSourceChanged(e);
    }

    protected override void OnSizeChanged(EventArgs e)
    {
        if (!IsGone) base.OnSizeChanged(e);
    }

    // Khi form tự scale theo DPI (125%, 150%...), WinForms trên .NET 4 chỉ scale khung lưới,
    // KHÔNG scale độ rộng cột / chiều cao tiêu đề => cột hẹp, chữ bị cắt. Bù phần đó ở đây,
    // cùng hệ số với khung lưới. Ở màn hình 100% bỏ qua để giữ nguyên giao diện cũ.
    protected override void ScaleControl(SizeF factor, BoundsSpecified specified)
    {
        base.ScaleControl(factor, specified);
        if (IsGone || Math.Abs(DpiHelper.Factor - 1f) < 0.001f)
        {
            return;
        }
        if (factor.Width != 1f)
        {
            foreach (DataGridViewColumn column in base.Columns)
            {
                if (column.InheritedAutoSizeMode == DataGridViewAutoSizeColumnMode.None)
                {
                    column.Width = (int)Math.Round(column.Width * factor.Width);
                }
            }
        }
        if (factor.Height != 1f)
        {
            if (base.ColumnHeadersHeightSizeMode != DataGridViewColumnHeadersHeightSizeMode.AutoSize)
            {
                base.ColumnHeadersHeight = (int)Math.Round(base.ColumnHeadersHeight * factor.Height);
            }
            base.RowTemplate.Height = (int)Math.Round(base.RowTemplate.Height * factor.Height);
        }
    }

    public void ApplyModernStyle()
    {
        try
        {
            EnableHeadersVisualStyles = false;
            BorderStyle = BorderStyle.None;
            GridColor = Color.FromArgb(80, 160, 255);
            ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            CellBorderStyle = DataGridViewCellBorderStyle.None; // Tắt đường viền mặc định
            RowHeadersVisible = false;
            ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            ColumnHeadersHeight = 44;
            AlternatingRowsDefaultCellStyle = new DataGridViewCellStyle
            {
                BackColor = Color.FromArgb(248, 250, 252)
            };
            SelectionMode = DataGridViewSelectionMode.CellSelect;
            AllowUserToResizeRows = false;

            // Bật double buffering để tránh flickering
            typeof(DataGridView).InvokeMember("DoubleBuffered",
                System.Reflection.BindingFlags.SetProperty | System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic,
                null, this, new object[] { true });

            // Thêm event để vẽ đường viền bo tròn và đường kẻ tùy chỉnh
            this.Paint += Grid5491_Paint;
            this.CellPainting += Grid5491_CellPainting;
            this.Scroll += Grid5491_Scroll;
        }
        catch
        {
            // Keep style application best-effort; avoid throwing from constructor
        }
    }

    private int _lastValueColumnWidth = -1;

    private void apcGrid_Resize(object sender, EventArgs e)
    {
        if (IsGone)
        {
            return;
        }
        // Resize bắn liên tục khi kéo cửa sổ. Chiều cao dòng chỉ phụ thuộc độ rộng cột giá trị,
        // nên chỉ đo lại khi độ rộng đó đổi, và dùng chung một Graphics cho cả lượt
        // (trước đây mỗi dòng tạo Graphics riêng, rồi Update() vẽ lại đồng bộ mỗi sự kiện).
        int width = (_columnValueIndex >= 0 && _columnValueIndex < base.ColumnCount) ? base.Columns[_columnValueIndex].Width : -1;
        if (width != _lastValueColumnWidth)
        {
            _lastValueColumnWidth = width;
            if (width >= 0 && base.RowCount > 0)
            {
                using Graphics graphics = CreateGraphics();
                for (int i = 0; i < base.RowCount; i++)
                {
                    reloadRowHeight(i, graphics);
                }
            }
        }
        this.Invalidate();
    }

    public void Init(int colNameIndex, int colValueIndex)
    {
        _columnNameIndex = colNameIndex;
        _columnValueIndex = colValueIndex;
    }

    public DataGridViewRow AddRow()
    {
        return base.Rows[base.Rows.Add()];
    }

    public DataGridViewRow AddRow(object tag)
    {
        DataGridViewRow dataGridViewRow = AddRow();
        dataGridViewRow.Tag = tag;
        if (tag is IListItem)
        {
            IListItem listItem = (IListItem)tag;
            if (listItem.Position > _maxPosition)
            {
                _maxPosition = listItem.Position;
            }
        }
        return dataGridViewRow;
    }

    public DataGridViewRow AddFormulaRow(string rowName, FormulaAttributeRow attrObj)
    {
        DataGridViewRow dataGridViewRow = AddRow();
        dataGridViewRow.Cells[_columnNameIndex].Value = rowName;
        _maxPosition = dataGridViewRow.Index + 1;
        if (attrObj.DataType != DataType.Note)
        {
            FormulaAttributeRowEx formulaAttributeRowEx = new FormulaAttributeRowEx(attrObj);
            formulaAttributeRowEx.RowIndex = dataGridViewRow.Index;
            formulaAttributeRowEx.Key = "[" + rowName + "]";
            formulaAttributeRowEx.IsFormula = FormulaHelper.IsContainNormalFormula(formulaAttributeRowEx.Formula);
            formulaAttributeRowEx.IsExtFormula = FormulaHelper.IsContainExtFormula(formulaAttributeRowEx.Formula);
            if (formulaAttributeRowEx.IsFormula)
            {
                string item = FormulaHelper.UpdateOldFormula(formulaAttributeRowEx.Formula).Item1;
                item = FormulaHelper.MaskExtFormula(item);
                formulaAttributeRowEx.RefAttributes = FormulaHelper.GetProperties(item).ToArray();
            }
            _formulaRows["[" + rowName + "]"] = formulaAttributeRowEx;
        }
        else
        {
            dataGridViewRow.Cells[_columnValueIndex].Value = attrObj.Formula;
            dataGridViewRow.ReadOnly = true;
        }
        if (attrObj.DataType == DataType.Date)
        {
            dataGridViewRow.Cells[_columnValueIndex].Value = "__/ __/ ____";
        }
        return dataGridViewRow;
    }

    public DataGridViewRow InsertFormulaRow(string rowName, int rowIndex, FormulaAttributeRow attrObj)
    {
        _formulaRows.ContainsKey("[" + rowName + "]");
        base.Rows.Insert(rowIndex);
        DataGridViewRow dataGridViewRow = base.Rows[rowIndex];
        FormulaAttributeRowEx formulaAttributeRowEx = new FormulaAttributeRowEx(attrObj);
        formulaAttributeRowEx.RowIndex = dataGridViewRow.Index;
        formulaAttributeRowEx.Key = "[" + rowName + "]";
        formulaAttributeRowEx.IsFormula = FormulaHelper.IsContainNormalFormula(formulaAttributeRowEx.Formula);
        formulaAttributeRowEx.IsExtFormula = FormulaHelper.IsContainExtFormula(formulaAttributeRowEx.Formula);
        if (formulaAttributeRowEx.IsFormula)
        {
            string item = FormulaHelper.UpdateOldFormula(formulaAttributeRowEx.Formula).Item1;
            item = FormulaHelper.MaskExtFormula(item);
            formulaAttributeRowEx.RefAttributes = FormulaHelper.GetProperties(item).ToArray();
        }
        _formulaRows["[" + rowName + "]"] = formulaAttributeRowEx;
        _maxPosition = dataGridViewRow.Index + 1;
        return dataGridViewRow;
    }

    public int GetRowIndex(string rowName)
    {
        rowName = "[" + rowName + "]";
        string text = _formulaRows.Keys.Where((string q) => q.ToLower() == rowName.ToLower()).FirstOrDefault();
        if (text != null)
        {
            return _formulaRows[text].RowIndex;
        }
        return -1;
    }

    public override void ClearRows()
    {
        base.Rows.Clear();
        _formulaRows.Clear();
        _maxPosition = 0;
    }

    public void ClearRows(GridRowType rowType)
    {
        foreach (KeyValuePair<string, FormulaAttributeRowEx> item in (from q in _formulaRows
                                                                      where q.Value.RowType == rowType
                                                                      orderby q.Value.RowIndex descending
                                                                      select q).ToList())
        {
            base.Rows.RemoveAt(item.Value.RowIndex);
            _formulaRows.Remove(item.Key);
        }
        _maxPosition = 0;
    }

    public List<T> GetSelectedRows<T>()
    {
        List<T> list = new List<T>();
        if (base.SelectedCells.Count != 0)
        {
            foreach (DataGridViewCell item in (from DataGridViewCell q in base.SelectedCells
                                               orderby q.RowIndex
                                               select q).ToList())
            {
                T val = (T)base.Rows[item.RowIndex].Tag;
                if (val != null && !list.Contains(val))
                {
                    list.Add(val);
                }
            }
        }
        return list;
    }

    public T GetSelectedRow<T>()
    {
        T result = default(T);
        if (base.SelectedCells.Count != 0)
        {
            List<int> list = new List<int>();
            foreach (DataGridViewCell selectedCell in base.SelectedCells)
            {
                list.Add(selectedCell.RowIndex);
            }
            object tag = base.Rows[list.Min()].Tag;
            if (tag != null)
            {
                return (T)tag;
            }
        }
        return result;
    }

    public int GetNextPosition()
    {
        return _maxPosition + 1;
    }

    public List<string> ExcuteMethods(int? rowIndex = null)
    {
        if (!base.AllowUserToAddRows)
        {
            if (base.Rows.Count <= 0)
            {
                return null;
            }
        }
        else if (base.Rows.Count <= 1)
        {
            return null;
        }
        EndEdit();
        List<FormulaOutputModel> source = FormulaHelper.Execute((from q in _formulaRows
                                                                 where q.Value.RowType != GridRowType.General
                                                                 select new FormulaInputModel
                                                                 {
                                                                     AutoFormula = q.Value.AutoFormula,
                                                                     DataType = q.Value.DataType,
                                                                     Formula = q.Value.Formula,
                                                                     Name = q.Key,
                                                                     IsFormula = q.Value.IsFormula,
                                                                     IsExtFormula = q.Value.IsExtFormula,
                                                                     RefAttributes = q.Value.RefAttributes,
                                                                     SelectedValue = getGridCellValue(q.Value.RowIndex),
                                                                     SelectedIndex = getGridCellSelectedIndex(q.Value.RowIndex)
                                                                 }).ToList(), editedAttr: _formulaRows.Values.Where((FormulaAttributeRowEx q) => q.RowIndex == rowIndex).FirstOrDefault()?.Key, extensionFormulas: ExtensionFormulas);
        foreach (KeyValuePair<string, FormulaAttributeRowEx> row in _formulaRows)
        {
            FormulaOutputModel formulaOutputModel = source.FirstOrDefault((FormulaOutputModel q) => q.Name == row.Key);
            if (formulaOutputModel != null)
            {
                updateComboboxSource(row.Value.RowIndex, formulaOutputModel.Values);
                updateGridCellValue(row.Value.RowIndex, formulaOutputModel.Value);
            }
            if (row.Value.IsAllowEditSpecialInfo)
            {
                row.Value.Formula = string.Empty;
                row.Value.AutoFormula = string.Empty;
                row.Value.IsAllowEditSpecialInfo = false;
                row.Value.IsExtFormula = false;
                row.Value.IsFormula = false;
                row.Value.RefAttributes = new string[0];
            }
        }
        return source.Select((FormulaOutputModel q) => q.Name).ToList();
    }

    public void ExcuteExtMethods(List<string> executedNames)
    {
        if (!base.AllowUserToAddRows)
        {
            if (base.Rows.Count <= 0)
            {
                return;
            }
        }
        else if (base.Rows.Count <= 1)
        {
            return;
        }
        EndEdit();
        List<string> list = (from q in _formulaRows
                             where q.Value.IsExtFormula
                             select q.Key).Distinct().ToList();
        if (list.Count <= 0)
        {
            return;
        }
        List<string> list2 = executedNames;
        if (list2 != null && list2.Count > 0)
        {
            list = list.Where((string q) => !executedNames.Contains(q)).ToList();
        }
        else
        {
            executedNames = new List<string>();
        }
        while (list.Count > 0)
        {
            string editedAttr = list.First();
            List<FormulaOutputModel> list3 = FormulaHelper.Execute((from q in _formulaRows
                                                                    where q.Value.RowType != GridRowType.General
                                                                    select new FormulaInputModel
                                                                    {
                                                                        AutoFormula = q.Value.AutoFormula,
                                                                        DataType = q.Value.DataType,
                                                                        Formula = q.Value.Formula,
                                                                        Name = q.Key,
                                                                        IsFormula = q.Value.IsFormula,
                                                                        IsExtFormula = q.Value.IsExtFormula,
                                                                        RefAttributes = q.Value.RefAttributes,
                                                                        SelectedValue = getGridCellValue(q.Value.RowIndex),
                                                                        SelectedIndex = getGridCellSelectedIndex(q.Value.RowIndex)
                                                                    }).ToList(), ExtensionFormulas, editedAttr);
            foreach (FormulaOutputModel item in list3)
            {
                FormulaAttributeRowEx formulaAttributeRowEx = _formulaRows.Values.FirstOrDefault((FormulaAttributeRowEx q) => q.Key == item.Name);
                if (formulaAttributeRowEx != null)
                {
                    updateComboboxSource(formulaAttributeRowEx.RowIndex, item.Values);
                    updateGridCellValue(formulaAttributeRowEx.RowIndex, item.Value);
                }
            }
            executedNames.AddRange(list3.Select((FormulaOutputModel q) => q.Name).ToList());
            executedNames = executedNames.Distinct().ToList();
            list = list.Where((string q) => !executedNames.Contains(q)).ToList();
        }
    }

    public void CreateComboboxCell(int rowIndex, string[] items)
    {
        if (items == null || items.Length <= 1)
        {
            return;
        }
        DataGridViewComboBoxCell dataGridViewComboBoxCell = new DataGridViewComboBoxCell
        {
            FlatStyle = FlatStyle.Flat
        };
        for (int i = 0; i < items.Length; i++)
        {
            if (FormulaHelper.IsContainAllFormula(items[i]))
            {
                items[i] = string.Empty;
            }
            for (int j = 0; j < i; j++)
            {
                if (items[i] == items[j])
                {
                    items[i] += " ";
                }
            }
        }
        dataGridViewComboBoxCell.Items.AddRange(items);
        base.Rows[rowIndex].Cells[_columnValueIndex] = dataGridViewComboBoxCell;
    }

    private string getGridCellValue(int rowIndex)
    {
        string result = string.Empty;
        if (rowIndex < 0 || rowIndex >= base.RowCount)
        {
            return result;
        }
        if (base.Rows[rowIndex].Cells[_columnValueIndex].Value != null)
        {
            result = base.Rows[rowIndex].Cells[_columnValueIndex].Value.ToString();
        }
        return result;
    }

    private int getGridCellSelectedIndex(int rowIndex)
    {
        if (base.Rows[rowIndex].Cells[_columnValueIndex] is DataGridViewComboBoxCell)
        {
            List<string> list = ((DataGridViewComboBoxCell)base.Rows[rowIndex].Cells[_columnValueIndex]).Items.Cast<string>().ToList();
            if (list.Count > 1)
            {
                string gridCellValue = getGridCellValue(rowIndex);
                int result = list.IndexOf(gridCellValue);
                _ = 0;
                return result;
            }
            return 0;
        }
        return 0;
    }

    private void reloadRowHeight(int rowIndex)
    {
        try
        {
            if (!(base.Rows[rowIndex].Cells[_columnValueIndex] is DataGridViewComboBoxCell))
            {
                return;
            }
            using Graphics graphics = CreateGraphics();
            reloadRowHeight(rowIndex, graphics);
        }
        catch
        {
        }
    }

    private void reloadRowHeight(int rowIndex, Graphics graphics)
    {
        try
        {
            if (!(base.Rows[rowIndex].Cells[_columnValueIndex] is DataGridViewComboBoxCell))
            {
                return;
            }
            string gridCellValue = getGridCellValue(rowIndex);
            int charactersFitted;
            int linesFilled;
            SizeF sizeF = graphics.MeasureString(gridCellValue, base.DefaultCellStyle.Font, new SizeF(base.Columns[_columnValueIndex].Width - 50, 550f), StringFormat.GenericDefault, out charactersFitted, out linesFilled);
            if (linesFilled < 2)
            {
                base.Rows[rowIndex].MinimumHeight = 3;
            }
            else
            {
                base.Rows[rowIndex].MinimumHeight = (int)sizeF.Height + (int)base.DefaultCellStyle.Font.Size + 4;
            }
        }
        catch
        {
        }
    }

    private void updateComboboxSource(int rowIndex, string[] newItems)
    {
        if (base.Rows[rowIndex].Cells[_columnValueIndex] is DataGridViewComboBoxCell && newItems != null && newItems.Length > 1)
        {
            DataGridViewComboBoxCell obj = (DataGridViewComboBoxCell)base.Rows[rowIndex].Cells[_columnValueIndex];
            obj.Items.Clear();
            obj.Items.AddRange(newItems);
            string toolTipText = base.Rows[rowIndex].Cells[_columnValueIndex].ToolTipText;
            obj.ToolTipText = toolTipText;
        }
    }

    private void updateGridCellValue(int rowIndex, string value)
    {
        base.Rows[rowIndex].Cells[_columnValueIndex].Value = value;
        if (base.Rows[rowIndex].Cells[_columnValueIndex] is DataGridViewComboBoxCell)
        {
            reloadRowHeight(rowIndex);
        }
    }

    public void ShowEditorCellNew(int rowIndex, string selectedValue, string formula, string autoFormular, DataType dataType, GridRowType rowType)
    {
        if (dataType == DataType.Note)
        {
            return;
        }
        selectedValue = selectedValue ?? "";
        if (!string.IsNullOrWhiteSpace(formula))
        {
            bool flag = FormulaHelper.IsContainAllFormula(formula);
            if (formula.Contains('|'))
            {
                string[] array = formula.Split('|');
                DataGridViewComboBoxCell dataGridViewComboBoxCell = new DataGridViewComboBoxCell
                {
                    FlatStyle = FlatStyle.Flat
                };
                for (int i = 0; i < array.Length; i++)
                {
                    if (FormulaHelper.IsContainAllFormula(array[i]))
                    {
                        array[i] = string.Empty;
                    }
                    for (int j = 0; j < i; j++)
                    {
                        if (array[i] == array[j])
                        {
                            array[i] += " ";
                        }
                    }
                }
                if (flag)
                {
                    dataGridViewComboBoxCell.ToolTipText = formula;
                }
                DataGridViewComboBoxCell.ObjectCollection items = dataGridViewComboBoxCell.Items;
                object[] items2 = array;
                items.AddRange(items2);
                base.Rows[rowIndex].Cells[_columnValueIndex] = dataGridViewComboBoxCell;
                if (string.IsNullOrEmpty(selectedValue))
                {
                    selectedValue = array[0];
                }
                else if (selectedValue.Contains('|'))
                {
                    selectedValue = array[0];
                }
            }
            else if (!flag && string.IsNullOrEmpty(selectedValue))
            {
                selectedValue = formula;
            }
            if (flag && rowType != GridRowType.General)
            {
                base.Rows[rowIndex].Cells[_columnValueIndex].ToolTipText = formula;
            }
        }
        if (!string.IsNullOrWhiteSpace(autoFormular))
        {
            selectedValue = FormulaHelper.AutoFormulaExecute(autoFormular, selectedValue);
        }
        string toolTipText = "Mặc định";
        switch (dataType)
        {
            case DataType.Default:
                toolTipText = "Mặc định";
                break;
            case DataType.Number:
                toolTipText = "Kiểu số";
                break;
            case DataType.Note:
                toolTipText = "Kiểu ghi chú";
                break;
            case DataType.Date:
                toolTipText = "Kiểu ngày tháng";
                break;
        }
        base.Rows[rowIndex].Cells[_columnNameIndex].ToolTipText = toolTipText;
        updateGridCellValue(rowIndex, selectedValue);
        reloadRowHeight(rowIndex);
    }

    private void ApcGrid_DataError(object sender, DataGridViewDataErrorEventArgs e)
    {
        e.Cancel = true;
    }

    private void Grid5491_Paint(object sender, PaintEventArgs e)
    {
        // Thiết lập chất lượng vẽ cao
        e.Graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
        e.Graphics.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;

        // Vẽ đường viền bo tròn cho toàn bộ grid
        using (var path = new System.Drawing.Drawing2D.GraphicsPath())
        {
            int radius = 8; // Độ bo tròn góc
            Rectangle rect = new Rectangle(0, 0, this.Width - 1, this.Height - 1);

            // Tạo đường viền bo tròn
            path.AddArc(rect.X, rect.Y, radius, radius, 180, 90);
            path.AddArc(rect.Width - radius, rect.Y, radius, radius, 270, 90);
            path.AddArc(rect.Width - radius, rect.Height - radius, radius, radius, 0, 90);
            path.AddArc(rect.X, rect.Height - radius, radius, radius, 90, 90);
            path.CloseFigure();

            // Vẽ đường viền với chất lượng cao
            using (var pen = new Pen(Color.FromArgb(80, 160, 255), 1.5f))
            {
                pen.LineJoin = System.Drawing.Drawing2D.LineJoin.Round;
                e.Graphics.DrawPath(pen, path);
            }
        }
    }

    private void Grid5491_CellPainting(object sender, DataGridViewCellPaintingEventArgs e)
    {
        if (e.ColumnIndex >= 0)
        {
            // Vẽ nội dung cell trước
            e.Paint(e.CellBounds, DataGridViewPaintParts.All & ~DataGridViewPaintParts.Border);

            // Xử lý header cells (RowIndex = -1) - vẽ vạch kẻ dưới và dọc tiêu đề
            if (e.RowIndex == -1)
            {
                // Vẽ vạch kẻ ngang dưới tiêu đề
                using (var pen = new Pen(Color.FromArgb(80, 160, 255), 1.5f))
                {
                    int y = e.CellBounds.Bottom - 1;
                    e.Graphics.DrawLine(pen, e.CellBounds.Left, y, e.CellBounds.Right, y);
                }

                // Vẽ vạch kẻ dọc giữa các cột tiêu đề (trừ cột cuối)
                if (e.ColumnIndex < this.Columns.Count - 1)
                {
                    using (var pen = new Pen(Color.FromArgb(80, 160, 255), 1f))
                    {
                        int x = e.CellBounds.Right - 1;
                        e.Graphics.DrawLine(pen, x, e.CellBounds.Top, x, e.CellBounds.Bottom);
                    }
                }
            }
            // Xử lý data cells (RowIndex >= 0)
            else if (e.RowIndex >= 0)
            {
                // Vẽ đường kẻ ngang cho TẤT CẢ các hàng (bao gồm hàng cuối cùng)
                using (var pen = new Pen(Color.FromArgb(80, 160, 255), 1f))
                {
                    int y = e.CellBounds.Bottom - 1;
                    e.Graphics.DrawLine(pen, e.CellBounds.Left, y, e.CellBounds.Right, y);
                }

                // Vẽ đường kẻ dọc giữa các cột (chỉ vẽ cho cột cuối cùng của mỗi cell)
                if (e.ColumnIndex < this.Columns.Count - 1)
                {
                    using (var pen = new Pen(Color.FromArgb(80, 160, 255), 1f))
                    {
                        int x = e.CellBounds.Right - 1;
                        e.Graphics.DrawLine(pen, x, e.CellBounds.Top, x, e.CellBounds.Bottom);
                    }
                }
            }

            // Đánh dấu đã xử lý để tránh vẽ lại
            e.Handled = true;
        }
    }

    private void Grid5491_Scroll(object sender, ScrollEventArgs e)
    {
        // Đảm bảo vẽ lại toàn bộ grid khi scroll
        this.Invalidate();
    }
}