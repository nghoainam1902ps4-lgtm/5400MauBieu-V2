using System.ComponentModel;

namespace Models.Models.Core;

public class ClipboardConfigModel
{
	[Browsable(false)]
	public int Id { get; set; }

	[Browsable(false)]
	public int GroupId { get; set; }

	[Browsable(false)]
	public string GroupCode { get; set; }

	[DisplayName("Dữ liệu Clipboad")]
	public string OutSiteCode { get; set; }

	[DisplayName("Dữ liệu Cấu hình")]
	public string InsiteCode { get; set; }

	public ClipboardConfigModel Clone()
	{
		return (ClipboardConfigModel)MemberwiseClone();
	}
}
