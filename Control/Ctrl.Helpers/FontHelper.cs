using System.Drawing;

namespace Controls.Helpers;

public class FontHelper
{
	// Font dùng chung lấy từ AppTheme (tạo một lần). Trước đây mỗi lần gọi GetFont lại tạo Font mới
	// (mỗi LabelMB/TextBox_MB/Grid...) và không bao giờ được Dispose, gây rò rỉ GDI handle.
	// Font là bất biến nên dùng chung an toàn — KHÔNG gọi Dispose() lên font lấy từ đây.
	public static Font GetFont(FontType fontType)
	{
		return fontType switch
		{
			FontType.Default => AppTheme.Fonts.Regular12,
			FontType.ListView => AppTheme.Fonts.Regular11_25,
			FontType.GridView => AppTheme.Fonts.Regular10,
			FontType.ComboBox => AppTheme.Fonts.Regular10,
			_ => AppTheme.Fonts.Regular12,
		};
	}

	public static void SetFont()
	{
	}
}
