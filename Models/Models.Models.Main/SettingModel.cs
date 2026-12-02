using Models.Attributes;

namespace Models.Models.Main;

public class SettingModel
{
	[MustNotEmpty]
	[MinLength(2)]
	[Display("Tên chương trình")]
	public string BranchName { get; set; }

	[Display("Thời gian kiểm tra cập nhật")]
	public string UpdateTime { get; set; }

	[Display("Kiểm tra đồng bộ khi mở chương trình")]
	public bool AllowUpdate { get; set; }

	[Display("Ẩn menu đồng bộ")]
	public bool HideMenuSync { get; set; }

	public decimal TimeForClean { get; set; }

	public bool ReadTextSpecial { get; set; }

	public bool ReadTextSpecial1 { get; set; }

	public bool IsSetupFileName { get; set; }

	public string SetupFileName { get; set; }
}
