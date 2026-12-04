using System;
using System.Collections.Generic;
using System.Linq;
using DocxLibrary.Documents;
using Models.Models.Core;

namespace Models.Helpers;

// Chèn bảng nguyên khối vào Word tại đoạn có khoá (vd "[Bảng.Doanh thu]"):
// bảng kẻ viền, độ rộng cột theo tỉ lệ trên bảng tính, dòng tiêu đề in đậm và lặp lại khi sang trang,
// phông chữ lấy theo chữ của khoá trong file mẫu.
public static class DocxBlockWriter
{
    public static void Insert(Document document, List<DocxBlockTable> blocks)
    {
        if (blocks == null || blocks.Count == 0)
        {
            return;
        }
        foreach (DocxBlockTable block in blocks)
        {
            if (string.IsNullOrEmpty(block.Key))
            {
                continue;
            }
            List<Paragraph> targets = document.Paragraphs.Where(p => (p.Text ?? string.Empty).IndexOf(block.Key, StringComparison.OrdinalIgnoreCase) >= 0).ToList();
            foreach (Paragraph paragraph in targets)
            {
                InsertAt(paragraph, block);
            }
        }
    }

    private static void InsertAt(Paragraph paragraph, DocxBlockTable block)
    {
        int rows = block.Rows.Count;
        int cols = Math.Max(block.Widths.Count, block.Rows.Count == 0 ? 0 : block.Rows.Max(r => r.Count));
        Formatting keyFormat = paragraph.MagicText?.FirstOrDefault(m => m.text != null && m.text.IndexOf('[') >= 0)?.formatting;
        if (rows > 0 && cols > 0)
        {
            Table table = paragraph.InsertTableAfterSelf(rows, cols);
            table.Design = TableDesign.TableGrid;
            table.Alignment = Alignment.center;
            if (block.Widths.Count == cols && block.Widths.Sum() > 0)
            {
                float total = block.Widths.Sum();
                try
                {
                    table.SetWidthsPercentage(block.Widths.Select(w => w * 100f / total).ToArray(), null);
                }
                catch (Exception)
                {
                    // Bản thư viện không đặt được độ rộng: để Word tự chia.
                }
            }
            bool[,] covered = new bool[rows, cols];
            int[,] physical = Merge(table, block, rows, cols, covered);
            for (int r = 0; r < rows; r++)
            {
                Row row = table.Rows[r];
                if (r < block.HeaderRows)
                {
                    row.TableHeader = true;
                }
                for (int c = 0; c < cols; c++)
                {
                    if (covered[r, c] || physical[r, c] < 0 || physical[r, c] >= row.Cells.Count)
                    {
                        continue;
                    }
                    DocxBlockCell data = c < block.Rows[r].Count ? block.Rows[r][c] : null;
                    Cell cell = row.Cells[physical[r, c]];
                    cell.VerticalAlignment = VerticalAlignment.Center;
                    Paragraph p = cell.Paragraphs[0];
                    p.SpacingBefore(1);
                    p.SpacingAfter(1);
                    string text = data?.Text ?? string.Empty;
                    if (text.Length == 0)
                    {
                        continue;
                    }
                    bool header = r < block.HeaderRows;
                    p.Append(text);
                    if (keyFormat?.FontFamily != null)
                    {
                        p.Font(keyFormat.FontFamily);
                    }
                    if (keyFormat?.Size != null)
                    {
                        p.FontSize(keyFormat.Size.Value);
                    }
                    if (header || data.Bold)
                    {
                        p.Bold();
                    }
                    if (data.Italic)
                    {
                        p.Italic();
                    }
                    p.Alignment = header ? Alignment.center : data.Align == 2 ? Alignment.right : data.Align == 1 ? Alignment.center : Alignment.left;
                }
            }
        }
        int index = (paragraph.Text ?? string.Empty).IndexOf(block.Key, StringComparison.OrdinalIgnoreCase);
        bool onlyKey = string.Equals((paragraph.Text ?? string.Empty).Trim(), block.Key, StringComparison.OrdinalIgnoreCase);
        // Đoạn chỉ có khoá ở thân văn bản: bỏ hẳn đoạn; trong ô bảng phải giữ đoạn (Word bắt buộc ô kết thúc bằng một đoạn).
        if (onlyKey && paragraph.ParentContainer == ContainerType.Body && rows > 0)
        {
            paragraph.Remove(false);
        }
        else if (index >= 0)
        {
            paragraph.RemoveText(index, block.Key.Length, false, false);
        }
    }

    // Gộp ô; trả vị trí ô thật trong từng dòng Word ứng với cột (r, c) của bảng; covered = ô bị gộp vào ô khác.
    private static int[,] Merge(Table table, DocxBlockTable block, int rows, int cols, bool[,] covered)
    {
        int[,] physical = new int[rows, cols];
        List<DocxBlockMerge> merges = block.Merges
            .Where(m => m.Row1 >= 0 && m.Col1 >= 0 && m.Row2 < rows && m.Col2 < cols && m.Row2 >= m.Row1 && m.Col2 >= m.Col1 && (m.Row2 > m.Row1 || m.Col2 > m.Col1))
            .OrderBy(m => m.Col1).ToList();
        foreach (DocxBlockMerge m in merges)
        {
            for (int r = m.Row1; r <= m.Row2; r++)
            {
                for (int c = m.Col1; c <= m.Col2; c++)
                {
                    if (r != m.Row1 || c != m.Col1)
                    {
                        covered[r, c] = true;
                    }
                }
            }
        }
        foreach (DocxBlockMerge m in merges.Where(q => q.Col2 > q.Col1))
        {
            for (int r = m.Row1; r <= m.Row2; r++)
            {
                int start = m.Col1 - LostBefore(merges, r, m.Col1);
                try
                {
                    table.Rows[r].MergeCells(start, start + m.Col2 - m.Col1);
                }
                catch (Exception)
                {
                    // Không gộp được (cấu trúc lạ): bỏ qua, bảng vẫn đúng chữ.
                }
            }
        }
        foreach (DocxBlockMerge m in merges.Where(q => q.Row2 > q.Row1))
        {
            int column = m.Col1 - LostBefore(merges, m.Row1, m.Col1);
            try
            {
                table.MergeCellsInColumn(column, m.Row1, m.Row2);
            }
            catch (Exception)
            {
            }
        }
        for (int r = 0; r < rows; r++)
        {
            for (int c = 0; c < cols; c++)
            {
                physical[r, c] = c - LostBefore(merges, r, c);
            }
            // Gộp ô dồn các đoạn trống vào ô đầu: chỉ giữ một đoạn để ô không cao bất thường.
            foreach (Cell cell in table.Rows[r].Cells)
            {
                while (cell.Paragraphs.Count > 1)
                {
                    cell.RemoveParagraph(cell.Paragraphs[cell.Paragraphs.Count - 1]);
                }
            }
        }
        return physical;
    }

    // Số ô Word đã mất (do gộp ngang) nằm trước cột c ở dòng r.
    private static int LostBefore(List<DocxBlockMerge> merges, int r, int c)
    {
        int lost = 0;
        foreach (DocxBlockMerge m in merges)
        {
            if (m.Col2 > m.Col1 && r >= m.Row1 && r <= m.Row2 && m.Col1 < c)
            {
                lost += Math.Min(m.Col2, c - 1) - m.Col1;
            }
        }
        return lost;
    }
}
