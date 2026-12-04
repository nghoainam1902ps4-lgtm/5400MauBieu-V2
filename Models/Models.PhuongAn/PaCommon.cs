using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Threading;
using Models.Helpers;
using Models.Models.Core;

namespace Models.PhuongAn;

// Lỗi khi đọc / kiểm tra phương án (công thức, file Excel, định nghĩa hỏng); thông báo hiện thẳng cho người dùng.
public class PaFormulaException : Exception
{
    public PaFormulaException(string message) : base(message)
    {
    }
}

// Dữ liệu điền vào file Word của hồ sơ.
public class PaDocxData
{
    public List<DocxKeyValue> Properties { get; } = new List<DocxKeyValue>();

    public List<FileTableInfo<DocxKeyValue>> Tables { get; } = new List<FileTableInfo<DocxKeyValue>>();

    // Bảng chèn nguyên khối tại khoá [Bảng.Tên].
    public List<DocxBlockTable> Blocks { get; } = new List<DocxBlockTable>();
}

public static class PaFormat
{
    private static readonly CultureInfo Vi = CreateVi();

    private static CultureInfo CreateVi()
    {
        CultureInfo culture = (CultureInfo)CultureInfo.InvariantCulture.Clone();
        culture.NumberFormat.NumberDecimalSeparator = ",";
        culture.NumberFormat.NumberGroupSeparator = ".";
        return culture;
    }

    // Số dạng chung khi nối chuỗi: bỏ số 0 thừa, dấu thập phân là dấu phẩy, không phân cách nghìn.
    public static string General(decimal value)
    {
        return (value / 1.0000000000000000000000000000m).ToString("0.############################", Vi);
    }
}

// Khoá Word mà phương án tự điền khi in (khoá bảng), để kiểm tra file Word mẫu có dùng khoá lạ không.
// Khoá ô [Tên] không nằm ở đây: chỉ vào Word qua dòng hồ sơ cùng Tên dữ liệu, thiếu dòng thì là khoá chưa điền được.
public static class PaKeys
{
    public static List<string> List(string definition)
    {
        return PaSheet.IsSheet(definition) ? PaSheetDocx.ListTableKeys(PaSheetDocx.Load(definition)) : new List<string>();
    }
}

// Quy ước file Excel mẫu và đọc file.
public static class PaExcelFile
{
    // Sheet khai báo ô đưa vào Word: cột A = tên khoá, cột B = công thức trỏ tới ô kết quả.
    public const string KeySheet = "KhoaWord";

    // Sheet "Bang_Ten": một bảng đưa vào Word, dòng 1 là mã cột.
    public const string TablePrefix = "Bang_";

    public const string FileFilter = "File Excel (*.xlsx;*.xlsm)|*.xlsx;*.xlsm|File Excel cũ (*.xls)|*.xls";

    // Đọc file kể cả khi Excel đang mở nó (Excel chỉ khoá ghi); thử lại vài lần vì lúc Excel đang lưu file bị khoá tạm.
    public static byte[] ReadFileBytes(string path)
    {
        IOException last = null;
        for (int i = 0; i < 12; i++)
        {
            try
            {
                using FileStream stream = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete);
                using MemoryStream memory = new MemoryStream();
                byte[] buffer = new byte[81920];
                int read;
                while ((read = stream.Read(buffer, 0, buffer.Length)) > 0)
                {
                    memory.Write(buffer, 0, read);
                }
                return memory.ToArray();
            }
            catch (IOException ex)
            {
                last = ex;
                Thread.Sleep(250);
            }
        }
        throw last ?? new IOException("Không đọc được file " + path);
    }
}
