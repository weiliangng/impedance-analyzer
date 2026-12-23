param(
    [string]$Configuration = "Release",
    [string]$Dotnet = ""
)

$ErrorActionPreference = "Stop"
$root = Split-Path -Parent $MyInvocation.MyCommand.Path
$project = Join-Path $root "src\ImpedanceAnalyzer\ImpedanceAnalyzer.csproj"

if (-not $Dotnet) {
    $local = "C:\Users\ngwei\Tools\dotnet\dotnet.exe"
    if (Test-Path -LiteralPath $local) {
        $Dotnet = $local
    } else {
        $cmd = Get-Command dotnet -ErrorAction SilentlyContinue
        if (-not $cmd) { throw "dotnet SDK not found. Pass -Dotnet <path>." }
        $Dotnet = $cmd.Source
    }
}

& $Dotnet build $project -c $Configuration --source "https://api.nuget.org/v3/index.json"
if ($LASTEXITCODE -ne 0) { exit $LASTEXITCODE }

$out = Join-Path $root "src\ImpedanceAnalyzer\bin\$Configuration\net48"
Write-Host "Build output: $out"
Get-ChildItem -LiteralPath $out | Select-Object Name, Length | Format-Table -AutoSize

if ($Configuration -eq "Release" -and (Test-Path -LiteralPath (Join-Path $out "ImpedanceAnalyzer.exe"))) {
    $dist = Join-Path $root "dist"
    New-Item -ItemType Directory -Force -Path $dist | Out-Null
    Copy-Item -LiteralPath (Join-Path $out "ImpedanceAnalyzer.exe") -Destination (Join-Path $dist "ImpedanceAnalyzer.exe") -Force
    Copy-Item -LiteralPath (Join-Path $out "ImpedanceAnalyzer.exe.config") -Destination (Join-Path $dist "ImpedanceAnalyzer.exe.config") -Force
    Write-Host "Canonical release copy updated in: $dist"
}
