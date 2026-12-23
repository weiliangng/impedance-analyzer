param(
    [string]$ProjectDir = (Join-Path (Split-Path -Parent $PSScriptRoot) 'src\ImpedanceAnalyzer')
)

# Rebuilds the precompiled .resources files from the original .resx files using
# .NET Framework's ResXResourceReader/ResourceWriter.  The project embeds the
# .resources directly so it does not need System.Resources.Extensions at build
# or runtime time.
$ErrorActionPreference = 'Stop'
$tool = Join-Path $PSScriptRoot 'ResxToResources.exe'
$csc = Join-Path $env:WINDIR 'Microsoft.NET\Framework\v4.0.30319\csc.exe'
if (-not (Test-Path -LiteralPath $tool)) {
    & $csc /nologo "/out:$tool" /r:System.Windows.Forms.dll /r:System.Drawing.dll (Join-Path $PSScriptRoot 'resx_to_resources.cs')
    if ($LASTEXITCODE -ne 0) { throw 'Failed to compile ResxToResources.exe' }
}
Get-ChildItem -LiteralPath $ProjectDir -Filter '*.resx' | ForEach-Object {
    $out = [IO.Path]::ChangeExtension($_.FullName, '.resources')
    & $tool $_.FullName $out
    if ($LASTEXITCODE -ne 0) { throw "Failed to compile $($_.Name)" }
    Write-Host "Compiled $($_.Name) -> $(Split-Path -Leaf $out)"
}
