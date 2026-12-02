using System.Drawing;

namespace Controls.Helpers;

public class FontHelper
{
	public static Font GetFont(FontType fontType)
	{
		return fontType switch
		{
			FontType.Default => new Font("Microsoft Sans Serif", 12f, FontStyle.Regular, GraphicsUnit.Point, 0), 
			FontType.ListView => new Font("Microsoft Sans Serif", 11.25f, FontStyle.Regular, GraphicsUnit.Point, 0), 
			FontType.GridView => new Font("Microsoft Sans Serif", 10f, FontStyle.Regular, GraphicsUnit.Point, 0), 
			FontType.ComboBox => new Font("Microsoft Sans Serif", 10f, FontStyle.Regular, GraphicsUnit.Point, 0), 
			_ => new Font("Microsoft Sans Serif", 12f, FontStyle.Regular, GraphicsUnit.Point, 0), 
		};
	}

	public static void SetFont()
	{
	}
}
