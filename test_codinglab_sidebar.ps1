# Test CodingLab Sidebar Design
# Script để test giao diện sidebar mới

Write-Host "🎨 TESTING CODINGLAB SIDEBAR DESIGN" -ForegroundColor Cyan
Write-Host "====================================" -ForegroundColor Cyan

$mainFile = "GiaoDien\GD.Main\F_Main_Main.cs"

if (-not (Test-Path $mainFile)) {
    Write-Host "❌ Main file not found!" -ForegroundColor Red
    exit 1
}

Write-Host "📊 Analyzing CodingLab implementation..." -ForegroundColor Yellow

# Check if ModernSidebarHelper exists
$content = Get-Content $mainFile -Raw -Encoding UTF8

$features = @()

# Check for CodingLab features
if ($content -match "ModernSidebarHelper") {
    $features += "✅ ModernSidebarHelper class"
} else {
    $features += "❌ ModernSidebarHelper class"
}

if ($content -match "CreateCodingLabHeader") {
    $features += "✅ CodingLab header with logo"
} else {
    $features += "❌ CodingLab header"
}

if ($content -match "Color\.FromArgb\(31, 32, 35\)") {
    $features += "✅ CodingLab dark theme colors"
} else {
    $features += "❌ CodingLab colors"
}

if ($content -match "ApplyRoundedCorners.*20") {
    $features += "✅ Large rounded corners (20px)"
} else {
    $features += "❌ Rounded corners"
}

if ($content -match "CreateModernMenuButton") {
    $features += "✅ Modern menu buttons"
} else {
    $features += "❌ Modern menu buttons"
}

if ($content -match "Messages.*BackColor = Color\.White") {
    $features += "✅ Active state for selected item"
} else {
    $features += "❌ Active state"
}

if ($content -match "Height = 48") {
    $features += "✅ CodingLab button height (48px)"
} else {
    $features += "❌ Button height"
}

if ($content -match "yPosition \+= 52") {
    $features += "✅ CodingLab spacing (52px)"
} else {
    $features += "❌ Button spacing"
}

if ($content -match "GetIconForMenu") {
    $features += "✅ Icon mapping system"
} else {
    $features += "❌ Icon system"
}

if ($content -match "ApplyModernStyling") {
    $features += "✅ Modern styling applied"
} else {
    $features += "❌ Modern styling"
}

Write-Host "`n🔍 FEATURE ANALYSIS:" -ForegroundColor Green
Write-Host "===================" -ForegroundColor Green

foreach ($feature in $features) {
    if ($feature.StartsWith("✅")) {
        Write-Host $feature -ForegroundColor Green
    } else {
        Write-Host $feature -ForegroundColor Red
    }
}

# Count implemented features
$implemented = ($features | Where-Object { $_.StartsWith("✅") }).Count
$total = $features.Count
$percentage = [math]::Round(($implemented / $total) * 100, 1)

Write-Host "`n📈 IMPLEMENTATION STATUS:" -ForegroundColor Yellow
Write-Host "=========================" -ForegroundColor Yellow
Write-Host "Implemented: $implemented/$total features ($percentage%)" -ForegroundColor White

if ($percentage -ge 90) {
    Write-Host "🎉 EXCELLENT! CodingLab design is ready!" -ForegroundColor Green
} elseif ($percentage -ge 70) {
    Write-Host "👍 GOOD! Most features implemented." -ForegroundColor Yellow
} else {
    Write-Host "⚠️  NEEDS WORK! More features required." -ForegroundColor Red
}

Write-Host "`n🎨 CODINGLAB DESIGN FEATURES:" -ForegroundColor Cyan
Write-Host "=============================" -ForegroundColor Cyan
Write-Host "🌑 Dark theme: #1f2023 (31, 32, 35)" -ForegroundColor White
Write-Host "⚪ Active state: White background" -ForegroundColor White
Write-Host "🔘 Rounded corners: 20px radius" -ForegroundColor White
Write-Host "📏 Button height: 48px" -ForegroundColor White
Write-Host "📐 Button spacing: 52px" -ForegroundColor White
Write-Host "🎯 Hover color: #374151 (55, 65, 81)" -ForegroundColor White
Write-Host "📝 Text color: #9ca3af (156, 163, 175)" -ForegroundColor White
Write-Host "🔤 Font: Segoe UI" -ForegroundColor White

Write-Host "`n🚀 MENU ITEMS IMPLEMENTED:" -ForegroundColor Magenta
Write-Host "==========================" -ForegroundColor Magenta
Write-Host "⚏  Dashboard" -ForegroundColor White
Write-Host "👤 User" -ForegroundColor White
Write-Host "💬 Messages (Active)" -ForegroundColor Green
Write-Host "📈 Analytics" -ForegroundColor White
Write-Host "📁 File Manager" -ForegroundColor White
Write-Host "⚙️  Setting" -ForegroundColor White

Write-Host "`n🔧 BUILD INSTRUCTIONS:" -ForegroundColor Yellow
Write-Host "======================" -ForegroundColor Yellow
Write-Host "1. Build the project in Visual Studio" -ForegroundColor White
Write-Host "2. Run the application" -ForegroundColor White
Write-Host "3. The sidebar should show CodingLab design" -ForegroundColor White
Write-Host "4. Test hover effects and active states" -ForegroundColor White
Write-Host "5. Verify rounded corners and spacing" -ForegroundColor White

Write-Host "`n✨ EXPECTED RESULT:" -ForegroundColor Green
Write-Host "==================" -ForegroundColor Green
Write-Host "🎨 Modern dark sidebar with rounded corners" -ForegroundColor White
Write-Host "⚪ CodingLab logo in header" -ForegroundColor White
Write-Host "📱 Responsive menu items with icons" -ForegroundColor White
Write-Host "🎯 Smooth hover animations" -ForegroundColor White
Write-Host "✅ Active state highlighting" -ForegroundColor White
Write-Host "🚀 Performance optimized" -ForegroundColor White

Write-Host "`nPress any key to continue..." -ForegroundColor Gray
$null = $Host.UI.RawUI.ReadKey("NoEcho,IncludeKeyDown")