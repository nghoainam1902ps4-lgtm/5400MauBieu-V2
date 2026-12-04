using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using Controls.Controls;
using Controls.Forms;
using Controls.Helpers;
using Models.Interfaces.PhuongAn;
using Models.PhuongAn;
using Sunny.UI;

namespace GD.PhuongAn;

// Thêm mẫu bảng tính (như «Thêm mới mẫu biểu»): tên, mã, nhóm và nguồn bảng tính:
// nhập từ file Excel mẫu (chọn đường dẫn file) hoặc bảng tính trống.
internal sealed class GD_PhuongAn_ThemMau : PaDialog
{
	private readonly IPhuongAnBusiness _business;

	private readonly TextBox_MB _txtTitle;

	private readonly TextBox_MB _txtCode;

	private readonly UIComboBox _cbGroup;

	private readonly UIRadioButton _rdExcel;

	private readonly UIRadioButton _rdBlank;

	private readonly TextBox_MB _txtFile;

	private readonly Button_5491 _btFile;

	private readonly Label _hint;

	private readonly Label _error;

	// Mã tự gợi ý theo tên cho đến khi người dùng tự gõ mã.
	private bool _codeEdited;

	private bool _settingCode;

	public PaTemplateModel Result { get; private set; }

	private GD_PhuongAn_ThemMau(IPhuongAnBusiness business, IEnumerable<string> groups)
		: base("Thêm mẫu bảng tính", 620, 420)
	{
		_business = business;
		Panel body = new Panel { Dock = DockStyle.Fill };

		_txtTitle = Box();
		_txtCode = Box();
		_cbGroup = new UIComboBox
		{
			DropDownStyle = UIDropDownStyle.DropDown,
			Font = new Font(AppTheme.FontName, 11f),
			MinimumSize = new Size(1, 1),
			MaxDropDownItems = 12
		};
		foreach (string group in groups)
		{
			_cbGroup.Items.Add(group);
		}
		_rdExcel = Radio("Nhập từ file Excel mẫu có sẵn (khuyên dùng)");
		_rdBlank = Radio("Bắt đầu từ bảng tính trống");
		// Không để chỉ đọc: SunnyUI tô xám ô chỉ đọc, trông như đang tắt; gõ / dán đường dẫn cũng được.
		_txtFile = Box();
		_txtFile.TextChanged += delegate { _error.Text = string.Empty; };
		_btFile = PaGridHelper.Button("Chọn file", 136, ButtonType.Attach_File);
		_btFile.Click += delegate { PickFile(); };
		_hint = new Label { AutoSize = false, ForeColor = Color.DimGray, Font = AppTheme.Fonts.Regular10 };
		_error = new Label { AutoSize = false, ForeColor = Color.Firebrick, Font = AppTheme.Fonts.Regular10 };

		Place(body, Caption("Tên mẫu"), 0, 0, 596, 24);
		Place(body, _txtTitle, 0, 24, 596, 32);
		Place(body, Caption("Mã mẫu"), 0, 66, 290, 24);
		Place(body, Caption("Nhóm"), 306, 66, 290, 24);
		Place(body, _txtCode, 0, 90, 290, 32);
		Place(body, _cbGroup, 306, 90, 290, 32);
		Place(body, Caption("Bắt đầu từ"), 0, 134, 596, 24);
		Place(body, _rdExcel, 0, 160, 596, 28);
		Place(body, _rdBlank, 0, 190, 596, 28);
		Place(body, Caption("File Excel mẫu (.xlsx)"), 0, 226, 596, 24);
		Place(body, _txtFile, 0, 250, 450, 32);
		Place(body, _btFile, 460, 250, 136, 32);
		Place(body, _hint, 0, 290, 596, 42);
		Place(body, _error, 0, 334, 596, 22);

		FlowLayoutPanel buttons = new FlowLayoutPanel { Dock = DockStyle.Bottom, FlowDirection = FlowDirection.RightToLeft, Height = DpiHelper.Scale(42), Padding = new Padding(0, DpiHelper.Scale(6), 0, 0) };
		Button_5491 close = PaGridHelper.Button("Đóng", 90);
		close.DialogResult = DialogResult.Cancel;
		Button_5491 create = PaGridHelper.Button("Tạo mẫu", 120, ButtonType.None);
		create.Click += delegate { Create(); };
		buttons.Controls.Add(close);
		buttons.Controls.Add(create);
		Controls.Add(body);
		Controls.Add(buttons);
		AcceptButton = create;
		CancelButton = close;

		_txtTitle.TextChanged += delegate
		{
			_error.Text = string.Empty;
			if (!_codeEdited)
			{
				SetCode(SuggestCode(_txtTitle.Text));
			}
		};
		_txtCode.TextChanged += delegate
		{
			_error.Text = string.Empty;
			if (!_settingCode)
			{
				_codeEdited = _txtCode.Text.Trim().Length > 0;
			}
		};
		_rdExcel.CheckedChanged += delegate { UpdateSource(); };
		_rdBlank.CheckedChanged += delegate { UpdateSource(); };
		_rdExcel.Checked = true;
		UpdateSource();
		Shown += delegate { _txtTitle.Focus(); };
	}

	private static TextBox_MB Box()
	{
		TextBox_MB box = PaGridHelper.TextBox(null, 11f);
		box.Height = DpiHelper.Scale(32);
		return box;
	}

	private static UIRadioButton Radio(string text)
	{
		return new UIRadioButton
		{
			Text = text,
			Font = new Font(AppTheme.FontName, 11f),
			Cursor = Cursors.Hand,
			MinimumSize = new Size(1, 1),
			GroupIndex = 1
		};
	}

	private static Label Caption(string text)
	{
		return new Label { Text = text, AutoSize = false, Font = AppTheme.Fonts.Regular11, ForeColor = Color.FromArgb(48, 48, 48), TextAlign = ContentAlignment.BottomLeft };
	}

	private static void Place(Control parent, Control control, int x, int y, int width, int height)
	{
		control.Bounds = new Rectangle(DpiHelper.Scale(x), DpiHelper.Scale(y), DpiHelper.Scale(width), DpiHelper.Scale(height));
		parent.Controls.Add(control);
	}

	// Chọn file Excel: bật ô đường dẫn và nút chọn file; bảng tính trống: tắt đi.
	private void UpdateSource()
	{
		bool excel = _rdExcel.Checked;
		_txtFile.Enabled = excel;
		_btFile.Enabled = excel;
		_hint.Text = excel
			? "Chép công thức, định dạng, ô gộp... từ file .xlsx sang bảng tính; ô / bảng đã đặt tên cho Word trong file (sheet KhoaWord, Bang_...) được giữ."
			: "Mở bảng tính trống: tự gõ hoặc dán số liệu, công thức từ Excel, rồi đặt tên ô / tạo bảng cho Word.";
		_error.Text = string.Empty;
	}

	private void PickFile()
	{
		using OpenFileDialog dialog = new OpenFileDialog { Title = "Chọn file Excel mẫu (.xlsx)", Filter = PaExcelFile.FileFilter };
		if (dialog.ShowDialog(this) != DialogResult.OK)
		{
			return;
		}
		_txtFile.Text = dialog.FileName;
		_error.Text = string.Empty;
		if (_txtTitle.Text.Trim().Length == 0)
		{
			_txtTitle.Text = Path.GetFileNameWithoutExtension(dialog.FileName);
		}
	}

	private void SetCode(string code)
	{
		_settingCode = true;
		_txtCode.Text = code;
		_settingCode = false;
	}

	// Mã gợi ý: tên bỏ dấu, chỉ chữ / số / gạch dưới, thêm _2, _3... nếu đã có mẫu dùng.
	private string SuggestCode(string title)
	{
		string code = new string((title ?? string.Empty).Replace('đ', 'd').Replace('Đ', 'D').Normalize(NormalizationForm.FormD)
			.Where(c => c < 128 && (char.IsLetterOrDigit(c) || c == '_')).ToArray());
		if (code.Length == 0)
		{
			return string.Empty;
		}
		string candidate = code;
		for (int i = 2; _business.ExistsTemplateCode(FormCore.User, candidate, Guid.Empty); i++)
		{
			candidate = code + "_" + i;
		}
		return candidate;
	}

	private void Create()
	{
		string title = _txtTitle.Text.Trim();
		string code = _txtCode.Text.Trim();
		if (title.Length == 0)
		{
			Fail("Chưa nhập tên mẫu.", _txtTitle);
			return;
		}
		if (code.Length == 0)
		{
			Fail("Chưa nhập mã mẫu.", _txtCode);
			return;
		}
		if (_business.ExistsTemplateCode(FormCore.User, code, Guid.Empty))
		{
			Fail("Mã mẫu «" + code + "» đã có mẫu khác dùng, đổi mã khác.", _txtCode);
			return;
		}
		PaWorkbook book;
		if (_rdExcel.Checked)
		{
			string path = _txtFile.Text.Trim();
			if (path.Length == 0 || !File.Exists(path))
			{
				_error.Text = path.Length == 0 ? "Chưa chọn file Excel mẫu (bấm «Chọn file»)." : "Không thấy file Excel đã chọn.";
				_btFile.Focus();
				return;
			}
			book = GD_PhuongAn_MauBangTinh.ImportFile(this, path);
			if (book == null)
			{
				return;
			}
		}
		else
		{
			book = PaSheet.NewBook();
		}
		PaTemplateModel model = _business.NewSheetTemplate(FormCore.User, book, title);
		model.Title = title;
		model.Code = code;
		model.GroupName = _cbGroup.Text.Trim();
		Result = model;
		DialogResult = DialogResult.OK;
	}

	private void Fail(string message, TextBox_MB box)
	{
		_error.Text = message;
		box.Focus();
	}

	// Trả mẫu mới (chưa lưu) để mở màn hình soạn mẫu; null nếu đóng.
	public static PaTemplateModel Ask(IWin32Window owner, IPhuongAnBusiness business, IEnumerable<string> groups)
	{
		using GD_PhuongAn_ThemMau form = new GD_PhuongAn_ThemMau(business, groups);
		return form.ShowDialog(owner) == DialogResult.OK ? form.Result : null;
	}
}
