using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using Controls.Controls;
using Controls.Forms;
using Controls.Helpers;
using Models.Interfaces.Core;
using Models.Interfaces.PhuongAn;
using Models.Models.Core;
using Models.PhuongAn;
using Sunny.UI;

namespace GD.PhuongAn;

public enum PaInstanceChoice
{
	Cancel,
	Open,
	New,
	Copy
}

// Khách hàng đã có phương án: chọn mở một phương án có sẵn, hoặc lập phương án mới
// (một khách hàng có thể có nhiều hồ sơ / khoản vay, mỗi hồ sơ một phương án).
public class GD_PhuongAn_ChonPhuongAn : BaseForm
{
	private readonly IPhuongAnBusiness _business;

	private readonly UserModel _user;

	private readonly Grid5491 _grid;

	public PaInstanceModel Selected { get; private set; }

	public PaInstanceChoice Choice { get; private set; }

	private GD_PhuongAn_ChonPhuongAn(IPhuongAnBusiness business, UserModel user, List<PaInstanceModel> instances, string clientTitle)
	{
		_business = business;
		_user = user;
		Text = "Phương án / Dự án" + (string.IsNullOrWhiteSpace(clientTitle) ? string.Empty : " - " + clientTitle);
		Size = new Size(DpiHelper.Scale(900), DpiHelper.Scale(460));
		MinimumSize = new Size(DpiHelper.Scale(760), DpiHelper.Scale(360));
		StartPosition = FormStartPosition.CenterParent;
		MaximizeBox = false;
		Font = AppTheme.Fonts.Regular10;
		Padding = new Padding(DpiHelper.Scale(8), Padding.Top + DpiHelper.Scale(2), DpiHelper.Scale(8), DpiHelper.Scale(6));
		Label hint = PaGridHelper.Label("Đã có " + instances.Count + " phương án. Chọn phương án để mở, lập phương án mới cho hồ sơ / khoản vay khác, hoặc chép phương án của khách hàng khác.\r\nIn Word dùng phương án lưu gần nhất (cột «Dùng cho Word»).");
		hint.AutoSize = false;
		hint.Dock = DockStyle.Top;
		hint.Height = DpiHelper.Scale(46);

		_grid = PaGridHelper.ListGrid();
		_grid.Columns.Add(PaGridHelper.ListColumn("Tên phương án", 280, fill: true));
		_grid.Columns.Add(PaGridHelper.ListColumn("Mẫu", 190));
		_grid.Columns.Add(PaGridHelper.ListColumn("Cập nhật", 140));
		DataGridViewTextBoxColumn word = PaGridHelper.ListColumn("Dùng cho Word", 120);
		word.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
		_grid.Columns.Add(word);
		Fill(instances);
		_grid.CellDoubleClick += (s, e) =>
		{
			if (e.RowIndex >= 0)
			{
				Open();
			}
		};
		_grid.KeyDown += (s, e) =>
		{
			if (e.KeyCode == Keys.Enter)
			{
				e.Handled = true;
				Open();
			}
		};

		// Như hộp tìm kiếm của app: nút thao tác bên trái, Chọn / Đóng bên phải.
		Panel bottom = new Panel { Dock = DockStyle.Bottom, Height = DpiHelper.Scale(46), Padding = new Padding(0, DpiHelper.Scale(8), 0, 0) };
		FlowLayoutPanel left = new FlowLayoutPanel { Dock = DockStyle.Fill, FlowDirection = FlowDirection.LeftToRight, WrapContents = false };
		FlowLayoutPanel right = new FlowLayoutPanel { Dock = DockStyle.Right, Width = DpiHelper.Scale(200), FlowDirection = FlowDirection.RightToLeft, WrapContents = false };
		Button_5491 cancel = PaGridHelper.Button("Huỷ", 85);
		cancel.Click += delegate { Close(); };
		Button_5491 open = PaGridHelper.Button("Mở", 85);
		open.Click += delegate { Open(); };
		Button_5491 create = PaGridHelper.Button("Lập phương án mới…", 200);
		create.Click += delegate { Finish(PaInstanceChoice.New, null); };
		Button_5491 copy = PaGridHelper.Button("Chép từ khách hàng khác…", 240);
		copy.Click += delegate { Finish(PaInstanceChoice.Copy, null); };
		Button_5491 delete = PaGridHelper.Button("Xoá", 80);
		delete.Click += delegate { Delete(); };
		right.Controls.Add(cancel);
		right.Controls.Add(open);
		left.Controls.Add(create);
		left.Controls.Add(copy);
		left.Controls.Add(delete);
		bottom.Controls.Add(left);
		bottom.Controls.Add(right);
		Controls.Add(_grid);
		Controls.Add(hint);
		Controls.Add(bottom);
		CancelButton = cancel;
		Shown += delegate { _grid.Focus(); };
	}

	private void Fill(List<PaInstanceModel> instances)
	{
		_grid.Rows.Clear();
		foreach (PaInstanceModel instance in instances.OrderByDescending(i => i.IsActive).ThenByDescending(i => i.UpdatedTime ?? i.CreatedTime))
		{
			DateTime changed = instance.UpdatedTime ?? instance.CreatedTime;
			int index = _grid.Rows.Add(
				string.IsNullOrWhiteSpace(instance.Title) ? "(chưa đặt tên)" : instance.Title,
				instance.TemplateTitle ?? "(mẫu đã xoá)",
				changed.ToString("dd/MM/yyyy HH:mm"),
				instance.IsActive ? "✓" : string.Empty);
			_grid.Rows[index].Tag = instance;
		}
	}

	private PaInstanceModel Current => _grid.CurrentRow?.Tag as PaInstanceModel;

	private void Open()
	{
		if (Current != null)
		{
			Finish(PaInstanceChoice.Open, Current);
		}
	}

	private void Finish(PaInstanceChoice choice, PaInstanceModel selected)
	{
		Choice = choice;
		Selected = selected;
		DialogResult = DialogResult.OK;
		Close();
	}

	private void Delete()
	{
		PaInstanceModel instance = Current;
		if (instance == null)
		{
			return;
		}
		if (!this.ShowAskDialog("Xoá phương án", "Xoá phương án «" + instance.Title + "»?\r\nBảng tính và số liệu của phương án này sẽ mất, không lấy lại được.", UIStyle.Red, false, UIMessageDialogButtons.Cancel))
		{
			return;
		}
		ResponseModel response = _business.DeleteInstance(_user, instance.Id);
		if (!response.IsSuccess)
		{
			this.ShowWarningDialog("Xoá phương án", response.Message ?? "Không xoá được phương án.", UIStyle.Orange, false, 0);
			return;
		}
		// Đọc lại danh sách: xoá phương án đang «Dùng cho Word» thì dấu ✓ chuyển sang phương án sửa gần nhất còn lại.
		List<PaInstanceModel> remaining = null;
		try
		{
			remaining = _business.GetInstances(_user, instance.ClientId, instance.AssetId);
		}
		catch (Exception ex)
		{
			ApcLog.Logger?.Error(ex);
		}
		if (remaining != null)
		{
			Fill(remaining);
		}
		else
		{
			_grid.Rows.Remove(_grid.CurrentRow);
		}
		if (_grid.Rows.Count == 0)
		{
			// Không còn phương án nào: lập mới luôn.
			Finish(PaInstanceChoice.New, null);
			return;
		}
		_grid.CurrentCell = _grid.Rows[0].Cells[0];
	}

	public static PaInstanceChoice Ask(IPhuongAnBusiness business, UserModel user, List<PaInstanceModel> instances, string clientTitle, out PaInstanceModel selected)
	{
		using GD_PhuongAn_ChonPhuongAn form = new GD_PhuongAn_ChonPhuongAn(business, user, instances, clientTitle);
		bool ok = form.ShowDialog() == DialogResult.OK;
		selected = ok ? form.Selected : null;
		return ok ? form.Choice : PaInstanceChoice.Cancel;
	}
}
