# Debug TabControl Height Script
# Kiểm tra và debug vấn đề TabControl không fill hết chiều cao

Write-Host "🔍 TABCONTROL HEIGHT DEBUG SCRIPT" -ForegroundColor Cyan
Write-Host "==================================" -ForegroundColor Cyan

$mainFile = "GiaoDien\GD.Main\F_Main_Main.cs"

if (-not (Test-Path $mainFile)) {
    Write-Host "❌ Main file not found!" -ForegroundColor Red
    exit 1
}

Write-Host "📊 Analyzing TabControl height debug implementation..." -ForegroundColor Yellow

$content = Get-Content $mainFile -Raw -Encoding UTF8

Write-Host "`n🔧 CURRENT DEBUG IMPLEMENTATION:" -ForegroundColor Cyan
Write-Host "=================================" -ForegroundColor Cyan

# Check for debug info in AdjustMainContentForSidebar
if ($content -match "Console\.WriteLine\(`"=== TabControl Height Calculation Debug ===`"\)") {
    Write-Host "✅ Debug info added to AdjustMainContentForSidebar" -ForegroundColor Green
} else {
    Write-Host "❌ Debug info missing in AdjustMainContentForSidebar" -ForegroundColor Red
}

# Check for Load event handler call
if ($content -match "F_Main_Main_Load.*AdjustMainContentForSidebar") {
    Write-Host "✅ AdjustMainContentForSidebar called in Load event" -ForegroundColor Green
} else {
    Write-Host "❌ AdjustMainContentForSidebar missing in Load event" -ForegroundColor Red
}

# Check for Shown event handler call
if ($content -match "F_Main_Main_Shown.*AdjustMainContentForSidebar") {
    Write-Host "✅ AdjustMainContentForSidebar called in Shown event" -ForegroundColor Green
} else {
    Write-Host "❌ AdjustMainContentForSidebar missing in Shown event" -ForegroundColor Red
}

Write-Host "`n📐 EXPECTED DEBUG OUTPUT:" -ForegroundColor Magenta
Write-Host "=========================" -ForegroundColor Magenta

Write-Host "`n🎯 When you run the application, you should see:" -ForegroundColor Yellow

$expectedOutput = @"
=== F_Main_Main_Load - Calling AdjustMainContentForSidebar ===
=== TabControl Height Calculation Debug ===
Form ClientSize: {Width=1920, Height=1080}
pnBottom exists: True
pnBottom.Visible: True
pnBottom.Top: 1056
pnBottom.Height: 24
pnBottom.Bottom: 1080
topPosition: 33
bottomConstraint: 1053
Calculated height: 1020
Final TabControl: Left=203, Top=33, Width=1714, Height=1020
=== End Debug ===

=== F_Main_Main_Shown - Calling AdjustMainContentForSidebar ===
=== TabControl Height Calculation Debug ===
Form ClientSize: {Width=1920, Height=1080}
pnBottom exists: True
pnBottom.Visible: True
pnBottom.Top: 1056
pnBottom.Height: 24
pnBottom.Bottom: 1080
topPosition: 33
bottomConstraint: 1053
Calculated height: 1020
Final TabControl: Left=203, Top=33, Width=1714, Height=1020
=== End Debug ===
"@

Write-Host $expectedOutput -ForegroundColor Green

Write-Host "`n🚨 POTENTIAL ISSUES TO LOOK FOR:" -ForegroundColor Red
Write-Host "=================================" -ForegroundColor Red

$potentialIssues = @"
1. pnBottom exists: False
   → Bottom panel not found - check if pnBottom is properly initialized

2. pnBottom.Visible: False
   → Bottom panel is hidden - TabControl should use full form height

3. pnBottom.Top: 0 or very small value
   → Bottom panel not positioned correctly - layout issue

4. Calculated height: negative value
   → topPosition > bottomConstraint - layout calculation error

5. Form ClientSize: very small values
   → Form not properly sized or maximized

6. bottomConstraint: same as form height
   → Bottom panel not being considered in calculation
"@

Write-Host $potentialIssues -ForegroundColor White

Write-Host "`n🔧 TROUBLESHOOTING STEPS:" -ForegroundColor Yellow
Write-Host "=========================" -ForegroundColor Yellow

$troubleshootingSteps = @"
Step 1: Build and run the application
Step 2: Check Console output for debug messages
Step 3: Look for the debug values above
Step 4: Compare with expected values

If pnBottom.Top is wrong:
• Check if pnBottom.Dock = DockStyle.Bottom is working
• Verify form layout is completed before AdjustMainContentForSidebar is called
• Check if other controls are interfering with pnBottom positioning

If Calculated height is negative:
• topPosition is too large - check menu positioning
• bottomConstraint is too small - check bottom panel positioning

If TabControl still has empty space:
• Check if TabControl.Height is actually being set
• Verify no other code is overriding TabControl size
• Check if TabControl.Anchor is working correctly
"@

Write-Host $troubleshootingSteps -ForegroundColor White

Write-Host "`n📊 VISUAL DEBUGGING:" -ForegroundColor Yellow
Write-Host "====================" -ForegroundColor Yellow

Write-Host "`n🎯 What you should see in the app:" -ForegroundColor Cyan

$visualDebugging = @"
CORRECT LAYOUT:
┌─────────────────────────────────────────────────────────────────────────────┐
│                           FORM WINDOW                                      │
│  ┌─────────────────────────────────────────────────────────────────────┐    │
│  │                        MENU BAR (if visible)                       │    │
│  └─────────────────────────────────────────────────────────────────────┘    │
│  ↕ 3px spacing                                                              │
│┌──────────────────┐ ↔ 3px ┌─────────────────────────────────────────┐ ↔ 3px│
││     SIDEBAR      │       │                                         │      │
││  • Q/L Dữ liệu   │       │              TAB CONTROL                │      │
││  • Tiện ích      │       │                                         │      │
││  • Cài đặt       │       │  ┌─────────────────────────────────┐    │      │
││  • Trợ giúp      │       │  │           TAB CONTENT           │    │      │
│└──────────────────┘       │  │                                 │    │      │
│                           │  │  FILLS ALL AVAILABLE HEIGHT    │    │      │
│                           │  │  NO EMPTY GRAY SPACE BELOW     │    │      │
│                           │  │                                 │    │      │
│                           │  └─────────────────────────────────┘    │      │
│                           └─────────────────────────────────────────┘      │
│                           ↕ 3px spacing                                     │
│  ┌─────────────────────────────────────────────────────────────────────┐    │
│  │                      BOTTOM PANEL                                   │    │
│  │  Ngày giao dịch: 05/08/2025    Version    Status                    │    │
│  └─────────────────────────────────────────────────────────────────────┘    │
└─────────────────────────────────────────────────────────────────────────────┘

INCORRECT LAYOUT (Current Issue):
┌─────────────────────────────────────────────────────────────────────────────┐
│                           FORM WINDOW                                      │
│  ┌─────────────────────────────────────────────────────────────────────┐    │
│  │                        MENU BAR                                     │    │
│  └─────────────────────────────────────────────────────────────────────┘    │
│┌──────────────────┐ ┌─────────────────────────────────────────────────┐     │
││     SIDEBAR      │ │              TAB CONTROL                        │     │
││  • Q/L Dữ liệu   │ │  ┌─────────────────────────────────────────┐    │     │
││  • Tiện ích      │ │  │           TAB CONTENT                   │    │     │
││  • Cài đặt       │ │  │  • Tên dự liệu                          │    │     │
││  • Trợ giúp      │ │  │  • Tên khách hàng                       │    │     │
│└──────────────────┘ │  │  • Loại giấy tờ tùy thân                │    │     │
│                     │  └─────────────────────────────────────────┘    │     │
│                     └─────────────────────────────────────────────────┘     │
│                                                                             │
│                     ████████████████████████████████████████████████████    │
│                     ████████ LARGE EMPTY GRAY SPACE ███████████████████    │
│                     ████████████████████████████████████████████████████    │
│                     ████████████████████████████████████████████████████    │
│  ┌─────────────────────────────────────────────────────────────────────┐    │
│  │                      BOTTOM PANEL                                   │    │
│  └─────────────────────────────────────────────────────────────────────┘    │
└─────────────────────────────────────────────────────────────────────────────┘
"@

Write-Host $visualDebugging -ForegroundColor Blue

Write-Host "`n🔍 SPECIFIC VALUES TO CHECK:" -ForegroundColor Yellow
Write-Host "============================" -ForegroundColor Yellow

Write-Host "`n📌 For 1920x1080 screen (typical):" -ForegroundColor Cyan
$typicalValues = @"
Form ClientSize: Should be around {Width=1920, Height=1080} (or maximized size)
pnBottom.Top: Should be around 1056 (form height - bottom panel height)
pnBottom.Height: Should be around 24
topPosition: Should be around 33 (menu height + 3px spacing)
bottomConstraint: Should be around 1053 (pnBottom.Top - 3px spacing)
Calculated height: Should be around 1020 (1053 - 33)

If these values are very different, there's a layout issue.
"@
Write-Host $typicalValues -ForegroundColor Green

Write-Host "`n📌 For smaller screens (1366x768):" -ForegroundColor Cyan
$smallerValues = @"
Form ClientSize: Should be around {Width=1366, Height=768}
pnBottom.Top: Should be around 744 (768 - 24)
topPosition: Should be around 33
bottomConstraint: Should be around 741 (744 - 3)
Calculated height: Should be around 708 (741 - 33)
"@
Write-Host $smallerValues -ForegroundColor Green

Write-Host "`n🚀 NEXT STEPS:" -ForegroundColor Green
Write-Host "==============" -ForegroundColor Green

$nextSteps = @"
1. Build and run the application
2. Open Console/Debug output window
3. Look for the debug messages
4. Compare actual values with expected values above
5. If values look correct but TabControl still has empty space:
   • Check if TabControl.Dock is properly set to None
   • Check if TabControl.Anchor is set correctly
   • Check if other code is interfering with TabControl size
6. If pnBottom values are wrong:
   • Check form layout timing
   • Verify pnBottom.Dock = DockStyle.Bottom
   • Check if form is properly maximized
"@

Write-Host $nextSteps -ForegroundColor White

Write-Host "`n💡 QUICK FIXES TO TRY:" -ForegroundColor Yellow
Write-Host "======================" -ForegroundColor Yellow

$quickFixes = @"
Fix 1: Force layout update
Add this.PerformLayout() before AdjustMainContentForSidebar()

Fix 2: Use BeginInvoke for delayed execution
this.BeginInvoke(new Action(() => AdjustMainContentForSidebar()));

Fix 3: Check TabControl properties
Ensure _tab.Dock = DockStyle.None and proper Anchor settings

Fix 4: Force refresh
Add _tab.Refresh() after setting size

Fix 5: Check parent container
Verify TabControl parent is the main form, not another container
"@

Write-Host $quickFixes -ForegroundColor Green

Write-Host "`nPress any key to continue..." -ForegroundColor Gray
$null = $Host.UI.RawUI.ReadKey("NoEcho,IncludeKeyDown")