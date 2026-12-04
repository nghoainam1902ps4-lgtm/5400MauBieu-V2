using System;
using System.Collections.Generic;
using System.Drawing;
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

// Lập phương án bằng bảng tính trong phần mềm: mỗi hồ sơ có một bản sổ tính riêng (chép từ mẫu),
// nhập và tính ngay trên màn hình, không cần Excel. Ô / bảng đã đặt tên trong mẫu được điền vào Word.
public class GD_PhuongAn_BangTinh : BaseForm
{
	private static readonly Color WarnFore = Color.FromArgb(192, 96, 0);

	private readonly IPhuongAnBusiness _business;

	private Guid _clientId;

	private Guid? _folderId;

	// Phương án của một tab danh sách (vd một hợp đồng tín dụng); null = phương án của cả hồ sơ.
	private Guid? _assetId;

	// Tên dữ liệu của tab danh sách để đặt tên ô; null = Tên dữ liệu của loại hồ sơ.
	private Func<IList<string>> _dataNames;

	private PaInstanceModel _instance;

	private string _savedTitle;

	// Bản sổ tính chưa từng lưu vào hồ sơ (mới chép từ mẫu / vừa làm lại từ mẫu), hoặc vừa nhận thêm tên từ mẫu.
	private bool _unsaved;

	// Ô / bảng đặt tên vừa nhận từ bản mới của mẫu khi mở (báo khi cửa sổ hiện ra).
	private PaNameSync _templateSync = new PaNameSync();

	private TextBox_MB _txtTitle;

	private Label _lblTemplate;

	private PaSheetView _view;

	// Giá trị các ô đặt tên (tên ô -> giá trị) của lần lưu gần nhất, để điền vào dòng hồ sơ cùng tên.
	public Dictionary<string, string> PushedOutputs { get; private set; }

	public GD_PhuongAn_BangTinh(IPhuongAnBusiness business)
	{
		_business = business;
		BuildLayout();
		Padding = new Padding(DpiHelper.Scale(4), Padding.Top, DpiHelper.Scale(4), DpiHelper.Scale(2));
		FormClosing += OnFormClosing;
		Shown += delegate
		{
			List<string> parts = new List<string>();
			if (_templateSync.Added > 0)
			{
				parts.Add("thêm " + _templateSync.Added);
			}
			if (_templateSync.Updated > 0)
			{
				parts.Add("cập nhật vùng " + _templateSync.Updated);
			}
			if (_templateSync.Kept.Count > 0)
			{
				string kept = "Mẫu đã sửa vùng của: " + string.Join(", ", _templateSync.Kept.ToArray()) + ".\r\nBảng tính của hồ sơ này đã khác bố cục mẫu (vd chèn thêm dòng) nên giữ vùng của hồ sơ. Cần thì sửa ở mục bên phải (nút «Sửa…»).";
				this.ShowWarningDialog(Text, (parts.Count > 0 ? "Theo mẫu mới: " + string.Join(", ", parts.ToArray()) + " ô / bảng đặt tên.\r\n\r\n" : string.Empty) + kept, UIStyle.Orange, false, 0);
			}
			else if (parts.Count > 0)
			{
				this.ShowSuccessTip("Theo mẫu mới: " + string.Join(", ", parts.ToArray()) + " ô / bảng đặt tên cho phương án của hồ sơ này.");
			}
		};
	}

	// Trả false nếu không có mẫu bảng tính nào để lập (đã báo cho người dùng) hoặc người dùng huỷ khi chọn phương án.
	public bool Init(Guid clientId, Guid? folderId, string clientTitle, Guid? assetId = null, string assetTitle = null, Func<IList<string>> dataNames = null)
	{
		_clientId = clientId;
		_folderId = folderId;
		_assetId = assetId;
		_dataNames = dataNames;
		string scope = string.Join(" - ", new[] { clientTitle, assetTitle }.Where(t => !string.IsNullOrWhiteSpace(t)).Select(t => t.Trim()).ToArray());
		Text = "Phương án bằng bảng tính" + (scope.Length == 0 ? string.Empty : " - " + scope);
		List<PaInstanceModel> instances = _business.GetInstances(FormCore.User, clientId, assetId);
		PaInstanceModel instance;
		bool copied = false;
		if (instances.Count == 0)
		{
			instance = NewFromTemplate();
		}
		else
		{
			// Một khách hàng có thể có nhiều hồ sơ / khoản vay: hỏi mở phương án nào hay lập phương án mới.
			PaInstanceChoice choice = GD_PhuongAn_ChonPhuongAn.Ask(_business, FormCore.User, instances, scope, out PaInstanceModel picked);
			switch (choice)
			{
			case PaInstanceChoice.Open:
				instance = picked;
				break;
			case PaInstanceChoice.New:
				instance = NewFromTemplate();
				break;
			case PaInstanceChoice.Copy:
				instance = CopyFromOther(null);
				copied = instance != null;
				break;
			default:
				return false;
			}
			if (choice != PaInstanceChoice.Open && instance != null)
			{
				instance.Title = UniqueTitle(instance.Title, instances.Select(i => i.Title));
			}
		}
		return instance != null && LoadInstance(instance, fresh: instance.Id == Guid.Empty, sync: copied);
	}

	// Tên phương án mới không trùng phương án đã có của khách hàng: "CNBoSS", "CNBoSS (2)", ...
	private static string UniqueTitle(string title, IEnumerable<string> existing)
	{
		string baseTitle = string.IsNullOrWhiteSpace(title) ? "Phương án" : title.Trim();
		HashSet<string> used = new HashSet<string>(existing.Where(t => t != null).Select(t => t.Trim()), StringComparer.OrdinalIgnoreCase);
		string result = baseTitle;
		for (int n = 2; used.Contains(result); n++)
		{
			result = baseTitle + " (" + n + ")";
		}
		return result;
	}

	private void BuildLayout()
	{
		Size = new Size(DpiHelper.Scale(1320), DpiHelper.Scale(820));
		MinimumSize = new Size(DpiHelper.Scale(1100), DpiHelper.Scale(560));
		PaWindow.FitToScreen(this);
		StartPosition = FormStartPosition.CenterParent;
		MaximizeBox = true;
		Font = AppTheme.Fonts.Regular10;

		FlowLayoutPanel bar = new FlowLayoutPanel { Dock = DockStyle.Top, Height = DpiHelper.Scale(42), WrapContents = false, Padding = new Padding(0, 4, 0, 0) };
		_txtTitle = PaGridHelper.TextBox();
		_txtTitle.Width = DpiHelper.Scale(420);
		_txtTitle.Margin = new Padding(4, 2, 4, 2);
		_lblTemplate = PaGridHelper.Label(string.Empty, Color.DimGray);
		_lblTemplate.Margin = new Padding(16, 9, 4, 0);
		Label titleLabel = PaGridHelper.Label("Tên phương án:");
		titleLabel.Font = AppTheme.Fonts.Regular11;
		titleLabel.Margin = new Padding(4, 7, 0, 0);
		bar.Controls.Add(titleLabel);
		bar.Controls.Add(_txtTitle);
		bar.Controls.Add(_lblTemplate);

		_view = new PaSheetView { Dock = DockStyle.Fill };
		// Đặt tên ô: chọn trong Tên dữ liệu có sẵn của loại hồ sơ đang lập.
		// Phương án của tab danh sách: Tên dữ liệu của tab đó (số liệu đưa vào đúng tab).
		_view.DataNameSource = () => _dataNames != null ? _dataNames() : _business.GetDataNames(FormCore.User, _folderId.HasValue ? new List<Guid> { _folderId.Value } : new List<Guid>());

		// Như các màn hình của app: thao tác phụ bên trái, Xong / Lưu / Đóng bên phải.
		Panel bottom = new Panel { Dock = DockStyle.Bottom, Height = DpiHelper.Scale(46), Padding = new Padding(2, 6, 2, 2) };
		FlowLayoutPanel right = new FlowLayoutPanel { Dock = DockStyle.Right, AutoSize = true, AutoSizeMode = AutoSizeMode.GrowAndShrink, FlowDirection = FlowDirection.RightToLeft, WrapContents = false };
		FlowLayoutPanel left = new FlowLayoutPanel { Dock = DockStyle.Fill, FlowDirection = FlowDirection.LeftToRight, WrapContents = false };
		// Một nút Lưu: lưu phương án, đóng bảng tính thì số liệu điền vào hồ sơ (trước có thêm «Xong» = Lưu + Đóng, trùng việc).
		Button_5491 save = PaGridHelper.SaveButton("Lưu", 100);
		save.Font = new Font(AppTheme.FontName, 11f, FontStyle.Bold);
		save.Click += delegate { Save(showTip: true); };
		Button_5491 close = PaGridHelper.Button("Đóng", 90);
		close.Click += delegate { Close(); };
		Button_5491 copy = PaGridHelper.Button("Chép từ khách hàng khác…", 230, ButtonType.Copy);
		copy.Click += delegate { ReplaceWithCopy(); };
		Button_5491 import = PaGridHelper.Button("Lấy số từ file Excel…", 195, ButtonType.Excel);
		import.Click += delegate { ImportExcel(); };
		Button_5491 reset = PaGridHelper.Button("Làm lại từ mẫu…", 170, ButtonType.Assignment_Return);
		reset.Click += delegate { ResetFromTemplate(); };
		// Như hộp «Tìm kiếm dữ liệu»: nút chính trước, «Đóng» ngoài cùng bên phải.
		right.Controls.Add(close);
		right.Controls.Add(save);
		left.Controls.Add(copy);
		left.Controls.Add(import);
		left.Controls.Add(reset);
		bottom.Controls.Add(left);
		bottom.Controls.Add(right);

		Controls.Add(_view);
		Controls.Add(bar);
		Controls.Add(bottom);
	}

	private PaInstanceModel NewFromTemplate()
	{
		List<PaTemplateModel> templates = _business.GetTemplatesForFolder(FormCore.User, _folderId);
		if (templates.Count == 0)
		{
			this.ShowWarningDialog(Text, "Chưa có mẫu phương án bảng tính nào cho loại hồ sơ này. Hãy nhờ người quản lý thêm mẫu ở \"Mẫu phương án / dự án\" (nút \"Thêm mẫu\").", UIStyle.Orange, true, 4000);
			return null;
		}
		PaTemplateModel template = templates.Count == 1 ? templates[0] : GD_PhuongAn_ChonMau.Pick(templates);
		if (template == null)
		{
			return null;
		}
		PaTemplateModel full = _business.GetTemplate(FormCore.User, template.Id) ?? template;
		return _business.NewInstance(FormCore.User, _clientId, _assetId, full);
	}

	// Chọn một phương án đã lưu (khách hàng khác / tab khác) và chép bảng tính, số liệu sang chỗ đang lập (chưa ghi).
	private PaInstanceModel CopyFromOther(Guid? exceptId)
	{
		List<PaInstanceSource> sources = _business.GetInstanceSources(FormCore.User).Where(s => !exceptId.HasValue || s.Id != exceptId.Value).ToList();
		PaInstanceSource source = GD_PhuongAn_ChepPhuongAn.Pick(this.Visible ? this : null, sources);
		if (source == null)
		{
			return null;
		}
		PaInstanceModel copy = _business.CopyInstance(FormCore.User, source.Id, _clientId, _assetId);
		if (copy == null)
		{
			this.ShowWarningDialog(Text, "Không đọc được phương án đã chọn (có thể vừa bị xoá).", UIStyle.Orange, true, 4000);
		}
		return copy;
	}

	private void ReplaceWithCopy()
	{
		if (_instance == null)
		{
			return;
		}
		PaInstanceModel copy = CopyFromOther(_instance.Id == Guid.Empty ? (Guid?)null : _instance.Id);
		if (copy == null)
		{
			return;
		}
		if (ShowConfirm("Chép phương án «" + copy.Title + "» sẽ thay toàn bộ bảng tính hiện tại bằng bảng tính và số liệu của phương án đó.\r\nChép xong hãy sửa số liệu cho khách hàng này rồi bấm Lưu.\r\n\r\nTiếp tục?") != DialogResult.Yes)
		{
			return;
		}
		// Giữ nguyên phương án đang mở (cùng Id, tên); chỉ thay sổ tính và mẫu gốc; chưa ghi cho tới khi bấm Lưu/Xong.
		copy.Id = _instance.Id;
		copy.CreatedTime = _instance.CreatedTime;
		copy.Title = _txtTitle.Text.Trim().Length == 0 ? copy.Title : _txtTitle.Text.Trim();
		string previousTitle = _savedTitle;
		if (LoadInstance(copy, fresh: true, sync: true))
		{
			_savedTitle = previousTitle;
			this.ShowSuccessTip("Đã chép phương án. Sửa số liệu cho khách hàng này rồi bấm Lưu.");
		}
	}

	// fresh: bản chưa lưu (mới lập / làm lại / chép); sync: vẫn nhận tên ô / vùng từ bản mẫu mới hơn (bản chép từ phương án khác).
	private bool LoadInstance(PaInstanceModel instance, bool fresh, bool sync = false)
	{
		PaWorkbook book;
		try
		{
			book = PaSheet.Deserialize(instance.DefinitionSnapshot);
		}
		catch (PaFormulaException ex)
		{
			this.ShowWarningDialog(Text, "Không đọc được bảng tính của phương án.\r\n" + ex.Message, UIStyle.Orange, false, 0);
			return false;
		}
		// Phương án lập từ mẫu cũ còn sheet phụ KhoaWord / Bang_...: luôn gộp về sheet tính.
		PaSheetFold.Fold(book);
		_instance = instance;
		_savedTitle = instance.Title ?? string.Empty;
		_txtTitle.Text = _savedTitle;
		bool newer = (instance.Id != Guid.Empty || sync) && instance.CurrentTemplateRevision.HasValue && instance.CurrentTemplateRevision.Value > instance.TemplateRevision;
		// Tên ô / bảng mẫu đặt thêm hoặc sửa vùng sau khi hồ sơ đã lập: nhận luôn, không bắt đặt lại hay làm lại từ mẫu.
		if (fresh && !sync)
		{
			// Vừa lấy nguyên từ mẫu: ghi lại tên của đúng bản mẫu này (SyncTemplateNames ghi khi chưa có).
			book.TemplateNames = null;
		}
		_templateSync = _business.SyncTemplateNames(FormCore.User, instance, book);
		if (newer)
		{
			// Đã nhận tên / vùng của bản mẫu này: lưu rồi thì lần mở sau không ghi đè chỗ người dùng tự chỉnh trên hồ sơ.
			instance.TemplateRevision = instance.CurrentTemplateRevision.Value;
		}
		_lblTemplate.Text = "Mẫu: " + (instance.TemplateTitle ?? "(đã xoá)") + (newer ? "  —  mẫu có bản mới: đã tự thêm tên ô / bảng mới (muốn lấy cả công thức mới: «Làm lại từ mẫu»)" : string.Empty);
		_lblTemplate.ForeColor = newer ? WarnFore : Color.DimGray;
		_view.LoadBook(book);
		_unsaved = fresh || _templateSync.Changed > 0;
		return true;
	}

	private bool IsDirty => _instance != null && (_unsaved || _view.Dirty || (_instance.Id != Guid.Empty && _txtTitle.Text.Trim() != _savedTitle));

	private bool Save(bool showTip)
	{
		if (_instance == null)
		{
			return false;
		}
		_view.EndEdit();
		string title = _txtTitle.Text.Trim();
		_instance.Title = title.Length == 0 ? (_instance.TemplateTitle ?? "Phương án") : title;
		_instance.DefinitionSnapshot = PaSheet.Serialize(_view.Book);
		_instance.IsActive = true;
		ResponseModel<PaInstanceModel> response = _business.SaveInstance(FormCore.User, _instance);
		if (!response.IsSuccess)
		{
			this.ShowWarningDialog(Text, response.Message ?? "Không lưu được phương án.", UIStyle.Orange, true, 4000);
			return false;
		}
		string templateTitle = _instance.TemplateTitle;
		_instance = response.Data ?? _instance;
		_instance.TemplateTitle = _instance.TemplateTitle ?? templateTitle;
		_savedTitle = _instance.Title;
		_txtTitle.Text = _savedTitle;
		_view.Dirty = false;
		_unsaved = false;
		PushedOutputs = PaSheetDocx.Outputs(_view.Book);
		if (showTip)
		{
			this.ShowSuccessTip("Đã lưu phương án. Đóng bảng tính, số liệu sẽ điền vào hồ sơ.");
		}
		return true;
	}

	// Lấy cả sổ tính từ một file Excel (vd hồ sơ đã lập sẵn trên Excel): giữ các tên ô / bảng của mẫu nếu file không có.
	private void ImportExcel()
	{
		if (ShowConfirm("Lấy số từ file Excel sẽ thay toàn bộ bảng tính của hồ sơ này bằng nội dung file.\r\nCác ô / bảng đặt tên cho Word vẫn giữ theo vị trí cũ (tên nào có trong sheet KhoaWord / Bang_... của file thì theo file).\r\nCó thể bấm Hoàn tác (Ctrl+Z) để lấy lại.\r\n\r\nTiếp tục?") != DialogResult.Yes)
		{
			return;
		}
		PaWorkbook book = GD_PhuongAn_MauBangTinh.AskImport(this, out _);
		if (book == null)
		{
			return;
		}
		int kept = PaSheetEdit.KeepNames(book, _view.Book);
		// Vẫn là phương án lập từ mẫu đó: giữ dấu tên của mẫu, tên trong file Excel khác mẫu coi như hồ sơ tự chỉnh.
		book.TemplateNames = _view.Book.TemplateNames;
		_view.ReplaceBook(book);
		if (kept > 0)
		{
			this.ShowSuccessTip("Đã giữ " + kept + " ô / bảng đặt tên cho Word của bảng tính cũ.");
		}
	}

	private void ResetFromTemplate()
	{
		if (_instance == null)
		{
			return;
		}
		if (ShowConfirm("Làm lại từ mẫu sẽ bỏ bảng tính hiện tại của hồ sơ này và lấy bản mới từ mẫu.\r\nSố liệu đã nhập không tự chuyển sang.\r\n\r\nBạn chắc chắn muốn làm lại?") != DialogResult.Yes)
		{
			return;
		}
		PaInstanceModel fresh = NewFromTemplate();
		if (fresh == null)
		{
			return;
		}
		// Giữ nguyên phương án của hồ sơ (cùng Id), chỉ thay sổ tính và mẫu gốc; chưa ghi cho tới khi bấm Lưu/Xong.
		fresh.Id = _instance.Id;
		fresh.CreatedTime = _instance.CreatedTime;
		fresh.Title = _txtTitle.Text.Trim().Length == 0 ? fresh.Title : _txtTitle.Text.Trim();
		string previousTitle = _savedTitle;
		if (LoadInstance(fresh, fresh: true))
		{
			_savedTitle = previousTitle;
		}
	}

	private void OnFormClosing(object sender, FormClosingEventArgs e)
	{
		if (DialogResult == DialogResult.OK)
		{
			return;
		}
		_view.EndEdit();
		if (IsDirty)
		{
			DialogResult answer = ShowConfirmOrCancel("Bạn có muốn lưu bảng tính đã nhập vào hồ sơ không?");
			if (answer == DialogResult.Cancel || (answer == DialogResult.Yes && !Save(showTip: false)))
			{
				e.Cancel = true;
			}
		}
	}
}
