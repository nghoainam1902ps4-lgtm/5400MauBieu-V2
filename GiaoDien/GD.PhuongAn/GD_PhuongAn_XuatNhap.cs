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

// Xuất một / nhiều mẫu phương án ra file .pamau và nhập mẫu từ file đó ở máy khác (thành mẫu riêng của máy nhập).
internal static class GD_PhuongAn_XuatNhap
{
	// Hộp chọn mẫu: lưới có cột «Chọn», nút gạt «Chọn tất cả» và số đã chọn.
	private sealed class CheckList
	{
		public readonly PaDialog Form;

		public readonly Grid5491 Grid;

		public readonly Panel Bottom;

		public readonly FlowLayoutPanel Buttons;

		private readonly DataGridViewCheckBoxColumn _check;

		private readonly Btn_Switch _all;

		private readonly Label _count;

		private bool _syncing;

		public event Action Changed;

		public CheckList(string title, int width, int height)
		{
			Form = new PaDialog(title, width, height);
			Grid = PaGridHelper.ListGrid();
			Grid.ReadOnly = false;
			_check = new DataGridViewCheckBoxColumn { HeaderText = "Chọn", Width = DpiHelper.Scale(60), SortMode = DataGridViewColumnSortMode.NotSortable };
			Grid.Columns.Add(_check);
			Bottom = new Panel { Dock = DockStyle.Bottom, Height = DpiHelper.Scale(46), Padding = new Padding(0, DpiHelper.Scale(8), 0, 0) };
			Buttons = new FlowLayoutPanel { Dock = DockStyle.Right, AutoSize = true, AutoSizeMode = AutoSizeMode.GrowAndShrink, FlowDirection = FlowDirection.RightToLeft, WrapContents = false };
			_all = new Btn_Switch { Label = "Chọn tất cả", Width = DpiHelper.Scale(150), Height = DpiHelper.Scale(26), Location = new Point(0, DpiHelper.Scale(12)) };
			_count = PaGridHelper.Label(string.Empty, Color.DimGray);
			_count.Location = new Point(DpiHelper.Scale(170), DpiHelper.Scale(15));
			Bottom.Controls.Add(Buttons);
			Bottom.Controls.Add(_all);
			Bottom.Controls.Add(_count);
			_all.CheckedChanged += delegate
			{
				if (_syncing)
				{
					return;
				}
				bool value = _all.Checked;
				Grid.EndEdit();
				_syncing = true;
				foreach (DataGridViewRow row in Grid.Rows)
				{
					row.Cells[_check.Index].Value = value;
				}
				_syncing = false;
				UpdateCount();
			};
			// Bấm ô «Chọn» đổi ngay; bấm vào chỗ khác của dòng cũng bật / tắt dòng đó.
			Grid.CurrentCellDirtyStateChanged += delegate
			{
				if (Grid.IsCurrentCellDirty)
				{
					Grid.CommitEdit(DataGridViewDataErrorContexts.Commit);
				}
			};
			Grid.CellValueChanged += (s, e) =>
			{
				if (e.RowIndex >= 0 && e.ColumnIndex == _check.Index && !_syncing)
				{
					UpdateCount();
				}
			};
			Grid.CellClick += (s, e) =>
			{
				if (e.RowIndex >= 0 && e.ColumnIndex != _check.Index)
				{
					DataGridViewRow row = Grid.Rows[e.RowIndex];
					row.Cells[_check.Index].Value = !IsChecked(row);
				}
			};
		}

		public bool IsChecked(DataGridViewRow row) => Equals(row.Cells[_check.Index].Value, true);

		public List<T> CheckedTags<T>() where T : class
		{
			Grid.EndEdit();
			return Grid.Rows.Cast<DataGridViewRow>().Where(IsChecked).Select(r => r.Tag as T).Where(t => t != null).ToList();
		}

		public DataGridViewRow NewRow(object tag, bool check, params object[] values)
		{
			DataGridViewRow row = new DataGridViewRow { Tag = tag };
			row.CreateCells(Grid, new object[] { check }.Concat(values).ToArray());
			return row;
		}

		public void UpdateCount()
		{
			int n = Grid.Rows.Cast<DataGridViewRow>().Count(IsChecked);
			_count.Text = "Đã chọn " + n + " / " + Grid.Rows.Count + " mẫu.";
			_syncing = true;
			_all.Checked = n > 0 && n == Grid.Rows.Count;
			_syncing = false;
			Changed?.Invoke();
		}
	}

	private static string Origin(PaTemplateModel template) => template.IsSynced ? "Nhận đồng bộ" : "Máy này";

	// Chọn mẫu (đánh dấu sẵn mẫu đang chọn ở danh sách) rồi lưu ra file .pamau.
	public static void Export(BaseForm owner, IPhuongAnBusiness business, UserModel user, IList<PaTemplateModel> templates, Guid? currentId)
	{
		if (templates.Count == 0)
		{
			owner.ShowWarningDialog(owner.Text, "Chưa có mẫu nào để xuất.", UIStyle.Orange, false, 0);
			return;
		}
		CheckList list = new CheckList("Xuất mẫu phương án / dự án ra file", 860, 540);
		using PaDialog form = list.Form;
		list.Grid.Columns.Add(PaGridHelper.ListColumn("Nhóm", 160));
		list.Grid.Columns.Add(PaGridHelper.ListColumn("Tên mẫu", 300, fill: true));
		list.Grid.Columns.Add(PaGridHelper.ListColumn("Mã", 140));
		list.Grid.Columns.Add(PaGridHelper.ListColumn("Nguồn", 120));
		list.Grid.Rows.AddRange(templates.Select(t => list.NewRow(t, t.Id == currentId, t.GroupName, t.Title, t.Code, Origin(t))).ToArray());
		Button_5491 cancel = PaGridHelper.Button("Đóng", 90);
		cancel.DialogResult = DialogResult.Cancel;
		Button_5491 ok = PaGridHelper.Button("Xuất file", 120, ButtonType.Upload);
		list.Buttons.Controls.Add(cancel);
		list.Buttons.Controls.Add(ok);
		list.Changed += delegate { ok.Enabled = list.CheckedTags<PaTemplateModel>().Count > 0; };
		list.UpdateCount();
		ok.Click += delegate
		{
			List<PaTemplateModel> chosen = list.CheckedTags<PaTemplateModel>();
			string name = chosen.Count == 1 ? chosen[0].Title : "Mẫu phương án (" + chosen.Count + " mẫu)";
			using SaveFileDialog dialog = new SaveFileDialog
			{
				Title = "Lưu file mẫu phương án / dự án",
				Filter = PaTemplateFile.FileFilter,
				DefaultExt = PaTemplateFile.Extension,
				AddExtension = true,
				FileName = SafeFileName(name) + PaTemplateFile.Extension
			};
			if (dialog.ShowDialog(form) != DialogResult.OK)
			{
				return;
			}
			try
			{
				Cursor.Current = Cursors.WaitCursor;
				PaTemplateFile file = business.ExportTemplates(user, chosen.Select(t => t.Id));
				File.WriteAllBytes(dialog.FileName, file.ToBytes());
			}
			catch (Exception ex) when (!(ex is OutOfMemoryException))
			{
				form.ShowWarningDialog(form.Text, "Không ghi được file.\r\n" + ex.Message, UIStyle.Orange, false, 0);
				return;
			}
			finally
			{
				Cursor.Current = Cursors.Default;
			}
			form.DialogResult = DialogResult.OK;
		};
		form.Controls.Add(list.Grid);
		form.Controls.Add(list.Bottom);
		form.CancelButton = cancel;
		if (form.ShowDialog(owner) == DialogResult.OK)
		{
			owner.ShowSuccessTip("Đã xuất mẫu ra file.");
		}
	}

	private static string SafeFileName(string name)
	{
		char[] invalid = Path.GetInvalidFileNameChars();
		string safe = new string((name ?? string.Empty).Select(c => invalid.Contains(c) ? '_' : c).ToArray()).Trim();
		return safe.Length == 0 ? "Mau phuong an" : safe;
	}

	// Chọn file .pamau, chọn mẫu cần nhập và cách xử lý mẫu trùng; trả Id các mẫu đã nhập (rỗng nếu không nhập gì).
	public static List<Guid> Import(BaseForm owner, IPhuongAnBusiness business, UserModel user)
	{
		List<Guid> none = new List<Guid>();
		using OpenFileDialog open = new OpenFileDialog { Title = "Chọn file mẫu phương án / dự án", Filter = PaTemplateFile.FileFilter };
		if (open.ShowDialog(owner) != DialogResult.OK)
		{
			return none;
		}
		PaTemplateFile file;
		try
		{
			file = PaTemplateFile.FromBytes(File.ReadAllBytes(open.FileName));
		}
		catch (Exception ex) when (!(ex is OutOfMemoryException))
		{
			owner.ShowWarningDialog(owner.Text, "Không đọc được file mẫu.\r\n" + ex.Message, UIStyle.Orange, false, 0);
			return none;
		}
		List<PaTemplateFileItem> items = file.Templates.Where(t => PaSheet.IsSheet(t.Definition)).ToList();
		if (items.Count == 0)
		{
			owner.ShowWarningDialog(owner.Text, "File không có mẫu bảng tính nào để nhập.", UIStyle.Orange, false, 0);
			return none;
		}
		List<PaTemplateModel> existing = business.GetTemplates(user, includeHidden: true);

		CheckList list = new CheckList("Nhập mẫu phương án / dự án từ file", 900, 580);
		using PaDialog form = list.Form;
		list.Grid.Columns.Add(PaGridHelper.ListColumn("Nhóm", 150));
		list.Grid.Columns.Add(PaGridHelper.ListColumn("Tên mẫu", 220, fill: true));
		list.Grid.Columns.Add(PaGridHelper.ListColumn("Mã", 120));
		list.Grid.Columns.Add(PaGridHelper.ListColumn("Ở máy này", 320));
		bool anyDuplicate = false;
		List<DataGridViewRow> rows = new List<DataGridViewRow>();
		foreach (PaTemplateFileItem item in items)
		{
			PaTemplateModel match = PaTemplateFile.FindMatch(existing, item);
			DataGridViewRow row = list.NewRow(item, true, item.GroupName, item.Title, item.Code, match == null ? "Chưa có (thêm mới)" : "Trùng «" + match.Title + "» (" + Origin(match) + ")");
			if (match != null)
			{
				anyDuplicate = true;
				DataGridViewCellStyle style = row.Cells[row.Cells.Count - 1].Style;
				style.ForeColor = style.SelectionForeColor = Color.FromArgb(196, 89, 17);
			}
			rows.Add(row);
		}
		list.Grid.Rows.AddRange(rows.ToArray());

		// Cách xử lý mẫu trùng (cùng gốc hoặc cùng mã với mẫu đang có).
		Panel duplicate = new Panel { Dock = DockStyle.Bottom, Height = DpiHelper.Scale(66), Visible = anyDuplicate, Padding = new Padding(0, DpiHelper.Scale(6), 0, 0) };
		Label caption = PaGridHelper.Label("Mẫu trùng:");
		caption.Location = new Point(0, DpiHelper.Scale(12));
		UIRadioButton addNew = Radio("Thêm thành mẫu mới (tự đổi mã)", 100, 230);
		UIRadioButton overwrite = Radio("Ghi đè lên mẫu đang có", 340, 210);
		UIRadioButton skip = Radio("Bỏ qua", 560, 100);
		addNew.Checked = true;
		Label note = PaGridHelper.Label("Ghi đè: giữ mã và ẩn / hiện của mẫu đang có. Mẫu «Nhận đồng bộ» bị ghi đè sẽ trở lại bản của người gửi ở lần nhận đồng bộ sau.", Color.DimGray);
		note.Font = AppTheme.Fonts.Regular9;
		note.Location = new Point(0, DpiHelper.Scale(42));
		duplicate.Controls.AddRange(new Control[] { caption, addNew, overwrite, skip, note });

		Button_5491 cancel = PaGridHelper.Button("Đóng", 90);
		cancel.DialogResult = DialogResult.Cancel;
		Button_5491 ok = PaGridHelper.Button("Nhập", 110, ButtonType.Download);
		ok.DialogResult = DialogResult.OK;
		list.Buttons.Controls.Add(cancel);
		list.Buttons.Controls.Add(ok);
		list.Changed += delegate { ok.Enabled = list.CheckedTags<PaTemplateFileItem>().Count > 0; };
		list.UpdateCount();
		form.Controls.Add(list.Grid);
		form.Controls.Add(duplicate);
		form.Controls.Add(list.Bottom);
		form.CancelButton = cancel;
		if (form.ShowDialog(owner) != DialogResult.OK)
		{
			return none;
		}
		PaImportDuplicate mode = overwrite.Checked ? PaImportDuplicate.Overwrite : skip.Checked ? PaImportDuplicate.Skip : PaImportDuplicate.AddNew;
		PaImportReport report;
		try
		{
			Cursor.Current = Cursors.WaitCursor;
			report = business.ImportTemplates(user, list.CheckedTags<PaTemplateFileItem>(), mode);
		}
		finally
		{
			Cursor.Current = Cursors.Default;
		}
		int done = report.Added + report.Overwritten;
		if (report.Errors.Count > 0)
		{
			owner.ShowWarningDialog(owner.Text, (done > 0 ? "Đã nhập " + done + " mẫu. " : string.Empty) + "Không nhập được:\r\n" + string.Join("\r\n", report.Errors.Take(5).ToArray()), UIStyle.Orange, false, 0);
		}
		else if (report.UnassignedTemplates > 0)
		{
			owner.ShowWarningDialog(owner.Text, "Đã nhập " + done + " mẫu.\r\n" + report.UnassignedTemplates + " mẫu được gán cho loại hồ sơ chưa có ở máy này nên chưa hiện ở hồ sơ nào: mở mẫu, bấm «Loại hồ sơ» để chọn lại.", UIStyle.Orange, false, 0);
		}
		else if (done > 0)
		{
			owner.ShowSuccessTip("Đã nhập " + done + " mẫu.");
		}
		else
		{
			owner.ShowSuccessTip("Không nhập mẫu nào (bỏ qua mẫu trùng).");
		}
		return report.ImportedIds;
	}

	private static UIRadioButton Radio(string text, int x, int width)
	{
		return new UIRadioButton
		{
			Text = text,
			Font = AppTheme.Fonts.Regular10,
			Cursor = Cursors.Hand,
			MinimumSize = new Size(1, 1),
			GroupIndex = 1,
			Bounds = new Rectangle(DpiHelper.Scale(x), DpiHelper.Scale(8), DpiHelper.Scale(width), DpiHelper.Scale(28))
		};
	}
}
