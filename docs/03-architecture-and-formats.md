# Software architecture, algorithms and data formats

The recovered source keeps the original namespace-less type layout (all types in the global
namespace, one type per file) and the original class responsibilities. All types, methods,
fields, properties, parameters and locals have semantic names, and decompiler artifacts have
been cleaned up while preserving observable behavior. The assembly is AnyCPU (`COR20` flags
`0x1`), matching the original: on 64-bit Windows both run as 64-bit processes and P/Invoke the
x64 `C:\Windows\System32\dwf.dll`.

## High-level structure

| Type | Role |
| --- | --- |
| `Program` | Entry point. DPI awareness, single-instance named mutex `Global\D4EB55AE-F808-40C5-B628-066F027C9F45`, global exception handler (`Fatal Error: ...` message box), runs `MainForm`. |
| `MainForm` | Main window and mode shell. Creates `AnalogDiscoveryDevice`, `ImpedanceModeView` (sweep) and `LcrModeView` (single-frequency LCR); top navigation links for Help/About/Settings; switches modes and starts measurements. Shows About dialog on startup. |
| `AnalogDiscoveryDevice` | Managed wrapper around Digilent DWF (`dwf.dll`). Device discovery/open polling timer (1 s), event notifications (`DeviceConnected`, `DeviceError`), power-supply node mapping/configuration, analog output/input configuration, digital output mask control, DWF error translation to `AnalogDiscoveryException`. |
| `ImpedanceModeView` | Sweep-mode UI: frequency start/stop or center/span entry, samples, amplitude combo, S1/S2 shunt limits, memory slots, Speed (Low/Medium/High), calibration/phase-compensation checkboxes, single/continuous scan, Calibrate button, chart + readouts, trace configuration. Owns `SweepMeasurementWorker`. |
| `LcrModeView` | Single-frequency LCR mode UI: frequency combo (1 Hz..20 MHz), Start/Stop, `LcrDataGrid` with parameter values. Owns `LcrMeasurementWorker`. |
| `LcrDataGrid` | Table of LCR parameters and values for the latest single-frequency point. |
| `SweepMeasurementWorker` / `LcrMeasurementWorker` | Background worker threads (`Measurement Worker`) that drive DWF, acquire/average samples, compute impedance/parameters, auto-adjust amplitude/shunt, raise progress/completion events. |
| `MeasurementEngine` | Static calibration engine: holds `CalibrationData`, loads/saves `Cal*.dat`, open/short/ref correction, data smoothing, phase-compensation table interpolation. |
| `CalibrationData` | Serializable calibration arrays (frequencies, open/short/reference per shunt, amplitude, shunt values, gain). |
| `PhaseCompensationTables` | 200-point log frequency (10 kHz..10 MHz) and phase-correction (0..-12.5055°) tables. |
| `AppSettings` / `AppConfigFile` | Config facade: static `Main` (`MainSettings`), `Charts` (`ChartSettingList`), load/save through `ConfigurationManager`/XML appSettings; saves on exit/settings changes. |
| `MainSettings`, `ChartSetting`, `ChartSettingList`, `SettingsItemBase`, `SettingsList`, `SettingsKeyAttribute` | Reflection/attribute-driven settings persistence (`<section>/count`, `<root>/<Section>/<index>/<Key>`). |
| `AppInfo` | `MajorVersion = "2.0"`, effective `Gain` (1 in passive mode else `MainSettings.Gain`), DPI scale from registry, YouTube URL `https://www.youtube.com/user/TheStuffMade`, error dialog helper. |
| `UnitFormatter`, `UnitSymbols`, `SweepMath` | Engineering-unit formatting/parsing (`1k`, `1M`, `Hz`, `Ω`, ...), unit map shared between parameters, math helpers (sinusoid generation, windowing, RMS/DFT helpers). |
| `Fft` | Radix-2 FFT helper (not central to the sweep path, which uses least-squares synchronous projection). |
| `DataItem`, `DataSeries`, `DataItemList`, `TraceData`, `ChartPoint`, `ImpedanceChart`, `ScopeView` | Measurement data model and custom GDI+ charting/reads. `DataSeries` = one frequency point containing `DataItem`s (Identity, value, unit, short code, group). Traces filter/plot identities configured in `ChartSetting`. |
| `FrequencyReadout`, `ParameterReadout`, `DeviceStatusView`, `StatusBarHelper`, `ThemedCheckBox` | Status/readout controls and status-bar updates. |
| `AboutForm`, `AboutResources`, `AppImages` | About dialog (embedded resources: logo `AboutResources`, version/copyright labels, release-notes link label "View Release Notes" opening the YouTube channel). |
| `SettingsForm`, `ReferenceResistorForm`, `CalibrationModeForm`, `ErrorDialogForm` | Dialogs: shunt/gain/reference settings, reference-resistor entry, calibration mode selection, error display. |
| `TraceSettingsRow` | Chart trace configuration row (identity, color, width, axis, log/lin, min/max, negative plotting). |
| `DwfDevice`, `DwfAnalogOut`, `DwfAnalogIn`, `DwfAnalogIo`, `DwfDigitalIo` | P/Invoke declarations and enums for `dwf.dll`. |
| `StringHash` | FNV-1a string hash helper (collision/UI switch from ConfuserEx data). |

## Startup and device flow

1. `Program.Main` enables visual styles, installs unhandled-exception handler, shows `MainForm`.
2. `MainForm` constructor builds the UI, constructs `AnalogDiscoveryDevice` (starts 1 s discovery timer), creates both views, attaches device, subscribes `DeviceConnected`/`DeviceError`, and opens About dialog on load.
3. `AnalogDiscoveryDevice` polling timer calls `FDwfDeviceOpen(-1, &index)` until an AD device is available.
   - On success it disables analog out, resets analog I/O, queries and maps power-supply channel/node indices by name (`SYS`, `USB`, `V+`, `V-`, `V+-`, `Aux`; node names `Enable`, `Voltage`, `Current`, `Temperature`).
   - Raises `DeviceConnected`.
4. `MainForm` handler on connect:
   - status: `Analog Discovery Connected`
   - `EnableDefaultPowerSupplies()` → `ConfigurePowerSupplies(5.0 V, 0.05 A, on, -5.0 V, 0.05 A, on, enable: true)` (writes the V+/V- voltage/current/enable nodes and enables analog I/O; note the decompiled method writes the first voltage node twice with the 5 V constant before applying the `bool_0` enable value — preserved as decompiled).
   - `ConfigureDigitalOutputs(15)` → digital I/O reset + output-enable mask `0b1111` (all four DIO lines).
   - `SetDigitalOutputs(2)` → initial mask `0b0010` (bit 0 clear, shunt index 1).
5. Calibration files in `Environment.CurrentDirectory` are loaded by `MeasurementEngine`'s static constructor at first use. Measurement/results update status bar: `Analog Discovery Ready` / `not available`.

### Digital output control (shunt/range selection)

The device method `SetDigitalOutputs(mask)` writes `FDwfDigitalIOOutputSet`:

```
mask = relayBit + 2^shuntIndex
```

- `relayBit` (field set by `SetRelay(bool)`) is 0/1 on DIO bit 0.
- `SetCalibrationGain(index)` (called with `shuntIndex + 1`, i.e. indices 1..3, and with index `1..3` from settings dialog) sets `shuntIndex` and writes `relayBit + 2^index`. Thus one of DIO bits 1, 2, 3 selects the active shunt path (74HC4053 muxes) and bit 0 toggles the auxiliary relay/switch line.
- `ConfigureDigitalOutputs(15)` enables all four lines as outputs.

This matches the three-shunt plugin hardware: low/mid/high shunt ranges are selected by a 2-of-3 digital code plus the relay bit.

## Sweep (Impedance) mode

`ImpedanceModeView` validates frequency entry (1 Hz..20 MHz), computes start/stop or center±span/2, determines the current memory slot, and creates:

```csharp
new SweepMeasurementWorker(device, start, stop, samples, amplitude,
                           shuntIndex, useCalibration: true,
                           passiveOrModeFlags..., speed)
worker.StopMeasurement();   // actually starts the background thread
```

(Despite the name, `StopMeasurement()` in the workers starts the thread; `StartMeasurement()` only clears the stop flag / resumes continuous mode. This mirror-image naming is preserved from the original IL.)

### Worker loop (`SweepMeasurementWorker`)

- Frequency list is logarithmic: `f(i) = exp(log(start) + (log(stop)-log(start)) * i/(N-1))`.
- For each point, `ConfigureAnalogOut(0, Sine, f, amplitude, offset=0)`; analog input configured for both channels, 8192-sample buffer, range 5 V; then loops until stable:
  1. Select relay/shunt state (`SetRelay` + `SetCalibrationGain(shuntIndex+1)` when active plugin; use `PassiveShunt` when `UseActivePlugIn == false`).
  2. Set AWG frequency/amplitude and compute sample rate from `GetMaxSampleRate(f, speed)`:
     - base oversampling factor by speed: High 16, Medium 32, Low 64 samples/cycle;
     - adjusted per frequency band: <10 Hz (Low 16, Med 8, High 2), 10..<100 Hz (32/16/4), 100..<1000 Hz (64/32/8), ≥1 kHz (16/32/64 by High/Med/Low);
     - sample rate = `8192 * f / factor`, increased factor by 2 until ≤100 MS/s.
  3. `ReadAnalogInSamples(8192, 2)` → two double arrays: channel 1 = reference voltage (across shunt+circuit), channel 2 = DUT voltage. Average/acquire repeated frames (helper supports averaging; current code path uses the single frame unless a repeat count >1 is configured).
  4. `ConfigureAnalogInFrequency(sampleRate, 8192, 0)` re-arms acquisition.
  5. `VGGU...` computes the complex phasors by 3-term least-squares fit (`[cos(2ωt), sin(2ωt), 1]`, ω = 2π·actualOutputFreq, using a 3×3 Gaussian elimination solver) on both channels using sample index i and factor 2:
     - `Ref = (cosCoef - j sinCoef)` of channel 1
     - `Dut = (cosCoef - j sinCoef)` of channel 2, then divided by effective `AppInfo.Gain` (or phase-compensated with `GetPhaseCompensation(f, shunt, lastImpedance)`).
  6. `Z = Dut / ((Ref - Dut) / Shunt)`; if calibration enabled, `Z = MeasurementEngine.ApplyCalibration(f, Z, shuntIndex, useCal)`.
  7. If active plugin and not passive, inspects resulting `|Z|` and switches `shuntIndex`:
     - `|Z| < Shunt1Limit` → 0 (low)
     - `Shunt1Limit ≤ |Z| < Shunt2Limit` → 1 (mid)
     - `≥ Shunt2Limit` → 2 (high)
     once per point (re-runs the point after switching).
  8. Amplitude regulation: compares measured DUT signal to target (initial 1.6 or 2.4 Vpp depending on mode flags), adjusts AWG amplitude by ×1.25/×1.05 when low or ×0.66/×0.95 when high, clamps amplitude to 0.1..1.6 V and retries the point until within target window. (The UI amplitude combo offers 10 mVpp..4 Vpp with default index 4 = 200 mVpp; manual describes output amplitude as locked at max 200 mVpp across DUT.)
- Speed enum `Low/Medium/High` is selected by `MainSettings.Speed` (default 2 = High).
- Continuous mode repeats the sweep until stopped; single mode runs one sweep.
- On completion/abort raises `MeasurementCompleted`/abort event, updates status (`Measurement Complete` / `Measurement Aborted`), disables AWG.

### Computed parameters (`DataSeries` identities)

Each frequency point produces `DataItem`s with identity, value, unit, short code, group:

| Identity | Unit | Group | Formula / meaning |
| --- | --- | --- | --- |
| `ImpedanceNoCal` | Ω | -1 | `|Z|` before calibration |
| `Frequency` | Hz | 0 | sweep frequency |
| `Impedance` | Ω | 0 | `|Z|` |
| `Phase` | ° | 0 | `atan2(Im(Z), Re(Z))`, wrapped to (-180, 180] |
| `SeriesResistance` | Ω | 1 | `|Re(Z)|` |
| `SeriesReactance` | Ω | 1 | `|Im(X)|` |
| `SeriesInductance` | H | 1 | `Im(Z)/(2πf)` |
| `SeriesCapacitance` | F | 1 | `-1/(Im(Z)·2πf)` |
| `QSeriesInductance` | – | 1 | `|Re/Im|` (labelled Q) |
| `DissipationFactor` | – | 1 | `|Re/Im|` (labelled D; note code uses same ratio for Q and D) |
| `ParallelResistance` | Ω | 2 | `1/Re(1/Z)` |
| `ParallelConductance` | S | 2 | `Re(1/Z)` |
| `ParallelSusceptance` | S | 2 | `Im(1/Z)` |
| `ParallelInductance` | H | 2 | `Im(1/Z)/(2πf)` |
| `ParallelCapacitance` | F | 2 | `-1/(2πf·Im(1/Z))` |
| `RefVoltagePeakPeak` | Vpp | 3 | `|Ref|·2` (min clamped 1e-6) |
| `DutVoltagePeakPeak` | Vpp | 3 | `|Dut|·2` |
| `CurrentPeakPeak` | App | 3 | `|(Ref-Dut)/Shunt|·2` |
| `Shunt` | Ω | 3 | active shunt value |
| `ImpedanceReal` / `ImpedanceImaginary` | – | 4 | Re/Im of Z (calibrated if enabled) |
| `RefVoltageRms` / `DutVoltageRms` | Vrms | 3 | peak/√2 |
| `RefReal` / `RefImaginary` | – | 4 | raw fitted reference phasor |
| `dutReal` / `dutImaginary` | – | 4 | raw fitted DUT phasor |

Default enabled chart traces (from config): `Impedance` (`|Z|`, red, width 3) and
`SeriesResistance` (`Rs`, green, width 2).

## LCR mode

`LcrModeView` creates `new LcrMeasurementWorker(device, frequency, 0, true, false, true, Speed.High)`
for a single frequency (1 Hz..20 MHz; default combo preset 1 kHz displayed as engineering unit).
The worker uses the same measurement core as the sweep worker, continuously repeats at the selected
frequency, auto-adjusts amplitude and shunt selection using the same S1/S2 thresholds, and raises
series of `DataSeries`; `LcrDataGrid` shows all parameters for the latest point. `SetFrequency`
updates the live frequency while running.

## Calibration subsystem

### Files and format

All calibration files are .NET `BinaryFormatter` serialized objects stored in the process current
directory (`Environment.CurrentDirectory`), names exactly:

| File | Serialized type | Meaning |
| --- | --- | --- |
| `CalFreq.dat` | `double[]` | calibration frequencies (Hz), one per calibration sample point (from `ImpedanceReal` data items) |
| `CalOpen.dat` | `List<Complex[]>` | open-circuit complex impedance per shunt index 0..2 |
| `CalClosed.dat` | `List<Complex[]>` | short-circuit complex impedance per shunt index 0..2 |
| `CalRef.dat` | `List<Complex[]>` | optional reference-resistor complex impedance per shunt index (only present when reference calibration was done) |
| `CalAmp.dat` | `Complex[]` | optional amplitude calibration array (declared/read/saved by `CalibrationData`, not populated by the Open/Short/Ref UI flow) |

`CalibrationData` also holds non-serialized per-run values `shunt[3]` (initialized from
`Shunt0..2`, i.e. 34/500/5000) and `gain` (initialized to 16, exposed via
`MeasurementEngine.LjYV...` property). Deleting the `Cal*.dat` files or `LoadCalibration` failure
results in empty calibration ("No Calibration available").

### Flow

- Calibration UI (`CalibrationModeForm`) offers:
  - `Perform Open/Short Calibration`
  - `Perform Open/Short/Reference Calibration` (requires a reference resistor; note typo
    "mothod" in original label)
- After choosing, `ImpedanceModeView` drives three sweeps per calibration type: Open, then Short,
  and optionally Reference; for each sweep it loops through all three shunts (0, 1, 2). The
  calibration frequency span is the currently entered start/stop frequency and sample count.
- At each completed point `MeasurementEngine.BuildCalibrationData(series, type, shuntIndex)`
  extracts `ImpedanceReal`/`ImpedanceImaginary` data items, stores them per shunt and applies a
  smoothing filter: 4 passes of 3-point neighbor averaging (each pass only for points with
  frequency below thresholds 10, 100, 10 000, 500 000 Hz). `Reference` arrays are allocated on
  first reference calibration.
- Calibration completes → `MeasurementEngine.SaveCalibration()` writes the files, records
  `CalibrationStart`/`CalibrationEnd` (via `CalFreq` min/max displayed in status bar), sets
  `UseCalibration = true`, saves config, shows `Calibration complete`.
- Prompts match manual: first `Prepare for Open Probes Calibration`, then
  `Prepare for Shorted Probes Calibration` (text from source strings; manual describes the same
  Open → Short → (Ref) sequence).

### Correction formula (`MeasurementEngine.ApplyCalibration`)

For frequency `f` and active shunt index `i` (forced to 0 when `UseActivePlugIn == false`), it
linearly interpolates `Open = O(f)`, `Short = S(f)`, and if available `Ref = R(f)` (complex arrays)
from the calibration tables, and returns raw input unchanged when calibration is missing or length
mismatch. With raw measured complex `Zm`:

- Open/Short only:
  `Z_corr = (S - Zm) / (Zm - O) * O`
- Open/Short/Reference (when `CalRef` length matches):
  `Z_corr = (S - Zm) * (R - O) / ((Zm - O) * (S - R)) * Reference`

where `Reference` is `MainSettings.Reference` (value 1 in shipped config, the known reference
resistor value used by the standard 1-port calibration formula). Outside the calibration frequency
range the nearest endpoint values are used. `GetCalibrationDescription()` reports
`"No Calibration available"`, `"Open/Short"`, or `"Open/Short/Ref"`.

### Phase compensation (experimental)

`GetPhaseCompensation(f, shuntIndex, zMagnitude)` returns 0 unless `shuntIndex == 0` and
`f >= 10 kHz` and phase compensation is enabled in UI (caller checks the setting).

- Base weight is piecewise-linear interpolation of `{0, 1, 3.5, 100}` → `{0, 0.2, 0.4, 0.5}`
  as a function of impedance magnitude; for `f < 100 kHz` it is scaled by `f/100 kHz`.
- Table correction: 200-point log frequency table 10 kHz..10 MHz → 200-point correction table
  0..-12.5055 degrees, linearly interpolated in log-frequency and converted from degrees to
  radians (`deg * π / 180`).
- The correction angle is subtracted from the measured DUT phase:
  `Dut = FromPolarCoordinates(|Dut| / Gain, Dut.Phase - correctionRadians)`.

## AppSettings / configuration format

`AppConfigFile` reads/writes the `<appSettings>` section of `ImpedanceAnalyzer.exe.config`
(`ConfigurationManager.AppSettings`/`ConfigurationManager.RefreshSection("appSettings")` or XML
document edit; see `AppConfigFile.cs`). Keys are hierarchical strings:

- `ChartSettingList/count = 18`, then
  `ChartSettingList/ChartSetting/<1..18>/<Identity|GroupId|ShortCode|Enabled|Color|Width|MaxScaleIndex|MinScaleIndex|LinLogIndex|LeftRightIndex|PlotNegative|ID|Index>`
- `main/MainSettings/0/<StartFrequency|StopFrequency|CenterFrequency|SpanFrequency|MaxAmplitudeIndex|Samples|UseCalibration|UsePhaseCompensation|CalibrationStart|CalibrationEnd|Shunt1Limit|Shunt2Limit|Shunt0|Shunt1|Shunt2|Gain|ID|Index|Speed|Reference|UseActivePlugIn|PassiveShunt|IsReferenceCalibration>`

`MaxAmplitudeIndex` defaults to 4 (200 mVpp option). `Speed=2` → High. Amplitude options
internal peak values: 10 mVpp=0.005, 20 mVpp=0.01, 50 mVpp=0.025, 100 mVpp=0.05, 200 mVpp=0.1,
500 mVpp=0.25, 1 Vpp=0.5, 2 Vpp=1.0, 2.5 Vpp=1.25, 3 Vpp=1.5, 4 Vpp=2.0.

## DWF API map (`dwf.dll`)

| Wrapper | P/Invoke functions used |
| --- | --- |
| `DwfDevice` | `FDwfEnum`, `FDwfEnumDeviceType`, `FDwfEnumDeviceIsOpened`, `FDwfEnumUserName`, `FDwfEnumDeviceName`, `FDwfEnumSN`, `FDwfDeviceReset`, `FDwfDeviceOpen`, `FDwfDeviceClose`, `FDwfDeviceCloseAll`, `FDwfGetLastError`, `FDwfGetLastErrorMsg`, `FDwfGetVersion` |
| `DwfAnalogOut` | `FDwfAnalogOutCount`, `FDwfAnalogOutNodeEnableSet/Get`, `NodeFunctionInfo/Set/Get`, `NodeFrequencyInfo/Set/Get`, `NodeAmplitudeInfo/Set/Get`, `NodeOffsetInfo/Set/Get`, `NodeSymmetryInfo/Set/Get`, `NodePhaseInfo/Set/Get`, `FDwfAnalogOutConfigure`, `MasterSet/Get`, `TriggerSourceInfo/Set/Get`, `RunInfo/Set/Get/Status` |
| `DwfAnalogIn` | `FDwfAnalogInConfigure`, `Status`, `StatusSamplesLeft/Valid`, `StatusIndexWrite`, `StatusAutoTriggered`, `StatusData`, `StatusSample`, `FrequencyInfo/Set/Get`, `BufferSizeInfo/Set/Get`, `AcquisitionModeSet` (Single/ScanScreen/etc.), `ChannelCount`, `ChannelEnableSet`, `ChannelRangeSet`, `ChannelOffsetSet`, `TriggerSourceSet`, `TriggerAutoTimeoutSet`, `TriggerTypeSet`, `TriggerChannelSet`, `TriggerLevelSet`, `TriggerConditionSet`, `FDwfDigitalInReset` (declared here) |
| `DwfDigitalIo` | `FDwfDigitalIOReset`, `FDwfDigitalIOOutputEnableSet/Get`, `FDwfDigitalIOOutputSet`, plus digital-in configuration/status declarations (`FDwfDigitalInReset/Configure/Status/...`, clock/divider/sample format) |
| `DwfAnalogIo` | `FDwfAnalogIOReset`, `Configure`, `Status`, `EnableInfo/Set/Get/Status`, `ChannelCount`, `ChannelName`, `ChannelInfo`, `ChannelNodeName`, `ChannelNodeInfo`, `ChannelNodeSetInfo/Set/Get/Status` |

Key measurement calls in sequence: `FDwfDeviceOpen` → `FDwfAnalogOutNodeEnableSet`/`FunctionSet`
(Sine)/`FrequencySet`/`AmplitudeSet`/`OffsetSet`/`Configure` → `FDwfAnalogInChannelRangeSet`
(5 V both channels)/`ChannelEnableSet`/`BufferSizeSet(8192)`/`FrequencySet(sampleRate)`/
`AcquisitionModeSet`/`TriggerSourceSet(None or Auto)`/`Configure` → `FDwfAnalogInStatus` +
`FDwfAnalogInStatusData` → `FDwfDigitalIOOutputEnableSet(15)` + `FDwfDigitalIOOutputSet(mask)` →
`FDwfAnalogIOChannelNodeSet` for ±5 V supplies.
