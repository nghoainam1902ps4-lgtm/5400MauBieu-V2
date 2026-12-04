using System.Drawing;
using System.Windows.Forms;
using Controls.Forms;
using Controls.Helpers;

namespace GD.PhuongAn;

// Hộp thoại nhỏ của tính năng Phương án theo kiểu form chung của app (thanh tiêu đề SunnyUI, nền trắng).
// width / height: vùng nội dung bên dưới thanh tiêu đề (chưa nhân DPI).
internal class PaDialog : BaseForm
{
	public PaDialog(string title, int width, int height)
	{
		// BaseForm gán Owner = màn hình chính. ShowDialog(owner) đổi Owner sang cửa sổ đang mở rồi khi đóng trả lại
		// màn hình chính, lúc đó WinForms báo "circular control reference" (cửa sổ đang mở cũng thuộc màn hình chính).
		// Hộp nhỏ luôn được mở với owner cụ thể nên bỏ Owner mặc định.
		Owner = null;
		Text = title;
		MaximizeBox = false;
		MinimizeBox = false;
		StartPosition = FormStartPosition.CenterParent;
		Font = new Font(AppTheme.FontName, 10.5f);
		// Padding.Top (mặc định của BaseForm) đã gồm thanh tiêu đề và khoảng chừa dưới nó.
		Size = new Size(DpiHelper.Scale(width), Padding.Top + DpiHelper.Scale(height));
		Padding = new Padding(DpiHelper.Scale(12), Padding.Top + DpiHelper.Scale(6), DpiHelper.Scale(12), DpiHelper.Scale(10));
	}
}
