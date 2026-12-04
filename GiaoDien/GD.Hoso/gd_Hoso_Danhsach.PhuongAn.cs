using System;
using System.Collections;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using Controls.Controls;
using Controls.Forms;
using GD.PhuongAn;
using Models.Enums;
using Models.Helpers;
using Models.Interfaces.Core;
using Models.Interfaces.PhuongAn;
using Models.Models.Profile;
using Models.PhuongAn;
using Ninject;
using Ninject.Parameters;
using Sunny.UI;

namespace GD.Hoso;

// Phương án / Dự án cho từng tab của danh sách (vd mỗi tab một hợp đồng tín dụng): theo quy ước của danh sách,
// lập cho tab đang bật «Chọn»; phương án lưu riêng theo tab (AssetId) của khách hàng, số liệu điền vào dòng cùng tên của tab.
public partial class gd_Hoso_Danhsach
{
	private IPhuongAnBusiness _phuongAnBusiness;

	private Button_5491 _btPhuongAn;

	private IPhuongAnBusiness PhuongAnBusiness => _phuongAnBusiness ?? (_phuongAnBusiness = MauBieuIoc.Kernel.Get<IPhuongAnBusiness>(new IParameter[0]));

	// Mã khách hàng hiện tại của hồ sơ (hồ sơ mới lưu xong ở màn hình chính thì có mã ngay, không phải mở lại danh sách).
	public Func<Guid?> ClientIdProvider { get; set; }

	// Tên hồ sơ / khách hàng để hiện trên tiêu đề phương án.
	public Func<string> ClientTitleProvider { get; set; }

	private Guid? CurrentClientId
	{
		get
		{
			Guid? id = ClientIdProvider?.Invoke() ?? _clientInfo?.ClientId;
			return id.HasValue && id.Value != Guid.Empty ? id : null;
		}
	}

	private static Btn_Switch ChooseSwitch(TabPage tab)
	{
		return tab.Controls["topPanel"]?.Controls["cbChoose"] as Btn_Switch;
	}

	private static Grid5491 TabGrid(TabPage tab)
	{
		return tab.Controls["mainPanel"]?.Controls["dataGridView"] as Grid5491;
	}

	// Nút hiện khi loại hồ sơ có mẫu phương án dùng được, hoặc tab của khách hàng đã có phương án.
	private void AddPhuongAnButton()
	{
		if (_btPhuongAn != null)
		{
			return;
		}
		try
		{
			bool show = PhuongAnBusiness.GetTemplatesForFolder(FormCore.User, _templateId).Count > 0;
			Guid? clientId = CurrentClientId;
			if (!show && clientId.HasValue)
			{
				show = _tabControl.TabPages.Cast<TabPage>().Any(t => t.Tag is Guid id && id != Guid.Empty && PhuongAnBusiness.GetInstances(FormCore.User, clientId.Value, id).Count > 0);
			}
			if (!show)
			{
				return;
			}
		}
		catch (Exception ex)
		{
			ApcLog.Logger?.Error(ex);
			return;
		}
		// Cùng hàng, cùng kiểu với các nút Thêm mới, Excel, ... của danh sách (Button_5491, font 11.25), đứng ngay trước «Xóa».
		_btPhuongAn = new Button_5491
		{
			Name = "_btPhuongAn",
			ButtonType = ButtonType.Description,
			Text = "Phương án",
			Cursor = Cursors.Hand
		};
		_btPhuongAn.Font = _btSave.Font;
		int width = TextRenderer.MeasureText(_btPhuongAn.Text, _btPhuongAn.Font).Width + _btSave.Height + _btSave.Height / 3;
		_btPhuongAn.Size = new Size(width, _btDelTab.Height);
		_btPhuongAn.Margin = _btDelTab.Margin;
		toolTipMain.SetToolTip(_btPhuongAn, "Phương án / dự án (bảng tính) cho tab đang bật «Chọn»; số liệu điền vào dòng cùng Tên dữ liệu của tab đó");
		_btPhuongAn.Click += btPhuongAn_Click;
		// Cửa sổ hẹp không đủ chỗ cho cả hàng nút thì nới rộng thêm cho vừa nút mới (không để nút rớt xuống dòng dưới).
		int need = flowLayoutPanel1.Padding.Horizontal + width + _btPhuongAn.Margin.Horizontal
			+ flowLayoutPanel1.Controls.Cast<Control>().Sum(c => c.Width + c.Margin.Horizontal);
		int room = _btSave.Left - flowLayoutPanel1.Left - Math.Max(4, _btSave.Height / 6);
		if (need > room && WindowState == FormWindowState.Normal)
		{
			Width += need - room;
			room = _btSave.Left - flowLayoutPanel1.Left - Math.Max(4, _btSave.Height / 6);
		}
		flowLayoutPanel1.Width = Math.Max(flowLayoutPanel1.Width, room);
		flowLayoutPanel1.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
		flowLayoutPanel1.Controls.Add(_btPhuongAn);
		flowLayoutPanel1.Controls.SetChildIndex(_btPhuongAn, flowLayoutPanel1.Controls.GetChildIndex(_btDelTab));
	}

	// Tab nhận phương án: tab đang xem nếu đã bật «Chọn»; không thì tab duy nhất đang bật «Chọn».
	private TabPage PhuongAnTargetTab(out string problem)
	{
		problem = null;
		List<TabPage> chosen = _tabControl.TabPages.Cast<TabPage>().Where(t => ChooseSwitch(t)?.Checked == true).ToList();
		TabPage current = _tabControl.SelectedTab;
		if (current != null && chosen.Contains(current))
		{
			return current;
		}
		if (chosen.Count == 1)
		{
			return chosen[0];
		}
		if (_tabControl.TabCount == 0)
		{
			problem = "Danh sách chưa có tab nào. Bấm «Thêm» để thêm tab, bật «Chọn» rồi mới lập phương án / dự án.";
		}
		else if (chosen.Count == 0)
		{
			problem = "Chưa có tab nào bật «Chọn».\r\nBật «Chọn» ở tab cần lập phương án / dự án rồi bấm lại.";
		}
		else
		{
			problem = "Tab đang xem «" + current?.Text.Trim() + "» chưa bật «Chọn», mà có " + chosen.Count + " tab đang bật «Chọn».\r\nMở đúng tab (đã bật «Chọn») cần lập phương án / dự án rồi bấm lại.";
		}
		return null;
	}

	// Tên dữ liệu nhập tay của danh sách (không công thức): dùng để đặt tên ô trong bảng tính phương án.
	private IList<string> PhuongAnDataNames()
	{
		return _assetTable.Properties.Where(p => p.DataType != DataType.Note && string.IsNullOrEmpty(p.Formula) && !string.IsNullOrWhiteSpace(p.Key)).Select(p => p.Key.Trim()).Distinct(StringComparer.OrdinalIgnoreCase).ToList();
	}

	private void btPhuongAn_Click(object sender, EventArgs e)
	{
		Guid? clientId = CurrentClientId;
		if (!clientId.HasValue)
		{
			this.ShowWarningDialog(Text, "Hồ sơ chưa được lưu.\r\nBấm «Lưu dữ liệu» ở màn hình hồ sơ trước, rồi bấm lại «Phương án / Dự án».", UIStyle.Orange, false, 0);
			return;
		}
		TabPage tab = PhuongAnTargetTab(out string problem);
		if (tab == null)
		{
			this.ShowWarningDialog(Text, problem, UIStyle.Orange, false, 0);
			return;
		}
		_tabControl.SelectedTab = tab;
		TabGrid(tab)?.EndEdit();
		// Tab mới chưa lưu: cấp mã ngay để phương án gắn đúng tab; hồ sơ lưu tab với chính mã này.
		if (!(tab.Tag is Guid assetId) || assetId == Guid.Empty)
		{
			assetId = Guid.NewGuid();
			tab.Tag = assetId;
		}
		string clientTitle = ClientTitleProvider?.Invoke();
		if (string.IsNullOrWhiteSpace(clientTitle))
		{
			clientTitle = _clientInfo?.Title;
		}
		Dictionary<string, string> outputs;
		try
		{
			outputs = PaLauncher.Open(PhuongAnBusiness, FormCore.User, clientId.Value, _templateId, clientTitle, assetId, tab.Text.Trim(), PhuongAnDataNames);
		}
		catch (Exception ex)
		{
			ApcLog.Logger?.Error(ex);
			this.ShowErrorDialog(Text, "Không mở được phương án / dự án.\r\n" + ex.Message, UIStyle.Red, false, 0);
			return;
		}
		if (outputs != null && !tab.IsDisposed)
		{
			PushPhuongAnOutputs(tab, outputs);
		}
	}

	// Ô đặt tên của phương án điền vào dòng cùng Tên dữ liệu của tab (dòng nhập tay, không công thức),
	// rồi ghi tab vào hồ sơ như bấm «Xong» (vẫn phải «Lưu dữ liệu» ở màn hình hồ sơ để ghi vào máy).
	private void PushPhuongAnOutputs(TabPage tab, Dictionary<string, string> outputs)
	{
		Grid5491 grid = TabGrid(tab);
		if (grid == null)
		{
			return;
		}
		grid.EndEdit();
		int pushed = 0;
		foreach (DataGridViewRow row in (IEnumerable)grid.Rows)
		{
			if (!(row.Tag is ProfileTemplateTableRowModel property) || property.DataType == DataType.Note || !string.IsNullOrEmpty(property.Formula))
			{
				continue;
			}
			DataGridViewCell cell = row.Cells["_col_Value"];
			if (cell.ReadOnly || cell is DataGridViewComboBoxCell)
			{
				continue;
			}
			string name = (row.Cells["_col_Name"].Value as string)?.Trim();
			if (string.IsNullOrEmpty(name) || !outputs.TryGetValue(name, out string value))
			{
				continue;
			}
			if (!Equals(cell.Value as string ?? string.Empty, value ?? string.Empty))
			{
				cell.Value = value;
				pushed++;
			}
		}
		if (pushed > 0)
		{
			grid.ExcuteMethods(null);
			RefreshGridData(grid);
		}
		// Ghi tab (kèm mã tab của phương án) vào hồ sơ: đóng danh sách không bấm «Xong» cũng không mất liên kết.
		_hasChange = true;
		UpdateClientAssetCategoryFromTab(_currentAssetCategory);
		UpdateClientAssetCategoryHandler?.Invoke(_currentAssetCategory, true);
		_hasChange = false;
		// Chỉ báo ngắn gọn là đã lưu (không liệt kê từng ô điền / chưa khớp).
		this.ShowSuccessTip("Đã lưu phương án / dự án.");
	}
}
