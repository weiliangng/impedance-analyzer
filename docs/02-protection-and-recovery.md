# Protection, unpacking and source reconstruction

## What the original binary is

`ImpedanceAnalyzer.exe` is an AnyCPU .NET Framework 4.5 WinForms application (PE32 IL-only,
machine `0x14c`; CLI header flags `0x1` = `ILONLY`, no `32BITREQUIRED`/`32BITPREFERRED`, so it
runs as a 64-bit process on 64-bit Windows) protected with **ConfuserEx v1.0.0**. Observed
protections:

- Anti-tamper method-body encryption (section 0 is decrypted at module initialization by the
  ConfuserEx runtime; native stubs and `VirtualProtect` are visible in `-Module-.cs`).
- String/constant encryption.
- Control-flow obfuscation (switch dispatchers and opaque predicates in decompiled methods).
- Invalid/duplicated CLI metadata streams and `ENC` tables that standard metadata readers reject.
- Anti-debug / anti-dump checks.
- Obfuscated type, method, field and parameter names; many compiler-generated helper wrappers
  (`smethod_*`, delegate caches, `[CompilerGenerated]` fields).

Because it is managed code, the reliable path was not native disassembly but:

1. Launch the protected exe in a controlled helper process.
2. Wait until the ConfuserEx module initializer has decrypted section 0 in memory.
3. Dump the decrypted section via `ReadProcessMemory`.
4. Repair the malformed CLI metadata.
5. Decompile, deobfuscate, decrypt constants, recover RVA blobs, and fix decompiler artifacts.

Starting the protected exe takes roughly 20 seconds before its window appears on this machine
(method bodies are JIT-decrypted on demand). The rebuilt executable has no such delay.

## Tooling used

| Tool | Location used during recovery |
| --- | --- |
| `ilspycmd` 9.1.0.7988 | `C:\Users\ngwei\Tools\ilspycmd\ilspycmd.exe` |
| .NET SDK 8.0.428 | `C:\Users\ngwei\Tools\dotnet\dotnet.exe` |
| de4dot-cex | `C:\Users\ngwei\AppData\Local\Temp\opencode\de4dot2\de4dot.exe` |
| Python 3 + `dnfile`, `pefile`, `capstone`, `dncil` | system Python |
| Ghidra 12.2 / JDK 25 workspace | `C:\Users\ngwei\reverse-engineering` (used for initial PE/native inspection) |

## Pipeline and scripts (`tools/`)

1. **`dump_antitamper.py`** — spawns/starts the original exe suspended or normally, waits for the
   anti-tamper module initializer to run, locates the encrypted `.text`/section 0, and dumps the
   decrypted bytes with `ReadProcessMemory`. Output stage:
   `artifacts/` equivalents under the original Temp working folder:
   `ImpedanceAnalyzer.unpacked.exe` and `section0_mem.bin` (230,796 bytes). Copy in `artifacts/`.
2. **`normalize_md.py`** — normalizes malformed CLI metadata (removes duplicate streams / `ENC`
   tables and fixes table sizes) so managed readers/decompilers accept the PE. Output:
   `ImpedanceAnalyzer.clean.exe`.
3. **ILSpy decompile** of the normalized assembly → `decomp-clean/`.
4. **de4dot-cex** on the normalized/unpacked assembly → `ImpedanceAnalyzer.deobf.exe`
   (769,536 bytes), then ILSpy → `decomp-deobf/` (67 files, ~1.29 MB).
5. **`decrypt_constants.py`** — statically decrypts the ConfuserEx constants blob:
   - 692 unique strings, 8340-byte plaintext blob (`artifacts/const_plain.bin`), replaced at
     939 call sites.
   - Full mapping in `artifacts/constants.json`.
   - Output source tree: `artifacts/decompiled-pre-rename/` (reference copy before renames/build
     fixes).
6. **`parse_tables.py`, `extract_rwsc_data.py`** — recover static RVA data arrays and reduce the
   obfuscated data-helper class:
   - `PhaseCompensationTables` (was `PzUlr...`):
     - `FFg...` = 200 `double`s, logarithmically spaced frequency table from 10 kHz to 10 MHz.
     - `IIv...` = 200 `double`s, phase correction table from 0 to -12.5055 (degrees; code converts
       with deg→rad).
     - extracted raw array data also in `artifacts/rwsc_data.json`.
   - `MeasurementEngine` static breakpoint arrays: `{0, 1, 3.5, 100}` and `{0, 0.2, 0.4, 0.5}`
     (interpolation weight for phase compensation as a function of impedance).
   - `rwsc...` was a ConfuserEx-injected data/helper type; only the FNV-1a string-hash helper used
     by a UI switch remains, exposed as `StringHash`.
7. **`fix_source.py`, `fix_source2.py`, `fix_source3.py`** — compile fixes on the raw decompilation:
   - removed `-Module-.cs` (native anti-tamper stubs) and `ConfusedByAttribute.cs`;
   - renamed entry point to `Main`;
   - fixed event declarations to use backing `m_...` fields;
   - made nested helper `Fft` internal;
   - removed `internal` from static constructors (ILSpy emitted illegal access modifiers on 3
     static ctors);
   - replaced the obfuscated `mBfH...` generic settings-list reflection helper with a clean,
     semantically equivalent implementation (`SettingsList.cs`): it reads a `[SettingsKey]`-tagged
     section name and loads/saves `<prefix>/count` and indexed child keys;
   - replaced `PhaseCompensationTables` and `MeasurementEngine` RVA arrays with literal arrays.
8. **`finalize_source.py`** — copied the fixed project to `src/ImpedanceAnalyzer`, applied a
   dictionary of 55 type renames and 77 member renames, and copied the pristine
   `ImpedanceAnalyzer.exe.config` to `App.config`.
9. **`rename_units.py`** — renamed the last unit-map class (`uYZk...` → `UnitSymbols`) and its
   accessors.

Verification scripts in `tools/`: `list_sigs.py`, `scan_obf.py`, `summarize_classes.py`,
`settings_props.py`.

## Build fixes beyond the scripts

After `finalize_source.py`, two issues were fixed by hand in `src/`:

- `AppSettings` had colliding renamed names: fields and properties both became `Main`/`Charts`.
  The private fields were renamed `mainSettings`/`chartSettings`; public properties `Main` and
  `Charts` are unchanged.
- `ImpedanceAnalyzer.csproj` was created from scratch with `net48`, `AnyCPU`
  (`<PlatformTarget>AnyCPU</PlatformTarget>` and `<Prefer32Bit>false</Prefer32Bit>`),
  `UseWindowsForms`, `GenerateResourceUsePreserializedResources=true`, references to
  `System.Numerics`, `System.Xml`, `System.Core`, `System.Web`, `System.Configuration`, plus NuGet
  packages `Microsoft.NETFramework.ReferenceAssemblies.net48 1.0.3`. The project was initially
  set to `x86` based on the PE machine field; verification showed the original runs 64-bit with
  `COR20` flags `0x1`, and the project was changed to AnyCPU to match. WinForms `.resx` files
  are precompiled to `.resources` with .NET Framework's `ResXResourceReader`/`ResourceWriter`
  (`tools/compile_resources.ps1`, `tools/resx_to_resources.cs`) and embedded directly, so the
  rebuild needs no `System.Resources.Extensions` or other support DLLs.
- `UnitOption`'s display method was originally a renamed `virtual` method reusing the
  `Object.ToString` vtable slot (ConfuserEx-renamed override), so `ToString()` returned the
  option text. The decompiled C# emitted it as a new `virtual` method, which made `ToString()`
  return the type name; an explicit `public override string ToString()` was added and verified
  against the original (`100.000 Hz`).
- A reflection probe of the protected original (`MethodAttributes`/`ReuseSlot`) identified all
  overrides whose names had been obfuscated by ConfuserEx: `Dispose(bool)` on all forms/controls,
  `OnClick` in `ThemedCheckBox`, `OnPaintBackground` and `OnPaint` in `ImpedanceChart` and
  `ScopeView`. These are restored as `override` methods with `base.*` calls; before the fix the
  renamed `OnPaintBackground`/`OnClick`/`Dispose` bodies could recurse into themselves.
- All decompiler/ConfuserEx-obfuscated method names were replaced with semantic names:
  485 `smethod_N` wrapper declarations (via `tools/rename_smethods.py`) and every remaining
  obfuscated method name/overload/reference across the 56 source files and
  `ImpedanceAnalyzer.Properties/Settings.cs` (via `tools/rename_methods.py` with
  `tools/method_rename_map.json`). No `smethod_N` or random method name remains; see
  `docs/07-rebuild-fidelity-and-libraries.md`.

`net48` is used by the current rebuild; the original targeted `net45`. Moving to `net45`
reference assemblies is a remaining fidelity step (runtime behavior is equivalent on the
installed .NET Framework 4.8).

## Renamed identifiers

The following major types were renamed (full mapping in `tools/finalize_source.py`):

| Obfuscated | Recovered name |
| --- | --- |
| `yaFVC...` | `Program` |
| `Hparu...` | `MainForm` |
| `GHIe...` | `AnalogDiscoveryDevice` |
| `uhGFS...` | `ImpedanceModeView` |
| `agOA...` | `LcrModeView` |
| `tnKEr...` | `MeasurementEngine` |
| `hLhOPD...` | `CalibrationData` |
| `PzUlr...` | `PhaseCompensationTables` |
| `rwsc...` | `StringHash` |
| `DnVAwE...` / `QfXMr...` / `dYJW...` / `jtJBX...` | `MainSettings` / `ChartSetting` / `ChartSettingList` / `AppSettings` |
| `yQZJ...` / `ngKAX...` / `mBfH...` | `SettingsKeyAttribute` / `SettingsItemBase` / `SettingsList` |
| `zLLdr...` | `AppConfigFile` |
| `MBJst...` / `tKher...` / `phFc...` / `GQOu...` | `UnitFormatter` / `SweepMath` / `AppInfo` / `StatusBarHelper` |
| `dJLs...` | `Fft` |
| `lLIgz...` / `rjPX...` / `IPOc...` / `yZiDN...` / `SNzd...` | `DwfAnalogOut` / `DwfAnalogIn` / `DwfDigitalIo` / `DwfAnalogIo` / `DwfDevice` |
| `gUYv...` / `AaSxh...` / `tuxmk...` / `HiZTG...` / `nFVq...` | `UnitOption` / `DataItem` / `DataSeries` / `TraceData` / `ChartPoint` |
| `qmFFy...` / `rtMNF...` | `LcrMeasurementWorker` / `SweepMeasurementWorker` |
| `nEHCo...` / `YBTjJ...` / `XsDuz...` / `YLjfB...` / `XibYB...` | `ImpedanceChart` / `ScopeView` / `TraceSettingsRow` / `DataItemList` / `LcrDataGrid` |
| `SEIRq...` / `Osxks...` / `gqkq...` / `XBRIX...` | `FrequencyReadout` / `ParameterReadout` / `DeviceStatusView` / `ThemedCheckBox` |
| `GxGaW...` / `PonDM...` | `AppImages` / `AboutResources` |
| `YDqSv...` / `sYfws...` / `KyXKi...` / `ilaYO...` / `PCZSd...` | `AboutForm` / `SettingsForm` / `ReferenceResistorForm` / `CalibrationModeForm` / `ErrorDialogForm` |
| `uptiq...` and event arg classes | `AnalogDiscoveryException`, `DeviceConnectedEventArgs`, `DeviceErrorEventArgs`, `MeasurementCompletedEventArgs`, `MeasurementProgressEventArgs` |
| `uYZk...` | `UnitSymbols` |

Key member renames include `MainSettings` properties (start/stop/center/span frequency, samples,
shunt values/limits, calibration flags), `MeasurementEngine` public API
(`GetCalibrationGain`, `SetCalibrationGain`, `LoadCalibration`, `SaveCalibration`,
`BuildCalibrationData`, `GetPhaseCompensation`, `GetCalibrationDescription`, `ApplyCalibration`),
worker API (`StartMeasurement`, `StopMeasurement`, `SetFrequency`) and major
`AnalogDiscoveryDevice` methods.

## Source cleanup status

- All obfuscated types, methods, fields, properties, parameters, locals (including LINQ range and
  lambda parameters) and member references have semantic names.
- ConfuserEx BCL proxy wrappers (`smethod_N` and similar helpers) have been inlined or removed,
  along with dead closures/helpers/constants/usings, unused WinForms `components` fields/Dispose
  overrides, empty event handlers and decompiler no-op expressions.
- Lock blocks use `lock (...)`, disposable scopes use `using`, auto-properties/field-like events
  and explicit overrides are normalized, and redundant casts/parentheses/conditions were cleaned up.
- Designer code is still merged into each form class rather than split into `.Designer.cs` files.
- Control-flow arithmetic in a few numerical/device hot paths is preserved rather than rewritten,
  to keep bit-exact behavior; the code is clean but not necessarily idiomatic line-for-line.
- No original PDB, source comments, or symbol names survive (the binary was compiled without a
  public PDB and stripped/obfuscated).
- The rebuilt exe is not byte-identical and does not include ConfuserEx protection; its startup is
  much faster and its assembly metadata/size differ (see `01-binary-fingerprint-and-release.md`).

## Validation performed

- Full Release build: `Build succeeded. 0 Warning(s), 0 Error(s)`.
- Clean-folder smoke test with AD2 connected: main window opens with title
  `Impedance Analyzer by TheStuffMade`; About modal shows logo, `Copyright 2025 by TheStuffMade`,
  `Version 2.0`, `View Release Notes`; status bar shows `Status: Analog Discovery Connected` and
  `Cal: 0.000 Hz - 0.000 Hz (No Calibration available)`.
- Same launch/screenshot of the pristine original showed the identical About dialog and main
  window title (after ~20 s startup delay).
- `App.config` settings survive into the built `ImpedanceAnalyzer.exe.config` unchanged, with no
  extra binding redirects (resources are embedded as precompiled `.resources`).
- Differential verification after the final cleanup: logic harness produces 903 result lines per
  binary in both calibration states with only the two explained `cal.description` reflection
  diffs; the live AD2 `Single` sweep produces 299 identical collapsed DWF call/return pairs
  (see `06-equivalence-verification.md`).
