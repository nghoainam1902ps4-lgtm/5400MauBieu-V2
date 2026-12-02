# Fix Components Field Warnings Script
# Tự động sửa các warnings về components field không được assigned

Write-Host "🔧 FIXING COMPONENTS FIELD WARNINGS" -ForegroundColor Cyan
Write-Host "====================================" -ForegroundColor Cyan

# Danh sách các files có components warnings
$filesToFix = @(
    "GiaoDien\GD.Task\F_Task_Task_List.cs",
    "GiaoDien\GD.Task\F_Task_Task_Edit.cs",
    "GiaoDien\GD.About\f_about_about.cs",
    "GiaoDien\GD.Attribute\f_attribute_asset_edit.cs",
    "GiaoDien\GD.Attribute\f_attribute_asset_list.cs",
    "GiaoDien\GD.Client\f_cilent_attribute_edit.cs",
    "GiaoDien\GD.Client\F_ClientInfo_Attribute_Edit.cs",
    "GiaoDien\GD.Client\F_Client_Asset_Edit.cs",
    "GiaoDien\GD.Client\F_Client_Asset_List.cs",
    "GiaoDien\GD.Client\f_client_attribute_add.cs",
    "GiaoDien\GD.Client\f_client_attribute_list.cs",
    "GiaoDien\GD.Client\F_Client_Attribute_Search_Add.cs",
    "GiaoDien\GD.Client\F_Client_Attribute_Search_Edit.cs",
    "GiaoDien\GD.Client\F_Client_Attribute_Search_Manage.cs",
    "GiaoDien\GD.Client\F_Client_ClearDouble.cs",
    "GiaoDien\GD.Client\F_Client_Cleardouble_Help.cs",
    "GiaoDien\GD.Client\F_Client_Client_Attribute_List.cs",
    "GiaoDien\GD.Client\F_Client_Client_Search.cs",
    "GiaoDien\GD.Client\F_Client_Download_Excel_Template.cs",
    "GiaoDien\GD.Client\F_Client_Export_Asset.cs",
    "GiaoDien\GD.Client\f_client_export_excel.cs",
    "GiaoDien\GD.Client\F_Client_Folder_Edit.cs",
    "GiaoDien\GD.Client\F_Client_Import_ChangeAttribute.cs",
    "GiaoDien\GD.Client\F_Client_Import_Config.cs",
    "GiaoDien\GD.Client\F_Client_Import_Help.cs",
    "GiaoDien\GD.Client\F_Client_Import_Select_Attributes.cs",
    "GiaoDien\GD.Client\U_Client_Grid.cs",
    "GiaoDien\GD.Client\U_Client_Grid_For_Edit.cs"
)

$fixedCount = 0
$errorCount = 0

foreach ($file in $filesToFix) {
    Write-Host "`n📄 Processing: $file" -ForegroundColor Yellow
    
    if (-not (Test-Path $file)) {
        Write-Host "   ❌ File not found: $file" -ForegroundColor Red
        $errorCount++
        continue
    }
    
    try {
        $content = Get-Content $file -Raw -Encoding UTF8
        
        # Check if file has components field declaration
        if ($content -match "private.*IContainer.*components;") {
            Write-Host "   ✅ Found components field declaration" -ForegroundColor Green
            
            # Check if InitializeComponent method exists and initializes components
            if ($content -match "private void InitializeComponent\(\)") {
                Write-Host "   ✅ Found InitializeComponent method" -ForegroundColor Green
                
                # Check if components is initialized in InitializeComponent
                if ($content -match "this\.components = new.*IContainer") {
                    Write-Host "   ✅ Components already initialized" -ForegroundColor Green
                } else {
                    Write-Host "   🔧 Adding components initialization..." -ForegroundColor Cyan
                    
                    # Find InitializeComponent method and add components initialization
                    $pattern = "(private void InitializeComponent\(\)\s*\{)"
                    $replacement = "`$1`r`n        this.components = new System.ComponentModel.Container();"
                    
                    $newContent = $content -replace $pattern, $replacement
                    
                    if ($newContent -ne $content) {
                        Set-Content -Path $file -Value $newContent -Encoding UTF8
                        Write-Host "   ✅ Fixed components initialization" -ForegroundColor Green
                        $fixedCount++
                    } else {
                        Write-Host "   ⚠️  Could not add components initialization" -ForegroundColor Yellow
                    }
                }
            } else {
                Write-Host "   ⚠️  InitializeComponent method not found" -ForegroundColor Yellow
            }
        } else {
            Write-Host "   ℹ️  No components field found" -ForegroundColor Gray
        }
    }
    catch {
        Write-Host "   ❌ Error processing file: $($_.Exception.Message)" -ForegroundColor Red
        $errorCount++
    }
}

Write-Host "`n📊 SUMMARY:" -ForegroundColor Cyan
Write-Host "===========" -ForegroundColor Cyan
Write-Host "✅ Files fixed: $fixedCount" -ForegroundColor Green
Write-Host "❌ Errors: $errorCount" -ForegroundColor Red
Write-Host "📄 Total processed: $($filesToFix.Count)" -ForegroundColor White

if ($fixedCount -gt 0) {
    Write-Host "`n🎉 Components field warnings should be resolved!" -ForegroundColor Green
    Write-Host "Please rebuild the solution to verify the fixes." -ForegroundColor White
}

Write-Host "`nPress any key to continue..." -ForegroundColor Gray
$null = $Host.UI.RawUI.ReadKey("NoEcho,IncludeKeyDown")