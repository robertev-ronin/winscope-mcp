param(
    [string]$Configuration = "Release"
)

$ErrorActionPreference = "Stop"
$root = Split-Path -Parent $PSScriptRoot
$solution = Join-Path $root "WinScope.slnx"
dotnet restore $solution
dotnet build $solution -c $Configuration --no-restore
dotnet test $solution -c $Configuration --no-build
