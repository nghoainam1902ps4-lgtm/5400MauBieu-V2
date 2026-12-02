using System.Windows.Forms;
using Controls.Helpers;

namespace Controls.Controls;

public class Menu_MB : MenuStrip
{
	public Menu_MB()
	{
		Font = FontHelper.GetFont(FontType.Default);
	}
}
