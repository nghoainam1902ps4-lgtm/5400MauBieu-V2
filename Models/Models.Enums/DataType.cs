using System.ComponentModel;

namespace Models.Enums;

public enum DataType
{
	[Description("Mặc định")]
	Default,
	[Description("Kiểu số")]
	Number,
	[Description("Ghi chú")]
	Note,
	[Description("Ngày tháng")]
	Date
}
