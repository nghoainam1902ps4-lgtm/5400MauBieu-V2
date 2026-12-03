using System.Drawing;

namespace Controls.Helpers;

/// <summary>
/// Màu và font dùng chung của giao diện. Mọi giá trị ở đây giữ ĐÚNG như đang hard-code
/// trong code cũ, nên dùng AppTheme không làm thay đổi giao diện; về sau chỉ cần sửa ở đây
/// thay vì tìm từng Color.FromArgb(...) rải rác trong các form.
///
/// Font lấy từ đây là instance dùng chung: KHÔNG gọi Dispose() lên chúng.
/// </summary>
public static class AppTheme
{
	public const string FontName = "Microsoft Sans Serif";

	public static class Fonts
	{
		public static readonly Font Regular9 = new Font(FontName, 9f, FontStyle.Regular, GraphicsUnit.Point, 0);

		public static readonly Font Regular10 = new Font(FontName, 10f, FontStyle.Regular, GraphicsUnit.Point, 0);

		public static readonly Font Regular11 = new Font(FontName, 11f, FontStyle.Regular, GraphicsUnit.Point, 0);

		public static readonly Font Regular11_25 = new Font(FontName, 11.25f, FontStyle.Regular, GraphicsUnit.Point, 0);

		public static readonly Font Regular12 = new Font(FontName, 12f, FontStyle.Regular, GraphicsUnit.Point, 0);
	}

	public static class Colors
	{
		// Xanh chủ đạo (trùng màu Blue của SunnyUI): viền sidebar, viền/đường kẻ lưới
		public static readonly Color Primary = Color.FromArgb(80, 160, 255);

		public static readonly Color PrimaryDark = Color.FromArgb(64, 128, 204);

		public static readonly Color PrimaryDisabledRect = Color.FromArgb(114, 177, 252);

		// Nền xanh nhạt: sidebar, panel
		public static readonly Color PrimaryBackground = Color.FromArgb(235, 243, 255);

		public static readonly Color PrimaryBackgroundLight = Color.FromArgb(243, 249, 255);

		// Nút Đóng (đỏ)
		public static readonly Color Danger = Color.FromArgb(230, 80, 80);

		public static readonly Color DangerHover = Color.FromArgb(235, 115, 115);

		public static readonly Color DangerPress = Color.FromArgb(184, 64, 64);

		public static readonly Color DangerLight = Color.FromArgb(253, 243, 243);

		// Nút Xóa (xanh ngọc)
		public static readonly Color Teal = Color.FromArgb(0, 150, 136);

		public static readonly Color TealHover = Color.FromArgb(51, 171, 160);

		public static readonly Color TealPress = Color.FromArgb(0, 120, 109);

		public static readonly Color TealLight = Color.FromArgb(238, 248, 248);

		// Nút Thực hiện / Play (xanh lá)
		public static readonly Color Success = Color.FromArgb(110, 190, 40);

		public static readonly Color SuccessHover = Color.FromArgb(139, 203, 83);

		public static readonly Color SuccessPress = Color.FromArgb(88, 152, 32);

		public static readonly Color SuccessLight = Color.FromArgb(245, 251, 241);

		// Màu icon (Symbol) trên nút
		public static readonly Color SymbolAccent = Color.FromArgb(189, 38, 55);

		public static readonly Color SymbolList = Color.FromArgb(171, 46, 59);

		public static readonly Color SymbolRed = Color.FromArgb(204, 0, 0);

		public static readonly Color SymbolGreen = Color.FromArgb(51, 153, 51);

		public static readonly Color SymbolYellow = Color.FromArgb(255, 204, 0);
	}
}
