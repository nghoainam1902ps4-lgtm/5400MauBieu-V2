using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Text;
using Newtonsoft.Json;

namespace Models.PhuongAn;

// File mẫu phương án (.pamau) để chuyển một hay nhiều mẫu sang máy khác ngoài gói Cập nhật mẫu biểu.
// Nội dung: JSON nén gzip. Máy nhập luôn tạo mẫu riêng (Id mới) nên không đụng tới mẫu nhận đồng bộ.
public class PaTemplateFile
{
	public const string FileKind = "5491-MauPhuongAn";

	public const string Extension = ".pamau";

	public const string FileFilter = "Mẫu phương án / dự án (*.pamau)|*.pamau";

	public string Kind { get; set; } = FileKind;

	public int Version { get; set; } = 1;

	public DateTime ExportedTime { get; set; }

	public List<PaTemplateFileItem> Templates { get; set; } = new List<PaTemplateFileItem>();

	public byte[] ToBytes()
	{
		byte[] json = Encoding.UTF8.GetBytes(JsonConvert.SerializeObject(this, Formatting.None));
		using MemoryStream output = new MemoryStream();
		using (GZipStream zip = new GZipStream(output, CompressionMode.Compress, leaveOpen: true))
		{
			zip.Write(json, 0, json.Length);
		}
		return output.ToArray();
	}

	// Đọc file .pamau; báo lỗi (InvalidDataException) nếu không phải file mẫu phương án.
	public static PaTemplateFile FromBytes(byte[] bytes)
	{
		if (bytes == null || bytes.Length < 2 || bytes[0] != 0x1F || bytes[1] != 0x8B)
		{
			throw new InvalidDataException("File không phải file mẫu phương án / dự án (.pamau).");
		}
		string json;
		using (GZipStream zip = new GZipStream(new MemoryStream(bytes), CompressionMode.Decompress))
		using (StreamReader reader = new StreamReader(zip, Encoding.UTF8))
		{
			json = reader.ReadToEnd();
		}
		PaTemplateFile file;
		try
		{
			file = JsonConvert.DeserializeObject<PaTemplateFile>(json);
		}
		catch (JsonException)
		{
			file = null;
		}
		if (file == null || !string.Equals(file.Kind, FileKind, StringComparison.Ordinal))
		{
			throw new InvalidDataException("File không phải file mẫu phương án / dự án (.pamau).");
		}
		if (file.Version > 1)
		{
			throw new InvalidDataException("File mẫu được xuất từ phiên bản phần mềm mới hơn, hãy cập nhật phần mềm rồi nhập lại.");
		}
		file.Templates ??= new List<PaTemplateFileItem>();
		// File sửa tay có phần tử rỗng: bỏ qua, không để hỏng cả lần nhập.
		file.Templates.RemoveAll(t => t == null);
		return file;
	}

	// Mẫu đang có trùng với mẫu trong file: cùng gốc (cùng Id) trước, rồi cùng mã.
	public static PaTemplateModel FindMatch(IEnumerable<PaTemplateModel> existing, PaTemplateFileItem item)
	{
		PaTemplateModel byCode = null;
		string code = (item.Code ?? string.Empty).Trim();
		foreach (PaTemplateModel template in existing)
		{
			if (template.Id == item.Id)
			{
				return template;
			}
			if (byCode == null && code.Length > 0 && string.Equals((template.Code ?? string.Empty).Trim(), code, StringComparison.OrdinalIgnoreCase))
			{
				byCode = template;
			}
		}
		return byCode;
	}
}

public class PaTemplateFileItem
{
	// Id của mẫu ở máy xuất: để nhận ra mẫu đang có cùng gốc (vd mẫu nhận đồng bộ từ cùng người soạn).
	public Guid Id { get; set; }

	public string Code { get; set; }

	public string Title { get; set; }

	public string GroupName { get; set; }

	public string Description { get; set; }

	public string Definition { get; set; }

	public int SchemaVersion { get; set; }

	public int Revision { get; set; }

	// Loại hồ sơ được gán: kèm tên để máy nhập dò lại khi Id loại hồ sơ khác máy xuất.
	public List<PaTemplateFileFolder> Folders { get; set; } = new List<PaTemplateFileFolder>();
}

public class PaTemplateFileFolder
{
	public Guid Id { get; set; }

	public string Title { get; set; }

	public string Path { get; set; }
}

// Mẫu trong file trùng mẫu đang có (cùng gốc hoặc cùng mã) thì xử lý thế nào.
public enum PaImportDuplicate
{
	// Thêm thành mẫu mới, tự đổi mã cho khỏi trùng.
	AddNew,
	// Ghi đè nội dung lên mẫu đang có (giữ mã, giữ ẩn / hiện).
	Overwrite,
	// Không nhập mẫu trùng.
	Skip
}

public class PaImportReport
{
	public int Added { get; set; }

	public int Overwritten { get; set; }

	public int Skipped { get; set; }

	// Gán loại hồ sơ không có ở máy này (bỏ qua).
	public int SkippedFolders { get; set; }

	// Mẫu mà mọi loại hồ sơ được gán đều không có ở máy này: giữ nguyên giới hạn (chưa hiện ở loại hồ sơ nào)
	// chứ không thành mẫu dùng cho mọi loại; người dùng mở mẫu chọn lại «Loại hồ sơ».
	public int UnassignedTemplates { get; set; }

	public List<string> Errors { get; set; } = new List<string>();

	public List<Guid> ImportedIds { get; set; } = new List<Guid>();
}
