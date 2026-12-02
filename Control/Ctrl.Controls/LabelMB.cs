using System.Windows.Forms;
using Controls.Helpers;
using Sunny.UI;

namespace Controls.Controls;

//public class LabelMB : Label
public class LabelMB : UILabel
{
	public LabelMB()
	{
		Font = FontHelper.GetFont(FontType.Default);
	}
}
