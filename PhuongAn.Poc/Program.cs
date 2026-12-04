using System;
using System.IO;
using System.Text;

namespace PhuongAn.Poc;

// Kiểm thử Phương án/Dự án (bảng tính trong phần mềm):
//  - đọc file Excel mẫu, bộ tính công thức kiểu Excel, định dạng hiển thị kiểu Việt, sửa sổ tính;
//  - khoá Word và xuất Word đầu-cuối qua DocxHelper của app;
//  - lưu mẫu / phương án hồ sơ và nhận đồng bộ trên DB tạm.
internal static partial class Program
{
    private static int _pass;
    private static int _fail;
    private static readonly StringBuilder Log = new StringBuilder();

    private static string BaseDir => AppDomain.CurrentDomain.BaseDirectory;

    private static string DataDir => Path.Combine(BaseDir, "Data");

    private static int Main()
    {
        Console.OutputEncoding = Encoding.UTF8;
        TestSheet();
        TestFold();
        TestSyncNames();
        TestStorage();
        TestSyncMerge();
        TestAssetScope();
        TestTemplateFile();
        TestReviewFixes();

        Line();
        Line($"KẾT QUẢ: {_pass} đạt, {_fail} không đạt");
        string reportPath = Path.Combine(BaseDir, "poc-report.txt");
        File.WriteAllText(reportPath, Log.ToString(), new UTF8Encoding(true));
        Console.WriteLine("Báo cáo: " + reportPath);
        return _fail == 0 ? 0 : 1;
    }

    // ------------------------------------------------------------------ tiện ích

    private static void Section(string title)
    {
        Line();
        Line(title);
    }

    private static void Line(string text = "")
    {
        Console.WriteLine(text);
        Log.AppendLine(text);
    }

    private static void Check(string name, bool ok, string detail)
    {
        if (ok)
        {
            _pass++;
        }
        else
        {
            _fail++;
        }
        Line("   [" + (ok ? "ĐẠT" : "LỖI") + "] " + name + (!ok && !string.IsNullOrEmpty(detail) ? " — " + detail : string.Empty));
    }

    private static void CheckText(string name, string actual, string expected)
    {
        Check(name + " = \"" + expected + "\"", actual == expected, "nhận \"" + actual + "\"");
    }
}
