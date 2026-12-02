# PowerShell script to fix components field warnings - Final version
# Run this in the project root directory

Write-Host "Starting to fix components field warnings..." -ForegroundColor Green

# Get all C# files excluding bin, obj, and packages directories
$files = Get-ChildItem -Path . -Filter "*.cs" -Recurse | Where-Object { 
    $_.FullName -notlike "*\bin\*" -and 
    $_.FullName -notlike "*\obj\*" -and
    $_.FullName -notlike "*\packages\*" -and
    $_.FullName -notlike "*\.git\*"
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
    
    # Check if this is a Windows Forms file (has partial class and likely needs components)
    if ($content -match "public\s+partial\s+class\s+(\w+)" -and 
        $content -notmatch "private\s+System\.ComponentModel\.IContainer\s+components") {
        
        $className = $matches[1]
        Write-Host "Processing Windows Forms class: $className in $($file.Name)" -ForegroundColor Cyan
        
        # Add components field after the class declaration
        $content = $content -replace "(public\s+partial\s+class\s+$className[^{]*\{)", "`$1`r`n        private System.ComponentModel.IContainer components = null;`r`n"
        $hasChanges = $true
        
        # Add Dispose method if not exists
        if ($content -notmatch "protected\s+override\s+void\s+Dispose\s*\(") {
            $disposeMethod = @"

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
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
            $content = $content -replace "(\n\s*\}\s*$)", "$disposeMethod`r`n`$1"
            $hasChanges = $true
        }
    }
    
    # Fix override/new keyword issues
    if ($content -match "\.Init\(\)' hides inherited member") {
        $content = $content -replace "(\s+)public\s+void\s+Init\s*\(\)", "`$1public override void Init()"
        $hasChanges = $true
        Write-Host "Fixed Init() method override in $($file.Name)" -ForegroundColor Green
    }
    
    # Save file if changes were made
    if ($hasChanges -and $content -ne $originalContent) {
        try {
            Set-Content -Path $file.FullName -Value $content -Encoding UTF8 -NoNewline
            $fixedFiles++
            Write-Host "Fixed: $($file.Name)" -ForegroundColor Green
        }
        catch {
            Write-Host "Error fixing $($file.FullName): $($_.Exception.Message)" -ForegroundColor Red
        }
    }
}

Write-Progress -Activity "Processing files" -Completed

Write-Host "`n=== SUMMARY ===" -ForegroundColor Cyan
Write-Host "Total files processed: $processedFiles" -ForegroundColor White
Write-Host "Files fixed: $fixedFiles" -ForegroundColor Green
Write-Host "Files unchanged: $($processedFiles - $fixedFiles)" -ForegroundColor Yellow

if ($fixedFiles -gt 0) {
    Write-Host "`nComponents field warnings have been fixed!" -ForegroundColor Green
    Write-Host "You can now build the project without these warnings." -ForegroundColor Green
} else {
    Write-Host "`nNo files needed fixing." -ForegroundColor Yellow
}

Write-Host "`nPress any key to continue..." -ForegroundColor Gray
$null = $Host.UI.RawUI.ReadKey("NoEcho,IncludeKeyDown")