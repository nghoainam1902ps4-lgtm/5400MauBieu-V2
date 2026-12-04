using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using Controls.Controls;
using Controls.Forms;
using Controls.Helpers;
using Models.Interfaces.PhuongAn;
using Models.Models.Core;
using Models.PhuongAn;
using Sunny.UI;

namespace GD.PhuongAn;

// Mẫu phương án kiểu bảng tính trong phần mềm: soạn sổ tính (hoặc nhập từ file Excel mẫu), đặt tên ô / bảng cho Word,
// cùng tên, mã, nhóm, loại hồ sơ áp dụng. Mỗi hồ sơ lập phương án sẽ chép một bản riêng của sổ tính này.
public class GD_PhuongAn_MauBangTinh : BaseForm
{
	private readonly IPhuongAnBusiness _business;

	private PaTemplateModel _template;

	private bool _fieldsChanged;

	private List<Guid> _folderIds;

	private List<PaFolderOption> _folders;

	private TextBox_MB _txtTitle;

	private TextBox_MB _txtCode;

	private TextBox_MB _txtGroup;

	private TextBox_MB _txtDescription;

	private Button_5491 _btnFolders;

	private PaSheetView _view;

	public Guid? SavedId { get; private set; }

	// template: mẫu đầy đủ (kể cả mẫu mới chưa lưu, Id rỗng) có Definition là sổ tính JSON.
	public GD_PhuongAn_MauBangTinh(IPhuongAnBusiness business, PaTemplateModel template)
	{
		_business = business;
		_template = template;
		Text = (template.Id == Guid.Empty ? "Thêm mẫu bảng tính: " : "Sửa mẫu bảng tính: ") + template.Title;
		Size = new Size(DpiHelper.Scale(1320), DpiHelper.Scale(800));
		MinimumSize = new Size(DpiHelper.Scale(960), DpiHelper.Scale(560));
		PaWindow.FitToScreen(this);
		StartPosition = FormStartPosition.CenterParent;
		MaximizeBox = true;
		Font = AppTheme.Fonts.Regular10;
		Padding = new Padding(DpiHelper.Scale(4), Padding.Top, DpiHelper.Scale(4), DpiHelper.Scale(2));
		BuildLayout();
		LoadAll();
		FormClosing += OnFormClosing;
	}

	private void BuildLayout()
	{
		// Nút «Loại hồ sơ» neo mép phải, các ô nhập bên trái; ô Mô tả co giãn theo chỗ còn lại (không đẩy nút ra ngoài).
		Panel infoRow = new Panel { Dock = DockStyle.Top, Height = DpiHelper.Scale(44), Padding = new Padding(0, DpiHelper.Scale(6), 0, DpiHelper.Scale(6)) };
		FlowLayoutPanel info = new FlowLayoutPanel { Dock = DockStyle.Fill, WrapContents = false, Padding = new Padding(0) };
		_txtTitle = PaGridHelper.TextBox(null, 10.5f);
		_txtTitle.Width = DpiHelper.Scale(330);
		_txtCode = PaGridHelper.TextBox(null, 10.5f);
		_txtCode.Width = DpiHelper.Scale(140);
		_txtGroup = PaGridHelper.TextBox(null, 10.5f);
		_txtGroup.Width = DpiHelper.Scale(170);
		_txtDescription = PaGridHelper.TextBox(null, 10.5f);
		_txtDescription.Width = DpiHelper.Scale(220);
		_btnFolders = PaGridHelper.Button("Loại hồ sơ…", 210, ButtonType.List);
		_btnFolders.Dock = DockStyle.Right;
		_btnFolders.Click += delegate { PickFolders(); };
		AddField(info, "Tên mẫu", _txtTitle);
		AddField(info, "Mã", _txtCode);
		AddField(info, "Nhóm", _txtGroup);
		AddField(info, "Mô tả", _txtDescription);
		foreach (TextBox_MB box in new[] { _txtCode, _txtTitle, _txtGroup, _txtDescription })
		{
			box.TextChanged += delegate { _fieldsChanged = true; };
			box.Margin = new Padding(2, 0, 10, 0);
		}
		infoRow.Controls.Add(info);
		infoRow.Controls.Add(_btnFolders);
		info.Resize += delegate
		{
			int used = info.Controls.Cast<Control>().Where(c => c != _txtDescription).Sum(c => c.Width + c.Margin.Horizontal) + _txtDescription.Margin.Horizontal;
			_txtDescription.Width = Math.Max(DpiHelper.Scale(100), info.ClientSize.Width - used - DpiHelper.Scale(4));
		};

		_view = new PaSheetView { Dock = DockStyle.Fill };
		// Đặt tên ô: chọn trong Tên dữ liệu có sẵn của các loại hồ sơ gán cho mẫu (chưa gán: mọi loại).
		_view.DataNameSource = () => _business.GetDataNames(FormCore.User, _folderIds);

		FlowLayoutPanel bottom = new FlowLayoutPanel { Dock = DockStyle.Bottom, Height = DpiHelper.Scale(46), FlowDirection = FlowDirection.RightToLeft, Padding = new Padding(4), WrapContents = false };
		Button_5491 close = PaGridHelper.Button("Đóng", 90);
		close.Click += delegate { Close(); };
		Button_5491 save = PaGridHelper.SaveButton("Lưu mẫu", 120);
		save.Click += delegate { Save(); };
		Button_5491 import = PaGridHelper.Button("Nhập file Excel mẫu…", 200, ButtonType.Excel);
		import.Click += delegate { ImportExcel(); };
		Button_5491 keys = PaGridHelper.Button("Chép mọi khoá Word", 200, ButtonType.Word);
		keys.Click += delegate { CopyKeys(); };
		Button_5491 check = PaGridHelper.Button("Kiểm tra", 110, ButtonType.Check);
		check.Click += delegate { Check(showOk: true); };
		bottom.Controls.Add(close);
		bottom.Controls.Add(save);
		bottom.Controls.Add(check);
		bottom.Controls.Add(keys);
		bottom.Controls.Add(import);
		if (_template.IsSynced)
		{
			bottom.Controls.Add(new Label { Text = "Mẫu nhận đồng bộ: sửa được, nhưng lần nhận gói cập nhật sau sẽ ghi đè bằng bản của người gửi.", AutoSize = true, ForeColor = Color.FromArgb(192, 96, 0), Font = AppTheme.Fonts.Regular10, Margin = new Padding(3, 10, 20, 0) });
		}
		Controls.Add(_view);
		Controls.Add(infoRow);
		Controls.Add(bottom);
	}

	private static void AddField(FlowLayoutPanel bar, string label, Control control)
	{
		bar.Controls.Add(new Label { Text = label, AutoSize = true, Font = AppTheme.Fonts.Regular10, Margin = new Padding(4, DpiHelper.Scale(6), 2, 0) });
		bar.Controls.Add(control);
	}

	private void LoadAll()
	{
		_txtCode.Text = _template.Code;
		_txtTitle.Text = _template.Title;
		_txtGroup.Text = _template.GroupName;
		_txtDescription.Text = _template.Description;
		_folderIds = (_template.FolderIds ?? new List<Guid>()).ToList();
		_folders = _business.GetFolderOptions(FormCore.User);
		UpdateFoldersButton();
		PaWorkbook book;
		try
		{
			book = PaSheet.Deserialize(_template.Definition);
		}
		catch (PaFormulaException ex)
		{
			this.ShowWarningDialog(Text, ex.Message + "\r\nMở sổ tính trống thay thế.", UIStyle.Orange, false, 0);
			book = PaSheet.NewBook();
		}
		// Mẫu cũ còn sheet phụ KhoaWord / Bang_...: luôn gộp về sheet tính, chỉ làm việc trên một sheet.
		PaSheetFold.Fold(book);
		_view.LoadBook(book);
		// Mẫu mới chưa lưu: coi như có thay đổi để nhắc lưu khi đóng.
		_view.Dirty = _template.Id == Guid.Empty;
		_fieldsChanged = false;
	}

	private void UpdateFoldersButton()
	{
		// Mẫu nhận về / nhập từ file gán cho loại hồ sơ máy này chưa có: chưa dùng được cho loại nào, nhắc chọn lại.
		int known = _folderIds.Count(id => _folders.Any(f => f.Id == id));
		_btnFolders.Text = _folderIds.Count == 0 ? "Loại hồ sơ: mọi loại…" : known == 0 ? "Loại hồ sơ: chưa chọn…" : "Loại hồ sơ: " + known + " loại…";
	}

	// Chọn loại hồ sơ áp dụng: lưới có cột «Chọn» như các hộp sao chép loại hồ sơ của app, công tắc «Chọn tất cả».
	private void PickFolders()
	{
		using PaDialog form = new PaDialog("Loại hồ sơ áp dụng (không chọn = mọi loại)", 820, 540);
		Grid5491 grid = PaGridHelper.ListGrid();
		grid.ReadOnly = false;
		DataGridViewCheckBoxColumn check = new DataGridViewCheckBoxColumn { HeaderText = "Chọn", Width = DpiHelper.Scale(60), SortMode = DataGridViewColumnSortMode.NotSortable };
		grid.Columns.Add(check);
		grid.Columns.Add(PaGridHelper.ListColumn("Loại hồ sơ", 360, fill: true));
		grid.Columns.Add(PaGridHelper.ListColumn("Thuộc", 320));
		HashSet<Guid> selected = new HashSet<Guid>(_folderIds);
		// Thêm cả loạt một lần: lưới SunnyUI tính lại thanh cuộn sau mỗi lần thêm, hàng trăm loại hồ sơ sẽ mở rất chậm.
		List<DataGridViewRow> rows = new List<DataGridViewRow>(_folders.Count);
		foreach (PaFolderOption folder in _folders)
		{
			DataGridViewRow row = new DataGridViewRow { Tag = folder };
			// Loại hồ sơ chưa thuộc nhóm / danh mục nào: Path chỉ còn " / ", để trống cho gọn.
			row.CreateCells(grid, selected.Contains(folder.Id), folder.Title, (folder.Path ?? string.Empty).Trim(' ', '/'));
			rows.Add(row);
		}
		grid.Rows.AddRange(rows.ToArray());

		Panel bottom = new Panel { Dock = DockStyle.Bottom, Height = DpiHelper.Scale(46), Padding = new Padding(0, DpiHelper.Scale(8), 0, 0) };
		FlowLayoutPanel right = new FlowLayoutPanel { Dock = DockStyle.Right, AutoSize = true, AutoSizeMode = AutoSizeMode.GrowAndShrink, FlowDirection = FlowDirection.RightToLeft, WrapContents = false };
		Button_5491 cancel = PaGridHelper.Button("Huỷ", 90);
		cancel.DialogResult = DialogResult.Cancel;
		Button_5491 ok = PaGridHelper.Button("Đồng ý", 100, ButtonType.Check);
		ok.DialogResult = DialogResult.OK;
		right.Controls.Add(cancel);
		right.Controls.Add(ok);
		Btn_Switch all = new Btn_Switch { Label = "Chọn tất cả", Width = DpiHelper.Scale(150), Height = DpiHelper.Scale(26), Location = new Point(0, DpiHelper.Scale(12)) };
		Label count = PaGridHelper.Label(string.Empty, Color.DimGray);
		count.Location = new Point(DpiHelper.Scale(170), DpiHelper.Scale(15));
		bottom.Controls.Add(right);
		bottom.Controls.Add(all);
		bottom.Controls.Add(count);

		bool syncing = false;
		bool IsChecked(DataGridViewRow row) => Equals(row.Cells[check.Index].Value, true);
		void UpdateCount()
		{
			int n = grid.Rows.Cast<DataGridViewRow>().Count(IsChecked);
			count.Text = n == 0 ? "Chưa chọn loại nào: mẫu dùng được cho mọi loại hồ sơ." : "Đã chọn " + n + " / " + grid.Rows.Count + " loại hồ sơ.";
			syncing = true;
			all.Checked = n > 0 && n == grid.Rows.Count;
			syncing = false;
		}
		all.CheckedChanged += delegate
		{
			if (syncing)
			{
				return;
			}
			bool value = all.Checked;
			grid.EndEdit();
			syncing = true;
			foreach (DataGridViewRow row in grid.Rows)
			{
				row.Cells[check.Index].Value = value;
			}
			syncing = false;
			UpdateCount();
		};
		// Bấm ô «Chọn» đổi ngay (không phải rời ô); bấm vào tên cũng bật / tắt dòng đó.
		grid.CurrentCellDirtyStateChanged += delegate
		{
			if (grid.IsCurrentCellDirty)
			{
				grid.CommitEdit(DataGridViewDataErrorContexts.Commit);
			}
		};
		grid.CellValueChanged += (s, e) =>
		{
			if (e.RowIndex >= 0 && e.ColumnIndex == check.Index && !syncing)
			{
				UpdateCount();
			}
		};
		grid.CellClick += (s, e) =>
		{
			if (e.RowIndex >= 0 && e.ColumnIndex != check.Index)
			{
				DataGridViewRow row = grid.Rows[e.RowIndex];
				row.Cells[check.Index].Value = !IsChecked(row);
			}
		};
		UpdateCount();

		form.Controls.Add(grid);
		form.Controls.Add(bottom);
		form.AcceptButton = ok;
		form.CancelButton = cancel;
		if (form.ShowDialog(this) != DialogResult.OK)
		{
			return;
		}
		grid.EndEdit();
		_folderIds = grid.Rows.Cast<DataGridViewRow>().Where(IsChecked).Select(r => ((PaFolderOption)r.Tag).Id).ToList();
		_fieldsChanged = true;
		UpdateFoldersButton();
	}

	// Chọn và đọc file Excel .xlsx thành sổ tính; báo những gì không chuyển được. null nếu huỷ hoặc lỗi (đã báo).
	internal static PaWorkbook AskImport(BaseForm owner, out string fileName)
	{
		fileName = null;
		using OpenFileDialog dialog = new OpenFileDialog { Title = "Chọn file Excel mẫu (.xlsx)", Filter = PaExcelFile.FileFilter };
		if (dialog.ShowDialog(owner) != DialogResult.OK)
		{
			return null;
		}
		PaWorkbook book = ImportFile(owner, dialog.FileName);
		if (book != null)
		{
			fileName = Path.GetFileName(dialog.FileName);
		}
		return book;
	}

	// Đọc file Excel .xlsx thành sổ tính; báo những gì không chuyển được. null nếu lỗi (đã báo).
	internal static PaWorkbook ImportFile(Form owner, string path)
	{
		PaXlsxImport import;
		try
		{
			Cursor.Current = Cursors.WaitCursor;
			import = PaXlsxReader.Read(PaExcelFile.ReadFileBytes(path), Path.GetFileName(path));
		}
		catch (Exception ex) when (!(ex is OutOfMemoryException))
		{
			owner.ShowWarningDialog(owner.Text, "Không đọc được file Excel.\r\n" + ex.Message, UIStyle.Orange, false, 0);
			return null;
		}
		finally
		{
			Cursor.Current = Cursors.Default;
		}
		PaWorkbook book = import.Workbook;
		// Sheet KhoaWord / Bang_... chỉ chép số từ sheet tính: gộp về sheet tính để mẫu chỉ còn một nơi phải sửa.
		PaFoldReport fold = PaSheetFold.Fold(book);
		List<string> lines = new List<string>
		{
			"Đã nhập " + book.Sheets.Count + " sheet, " + book.Sheets.Sum(s => s.Cells.Count) + " ô"
				+ (book.Names.Count + book.Tables.Count > 0 ? ".\r\nĐã tự đặt tên " + book.Names.Count + " ô và " + book.Tables.Count + " bảng cho Word (lấy từ sheet " + PaExcelFile.KeySheet + " / " + PaExcelFile.TablePrefix + "...)" : string.Empty) + "."
		};
		if (fold.Changed)
		{
			lines.Add("Các ô / bảng đó trỏ thẳng vào sheet tính; đã bỏ " + fold.RemovedSheets.Count + " sheet phụ chỉ chép số (" + string.Join(", ", fold.RemovedSheets.ToArray()) + ").");
		}
		if (fold.Kept.Count > 0)
		{
			lines.Add("Giữ nguyên trên sheet phụ (có công thức tính riêng): " + string.Join(", ", fold.Kept.ToArray()) + ".");
		}
		if (import.Warnings.Count > 0)
		{
			lines.Add(string.Empty);
			lines.Add("Cần xem lại:");
			lines.AddRange(import.Warnings.Take(12).Select(w => "• " + w));
			if (import.Warnings.Count > 12)
			{
				lines.Add("… và " + (import.Warnings.Count - 12) + " ghi chú khác.");
			}
		}
		if (book.Names.Count + book.Tables.Count == 0)
		{
			lines.Add(string.Empty);
			lines.Add("Tiếp theo: chọn ô cần điền vào Word rồi bấm \"Đặt tên ô\"; quét chọn vùng bảng rồi bấm \"Tạo bảng\".");
		}
		if (import.Warnings.Count > 0)
		{
			owner.ShowWarningDialog(owner.Text, string.Join("\r\n", lines.ToArray()), UIStyle.Orange, false, 0);
		}
		else
		{
			owner.ShowInfoDialog(owner.Text, string.Join("\r\n", lines.ToArray()), UIStyle.Blue);
		}
		return book;
	}

	private void ImportExcel()
	{
		PaWorkbook current = _view.Book;
		bool hasData = current != null && current.Sheets.Any(s => s.Cells.Count > 0);
		if (hasData && ShowConfirm("Nhập file Excel sẽ thay toàn bộ sổ tính đang có của mẫu bằng nội dung file.\r\nCó thể bấm Hoàn tác (Ctrl+Z) để lấy lại.\r\n\r\nTiếp tục?") != DialogResult.Yes)
		{
			return;
		}
		PaWorkbook book = AskImport(this, out string fileName);
		if (book == null)
		{
			return;
		}
		// Nhập lại file cho mẫu đã có: giữ các tên đã đặt thêm trên phần mềm mà file không có.
		int kept = PaSheetEdit.KeepNames(book, _view.Book);
		_view.ReplaceBook(book);
		if (kept > 0)
		{
			this.ShowSuccessTip("Đã giữ " + kept + " ô / bảng đặt tên cho Word đã đặt trước đó.");
		}
		// Chỉ lấy tên file khi ô tên còn trống: tên đã gõ (kể cả ở hộp «Thêm mẫu») thì giữ nguyên.
		if (string.IsNullOrWhiteSpace(_txtTitle.Text))
		{
			_txtTitle.Text = Path.GetFileNameWithoutExtension(fileName);
		}
	}

	private void CopyKeys()
	{
		_view.EndEdit();
		List<string> keys = PaSheetDocx.ListKeys(_view.Book);
		Clipboard.SetText(string.Join("\r\n", keys.ToArray()));
		this.ShowSuccessTip("Đã chép " + keys.Count + " khoá.");
	}

	private bool Check(bool showOk)
	{
		_view.EndEdit();
		List<string> problems = PaSheetDocx.Validate(_view.Book);
		if (problems.Count > 0)
		{
			this.ShowWarningDialog(Text, string.Join("\r\n", problems.Take(15).ToArray()), UIStyle.Orange, false, 0);
			return false;
		}
		if (showOk)
		{
			int names = _view.Book.Names.Count;
			int tables = _view.Book.Tables.Count;
			if (names + tables == 0)
			{
				ShowMessage("Sổ tính chưa có ô / bảng nào đặt tên nên chưa điền được gì vào Word.\r\nChọn ô rồi bấm \"Đặt tên ô\", hoặc quét vùng rồi bấm \"Tạo bảng\".");
			}
			else
			{
				this.ShowSuccessTip("Ổn: " + names + " ô đặt tên, " + tables + " bảng.");
			}
		}
		return true;
	}

	private bool IsDirty => _fieldsChanged || _view.Dirty;

	private bool Save()
	{
		if (!Check(showOk: false))
		{
			return false;
		}
		_template.Code = _txtCode.Text.Trim();
		_template.Title = _txtTitle.Text.Trim();
		_template.GroupName = _txtGroup.Text.Trim();
		_template.Description = _txtDescription.Text;
		_view.Book.TemplateNames = null;
		_template.Definition = PaSheet.Serialize(_view.Book);
		_template.SchemaVersion = PaSheet.SchemaVersion;
		_template.FolderIds = _folderIds.ToList();
		ResponseModel<PaTemplateModel> response = _business.SaveTemplate(FormCore.User, _template);
		if (!response.IsSuccess)
		{
			this.ShowWarningDialog("Chưa lưu được mẫu", response.Message, UIStyle.Orange, false, 0);
			return false;
		}
		_template = response.Data;
		SavedId = response.Data.Id;
		_view.Dirty = false;
		_fieldsChanged = false;
		Text = "Sửa mẫu bảng tính: " + response.Data.Title;
		this.ShowSuccessTip("Đã lưu mẫu (bản " + response.Data.Revision + ").");
		return true;
	}

	private void OnFormClosing(object sender, FormClosingEventArgs e)
	{
		_view.EndEdit();
		if (IsDirty)
		{
			DialogResult answer = ShowConfirmOrCancel("Mẫu có thay đổi chưa lưu. Bạn có muốn lưu không?");
			if (answer == DialogResult.Cancel || (answer == DialogResult.Yes && !Save()))
			{
				e.Cancel = true;
			}
		}
	}
}
