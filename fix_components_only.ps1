# Simple script to fix only components field warnings
param(
    [string]$Path = "."
)

Write-Host "Fixing components field warnings..." -ForegroundColor Green

# Find all .cs files with components warnings
$csFiles = Get-ChildItem -Path $Path -Filter "*.cs" -Recurse | Where-Object { 
    $_.FullName -notlike "*\bin\*" -and 
    $_.FullName -notlike "*\obj\*" 
}

$fixedCount = 0

foreach ($file in $csFiles) {
    $content = Get-Content $file.FullName -Raw -Encoding UTF8
    
    # Check if file has components warning pattern in class declaration
    if ($content -match "public\s+(?:partial\s+)?class\s+(\w+)" -and 
        $content -notmatch "private System\.ComponentModel\.IContainer components") {
        
        # Add components field after class declaration
        $content = $content -replace "(public\s+(?:partial\s+)?class\s+\w+[^{]*\{)", "`$1`n        private System.ComponentModel.IContainer components = null;`n"
        
        # Add Dispose method if not exists
        if ($content -notmatch "protected override void Dispose") {
            $disposeMethod = "`n        protected override void Dispose(bool disposing)`n        {`n            if (disposing && (components != null))`n            {`n                components.Dispose();`n            }`n            base.Dispose(disposing);`n        }`n"
            $content = $content -replace "(\n\s*\}\s*$)", "$disposeMethod`$1"
        }
        
        Set-Content -Path $file.FullName -Value $content -Encoding UTF8 -NoNewline
        Write-Host "Fixed: $($file.Name)" -ForegroundColor Green
        $fixedCount++
    }
}

Write-Host "Fixed $fixedCount files" -ForegroundColor Cyan