# Debug Border Issue Script
# Kiểm tra tại sao border không hiển thị

Write-Host "🔍 DEBUGGING BORDER VISIBILITY ISSUE" -ForegroundColor Red
Write-Host "====================================" -ForegroundColor Red

$mainFile = "GiaoDien\GD.Main\F_Main_Main.cs"

if (-not (Test-Path $mainFile)) {
    Write-Host "❌ Main file not found!" -ForegroundColor Red
    exit 1
}

Write-Host "📊 Analyzing debug implementation..." -ForegroundColor Yellow

$content = Get-Content $mainFile -Raw -Encoding UTF8

Write-Host "`n🔧 DEBUG FEATURES ADDED:" -ForegroundColor Cyan
Write-Host "========================" -ForegroundColor Cyan

$features = @()

# Check for debug console output in MainForm_Paint
if ($content -match "Console\.WriteLine.*MainForm_Paint called") {
    $features += "✅ Debug output in MainForm_Paint method"
} else {
    $features += "❌ Debug output missing in MainForm_Paint"
}

# Check for Paint event registration debug
if ($content -match "Console\.WriteLine.*Registering MainForm_Paint event") {
    $features += "✅ Debug output for Paint event registration"
} else {
    $features += "❌ Debug output missing for event registration"
}

# Check for forced repaint
if ($content -match "this\.Invalidate\(\).*this\.Update\(\)") {
    $features += "✅ Forced repaint after sidebar creation"
} else {
    $features += "❌ Forced repaint missing"
}

# Check for sidebar bounds debug
if ($content -match "Console\.WriteLine.*Drawing border.*Sidebar bounds") {
    $features += "✅ Sidebar bounds debug output"
} else {
    $features += "❌ Sidebar bounds debug missing"
}

# Check for rectangle debug
if ($content -match "Console\.WriteLine.*Drawing rectangle") {
    $features += "✅ Rectangle coordinates debug output"
} else {
    $features += "❌ Rectangle coordinates debug missing"
}

foreach ($feature in $features) {
    if ($feature.StartsWith("✅")) {
        Write-Host $feature -ForegroundColor Green
    } else {
        Write-Host $feature -ForegroundColor Red
    }
}

Write-Host "`n🚀 TESTING INSTRUCTIONS:" -ForegroundColor Yellow
Write-Host "========================" -ForegroundColor Yellow
Write-Host "1. Build and run the application" -ForegroundColor White
Write-Host "2. Watch the CONSOLE OUTPUT for debug messages" -ForegroundColor Red
Write-Host "3. Look for these specific messages:" -ForegroundColor White

Write-Host "`n📋 EXPECTED CONSOLE OUTPUT:" -ForegroundColor Cyan
Write-Host "===========================" -ForegroundColor Cyan

$expectedOutput = @"
✅ "Registering MainForm_Paint event..."
✅ "Paint events registered successfully!"
✅ "Forcing form repaint..."
✅ "Simple panel-based sidebar initialized successfully"
✅ "MainForm_Paint called!"
✅ "Drawing border - Sidebar bounds: X=0, Y=0, W=50, H=[height]"
✅ "Drawing rectangle: X=2, Y=2, W=45, H=[height-5]"
✅ "Border drawn successfully!"
"@

Write-Host $expectedOutput -ForegroundColor Green

Write-Host "`n🔍 TROUBLESHOOTING SCENARIOS:" -ForegroundColor Yellow
Write-Host "=============================" -ForegroundColor Yellow

Write-Host "`n📌 SCENARIO 1: No Paint event registration messages" -ForegroundColor Red
Write-Host "   Problem: InitializeSimpleSidebar() not called" -ForegroundColor White
Write-Host "   Solution: Check if Init() method is called" -ForegroundColor Gray

Write-Host "`n📌 SCENARIO 2: Registration OK but no MainForm_Paint calls" -ForegroundColor Red
Write-Host "   Problem: Paint event not triggering" -ForegroundColor White
Write-Host "   Solutions:" -ForegroundColor Gray
Write-Host "   • Form may have existing Paint handlers" -ForegroundColor Gray
Write-Host "   • Form may not be visible/invalidated" -ForegroundColor Gray
Write-Host "   • Try manual this.Invalidate() call" -ForegroundColor Gray

Write-Host "`n📌 SCENARIO 3: Paint called but _simpleSidebar is null" -ForegroundColor Red
Write-Host "   Problem: Timing issue - Paint called before sidebar creation" -ForegroundColor White
Write-Host "   Solution: Add null check (already implemented)" -ForegroundColor Gray

Write-Host "`n📌 SCENARIO 4: Paint called but no visible border" -ForegroundColor Red
Write-Host "   Problem: Drawing coordinates or pen issues" -ForegroundColor White
Write-Host "   Solutions:" -ForegroundColor Gray
Write-Host "   • Check if sidebar bounds are valid (not 0,0,0,0)" -ForegroundColor Gray
Write-Host "   • Verify pen color is visible (red should be obvious)" -ForegroundColor Gray
Write-Host "   • Check if border is drawn outside visible area" -ForegroundColor Gray

Write-Host "`n🔧 MANUAL TESTING COMMANDS:" -ForegroundColor Cyan
Write-Host "===========================" -ForegroundColor Cyan

$manualTests = @"
// Add these to a button click event for manual testing:

private void TestButton_Click(object sender, EventArgs e)
{
    Console.WriteLine("=== MANUAL BORDER TEST ===");
    Console.WriteLine($"Sidebar exists: {_simpleSidebar != null}");
    if (_simpleSidebar != null)
    {
        Console.WriteLine($"Sidebar bounds: {_simpleSidebar.Bounds}");
        Console.WriteLine($"Sidebar visible: {_simpleSidebar.Visible}");
        Console.WriteLine($"Form size: {this.Size}");
    }
    
    Console.WriteLine("Forcing repaint...");
    this.Invalidate();
    this.Update();
    Console.WriteLine("Repaint completed.");
}
"@

Write-Host $manualTests -ForegroundColor Green

Write-Host "`n🎯 ALTERNATIVE APPROACHES IF PAINT FAILS:" -ForegroundColor Yellow
Write-Host "=========================================" -ForegroundColor Yellow

Write-Host "1. 🔄 Try Panel.Paint instead of Form.Paint:" -ForegroundColor White
Write-Host "   _simpleSidebar.Paint += Sidebar_Paint;" -ForegroundColor Gray

Write-Host "2. 🎨 Try using BorderStyle:" -ForegroundColor White
Write-Host "   _simpleSidebar.BorderStyle = BorderStyle.FixedSingle;" -ForegroundColor Gray

Write-Host "3. 🖼️ Try using a border Panel wrapper:" -ForegroundColor White
Write-Host "   Create wrapper panel with padding and different background" -ForegroundColor Gray

Write-Host "4. ⚡ Try OnPaint override:" -ForegroundColor White
Write-Host "   Override OnPaint method instead of using Paint event" -ForegroundColor Gray

Write-Host "`n💡 QUICK FIX TEST:" -ForegroundColor Green
Write-Host "==================" -ForegroundColor Green
Write-Host "If Paint events don't work, try this simple border:" -ForegroundColor White

$quickFix = @"
// In InitializeSimpleSidebar(), add:
_simpleSidebar.BorderStyle = BorderStyle.FixedSingle;
_simpleSidebar.BackColor = Color.Red; // Temporary to see if sidebar is visible
"@

Write-Host $quickFix -ForegroundColor Yellow

Write-Host "`nPress any key to continue..." -ForegroundColor Gray
$null = $Host.UI.RawUI.ReadKey("NoEcho,IncludeKeyDown")