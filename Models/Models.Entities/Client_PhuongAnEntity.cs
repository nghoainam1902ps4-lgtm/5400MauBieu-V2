using System;
using Dapper.Contrib.Extensions;
using Models.Interfaces.Server;

namespace Models.Entities;

// Phương án của một hồ sơ (không đồng bộ).
[Table("Client_PhuongAn")]
public class Client_PhuongAnEntity : IEntity, ISite
{
	[ExplicitKey]
	public Guid Id { get; set; }

	public int SiteId { get; set; }

	public Guid ClientId { get; set; }

	// Tab của danh sách hồ sơ (Client_Assets.Id, vd một hợp đồng tín dụng); null = phương án của cả hồ sơ.
	public Guid? AssetId { get; set; }

	public Guid TemplateId { get; set; }

	public string Title { get; set; }

	// Định nghĩa đã chỉnh cho hồ sơ này, gồm cả số liệu nhập (giá trị tham số, ô của từng dòng).
	public string DefinitionSnapshot { get; set; }

	public int TemplateRevision { get; set; }

	// Dự phòng cho số liệu nhập tách riêng (GĐ2); MVP để trống.
	public string Data { get; set; }

	// JSON { khoá Word: giá trị đã định dạng } của lần tính gần nhất.
	public string Result { get; set; }

	// Phương án được dùng khi in Word (mỗi hồ sơ / mỗi tab danh sách tối đa một).
	public bool IsActive { get; set; }

	public DateTime CreatedTime { get; set; }

	public DateTime? UpdatedTime { get; set; }

	public Guid CreatedBy { get; set; }
}
