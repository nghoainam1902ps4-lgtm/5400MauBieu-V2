using System;
using System.Configuration;
using System.Drawing;
using System.Runtime.InteropServices;
using Sunny.UI;

namespace Controls.Helpers;

/// <summary>
/// Hỗ trợ màn hình có tỉ lệ phóng to (125%, 150%...).
///
/// - Bật/tắt bằng khoá "DpiAware" trong app.config (mặc định bật). Tắt => app chạy như cũ,
///   Windows tự phóng to cả cửa sổ như một ảnh (chữ hơi mờ).
/// - Khi bật, WinForms tự scale các control khai báo trong InitializeComponent (form phải đặt
///   AutoScaleMode = Dpi TRƯỚC rồi mới đặt AutoScaleDimensions = 96, xem FormCore); còn control
///   dựng bằng code lúc chạy với toạ độ pixel cố định phải đi qua Scale(...) ở đây.
/// - Ở màn hình 100% (96 DPI) Factor = 1 nên Scale(x) == x: không thay đổi gì.
/// </summary>
public static class DpiHelper
{
	public const float DesignDpi = 96f;

	private static float? _factor;

	[DllImport("user32.dll")]
	private static extern bool SetProcessDPIAware();

	/// <summary>
	/// Gọi ĐẦU TIÊN trong Main, trước khi tạo bất kỳ cửa sổ nào.
	/// </summary>
	public static void EnableIfConfigured()
	{
		string value = null;
		try
		{
			value = ConfigurationManager.AppSettings["DpiAware"];
		}
		catch (ConfigurationException)
		{
		}
		bool enabled = string.IsNullOrEmpty(value) || !string.Equals(value.Trim(), "false", StringComparison.OrdinalIgnoreCase);
		if (enabled && Environment.OSVersion.Version.Major >= 6)
		{
			SetProcessDPIAware();
		}
		// SunnyUI (UIStyles.DPIScale = true ở form chính) mặc định CHIA cỡ font của control SunnyUI
		// cho tỉ lệ DPI (125% => font nhỏ đi 1.25 lần) vì nó giả định layout không scale.
		// Ở đây layout đã scale theo DPI, nên khai báo GlobalFontScale = tỉ lệ DPI để phép chia đó = 1:
		// font SunnyUI to lên cùng tỉ lệ với control WinForms thường. Ở 100% vẫn là 100 (như mặc định).
		// Phải gán SAU SetProcessDPIAware vì SunnyUI cache giá trị DPI ở lần đọc đầu tiên.
		UIStyles.GlobalFontScale = Math.Max(100, (int)Math.Round(UIDPIScale.SystemDPIScale * 100f));
	}

	/// <summary>Tỉ lệ DPI màn hình / 96 (1.0 ở 100%, 1.25 ở 125%, 1.5 ở 150%).</summary>
	public static float Factor
	{
		get
		{
			if (!_factor.HasValue)
			{
				using Graphics g = Graphics.FromHwnd(IntPtr.Zero);
				_factor = g.DpiX / DesignDpi;
			}
			return _factor.Value;
		}
	}

	public static int Scale(int px)
	{
		return (int)Math.Round(px * Factor, MidpointRounding.AwayFromZero);
	}

	public static Size Scale(Size size)
	{
		return new Size(Scale(size.Width), Scale(size.Height));
	}

	public static Size Scale(int width, int height)
	{
		return new Size(Scale(width), Scale(height));
	}

	public static Point ScalePoint(int x, int y)
	{
		return new Point(Scale(x), Scale(y));
	}

	/// <summary>
	/// Container SunnyUI (UIPanel, UIGroupBox, UITitlePanel, UIFlowLayoutPanel) tự đặt AutoScaleMode = None,
	/// mà WinForms KHÔNG scale control con nằm trong container None => khi form scale theo DPI, control
	/// trong groupbox/panel giữ nguyên toạ độ cũ còn chữ thì to ra (chồng lên nhau).
	/// Hàm này scale bổ sung các control con trực tiếp của những container đó (đi qua đúng hàm scale nội bộ
	/// mà WinForms dùng khi autoscale, nên control con lồng bên trong, Grid5491... cũng được scale như thường).
	/// Các control SunnyUI dạng "ô nhập" (UITextBox, UIComboBox...) tự sắp xếp phần bên trong nên bỏ qua.
	/// Gọi đúng MỘT lần cho mỗi form, khi form tự scale (xem FormCore.ScaleControl).
	/// </summary>
	public static void ScaleInsideSunnyContainers(System.Windows.Forms.Control parent, SizeF factor)
	{
		foreach (System.Windows.Forms.Control child in parent.Controls)
		{
			if (child is UIPanel && !IsLayoutContainer(child))
			{
				continue;
			}
			if (IsLayoutContainer(child) && child is System.Windows.Forms.ContainerControl container
				&& container.AutoScaleMode == System.Windows.Forms.AutoScaleMode.None)
			{
				foreach (System.Windows.Forms.Control inner in child.Controls)
				{
					// Khung chứa có control con do designer tạo (Panel, SplitContainer, GroupBox, TabControl, container
					// SunnyUI...) gọi ResumeLayout trong InitializeComponent nên đã được WinForms scale sớm (cả khung,
					// và cả control con nếu không phải container None). Scale nữa sẽ thành 2 lần (x2.25 ở 150%, vd. bảng
					// và cột nút ở form Tạo hồ sơ). Với chúng chỉ scale phần chưa scale (excluded = Empty).
					SizeF excluded = WasScaledOnResume(inner) ? SizeF.Empty : factor;
					InternalScale.Invoke(inner, new object[] { factor, excluded, child });
				}
			}
			ScaleInsideSunnyContainers(child, factor);
		}
	}

	// Control.Scale(SizeF includedFactor, SizeF excludedFactor, Control requestingControl) - internal của WinForms.
	private static readonly System.Reflection.MethodInfo InternalScale = typeof(System.Windows.Forms.Control).GetMethod(
		"Scale",
		System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic,
		null,
		new[] { typeof(SizeF), typeof(SizeF), typeof(System.Windows.Forms.Control) },
		null);

	private static bool WasScaledOnResume(System.Windows.Forms.Control c)
	{
		return c.Controls.Count > 0
			&& (c is System.Windows.Forms.Panel || c is System.Windows.Forms.SplitContainer || c is System.Windows.Forms.GroupBox
				|| c is System.Windows.Forms.TabControl || IsLayoutContainer(c));
	}

	private static bool IsLayoutContainer(System.Windows.Forms.Control c)
	{
		Type t = c.GetType();
		return t == typeof(UIPanel) || c is UIGroupBox || c is UITitlePanel || c is UIFlowLayoutPanel
			|| (c is UIPanel && t.Assembly != typeof(UIPanel).Assembly && !(c is UITextBox) && !(c is UIDropControl));
	}

	/// <summary>Đang scale thủ công bằng ScaleControl(...) bên dưới (Control.Scale công khai đã tự đi xuyên container).</summary>
	[ThreadStatic]
	private static bool _manualScaling;

	public static bool IsManualScaling => _manualScaling;

	/// <summary>
	/// Scale một control (và toàn bộ control con) đã dựng xong bằng code với toạ độ thiết kế ở 96 DPI.
	/// Chỉ gọi MỘT lần cho mỗi control, ngay sau khi dựng xong, nếu không sẽ bị scale chồng.
	/// </summary>
	public static void ScaleControl(System.Windows.Forms.Control control)
	{
		float f = Factor;
		if (control != null && Math.Abs(f - 1f) > 0.001f)
		{
			_manualScaling = true;
			try
			{
				control.Scale(new SizeF(f, f));
			}
			finally
			{
				_manualScaling = false;
			}
		}
	}
}
