param(
    [string]$Configuration = "Release",
    [string]$Version = "0.1.0"
)

$ErrorActionPreference = "Stop"
$root = Split-Path -Parent $PSScriptRoot
$publishDir = Join-Path $root "artifacts\winscope-$Version-win-x64"
$zipPath = Join-Path $root "artifacts\winscope-$Version-win-x64.zip"
$packageDir = Join-Path $root "artifacts\package"

New-Item -ItemType Directory -Force -Path (Join-Path $root "artifacts") | Out-Null
if (Test-Path -LiteralPath $publishDir) { Remove-Item -LiteralPath $publishDir -Recurse -Force }
if (Test-Path -LiteralPath $zipPath) { Remove-Item -LiteralPath $zipPath -Force }

dotnet publish (Join-Path $root "src\WinScope.Cli") -c $Configuration -r win-x64 --self-contained false -o $publishDir
Compress-Archive -Path (Join-Path $publishDir "*") -DestinationPath $zipPath
Get-FileHash -Algorithm SHA256 -LiteralPath $zipPath |
    ForEach-Object { "$($_.Hash.ToLowerInvariant())  $(Split-Path -Leaf $zipPath)" } |
    Set-Content -LiteralPath "$zipPath.sha256"

dotnet pack (Join-Path $root "src\WinScope.Cli") -c $Configuration -o $packageDir
