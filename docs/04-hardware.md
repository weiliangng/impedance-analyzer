# Hardware: plugin v2.2, passive configuration and Analog Discovery 2 hookup

Sources: `Plugin_v2.2/Plugin_v2.2/Schematic.pdf` (EAGLE sheet dated 31-May-19 18:22:50,
file `input_amp_v2.2.sch`), `Board_v2.2.pdf`, `Passive_Schematic.pdf`, `Plugin_v2.2/Readme.txt`,
`IMG_20190531_171728.jpg`, the manual PDF and the recovered DWF control code. Extracted PDF text is
in `docs/pdf-text/`.

## Plugin board v2.2

- **Title on schematic**: "Impedance Analyzer Plug-in Board for Analog Discovery".
- **Board drawing**: "Impedance Analyzer Rev 2.2", "TheStuffMade.com", dimensions 62.92 × 45.19 mm;
  terminals marked `F-`, `S-`, `F+`, `S+`, `GND`, `GND`; warning "Discharge DUT".
- **Active devices**:
  - `IC1`, `IC2`: **AD8039** dual high-speed op-amps (both halves used: IC1A/B, IC2A/B) — input
    amplifiers / buffers for the force/sense channels (the user-provided research mentioned
    AD8038; the actual v2.2 schematic shows AD8039).
  - `IC3`, `IC5`, `IC6`: three **74HC4053** (SO16, triple 2-channel analog multiplexer) packages,
    switching shunt ranges and routing the force/sense/monitor signals (`LOW`, `MED`, `HI`,
    `W_OUT1`, `W_MON`, `S_LOW`, `S_MED`, `S_HI`, `I+`, `A_OUT+`, `A_OUT-`).
  - `ST1-3..ST1-6` / `MSFW6`: dual/small-signal MOSFET array used around the input protection /
    switching network.
  - `D1–D4`, `D9–D11`: **BAV99** dual series diodes — input clamping/protection.
- **Passive components**:
  - Input amplifier networks: `R1`, `R2`, `R3`, `R4`, `R7`, `R8`, `R9`, `R10` = 1 kΩ;
    `R5`, `R6`, `R11`, `R12` = 3 kΩ (gain-setting divider networks around the AD8039 stages);
    `R13/R14`-type feedback positions correspond to the 1k/3k pairs shown.
  - Shunt resistor pairs:
    - Low range: `R15`, `R16` = 68 Ω each → 34 Ω effective (matches `Shunt0=34`).
    - Mid range: `R19`, `R20` = 1 kΩ each → 500 Ω effective (matches `Shunt1=500`).
    - High range: `R17`, `R18` = 10 kΩ each → 5 kΩ effective (matches `Shunt2=5000`).
  - Compensation capacitors: `C15`, `C16` = **10 pF ceramic** per `Readme.txt` (the schematic's
    default value text shows 10 nF, which is why the README explicitly corrects it); decoupling
    `C1`, `C6`, `C9`, `C10`, `C19`, `C22`, `C2` = 100 nF; bulk `C4`, `C7` = 10 µF; 10 nF/100 nF
    pairs near each op-amp supply.
- **Power**: board uses `V+`, `V-`, `GND` from the Analog Discovery (the app enables ±5 V supplies
  at 50 mA each on connect).
- **Host interface**: Analog Discovery WaveGen/Scope/trigger pins plus four digital control lines
  (`ENABLE_AMP`, `LOW`, `MED`, `HI`). The app drives them through the AD2 DIO pins:
  `ConfigureDigitalOutputs(15)` enables DIO0..DIO3; `SetDigitalOutputs(relayBit + 2^shuntIndex)`
  sets `ENABLE_AMP`/relay on bit 0 and one-hot LOW/MED/HI on bits 1–3.
- **Mechanical/photo**: `IMG_20190531_171728.jpg` shows the assembled v2.2 board; Gerbers are
  `input_amp_v2.2.{cmp,plc,sol,stc,sts,gpi,drd,dri}` (top/bottom copper, solder mask, silkscreen,
  paste, drill).

## Passive configuration (no plugin)

`Passive_Schematic.pdf` ("Impedance Analyzer Passive Configuration") shows the fallback when
`UseActivePlugIn=False`:

- AD2 WaveGen `W1` drives the DUT through a **100 Ω** series resistor `R1` (`PassiveShunt=100`).
- AD2 scope channel 1 measures the reference/node voltage, channel 2 measures across the DUT;
  grounds common.
- Effective gain is 1 (`AppInfo.Gain` returns 1 in passive mode), no shunt switching is performed,
  and only calibration slot 0 is used (`ApplyCalibration` forces shunt index 0).

## Analog Discovery 2 usage in the app

- The target is the original Analog Discovery 2 (the manual and archived Audio Analyzer Suite
  page refer to Analog Discovery 1 & 2; the app enumerates DWF devices generically with
  `FDwfEnum`/`FDwfDeviceOpen`).
- AWG channel 1: Sine, 1 Hz..20 MHz, amplitude auto-regulated by measurement loop (UI amplitude
  selector 10 mVpp..4 Vpp, default 200 mVpp), offset 0.
- Scope channels 1 and 2: both enabled, 5 V range, 8192-sample buffer, acquisition sample rate
  chosen from frequency and Speed setting (`GetMaxSampleRate`).
- Digital I/O: DIO0..DIO3 outputs as described above; initial state after connect `0b0010`.
- Analog I/O (power supplies): V+ = +5 V @ 0.05 A, V- = −5 V @ 0.05 A enabled on connect.
- The original executable is AnyCPU (`COR20` flags `0x1`) and runs as a 64-bit process on 64-bit
  Windows, loading the x64 `C:\Windows\System32\dwf.dll` (v3.25.1 present on the test machine from
  the installed WaveForms/Digilent runtime). The rebuilt executable matches this architecture.

## Calibration and measurement procedure (manual + code)

1. **Calibrate the AD2 itself in WaveForms first**, without the impedance attachment. Use a good
   multimeter (preferably ≥20,000 counts) and jumper wires; let the AD2 warm up. Run the WaveForms
   Device Manager calibration wizard and verify the two scope channels are closely matched.
2. Close WaveForms, plug in the Impedance Analyzer attachment, start the app.
3. Set start/stop frequency and sample count (manual recommends 200–500 points; more points =
   slower but more accurate) for the span to calibrate.
4. Click **Calibrate** → choose `Open/Short Calibration` or `Open/Short/Reference Calibration`
   (the latter needs a reference resistor). Configure Kelvin clips/probes open (`Force-` shorted
   to `Sense-`, `Force+` to `Sense+`; consistent contact points recommended, e.g. power-resistor
   leads), confirm the prompt, and wait: the scan runs the frequency span for each of the 3
   shunts. Then prepare shorted probes (tips close together, as near as possible to the open
   contact point), confirm, and the short scan runs across all 3 shunts. Reference calibration
   additionally measures the reference resistor. Calibration data is saved to `Cal*.dat` and
   auto-loaded at startup; enable the **Calibration** checkbox to apply it.
5. Recalibrate after changing probes/fixtures/wiring, after software updates, and after WaveForms
   updates (full WaveForms recalibration first); allow warm-up before critical measurements.
6. Measurements: **Frequency range** start/stop or center/span; **Output Amplitude** (manual says
   locked at max 200 mVpp across DUT); **S1/S2** shunt switch thresholds in ohms (defaults 10 Ω
   and 1000 Ω: <S1 low shunt, S1..S2 mid shunt, >S2 high shunt; inductors may prefer S1=1,
   S2=100000); **Phase Compensation** experimental high-frequency AD roll-off correction;
   **Memory** 1–8 slots with Import/Export CSV and Clear (the 2019 manual still calls Memory
   work-in-progress/disabled, but the shipped 2.0 UI implements it); **Single** vs
   **Continuous** scan; chart configuration via trace checkboxes/colors/axes.
7. Safety warning in the manual: always discharge the DUT before connecting; residual charge can
   damage the plugin board and the Analog Discovery.

Manual references: Agilent/Keysight *Impedance Measurement Handbook* (PDF included in the
release), EEVBlog member "The Electrician" reference capacitor/inductor measurements (thanks in
About dialog), and Uli for lending an AD2 for compatibility testing.
