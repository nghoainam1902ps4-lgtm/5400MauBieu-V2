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

// Danh sách mẫu phương án/dự án (bảng tính trong phần mềm): thêm, sửa, sao chép, xoá, ẩn/hiện, xuất / nhập file .pamau.
// Mẫu đến máy khác qua gói "Cập nhật mẫu biểu" (mục Phương án, dự án), cùng lúc với mẫu hồ sơ.
public class GD_PhuongAn_QuanLyMau : BaseForm
{
	private readonly IPhuongAnBusiness _business;

	private readonly Grid5491 _grid;

	private List<PaTemplateModel> _templates = new List<PaTemplateModel>();

	private Dictionary<Guid, string> _folderTitles = new Dictionary<Guid, string>();

	// Cột «Hiện» là công tắc như cột «Hiển thị» của Quản lý Menu / Loại hồ sơ: bấm để ẩn / hiện mẫu.
	private readonly DataGridViewSwitchColumn _colShow;

	private bool _loading;

	public GD_PhuongAn_QuanLyMau(IPhuongAnBusiness business)
	{
		_business = business;
		Text = "Mẫu phương án / dự án";
		Size = new Size(DpiHelper.Scale(1180), DpiHelper.Scale(620));
		MinimumSize = new Size(DpiHelper.Scale(800), DpiHelper.Scale(400));
		PaWindow.FitToScreen(this);
		StartPosition = FormStartPosition.CenterScreen;
		Font = new Font("Microsoft Sans Serif", 10f);
		Padding = new Padding(DpiHelper.Scale(4), Padding.Top, DpiHelper.Scale(4), DpiHelper.Scale(2));

		_grid = PaGridHelper.ListGrid();
		_grid.Columns.Add(PaGridHelper.Column("Group", "Nhóm", 150, readOnly: true));
		_grid.Columns.Add(PaGridHelper.Column("Title", "Tên mẫu", 300, readOnly: true));
		_grid.Columns.Add(PaGridHelper.Column("Code", "Mã", 120, readOnly: true));
		_grid.Columns.Add(PaGridHelper.Column("Origin", "Nguồn", 110, readOnly: true));
		_colShow = new DataGridViewSwitchColumn { Name = "Show", HeaderText = "Hiện", Width = DpiHelper.Scale(64), ReadOnly = true, SortMode = DataGridViewColumnSortMode.NotSortable };
		_grid.Columns.Add(_colShow);
		_grid.Columns.Add(PaGridHelper.Column("Revision", "Bản", 50, readOnly: true, right: true));
		_grid.Columns.Add(PaGridHelper.Column("Folders", "Loại hồ sơ áp dụng", 240, readOnly: true));
		_grid.Columns["Folders"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
		_grid.CellDoubleClick += delegate (object sender, DataGridViewCellEventArgs e)
		{
			if (e.RowIndex >= 0 && e.ColumnIndex != _colShow.Index)
			{
				OpenDesigner(Current);
			}
		};
		_grid.CellValueChanged += Grid_ShowChanged;
		// Rê chuột vào công tắc: gợi ý để biết bấm được (con trỏ bàn tay do cột công tắc tự đổi).
		_grid.ShowCellToolTips = true;

		FlowLayoutPanel bar = new FlowLayoutPanel { Dock = DockStyle.Top, Height = DpiHelper.Scale(38), WrapContents = false, Padding = new Padding(0) };
		AddButton(bar, "Thêm mẫu", 120, AddSheetTemplate);
		AddButton(bar, "Sửa", 80, delegate { OpenDesigner(Current); });
		AddButton(bar, "Sao chép thành mẫu riêng", 230, CopyCurrent);
		AddButton(bar, "Xoá", 80, DeleteCurrent);
		// Chuyển mẫu sang máy khác ngoài gói Cập nhật mẫu biểu: máy nhập có thêm mẫu riêng, không đụng mẫu nhận đồng bộ.
		AddButton(bar, "Xuất file", 110, delegate { GD_PhuongAn_XuatNhap.Export(this, _business, FormCore.User, _templates, Current?.Id); }, ButtonType.Upload);
		AddButton(bar, "Nhập file", 110, ImportFile, ButtonType.Download);

		Label hint = new Label
		{
			Dock = DockStyle.Bottom,
			Height = DpiHelper.Scale(62),
			ForeColor = Color.DimGray,
			Font = AppTheme.Fonts.Regular10,
			Padding = new Padding(0, DpiHelper.Scale(6), 0, 0),
			Text = "Gửi mẫu cho cả phòng / chi nhánh: tạo gói Cập nhật mẫu biểu (bật mục \"Phương án, dự án\"), mẫu đi cùng mẫu hồ sơ.\r\n"
				+ "Mẫu \"Nhận đồng bộ\" sửa được tại máy này, nhưng lần nhận gói sau sẽ ghi đè bằng bản của người gửi; muốn giữ bản sửa riêng thì sao chép thành mẫu riêng.\r\n"
				+ "Mẫu chưa gán loại hồ sơ dùng được cho mọi hồ sơ; mẫu đã gán chỉ hiện ở các loại hồ sơ được gán."
		};
		Controls.Add(_grid);
		Controls.Add(hint);
		Controls.Add(bar);
		Load += delegate { Reload(null); };
	}

	private static void AddButton(FlowLayoutPanel bar, string text, int width, Action action, ButtonType? type = null)
	{
		Button_5491 button = PaGridHelper.Button(text, width, type);
		// Form đã chừa sẵn khoảng dưới thanh tiêu đề: nút sát mép trên của thanh để trên / dưới cách đều.
		button.Margin = new Padding(button.Margin.Left, 0, button.Margin.Right, 0);
		button.Click += delegate { action(); };
		bar.Controls.Add(button);
	}

	private PaTemplateModel Current => _grid.CurrentRow?.Tag as PaTemplateModel;

	private void Reload(Guid? selectId)
	{
		_templates = _business.GetTemplates(FormCore.User, includeHidden: true);
		_folderTitles = _business.GetFolderOptions(FormCore.User).ToDictionary(q => q.Id, q => q.Title);
		_loading = true;
		_grid.Rows.Clear();
		foreach (PaTemplateModel t in _templates)
		{
			// Mẫu gán cho loại hồ sơ máy này chưa có (nhận đồng bộ / nhập từ file): không tự thành "mọi loại hồ sơ".
			List<string> known = t.FolderIds.Where(_folderTitles.ContainsKey).Select(id => _folderTitles[id]).ToList();
			string folders = t.FolderIds.Count == 0 ? "(mọi loại hồ sơ)" : known.Count == 0 ? "(loại hồ sơ chưa có ở máy này)" : string.Join(", ", known.ToArray());
			int index = _grid.Rows.Add(t.GroupName, t.Title, t.Code, t.IsSynced ? "Nhận đồng bộ" : "Máy này", t.IsShow, t.Revision, folders);
			DataGridViewRow row = _grid.Rows[index];
			row.Tag = t;
			row.Cells[_colShow.Index].ToolTipText = ShowTip(t.IsShow);
			if (!t.IsShow)
			{
				row.DefaultCellStyle.ForeColor = PaGridHelper.HiddenFore;
			}
			if (t.IsSynced)
			{
				row.Cells["Origin"].Style.ForeColor = Color.FromArgb(0, 112, 192);
			}
			if (selectId.HasValue && t.Id == selectId.Value)
			{
				_grid.CurrentCell = row.Cells[1];
			}
		}
		_loading = false;
	}

	private void OpenDesigner(PaTemplateModel template)
	{
		if (template == null)
		{
			return;
		}
		PaTemplateModel full = _business.GetTemplate(FormCore.User, template.Id);
		if (full == null)
		{
			Reload(null);
			return;
		}
		OpenSheetTemplate(full);
	}

	private void OpenSheetTemplate(PaTemplateModel full)
	{
		using GD_PhuongAn_MauBangTinh form = new GD_PhuongAn_MauBangTinh(_business, full);
		form.ShowDialog();
		if (form.SavedId.HasValue)
		{
			Reload(form.SavedId);
		}
	}

	// Thêm mẫu bảng tính: hộp nhập tên / mã / nhóm và chọn nguồn (file Excel mẫu hoặc bảng tính trống), rồi mở màn hình soạn mẫu.
	private void AddSheetTemplate()
	{
		IEnumerable<string> groups = _templates.Select(t => (t.GroupName ?? string.Empty).Trim()).Where(g => g.Length > 0).Distinct(StringComparer.CurrentCultureIgnoreCase).OrderBy(g => g);
		PaTemplateModel template = GD_PhuongAn_ThemMau.Ask(this, _business, groups);
		if (template != null)
		{
			OpenSheetTemplate(template);
		}
	}

	private void ImportFile()
	{
		List<Guid> ids = GD_PhuongAn_XuatNhap.Import(this, _business, FormCore.User);
		if (ids.Count > 0)
		{
			Reload(ids[0]);
		}
	}

	private void CopyCurrent()
	{
		PaTemplateModel current = Current;
		if (current == null)
		{
			return;
		}
		ResponseModel<PaTemplateModel> response = _business.CopyTemplate(FormCore.User, current.Id);
		if (!response.IsSuccess)
		{
			this.ShowWarningDialog(Text, response.Message, UIStyle.Orange, true, 4000);
			return;
		}
		Reload(response.Data.Id);
		this.ShowSuccessTip("Đã tạo mẫu riêng \"" + response.Data.Title + "\".");
	}

	private static string ShowTip(bool show)
	{
		return show ? "Đang hiện khi lập phương án — bấm để ẩn mẫu" : "Đang ẩn — bấm để hiện lại mẫu khi lập phương án";
	}

	private void Grid_ShowChanged(object sender, DataGridViewCellEventArgs e)
	{
		if (_loading || e.RowIndex < 0 || e.ColumnIndex != _colShow.Index)
		{
			return;
		}
		DataGridViewRow row = _grid.Rows[e.RowIndex];
		if (!(row.Tag is PaTemplateModel template))
		{
			return;
		}
		bool show = Equals(row.Cells[_colShow.Index].Value, true);
		if (show == template.IsShow)
		{
			return;
		}
		ResponseModel response = _business.SetTemplateVisible(FormCore.User, template.Id, show);
		if (!response.IsSuccess)
		{
			_loading = true;
			row.Cells[_colShow.Index].Value = template.IsShow;
			_loading = false;
			this.ShowWarningDialog(Text, response.Message ?? "Không đổi được trạng thái ẩn / hiện của mẫu.", UIStyle.Orange, true, 4000);
			return;
		}
		template.IsShow = show;
		row.Cells[_colShow.Index].ToolTipText = ShowTip(show);
		row.DefaultCellStyle.ForeColor = show ? _grid.DefaultCellStyle.ForeColor : PaGridHelper.HiddenFore;
	}

	private void DeleteCurrent()
	{
		PaTemplateModel current = Current;
		if (current == null || ShowDeleteConfirm(current.Title) != DialogResult.Yes)
		{
			return;
		}
		ResponseModel response = _business.DeleteTemplate(FormCore.User, current.Id);
		if (!response.IsSuccess)
		{
			this.ShowWarningDialog(Text, response.Message, UIStyle.Orange, true, 4000);
			return;
		}
		Reload(null);
	}
}
