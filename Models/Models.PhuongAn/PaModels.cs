using System;
using System.Collections.Generic;

namespace Models.PhuongAn;

public static class PaOrigin
{
	public const int Local = 0;
	public const int Synced = 1;
}

// Loại hồ sơ (Template_Folders) để gán mẫu phương án.
public class PaFolderOption
{
	public Guid Id { get; set; }

	public string Title { get; set; }

	// "Nhóm hồ sơ / Danh mục".
	public string Path { get; set; }
}

// Kết quả trộn mẫu khi nhận đồng bộ.
public class PaMergeReport
{
	public int Added { get; set; }

	public int Updated { get; set; }

	public int Removed { get; set; }

	// Mẫu có cùng Id nhưng do máy này tạo: giữ bản của máy này.
	public int KeptLocal { get; set; }

	public int SkippedFolders { get; set; }

	// Mẫu mà mọi loại hồ sơ được gán đều chưa có ở máy nhận: giữ nguyên gán (chưa hiện ở loại hồ sơ nào).
	public int UnassignedTemplates { get; set; }

	// Mẫu nhận về trùng mã với mẫu riêng của máy này: đã đổi mã mẫu nhận về (thêm _2, _3...).
	public int RenamedCodes { get; set; }
}

// Mẫu phương án (PA_Templates) dùng ở giao diện.
public class PaTemplateModel
{
	public Guid Id { get; set; }

	public string Code { get; set; }

	public string Title { get; set; }

	public string GroupName { get; set; }

	public string Description { get; set; }

	// JSON sổ tính {"kind":"sheet",...} (PaWorkbook).
	public string Definition { get; set; }

	public int SchemaVersion { get; set; }

	public int Revision { get; set; }

	public int Origin { get; set; }

	public bool IsShow { get; set; } = true;

	public int? Position { get; set; }

	public DateTime CreatedTime { get; set; }

	public DateTime? UpdatedTime { get; set; }

	// Nhận qua gói cập nhật mẫu biểu: sửa được tại máy này nhưng lần nhận sau ghi đè.
	public bool IsSynced => Origin == PaOrigin.Synced;

	// Loại hồ sơ (Template_Folders.Id) được gán mẫu này.
	public List<Guid> FolderIds { get; set; } = new List<Guid>();
}

// Phương án của hồ sơ (Client_PhuongAn).
public class PaInstanceModel
{
	public Guid Id { get; set; }

	public Guid ClientId { get; set; }

	// Tab của danh sách hồ sơ (vd một hợp đồng tín dụng) mà phương án thuộc về; null = phương án của cả hồ sơ.
	public Guid? AssetId { get; set; }

	public Guid TemplateId { get; set; }

	public string Title { get; set; }

	// Bản sổ tính riêng của hồ sơ (chép từ mẫu), kèm số liệu đã nhập.
	public string DefinitionSnapshot { get; set; }

	public int TemplateRevision { get; set; }

	// JSON { khoá Word: giá trị } của lần tính gần nhất.
	public string Result { get; set; }

	public bool IsActive { get; set; }

	public DateTime CreatedTime { get; set; }

	public DateTime? UpdatedTime { get; set; }

	// Tên mẫu gốc (để hiển thị), không lưu.
	public string TemplateTitle { get; set; }

	// Revision hiện tại của mẫu gốc (để báo "mẫu đã cập nhật"), không lưu.
	public int? CurrentTemplateRevision { get; set; }
}

// Một phương án đã lưu trong máy, để chép sang khách hàng / tab khác (không kèm bảng tính).
public class PaInstanceSource
{
	public Guid Id { get; set; }

	public Guid ClientId { get; set; }

	public string ClientTitle { get; set; }

	public Guid? AssetId { get; set; }

	// Tên tab danh sách (vd "Hợp đồng tín dụng 1"); null nếu là phương án của cả hồ sơ.
	public string AssetTitle { get; set; }

	// Tên danh sách (vd "Hợp đồng tín dụng").
	public string CategoryTitle { get; set; }

	public string Title { get; set; }

	public string TemplateTitle { get; set; }

	public DateTime CreatedTime { get; set; }

	public DateTime? UpdatedTime { get; set; }
}
