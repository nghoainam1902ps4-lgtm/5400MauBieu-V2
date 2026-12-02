// Advanced Sidebar Border Implementation
// Thêm vào F_Main_Main.cs để có nhiều tùy chọn border

// Enum để chọn kiểu border
public enum SidebarBorderStyle
{
    None,
    RightOnly,
    FullBorder,
    Shadow,
    Gradient,
    Rounded
}

// Properties để tùy chỉnh border
private SidebarBorderStyle _sidebarBorderStyle = SidebarBorderStyle.RightOnly;
private Color _sidebarBorderColor = Color.FromArgb(200, 200, 200);
private int _sidebarBorderThickness = 1;

// Phương thức Paint nâng cao
private void Sidebar_Paint_Advanced(object sender, PaintEventArgs e)
{
    Panel sidebar = sender as Panel;
    if (sidebar == null) return;

    Graphics g = e.Graphics;
    g.SmoothingMode = SmoothingMode.AntiAlias; // Làm mịn đường viền

    switch (_sidebarBorderStyle)
    {
        case SidebarBorderStyle.None:
            // Không vẽ border
            break;

        case SidebarBorderStyle.RightOnly:
            // Chỉ viền bên phải (mặc định)
            using (Pen borderPen = new Pen(_sidebarBorderColor, _sidebarBorderThickness))
            {
                g.DrawLine(borderPen, sidebar.Width - _sidebarBorderThickness, 0, 
                          sidebar.Width - _sidebarBorderThickness, sidebar.Height);
            }
            break;

        case SidebarBorderStyle.FullBorder:
            // Viền toàn bộ 4 cạnh
            using (Pen borderPen = new Pen(_sidebarBorderColor, _sidebarBorderThickness))
            {
                Rectangle rect = new Rectangle(0, 0, sidebar.Width - _sidebarBorderThickness, 
                                             sidebar.Height - _sidebarBorderThickness);
                g.DrawRectangle(borderPen, rect);
            }
            break;

        case SidebarBorderStyle.Shadow:
            // Viền với hiệu ứng shadow
            using (Pen shadowPen = new Pen(Color.FromArgb(30, 0, 0, 0), 3))
            {
                g.DrawLine(shadowPen, sidebar.Width, 1, sidebar.Width, sidebar.Height);
            }
            using (Pen borderPen = new Pen(_sidebarBorderColor, 1))
            {
                g.DrawLine(borderPen, sidebar.Width - 1, 0, sidebar.Width - 1, sidebar.Height);
            }
            break;

        case SidebarBorderStyle.Gradient:
            // Viền gradient từ nhạt đến đậm
            using (LinearGradientBrush gradientBrush = new LinearGradientBrush(
                new Point(0, 0), new Point(0, sidebar.Height),
                Color.FromArgb(50, _sidebarBorderColor), _sidebarBorderColor))
            {
                using (Pen gradientPen = new Pen(gradientBrush, _sidebarBorderThickness))
                {
                    g.DrawLine(gradientPen, sidebar.Width - _sidebarBorderThickness, 0, 
                              sidebar.Width - _sidebarBorderThickness, sidebar.Height);
                }
            }
            break;

        case SidebarBorderStyle.Rounded:
            // Viền với góc bo tròn
            using (Pen borderPen = new Pen(_sidebarBorderColor, _sidebarBorderThickness))
            {
                int radius = 15;
                
                // Vẽ viền bên phải (trừ góc)
                g.DrawLine(borderPen, sidebar.Width - _sidebarBorderThickness, radius, 
                          sidebar.Width - _sidebarBorderThickness, sidebar.Height - radius);
                
                // Vẽ góc trên bên phải
                g.DrawArc(borderPen, sidebar.Width - radius - _sidebarBorderThickness, 0, 
                         radius * 2, radius * 2, 0, 90);
                
                // Vẽ góc dưới bên phải
                g.DrawArc(borderPen, sidebar.Width - radius - _sidebarBorderThickness, 
                         sidebar.Height - radius * 2, radius * 2, radius * 2, 270, 90);
            }
            break;
    }
}

// Phương thức để thay đổi kiểu border
public void SetSidebarBorderStyle(SidebarBorderStyle style, Color? color = null, int thickness = 1)
{
    _sidebarBorderStyle = style;
    if (color.HasValue)
        _sidebarBorderColor = color.Value;
    _sidebarBorderThickness = thickness;
    
    _simpleSidebar?.Invalidate(); // Vẽ lại sidebar
}

// Ví dụ sử dụng:
// SetSidebarBorderStyle(SidebarBorderStyle.Shadow, Color.Gray, 1);
// SetSidebarBorderStyle(SidebarBorderStyle.Gradient, Color.FromArgb(150, 150, 150), 2);
// SetSidebarBorderStyle(SidebarBorderStyle.Rounded, Color.FromArgb(180, 180, 180), 1);