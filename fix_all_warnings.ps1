# PowerShell script to fix all common warnings in the project
# Run this in the project root directory

Write-Host "Starting to fix all warnings..." -ForegroundColor Green

# Get all C# files excluding bin and obj directories
$files = Get-ChildItem -Path . -Filter "*.cs" -Recurse | Where-Object { 
    $_.FullName -notlike "*\bin\*" -and 
    $_.FullName -notlike "*\obj\*" -and
    $_.FullName -notlike "*\packages\*"
}

$totalFiles = $files.Count
$processedFiles = 0
$fixedFiles = 0

Write-Host "Found $totalFiles C# files to process..." -ForegroundColor Yellow

foreach ($file in $files) {
    $processedFiles++
    $content = Get-Content $file.FullName -Raw -Encoding UTF8
    $originalContent = $content
    $hasChanges = $false
    
    Write-Progress -Activity "Processing files" -Status "Processing $($file.Name)" -PercentComplete (($processedFiles / $totalFiles) * 100)
    
    # Fix 1: Add components field if missing and there's a components warning
    if ($content -match "Field '.*\.components' is never assigned to") {
        if ($content -notmatch "private System\.ComponentModel\.IContainer components") {
            # Find the class declaration and add components field
            $content = $content -replace "(public\s+(?:partial\s+)?class\s+\w+.*?\{)", "`$1`r`n        private System.ComponentModel.IContainer components = null;`r`n"
            $hasChanges = $true
        }
        
        # Add Dispose method if not exists
        if ($content -notmatch "protected override void Dispose\s*\(") {
            $disposeMethod = @"

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }
"@
            # Insert before the last closing brace
            $content = $content -replace "(\}\s*$)", "$disposeMethod`r`n`$1"
            $hasChanges = $true
        }
    }
    
    # Fix 2: Add override keyword for Init methods
    if ($content -match "\.Init\(\)' hides inherited member") {
        $content = $content -replace "(\s+)public void Init\(\)", "`$1public override void Init()"
        $hasChanges = $true
    }
    
    # Fix 3: Remove unused variables (simple cases)
    if ($content -match "The variable '(\w+)' is assigned but its value is never used") {
        # Replace simple unused variable assignments with discard
        $content = $content -replace "(\s+)var\s+\w+\s*=\s*([^;]+);(\s*//.*)?$", "`$1_ = `$2;`$3"
        $content = $content -replace "(\s+)string\s+\w+\s*=\s*([^;]+);(\s*//.*)?$", "`$1_ = `$2;`$3"
        $content = $content -replace "(\s+)int\s+\w+\s*=\s*([^;]+);(\s*//.*)?$", "`$1_ = `$2;`$3"
        $hasChanges = $true
    }
    
    # Save file if changes were made
    if ($hasChanges -and $content -ne $originalContent) {
        try {
            Set-Content -Path $file.FullName -Value $content -Encoding UTF8 -NoNewline
            $fixedFiles++
            Write-Host "Fixed: $($file.FullName)" -ForegroundColor Green
        }
        catch {
            Write-Host "Error fixing $($file.FullName): $($_.Exception.Message)" -ForegroundColor Red
        }
    }
}

Write-Progress -Activity "Processing files" -Completed

Write-Host "`nSummary:" -ForegroundColor Cyan
Write-Host "- Total files processed: $processedFiles" -ForegroundColor White
Write-Host "- Files fixed: $fixedFiles" -ForegroundColor Green
Write-Host "- Files unchanged: $($processedFiles - $fixedFiles)" -ForegroundColor Yellow

Write-Host "`nWarning fixes completed!" -ForegroundColor Green
Write-Host "You may need to manually fix some remaining warnings that require specific context." -ForegroundColor Yellow