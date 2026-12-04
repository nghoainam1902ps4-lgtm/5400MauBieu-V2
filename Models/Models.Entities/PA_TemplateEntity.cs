using System;
using Dapper.Contrib.Extensions;
using Models.Interfaces.Server;

namespace Models.Entities;

// Mẫu phương án/dự án. Định nghĩa (bảng, cột, công thức) lưu nguyên khối JSON trong Definition.
[Table("PA_Templates")]
public class PA_TemplateEntity : IEntity, IOrder, ISite
{
	[ExplicitKey]
	public Guid Id { get; set; }

	public int SiteId { get; set; }

	public string Code { get; set; }

	public string Title { get; set; }

	public string GroupName { get; set; }

	public string Description { get; set; }

	public string Definition { get; set; }

	public int SchemaVersion { get; set; }

	// Tăng 1 sau mỗi lần ghi; phương án của hồ sơ giữ số này để biết mẫu đã đổi.
	public int Revision { get; set; }

	// 0 = tạo tại máy, 1 = nhận từ đồng bộ (chỉ đọc ở máy nhận).
	public int Origin { get; set; }

	public bool IsShow { get; set; }

	public int? Position { get; set; }

	public DateTime CreatedTime { get; set; }

	public DateTime? UpdatedTime { get; set; }

	public Guid CreatedBy { get; set; }
}
