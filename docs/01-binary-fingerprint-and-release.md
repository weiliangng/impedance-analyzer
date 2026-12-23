# Binary fingerprint and release contents

## Source release tree

Pristine source:
`C:\Users\ngwei\OneDrive\Desktop\ImpedanceAnalyzer_2.0.0.0.release\ImpedanceAnalyzer_2.0.0.0.release`

A byte-identical copy lives at `original/ImpedanceAnalyzer_2.0.0.0.release/` (17 files).

| SHA-256 | Size (bytes) | Relative path |
| --- | ---: | --- |
| `18306ef4d022c5991964689412e832fa3211bdee79d0dedc8dad0c872bd255ed` | 750,750 | `Impedance Analyzer for Analog Discovery.pdf` |
| `a7406df9811d92fb452d42f13355eef8df132a234124c7e5e291fcb2a05a5738` | 562,688 | `ImpedanceAnalyzer2.0.0.0\ImpedanceAnalyzer.exe` |
| `2d2ac45e0ed1d4a1fd2fd8a825769902a9307e5485bba24731076929e846c912` | 20,334 | `ImpedanceAnalyzer2.0.0.0\ImpedanceAnalyzer.exe.config` |
| `9bcf46ff81202025dfa25e90a5df148753980177b5a3b9454a07c32010fe8f29` | 4,444,627 | `Keysight TechnologiesImpedance Measurement Handbook.pdf` |
| `667ca0c773e5765e08b70ddaaeec1f8cc73dd12f5b4ec28f931e896913c35262` | 12,269 | `Passive_Schematic.pdf` |
| `72e37278581936a48e9f8996b81149d5c228e8d741a0b7c2d34b6ede196a695e` | 77,774 | `Plugin_v2.2\Plugin_v2.2\Board_v2.2.pdf` |
| `63c3c02cfa50b357b93381d344c92b2b6004ed8eee1faa5539752468f31df27e` | 110,594 | `Plugin_v2.2\Plugin_v2.2\Gerber\input_amp_v2.2.cmp` |
| `4c42ba6dab143d53a30783986384460dd7834ee5085cd5a44736397a79e61575` | 1,241 | `Plugin_v2.2\Plugin_v2.2\Gerber\input_amp_v2.2.drd` |
| `1ac029821886f4d482f61a1c6db88ea57e3cbae053c5896bcc6d0ce5b6a988b5` | 867 | `Plugin_v2.2\Plugin_v2.2\Gerber\input_amp_v2.2.dri` |
| `1dddb8301ff8aacf44862d680c5eb547ff192837ae532c5d265cbdcd3ea0b140` | 1,247 | `Plugin_v2.2\Plugin_v2.2\Gerber\input_amp_v2.2.gpi` |
| `a0d014afeb75b5e886a32d6f5dc113d19565ce45317286f2a95a90d1c695f196` | 35,004 | `Plugin_v2.2\Plugin_v2.2\Gerber\input_amp_v2.2.plc` |
| `987c8ac687e13e34d378ec25d9ef5e187a4be4883b1058650f219d39d4a3dccc` | 66,997 | `Plugin_v2.2\Plugin_v2.2\Gerber\input_amp_v2.2.sol` |
| `5b0bf66a38fd98326ff8756df2810e2baf3b52fdb7ac5892b24102c6aa8ee711` | 3,587 | `Plugin_v2.2\Plugin_v2.2\Gerber\input_amp_v2.2.stc` |
| `685dd742e93f062210c2cb616f90b54a1f81b180cc0e5f36a4e45eeefad7d26f` | 1,374 | `Plugin_v2.2\Plugin_v2.2\Gerber\input_amp_v2.2.sts` |
| `e3ca26ea684fa48e58392ce19280b60065dcf62dfe24c3c562b1e9933e757610` | 2,425,391 | `Plugin_v2.2\Plugin_v2.2\IMG_20190531_171728.jpg` |
| `f4de36eb8e42e34d7448ece3a84ff10cf4a1f604788f66612e5a86f119db199b` | 29,831 | `Plugin_v2.2\Plugin_v2.2\Schematic.pdf` |
| `ba0e758e4ea7ebcf0ddf4291cf27323d5569a0906716185cf2234d11abdbc009` | 80 | `Plugin_v2.2\Readme.txt` |

`Plugin_v2.2\Readme.txt` in full:

> Note: the values of C15 and C16 on the plugin board are 10pF ceramic capacitors.

Only the two files inside `ImpedanceAnalyzer2.0.0.0\` are needed to run the application. The PDFs,
plugin schematic, Gerbers and photo are documentation/hardware deliverables.

## Executable metadata

| Property | Value |
| --- | --- |
| File / product | `ImpedanceAnalyzer.exe` |
| Size | 562,688 bytes |
| SHA-256 | `a7406df9811d92fb452d42f13355eef8df132a234124c7e5e291fcb2a05a5738` |
| PE format | PE32 (IL-only; machine `0x14c`), CLI header flags `0x1` (`ILONLY` = AnyCPU; no `32BITREQUIRED`/`32BITPREFERRED`), GUI subsystem, .NET CLR (`mscoree.dll!_CorExeMain`); runs as a 64-bit process on 64-bit Windows |
| Linker | 48.0 (Visual Studio 2015-era toolchain) |
| PE timestamp | `0x67e7dcc9` = 2025-03-29 11:43:05 UTC |
| FileVersion / ProductVersion | `1.4.1.0` / `1.4.1.0` |
| CompanyName | `TheStuffMade` |
| FileDescription / ProductName | `ImpedanceAnalyzer` / `ImpedanceAnalyzer` |
| LegalCopyright | `Copyright c  2021` (the original `©` is stored/rendered as `c`; AssemblyInfo string is `Copyright A,Ac  2021`) |
| OriginalFilename | `ImpedanceAnalyzer.exe` |
| Assembly title / product | `ImpedanceAnalyzer` / `ImpedanceAnalyzer` |
| Assembly GUID | `04b13340-d637-4e87-8795-7ef11698568c` |
| Target framework (metadata/config) | .NET Framework 4.5 (`v4.0` runtime, `sku=".NETFramework,Version=v4.5"`) |
| Protection | ConfuserEx v1.0.0 (see `02-protection-and-recovery.md`) |

### Version-string inconsistency (preserved deliberately)

Several different version labels exist in the release and its binary:

| Location | Value |
| --- | --- |
| Release folder / archive name | `2.0.0.0` / `2.0.0.0.release` |
| PE FileVersion / ProductVersion and AssemblyVersion/FileVersion | `1.4.1.0` |
| Runtime About dialog (label built at load time from `AppInfo.MajorVersion = "2.0"` and `AboutResources.strVersion = "Version"`) | `Version 2.0` |
| About dialog copyright label | `Copyright 2025 by TheStuffMade` |
| Stale designer default for About `labelVersion.Text` (overwritten by Load handler) | `Version 1.2.6` |
| MainForm designer default version label (`Impedance Analyzer - Version` + `1.0.0.0`) | replaced in constructor by `Impedance Analyzer - Version` + `AppInfo` `2.0` |
| Manual PDF | `(work in progress)`, `copyright © 2019 - the stuff made` |
| Assembly company copyright year | 2021 |

Both the original protected executable and the rebuilt executable display `Version 2.0` and
`Copyright 2025 by TheStuffMade` in the About dialog. The `Version 1.2.6` text is only a leftover
designer property value.

## Configuration file (`ImpedanceAnalyzer.exe.config`)

The original config is a standard WinForms `appSettings` file (20,334 bytes) plus `<system.web>` and
`<startup>` sections. The app rewrites this file on startup/exit (size changed to ~20,700 bytes on
test launch), so always keep the pristine copy.

Key settings in the shipped config:

| Key group | Values |
| --- | --- |
| Shunts | `Shunt0=34`, `Shunt1=500`, `Shunt2=5000` (ohms, effective values for the three ranges) |
| Shunt switch limits | `Shunt1Limit=10`, `Shunt2Limit=1000` (Ω; switch to mid above 10 Ω, high above 1000 Ω) |
| Amplifier / plugin | `Gain=16`, `UseActivePlugIn=True`, `PassiveShunt=100`, `Reference=1` |
| Sweep / UI defaults | `StartFrequency=0`, `StopFrequency=0`, `CenterFrequency=0`, `SpanFrequency=0`, `Samples=0`, `MaxAmplitudeIndex=4`, `Speed=2` (High) |
| Calibration flags | `UseCalibration=False`, `UsePhaseCompensation=False`, `IsReferenceCalibration=False`, `CalibrationStart=0`, `CalibrationEnd=0` |
| Chart list | `ChartSettingList/count=18`; traces 1–18: Frequency, Impedance, Phase, SeriesResistance, SeriesReactance, SeriesInductance, SeriesCapacitance, QSeriesInductance, DissipationFactor, ParallelResistance, ParallelConductance, ParallelSusceptance, ParallelInductance, ParallelCapacitance, RefVoltagePeakPeak, DutVoltagePeakPeak, CurrentPeakPeak, Shunt. Enabled by default: `Impedance` and `SeriesResistance` only. |
| Misc | `ClientSettingsProvider.ServiceUri` empty; `<system.web>` ClientForms auth providers (WinForms template boilerplate) |

The rebuilt project keeps this config as `src/ImpedanceAnalyzer/App.config`. The generated
`ImpedanceAnalyzer.exe.config` carries all original `appSettings` keys unchanged and has no
`System.Resources.Extensions` binding redirect (the precompiled `.resources` approach needs no
support DLLs).

## Runtime dependencies

- .NET Framework 4.5+ (machine has 4.8 installed; rebuilt project targets `net48`).
- Digilent WaveForms DWF runtime `dwf.dll`. On the analysis machine:
  - `C:\Windows\System32\dwf.dll` (x64) and `C:\Windows\SysWOW64\dwf.dll` (x86); version 3.25.1.
  - Both the original and rebuilt executables are AnyCPU (`COR20` flags `0x1`) and run as
    64-bit processes on this 64-bit Windows, so they load the x64 `System32\dwf.dll`.
  - WaveForms 3 / SDK installed under `C:\Program Files\Digilent`.
- Analog Discovery 2 hardware (USB). On startup the app opens the device, enables the default
  ±5 V power supplies, and configures four digital outputs.

## Rebuilt executable

| Item | Value |
| --- | --- |
| Project | `src/ImpedanceAnalyzer/ImpedanceAnalyzer.csproj` |
| Output | `bin\Release\net48\ImpedanceAnalyzer.exe` (765,952 bytes, SHA-256 `64551f1c...`) + `.pdb` + `.exe.config`; tracked canonical copy in `dist\ImpedanceAnalyzer.exe` |
| Support DLLs copied locally | None (precompiled `.resources` embedded; BCL-only deployment like the original) |
| Target / platform | `net48`, `AnyCPU` (`Prefer32Bit=false`, CLR header flags `0x1`, matching the original) |
| Assembly metadata | `1.4.1.0`, company `TheStuffMade`, copyright `Copyright A,Ac  2021`, GUID preserved |
| Build warnings | 73 (mostly nullable/obsolete/delegate/field-hiding decompiler artifacts); 0 errors |
