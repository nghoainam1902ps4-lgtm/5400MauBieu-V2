using System.ComponentModel;
using System.Drawing;

namespace Models.Models.User;

public class UserChatModel
{
	[Browsable(false)]
	public string Id { get; set; }

	public string UserName { get; set; }

	[Browsable(false)]
	public string KeyCode => Id + "||" + UserName;

	public byte[] Thumnail { get; set; }

	[Browsable(false)]
	public bool IsOnline { get; set; }

	[Browsable(false)]
	public Color OnlineColor => Color.FromArgb(139, 195, 74);

	[Browsable(false)]
	public string Password { get; set; }

	public string IpAndComputerName { get; set; }
}
