# Custom TabControl Spacing Script
# Hướng dẫn điều chỉnh khoảng cách trên, dưới, trái, phải của TabControl

Write-Host "📐 CUSTOM TABCONTROL SPACING GUIDE" -ForegroundColor Cyan
Write-Host "===================================" -ForegroundColor Cyan

$mainFile = "GiaoDien\GD.Main\F_Main_Main.cs"

if (-not (Test-Path $mainFile)) {
    Write-Host "❌ Main file not found!" -ForegroundColor Red
    exit 1
}

Write-Host "📊 Analyzing TabControl spacing implementation..." -ForegroundColor Yellow

$content = Get-Content $mainFile -Raw -Encoding UTF8

Write-Host "`n🔧 CURRENT SPACING CONSTANTS:" -ForegroundColor Cyan
Write-Host "==============================" -ForegroundColor Cyan

$spacingConstants = @()

# Check for TABCONTROL_LEFT_SPACING
if ($content -match "private const int TABCONTROL_LEFT_SPACING = (\d+)") {
    $leftValue = $matches[1]
    $spacingConstants += "✅ TABCONTROL_LEFT_SPACING = $leftValue px (khoảng cách từ sidebar)"
} else {
    $spacingConstants += "❌ TABCONTROL_LEFT_SPACING constant missing"
}

# Check for TABCONTROL_RIGHT_SPACING
if ($content -match "private const int TABCONTROL_RIGHT_SPACING = (\d+)") {
    $rightValue = $matches[1]
    $spacingConstants += "✅ TABCONTROL_RIGHT_SPACING = $rightValue px (khoảng cách bên phải)"
} else {
    $spacingConstants += "❌ TABCONTROL_RIGHT_SPACING constant missing"
}

# Check for TABCONTROL_TOP_SPACING
if ($content -match "private const int TABCONTROL_TOP_SPACING = (\d+)") {
    $topValue = $matches[1]
    $spacingConstants += "✅ TABCONTROL_TOP_SPACING = $topValue px (khoảng cách từ menu/header)"
} else {
    $spacingConstants += "❌ TABCONTROL_TOP_SPACING constant missing"
}

# Check for TABCONTROL_BOTTOM_SPACING
if ($content -match "private const int TABCONTROL_BOTTOM_SPACING = (\d+)") {
    $bottomValue = $matches[1]
    $spacingConstants += "✅ TABCONTROL_BOTTOM_SPACING = $bottomValue px (khoảng cách từ bottom panel)"
} else {
    $spacingConstants += "❌ TABCONTROL_BOTTOM_SPACING constant missing"
}

foreach ($constant in $spacingConstants) {
    if ($constant.StartsWith("✅")) {
        Write-Host $constant -ForegroundColor Green
    } else {
        Write-Host $constant -ForegroundColor Red
    }
}

Write-Host "`n📍 VỊ TRÍ CÁC CONSTANTS:" -ForegroundColor Magenta
Write-Host "========================" -ForegroundColor Magenta

Write-Host "`n📋 File: GiaoDien/GD.Main/F_Main_Main.cs" -ForegroundColor Yellow
Write-Host "Dòng ~113-116:" -ForegroundColor White

$constantsCode = @"
// Custom TabControl spacing settings - có thể điều chỉnh
private const int TABCONTROL_LEFT_SPACING = 5;   // Khoảng cách bên trái TabControl (từ sidebar)
private const int TABCONTROL_RIGHT_SPACING = 5;  // Khoảng cách bên phải TabControl
private const int TABCONTROL_TOP_SPACING = 0;    // Khoảng cách phía trên TabControl (từ menu/header)
private const int TABCONTROL_BOTTOM_SPACING = 0; // Khoảng cách phía dưới TabControl (từ bottom panel)
"@

Write-Host $constantsCode -ForegroundColor Green

Write-Host "`n📐 VISUAL LAYOUT EXPLANATION:" -ForegroundColor Yellow
Write-Host "=============================" -ForegroundColor Yellow

Write-Host "`n🎯 Current Layout with Spacing:" -ForegroundColor Cyan

$layoutDiagram = @"
┌─────────────────────────────────────────────────────────────────────────────┐
│                           FORM WINDOW                                      │
│  ┌─────────────────────────────────────────────────────────────────────┐    │
│  │                        MENU BAR                                     │    │
│  └─────────────────────────────────────────────────────────────────────┘    │
│  ↕ TABCONTROL_TOP_SPACING (0px)                                             │
│┌──────────────────┐ ↔ TABCONTROL_LEFT_SPACING (5px)                         │
││     SIDEBAR      │ ┌─────────────────────────────────────────────────┐     │
││  • Q/L Dữ liệu   │ │                                                 │     │
││  • Tiện ích      │ │              TAB CONTROL                        │ ↔   │
││  • Cài đặt       │ │                                                 │ T   │
││  • Trợ giúp      │ │  ┌─────────────────────────────────────────┐    │ A   │
│└──────────────────┘ │  │           TAB CONTENT                   │    │ B   │
│                     │  │  • Đăng ký Cif, mở tài khoản...        │    │ C   │
│                     │  │  • Đăng ký CIF, mở tài khoản...        │    │ O   │
│                     │  │  • Xử lý, luân chuyển chứng từ...      │    │ N   │
│                     │  │  • Thông báo biến động số dư...        │    │ T   │
│                     │  │  • Ngân hàng điện tử...                │    │ R   │
│                     │  └─────────────────────────────────────────┘    │ O   │
│                     └─────────────────────────────────────────────────┘ L   │
│                                                                         _   │
│                     ↕ TABCONTROL_BOTTOM_SPACING (0px)                   R   │
│  ┌─────────────────────────────────────────────────────────────────────┐ I   │
│  │                      BOTTOM PANEL                                   │ G   │
│  │  Ngày giao dịch: 05/08/2025    Version    Status                    │ H   │
│  └─────────────────────────────────────────────────────────────────────┘ T   │
│                                                                         _   │
│                                                                         S   │
│                                                                         P   │
│                                                                         A   │
│                                                                         C   │
│                                                                         I   │
│                                                                         N   │
│                                                                         G   │
│                                                                         (   │
│                                                                         5   │
│                                                                         p   │
│                                                                         x   │
│                                                                         )   │
└─────────────────────────────────────────────────────────────────────────────┘
"@

Write-Host $layoutDiagram -ForegroundColor Blue

Write-Host "`n🔧 SPACING CUSTOMIZATION OPTIONS:" -ForegroundColor Cyan
Write-Host "==================================" -ForegroundColor Cyan

Write-Host "`n📌 Option 1: Tăng khoảng cách trên và dưới" -ForegroundColor Yellow
$option1 = @"
private const int TABCONTROL_TOP_SPACING = 10;    // Thêm 10px phía trên
private const int TABCONTROL_BOTTOM_SPACING = 10; // Thêm 10px phía dưới
"@
Write-Host $option1 -ForegroundColor Green

Write-Host "`n📌 Option 2: Tăng khoảng cách trái và phải" -ForegroundColor Yellow
$option2 = @"
private const int TABCONTROL_LEFT_SPACING = 10;   // Tăng từ 5px lên 10px
private const int TABCONTROL_RIGHT_SPACING = 15;  // Tăng từ 5px lên 15px
"@
Write-Host $option2 -ForegroundColor Green

Write-Host "`n📌 Option 3: Loại bỏ tất cả spacing" -ForegroundColor Yellow
$option3 = @"
private const int TABCONTROL_LEFT_SPACING = 0;    // Sát sidebar
private const int TABCONTROL_RIGHT_SPACING = 0;   // Sát edge
private const int TABCONTROL_TOP_SPACING = 0;     // Sát menu
private const int TABCONTROL_BOTTOM_SPACING = 0;  // Sát bottom panel
"@
Write-Host $option3 -ForegroundColor Green

Write-Host "`n📌 Option 4: Spacing lớn cho layout thoáng" -ForegroundColor Yellow
$option4 = @"
private const int TABCONTROL_LEFT_SPACING = 15;   // Spacing lớn từ sidebar
private const int TABCONTROL_RIGHT_SPACING = 15;  // Spacing lớn bên phải
private const int TABCONTROL_TOP_SPACING = 15;    // Spacing lớn phía trên
private const int TABCONTROL_BOTTOM_SPACING = 15; // Spacing lớn phía dưới
"@
Write-Host $option4 -ForegroundColor Green

Write-Host "`n📌 Option 5: Asymmetric spacing" -ForegroundColor Yellow
$option5 = @"
private const int TABCONTROL_LEFT_SPACING = 3;    // Gần sidebar
private const int TABCONTROL_RIGHT_SPACING = 20;  // Xa edge phải
private const int TABCONTROL_TOP_SPACING = 5;     // Gần menu
private const int TABCONTROL_BOTTOM_SPACING = 2;  // Gần bottom panel
"@
Write-Host $option5 -ForegroundColor Green

Write-Host "`n🎯 VISUAL EFFECTS OF DIFFERENT SPACING:" -ForegroundColor Yellow
Write-Host "=======================================" -ForegroundColor Yellow

Write-Host "`n🔹 With Large Spacing (15px all around):" -ForegroundColor Cyan
$largeSpacing = @"
┌──────────────────┐     ┌─────────────────────────────────────┐     
│     SIDEBAR      │ 15px│                                     │ 15px
│  • Q/L Dữ liệu   │     │              TAB CONTROL            │     
│  • Tiện ích      │     │                                     │     
│  • Cài đặt       │     │  ┌─────────────────────────────┐    │     
│  • Trợ giúp      │     │  │       TAB CONTENT           │    │     
└──────────────────┘     │  │  • More breathing room      │    │     
                         │  │  • Cleaner appearance       │    │     
                         │  │  • Better visual separation │    │     
                         │  └─────────────────────────────┘    │     
                         └─────────────────────────────────────┘     
                                        ↕ 15px spacing
"@
Write-Host $largeSpacing -ForegroundColor Blue

Write-Host "`n🔹 With No Spacing (0px all around):" -ForegroundColor Cyan
$noSpacing = @"
┌──────────────────┐┌─────────────────────────────────────────────┐
│     SIDEBAR      ││                                             │
│  • Q/L Dữ liệu   ││              TAB CONTROL                    │
│  • Tiện ích      ││                                             │
│  • Cài đặt       ││  ┌─────────────────────────────────────┐    │
│  • Trợ giúp      ││  │           TAB CONTENT               │    │
└──────────────────┘│  │  • Maximum space utilization       │    │
                    │  │  • Compact layout                   │    │
                    │  │  • No wasted space                  │    │
                    │  └─────────────────────────────────────┘    │
                    └─────────────────────────────────────────────┘
"@
Write-Host $noSpacing -ForegroundColor Blue

Write-Host "`n🚀 TESTING INSTRUCTIONS:" -ForegroundColor Yellow
Write-Host "========================" -ForegroundColor Yellow
Write-Host "1. Chỉnh sửa các constants trong F_Main_Main.cs (dòng ~113-116)" -ForegroundColor White
Write-Host "2. Build và chạy ứng dụng" -ForegroundColor White
Write-Host "3. Kiểm tra spacing trên, dưới, trái, phải của TabControl" -ForegroundColor White
Write-Host "4. Test với sidebar collapsed và expanded" -ForegroundColor White
Write-Host "5. Test form resize để đảm bảo responsive" -ForegroundColor White
Write-Host "6. Điều chỉnh values cho đến khi đạt layout mong muốn" -ForegroundColor White

Write-Host "`n📊 EXPECTED RESULTS:" -ForegroundColor Green
Write-Host "====================" -ForegroundColor Green
Write-Host "✅ TabControl có khoảng cách custom ở tất cả 4 phía" -ForegroundColor White
Write-Host "✅ Spacing điều chỉnh được theo constants" -ForegroundColor White
Write-Host "✅ Layout responsive khi sidebar toggle" -ForegroundColor White
Write-Host "✅ Layout responsive khi form resize" -ForegroundColor White
Write-Host "✅ Không overlap với các components khác" -ForegroundColor White

Write-Host "`n🔧 IMPLEMENTATION DETAILS:" -ForegroundColor Cyan
Write-Host "===========================" -ForegroundColor Cyan

$implementationDetails = @"
Cách hoạt động:

1. Left Spacing:
   leftMargin = sidebarWidth + TABCONTROL_LEFT_SPACING
   _tab.Location.X = leftMargin

2. Right Spacing:
   _tab.Width = formWidth - leftMargin - TABCONTROL_RIGHT_SPACING

3. Top Spacing:
   topPosition = menuBottom + TABCONTROL_TOP_SPACING
   _tab.Location.Y = topPosition

4. Bottom Spacing:
   bottomConstraint = bottomPanelTop - TABCONTROL_BOTTOM_SPACING
   _tab.Height = bottomConstraint - topPosition

5. Dynamic Adjustment:
   - Tự động tính toán lại khi sidebar toggle
   - Tự động tính toán lại khi form resize
   - Duy trì spacing constants trong mọi trường hợp
"@

Write-Host $implementationDetails -ForegroundColor Green

Write-Host "`n💡 SPACING RECOMMENDATIONS:" -ForegroundColor Yellow
Write-Host "============================" -ForegroundColor Yellow

$recommendations = @"
• For clean, modern look: 10-15px all around
• For maximum space utilization: 0-5px all around
• For balanced layout: 5px left/right, 10px top/bottom
• For breathing room: 15px top/bottom, 10px left/right
• For compact design: 3px left/right, 5px top/bottom
"@

Write-Host $recommendations -ForegroundColor Green

Write-Host "`n🔍 TROUBLESHOOTING:" -ForegroundColor Yellow
Write-Host "==================" -ForegroundColor Yellow

Write-Host "`n📌 If spacing doesn't apply:" -ForegroundColor Red
Write-Host "   • Make sure to rebuild the application" -ForegroundColor White
Write-Host "   • Check if AdjustMainContentForSidebar() is being called" -ForegroundColor White
Write-Host "   • Verify constants are being used in calculations" -ForegroundColor White

Write-Host "`n📌 If layout looks wrong:" -ForegroundColor Red
Write-Host "   • Check if values are too large for form size" -ForegroundColor White
Write-Host "   • Ensure positive values for spacing" -ForegroundColor White
Write-Host "   • Test with different form sizes" -ForegroundColor White

Write-Host "`n✨ BENEFITS OF CUSTOM SPACING:" -ForegroundColor Green
Write-Host "===============================" -ForegroundColor Green
Write-Host "• ✅ Full control over TabControl positioning" -ForegroundColor White
Write-Host "• ✅ Easy to adjust without hunting through code" -ForegroundColor White
Write-Host "• ✅ Consistent spacing across all scenarios" -ForegroundColor White
Write-Host "• ✅ Professional, polished appearance" -ForegroundColor White
Write-Host "• ✅ Responsive design that adapts to changes" -ForegroundColor White

Write-Host "`nPress any key to continue..." -ForegroundColor Gray
$null = $Host.UI.RawUI.ReadKey("NoEcho,IncludeKeyDown")