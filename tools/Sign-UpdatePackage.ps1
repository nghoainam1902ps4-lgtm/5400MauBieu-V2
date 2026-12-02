<#
.SYNOPSIS
  Ký và đóng gói bản cập nhật 5491MauBieu (.zip) để màn hình "Cập nhật" chấp nhận.

.DESCRIPTION
  1. SourceFolder là thư mục nội dung gói (phải có info.maubieu). Cấu trúc thư mục con được giữ nguyên
     khi cài, ví dụ DLL nằm trong ThuVien\ thì đặt ở SourceFolder\ThuVien\.
  2. Script tính manifest (đường dẫn tương đối lowercase + SHA-256 của từng file, sắp xếp ordinal),
     ký RSA-SHA256 bằng private key, ghi signature.maubieu rồi nén thành OutputZip.
  Thuật toán manifest phải khớp với Models\Models.Helpers\UpdatePackageSignature.cs.

.EXAMPLE
  .\Sign-UpdatePackage.ps1 -SourceFolder D:\Release\Update_1.0.1 -OutputZip D:\Release\5491_Update_1.0.1.zip
#>
param(
    [Parameter(Mandatory)][string]$SourceFolder,
    [Parameter(Mandatory)][string]$OutputZip,
    [string]$PrivateKeyPath = (Join-Path $env:USERPROFILE '.5491MauBieu\update-signing-private.xml')
)
$ErrorActionPreference = 'Stop'
$SignatureFileName = 'signature.maubieu'

$root = [IO.Path]::GetFullPath($SourceFolder).TrimEnd('\', '/') + '\'
if (-not (Test-Path (Join-Path $root 'info.maubieu'))) { throw "Thiếu info.maubieu trong $root" }
if (-not (Test-Path $PrivateKeyPath)) { throw "Không tìm thấy private key: $PrivateKeyPath" }

$sigPath = Join-Path $root $SignatureFileName
if (Test-Path $sigPath) { Remove-Item $sigPath -Force }

# --- Manifest (khớp UpdatePackageSignature.BuildManifest) ---
$sha = New-Object System.Security.Cryptography.SHA256CryptoServiceProvider
$lines = New-Object System.Collections.Generic.List[string]
foreach ($file in [IO.Directory]::GetFiles($root, '*', [IO.SearchOption]::AllDirectories)) {
    $relative = [IO.Path]::GetFullPath($file).Substring($root.Length).Replace('/', '\').ToLowerInvariant()
    if ($relative -eq $SignatureFileName) { continue }
    $stream = [IO.File]::OpenRead($file)
    try { $hash = $sha.ComputeHash($stream) } finally { $stream.Dispose() }
    $lines.Add($relative + '|' + ([BitConverter]::ToString($hash).Replace('-', '').ToLowerInvariant()))
}
$lines.Sort([StringComparer]::Ordinal)
$manifest = (New-Object System.Text.UTF8Encoding $false).GetBytes([string]::Join("`n", $lines.ToArray()))

# --- Ký ---
$csp = New-Object System.Security.Cryptography.CspParameters 24
$rsa = New-Object System.Security.Cryptography.RSACryptoServiceProvider $csp
try {
    $rsa.PersistKeyInCsp = $false
    $rsa.FromXmlString([IO.File]::ReadAllText($PrivateKeyPath))
    if ($rsa.PublicOnly) { throw "$PrivateKeyPath không chứa private key." }
    $signature = $rsa.SignData($manifest, $sha)
} finally {
    $rsa.Dispose()
}
[IO.File]::WriteAllText($sigPath, [Convert]::ToBase64String($signature))

# --- Nén (tên file Unicode được đánh dấu UTF-8) ---
Add-Type -AssemblyName System.IO.Compression.FileSystem
$outFull = [IO.Path]::GetFullPath($OutputZip)
if ($outFull.StartsWith($root, [StringComparison]::OrdinalIgnoreCase)) { throw 'OutputZip không được nằm trong SourceFolder.' }
if (Test-Path $outFull) { Remove-Item $outFull -Force }
[IO.Compression.ZipFile]::CreateFromDirectory($root, $outFull, [IO.Compression.CompressionLevel]::Optimal, $false, [Text.Encoding]::UTF8)

Write-Host "Đã ký $($lines.Count) file -> $outFull"
