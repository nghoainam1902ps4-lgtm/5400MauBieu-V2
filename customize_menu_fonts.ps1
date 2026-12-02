# Customize Menu Fonts Script
# Hướng dẫn cách thay đổi font chữ của menu

Write-Host "🎨 MENU FONT CUSTOMIZATION GUIDE" -ForegroundColor Cyan
Write-Host "=================================" -ForegroundColor Cyan

$mainFile = "GiaoDien\GD.Main\F_Main_Main.cs"

if (-not (Test-Path $mainFile)) {
    Write-Host "❌ Main file not found!" -ForegroundColor Red
    exit 1
}

Write-Host "📊 Analyzing current font settings..." -ForegroundColor Yellow

$content = Get-Content $mainFile -Raw -Encoding UTF8

Write-Host "`n🎯 CURRENT FONT CONFIGURATION:" -ForegroundColor Green
Write-Host "===============================" -ForegroundColor Green

# Check for font constants
if ($content -match "private static readonly Font MENU_FONT = new Font\(`"([^`"]+)`", ([0-9.]+)F, FontStyle\.([^)]+)\)") {
    $menuFontFamily = $matches[1]
    $menuFontSize = $matches[2]
    $menuFontStyle = $matches[3]
    Write-Host "✅ Main Menu Font: $menuFontFamily, ${menuFontSize}pt, $menuFontStyle" -ForegroundColor White
} else {
    Write-Host "❌ Main Menu Font constant not found" -ForegroundColor Red
}

if ($content -match "private static readonly Font SUBMENU_FONT = new Font\(`"([^`"]+)`", ([0-9.]+)F, FontStyle\.([^)]+)\)") {
    $submenuFontFamily = $matches[1]
    $submenuFontSize = $matches[2]
    $submenuFontStyle = $matches[3]
    Write-Host "✅ Sub-menu Font: $submenuFontFamily, ${submenuFontSize}pt, $submenuFontStyle" -ForegroundColor White
} else {
    Write-Host "❌ Sub-menu Font constant not found" -ForegroundColor Red
}

if ($content -match "private static readonly Font SUBSUBMENU_FONT = new Font\(`"([^`"]+)`", ([0-9.]+)F, FontStyle\.([^)]+)\)") {
    $subsubmenuFontFamily = $matches[1]
    $subsubmenuFontSize = $matches[2]
    $subsubmenuFontStyle = $matches[3]
    Write-Host "✅ Sub-sub-menu Font: $subsubmenuFontFamily, ${subsubmenuFontSize}pt, $subsubmenuFontStyle" -ForegroundColor White
} else {
    Write-Host "❌ Sub-sub-menu Font constant not found" -ForegroundColor Red
}

Write-Host "`n📍 FONT CONSTANTS LOCATION:" -ForegroundColor Magenta
Write-Host "===========================" -ForegroundColor Magenta

Write-Host "`n📋 File: GiaoDien/GD.Main/F_Main_Main.cs" -ForegroundColor Yellow
Write-Host "Lines: ~118-122 (trong #region Layout Constants)" -ForegroundColor White

$currentConstants = @"
// Menu font settings
private static readonly Font MENU_FONT = new Font("Segoe UI", 11F, FontStyle.Regular);
private static readonly Font SUBMENU_FONT = new Font("Segoe UI", 10F, FontStyle.Regular);
private static readonly Font SUBSUBMENU_FONT = new Font("Segoe UI", 10F, FontStyle.Regular);
"@

Write-Host $currentConstants -ForegroundColor Green

Write-Host "`n🎨 FONT CUSTOMIZATION OPTIONS:" -ForegroundColor Yellow
Write-Host "===============================" -ForegroundColor Yellow

Write-Host "`n📌 Option 1: Modern Fonts (Recommended)" -ForegroundColor Cyan
$modernFonts = @"
// Modern, clean fonts
private static readonly Font MENU_FONT = new Font("Segoe UI", 11F, FontStyle.Regular);
private static readonly Font SUBMENU_FONT = new Font("Segoe UI", 10F, FontStyle.Regular);
private static readonly Font SUBSUBMENU_FONT = new Font("Segoe UI", 9F, FontStyle.Regular);
"@
Write-Host $modernFonts -ForegroundColor Green

Write-Host "`n📌 Option 2: Bold Main Menu" -ForegroundColor Cyan
$boldFonts = @"
// Bold main menu for emphasis
private static readonly Font MENU_FONT = new Font("Segoe UI", 11F, FontStyle.Bold);
private static readonly Font SUBMENU_FONT = new Font("Segoe UI", 10F, FontStyle.Regular);
private static readonly Font SUBSUBMENU_FONT = new Font("Segoe UI", 9F, FontStyle.Regular);
"@
Write-Host $boldFonts -ForegroundColor Green

Write-Host "`n📌 Option 3: Larger Fonts for Better Readability" -ForegroundColor Cyan
$largerFonts = @"
// Larger fonts for better readability
private static readonly Font MENU_FONT = new Font("Segoe UI", 12F, FontStyle.Regular);
private static readonly Font SUBMENU_FONT = new Font("Segoe UI", 11F, FontStyle.Regular);
private static readonly Font SUBSUBMENU_FONT = new Font("Segoe UI", 10F, FontStyle.Regular);
"@
Write-Host $largerFonts -ForegroundColor Green

Write-Host "`n📌 Option 4: Classic Windows Fonts" -ForegroundColor Cyan
$classicFonts = @"
// Classic Windows fonts
private static readonly Font MENU_FONT = new Font("Microsoft Sans Serif", 10F, FontStyle.Regular);
private static readonly Font SUBMENU_FONT = new Font("Microsoft Sans Serif", 9F, FontStyle.Regular);
private static readonly Font SUBSUBMENU_FONT = new Font("Microsoft Sans Serif", 8F, FontStyle.Regular);
"@
Write-Host $classicFonts -ForegroundColor Green

Write-Host "`n📌 Option 5: Professional Fonts" -ForegroundColor Cyan
$professionalFonts = @"
// Professional, business-like fonts
private static readonly Font MENU_FONT = new Font("Calibri", 11F, FontStyle.Regular);
private static readonly Font SUBMENU_FONT = new Font("Calibri", 10F, FontStyle.Regular);
private static readonly Font SUBSUBMENU_FONT = new Font("Calibri", 9F, FontStyle.Regular);
"@
Write-Host $professionalFonts -ForegroundColor Green

Write-Host "`n📌 Option 6: High Contrast" -ForegroundColor Cyan
$highContrastFonts = @"
// High contrast for accessibility
private static readonly Font MENU_FONT = new Font("Segoe UI", 12F, FontStyle.Bold);
private static readonly Font SUBMENU_FONT = new Font("Segoe UI", 11F, FontStyle.Bold);
private static readonly Font SUBSUBMENU_FONT = new Font("Segoe UI", 10F, FontStyle.Regular);
"@
Write-Host $highContrastFonts -ForegroundColor Green

Write-Host "`n🎯 AVAILABLE FONT FAMILIES:" -ForegroundColor Yellow
Write-Host "============================" -ForegroundColor Yellow

$fontFamilies = @"
Common Windows Fonts:
• "Segoe UI" - Modern Windows default (Recommended)
• "Microsoft Sans Serif" - Classic Windows
• "Arial" - Universal, clean
• "Calibri" - Professional, business
• "Tahoma" - Compact, readable
• "Verdana" - Web-safe, readable
• "Times New Roman" - Traditional, serif
• "Consolas" - Monospace (for technical apps)
• "Courier New" - Monospace, classic
"@

Write-Host $fontFamilies -ForegroundColor White

Write-Host "`n🎯 AVAILABLE FONT STYLES:" -ForegroundColor Yellow
Write-Host "==========================" -ForegroundColor Yellow

$fontStyles = @"
FontStyle Options:
• FontStyle.Regular - Normal text
• FontStyle.Bold - Bold text
• FontStyle.Italic - Italic text
• FontStyle.Underline - Underlined text
• FontStyle.Strikeout - Strikethrough text

Combined Styles:
• FontStyle.Bold | FontStyle.Italic - Bold and italic
• FontStyle.Bold | FontStyle.Underline - Bold and underlined
"@

Write-Host $fontStyles -ForegroundColor White

Write-Host "`n🎯 FONT SIZE RECOMMENDATIONS:" -ForegroundColor Yellow
Write-Host "==============================" -ForegroundColor Yellow

$sizeRecommendations = @"
Size Guidelines:
• Main Menu: 10-12pt (Current: 11pt)
• Sub-menu: 9-11pt (Current: 10pt)  
• Sub-sub-menu: 8-10pt (Current: 10pt)

For Different Screens:
• Small screens (1366x768): 9-10pt
• Standard screens (1920x1080): 10-11pt
• Large screens (2560x1440+): 11-12pt

For Accessibility:
• Minimum: 10pt for main menu
• Recommended: 11-12pt for better readability
• High contrast: Use Bold style
"@

Write-Host $sizeRecommendations -ForegroundColor White

Write-Host "`n🔧 HOW TO CHANGE FONTS:" -ForegroundColor Green
Write-Host "=======================" -ForegroundColor Green

$howToChange = @"
Step 1: Open F_Main_Main.cs
Step 2: Find the font constants (lines ~118-122)
Step 3: Replace with your preferred fonts
Step 4: Build and test the application

Example Change:
From: new Font("Segoe UI", 11F, FontStyle.Regular)
To:   new Font("Calibri", 12F, FontStyle.Bold)
"@

Write-Host $howToChange -ForegroundColor White

Write-Host "`n🎨 VISUAL PREVIEW:" -ForegroundColor Yellow
Write-Host "==================" -ForegroundColor Yellow

Write-Host "`n🔹 Current Layout with Segoe UI:" -ForegroundColor Cyan
$currentLayout = @"
┌─────────────────────────────────────────────────────────────────────────────┐
│                           SIDEBAR MENU                                     │
│  ┌─────────────────────────────────────────────────────────────────────┐    │
│  │ 📊 Q/L Dữ liệu          (Segoe UI, 11pt, Regular)                  │    │
│  │   ├─ Đăng ký CIF        (Segoe UI, 10pt, Regular)                  │    │
│  │   ├─ Mở tài khoản       (Segoe UI, 10pt, Regular)                  │    │
│  │   └─ Xử lý chứng từ     (Segoe UI, 10pt, Regular)                  │    │
│  │                                                                     │    │
│  │ 🔧 Tiện ích             (Segoe UI, 11pt, Regular)                  │    │
│  │   ├─ Backup Database    (Segoe UI, 10pt, Regular)                  │    │
│  │   └─ Clean Files        (Segoe UI, 10pt, Regular)                  │    │
│  │                                                                     │    │
│  │ ⚙️ Cài đặt              (Segoe UI, 11pt, Regular)                  │    │
│  │ ❓ Trợ giúp             (Segoe UI, 11pt, Regular)                  │    │
│  └─────────────────────────────────────────────────────────────────────┘    │
└─────────────────────────────────────────────────────────────────────────────┘
"@
Write-Host $currentLayout -ForegroundColor Blue

Write-Host "`n🔹 With Bold Main Menu:" -ForegroundColor Cyan
$boldLayout = @"
┌─────────────────────────────────────────────────────────────────────────────┐
│                           SIDEBAR MENU                                     │
│  ┌─────────────────────────────────────────────────────────────────────┐    │
│  │ 📊 Q/L Dữ liệu          (Segoe UI, 11pt, Bold)                     │    │
│  │   ├─ Đăng ký CIF        (Segoe UI, 10pt, Regular)                  │    │
│  │   ├─ Mở tài khoản       (Segoe UI, 10pt, Regular)                  │    │
│  │   └─ Xử lý chứng từ     (Segoe UI, 10pt, Regular)                  │    │
│  │                                                                     │    │
│  │ 🔧 Tiện ích             (Segoe UI, 11pt, Bold)                     │    │
│  │   ├─ Backup Database    (Segoe UI, 10pt, Regular)                  │    │
│  │   └─ Clean Files        (Segoe UI, 10pt, Regular)                  │    │
│  │                                                                     │    │
│  │ ⚙️ Cài đặt              (Segoe UI, 11pt, Bold)                     │    │
│  │ ❓ Trợ giúp             (Segoe UI, 11pt, Bold)                     │    │
│  └─────────────────────────────────────────────────────────────────────┘    │
└─────────────────────────────────────────────────────────────────────────────┘
"@
Write-Host $boldLayout -ForegroundColor Blue

Write-Host "`n🚀 TESTING INSTRUCTIONS:" -ForegroundColor Green
Write-Host "========================" -ForegroundColor Green

$testingInstructions = @"
1. Make font changes in F_Main_Main.cs
2. Build the application (Ctrl+Shift+B)
3. Run the application (F5)
4. Check menu appearance:
   • Main menu buttons
   • Sub-menu items (hover over main menu)
   • Sub-sub-menu items (hover over sub-menu)
5. Test on different screen sizes
6. Verify readability and aesthetics
7. Adjust sizes if needed
"@

Write-Host $testingInstructions -ForegroundColor White

Write-Host "`n💡 BEST PRACTICES:" -ForegroundColor Yellow
Write-Host "==================" -ForegroundColor Yellow

$bestPractices = @"
✅ Use consistent font families across all menu levels
✅ Decrease font size for deeper menu levels (hierarchy)
✅ Test on different screen resolutions
✅ Consider accessibility (minimum 10pt size)
✅ Use system fonts for better performance
✅ Avoid too many different font styles
✅ Test with long menu text
✅ Ensure good contrast with background colors
"@

Write-Host $bestPractices -ForegroundColor White

Write-Host "`n🎉 FONT CUSTOMIZATION READY!" -ForegroundColor Green
Write-Host "=============================" -ForegroundColor Green

Write-Host "You can now easily customize menu fonts by editing the constants in F_Main_Main.cs!" -ForegroundColor White
Write-Host "All menu levels will automatically use the new fonts." -ForegroundColor White

Write-Host "`nPress any key to continue..." -ForegroundColor Gray
$null = $Host.UI.RawUI.ReadKey("NoEcho,IncludeKeyDown")