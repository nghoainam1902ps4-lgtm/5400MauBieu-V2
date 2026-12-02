# Fix Method Hiding Warnings Script
# Tự động sửa các warnings về method hiding

Write-Host "🔧 FIXING METHOD HIDING WARNINGS" -ForegroundColor Cyan
Write-Host "=================================" -ForegroundColor Cyan

# Danh sách các files và methods cần sửa
$methodsToFix = @(
    @{
        File = "GiaoDien\GD.Client\f_column_export_managemet_add.cs"
        Method = "Init()"
        Warning = "'f_column_export_managemet_add.Init()' hides inherited member 'UIBaseForm.Init()'"
    },
    @{
        File = "GiaoDien\GD.Info\f_info_ref_branch_copy.cs"
        Method = "Init()"
        Warning = "'f_info_ref_branch_copy.Init()' hides inherited member 'UIBaseForm.Init()'"
    },
    @{
        File = "GiaoDien\GD.Template\f_template_asset_total.cs"
        Method = "Init()"
        Warning = "'f_template_asset_total.Init()' hides inherited member 'UIBaseForm.Init()'"
    }
)

$fixedCount = 0
$errorCount = 0

foreach ($methodInfo in $methodsToFix) {
    $file = $methodInfo.File
    $method = $methodInfo.Method
    
    Write-Host "`n📄 Processing: $file" -ForegroundColor Yellow
    Write-Host "   🔧 Method: $method" -ForegroundColor Cyan
    
    if (-not (Test-Path $file)) {
        Write-Host "   ❌ File not found: $file" -ForegroundColor Red
        $errorCount++
        continue
    }
    
    try {
        $content = Get-Content $file -Raw -Encoding UTF8
        
        # Pattern to find the method declaration
        $pattern = "(\s+)(public\s+void\s+Init\(\))"
        
        if ($content -match $pattern) {
            Write-Host "   ✅ Found Init() method" -ForegroundColor Green
            
            # Replace with new keyword to explicitly hide the base method
            $replacement = "`$1public new void Init()"
            $newContent = $content -replace $pattern, $replacement
            
            if ($newContent -ne $content) {
                Set-Content -Path $file -Value $newContent -Encoding UTF8
                Write-Host "   ✅ Added 'new' keyword to hide base method" -ForegroundColor Green
                $fixedCount++
            } else {
                Write-Host "   ⚠️  Could not modify method declaration" -ForegroundColor Yellow
            }
        } else {
            Write-Host "   ⚠️  Init() method not found or already fixed" -ForegroundColor Yellow
        }
    }
    catch {
        Write-Host "   ❌ Error processing file: $($_.Exception.Message)" -ForegroundColor Red
        $errorCount++
    }
}

Write-Host "`n📊 SUMMARY:" -ForegroundColor Cyan
Write-Host "===========" -ForegroundColor Cyan
Write-Host "✅ Methods fixed: $fixedCount" -ForegroundColor Green
Write-Host "❌ Errors: $errorCount" -ForegroundColor Red
Write-Host "📄 Total processed: $($methodsToFix.Count)" -ForegroundColor White

Write-Host "`n💡 EXPLANATION:" -ForegroundColor Yellow
Write-Host "===============" -ForegroundColor Yellow

$explanation = @"
Method hiding warnings occur when a derived class defines a method with the same 
signature as a method in the base class, but doesn't use 'override' or 'new' keyword.

Solutions:
1. Use 'override' keyword if you want to override the base method
2. Use 'new' keyword if you want to hide the base method intentionally

In this case, we used 'new' keyword because these Init() methods are intended 
to hide the base UIBaseForm.Init() method rather than override it.

Example:
Before: public void Init()
After:  public new void Init()
"@

Write-Host $explanation -ForegroundColor White

if ($fixedCount -gt 0) {
    Write-Host "`n🎉 Method hiding warnings should be resolved!" -ForegroundColor Green
    Write-Host "Please rebuild the solution to verify the fixes." -ForegroundColor White
}

Write-Host "`nPress any key to continue..." -ForegroundColor Gray
$null = $Host.UI.RawUI.ReadKey("NoEcho,IncludeKeyDown")