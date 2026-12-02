# Sidebar Border Guide
# Hướng dẫn chi tiết về cách thêm và tùy chỉnh đường viền cho sidebar

Write-Host "🎨 SIDEBAR BORDER CUSTOMIZATION GUIDE" -ForegroundColor Cyan
Write-Host "=====================================" -ForegroundColor Cyan

Write-Host "`n📋 CURRENT IMPLEMENTATION:" -ForegroundColor Yellow
Write-Host "===========================" -ForegroundColor Yellow

$borderCode = @"
// 1. Thêm Paint event cho sidebar
_simpleSidebar.Paint += Sidebar_Paint;

// 2. Phương thức vẽ đường viền custom
private void Sidebar_Paint(object sender, PaintEventArgs e)
{
    Panel sidebar = sender as Panel;
    Graphics g = e.Graphics;
    
    using (Pen borderPen = new Pen(Color.FromArgb(200, 200, 200), 1))
    {
        // Vẽ đường viền bên phải
        g.DrawLine(borderPen, sidebar.Width - 1, 0, sidebar.Width - 1, sidebar.Height);
    }
}
"@

Write-Host $borderCode -ForegroundColor Green

Write-Host "`n🎨 BORDER CUSTOMIZATION OPTIONS:" -ForegroundColor Magenta
Write-Host "=================================" -ForegroundColor Magenta

Write-Host "`n1️⃣ BORDER COLORS:" -ForegroundColor Yellow
Write-Host "=================" -ForegroundColor Yellow
Write-Host "• Color.FromArgb(200, 200, 200) - Light gray (current)" -ForegroundColor White
Write-Host "• Color.FromArgb(150, 150, 150) - Medium gray" -ForegroundColor White
Write-Host "• Color.FromArgb(100, 100, 100) - Dark gray" -ForegroundColor White
Write-Host "• Color.Silver - Standard silver" -ForegroundColor White
Write-Host "• Color.LightGray - Built-in light gray" -ForegroundColor White
Write-Host "• Color.FromArgb(220, 220, 220) - Very light gray" -ForegroundColor White

Write-Host "`n2️⃣ BORDER THICKNESS:" -ForegroundColor Yellow
Write-Host "====================" -ForegroundColor Yellow
Write-Host "• 1px - Thin line (current, recommended)" -ForegroundColor Green
Write-Host "• 2px - Medium line" -ForegroundColor White
Write-Host "• 3px - Thick line" -ForegroundColor White

Write-Host "`n3️⃣ BORDER POSITIONS:" -ForegroundColor Yellow
Write-Host "====================" -ForegroundColor Yellow

$positionExamples = @"
// Chỉ viền bên phải (current)
g.DrawLine(borderPen, sidebar.Width - 1, 0, sidebar.Width - 1, sidebar.Height);

// Viền bên trái
g.DrawLine(borderPen, 0, 0, 0, sidebar.Height);

// Viền trên
g.DrawLine(borderPen, 0, 0, sidebar.Width, 0);

// Viền dưới
g.DrawLine(borderPen, 0, sidebar.Height - 1, sidebar.Width, sidebar.Height - 1);

// Viền toàn bộ (4 cạnh)
Rectangle rect = new Rectangle(0, 0, sidebar.Width - 1, sidebar.Height - 1);
g.DrawRectangle(borderPen, rect);
"@

Write-Host $positionExamples -ForegroundColor Green

Write-Host "`n4️⃣ ADVANCED BORDER STYLES:" -ForegroundColor Yellow
Write-Host "===========================" -ForegroundColor Yellow

$advancedStyles = @"
// Đường viền có shadow effect
using (Pen shadowPen = new Pen(Color.FromArgb(50, 0, 0, 0), 2))
{
    g.DrawLine(shadowPen, sidebar.Width, 1, sidebar.Width, sidebar.Height);
}

// Đường viền gradient
using (LinearGradientBrush gradientBrush = new LinearGradientBrush(
    new Point(0, 0), new Point(0, sidebar.Height),
    Color.FromArgb(100, 200, 200, 200), Color.FromArgb(255, 200, 200, 200)))
{
    using (Pen gradientPen = new Pen(gradientBrush, 1))
    {
        g.DrawLine(gradientPen, sidebar.Width - 1, 0, sidebar.Width - 1, sidebar.Height);
    }
}

// Đường viền dashed (nét đứt)
borderPen.DashStyle = DashStyle.Dash;
g.DrawLine(borderPen, sidebar.Width - 1, 0, sidebar.Width - 1, sidebar.Height);
"@

Write-Host $advancedStyles -ForegroundColor Cyan

Write-Host "`n🔧 CUSTOMIZATION EXAMPLES:" -ForegroundColor Green
Write-Host "==========================" -ForegroundColor Green

Write-Host "`n📝 Example 1: Subtle Light Border" -ForegroundColor White
$example1 = @"
using (Pen borderPen = new Pen(Color.FromArgb(230, 230, 230), 1))
{
    g.DrawLine(borderPen, sidebar.Width - 1, 0, sidebar.Width - 1, sidebar.Height);
}
"@
Write-Host $example1 -ForegroundColor Gray

Write-Host "`n📝 Example 2: Dark Professional Border" -ForegroundColor White
$example2 = @"
using (Pen borderPen = new Pen(Color.FromArgb(120, 120, 120), 1))
{
    g.DrawLine(borderPen, sidebar.Width - 1, 0, sidebar.Width - 1, sidebar.Height);
}
"@
Write-Host $example2 -ForegroundColor Gray

Write-Host "`n📝 Example 3: Full Border with Rounded Corners Effect" -ForegroundColor White
$example3 = @"
// Vẽ viền với góc bo tròn
using (Pen borderPen = new Pen(Color.FromArgb(180, 180, 180), 1))
{
    // Viền bên phải
    g.DrawLine(borderPen, sidebar.Width - 1, 10, sidebar.Width - 1, sidebar.Height - 10);
    
    // Viền trên (với góc cong)
    g.DrawArc(borderPen, sidebar.Width - 20, 0, 20, 20, 0, 90);
    
    // Viền dưới (với góc cong)
    g.DrawArc(borderPen, sidebar.Width - 20, sidebar.Height - 20, 20, 20, 270, 90);
}
"@
Write-Host $example3 -ForegroundColor Gray

Write-Host "`n🎯 RECOMMENDED SETTINGS:" -ForegroundColor Yellow
Write-Host "========================" -ForegroundColor Yellow
Write-Host "For modern, clean appearance:" -ForegroundColor White
Write-Host "• Color: Color.FromArgb(220, 220, 220) - Very subtle" -ForegroundColor Green
Write-Host "• Thickness: 1px - Clean line" -ForegroundColor Green
Write-Host "• Position: Right border only - Separates from content" -ForegroundColor Green

Write-Host "`n🚀 HOW TO APPLY CHANGES:" -ForegroundColor Cyan
Write-Host "========================" -ForegroundColor Cyan
Write-Host "1. Modify the Sidebar_Paint method in F_Main_Main.cs" -ForegroundColor White
Write-Host "2. Change the Pen color and thickness as desired" -ForegroundColor White
Write-Host "3. Add/remove DrawLine calls for different border positions" -ForegroundColor White
Write-Host "4. Build and test the application" -ForegroundColor White

Write-Host "`n💡 TIPS:" -ForegroundColor Yellow
Write-Host "========" -ForegroundColor Yellow
Write-Host "• Use Paint event for smooth, flicker-free borders" -ForegroundColor White
Write-Host "• Always dispose Pen objects with 'using' statement" -ForegroundColor White
Write-Host "• Test different colors against your sidebar background" -ForegroundColor White
Write-Host "• Consider the overall UI theme when choosing colors" -ForegroundColor White

Write-Host "`n✨ CURRENT RESULT:" -ForegroundColor Green
Write-Host "==================" -ForegroundColor Green
Write-Host "Your sidebar now has a subtle right border that:" -ForegroundColor White
Write-Host "✅ Separates sidebar from main content" -ForegroundColor Green
Write-Host "✅ Uses light gray color for subtle appearance" -ForegroundColor Green
Write-Host "✅ Maintains clean, professional look" -ForegroundColor Green
Write-Host "✅ Redraws automatically when sidebar resizes" -ForegroundColor Green

Write-Host "`nPress any key to continue..." -ForegroundColor Gray
$null = $Host.UI.RawUI.ReadKey("NoEcho,IncludeKeyDown")