using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using Controls.Controls;
using Controls.Forms;
using Controls.Helpers;
using Models.PhuongAn;
using Sunny.UI;

namespace GD.PhuongAn;

// Chọn một phương án đã lưu trong máy (của khách hàng khác, hoặc tab khác) để chép sang chỗ đang lập.
public class GD_PhuongAn_ChepPhuongAn : BaseForm
{
	private readonly List<PaInstanceSource> _sources;

	private readonly List<string> _folded;

	private readonly TextBox_MB _search;

	private readonly Grid5491 _grid;

	private readonly Label _count;

	public PaInstanceSource Selected { get; private set; }

	private GD_PhuongAn_ChepPhuongAn(List<PaInstanceSource> sources)
	{
		_sources = sources;
		_folded = sources.Select(s => GD_PhuongAn_DatTen.Fold(string.Join(" ", new[] { s.ClientTitle, s.CategoryTitle, s.AssetTitle, s.Title, s.TemplateTitle }.Where(x => !string.IsNullOrWhiteSpace(x)).ToArray()))).ToList();
		Text = "Chép phương án từ khách hàng khác";
		Size = new Size(DpiHelper.Scale(980), DpiHelper.Scale(580));
		MinimumSize = new Size(DpiHelper.Scale(760), DpiHelper.Scale(400));
		StartPosition = FormStartPosition.CenterParent;
		MaximizeBox = true;
		Font = AppTheme.Fonts.Regular10;
		Padding = new Padding(DpiHelper.Scale(8), Padding.Top + DpiHelper.Scale(2), DpiHelper.Scale(8), DpiHelper.Scale(6));

		// Như hộp «Tìm kiếm dữ liệu»: ô lọc ở trên, lưới kết quả, số kết quả và nút ở dưới.
		Label hint = PaGridHelper.Label("Chọn phương án để chép bảng tính và số liệu sang (chép xong vẫn phải bấm Lưu).");
		hint.AutoSize = false;
		hint.Dock = DockStyle.Top;
		hint.Height = DpiHelper.Scale(24);
		_search = PaGridHelper.TextBox();
		_search.Dock = DockStyle.Top;
		_search.Watermark = "Gõ tên khách hàng, hợp đồng hoặc phương án để lọc (không cần dấu)";
		Panel gap = new Panel { Dock = DockStyle.Top, Height = DpiHelper.Scale(8) };

		_grid = PaGridHelper.ListGrid();
		_grid.Columns.Add(PaGridHelper.ListColumn("Khách hàng", 240, fill: true));
		_grid.Columns.Add(PaGridHelper.ListColumn("Danh sách / tab", 210));
		_grid.Columns.Add(PaGridHelper.ListColumn("Tên phương án", 200));
		_grid.Columns.Add(PaGridHelper.ListColumn("Mẫu", 130));
		_grid.Columns.Add(PaGridHelper.ListColumn("Cập nhật", 130));
		_grid.CellDoubleClick += (s, e) =>
		{
			if (e.RowIndex >= 0)
			{
				Accept();
			}
		};
		_grid.KeyDown += (s, e) =>
		{
			if (e.KeyCode == Keys.Enter)
			{
				e.Handled = true;
				Accept();
			}
		};

		Panel bottom = new Panel { Dock = DockStyle.Bottom, Height = DpiHelper.Scale(46), Padding = new Padding(0, DpiHelper.Scale(8), 0, 0) };
		FlowLayoutPanel right = new FlowLayoutPanel { Dock = DockStyle.Right, Width = DpiHelper.Scale(330), FlowDirection = FlowDirection.RightToLeft, WrapContents = false };
		Button_5491 cancel = PaGridHelper.Button("Huỷ", 85);
		cancel.Click += delegate { Close(); };
		Button_5491 ok = PaGridHelper.Button("Chép phương án này", 210);
		ok.Click += delegate { Accept(); };
		right.Controls.Add(cancel);
		right.Controls.Add(ok);
		_count = PaGridHelper.Label(string.Empty, Color.DimGray);
		_count.Font = AppTheme.Fonts.Regular11;
		_count.Margin = new Padding(0);
		_count.Location = new Point(DpiHelper.Scale(2), DpiHelper.Scale(14));
		bottom.Controls.Add(_count);
		bottom.Controls.Add(right);

		Controls.Add(_grid);
		Controls.Add(gap);
		Controls.Add(_search);
		Controls.Add(hint);
		Controls.Add(bottom);
		CancelButton = cancel;

		_search.TextChanged += delegate { Refill(); };
		_search.KeyDown += (s, e) =>
		{
			if (e.KeyCode == Keys.Down && _grid.Rows.Count > 0)
			{
				e.Handled = true;
				_grid.Focus();
			}
			else if (e.KeyCode == Keys.Enter)
			{
				e.Handled = true;
				e.SuppressKeyPress = true;
				Accept();
			}
		};
		Shown += delegate { _search.Focus(); };
		Refill();
	}

	private static string Scope(PaInstanceSource s)
	{
		if (!s.AssetId.HasValue)
		{
			return "(cả hồ sơ)";
		}
		string tab = string.IsNullOrWhiteSpace(s.AssetTitle) ? "(tab chưa lưu / đã xoá)" : s.AssetTitle.Trim();
		return string.IsNullOrWhiteSpace(s.CategoryTitle) || tab.StartsWith(s.CategoryTitle.Trim(), StringComparison.OrdinalIgnoreCase) ? tab : s.CategoryTitle.Trim() + " / " + tab;
	}

	private void Refill()
	{
		string[] words = GD_PhuongAn_DatTen.Fold(_search.Text).Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
		_grid.SuspendLayout();
		_grid.Rows.Clear();
		for (int i = 0; i < _sources.Count; i++)
		{
			if (!words.All(w => _folded[i].Contains(w)))
			{
				continue;
			}
			PaInstanceSource s = _sources[i];
			int index = _grid.Rows.Add(
				string.IsNullOrWhiteSpace(s.ClientTitle) ? "(chưa có tên)" : s.ClientTitle.Trim(),
				Scope(s),
				s.Title ?? string.Empty,
				s.TemplateTitle ?? "(mẫu đã xoá)",
				(s.UpdatedTime ?? s.CreatedTime).ToString("dd/MM/yyyy HH:mm"));
			_grid.Rows[index].Tag = s;
		}
		_grid.ResumeLayout();
		_count.Text = _grid.Rows.Count + " / " + _sources.Count + "  Kết quả";
	}

	private void Accept()
	{
		if (!(_grid.CurrentRow?.Tag is PaInstanceSource source))
		{
			return;
		}
		Selected = source;
		DialogResult = DialogResult.OK;
		Close();
	}

	// Trả phương án nguồn được chọn; null nếu huỷ hoặc không có phương án nào khác để chép.
	public static PaInstanceSource Pick(Form owner, List<PaInstanceSource> sources)
	{
		if (sources.Count == 0)
		{
			(owner ?? (Form)FormCore.MainForm)?.ShowInfoDialog("Chép phương án", "Chưa có phương án nào khác đã lưu trong máy để chép.", UIStyle.Blue);
			return null;
		}
		using GD_PhuongAn_ChepPhuongAn form = new GD_PhuongAn_ChepPhuongAn(sources);
		// BaseForm đã gán Owner = màn hình chính; ShowDialog(owner) đổi Owner rồi trả lại khi đóng bị WinForms báo vòng lặp Owner.
		return form.ShowDialog() == DialogResult.OK ? form.Selected : null;
	}
}
