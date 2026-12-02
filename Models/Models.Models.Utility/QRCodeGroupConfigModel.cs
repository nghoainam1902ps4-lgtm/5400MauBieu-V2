using System.ComponentModel;
using Models.Attributes;

namespace Models.Models.Utility;

public class QRCodeGroupConfigModel
{
	[Browsable(false)]
	public int Id { get; set; }

	[Display("Tên nhóm")]
	public string GroupName { get; set; }
}
