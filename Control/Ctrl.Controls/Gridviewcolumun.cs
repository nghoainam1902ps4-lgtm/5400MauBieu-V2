using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using Sunny.UI;

namespace Controls.Controls
{
    /// <summary>
    /// Custom DataGridView cell that displays a switch using Sunny.UI UISwitch (owner draw, no editing control)
    /// </summary>
    public class DataGridViewSwitchCell : DataGridViewCheckBoxCell
    {
        // private static readonly UISwitch PaintSwitch = new UISwitch();
        private static readonly UISwitch PaintSwitch = new UISwitch
        {
            ActiveText = "",
            InActiveText = "",
            BackColor = System.Drawing.Color.Transparent

        };

        public override Type EditType => null; // prevent editing control creation

        protected override void Paint(Graphics graphics, Rectangle clipBounds, Rectangle cellBounds, int rowIndex, DataGridViewElementStates elementState, object value, object formattedValue, string errorText, DataGridViewCellStyle cellStyle, DataGridViewAdvancedBorderStyle advancedBorderStyle, DataGridViewPaintParts paintParts)
        {
            try
            {
                // Paint background (normal or selected) and borders to keep grid look
                base.Paint(
                    graphics,
                    clipBounds,
                    cellBounds,
                    rowIndex,
                    elementState,
                    value,
                    formattedValue,
                    errorText,
                    cellStyle,
                    advancedBorderStyle,
                    DataGridViewPaintParts.Background | DataGridViewPaintParts.SelectionBackground | DataGridViewPaintParts.Border);

                // Parse the boolean value
                bool isChecked;
                if (!bool.TryParse(value?.ToString(), out isChecked))
                {
                    isChecked = false;
                }

                // Calculate switch dimensions
                int switchWidth = Math.Min(cellBounds.Width - 10, 44);
                int switchHeight = Math.Min(cellBounds.Height - 8, 24);
                if (switchWidth <= 6 || switchHeight <= 6) return;
                int switchX = cellBounds.X + (cellBounds.Width - switchWidth) / 2;
                int switchY = cellBounds.Y + (cellBounds.Height - switchHeight) / 2;

                bool drawn = false;
                try
                {
                    // Configure UISwitch and render to bitmap
                    PaintSwitch.Size = new Size(switchWidth, switchHeight);

                    var prop = PaintSwitch.GetType().GetProperty("Active")
                               ?? PaintSwitch.GetType().GetProperty("Checked")
                               ?? PaintSwitch.GetType().GetProperty("IsChecked")
                               ?? PaintSwitch.GetType().GetProperty("Value");
                    if (prop != null && prop.CanWrite && prop.PropertyType == typeof(bool))
                    {
                        prop.SetValue(PaintSwitch, isChecked, null);
                    }

                    using (var bmp = new Bitmap(switchWidth, switchHeight))
                    {
                        PaintSwitch.DrawToBitmap(bmp, new Rectangle(0, 0, switchWidth, switchHeight));
                        graphics.InterpolationMode = InterpolationMode.HighQualityBicubic;
                        graphics.DrawImage(bmp, switchX, switchY, switchWidth, switchHeight);
                        drawn = true;
                    }
                }
                catch
                {
                    drawn = false;
                }

                if (!drawn)
                {
                    // Fallback simple drawing (rounded track + knob)
                    using (var trackBrush = new SolidBrush(isChecked ? Color.FromArgb(80, 160, 255) : Color.LightGray))
                    {
                        graphics.FillRoundedRectangle(trackBrush, switchX, switchY, switchWidth, switchHeight, switchHeight / 2);
                    }

                    int knobSize = switchHeight - 4;
                    int knobX = isChecked ? switchX + switchWidth - knobSize - 2 : switchX + 2;
                    int knobY = switchY + 2;

                    using (var knobBrush = new SolidBrush(Color.White))
                    using (var borderPen = new Pen(Color.LightGray, 1))
                    {
                        graphics.FillEllipse(knobBrush, knobX, knobY, knobSize, knobSize);
                        graphics.DrawEllipse(borderPen, knobX, knobY, knobSize, knobSize);
                    }
                }
            }
            catch
            {
                // Fallback to default painting if custom drawing fails
                base.Paint(graphics, clipBounds, cellBounds, rowIndex, elementState, value, formattedValue, errorText, cellStyle, advancedBorderStyle, paintParts);
            }
        }

        // Rê chuột vào nút gạt: con trỏ bàn tay như mọi nút bấm được của app (Btn_Switch, Button_5491...).
        protected override void OnMouseEnter(int rowIndex)
        {
            base.OnMouseEnter(rowIndex);
            if (rowIndex >= 0 && DataGridView != null)
            {
                DataGridView.Cursor = Cursors.Hand;
            }
        }

        protected override void OnMouseLeave(int rowIndex)
        {
            base.OnMouseLeave(rowIndex);
            if (DataGridView != null && DataGridView.Cursor == Cursors.Hand)
            {
                DataGridView.Cursor = Cursors.Default;
            }
        }

        protected override void OnMouseUp(DataGridViewCellMouseEventArgs e)
        {
            base.OnMouseUp(e);

            if (e.Button == MouseButtons.Left)
            {
                ToggleValue();
            }
        }

        private void ToggleValue()
        {
            try
            {
                bool currentValue = false;
                if (Value != null)
                {
                    bool.TryParse(Value.ToString(), out currentValue);
                }

                Value = !currentValue;

                // Commit the change to trigger CellValueChanged event
                if (DataGridView != null)
                {
                    DataGridView.CommitEdit(DataGridViewDataErrorContexts.Commit);
                    DataGridView.InvalidateCell(this);
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("ToggleValue error: " + ex.Message);
            }
        }
    }

    /// <summary>
    /// Custom DataGridView column that uses DataGridViewSwitchCell
    /// </summary>
    public class DataGridViewSwitchColumn : DataGridViewColumn
    {
        public DataGridViewSwitchColumn()
        {
            CellTemplate = new DataGridViewSwitchCell();
            ValueType = typeof(bool);
            ReadOnly = false;
            Width = 60;
            HeaderText = "Hiển thị";
            SortMode = DataGridViewColumnSortMode.Automatic;
            Resizable = DataGridViewTriState.True;
        }
    }

    /// <summary>
    /// Extension methods for Graphics to support rounded rectangles
    /// </summary>
    public static class GraphicsExtensions
    {
        public static void FillRoundedRectangle(this Graphics graphics, Brush brush, int x, int y, int width, int height, int radius)
        {
            using (var path = new GraphicsPath())
            {
                path.AddArc(x, y, radius * 2, radius * 2, 180, 90);
                path.AddArc(x + width - radius * 2, y, radius * 2, radius * 2, 270, 90);
                path.AddArc(x + width - radius * 2, y + height - radius * 2, radius * 2, radius * 2, 0, 90);
                path.AddArc(x, y + height - radius * 2, radius * 2, radius * 2, 90, 90);
                path.CloseFigure();

                graphics.FillPath(brush, path);
            }
        }
    }

    /// <summary>
    /// Helper class to manage DataGridView switch columns with automatic data saving
    /// </summary>
    public static class DataGridViewSwitchHelper
    {
        public static DataGridViewSwitchColumn AddSwitchColumn<T>(
            DataGridView grid,
            int columnIndex,
            string headerText = "Hiển thị",
            int width = 60,
            Func<T, bool, bool> saveAction = null,
            Action reloadAction = null,
            Action refreshMenuAction = null) where T : class
        {
            var switchColumn = new DataGridViewSwitchColumn
            {
                HeaderText = headerText,
                Width = width
            };

            grid.Columns.Insert(columnIndex, switchColumn);

            if (saveAction != null)
            {
                grid.CellValueChanged += (sender, e) =>
                {
                    if (e.RowIndex >= 0 && e.ColumnIndex == switchColumn.Index)
                    {
                        try
                        {
                            var row = grid.Rows[e.RowIndex];
                            var model = row?.Tag as T;
                            if (model != null)
                            {
                                bool newValue = Convert.ToBoolean(row.Cells[e.ColumnIndex].Value);

                                if (saveAction(model, newValue))
                                {
                                    if (reloadAction != null) reloadAction();
                                    if (refreshMenuAction != null) refreshMenuAction();
                                }
                            }
                        }
                        catch (Exception ex)
                        {
                            System.Diagnostics.Debug.WriteLine("Switch save error: " + ex.Message);
                        }
                    }
                };
            }

            return switchColumn;
        }

        public static DataGridViewSwitchColumn AddSwitchColumnWithService<T>(
            DataGridView grid,
            int columnIndex,
            string headerText = "Hiển thị",
            int width = 60,
            Func<object> getUserFunc = null,
            Func<object> getMainFormFunc = null,
            object updateService = null,
            Action reloadAction = null) where T : class
        {
            return AddSwitchColumn<T>(grid, columnIndex, headerText, width,
                (model, newValue) =>
                {
                    try
                    {
                        if (updateService != null && getUserFunc != null)
                        {
                            var updateMethod = updateService.GetType().GetMethod("UpdateModule");
                            if (updateMethod != null)
                            {
                                var user = getUserFunc();
                                var editModel = CreateEditModel(model, newValue);

                                var response = updateMethod.Invoke(updateService, new object[] { user, editModel });

                                var statusProperty = response != null ? response.GetType().GetProperty("Status") : null;
                                if (statusProperty != null)
                                {
                                    var status = statusProperty.GetValue(response, null);
                                    if (status != null && status.ToString() == "Success")
                                    {
                                        if (reloadAction != null) reloadAction();

                                        if (getMainFormFunc != null)
                                        {
                                            var mainForm = getMainFormFunc();
                                            var reloadMenuMethod = mainForm != null ? mainForm.GetType().GetMethod("ReloadMenu") : null;
                                            if (reloadMenuMethod != null)
                                            {
                                                reloadMenuMethod.Invoke(mainForm, null);
                                            }
                                        }

                                        return true;
                                    }
                                }
                            }
                        }
                        return false;
                    }
                    catch
                    {
                        return false;
                    }
                });
        }

        private static object CreateEditModel(object model, bool newValue)
        {
            try
            {
                var editModelType = model.GetType();
                var editModel = Activator.CreateInstance(editModelType);

                foreach (var prop in model.GetType().GetProperties())
                {
                    var editProp = editModelType.GetProperty(prop.Name);
                    if (editProp != null && editProp.CanWrite)
                    {
                        editProp.SetValue(editModel, prop.GetValue(model, null), null);
                    }
                }

                var boolProps = new[] { "IsShow", "Show", "Visible", "Active" };
                foreach (var propName in boolProps)
                {
                    var boolProp = editModelType.GetProperty(propName);
                    if (boolProp != null && boolProp.CanWrite && boolProp.PropertyType == typeof(bool))
                    {
                        boolProp.SetValue(editModel, newValue, null);
                        break;
                    }
                }

                return editModel;
            }
            catch
            {
                return null;
            }
        }
    }
} 