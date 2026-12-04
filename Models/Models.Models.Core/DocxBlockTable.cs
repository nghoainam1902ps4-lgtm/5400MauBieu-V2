using System.Collections.Generic;

namespace Models.Models.Core;

// Bảng chèn nguyên khối vào Word tại vị trí khoá (vd "[Bảng.Doanh thu]"): phần mềm tự dựng bảng, kẻ viền, canh lề.
public class DocxBlockTable
{
	public string Key { get; set; }

	// Số dòng tiêu đề ở đầu (in đậm, canh giữa, lặp lại khi sang trang).
	public int HeaderRows { get; set; }

	// Độ rộng tương đối từng cột (tỉ lệ theo độ rộng cột trên bảng tính).
	public List<float> Widths { get; set; } = new List<float>();

	public List<List<DocxBlockCell>> Rows { get; set; } = new List<List<DocxBlockCell>>();

	// Ô gộp, toạ độ trong bảng Word (đếm từ 0, gồm cả hai đầu).
	public List<DocxBlockMerge> Merges { get; set; } = new List<DocxBlockMerge>();
}

public class DocxBlockCell
{
	public string Text { get; set; }

	public bool Bold { get; set; }

	public bool Italic { get; set; }

	// 0 trái, 1 giữa, 2 phải.
	public int Align { get; set; }
}

public class DocxBlockMerge
{
	public int Row1 { get; set; }

	public int Col1 { get; set; }

	public int Row2 { get; set; }

	public int Col2 { get; set; }
}
