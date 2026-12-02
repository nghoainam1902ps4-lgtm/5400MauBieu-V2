using System.Windows.Forms;
using Controls.Helpers;
using Controls.Interfaces;
using Sunny.UI;	
namespace Controls.Controls;

public class TextBox_MB : UITextBox, IApcControl
//public class TextBox_MB : UITextBox, IApcControl
{
	public string Label { get; set; }

	public TextBox_MB()
	{
		Font = FontHelper.GetFont(FontType.Default);
	}
}
