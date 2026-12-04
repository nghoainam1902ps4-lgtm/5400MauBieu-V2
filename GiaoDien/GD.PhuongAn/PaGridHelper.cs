using System;
using System.Drawing;
using System.Windows.Forms;
using Controls.Controls;
using Controls.Helpers;
using Sunny.UI;

namespace GD.PhuongAn;

// Kiểu dáng chung cho các lưới của tính năng Phương án.
internal static class PaGridHelper
{
	public static readonly Color ComputedBack = Color.FromArgb(242, 242, 242);

	public static readonly Color OwnFormulaBack = Color.FromArgb(255, 248, 225);

	public static readonly Color TotalBack = Color.FromArgb(221, 235, 247);

	public static readonly Color HiddenFore = Color.FromArgb(160, 160, 160);

	public static readonly Color ErrorFore = Color.FromArgb(192, 0, 0);

	public static DataGridView Create()
	{
		DataGridView grid = new DataGridView
		{
			Dock = DockStyle.Fill,
			AllowUserToAddRows = false,
			AllowUserToDeleteRows = false,
			AllowUserToResizeRows = false,
			AllowUserToOrderColumns = false,
			RowHeadersVisible = false,
			SelectionMode = DataGridViewSelectionMode.CellSelect,
			MultiSelect = false,
			BackgroundColor = Color.White,
			BorderStyle = BorderStyle.FixedSingle,
			EditMode = DataGridViewEditMode.EditOnKeystrokeOrF2,
			Font = new Font("Microsoft Sans Serif", 10f),
			ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize,
			EnableHeadersVisualStyles = false
		};
		grid.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(80, 160, 255);
		grid.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
		grid.ColumnHeadersDefaultCellStyle.Font = new Font("Microsoft Sans Serif", 10f, FontStyle.Bold);
		grid.ColumnHeadersDefaultCellStyle.WrapMode = DataGridViewTriState.True;
		grid.DefaultCellStyle.SelectionBackColor = Color.FromArgb(204, 228, 247);
		grid.DefaultCellStyle.SelectionForeColor = Color.Black;
		grid.RowTemplate.Height = DpiHelper.Scale(26);
		return grid;
	}

	public static DataGridViewTextBoxColumn Column(string name, string header, int width, bool readOnly = false, bool right = false)
	{
		DataGridViewTextBoxColumn column = new DataGridViewTextBoxColumn
		{
			Name = name,
			HeaderText = header,
			Width = DpiHelper.Scale(width),
			ReadOnly = readOnly,
			SortMode = DataGridViewColumnSortMode.NotSortable
		};
		if (right)
		{
			column.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
		}
		return column;
	}

	// Nút theo kiểu chung của app (Button_5491: nền xanh, icon; Đóng/Huỷ đỏ, Xoá xanh ngọc).
	// Không chỉ định kiểu thì đoán theo chữ trên nút.
	public static Button_5491 Button(string text, int width = 120, ButtonType? type = null)
	{
		Button_5491 button = new Button_5491
		{
			Text = text,
			Width = DpiHelper.Scale(width),
			Height = DpiHelper.Scale(32),
			Margin = new Padding(2, 2, 6, 2),
			Cursor = Cursors.Hand,
			TipsFont = AppTheme.Fonts.Regular9
		};
		ButtonType kind = type ?? Guess(text);
		button.ButtonType = kind;
		if (kind == ButtonType.None)
		{
			// Như nút «Chọn» của các hộp tìm kiếm: nền xanh, dấu ✓.
			button.Padding = new Padding(0, 0, 5, 0);
		}
		button.Font = AppTheme.Fonts.Regular11;
		return button;
	}

	// Nút Lưu (biểu tượng đĩa) như «Lưu dữ liệu» của hồ sơ.
	public static Button_5491 SaveButton(string text, int width = 100)
	{
		Button_5491 button = Button(text, width, ButtonType.None);
		button.Symbol = 61639;
		return button;
	}

	private static ButtonType Guess(string text)
	{
		string t = (text ?? string.Empty).Trim();
		if (Starts(t, "Đóng") || Starts(t, "Huỷ") || Starts(t, "Hủy"))
		{
			return ButtonType.Close;
		}
		if (Starts(t, "Xoá") || Starts(t, "Xóa"))
		{
			return ButtonType.Delete;
		}
		if (t.IndexOf("Excel", StringComparison.OrdinalIgnoreCase) >= 0)
		{
			return ButtonType.Excel;
		}
		if (Starts(t, "Chép") || Starts(t, "Sao chép"))
		{
			return ButtonType.Copy;
		}
		if (Starts(t, "Lập") || Starts(t, "Thêm"))
		{
			return ButtonType.Add;
		}
		if (Starts(t, "Sửa"))
		{
			return ButtonType.Edit;
		}
		if (Starts(t, "Kiểm tra"))
		{
			return ButtonType.Check;
		}
		if (Starts(t, "Loại hồ sơ"))
		{
			return ButtonType.List;
		}
		return ButtonType.None;
	}

	private static bool Starts(string text, string prefix)
	{
		return text.StartsWith(prefix, StringComparison.OrdinalIgnoreCase);
	}

	// Lưới danh sách chỉ xem (chọn một dòng) theo kiểu lưới tìm kiếm của app.
	public static Grid5491 ListGrid()
	{
		Grid5491 grid = new Grid5491
		{
			Dock = DockStyle.Fill,
			AllowUserToAddRows = false,
			AllowUserToDeleteRows = false,
			AllowUserToResizeRows = false,
			AllowUserToOrderColumns = false,
			ReadOnly = true,
			MultiSelect = false,
			AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.None,
			RowHeadersVisible = false
		};
		grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
		grid.ColumnHeadersDefaultCellStyle.BackColor = AppTheme.Colors.PrimaryBackground;
		grid.DefaultCellStyle.WrapMode = DataGridViewTriState.False;
		grid.DefaultCellStyle.Font = AppTheme.Fonts.Regular10;
		grid.RowsDefaultCellStyle.Font = AppTheme.Fonts.Regular10;
		grid.RowsDefaultCellStyle.Padding = new Padding(4, 1, 4, 1);
		grid.RowTemplate.Height = DpiHelper.Scale(26);
		grid.ColumnHeadersHeight = DpiHelper.Scale(32);
		return grid;
	}

	public static DataGridViewTextBoxColumn ListColumn(string header, int width, bool fill = false)
	{
		DataGridViewTextBoxColumn column = new DataGridViewTextBoxColumn
		{
			HeaderText = header,
			Width = DpiHelper.Scale(width),
			SortMode = DataGridViewColumnSortMode.NotSortable,
			ReadOnly = true
		};
		if (fill)
		{
			column.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
			column.MinimumWidth = DpiHelper.Scale(width);
		}
		return column;
	}

	// Ô nhập chữ theo kiểu app (TextBox_MB).
	public static TextBox_MB TextBox(string text = null, float fontSize = 11f)
	{
		return new TextBox_MB
		{
			Text = text ?? string.Empty,
			Font = new Font(AppTheme.FontName, fontSize),
			Height = DpiHelper.Scale(29),
			MinimumSize = new Size(1, 1)
		};
	}

	// Chữ thường (nhãn, gợi ý) theo font chung của app.
	public static Label Label(string text, Color? color = null)
	{
		return new Label
		{
			Text = text,
			AutoSize = true,
			Font = AppTheme.Fonts.Regular10,
			ForeColor = color ?? Color.FromArgb(48, 48, 48),
			BackColor = Color.Transparent
		};
	}
}
