param(
    [string]$OutputDirectory = "..\MyStore-Windows-x64"
)

$ErrorActionPreference = "Stop"
$solutionDirectory = $PSScriptRoot
$output = [System.IO.Path]::GetFullPath((Join-Path $solutionDirectory $OutputDirectory))
$wpfOutput = Join-Path $output "App"
$hostOutput = Join-Path $output "LanHost"

Write-Host "Publishing My Store for Windows x64..."

dotnet publish (Join-Path $solutionDirectory "Wpf\SupermarketPos.csproj") `
    --configuration Release `
    --runtime win-x64 `
    --self-contained true `
    --output $wpfOutput `
    -p:PublishSingleFile=true `
    -p:IncludeNativeLibrariesForSelfExtract=true `
    -p:DebugType=embedded

dotnet publish (Join-Path $solutionDirectory "LanHost\SupermarketPos.LanHost.csproj") `
    --configuration Release `
    --runtime win-x64 `
    --self-contained true `
    --output $hostOutput

$copiedHost = Join-Path $wpfOutput "LanHost"
New-Item -ItemType Directory -Force -Path $copiedHost | Out-Null
Copy-Item (Join-Path $hostOutput "*") $copiedHost -Recurse -Force
Copy-Item (Join-Path $solutionDirectory "README.txt") $output -Force

Write-Host ""
Write-Host "Publish complete:"
Write-Host "  Application: $wpfOutput\MyStore.exe"
Write-Host "  LAN host:    $copiedHost\SupermarketPos.LanHost.exe"
