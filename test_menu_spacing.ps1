# Test Menu Spacing Script
# Kiểm tra và hướng dẫn điều chỉnh khoảng cách giữa sidebar và submenus

Write-Host "📏 TESTING MENU SPACING CUSTOMIZATION" -ForegroundColor Cyan
Write-Host "======================================" -ForegroundColor Cyan

$mainFile = "GiaoDien\GD.Main\F_Main_Main.cs"

if (-not (Test-Path $mainFile)) {
    Write-Host "❌ Main file not found!" -ForegroundColor Red
    exit 1
}

Write-Host "📊 Analyzing menu spacing implementation..." -ForegroundColor Yellow

$content = Get-Content $mainFile -Raw -Encoding UTF8

Write-Host "`n🔧 CURRENT IMPLEMENTATION:" -ForegroundColor Cyan
Write-Host "===========================" -ForegroundColor Cyan

$features = @()

# Check for SUBMENU_HORIZONTAL_OFFSET constant
if ($content -match "private const int SUBMENU_HORIZONTAL_OFFSET = 0") {
    $features += "✅ SUBMENU_HORIZONTAL_OFFSET constant defined (value: 0)"
} else {
    $features += "❌ SUBMENU_HORIZONTAL_OFFSET constant missing"
}

# Check for SUBSUBMENU_HORIZONTAL_OFFSET constant
if ($content -match "private const int SUBSUBMENU_HORIZONTAL_OFFSET = 0") {
    $features += "✅ SUBSUBMENU_HORIZONTAL_OFFSET constant defined (value: 0)"
} else {
    $features += "❌ SUBSUBMENU_HORIZONTAL_OFFSET constant missing"
}

# Check for usage in submenu positioning
if ($content -match "_simpleSidebar\.Width \+ SUBMENU_HORIZONTAL_OFFSET") {
    $features += "✅ SUBMENU_HORIZONTAL_OFFSET used in submenu positioning"
} else {
    $features += "❌ SUBMENU_HORIZONTAL_OFFSET not used in positioning"
}

# Check for usage in sub-submenu positioning
if ($content -match "_subMenuPanel\.Right \+ SUBSUBMENU_HORIZONTAL_OFFSET") {
    $features += "✅ SUBSUBMENU_HORIZONTAL_OFFSET used in sub-submenu positioning"
} else {
    $features += "❌ SUBSUBMENU_HORIZONTAL_OFFSET not used in positioning"
}

# Check for custom spacing comments
if ($content -match "Custom spacing" -and $content -match "có thể điều chỉnh") {
    $features += "✅ Custom spacing comments added for clarity"
} else {
    $features += "❌ Custom spacing comments missing"
}

foreach ($feature in $features) {
    if ($feature.StartsWith("✅")) {
        Write-Host $feature -ForegroundColor Green
    } else {
        Write-Host $feature -ForegroundColor Red
    }
}

Write-Host "`n📏 SPACING CONFIGURATION:" -ForegroundColor Magenta
Write-Host "=========================" -ForegroundColor Magenta

Write-Host "`n🔧 Current Settings:" -ForegroundColor Yellow
Write-Host "   • SUBMENU_HORIZONTAL_OFFSET = 0 (sidebar → submenu)" -ForegroundColor Green
Write-Host "   • SUBSUBMENU_HORIZONTAL_OFFSET = 0 (submenu → sub-submenu)" -ForegroundColor Green
Write-Host "   • Result: No gaps, menus touch each other" -ForegroundColor White

Write-Host "`n📐 VISUAL LAYOUT WITH CURRENT SETTINGS:" -ForegroundColor Yellow
Write-Host "========================================" -ForegroundColor Yellow

Write-Host "`n🎯 No Gap Layout (Current):" -ForegroundColor Green
Write-Host "┌─────────────┐┌─────────────────┐┌───────────────────┐" -ForegroundColor Blue
Write-Host "│ SIDEBAR     ││ SUBMENU         ││ SUB-SUBMENU       │" -ForegroundColor White
Write-Host "│ • Q/L Dữ... ││ • Item 1        ││ • SubSub 1        │" -ForegroundColor White
Write-Host "│ • Tiện ích  ││ • Item 2        ││ • SubSub 2        │" -ForegroundColor White
Write-Host "│ • Cài đặt   ││ • Item 3        ││ • SubSub 3        │" -ForegroundColor White
Write-Host "└─────────────┘└─────────────────┘└───────────────────┘" -ForegroundColor Blue
Write-Host "               ↑                  ↑" -ForegroundColor Red
Write-Host "               0px gap            0px gap" -ForegroundColor Red

Write-Host "`n🔧 CUSTOMIZATION OPTIONS:" -ForegroundColor Cyan
Write-Host "=========================" -ForegroundColor Cyan

Write-Host "`n📋 To Add Spacing Between Menus:" -ForegroundColor Yellow
Write-Host "Change the constant values in F_Main_Main.cs:" -ForegroundColor White

$spacingOptions = @"
// Example spacing configurations:

// Option 1: Small gaps (2px)
private const int SUBMENU_HORIZONTAL_OFFSET = 2;
private const int SUBSUBMENU_HORIZONTAL_OFFSET = 2;

// Option 2: Medium gaps (5px)
private const int SUBMENU_HORIZONTAL_OFFSET = 5;
private const int SUBSUBMENU_HORIZONTAL_OFFSET = 5;

// Option 3: Large gaps (10px)
private const int SUBMENU_HORIZONTAL_OFFSET = 10;
private const int SUBSUBMENU_HORIZONTAL_OFFSET = 10;

// Option 4: Different gaps for each level
private const int SUBMENU_HORIZONTAL_OFFSET = 3;
private const int SUBSUBMENU_HORIZONTAL_OFFSET = 7;

// Option 5: Negative values for overlap (advanced)
private const int SUBMENU_HORIZONTAL_OFFSET = -1;
private const int SUBSUBMENU_HORIZONTAL_OFFSET = -1;
"@

Write-Host $spacingOptions -ForegroundColor Green

Write-Host "`n📐 VISUAL EXAMPLES:" -ForegroundColor Yellow
Write-Host "==================" -ForegroundColor Yellow

Write-Host "`n🔹 With 5px Gaps:" -ForegroundColor Cyan
Write-Host "┌─────────────┐     ┌─────────────────┐     ┌───────────────────┐" -ForegroundColor Blue
Write-Host "│ SIDEBAR     │     │ SUBMENU         │     │ SUB-SUBMENU       │" -ForegroundColor White
Write-Host "│ • Q/L Dữ... │     │ • Item 1        │     │ • SubSub 1        │" -ForegroundColor White
Write-Host "│ • Tiện ích  │     │ • Item 2        │     │ • SubSub 2        │" -ForegroundColor White
Write-Host "└─────────────┘     └─────────────────┘     └───────────────────┘" -ForegroundColor Blue
Write-Host "               ↑                       ↑" -ForegroundColor Red
Write-Host "               5px gap                 5px gap" -ForegroundColor Red

Write-Host "`n🔹 With -1px Overlap:" -ForegroundColor Cyan
Write-Host "┌─────────────┐" -ForegroundColor Blue
Write-Host "│ SIDEBAR    ┌─────────────────┐" -ForegroundColor Blue
Write-Host "│ • Q/L Dữ...│ SUBMENU        ┌───────────────────┐" -ForegroundColor Blue
Write-Host "│ • Tiện ích │ • Item 1       │ SUB-SUBMENU       │" -ForegroundColor White
Write-Host "│ • Cài đặt  │ • Item 2       │ • SubSub 1        │" -ForegroundColor White
Write-Host "└────────────│ • Item 3       │ • SubSub 2        │" -ForegroundColor White
Write-Host "             └─────────────────│ • SubSub 3        │" -ForegroundColor Blue
Write-Host "                               └───────────────────┘" -ForegroundColor Blue
Write-Host "             ↑                 ↑" -ForegroundColor Red
Write-Host "             -1px overlap      -1px overlap" -ForegroundColor Red

Write-Host "`n🚀 TESTING INSTRUCTIONS:" -ForegroundColor Yellow
Write-Host "========================" -ForegroundColor Yellow
Write-Host "1. Build and run the application with current settings (0px gaps)" -ForegroundColor White
Write-Host "2. Hover over menu items to see submenu positioning" -ForegroundColor White
Write-Host "3. Verify menus are touching with no gaps" -ForegroundColor White
Write-Host "4. To test different spacing:" -ForegroundColor White
Write-Host "   a. Edit the constants in F_Main_Main.cs" -ForegroundColor Gray
Write-Host "   b. Rebuild the application" -ForegroundColor Gray
Write-Host "   c. Test the new spacing" -ForegroundColor Gray

Write-Host "`n📊 EXPECTED RESULTS:" -ForegroundColor Green
Write-Host "====================" -ForegroundColor Green
Write-Host "✅ Submenu appears directly adjacent to sidebar (no gap)" -ForegroundColor White
Write-Host "✅ Sub-submenu appears directly adjacent to submenu (no gap)" -ForegroundColor White
Write-Host "✅ Menus have seamless visual connection" -ForegroundColor White
Write-Host "✅ No unwanted spacing or overlaps" -ForegroundColor White

Write-Host "`n🔧 CUSTOMIZATION LOCATIONS:" -ForegroundColor Cyan
Write-Host "============================" -ForegroundColor Cyan

$locations = @"
File: GiaoDien/GD.Main/F_Main_Main.cs

Constants (around line 109-110):
private const int SUBMENU_HORIZONTAL_OFFSET = 0;
private const int SUBSUBMENU_HORIZONTAL_OFFSET = 0;

Usage locations:
1. ShowSubMenu method (~line 1363)
2. ShowSubMenuWithData method (~line 1697)
3. ShowSubSubMenu method (~line 1852)
4. ShowSubSubMenuForDatabaseItem method (~line 1924)
"@

Write-Host $locations -ForegroundColor Green

Write-Host "`n💡 SPACING RECOMMENDATIONS:" -ForegroundColor Yellow
Write-Host "===========================" -ForegroundColor Yellow

$recommendations = @"
• For seamless look: Keep values at 0 (current setting)
• For subtle separation: Use 2-3px
• For clear separation: Use 5-8px
• For distinct sections: Use 10px or more
• For overlapping effect: Use negative values (-1 to -3px)
• For different levels: Use different values for each constant
"@

Write-Host $recommendations -ForegroundColor Green

Write-Host "`n🔍 TROUBLESHOOTING:" -ForegroundColor Yellow
Write-Host "==================" -ForegroundColor Yellow

Write-Host "`n📌 If menus still have gaps after setting to 0:" -ForegroundColor Red
Write-Host "   • Check for other positioning code that might add spacing" -ForegroundColor White
Write-Host "   • Verify border widths aren't creating visual gaps" -ForegroundColor White
Write-Host "   • Check form margins or padding settings" -ForegroundColor White

Write-Host "`n📌 If menus overlap unexpectedly:" -ForegroundColor Red
Write-Host "   • Use positive values instead of negative" -ForegroundColor White
Write-Host "   • Check screen resolution and DPI settings" -ForegroundColor White
Write-Host "   • Verify menu widths are calculated correctly" -ForegroundColor White

Write-Host "`n📌 If changes don't take effect:" -ForegroundColor Red
Write-Host "   • Make sure to rebuild the application" -ForegroundColor White
Write-Host "   • Check that constants are being used in all positioning code" -ForegroundColor White
Write-Host "   • Verify no caching issues with the compiled application" -ForegroundColor White

Write-Host "`n✨ BENEFITS OF CUSTOM SPACING:" -ForegroundColor Green
Write-Host "==============================" -ForegroundColor Green
Write-Host "• ✅ Easy to adjust without hunting through code" -ForegroundColor White
Write-Host "• ✅ Consistent spacing across all menu levels" -ForegroundColor White
Write-Host "• ✅ Quick testing of different visual styles" -ForegroundColor White
Write-Host "• ✅ Centralized configuration for maintenance" -ForegroundColor White

Write-Host "`nPress any key to continue..." -ForegroundColor Gray
$null = $Host.UI.RawUI.ReadKey("NoEcho,IncludeKeyDown")