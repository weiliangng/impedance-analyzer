# Equivalence verification

## Goal and constraints

The rebuilt `ImpedanceAnalyzer.exe` is an unprotected `net48` recompilation of decompiled C#; it
is intentionally **not byte-identical** to the ConfuserEx-protected original. Equivalence was
therefore evaluated at observable boundaries, following the general framework for protected
binaries:

1. Differential testing through public/entry boundaries (same inputs, compare outputs).
2. Hooking the P/Invoke/OS boundary (record calls and arguments at `dwf.dll`).
3. Normalized/deobfuscated static comparison where dynamic execution cannot reach.
4. Explicit accounting for ConfuserEx protections instead of treating them as logic diffs.

All runs kept the pristine release tree untouched: the original executable and config were
copied to temporary directories, and no measurement-mutating operation beyond a normal Single
sweep on the attached Analog Discovery 2 was performed.

## Architecture correction (important)

Early notes described the application as 32-bit x86 because the PE machine field is `0x14c`.
That interpretation was wrong:

| Binary | PE machine | Optional magic | CLI header flags | Process bitness | `dwf.dll` loaded |
| --- | --- | --- | --- | --- | --- |
| Original (`a7406df9...`, 562,688 bytes) | `0x14c` | `0x10b` (PE32) | `0x1` (`ILONLY`) | 64-bit on 64-bit Windows | `C:\Windows\System32\dwf.dll` (x64) |
| Rebuilt (`142fc993...`, 728,064 bytes) | `0x14c` | `0x10b` (PE32) | `0x1` (`ILONLY`) | 64-bit on 64-bit Windows | `C:\Windows\System32\dwf.dll` (x64) |

`0x14c` is the normal machine value for an IL-only PE32/AnyCPU assembly; `32BITREQUIRED`
(`0x2`) and `32BITPREFERRED` (`0x20000`) are both clear. The rebuilt `.csproj` originally
forced `x86` (producing CLI flags `0x3`) and was changed to
`<PlatformTarget>AnyCPU</PlatformTarget><Prefer32Bit>false</Prefer32Bit>`, restoring flags
`0x1` and matching the original runtime architecture.

## 1. In-process differential testing (pure logic)

`tools/verify/DiffHarness.cs` loads either binary into the same .NET Framework process via
`Assembly.LoadFrom`, invokes the recovered types/methods through reflection (using original
obfuscated names or rebuilt names as appropriate), and writes normalized `key=value` lines.
Each floating-point value is emitted as its IEEE-754 bit pattern so comparisons are bit-exact.
The harness is compiled with `csc.exe` and uses a copy of the original config as
`DiffHarness.exe.config`.

Coverage:

- Settings/config parsing (`AppSettings`, `MainSettings` properties, `AppInfo` version/gain).
- Phase-compensation tables (200 frequency points, 200 correction values, sums) and
  `MeasurementEngine.GetPhaseCompensation` over 3 shunts × 17 frequencies × 7 magnitudes.
- Calibration gains and `ApplyCalibration` over 3 shunts × 13 frequencies × 5 raw impedances
  (real and imaginary parts), in two working-directory states:
  - **with synthetic calibration** (`CalFreq.dat`, `CalOpen.dat`, `CalClosed.dat`,
    `CalRef.dat` written by the harness),
  - **without calibration files**.
- Unit list construction, `UnitOption` display/`ToString` and constructor/property setters,
  `DataItem` constructor/property setters, `UnitFormatter` format/parse, `SweepMath` and `Fft`.

Result: both modes produce **903 result lines per binary** (904 including the `target=` line).
In each mode **901/903 lines are identical**; the only two differences are the
`cal.description` line:

| Mode | Original (via reflection) | Rebuilt |
| --- | --- | --- |
| synthetic calibration | `cal.description=` (null) | `cal.description=Open/Short/Ref` |
| no calibration | `cal.description=` (null) | `cal.description=No Calibration available` |

This is a **ConfuserEx dynamic-constants artifact in the reflection host**, not a logic
difference. The original's literal strings are decrypted by a ConfuserEx-injected method whose
IL starts with:

```text
call Assembly::GetExecutingAssembly
call Assembly::GetCallingAssembly
bne.un <return null path>
```

When the original method is invoked by reflection from another assembly, the decryptor call is
inlined and `GetCallingAssembly()` resolves to the reflection host, so the guard returns null.
The original executed normally (and its GUI) shows the real strings. GUI status-bar checks
confirmed both values on the original binary:

- no calibration files: `Cal: 0.000 Hz - 0.000 Hz  (No Calibration available)`
- with the synthetic calibration files: `Cal: 0.000 Hz - 0.000 Hz  (Open/Short/Ref)`

These match the rebuilt values. Saved harness outputs are in `tools/verify/results/logic_*.txt`.

The harness also caught a real behavioral difference that was fixed: `UnitOption`'s
display method in the original was a ConfuserEx-renamed override of `Object.ToString`
(ReuseSlot virtual, no `NewSlot`), while the decompiled source re-emitted it as a new
`virtual` method. `ToString()` returned the type name in the initial rebuild instead of
`100.000 Hz`. Adding `public override string ToString()` restored the original behavior; the
harness now confirms `unitoption.ToString=100.000 Hz` on both.

## 2. DWF P/Invoke boundary differential trace

`tools/verify/gen_dwf_proxy.py` parses `dwf.h` and generates a C forwarding proxy exporting
all 108 DWF functions. The proxy is built for x64 (matching both AnyCPU executables on this
64-bit Windows) and loads the real library as `dwf_real.dll`. Each call/return is logged as a
pair of lines with typed scalar arguments (pointers are logged as `ptr`), to the file named by
`DWF_TRACE_LOG`.

Test directory setup for each binary: copy the executable and config to a scratch directory,
set `StartFrequency=100`, `StopFrequency=5000`, `Samples=10` in the scratch config, place the
x64 proxy as `dwf.dll` and a copy of `C:\Windows\System32\dwf.dll` as `dwf_real.dll`.

### Startup / device open

Both processes were confirmed 64-bit and both loaded the local proxy. Both produced an
**identical 82-line trace (41 call/return pairs, 0 diffs)**: device enumeration/open, analog-out
configuration, analog I/O channel/node discovery and ±5 V supply setup, digital I/O reset,
output-enable mask `15`, and initial output mask `2`.

### Full `Single` sweep

The UI was driven with Win32 automation: dismiss the startup About dialog (`BM_CLICK` on
`OK`), then click `Single`. Both reached `Status: Measurement Complete`.

| Trace (latest run) | Original | Rebuilt |
| --- | ---: | ---: |
| Raw lines | 998 (499 pairs) | 1,016 (508 pairs) |
| Total `FDwfAnalogInStatus` calls | 212 | 221 |
| Adjacent duplicate `FDwfAnalogInStatus` polls collapsed | 200 | 209 |
| Pairs after collapsing consecutive identical status polls | 299 | 299 |

Earlier runs produced different raw counts and status-poll repeats (for example 890/926 raw lines
with 279 collapsed pairs); raw counts depend on polling timing and shunt-state repeats, but the
collapsed command sequence matched after collapsing only consecutive identical
`FDwfAnalogInStatus` polling calls. The latest complete call/return sequences are **identical,
0 diffs** (`python tools\verify\compare_dwf_traces.py ...`).
This covers every frequency point in the sweep, AWG amplitude/frequency programming, scope
range/enable/buffer/trigger setup, scope readout, shunt digital masks, and device shutdown for
the worker.

Saved traces: `tools/verify/results/meas_orig_dwf_trace.log` and
`tools/verify/results/meas_reb_dwf_trace.log`.

## 3. Static/deobfuscated comparison

Direct metadata/IL comparison of the protected original fails by design (invalid/duplicated
streams, encrypted method bodies). The static side therefore used the recovered pipeline in
`docs/02-protection-and-recovery.md`: dynamic section-0 dump → metadata normalization →
ILSpy → de4dot-cex → static ConfuserEx constant decryption → RVA data reconstruction →
compile/behavior fixes. The pre-rename decompiled tree is kept in
`artifacts/decompiled-pre-rename/`.

This static evidence was used to enumerate protections and reconstruct data tables, but the
primary equivalence evidence is the dynamic boundary testing above. No claim of byte or
IL-level identity is made: the rebuild is unprotected, targets `net48` instead of `net45`,
has semantic names for all types/methods/fields/properties/parameters/locals, restores the
primary renamed members (55 types and 77 members, plus `UnitSymbols`), names all methods
(485 `smethod_N` wrappers and the remaining ConfuserEx-renamed methods), cleans up ConfuserEx
BCL proxies and decompiler artifacts, and includes the behavioral fixes listed in
`docs/02-protection-and-recovery.md`. The verification suite was rerun after the final cleanup:
logic results still match (901/903 per mode, only the explained `cal.description` reflection
artifact) and the full `Single` sweep still produces 299 identical collapsed DWF call pairs.

## Reproduction

`tools/verify/run_verification.ps1` automates the pure-logic differential run (compiling
`DiffHarness.cs` and comparing all four result sets) and, unless `-SkipHardware` is passed,
sets up the x64 DWF proxy in scratch directories, runs a `Single` sweep on the attached AD2 for
both binaries, and calls `compare_dwf_traces.py`. The checked-in evidence under
`tools/verify/results/` comes from these runs. `frida_trace.py` is an earlier x86-context
tracer kept for reference; the final x64 verification uses the forwarding proxy.

## Remaining verification gaps

- **Reflection-host string artifact**: literal-string methods of the original return null when
  invoked via reflection from another assembly (ConfuserEx `GetCallingAssembly` guard). The two
  `cal.description` lines are the only observed instance in the harness and were verified via
  the original GUI instead.
- **Hardware analog values**: live AD2 measurement readings include analog noise and are not
  expected to be bit-identical run-to-run. Verification compared the deterministic logic and
  the complete DWF command boundary; it did not assert equality of noisy ADC sample values.
- **UI flows not exhaustively automated**: startup, About dialog, status bar, and a full Single
  sweep were automated. Calibration wizard dialogs, settings/reference-resistor dialogs,
  continuous scan, memory slot import/export, LCR mode UI and chart interaction were covered
  only where their logic is in the harness, not by end-to-end UI automation.
- **No byte-identical or IL-identical output** is claimed or possible without reproducing the
  ConfuserEx protection itself.
