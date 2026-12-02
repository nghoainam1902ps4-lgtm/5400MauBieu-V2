namespace Models.Models.Main;

public class ChatConfigModel
{
	public string RoomId { get; set; }

	public string RoomName { get; set; }

	public string UserChatName { get; set; }

	public string RoomPassWord { get; set; }

	public bool AutoStartChat { get; set; }

	public bool ClearAllAfterClose { get; set; }
}
