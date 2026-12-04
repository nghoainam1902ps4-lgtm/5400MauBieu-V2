using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using Controls.Controls;
using Controls.Forms;
using Controls.Helpers;
using Models.PhuongAn;

namespace GD.PhuongAn;

// Hộp chọn mẫu phương án (xếp theo nhóm).
public class GD_PhuongAn_ChonMau : BaseForm
{
	private readonly Grid5491 _grid;

	public PaTemplateModel Selected { get; private set; }

	private GD_PhuongAn_ChonMau(List<PaTemplateModel> templates)
	{
		Text = "Chọn mẫu phương án";
		Size = new Size(DpiHelper.Scale(620), DpiHelper.Scale(460));
		StartPosition = FormStartPosition.CenterParent;
		MaximizeBox = false;
		Font = AppTheme.Fonts.Regular10;
		Padding = new Padding(DpiHelper.Scale(8), Padding.Top + DpiHelper.Scale(4), DpiHelper.Scale(8), DpiHelper.Scale(6));

		_grid = PaGridHelper.ListGrid();
		_grid.Columns.Add(PaGridHelper.ListColumn("Nhóm", 130));
		_grid.Columns.Add(PaGridHelper.ListColumn("Mẫu", 280, fill: true));
		_grid.Columns.Add(PaGridHelper.ListColumn("Mã", 130));
		foreach (PaTemplateModel template in templates.OrderBy(t => string.IsNullOrWhiteSpace(t.GroupName) ? "￿" : t.GroupName).ThenBy(t => t.Title))
		{
			int index = _grid.Rows.Add(string.IsNullOrWhiteSpace(template.GroupName) ? "Khác" : template.GroupName, template.Title, template.Code);
			_grid.Rows[index].Tag = template;
		}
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

		FlowLayoutPanel bottom = new FlowLayoutPanel { Dock = DockStyle.Bottom, Height = DpiHelper.Scale(46), FlowDirection = FlowDirection.RightToLeft, Padding = new Padding(0, DpiHelper.Scale(8), 0, 0) };
		Button_5491 cancel = PaGridHelper.Button("Huỷ", 90);
		cancel.Click += delegate { Close(); };
		Button_5491 ok = PaGridHelper.Button("Chọn", 90);
		ok.Click += delegate { Accept(); };
		bottom.Controls.Add(cancel);
		bottom.Controls.Add(ok);
		Controls.Add(_grid);
		Controls.Add(bottom);
		CancelButton = cancel;
		Shown += delegate { _grid.Focus(); };
	}

	private void Accept()
	{
		if (!(_grid.CurrentRow?.Tag is PaTemplateModel template))
		{
			return;
		}
		Selected = template;
		DialogResult = DialogResult.OK;
		Close();
	}

	public static PaTemplateModel Pick(List<PaTemplateModel> templates)
	{
		using GD_PhuongAn_ChonMau form = new GD_PhuongAn_ChonMau(templates);
		return form.ShowDialog() == DialogResult.OK ? form.Selected : null;
	}
}
