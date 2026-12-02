using System.ComponentModel;

namespace Models.Models.Core;

public class QRCodeConfigModel
{
	[Browsable(false)]
	public int Id { get; set; }

	[Browsable(false)]
	public int Index { get; set; }

	[Browsable(false)]
	public int GroupId { get; set; }

	[Browsable(false)]
	public string GroupName { get; set; }

	[DisplayName("Dữ liệu mặc định")]
	public string OutSiteCode { get; set; }

	[DisplayName("Dữ liệu Cấu hình")]
	public string InsiteCode { get; set; }

	public QRCodeConfigModel Clone()
	{
		return (QRCodeConfigModel)MemberwiseClone();
	}
}
