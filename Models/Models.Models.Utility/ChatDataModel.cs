using System;

namespace Models.Models.Utility;

[Serializable]
public class ChatDataModel
{
	public string SenderId { get; set; }

	public DateTime SendDate { get; set; }

	public string Message { get; set; }

	public string IpAndComuterName { get; set; }
}
