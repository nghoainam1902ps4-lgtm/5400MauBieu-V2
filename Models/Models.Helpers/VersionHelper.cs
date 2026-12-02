using System.Globalization;
using System.Text;

namespace Models.Helpers;

public static class VersionHelper
{
	/// <summary>
	/// Số phiên bản lưu ở Update_Versions.VerNumber và so sánh giữa các máy trong chi nhánh.
	/// PHẢI giữ đúng công thức cũ int.Parse(version.Replace(".", "")) để máy chạy bản cũ và bản mới
	/// cùng đọc được share.db (đổi thang mã hoá làm máy bản cũ luôn thấy "có cập nhật").
	/// Chỉ thêm an toàn: bỏ ký tự không phải số và không ném lỗi khi chuỗi rỗng/quá dài.
	/// Hạn chế đã biết của công thức cũ: sai thứ tự khi một thành phần phiên bản ≥ 10 (vd 1.10 &lt; 2.0 nhưng 110 &gt; 20).
	/// </summary>
	public static int ToLegacyNumber(string version)
	{
		if (string.IsNullOrWhiteSpace(version))
		{
			return 0;
		}
		StringBuilder stringBuilder = new StringBuilder();
		foreach (char c in version)
		{
			if (c >= '0' && c <= '9')
			{
				stringBuilder.Append(c);
			}
		}
		int.TryParse(stringBuilder.ToString(), NumberStyles.None, CultureInfo.InvariantCulture, out int result);
		return result;
	}
}
