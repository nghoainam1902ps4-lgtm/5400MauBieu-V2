using System;
using System.Drawing;
using System.Windows.Forms;
using Controls.Helpers;
using Sunny.UI;

namespace Controls.Forms;

/// <summary>
/// Hộp thoại 3 lựa chọn Có / Không / Hủy theo giao diện SunnyUI (SunnyUI 3.8.2 chỉ có hộp thoại 2 nút).
/// Bố cục, màu sắc mô phỏng hộp thoại ShowAskDialog của SunnyUI để các hộp thoại trong app đồng nhất.
/// Kết quả: DialogResult.Yes / No / Cancel (đóng bằng Esc hoặc nút X cũng là Cancel).
/// </summary>
public sealed class UIYesNoCancelForm : UIForm
{
	private readonly UILabel _lbMessage;
	private readonly UIButton _btYes;
	private readonly UIButton _btNo;
	private readonly UIButton _btCancel;

	private UIYesNoCancelForm(string title, string message, UIStyle style)
	{
		SuspendLayout();
		AutoScaleMode = AutoScaleMode.None; // đã tự scale bằng DpiHelper bên dưới
		// Toạ độ thiết kế ở 96 DPI (giống UIMessageForm của SunnyUI: 450 x 270), đổi sang DPI màn hình.
		ClientSize = DpiHelper.Scale(450, 270);
		TitleHeight = DpiHelper.Scale(35);
		MaximizeBox = false;
		MinimizeBox = false;
		ShowIcon = false;
		ShowInTaskbar = false;
		EscClose = true;
		Text = title;

		_lbMessage = new UILabel
		{
			AutoSize = false,
			Text = message,
			TextAlign = ContentAlignment.MiddleCenter,
			Font = AppTheme.Fonts.Regular12,
			Location = DpiHelper.ScalePoint(14, 50),
			Size = DpiHelper.Scale(422, 158),
			Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right,
		};

		_btYes = CreateButton("Có", DialogResult.Yes);
		_btNo = CreateButton("Không", DialogResult.No);
		_btCancel = CreateButton("Hủy", DialogResult.Cancel);

		Controls.Add(_lbMessage);
		Controls.Add(_btYes);
		Controls.Add(_btNo);
		Controls.Add(_btCancel);
		LayoutButtons();
		Style = style;
		ResumeLayout(false);
		Shown += (s, e) => _btYes.Focus();
	}

	private UIButton CreateButton(string text, DialogResult result)
	{
		var button = new UIButton
		{
			Text = text,
			Font = AppTheme.Fonts.Regular12,
			Cursor = Cursors.Hand,
			Height = DpiHelper.Scale(48),
			Radius = 0,
			ShowFocusColor = true,
		};
		button.Click += (s, e) =>
		{
			DialogResult = result;
			Close();
		};
		return button;
	}

	// 3 nút chia đều chiều ngang ở đáy form, viền chồng lên nhau 1px như UIMessageForm.
	private void LayoutButtons()
	{
		if (_btYes == null)
		{
			return;
		}
		int top = ClientSize.Height - _btYes.Height - 2;
		int width = (ClientSize.Width - 4) / 3;
		_btYes.SetBounds(2, top, width + 1, _btYes.Height);
		_btNo.SetBounds(_btYes.Right - 1, top, width + 1, _btNo.Height);
		_btCancel.SetBounds(_btNo.Right - 1, top, ClientSize.Width - 2 - (_btNo.Right - 1), _btCancel.Height);
	}

	protected override void OnSizeChanged(EventArgs e)
	{
		base.OnSizeChanged(e);
		LayoutButtons();
	}

	protected override void DoEnter()
	{
		base.DoEnter();
		(ActiveControl as UIButton)?.PerformClick();
	}

	public override void SetStyleColor(UIBaseStyle uiColor)
	{
		base.SetStyleColor(uiColor);
		foreach (UIButton button in new[] { _btYes, _btNo, _btCancel })
		{
			if (button == null)
			{
				continue;
			}
			button.SetStyleColor(uiColor);
			button.FillColor = BackColor;
			button.RectColor = Color.FromArgb(36, uiColor.ButtonRectColor);
			button.ForeColor = uiColor.LabelForeColor;
		}
		if (_lbMessage != null)
		{
			_lbMessage.ForeColor = uiColor.LabelForeColor;
		}
	}

	/// <summary>Hiển thị hộp thoại Có / Không / Hủy, căn giữa form gọi (hoặc giữa màn hình).</summary>
	public static DialogResult Show(Form owner, string title, string message, UIStyle style = UIStyle.Orange)
	{
		using var form = new UIYesNoCancelForm(title, message, style);
		Form parent = owner == null ? null : (owner.TopLevel ? owner : owner.ParentForm);
		form.StartPosition = FormStartPosition.Manual;
		Rectangle area = parent != null && parent.Visible && parent.WindowState != FormWindowState.Minimized
			? parent.Bounds
			: Screen.FromPoint(Cursor.Position).WorkingArea;
		form.Location = new Point(area.Left + (area.Width - form.Width) / 2, area.Top + (area.Height - form.Height) / 2);
		form.TopMost = true;
		DialogResult result = parent != null ? form.ShowDialog(parent) : form.ShowDialog();
		return result == DialogResult.Yes || result == DialogResult.No ? result : DialogResult.Cancel;
	}
}
