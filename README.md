# Impedance Analyzer 2.0 — recovered source and research archive

This directory is a reverse-engineered, buildable reconstruction of the Windows application
shipped in `ImpedanceAnalyzer_2.0.0.0.release` by TheStuffMade (2025), plus documentation and
research on the Impedance Analyzer / Audio Analyzer Suite ecosystem.

## Layout

| Path | Contents |
| --- | --- |
| `original/ImpedanceAnalyzer_2.0.0.0.release/` | Unmodified copy of the pristine release tree (17 files: app, config, manuals, plugin v2.2 schematic/board/photo/Gerbers). Never run the exe in this copy; it rewrites its `.config` on launch. |
| `src/ImpedanceAnalyzer/` | Reconstructed C# WinForms source (`net48`, AnyCPU / 64-bit on 64-bit Windows) and project file. Builds with the .NET 8 SDK. |
| `dist/` | Canonical reconstructed binary: `ImpedanceAnalyzer.exe` (unprotected rebuild) + generated `.exe.config`; see `dist/README.md`. |
| `tools/` | Recovery scripts used to unpack, normalize, decrypt strings, extract data tables and produce the readable source. |
| `artifacts/` | Intermediate binaries (`*.unpacked.exe`, `*.clean.exe`, `*.deobf.exe`), decrypted constants (`constants.json`, `const_plain.bin`), decrypted section dump (`section0_mem.bin`), `rwsc_data.json`, and `decompiled-pre-rename/` (ILSpy output before identifier renaming). |
| `docs/` | Fingerprint, protection/recovery, architecture/formats, hardware, history/research, equivalence verification, rebuild fidelity/dependency audit, and extracted PDF text. |
| `build.ps1` | Convenience build script. |

## Build

Requirements: Windows with .NET Framework 4.8 runtime, a .NET SDK (8.x used here), and NuGet
access for the reference-assembly package
`Microsoft.NETFramework.ReferenceAssemblies.net48 1.0.3`.

```powershell
.\build.ps1
```

or directly:

```powershell
dotnet build .\src\ImpedanceAnalyzer\ImpedanceAnalyzer.csproj -c Release --source https://api.nuget.org/v3/index.json
```

Output: `src\ImpedanceAnalyzer\bin\Release\net48\ImpedanceAnalyzer.exe` plus
`ImpedanceAnalyzer.exe.config` and `.pdb` (no extra support DLLs; the original `.resx` resources
are precompiled to embedded `.resources` by `tools\compile_resources.ps1`).

## Run / test notes

- Copy the whole output folder to a scratch directory before running, because the app rewrites
  `ImpedanceAnalyzer.exe.config` on startup and reads/writes `Cal*.dat` calibration files in the
  process current directory.
- The app is **AnyCPU** (`ILONLY`, CLR header flags `0x1`; PE32 machine `0x14c` is normal
  for IL-only PE32 and does not mean x86). Like the original, it runs as a 64-bit process on
  64-bit Windows and P/Invokes `C:\Windows\System32\dwf.dll` (x64) from the installed
  WaveForms/Digilent Adept runtime.
- Smoke test performed on the build machine with an Analog Discovery 2 attached: the rebuilt exe
  starts, shows the About dialog (`Copyright 2025 by TheStuffMade`, `Version 2.0`), and reaches
  `Status: Analog Discovery Connected` in the status bar, matching the original binary.
- Differential verification (pure logic and the DWF P/Invoke boundary, including a full
  `Single` sweep) is summarized in `docs/06-equivalence-verification.md`.

## Known limitations

- The reconstruction is semantically faithful but not byte-identical: it was recompiled from
  decompiled C# with `net48` instead of the original `net45` and without ConfuserEx protection.
  All types, methods, fields, properties, parameters and locals have semantic names; ConfuserEx
  BCL proxy wrappers, dead closures/helpers/constants/usings, redundant components plumbing and
  decompiler artifacts (auto-properties, field-like events, explicit lock/using scaffolding) have
  been removed while preserving observable behavior.
- The Release build completes with 0 warnings / 0 errors. Canonical `dist/ImpedanceAnalyzer.exe`
  is 728,064 bytes (SHA-256 `142fc993...`); pure-logic and live AD2/DWF verification pass (see
  `docs/06-equivalence-verification.md`).
- Recovery/rebuild details and remaining caveats are in `docs/02-protection-and-recovery.md`.
