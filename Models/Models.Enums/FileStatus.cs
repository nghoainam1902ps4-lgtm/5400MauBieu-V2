using System.ComponentModel;

namespace Models.Enums;

public enum FileStatus
{
	[Description("Thành công")]
	Success,
	[Description("File đang mở")]
	Opening,
	[Description("Không tìm thấy file")]
	NotFindPath,
	[Description("Lỗi trong quá trình xử lý")]
	Error
}
