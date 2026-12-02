# Debug Separator Visibility Script
# Kiểm tra và debug tại sao separator không hiển thị

Write-Host "🔍 DEBUGGING SEPARATOR VISIBILITY ISSUES" -ForegroundColor Red
Write-Host "=========================================" -ForegroundColor Red

$mainFile = "GiaoDien\GD.Main\F_Main_Main.cs"

if (-not (Test-Path $mainFile)) {
    Write-Host "❌ Main file not found!" -ForegroundColor Red
    exit 1
}

Write-Host "🔧 Analyzing separator implementation..." -ForegroundColor Yellow

$content = Get-Content $mainFile -Raw -Encoding UTF8

Write-Host "`n🔍 CURRENT SEPARATOR CONFIGURATION:" -ForegroundColor Cyan
Write-Host "===================================" -ForegroundColor Cyan

# Check current separator settings
if ($content -match "headerSeparator\.Height = (\d+)") {
    $headerHeight = $matches[1]
    Write-Host "📏 Header separator height: $headerHeight px" -ForegroundColor White
} else {
    Write-Host "❌ Header separator height not found" -ForegroundColor Red
}

if ($content -match "footerSeparator\.Height = (\d+)") {
    $footerHeight = $matches[1]
    Write-Host "📏 Footer separator height: $footerHeight px" -ForegroundColor White
} else {
    Write-Host "❌ Footer separator height not found" -ForegroundColor Red
}

if ($content -match "headerSeparator\.BackColor = Color\.(\w+)") {
    $headerColor = $matches[1]
    Write-Host "🎨 Header separator color: $headerColor" -ForegroundColor White
} else {
    Write-Host "❌ Header separator color not found" -ForegroundColor Red
}

if ($content -match "footerSeparator\.BackColor = Color\.(\w+)") {
    $footerColor = $matches[1]
    Write-Host "🎨 Footer separator color: $footerColor" -ForegroundColor White
} else {
    Write-Host "❌ Footer separator color not found" -ForegroundColor Red
}

Write-Host "`n🚨 POTENTIAL ISSUES & SOLUTIONS:" -ForegroundColor Red
Write-Host "=================================" -ForegroundColor Red

Write-Host "1. COLOR CONTRAST ISSUE:" -ForegroundColor Yellow
Write-Host "   Problem: Gray separator on light blue background may not be visible" -ForegroundColor White
Write-Host "   Solution: Use darker color like Color.Black or Color.DarkGray" -ForegroundColor Green

Write-Host "`n2. HEIGHT TOO SMALL:" -ForegroundColor Yellow
Write-Host "   Problem: 1-2px height may be too thin to see" -ForegroundColor White
Write-Host "   Solution: Increase to 3-5px for testing" -ForegroundColor Green

Write-Host "`n3. DOCKING ORDER ISSUE:" -ForegroundColor Yellow
Write-Host "   Problem: Controls added in wrong order may overlap" -ForegroundColor White
Write-Host "   Solution: Add separators after their related panels" -ForegroundColor Green

Write-Host "`n4. SIDEBAR BACKGROUND ISSUE:" -ForegroundColor Yellow
Write-Host "   Problem: Sidebar background color may hide separators" -ForegroundColor White
Write-Host "   Current sidebar background: Color.FromArgb(235, 243, 255)" -ForegroundColor White
Write-Host "   Solution: Use contrasting colors" -ForegroundColor Green

Write-Host "`n🔧 RECOMMENDED FIXES:" -ForegroundColor Cyan
Write-Host "=====================" -ForegroundColor Cyan

$fixedCode = @"
// IMPROVED SEPARATOR CODE:

// Header separator - highly visible
var headerSeparator = new Panel();
headerSeparator.Height = 5; // Thicker for visibility
headerSeparator.BackColor = Color.Black; // High contrast
headerSeparator.Dock = DockStyle.Top;
headerSeparator.Margin = new Padding(0);

// Footer separator - highly visible  
var footerSeparator = new Panel();
footerSeparator.Height = 5; // Thicker for visibility
footerSeparator.BackColor = Color.Black; // High contrast
footerSeparator.Dock = DockStyle.Bottom;
footerSeparator.Margin = new Padding(0);
"@

Write-Host $fixedCode -ForegroundColor Green

Write-Host "`n🎨 COLOR ALTERNATIVES:" -ForegroundColor Magenta
Write-Host "======================" -ForegroundColor Magenta
Write-Host "• Color.Black - Maximum contrast" -ForegroundColor White
Write-Host "• Color.DarkGray - Strong contrast" -ForegroundColor White
Write-Host "• Color.FromArgb(100, 100, 100) - Medium gray" -ForegroundColor White
Write-Host "• Color.FromArgb(50, 50, 50) - Dark gray" -ForegroundColor White
Write-Host "• Color.Navy - Dark blue for accent" -ForegroundColor White

Write-Host "`n📐 SIZE RECOMMENDATIONS:" -ForegroundColor Yellow
Write-Host "========================" -ForegroundColor Yellow
Write-Host "• Height = 1px - Subtle line (may be invisible)" -ForegroundColor Gray
Write-Host "• Height = 2px - Thin line (barely visible)" -ForegroundColor Gray
Write-Host "• Height = 3px - Visible line (recommended minimum)" -ForegroundColor Green
Write-Host "• Height = 5px - Clear line (good for testing)" -ForegroundColor Green
Write-Host "• Height = 8px - Thick line (very obvious)" -ForegroundColor Yellow

Write-Host "`n🔍 DEBUGGING STEPS:" -ForegroundColor Cyan
Write-Host "==================" -ForegroundColor Cyan
Write-Host "1. Build and run the application" -ForegroundColor White
Write-Host "2. If separators still not visible:" -ForegroundColor White
Write-Host "   a. Increase height to 10px temporarily" -ForegroundColor Gray
Write-Host "   b. Change color to Color.Red for testing" -ForegroundColor Gray
Write-Host "   c. Check if panels are actually being added" -ForegroundColor Gray
Write-Host "3. Once visible, adjust height and color to desired appearance" -ForegroundColor White

Write-Host "`n⚡ QUICK TEST FIX:" -ForegroundColor Green
Write-Host "=================" -ForegroundColor Green
Write-Host "Replace separator colors with Color.Red and height with 10px" -ForegroundColor White
Write-Host "This will make them impossible to miss!" -ForegroundColor White

Write-Host "`nPress any key to continue..." -ForegroundColor Gray
$null = $Host.UI.RawUI.ReadKey("NoEcho,IncludeKeyDown")