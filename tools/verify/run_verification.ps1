param(
    [string]$WorkDir = (Join-Path $env:TEMP 'opencode\verify_repro'),
    [switch]$SkipHardware
)

$ErrorActionPreference = 'Stop'
$root = (Resolve-Path (Join-Path $PSScriptRoot '..\..')).Path
$origDir = Join-Path $root 'original\ImpedanceAnalyzer_2.0.0.0.release\ImpedanceAnalyzer2.0.0.0'
$origExe = Join-Path $origDir 'ImpedanceAnalyzer.exe'
$origCfg = Join-Path $origDir 'ImpedanceAnalyzer.exe.config'
$rebDir = Join-Path $root 'src\ImpedanceAnalyzer\bin\Release\net48'
$rebExe = Join-Path $rebDir 'ImpedanceAnalyzer.exe'
$harnessSrc = Join-Path $PSScriptRoot 'DiffHarness.cs'
$proxy64 = Join-Path $PSScriptRoot 'proxy_build64\dwf.dll'
$comparePy = Join-Path $PSScriptRoot 'compare_dwf_traces.py'

foreach ($p in @($origExe, $origCfg, $rebExe, $harnessSrc, $comparePy)) {
    if (-not (Test-Path -LiteralPath $p)) { throw "Missing required file: $p" }
}
if (-not (Test-Path -LiteralPath $proxy64)) { throw "Missing x64 proxy: $proxy64" }

New-Item -ItemType Directory -Force -Path $WorkDir | Out-Null

# ---------- 1. Pure-logic differential harness ----------
Write-Host '=== Compiling DiffHarness.exe ==='
$harnessExe = Join-Path $WorkDir 'DiffHarness.exe'
$csc = Join-Path $env:WINDIR 'Microsoft.NET\Framework\v4.0.30319\csc.exe'
& $csc /nologo "/out:$harnessExe" /r:System.Numerics.dll $harnessSrc
if ($LASTEXITCODE -ne 0) { throw 'DiffHarness compile failed' }
Copy-Item -LiteralPath $origCfg -Destination ($harnessExe + '.config') -Force

function Invoke-Harness([string]$name, [string]$exe, [string]$mode) {
    $dir = Join-Path $WorkDir $name
    if (Test-Path -LiteralPath $dir) { Remove-Item -LiteralPath $dir -Recurse -Force }
    New-Item -ItemType Directory -Force -Path $dir | Out-Null
    if ($mode -eq 'cal') {
        & $harnessExe $exe $dir | Out-Null
    } else {
        & $harnessExe $exe $dir 'nocal' | Out-Null
    }
    if ($LASTEXITCODE -ne 0) { throw "DiffHarness failed for $name (exit $LASTEXITCODE)" }
    return (Join-Path $dir 'results.txt')
}

foreach ($mode in @('cal', 'nocal')) {
    $origOut = Invoke-Harness ("logic_orig_$mode") $origExe $mode
    $rebOut = Invoke-Harness ("logic_reb_$mode") $rebExe $mode
    $a = @(Get-Content -LiteralPath $origOut | Where-Object { $_ -notmatch '^target=' })
    $b = @(Get-Content -LiteralPath $rebOut | Where-Object { $_ -notmatch '^target=' })
    $diff = @(Compare-Object -ReferenceObject $a -DifferenceObject $b)
    $unexpected = @($diff | Where-Object { $_.InputObject -notmatch '^cal\.description=' })
    Write-Host ("[logic:{0}] lines orig={1} reb={2} diffs={3} unexpected={4}" -f $mode, $a.Count, $b.Count, $diff.Count, $unexpected.Count)
    if ($a.Count -ne 887 -or $b.Count -ne 887 -or $unexpected.Count -ne 0) {
        $diff | Select-Object -First 20 | ForEach-Object { Write-Host ("  {0} {1}" -f $_.SideIndicator, $_.InputObject) }
        throw "Logic differential mismatch in mode $mode"
    }
}

# ---------- 2. DWF P/Invoke boundary trace (full Single sweep) ----------
if ($SkipHardware) {
    Write-Host 'Skipping hardware/DWF trace (-SkipHardware).'
    exit 0
}

if (-not (Test-Path -LiteralPath 'C:\Windows\System32\dwf.dll')) { throw 'System32\dwf.dll not found' }

Add-Type -TypeDefinition @'
using System; using System.Text; using System.Collections.Generic; using System.Runtime.InteropServices;
public class VerifyUi {
    public delegate bool EnumProc(IntPtr h, IntPtr l);
    [DllImport("user32.dll")] public static extern bool EnumWindows(EnumProc cb, IntPtr l);
    [DllImport("user32.dll")] public static extern bool EnumChildWindows(IntPtr parent, EnumProc cb, IntPtr l);
    [DllImport("user32.dll")] public static extern uint GetWindowThreadProcessId(IntPtr h, out uint pid);
    [DllImport("user32.dll", CharSet=CharSet.Unicode)] public static extern int GetWindowText(IntPtr h, StringBuilder sb, int n);
    [DllImport("user32.dll", CharSet=CharSet.Unicode)] public static extern int GetClassName(IntPtr h, StringBuilder sb, int n);
    [DllImport("user32.dll")] public static extern bool IsWindowVisible(IntPtr h);
    [DllImport("user32.dll")] public static extern bool PostMessage(IntPtr h, uint msg, IntPtr w, IntPtr l);
    public static string Text(IntPtr h) { var sb = new StringBuilder(512); GetWindowText(h, sb, 512); return sb.ToString(); }
    public static string Cls(IntPtr h) { var sb = new StringBuilder(256); GetClassName(h, sb, 256); return sb.ToString(); }
    public static IntPtr FindButton(uint pid, string topTitleContains, string buttonText) {
        IntPtr found = IntPtr.Zero;
        EnumWindows((h, l) => {
            uint p; GetWindowThreadProcessId(h, out p);
            if (p == pid && IsWindowVisible(h) && (topTitleContains == null || Text(h).Contains(topTitleContains))) {
                EnumChildWindows(h, (c, x) => {
                    if (Text(c) == buttonText && Cls(c).Contains("BUTTON")) { found = c; return false; }
                    return true;
                }, IntPtr.Zero);
            }
            return found == IntPtr.Zero;
        }, IntPtr.Zero);
        return found;
    }
    public static List<string> Statuses(uint pid) {
        var r = new List<string>();
        EnumWindows((h, l) => {
            uint p; GetWindowThreadProcessId(h, out p);
            if (p == pid && IsWindowVisible(h)) {
                EnumChildWindows(h, (c, x) => { var t = Text(c); if (t.StartsWith("Status:")) r.Add(t); return true; }, IntPtr.Zero);
            }
            return true;
        }, IntPtr.Zero);
        return r;
    }
}
'@

function Prepare-RunDir([string]$dir, [string]$sourceExeDir, [string]$exeName) {
    if (Test-Path -LiteralPath $dir) { Remove-Item -LiteralPath $dir -Recurse -Force }
    New-Item -ItemType Directory -Force -Path $dir | Out-Null
    Copy-Item -Path (Join-Path $sourceExeDir '*') -Destination $dir -Recurse -Force
    $cfg = Join-Path $dir ($exeName + '.config')
    $t = Get-Content -Raw -LiteralPath $cfg
    $t = $t -replace 'key="main/MainSettings/0/StartFrequency" value="[^"]*"', 'key="main/MainSettings/0/StartFrequency" value="100"'
    $t = $t -replace 'key="main/MainSettings/0/StopFrequency" value="[^"]*"', 'key="main/MainSettings/0/StopFrequency" value="5000"'
    $t = $t -replace 'key="main/MainSettings/0/Samples" value="[^"]*"', 'key="main/MainSettings/0/Samples" value="10"'
    Set-Content -LiteralPath $cfg -Value $t -Encoding UTF8
    Copy-Item -LiteralPath $proxy64 -Destination (Join-Path $dir 'dwf.dll') -Force
    Copy-Item -LiteralPath 'C:\Windows\System32\dwf.dll' -Destination (Join-Path $dir 'dwf_real.dll') -Force
}

function Invoke-SingleSweep([string]$dir) {
    $trace = Join-Path $dir 'dwf_trace.log'
    if (Test-Path -LiteralPath $trace) { Remove-Item -LiteralPath $trace -Force }
    $env:DWF_TRACE_LOG = $trace
    try {
        $p = Start-Process -FilePath (Join-Path $dir 'ImpedanceAnalyzer.exe') -WorkingDirectory $dir -PassThru
        $sw = [System.Diagnostics.Stopwatch]::StartNew()
        while ($sw.Elapsed.TotalSeconds -lt 35) {
            Start-Sleep -Milliseconds 400
            if ((Test-Path -LiteralPath $trace) -and ((Get-Content -LiteralPath $trace -ErrorAction SilentlyContinue).Count -ge 82)) { break }
        }
        Start-Sleep -Milliseconds 700
        $ok = [VerifyUi]::FindButton([uint32]$p.Id, 'Impedance Analyzer', 'OK')
        if ($ok -ne [IntPtr]::Zero) { [void][VerifyUi]::PostMessage($ok, 0x00F5, [IntPtr]::Zero, [IntPtr]::Zero); Start-Sleep -Milliseconds 700 }
        $single = [VerifyUi]::FindButton([uint32]$p.Id, 'Impedance Analyzer by TheStuffMade', 'Single')
        if ($single -eq [IntPtr]::Zero) { throw "Single button not found in $dir" }
        [void][VerifyUi]::PostMessage($single, 0x00F5, [IntPtr]::Zero, [IntPtr]::Zero)
        $sw.Restart()
        $status = ''
        while ($sw.Elapsed.TotalSeconds -lt 35) {
            Start-Sleep -Milliseconds 300
            $statuses = @([VerifyUi]::Statuses([uint32]$p.Id))
            $hit = @($statuses | Where-Object { $_ -match 'Measurement Complete|Invalid frequency' })
            if ($hit.Count -gt 0) { $status = $hit[0]; break }
        }
        Start-Sleep -Milliseconds 600
        if (-not $p.HasExited) { Stop-Process -Id $p.Id -Force }
        Write-Host ("[{0}] status: {1}" -f (Split-Path -Leaf $dir), $status)
        return $trace
    } finally {
        Remove-Item Env:DWF_TRACE_LOG -ErrorAction SilentlyContinue
    }
}

Get-Process -Name ImpedanceAnalyzer -ErrorAction SilentlyContinue | Stop-Process -Force

$origDirRun = Join-Path $WorkDir 'meas_orig'
$rebDirRun = Join-Path $WorkDir 'meas_reb'
Prepare-RunDir $origDirRun $origDir 'ImpedanceAnalyzer.exe'
Prepare-RunDir $rebDirRun $rebDir 'ImpedanceAnalyzer.exe'

$origTrace = Invoke-SingleSweep $origDirRun
$rebTrace = Invoke-SingleSweep $rebDirRun
& python $comparePy $origTrace $rebTrace
$cmpExit = $LASTEXITCODE
Write-Host ("=== Verification complete (trace compare exit {0}) ===" -f $cmpExit)
exit $cmpExit
