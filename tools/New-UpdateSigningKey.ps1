<#
.SYNOPSIS
  Tạo cặp khóa RSA để ký gói cập nhật 5491MauBieu.

.DESCRIPTION
  - Private key: lưu NGOÀI source (mặc định %USERPROFILE%\.5491MauBieu\update-signing-private.xml).
    Ai có file này là phát hành được bản cập nhật => sao lưu cẩn thận, KHÔNG commit, KHÔNG gửi qua chat/email.
  - Public key: in ra màn hình và ghi cạnh private key; dán vào hằng PublicKeyXml trong
    Models\Models.Helpers\UpdatePackageSignature.cs rồi build lại app.
  Đổi khóa đồng nghĩa mọi máy phải cài bản app chứa public key mới trước khi nhận gói ký bằng khóa mới.
#>
param(
    [string]$OutDir = (Join-Path $env:USERPROFILE '.5491MauBieu'),
    [int]$KeySize = 3072
)
$ErrorActionPreference = 'Stop'

$privatePath = Join-Path $OutDir 'update-signing-private.xml'
$publicPath  = Join-Path $OutDir 'update-signing-public.xml'
if (Test-Path $privatePath) {
    throw "Đã có private key tại $privatePath. Xóa/di chuyển thủ công nếu thật sự muốn tạo khóa mới."
}
New-Item -ItemType Directory -Force -Path $OutDir | Out-Null

$csp = New-Object System.Security.Cryptography.CspParameters 24
$rsa = New-Object System.Security.Cryptography.RSACryptoServiceProvider $KeySize, $csp
try {
    $rsa.PersistKeyInCsp = $false
    [IO.File]::WriteAllText($privatePath, $rsa.ToXmlString($true))
    [IO.File]::WriteAllText($publicPath,  $rsa.ToXmlString($false))
} finally {
    $rsa.Dispose()
}

Write-Host "Private key: $privatePath  (giữ bí mật, sao lưu offline)"
Write-Host "Public key : $publicPath"
Write-Host ''
Get-Content $publicPath
