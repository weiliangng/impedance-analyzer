# Project history, versions and ecosystem research

## What is documented vs. inferred

The release package contains no changelog file and the original website is offline. This document
separates **direct evidence** (files, binary strings, archived pages) from **inferences** about
timeline. The About dialog's "View Release Notes" link does not open a changelog: its click handler
starts `https://www.youtube.com/user/TheStuffMade` (the author's YouTube channel), and the Help
link in the main window appends `"Help"` to the same URL.

## Author / project family

- Author/brand: **TheStuffMade** (`TheStuffMade.com`), YouTube channel
  `https://www.youtube.com/user/TheStuffMade`.
- The old website was a small collection of hardware/software projects. Navigation captured in the
  manual and archived 2017 pages lists: **Home**, **Impedance Analyzer**, **Audio Analyzer Suite**,
  **Youtube Explorer**, **Easy CNC - USB**, **YouTube Channel**.
- Wayback Machine captures of `www.thestuffmade.com`:
  - 2016-12-17: `/EasyCncUsb`
  - 2017-04-26 and 2017-05-27: `/AudioAnalyzerSuite`
  - 2017-04-29 and 2017-05-30: `/` (placeholder/lorem ipsum blog layout)
  - 2017-05-28: `/home/index/1`
  - 2023-08-15: `/install/...er.application` (ClickOnce-style installer URL fragment)
  - 2024 captures: `/` and `/lander` return an empty/JS parking page; the domain no longer serves
    the project site (DNS lookup failed during this research on 2026-12-23).
  - No archived snapshot of an `/ImpedanceAnalyzer` page was found via the Wayback CDX API;
    only the manual PDF (printed from that page as "Impedance Analyzer - Instructions (work in
    progress)") preserves the Impedance Analyzer instructions.
- GitHub search (2026-12-23) found no `TheStuffMade` user/organization or repositories; unrelated
  projects use similar names (e.g. electrochemical `mdmurbach/ImpedanceAnalyzer`, AD3-based
  `nemerson2/Impedance_Scanning`, `adithyayuri/Analog-Discovery-Addon`). No Audio Analyzer Suite
  source/binaries were found on GitHub.

## Impedance Analyzer — release evidence and version timeline

| Evidence | Date / value |
| --- | --- |
| Web manual "Impedance Analyzer - Instructions (work in progress)" | footer `copyright © 2019 - the stuff made`; features described: Calibration, Frequency/Samples, Output Amplitude locked at max 200 mVpp across DUT, S1/S2 shunt thresholds, Phase Compensation (experimental), Memory ("work in progress, currently disabled, will be added in future versions"), Single vs Continuous, chart configuration; calibration procedure with 3 shunts and 200–500 samples; reference to Agilent Impedance Measurement Handbook |
| Plugin schematic EAGLE title block | 31-May-19 18:22:50, `input_amp_v2.2.sch` |
| Plugin board rev | v2.2 (`Board_v2.2.pdf`), 62.92 × 45.19 mm |
| Assembly, company and copyright metadata | AssemblyVersion/FileVersion **1.4.1.0**, company `TheStuffMade`, copyright strings `Copyright c  2021` / `Copyright A,Ac  2021` |
| Stale About form designer text | `Version 1.2.6` |
| Stale MainForm version label designer text | `1.0.0.0` |
| Runtime About dialog (original and rebuilt) | `Copyright 2025 by TheStuffMade`, `Version 2.0`, logo, license text, thanks to The Electrician (EEVBlog), Uli (AD2 loan), HP/Agilent/Keysight handbook, "This software is free." |
| PE timestamp of shipped exe | 2025-03-29 11:43:05 UTC |
| Release folder / archive name | `ImpedanceAnalyzer_2.0.0.0.release`, app subfolder `ImpedanceAnalyzer2.0.0.0` |
| Shipped config | 18 chart traces, shunts 34/500/5000 Ω, thresholds 10/1000 Ω, gain 16, passive shunt 100 Ω, reference 1, speed 2 (High), max amplitude index 4 (200 mVpp), no calibration/phase compensation enabled |
| About box art / layout | "Impedance Analyzer", copyright 2025, Version 2.0, thanks text |

Interpretation (clearly inferred):

- Work on the Impedance Analyzer plugin and software began around 2019 (v2.2 hardware schematic,
  2019 manual). Earlier internal/designer strings 1.0.0.0 / 1.2.6 reflect earlier UI defaults that
  were not cleaned up as the displayed version (`AppInfo.MajorVersion = "2.0"`) and assembly
  version (`1.4.1.0`) diverged.
- The 2025 release rebranded the UI to **2.0** (About copyright 2025, folder 2.0.0.0) while the
  assembly file version remained 1.4.1.0 and the manual remained the 2019 work-in-progress text.
- No feature changelog for 1.x → 2.0 exists in the package; the only in-binary hints of evolution
  are the added Calibration (Open/Short and Open/Short/Ref), LCR single-frequency mode, phase
  compensation, settings dialog, chart trace customization and memory slots (the 2019 manual
  describes Memory as "work in progress, currently disabled, will be added in future versions",
  whereas the shipped 2.0 UI implements 1–8 memory slots with Import/Export CSV, Clear, and
  active/empty memory checkboxes).

## Audio Analyzer Suite

Direct evidence from the Wayback Machine capture of `http://www.thestuffmade.com/AudioAnalyzerSuite`
(2017-04-26; also 2017-05-27):

- **Title**: "Audio Analyzer Suite for Analog Discovery 1 & 2".
- **Purpose**: "Purpose specific Audio Analyzer for Analog Discovery."
- **Features**:
  - THD+N vs Frequency
  - THD+N vs Power
  - Intermodulation Distortion
  - Frequency Response
  - Input Impedance
  - Output Impedance
  - Spectrum Analyzer w/ function gen
  - Oscilloscope w/ function gen
- **Links on page**: Release Notes, Help, Bug reports and Feature requests, Install
  (`[Windows XP SP3/Vista SP1+/7/8/10]`).
- **License note**: "This software is free for non-commercial use."
- **Site footer**: "copyright © 2017 - the stuff made".

No Audio Analyzer Suite binary, source, detailed release notes page or version number is included in
this release package; the archive only contains that 2017 product page. The last observations of
the site (2024) show a parked/empty domain, and the project has no public GitHub presence under
TheStuffMade. Its relevance to this release is shared author, shared target (Analog Discovery 1/2
via DWF), shared website and likely shared DWF/UI code patterns; the Impedance Analyzer software
itself is a separate WinForms executable.

## Dependencies and environment found

| Dependency | Detail |
| --- | --- |
| OS | Windows (AnyCPU app; runs as a 64-bit process on 64-bit Windows); original targeted .NET Framework 4.5, works on 4.8 |
| Runtime | .NET Framework 4.x, WinForms; `System.Numerics` (`Complex`), `System.Web` (client services config), `System.Configuration`, `System.Xml` |
| Native SDK | Digilent WaveForms DWF `dwf.dll` (x64 `System32\dwf.dll` used on 64-bit Windows), version 3.25.1 found on the analysis PC; WaveForms 3 / SDK installed under `C:\Program Files\Digilent` |
| Hardware | Analog Discovery 2 (AD2) over USB; AD2 also requires its own WaveForms device calibration before impedance calibration |
| Plugin | Impedance Analyzer Plug-in v2.2 (AD8039, 74HC4053, BAV99, MSMF6 array, 68 Ω/1 kΩ/10 kΩ shunt pairs, 10 pF C15/C16), or passive 100 Ω configuration |
| Build tooling used for reconstruction | .NET SDK 8.0.428, `ilspycmd` 9.1.0.7988, `de4dot-cex`, Python 3 (`dnfile`, `pefile`, `capstone`, `dncil`), Ghidra 12.2/JDK 25 workspace |
| NuGet packages for rebuild | `Microsoft.NETFramework.ReferenceAssemblies.net48 1.0.3` only (WinForms `.resx` files are precompiled to embedded `.resources` with .NET Framework tooling, so no `System.Resources.Extensions` runtime DLLs are needed) |
| Docs in package | Impedance Analyzer manual PDF (750,750 bytes), Keysight Impedance Measurement Handbook PDF (4,444,627 bytes), plugin schematic/board PDFs, passive schematic PDF, photo, Gerbers |

## Third-party acknowledgements embedded in the app (About dialog)

- The Electrician on EEVBlog — reference capacitors and inductors with high-end Hioki impedance
  analyzer measurements.
- Uli — loan of an AD2 for compatibility fixes.
- HP/Agilent/Keysight — impedance measurement compendium (handbook included in the release).

## Research limitations

- Website product/release-notes pages for Impedance Analyzer were not archived; only the manual PDF
  and 2017 Audio Analyzer Suite page were available.
- The domain and `TheStuffMade` GitHub identity are gone, so no upstream changelog, source, or
  older binary versions could be fetched or diffed.
- Version history before the 2019 manual and between 2021 assembly metadata and the 2025 2.0
  release is unknown beyond the stale strings listed above.
