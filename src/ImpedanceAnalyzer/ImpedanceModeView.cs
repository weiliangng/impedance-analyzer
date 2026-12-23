using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Web;
using System.Windows.Forms;

public class ImpedanceModeView : UserControl
{
	private const double MinFrequency = 1.0;

	private const double MaxFrequency = 20000000.0;

	private AnalogDiscoveryDevice device;

	private SweepMeasurementWorker measurementWorker;

	private List<List<DataSeries>> memorySeries = new List<List<DataSeries>>();

	private List<string> memoryDescriptions = new List<string>();

	private int activeMemoryIndex;

	private List<TraceData> comparisonTraces = new List<TraceData>();

	private List<TraceData> activeMeasurementTraces = new List<TraceData>();

	private bool isCalibrating;

	private bool calibrationCancelRequested;

	private MeasurementEngine.CalibrationStage calibrationStage;

	private MeasurementEngine.CalibrationType calibrationType;

	private int shuntIndex = 2;

	private IContainer components;

	private Button exportButton;

	private Label spanLabel;

	private Label stopLabel;

	private Label centerLabel;

	private Label startLabel;

	private GroupBox frequencyGroupBox;

	private RadioButton centerSpanRadioButton;

	private RadioButton startStopRadioButton;

	private ComboBox stopComboBox;

	private ComboBox centerComboBox;

	private ComboBox spanComboBox;

	private ComboBox startComboBox;

	private GroupBox outputGroupBox;

	private Label maxAmplitudeLabel;

	private ComboBox amplitudeComboBox;

	private Label memoryLabel;

	private Button calibrateButton;

	private Button singleButton;

	private Button continuousButton;

	private Label speedLabel;

	private TextBox shunt1LimitTextBox;

	private GroupBox measurementGroupBox;

	private Label shunt1UnitLabel;

	private Label shunt2UnitLabel;

	private ComboBox speedComboBox;

	private TextBox shunt2LimitTextBox;

	private Label shunt2Label;

	private Label shunt1Label;

	private CheckBox phaseCompensationCheckBox;

	private CheckBox useCalibrationCheckBox;

	private Label samplesLabel;

	private ComboBox samplesComboBox;

	private Panel controlPanel;

	private ImpedanceChart impedanceChart;

	private Panel dataPanel;

	private DataItemList traceItemList;

	private Panel expandButtonPanel;

	private DeviceStatusView deviceStatusView;

	private Button expandButton;

	private ThemedCheckBox memory2CheckBox;

	private ThemedCheckBox memory1CheckBox;

	private ThemedCheckBox memory4CheckBox;

	private ThemedCheckBox memory3CheckBox;

	private ThemedCheckBox memory8CheckBox;

	private ThemedCheckBox memory7CheckBox;

	private ThemedCheckBox memory6CheckBox;

	private ThemedCheckBox memory5CheckBox;

	private ToolTip toolTip;

	private Button importButton;

	private Button clearButton;

	private TabControl infoTabControl;

	private TabPage descriptionTabPage;

	private TabPage deviceTabPage;

	private TextBox descriptionTextBox;

	private List<ThemedCheckBox> memoryCheckBoxes => new List<ThemedCheckBox> { memory1CheckBox, memory2CheckBox, memory3CheckBox, memory4CheckBox, memory7CheckBox, memory6CheckBox, memory5CheckBox, memory8CheckBox };

	public ImpedanceModeView()
	{
		InitializeComponent();
		for (int i = 0; i < 8; i++)
		{
			memorySeries.Add(new List<DataSeries>());
			memoryDescriptions.Add(string.Empty);
		}
		((Control)dataPanel).Width = (TraceSettingsRow.CollapsedWidth + 22);
		traceItemList.OptionsChanged += OnOptionsChanged;
		impedanceChart.CursorFrequencyChanged += OnMeasurementProgress;
		comparisonTraces = new List<TraceData>();
		PopulateAmplitudeOptions();
		phaseCompensationCheckBox.Checked = AppSettings.Main.UsePhaseCompensation;
		useCalibrationCheckBox.Checked = AppSettings.Main.UseCalibration;
		shunt1LimitTextBox.Text = AppSettings.Main.Shunt1Limit.ToString("0.0");
		shunt2LimitTextBox.Text = AppSettings.Main.Shunt2Limit.ToString("0.0");
		startComboBox.TextChanged += OnFrequencyInputChanged;
		stopComboBox.TextChanged += OnFrequencyInputChanged;
		spanComboBox.TextChanged += OnFrequencyTextChanged;
		centerComboBox.TextChanged += OnFrequencyTextChanged;
		samplesComboBox.TextChanged += OnSamplesChanged;
		speedComboBox.SelectedIndexChanged += OnSpeedChanged;
		descriptionTextBox.TextChanged += OnDescriptionTextChanged;
		foreach (ThemedCheckBox item in memoryCheckBoxes)
		{
			item.CheckStateChanged += OnMemoryCheckBoxChanged;
		}
	}

	private void OnDescriptionTextChanged(object sender, EventArgs e)
	{
		memoryDescriptions[activeMemoryIndex] = ((Control)descriptionTextBox).Text;
	}

	private void OnMemoryCheckBoxChanged(object sender, EventArgs e)
	{
		if (!(sender is ThemedCheckBox memoryCheckBox))
		{
			return;
		}
		if (((CheckBox)memoryCheckBox).CheckState != CheckState.Checked || activeMemoryIndex == memoryCheckBox.Index)
		{
			if (((CheckBox)memoryCheckBox).CheckState == CheckState.Indeterminate && memorySeries[memoryCheckBox.Index].Count == 0)
			{
				((CheckBox)memoryCheckBox).CheckState = CheckState.Checked;
				return;
			}
		}
		else
		{
			((CheckBox)memoryCheckBoxes.Where((ThemedCheckBox checkBox) => checkBox.Index == activeMemoryIndex).Single()).CheckState = CheckState.Unchecked;
			activeMemoryIndex = memoryCheckBox.Index;
		}
		bool hasCheckedMemory = false;
		foreach (ThemedCheckBox checkBox in memoryCheckBoxes)
		{
			if (((CheckBox)checkBox).CheckState == CheckState.Checked)
			{
				hasCheckedMemory = true;
				break;
			}
		}
		if (!hasCheckedMemory)
		{
			((CheckBox)memoryCheckBoxes.Where((ThemedCheckBox checkBox) => checkBox.Index == activeMemoryIndex).Single()).CheckState = CheckState.Checked;
		}
		foreach (ThemedCheckBox checkBoxEntry in memoryCheckBoxes)
		{
			switch (((CheckBox)checkBoxEntry).CheckState)
			{
			case CheckState.Unchecked:
				if (memorySeries[checkBoxEntry.Index].Count != 0)
				{
					toolTip.SetToolTip(((Control)checkBoxEntry), "Hidden results");
				}
				else
				{
					toolTip.SetToolTip(((Control)checkBoxEntry), "Empty memory");
				}
				break;
			case CheckState.Checked:
				toolTip.SetToolTip(((Control)checkBoxEntry), "Active memory");
				break;
			case CheckState.Indeterminate:
				toolTip.SetToolTip(((Control)checkBoxEntry), "Display for comparison");
				break;
			}
		}
		UpdateTraces();
	}

	internal void AttachDevice(AnalogDiscoveryDevice deviceInstance)
	{
		device = deviceInstance;
		device.DeviceConnected += OnDeviceConnected;
		device.DeviceError += OnDeviceError;
		deviceStatusView.UpdateView(device);
		if (!device.IsDeviceConnected)
		{
			((Control)singleButton).Enabled = false;
			((Control)continuousButton).Enabled = false;
			((Control)calibrateButton).Enabled = false;
		}
	}

	private void OnDeviceError(object sender, DeviceErrorEventArgs e)
	{
		((Control)this).Invoke(((Delegate)(Action)delegate
		{
			((Control)singleButton).Enabled = false;
			((Control)continuousButton).Enabled = false;
			((Control)calibrateButton).Enabled = false;
		}));
	}

	private void OnDeviceConnected(object sender, DeviceConnectedEventArgs e)
	{
		((Control)this).Invoke(((Delegate)(Action)delegate
		{
			((Control)singleButton).Enabled = true;
			((Control)calibrateButton).Enabled = true;
			((Control)continuousButton).Enabled = true;
		}));
	}

	public void StartMeasurement()
	{
		if (measurementWorker != null && measurementWorker.IsRunning)
		{
			measurementWorker.StartMeasurement();
		}
	}

	private void OnSpeedChanged(object sender, EventArgs e)
	{
		AppSettings.Main.Speed = (int)GetSelectedSpeed();
		AppSettings.SaveToConfig();
	}

	private void OnSamplesChanged(object sender, EventArgs e)
	{
		AppSettings.Main.Samples = GetSamplesInput();
		AppSettings.SaveToConfig();
	}

	private void OnOptionsChanged(object sender, EventArgs e)
	{
		AppSettings.SaveToConfig();
		UpdateTraces();
	}

	private List<TraceData> BuildComparisonTraces()
	{
		double colorScale = 1.2;
		List<TraceData> result = new List<TraceData>();
		foreach (ThemedCheckBox memoryCheckBox in memoryCheckBoxes)
		{
			if (((CheckBox)memoryCheckBox).CheckState != CheckState.Indeterminate)
			{
				continue;
			}
			List<TraceData> traceList = traceItemList.GetEnabledTraceDataList();
			foreach (TraceData trace in traceList)
			{
				byte red = (byte)(((double)(int)trace.Color.R * colorScale > 255.0) ? 255.0 : ((double)(int)trace.Color.R * colorScale));
				byte green = (byte)(((double)(int)trace.Color.G * colorScale > 255.0) ? 255.0 : ((double)(int)trace.Color.G * colorScale));
				byte blue = (byte)(((double)(int)trace.Color.B * colorScale > 255.0) ? 255.0 : ((double)(int)trace.Color.B * colorScale));
				if (trace.LineWidth - 1f >= 1f)
				{
					trace.LineWidth -= 1f;
				}
				trace.Color = Color.FromArgb(red, green, blue);
				foreach (DataSeries series in memorySeries[memoryCheckBox.Index])
				{
					trace.AddDataPoint(series);
				}
			}
			result.AddRange(traceList);
		}
		return result;
	}

	private void UpdateTraces()
	{
		comparisonTraces.Clear();
		comparisonTraces.AddRange(BuildComparisonTraces());
		List<TraceData> traceList = traceItemList.GetEnabledTraceDataList();
		foreach (TraceData trace in traceList)
		{
			foreach (DataSeries series in memorySeries[activeMemoryIndex])
			{
				trace.AddDataPoint(series);
			}
		}
		comparisonTraces.AddRange(traceList);
		((Control)descriptionTextBox).Text = memoryDescriptions[activeMemoryIndex];
		impedanceChart.UpdateTraces(comparisonTraces);
	}

	private void OnFrequencyTextChanged(object sender, EventArgs e)
	{
		centerSpanRadioButton.Checked = true;
	}

	private void OnFrequencyInputChanged(object sender, EventArgs e)
	{
		double frequency = 0.0;
		if (TryGetStartFrequency(out frequency))
		{
			AppSettings.Main.StartFrequency = frequency;
		}
		if (TryGetStopFrequency(out frequency))
		{
			AppSettings.Main.StopFrequency = frequency;
		}
		AppSettings.SaveToConfig();
		startStopRadioButton.Checked = true;
	}

	private void PopulateAmplitudeOptions()
	{
		amplitudeComboBox.Items.Clear();
		amplitudeComboBox.Items.Add(((object)new UnitOption("10 mVpp", 0.005)));
		amplitudeComboBox.Items.Add(((object)new UnitOption("20 mVpp", 0.01)));
		amplitudeComboBox.Items.Add(((object)new UnitOption("50 mVpp", 0.025)));
		amplitudeComboBox.Items.Add(((object)new UnitOption("100 mVpp", 0.05)));
		amplitudeComboBox.Items.Add(((object)new UnitOption("200 mVpp", 0.1)));
		amplitudeComboBox.Items.Add(((object)new UnitOption("500 mVpp", 0.25)));
		amplitudeComboBox.Items.Add(((object)new UnitOption("1 Vpp", 0.5)));
		amplitudeComboBox.Items.Add(((object)new UnitOption("2 Vpp", 1.0)));
		amplitudeComboBox.Items.Add(((object)new UnitOption("2.5 Vpp", 1.25)));
		amplitudeComboBox.Items.Add(((object)new UnitOption("3 Vpp", 1.5)));
		amplitudeComboBox.Items.Add(((object)new UnitOption("4 Vpp", 2.0)));
		((ListControl)amplitudeComboBox).SelectedIndex = AppSettings.Main.MaxAmplitudeIndex;
		samplesComboBox.Items.Clear();
		samplesComboBox.Items.Add(((object)10));
		samplesComboBox.Items.Add(((object)20));
		samplesComboBox.Items.Add(((object)50));
		samplesComboBox.Items.Add(((object)100));
		samplesComboBox.Items.Add(((object)200));
		samplesComboBox.Items.Add(((object)300));
		samplesComboBox.Items.Add(((object)500));
		samplesComboBox.Items.Add(((object)1000));
		((ListControl)samplesComboBox).SelectedIndex = 4;
		startComboBox.Items.Clear();
		ComboBox.ObjectCollection startItems = startComboBox.Items;
		object[] frequencyUnits = UnitFormatter.GetFrequencyUnits();
		startItems.AddRange(frequencyUnits);
		((ListControl)startComboBox).SelectedIndex = 6;
		stopComboBox.Items.Clear();
		ComboBox.ObjectCollection stopItems = stopComboBox.Items;
		frequencyUnits = UnitFormatter.GetFrequencyUnits();
		stopItems.AddRange(frequencyUnits);
		((ListControl)stopComboBox).SelectedIndex = 20;
		centerComboBox.Items.Clear();
		ComboBox.ObjectCollection centerItems = centerComboBox.Items;
		frequencyUnits = UnitFormatter.GetFrequencyUnits();
		centerItems.AddRange(frequencyUnits);
		((ListControl)centerComboBox).SelectedIndex = 15;
		spanComboBox.Items.Clear();
		ComboBox.ObjectCollection spanItems = spanComboBox.Items;
		frequencyUnits = UnitFormatter.GetFrequencyUnits();
		spanItems.AddRange(frequencyUnits);
		((ListControl)spanComboBox).SelectedIndex = 15;
		((Control)startComboBox).Text = UnitFormatter.FormatValue(AppSettings.Main.StartFrequency, 3, 0, addSpaceBeforeUnit: true, "Hz", useMetricPrefix: true);
		((Control)stopComboBox).Text = UnitFormatter.FormatValue(AppSettings.Main.StopFrequency, 3, 0, addSpaceBeforeUnit: true, "Hz", useMetricPrefix: true);
		samplesComboBox.Text = AppSettings.Main.Samples.ToString();
		speedComboBox.SelectedIndex = AppSettings.Main.Speed;
	}

	private void OnMeasurementProgress(object sender, MeasurementProgressEventArgs e)
	{
		if ((measurementWorker != null && measurementWorker.IsRunning) || memorySeries[activeMemoryIndex] == null)
		{
			return;
		}
		List<DataSeries> seriesList = memorySeries[activeMemoryIndex];
		bool lockTaken = false;
		try
		{
			Monitor.Enter(((object)seriesList), ref lockTaken);
			for (int i = 1; i < memorySeries[activeMemoryIndex].Count; i++)
			{
				if (memorySeries[activeMemoryIndex][i - 1].Items[0].Frequency <= e.Frequency && !(memorySeries[activeMemoryIndex][i].Items[0].Frequency < e.Frequency))
				{
					traceItemList.UpdateView(memorySeries[activeMemoryIndex][i]);
					break;
				}
			}
		}
		finally
		{
			if (lockTaken)
			{
				Monitor.Exit(((object)seriesList));
			}
		}
	}

	private SweepMeasurementWorker.AcquisitionSpeed GetSelectedSpeed()
	{
		return ((ListControl)speedComboBox).SelectedIndex switch
		{
			0 => SweepMeasurementWorker.AcquisitionSpeed.Low, 
			1 => SweepMeasurementWorker.AcquisitionSpeed.Medium, 
			2 => SweepMeasurementWorker.AcquisitionSpeed.High, 
			_ => SweepMeasurementWorker.AcquisitionSpeed.Medium, 
		};
	}

	private double GetSelectedAmplitude()
	{
		return ((UnitOption)amplitudeComboBox.SelectedItem).Value;
	}

	private int GetSamplesInput()
	{
		return int.Parse(((Control)samplesComboBox).Text);
	}

	private bool TryGetStartFrequency(out double startFrequency)
	{
		startFrequency = 0.0;
		if (startStopRadioButton.Checked)
		{
			if (!UnitFormatter.TryParseFrequency(((Control)startComboBox).Text, out startFrequency))
			{
				return false;
			}
		}
		else
		{
			if (!UnitFormatter.TryParseFrequency(((Control)centerComboBox).Text, out var centerFrequency))
			{
				return false;
			}
			if (!UnitFormatter.TryParseFrequency(((Control)spanComboBox).Text, out var spanFrequency))
			{
				return false;
			}
			startFrequency = centerFrequency - spanFrequency / 2.0;
		}
		return true;
	}

	private bool TryGetStopFrequency(out double stopFrequency)
	{
		stopFrequency = 0.0;
		if (startStopRadioButton.Checked)
		{
			if (!UnitFormatter.TryParseFrequency(((Control)stopComboBox).Text, out stopFrequency))
			{
				return false;
			}
		}
		else
		{
			if (!UnitFormatter.TryParseFrequency(((Control)centerComboBox).Text, out var centerFrequency))
			{
				return false;
			}
			if (!UnitFormatter.TryParseFrequency(((Control)spanComboBox).Text, out var spanFrequency))
			{
				return false;
			}
			stopFrequency = centerFrequency + spanFrequency / 2.0;
		}
		return true;
	}

	private void OnStartStopClick(object sender, EventArgs e)
	{
		if (measurementWorker != null && measurementWorker.IsRunning)
		{
			if (measurementWorker != null)
			{
				measurementWorker.StartMeasurement();
			}
			return;
		}
		bool useCalibration = useCalibrationCheckBox.Checked;
		if (!ValidateAndApplyFrequencyInputs(useCalibration, continuous: false, isCalibration: false))
		{
			MessageBox.Show("Invalid frequency settings", "Impedance Analyzer");
			return;
		}
		((Control)singleButton).Text = "Stop";
		((Control)calibrateButton).Enabled = false;
		((Control)continuousButton).Enabled = false;
	}

	private void DisableControlsDuringMeasurement()
	{
		((Control)shunt1LimitTextBox).Enabled = false;
		((Control)shunt2LimitTextBox).Enabled = false;
		((Control)centerComboBox).Enabled = false;
		((Control)samplesComboBox).Enabled = false;
		((Control)spanComboBox).Enabled = false;
		((Control)startComboBox).Enabled = false;
		((Control)stopComboBox).Enabled = false;
		((Control)useCalibrationCheckBox).Enabled = false;
		((Control)centerSpanRadioButton).Enabled = false;
		((Control)startStopRadioButton).Enabled = false;
		((Control)phaseCompensationCheckBox).Enabled = false;
		((Control)speedComboBox).Enabled = false;
		((Control)clearButton).Enabled = false;
		((Control)exportButton).Enabled = false;
		((Control)importButton).Enabled = false;
		foreach (ThemedCheckBox item in memoryCheckBoxes)
		{
			((Control)item).Enabled = false;
		}
	}

	private void EnableControls()
	{
		((Control)shunt1LimitTextBox).Enabled = true;
		((Control)shunt2LimitTextBox).Enabled = true;
		((Control)centerComboBox).Enabled = true;
		((Control)samplesComboBox).Enabled = true;
		((Control)spanComboBox).Enabled = true;
		((Control)startComboBox).Enabled = true;
		((Control)stopComboBox).Enabled = true;
		((Control)useCalibrationCheckBox).Enabled = true;
		((Control)centerSpanRadioButton).Enabled = true;
		((Control)startStopRadioButton).Enabled = true;
		((Control)phaseCompensationCheckBox).Enabled = true;
		((Control)speedComboBox).Enabled = true;
		((Control)clearButton).Enabled = true;
		((Control)exportButton).Enabled = true;
		((Control)importButton).Enabled = true;
		foreach (ThemedCheckBox item in memoryCheckBoxes)
		{
			((Control)item).Enabled = true;
		}
	}

	private bool ValidateAndApplyFrequencyInputs(bool useCalibration, bool continuous, bool isCalibration)
	{
		bool inputsValid = true;
		int sampleCountValue = GetSamplesInput();
		double amplitudeValue = GetSelectedAmplitude();
		if (!TryGetStartFrequency(out var startFrequency))
		{
			inputsValid = false;
		}
		if (!TryGetStopFrequency(out var stopFrequency))
		{
			inputsValid = false;
		}
		if (inputsValid && !(startFrequency >= stopFrequency || startFrequency < 1.0 || stopFrequency > 20000000.0))
		{
			if (startStopRadioButton.Checked)
			{
				((Control)centerComboBox).Text = UnitFormatter.FormatValue((stopFrequency - startFrequency) / 2.0 + startFrequency, 3, 0, addSpaceBeforeUnit: true, "Hz", useMetricPrefix: true);
				((Control)spanComboBox).Text = UnitFormatter.FormatValue(stopFrequency - startFrequency, 3, 0, addSpaceBeforeUnit: true, "Hz", useMetricPrefix: true);
				startStopRadioButton.Checked = true;
			}
			else
			{
				((Control)startComboBox).Text = UnitFormatter.FormatValue(startFrequency, 3, 0, addSpaceBeforeUnit: true, "Hz", useMetricPrefix: true);
				((Control)stopComboBox).Text = UnitFormatter.FormatValue(stopFrequency, 3, 0, addSpaceBeforeUnit: true, "Hz", useMetricPrefix: true);
				centerSpanRadioButton.Checked = true;
			}
			impedanceChart.SetAxisRange(startFrequency, stopFrequency, isLogarithmic: true);
			List<DataSeries> seriesList = memorySeries[activeMemoryIndex];
			bool lockTaken = false;
			try
			{
				Monitor.Enter(((object)seriesList), ref lockTaken);
				memorySeries[activeMemoryIndex] = new List<DataSeries>();
			}
			finally
			{
				if (lockTaken)
				{
					Monitor.Exit(((object)seriesList));
				}
			}
			comparisonTraces.Clear();
			comparisonTraces.AddRange(BuildComparisonTraces());
			activeMeasurementTraces.Clear();
			activeMeasurementTraces.AddRange(traceItemList.GetEnabledTraceDataList());
			impedanceChart.SuppressCursorUpdates = true;
			if (startFrequency != stopFrequency && sampleCountValue > 1)
			{
				startFrequency *= 0.9;
				stopFrequency *= 1.1;
				if (startFrequency < 1.0)
				{
					startFrequency = 1.0;
				}
				if (stopFrequency > 20000000.0)
				{
					stopFrequency = 20000000.0;
				}
			}
			measurementWorker = new SweepMeasurementWorker(device, startFrequency, stopFrequency, sampleCountValue, amplitudeValue, shuntIndex, relayEnabledValue: true, useCalibration, isCalibration, continuous, GetSelectedSpeed());
			measurementWorker.MeasurementFinished += OnBackgroundMeasurementFinished;
			measurementWorker.MeasurementCompleted += OnMeasurementCompleted;
			measurementWorker.StopMeasurement();
			DisableControlsDuringMeasurement();
			return true;
		}
		return false;
	}

	private void OnMeasurementCompleted(object sender, MeasurementCompletedEventArgs e)
	{
		foreach (TraceData trace in activeMeasurementTraces)
		{
			trace.AddDataPoint(e.Series);
		}
		List<TraceData> traces = new List<TraceData>();
		traces.AddRange(comparisonTraces);
		traces.AddRange(activeMeasurementTraces);
		List<DataSeries> seriesList = memorySeries[activeMemoryIndex];
		bool lockTaken = false;
		try
		{
			Monitor.Enter(((object)seriesList), ref lockTaken);
			AddOrReplaceSeries(e.Series);
			((Control)this).Invoke(((Delegate)(Action)delegate
			{
				impedanceChart.SetCursorPosition(e.Series.Frequency);
				impedanceChart.UpdateTraces(traces);
				traceItemList.UpdateView(e.Series);
			}));
		}
		finally
		{
			if (lockTaken)
			{
				Monitor.Exit(((object)seriesList));
			}
		}
	}

	private void AddOrReplaceSeries(DataSeries series)
	{
		DataSeries existingSeries = memorySeries[activeMemoryIndex].FirstOrDefault((DataSeries candidateSeries) => candidateSeries.Frequency == series.Frequency);
		if (existingSeries == null)
		{
			memorySeries[activeMemoryIndex].Add(series);
		}
		else
		{
			existingSeries.Items = series.Items;
		}
	}

	private void OnBackgroundMeasurementFinished(object sender, EventArgs e)
	{
		((Control)this).Invoke(((Delegate)(Action)delegate
		{
			impedanceChart.SuppressCursorUpdates = false;
		}));
		if (isCalibrating)
		{
			if (!calibrationCancelRequested)
			{
				MeasurementEngine.BuildCalibrationData(memorySeries[activeMemoryIndex], calibrationStage, shuntIndex);
				if (shuntIndex <= 0)
				{
					if (calibrationStage != MeasurementEngine.CalibrationStage.Open || shuntIndex != 0)
					{
						((Control)this).Invoke(((Delegate)(Action)delegate
						{
							if (((calibrationType == MeasurementEngine.CalibrationType.OpenShort) & (calibrationStage == MeasurementEngine.CalibrationStage.Short) & (shuntIndex == 0)) | ((calibrationType == MeasurementEngine.CalibrationType.OpenShortRef) & (calibrationStage == MeasurementEngine.CalibrationStage.Ref) & (shuntIndex == 0)))
							{
								MeasurementEngine.SaveCalibration();
								double frequency = 0.0;
								TryGetStartFrequency(out frequency);
								AppSettings.Main.CalibrationStart = frequency;
								TryGetStopFrequency(out frequency);
								AppSettings.Main.CalibrationEnd = frequency;
								StatusBarHelper.SetCalibrationText(AppSettings.Main.CalibrationStart, AppSettings.Main.CalibrationEnd);
								if (AppSettings.Main.UseActivePlugIn)
								{
									shuntIndex = 2;
								}
								else
								{
									shuntIndex = 0;
								}
								calibrationStage = MeasurementEngine.CalibrationStage.None;
								calibrationType = MeasurementEngine.CalibrationType.None;
								isCalibrating = false;
								((Control)calibrateButton).Text = "Calibrate";
								((Control)singleButton).Enabled = true;
								((Control)calibrateButton).Enabled = true;
								((Control)continuousButton).Enabled = true;
								EnableControls();
								useCalibrationCheckBox.Checked = true;
								AppSettings.Main.UseCalibration = true;
								AppSettings.SaveToConfig();
								MessageBox.Show(((IWin32Window)this), "Calibration complete", "Impedance Analyzer");
								memorySeries[activeMemoryIndex].Clear();
								UpdateTraces();
							}
							else
							{
								ReferenceResistorForm referenceDialog = new ReferenceResistorForm();
								try
								{
									referenceDialog.UpdateView(AppSettings.Main.Reference);
									if (((Form)referenceDialog).ShowDialog(((IWin32Window)this)) == DialogResult.OK)
									{
										AppSettings.Main.Reference = referenceDialog.ResistorValue;
									}
								}
								finally
								{
									if (referenceDialog != null)
									{
										((IDisposable)referenceDialog).Dispose();
									}
								}
								calibrationStage = MeasurementEngine.CalibrationStage.Ref;
								if (AppSettings.Main.UseActivePlugIn)
								{
									shuntIndex = 2;
								}
								else
								{
									shuntIndex = 0;
								}
								ValidateAndApplyFrequencyInputs(useCalibration: false, continuous: false, isCalibration: true);
							}
						}));
						return;
					}
					((Control)this).Invoke(((Delegate)(Action)delegate
					{
						MessageBox.Show(((IWin32Window)this), "Prepare for Shorted Probes Calibration", "Impedance Analyzer");
						calibrationStage = MeasurementEngine.CalibrationStage.Short;
						if (!AppSettings.Main.UseActivePlugIn)
						{
							shuntIndex = 0;
						}
						else
						{
							shuntIndex = 2;
						}
						ValidateAndApplyFrequencyInputs(useCalibration: false, continuous: false, isCalibration: true);
					}));
				}
				else
				{
					((Control)this).Invoke(((Delegate)(Action)delegate
					{
						shuntIndex--;
						ValidateAndApplyFrequencyInputs(useCalibration: false, continuous: false, isCalibration: true);
					}));
				}
			}
			else
			{
				if (AppSettings.Main.UseActivePlugIn)
				{
					shuntIndex = 2;
				}
				else
				{
					shuntIndex = 0;
				}
				calibrationStage = MeasurementEngine.CalibrationStage.None;
				calibrationType = MeasurementEngine.CalibrationType.None;
				MeasurementEngine.LoadCalibration();
				AppSettings.Main.CalibrationStart = double.NaN;
				AppSettings.Main.CalibrationEnd = double.NaN;
				AppSettings.SaveToConfig();
				StatusBarHelper.SetCalibrationText(AppSettings.Main.CalibrationStart, AppSettings.Main.CalibrationEnd);
				((Control)this).Invoke(((Delegate)(Action)delegate
				{
					((Control)calibrateButton).Text = "Calibrate";
					MessageBox.Show(((IWin32Window)this), "Calibration aborted", "Impedance Analyzer");
					isCalibrating = false;
					calibrationCancelRequested = false;
					((Control)calibrateButton).Enabled = true;
					((Control)singleButton).Enabled = true;
					((Control)continuousButton).Enabled = true;
					EnableControls();
					useCalibrationCheckBox.Checked = false;
					memorySeries[activeMemoryIndex].Clear();
					UpdateTraces();
				}));
			}
			return;
		}
		((Control)this).Invoke(((Delegate)(Action)delegate
		{
			((Control)singleButton).Text = "Single";
			((Control)continuousButton).Text = "Continuous";
			if (device.IsDeviceConnected)
			{
				((Control)singleButton).Enabled = true;
				((Control)calibrateButton).Enabled = true;
				((Control)continuousButton).Enabled = true;
			}
			EnableControls();
		}));
	}

	private void OnCalibrateClick(object sender, EventArgs e)
	{
		if (isCalibrating)
		{
			calibrationCancelRequested = true;
			if (measurementWorker != null)
			{
				measurementWorker.StartMeasurement();
			}
			return;
		}
		CalibrationModeForm calibrationDialog = new CalibrationModeForm();
		try
		{
			if (((Form)calibrationDialog).ShowDialog() == DialogResult.OK)
			{
				((Control)calibrateButton).Enabled = true;
				((Control)calibrateButton).Text = "Cancel";
				((Control)singleButton).Enabled = false;
				((Control)continuousButton).Enabled = false;
				phaseCompensationCheckBox.Checked = false;
				AppSettings.Main.UsePhaseCompensation = phaseCompensationCheckBox.Checked;
				if (!AppSettings.Main.UseActivePlugIn)
				{
					shuntIndex = 0;
				}
				else
				{
					shuntIndex = 2;
				}
				isCalibrating = true;
				calibrationCancelRequested = false;
				calibrationStage = MeasurementEngine.CalibrationStage.Open;
				calibrationType = (calibrationDialog.IsOpenShortSelected ? MeasurementEngine.CalibrationType.OpenShort : MeasurementEngine.CalibrationType.OpenShortRef);
				MessageBox.Show(((IWin32Window)this), "Prepare for Open Probes Calibration", "Impedance Analyzer");
				if (ValidateAndApplyFrequencyInputs(useCalibration: false, continuous: false, isCalibration: true))
				{
					MeasurementEngine.LoadCalibration();
					AppSettings.Main.CalibrationStart = double.NaN;
					AppSettings.Main.CalibrationEnd = double.NaN;
					AppSettings.SaveToConfig();
					StatusBarHelper.SetCalibrationText(AppSettings.Main.CalibrationStart, AppSettings.Main.CalibrationEnd);
				}
				else
				{
					MessageBox.Show(((IWin32Window)this), "Invalid frequency settings, calibration aborted", "Impedance Analyzer");
					isCalibrating = false;
					((Control)calibrateButton).Enabled = true;
					((Control)singleButton).Enabled = true;
					((Control)continuousButton).Enabled = true;
				}
			}
		}
		finally
		{
			if (calibrationDialog != null)
			{
				((IDisposable)calibrationDialog).Dispose();
			}
		}
	}

	private void OnToggleTracePanelClick(object sender, EventArgs e)
	{
		if (((Control)dataPanel).Width > TraceSettingsRow.CollapsedWidth + 22)
		{
			((Control)dataPanel).Width = (TraceSettingsRow.CollapsedWidth + 22);
			((Control)expandButton).Text = "<<<<";
			traceItemList.CollapseTraceRows();
		}
		else
		{
			((Control)dataPanel).Width = (TraceSettingsRow.ExpandedWidth + 22);
			((Control)expandButton).Text = ">>>>";
			traceItemList.ExpandTraceRows();
		}
	}

	private void OnPhaseCompensationChanged(object sender, EventArgs e)
	{
		AppSettings.Main.UsePhaseCompensation = phaseCompensationCheckBox.Checked;
		AppSettings.SaveToConfig();
	}

	private void OnUseCalibrationChanged(object sender, EventArgs e)
	{
		AppSettings.Main.UseCalibration = useCalibrationCheckBox.Checked;
		AppSettings.SaveToConfig();
	}

	private void OnAmplitudeChanged(object sender, EventArgs e)
	{
		AppSettings.Main.MaxAmplitudeIndex = ((ListControl)amplitudeComboBox).SelectedIndex;
		AppSettings.SaveToConfig();
	}

	private void OnContinuousClick(object sender, EventArgs e)
	{
		if (measurementWorker != null && measurementWorker.IsRunning)
		{
			if (measurementWorker != null)
			{
				measurementWorker.StartMeasurement();
			}
			return;
		}
		bool useCalibration = useCalibrationCheckBox.Checked;
		if (ValidateAndApplyFrequencyInputs(useCalibration, continuous: true, isCalibration: false))
		{
			((Control)continuousButton).Text = "Stop";
			((Control)calibrateButton).Enabled = false;
			((Control)singleButton).Enabled = false;
		}
		else
		{
			MessageBox.Show("Invalid frequency settings", "Impedance Analyzer");
		}
	}

	private void OnShunt1LimitChanged(object sender, EventArgs e)
	{
		double limitValue = 0.0;
		if (double.TryParse(((Control)shunt1LimitTextBox).Text, out limitValue))
		{
			AppSettings.Main.Shunt1Limit = limitValue;
			AppSettings.SaveToConfig();
		}
	}

	private void OnShunt2LimitChanged(object sender, EventArgs e)
	{
		double limitValue = 0.0;
		if (double.TryParse(((Control)shunt2LimitTextBox).Text, out limitValue))
		{
			AppSettings.Main.Shunt2Limit = limitValue;
			AppSettings.SaveToConfig();
		}
	}

	private void OnExportCsvClick(object sender, EventArgs e)
	{
		if (memorySeries[activeMemoryIndex] != null && memorySeries[activeMemoryIndex].Count != 0)
		{
			SaveFileDialog saveFileDialog = new SaveFileDialog();
			try
			{
				((FileDialog)saveFileDialog).DefaultExt = "csv";
				((FileDialog)saveFileDialog).FileName = "impedance";
				((FileDialog)saveFileDialog).Title = "Export data to CSV";
				saveFileDialog.OverwritePrompt = true;
				if (((CommonDialog)saveFileDialog).ShowDialog(((IWin32Window)this)) == DialogResult.OK)
				{
					if (File.Exists(((FileDialog)saveFileDialog).FileName))
					{
						File.Delete(((FileDialog)saveFileDialog).FileName);
					}
					ExportCsv(((FileDialog)saveFileDialog).FileName);
				}
				return;
			}
			finally
			{
				if (saveFileDialog != null)
				{
					((IDisposable)saveFileDialog).Dispose();
				}
			}
		}
		MessageBox.Show("Nothing to export", "Impedance Analyzer");
	}

	private void ExportCsv(string filePath)
	{
		if (memorySeries[activeMemoryIndex] == null || memorySeries[activeMemoryIndex].Count == 0)
		{
			return;
		}
		StreamWriter writer = File.CreateText(filePath);
		try
		{
			string descriptionLine = ("Description:" + HttpUtility.UrlEncode(memoryDescriptions[activeMemoryIndex]));
			((TextWriter)writer).WriteLine(descriptionLine);
			string[] columnIdentities = (from dataItem in memorySeries[activeMemoryIndex][0].Items
				where dataItem.GroupId >= 0
				select dataItem.Identity).ToArray();
			string columnHeaderLine = string.Join(",", columnIdentities);
			((TextWriter)writer).WriteLine(columnHeaderLine);
			foreach (DataSeries series in memorySeries[activeMemoryIndex])
			{
				double[] values = (from dataItem in series.Items
					where dataItem.GroupId >= 0
					select dataItem.Value).ToArray();
				string dataValuesLine = string.Join(",", values);
				((TextWriter)writer).WriteLine(dataValuesLine);
			}
			((TextWriter)writer).Flush();
		}
		finally
		{
			if (writer != null)
			{
				((IDisposable)writer).Dispose();
			}
		}
	}

	private void OnImportCsvClick(object sender, EventArgs e)
	{
		OpenFileDialog openFileDialog = new OpenFileDialog();
		try
		{
			((FileDialog)openFileDialog).DefaultExt = "csv";
			((FileDialog)openFileDialog).Title = "Import CSV";
			if (((CommonDialog)openFileDialog).ShowDialog(((IWin32Window)this)) == DialogResult.OK)
			{
				string description;
				List<DataSeries> importedSeries = ImportCsv(((FileDialog)openFileDialog).FileName, out description);
				memorySeries[activeMemoryIndex] = importedSeries;
				memoryDescriptions[activeMemoryIndex] = description;
				impedanceChart.SetAxisRange(importedSeries.Min((DataSeries series) => series.Frequency) * 1.111111, importedSeries.Max((DataSeries series) => series.Frequency) * 0.9090909, isLogarithmic: true);
				((Control)descriptionTextBox).Text = description;
				traceItemList.UpdateView(importedSeries[0]);
				UpdateTraces();
			}
		}
		finally
		{
			if (openFileDialog != null)
			{
				((IDisposable)openFileDialog).Dispose();
			}
		}
	}

	private List<DataSeries> ImportCsv(string filePath, out string description)
	{
		List<DataSeries> importedSeries = new List<DataSeries>();
		StreamReader reader = File.OpenText(filePath);
		try
		{
			string line = ((TextReader)reader).ReadLine();
			if (!line.StartsWith("Description:"))
			{
				description = Path.GetFileNameWithoutExtension(filePath);
			}
			else
			{
				description = HttpUtility.UrlDecode(line.Substring(12));
				line = ((TextReader)reader).ReadLine();
			}
			List<string> columnNames = line.Split((new char[1] { ',' })).ToList();
			while (!reader.EndOfStream)
			{
				DataSeries series = new DataSeries();
				line = ((TextReader)reader).ReadLine();
				List<string> columnValues = line.Split((new char[1] { ',' })).ToList();
				for (int i = 0; i < columnValues.Count; i++)
				{
					series.Items.Add(CreateDataItemByIdentity(columnNames[i], 0.0, Convert.ToDouble(columnValues[i])));
				}
				series.Frequency = series.Items.Where((DataItem dataItem) => (dataItem.Identity == "Frequency")).FirstOrDefault().Value;
				foreach (DataItem seriesItem in series.Items)
				{
					seriesItem.Frequency = series.Frequency;
				}
				importedSeries.Add(series);
			}
			return importedSeries;
		}
		finally
		{
			if (reader != null)
			{
				((IDisposable)reader).Dispose();
			}
		}
	}

	private DataItem CreateDataItemByIdentity(string identity, double frequency, double value)
	{
		switch (StringHash.ComputeFnv1aHash(identity))
		{
		case 1614811524u:
			if ((identity == "SeriesInductance"))
			{
				return new DataItem(frequency, value, "SeriesInductance", "H", "Ls", 1);
			}
			break;
		case 1304009052u:
			if ((identity == "RefVoltagePeakPeak"))
			{
				return new DataItem(frequency, value, "RefVoltagePeakPeak", "Vpp", "Ref", 3);
			}
			break;
		case 1235862979u:
			if ((identity == "ParallelResistance"))
			{
				return new DataItem(frequency, value, "ParallelResistance", "\u03a9", "Rp", 2);
			}
			break;
		case 2069990259u:
			if ((identity == "Impedance"))
			{
				return new DataItem(frequency, value, "Impedance", "\u03a9", "|Z|", 0);
			}
			break;
		case 1699492114u:
			if ((identity == "RefReal"))
			{
				return new DataItem(frequency, value, "RefReal", string.Empty, "RefReal", 4);
			}
			break;
		case 2129231573u:
			if ((identity == "SeriesResistance"))
			{
				return new DataItem(frequency, value, "SeriesResistance", "\u03a9", "Rs", 1);
			}
			break;
		case 2136279596u:
			if ((identity == "DutVoltagePeakPeak"))
			{
				return new DataItem(frequency, value, "DutVoltagePeakPeak", "Vpp", "Dut", 3);
			}
			break;
		case 244786350u:
			if ((identity == "SeriesCapacitance"))
			{
				return new DataItem(frequency, value, "SeriesCapacitance", "F", "Cs", 1);
			}
			break;
		case 350577679u:
			if ((identity == "ImpedanceReal"))
			{
				return new DataItem(frequency, value, "ImpedanceReal", string.Empty, "Zreal", 4);
			}
			break;
		case 377317314u:
			if ((identity == "dutReal"))
			{
				return new DataItem(frequency, value, "dutReal", string.Empty, "DutReal", 4);
			}
			break;
		case 671649908u:
			if ((identity == "ImpedanceImaginary"))
			{
				return new DataItem(frequency, value, "ImpedanceImaginary", string.Empty, "Z imag", 4);
			}
			break;
		case 897923501u:
			if ((identity == "QSeriesInductance"))
			{
				return new DataItem(frequency, value, "QSeriesInductance", string.Empty, "Q", 1);
			}
			break;
		case 1088273046u:
			if ((identity == "CurrentPeakPeak"))
			{
				return new DataItem(frequency, value, "CurrentPeakPeak", "App", "I", 3);
			}
			break;
		case 3979438145u:
			if ((identity == "DissipationFactor"))
			{
				return new DataItem(frequency, value, "DissipationFactor", string.Empty, "D", 1);
			}
			break;
		case 4144213611u:
			if ((identity == "RefImaginary"))
			{
				return new DataItem(frequency, value, "RefImaginary", string.Empty, "RefImag", 4);
			}
			break;
		case 3911679940u:
			if ((identity == "ImpedanceNoCal"))
			{
				return new DataItem(frequency, value, "ImpedanceNoCal", "\u03a9", "|Z|", -1);
			}
			break;
		case 3769533881u:
			if ((identity == "ParallelConductance"))
			{
				return new DataItem(frequency, value, "ParallelConductance", "S", "Gp", 2);
			}
			break;
		case 3060057350u:
			if ((identity == "ParallelInductance"))
			{
				return new DataItem(frequency, value, "ParallelInductance", "H", "Lp", 2);
			}
			break;
		case 3732249883u:
			if ((identity == "Shunt"))
			{
				return new DataItem(frequency, value, "Shunt", "\u03a9", "Shunt", 3);
			}
			break;
		case 3231412406u:
			if ((identity == "DutVoltageRms"))
			{
				return new DataItem(frequency, value, "DutVoltageRms", "Vrms", "Dut", 3);
			}
			break;
		case 2560383444u:
			if ((identity == "ParallelSusceptance"))
			{
				return new DataItem(frequency, value, "ParallelSusceptance", "S", "Bp", 2);
			}
			break;
		case 2833102444u:
			if ((identity == "ParallelCapacitance"))
			{
				return new DataItem(frequency, value, "ParallelCapacitance", "F", "Cp", 2);
			}
			break;
		case 3003893531u:
			if ((identity == "dutImaginary"))
			{
				return new DataItem(frequency, value, "dutImaginary", string.Empty, "DutImag", 4);
			}
			break;
		case 2918522264u:
			if ((identity == "Phase"))
			{
				return new DataItem(frequency, value, "Phase", "\u00b0", "Phase", 0);
			}
			break;
		case 2491134086u:
			if ((identity == "RefVoltageRms"))
			{
				return new DataItem(frequency, value, "RefVoltageRms", "Vrms", "Ref", 3);
			}
			break;
		case 2535283928u:
			if ((identity == "SeriesReactance"))
			{
				return new DataItem(frequency, value, "SeriesReactance", "\u03a9", "Xs", 1);
			}
			break;
		case 2375157409u:
			if ((identity == "Frequency"))
			{
				return new DataItem(frequency, value, "Frequency", "Hz", "Freq", 0);
			}
			break;
		}
		return new DataItem(frequency, value, identity, identity, identity, 6);
	}

	private void OnClearAllClick(object sender, EventArgs e)
	{
		foreach (List<DataSeries> seriesList in memorySeries)
		{
			seriesList.Clear();
		}
		for (int i = 0; i < 8; i++)
		{
			memoryDescriptions[i] = string.Empty;
		}
		foreach (ThemedCheckBox memoryCheckBox in memoryCheckBoxes)
		{
			if (((CheckBox)memoryCheckBox).CheckState == CheckState.Indeterminate)
			{
				((CheckBox)memoryCheckBox).CheckState = CheckState.Unchecked;
			}
		}
		UpdateTraces();
	}

	private void OnFormLoadEmpty(object sender, EventArgs e)
	{
	}

	protected override void Dispose(bool disposing)
	{
		if (disposing && components != null)
		{
			((IDisposable)components).Dispose();
		}
		base.Dispose(disposing);
	}

	private void InitializeComponent()
	{
		components = new Container();
		exportButton = new Button();
		spanLabel = new Label();
		stopLabel = new Label();
		centerLabel = new Label();
		startLabel = new Label();
		frequencyGroupBox = new GroupBox();
		centerSpanRadioButton = new RadioButton();
		startStopRadioButton = new RadioButton();
		stopComboBox = new ComboBox();
		centerComboBox = new ComboBox();
		spanComboBox = new ComboBox();
		startComboBox = new ComboBox();
		outputGroupBox = new GroupBox();
		maxAmplitudeLabel = new Label();
		amplitudeComboBox = new ComboBox();
		memoryLabel = new Label();
		calibrateButton = new Button();
		singleButton = new Button();
		continuousButton = new Button();
		speedLabel = new Label();
		shunt1LimitTextBox = new TextBox();
		measurementGroupBox = new GroupBox();
		shunt1UnitLabel = new Label();
		shunt2UnitLabel = new Label();
		speedComboBox = new ComboBox();
		shunt2LimitTextBox = new TextBox();
		shunt2Label = new Label();
		shunt1Label = new Label();
		phaseCompensationCheckBox = new CheckBox();
		useCalibrationCheckBox = new CheckBox();
		samplesLabel = new Label();
		samplesComboBox = new ComboBox();
		controlPanel = new Panel();
		clearButton = new Button();
		importButton = new Button();
		memory8CheckBox = new ThemedCheckBox();
		memory7CheckBox = new ThemedCheckBox();
		memory6CheckBox = new ThemedCheckBox();
		memory5CheckBox = new ThemedCheckBox();
		memory1CheckBox = new ThemedCheckBox();
		memory4CheckBox = new ThemedCheckBox();
		memory3CheckBox = new ThemedCheckBox();
		memory2CheckBox = new ThemedCheckBox();
		dataPanel = new Panel();
		traceItemList = new DataItemList();
		infoTabControl = new TabControl();
		descriptionTabPage = new TabPage();
		descriptionTextBox = new TextBox();
		deviceTabPage = new TabPage();
		deviceStatusView = new DeviceStatusView();
		expandButtonPanel = new Panel();
		expandButton = new Button();
		toolTip = new ToolTip(components);
		impedanceChart = new ImpedanceChart();
		((Control)frequencyGroupBox).SuspendLayout();
		((Control)outputGroupBox).SuspendLayout();
		((Control)measurementGroupBox).SuspendLayout();
		((Control)controlPanel).SuspendLayout();
		((Control)dataPanel).SuspendLayout();
		((Control)infoTabControl).SuspendLayout();
		((Control)descriptionTabPage).SuspendLayout();
		((Control)deviceTabPage).SuspendLayout();
		((Control)this).SuspendLayout();
		((Control)exportButton).BackColor = Color.White;
		((ButtonBase)exportButton).FlatAppearance.BorderColor = Color.Black;
		((ButtonBase)exportButton).FlatAppearance.MouseOverBackColor = Color.FromArgb(224, 224, 224);
		((ButtonBase)exportButton).FlatStyle = FlatStyle.Flat;
		((Control)exportButton).Font = new Font("Microsoft Sans Serif", 8.25f);
		exportButton.Location = new Point(507, 86);
		exportButton.Margin = new Padding(3, 2, 3, 2);
		exportButton.Name = "buttonExport";
		exportButton.Size = new Size(69, 31);
		exportButton.TabIndex = 42;
		exportButton.Text = "Export";
		toolTip.SetToolTip(exportButton, "Export active memory to CSV");
		exportButton.UseVisualStyleBackColor = false;
		exportButton.Click += OnExportCsvClick;
		spanLabel.AutoSize = true;
		spanLabel.Location = new Point(231, 49);
		spanLabel.Name = "label4";
		spanLabel.Size = new Size(45, 17);
		spanLabel.TabIndex = 13;
		spanLabel.Text = "Span:";
		stopLabel.AutoSize = true;
		stopLabel.Location = new Point(231, 22);
		stopLabel.Name = "label3";
		stopLabel.Size = new Size(41, 17);
		stopLabel.TabIndex = 12;
		stopLabel.Text = "Stop:";
		centerLabel.AutoSize = true;
		centerLabel.Location = new Point(29, 49);
		centerLabel.Name = "label2";
		centerLabel.Size = new Size(54, 17);
		centerLabel.TabIndex = 11;
		centerLabel.Text = "Center:";
		startLabel.AutoSize = true;
		startLabel.Location = new Point(29, 22);
		startLabel.Name = "label1";
		startLabel.Size = new Size(42, 17);
		startLabel.TabIndex = 10;
		startLabel.Text = "Start:";
		frequencyGroupBox.Controls.Add(spanLabel);
		frequencyGroupBox.Controls.Add(stopLabel);
		frequencyGroupBox.Controls.Add(centerLabel);
		frequencyGroupBox.Controls.Add(startLabel);
		frequencyGroupBox.Controls.Add(centerSpanRadioButton);
		frequencyGroupBox.Controls.Add(startStopRadioButton);
		frequencyGroupBox.Controls.Add(stopComboBox);
		frequencyGroupBox.Controls.Add(centerComboBox);
		frequencyGroupBox.Controls.Add(spanComboBox);
		frequencyGroupBox.Controls.Add(startComboBox);
		frequencyGroupBox.FlatStyle = FlatStyle.Flat;
		frequencyGroupBox.Location = new Point(3, 2);
		frequencyGroupBox.Margin = new Padding(3, 2, 3, 2);
		frequencyGroupBox.Name = "groupBox1";
		frequencyGroupBox.Padding = new Padding(3, 2, 3, 2);
		frequencyGroupBox.Size = new Size(427, 79);
		frequencyGroupBox.TabIndex = 28;
		frequencyGroupBox.TabStop = false;
		frequencyGroupBox.Text = "Frequency";
		centerSpanRadioButton.AutoSize = true;
		centerSpanRadioButton.FlatStyle = FlatStyle.Flat;
		centerSpanRadioButton.Location = new Point(5, 49);
		centerSpanRadioButton.Margin = new Padding(3, 2, 3, 2);
		centerSpanRadioButton.Name = "radioButtonCenterSpan";
		centerSpanRadioButton.Size = new Size(16, 15);
		centerSpanRadioButton.TabIndex = 9;
		centerSpanRadioButton.UseVisualStyleBackColor = true;
		startStopRadioButton.AutoSize = true;
		startStopRadioButton.Checked = true;
		startStopRadioButton.FlatStyle = FlatStyle.Flat;
		startStopRadioButton.Location = new Point(5, 22);
		startStopRadioButton.Margin = new Padding(3, 2, 3, 2);
		startStopRadioButton.Name = "radioButtonStartStop";
		startStopRadioButton.Size = new Size(16, 15);
		startStopRadioButton.TabIndex = 8;
		startStopRadioButton.TabStop = true;
		startStopRadioButton.UseVisualStyleBackColor = true;
		stopComboBox.FormattingEnabled = true;
		stopComboBox.Location = new Point(285, 18);
		stopComboBox.Margin = new Padding(3, 2, 3, 2);
		stopComboBox.Name = "comboBoxStop";
		stopComboBox.Size = new Size(132, 24);
		stopComboBox.TabIndex = 4;
		stopComboBox.Text = "5 MHz";
		toolTip.SetToolTip(stopComboBox, "Stop frequency");
		centerComboBox.FormattingEnabled = true;
		centerComboBox.Location = new Point(92, 46);
		centerComboBox.Margin = new Padding(3, 2, 3, 2);
		centerComboBox.Name = "comboBoxCenter";
		centerComboBox.Size = new Size(132, 24);
		centerComboBox.TabIndex = 5;
		toolTip.SetToolTip(centerComboBox, "Center frequency");
		spanComboBox.FormattingEnabled = true;
		spanComboBox.Location = new Point(285, 46);
		spanComboBox.Margin = new Padding(3, 2, 3, 2);
		spanComboBox.Name = "comboBoxSpan";
		spanComboBox.Size = new Size(132, 24);
		spanComboBox.TabIndex = 6;
		toolTip.SetToolTip(spanComboBox, "Frequency span");
		startComboBox.FormattingEnabled = true;
		startComboBox.Location = new Point(92, 18);
		startComboBox.Margin = new Padding(3, 2, 3, 2);
		startComboBox.Name = "comboBoxStart";
		startComboBox.Size = new Size(132, 24);
		startComboBox.TabIndex = 3;
		startComboBox.Text = "100 Hz";
		toolTip.SetToolTip(startComboBox, "Start frequency");
		outputGroupBox.Controls.Add(maxAmplitudeLabel);
		outputGroupBox.Controls.Add(amplitudeComboBox);
		outputGroupBox.FlatStyle = FlatStyle.Flat;
		outputGroupBox.Location = new Point(435, 2);
		outputGroupBox.Margin = new Padding(3, 2, 3, 2);
		outputGroupBox.Name = "groupBox2";
		outputGroupBox.Padding = new Padding(3, 2, 3, 2);
		outputGroupBox.Size = new Size(148, 79);
		outputGroupBox.TabIndex = 29;
		outputGroupBox.TabStop = false;
		outputGroupBox.Text = "Output";
		maxAmplitudeLabel.AutoSize = true;
		maxAmplitudeLabel.Location = new Point(5, 22);
		maxAmplitudeLabel.Name = "label6";
		maxAmplitudeLabel.Size = new Size(102, 17);
		maxAmplitudeLabel.TabIndex = 16;
		maxAmplitudeLabel.Text = "Max amplitude:";
		amplitudeComboBox.Enabled = false;
		amplitudeComboBox.FormattingEnabled = true;
		amplitudeComboBox.Location = new Point(9, 46);
		amplitudeComboBox.Margin = new Padding(3, 2, 3, 2);
		amplitudeComboBox.Name = "comboBoxAmplitude";
		amplitudeComboBox.Size = new Size(133, 24);
		amplitudeComboBox.TabIndex = 14;
		memoryLabel.AutoSize = true;
		memoryLabel.Location = new Point(5, 92);
		memoryLabel.Name = "label9";
		memoryLabel.Size = new Size(62, 17);
		memoryLabel.TabIndex = 32;
		memoryLabel.Text = "Memory:";
		calibrateButton.Anchor = AnchorStyles.Top | AnchorStyles.Right;
		calibrateButton.FlatStyle = FlatStyle.Flat;
		calibrateButton.Location = new Point(909, 82);
		calibrateButton.Margin = new Padding(3, 2, 3, 2);
		calibrateButton.Name = "buttonCal";
		calibrateButton.Size = new Size(97, 33);
		calibrateButton.TabIndex = 31;
		calibrateButton.Text = "Calibrate";
		calibrateButton.UseVisualStyleBackColor = true;
		calibrateButton.Click += OnCalibrateClick;
		singleButton.Anchor = AnchorStyles.Top | AnchorStyles.Right;
		singleButton.FlatStyle = FlatStyle.Flat;
		singleButton.Location = new Point(909, 2);
		singleButton.Margin = new Padding(3, 2, 3, 2);
		singleButton.Name = "buttonStart";
		singleButton.Size = new Size(97, 33);
		singleButton.TabIndex = 27;
		singleButton.Text = "Single";
		toolTip.SetToolTip(singleButton, "Perform single acquisition for frequency span");
		singleButton.UseVisualStyleBackColor = true;
		singleButton.Click += OnStartStopClick;
		continuousButton.Anchor = AnchorStyles.Top | AnchorStyles.Right;
		continuousButton.FlatStyle = FlatStyle.Flat;
		continuousButton.Location = new Point(909, 42);
		continuousButton.Margin = new Padding(3, 2, 3, 2);
		continuousButton.Name = "buttonContinuous";
		continuousButton.Size = new Size(97, 33);
		continuousButton.TabIndex = 41;
		continuousButton.Text = "Continuous";
		continuousButton.UseVisualStyleBackColor = true;
		continuousButton.Click += OnContinuousClick;
		speedLabel.AutoSize = true;
		speedLabel.Location = new Point(9, 47);
		speedLabel.Name = "label14";
		speedLabel.Size = new Size(53, 17);
		speedLabel.TabIndex = 26;
		speedLabel.Text = "Speed:";
		shunt1LimitTextBox.Location = new Point(220, 18);
		shunt1LimitTextBox.Margin = new Padding(3, 2, 3, 2);
		shunt1LimitTextBox.Name = "textBoxS1";
		shunt1LimitTextBox.Size = new Size(59, 22);
		shunt1LimitTextBox.TabIndex = 24;
		toolTip.SetToolTip(shunt1LimitTextBox, "Use smallest shunt below this impedance");
		shunt1LimitTextBox.TextChanged += OnShunt1LimitChanged;
		measurementGroupBox.Controls.Add(shunt1UnitLabel);
		measurementGroupBox.Controls.Add(shunt2UnitLabel);
		measurementGroupBox.Controls.Add(speedLabel);
		measurementGroupBox.Controls.Add(speedComboBox);
		measurementGroupBox.Controls.Add(shunt2LimitTextBox);
		measurementGroupBox.Controls.Add(shunt1LimitTextBox);
		measurementGroupBox.Controls.Add(shunt2Label);
		measurementGroupBox.Controls.Add(shunt1Label);
		measurementGroupBox.Controls.Add(phaseCompensationCheckBox);
		measurementGroupBox.Controls.Add(useCalibrationCheckBox);
		measurementGroupBox.Controls.Add(samplesLabel);
		measurementGroupBox.Controls.Add(samplesComboBox);
		measurementGroupBox.Location = new Point(589, 2);
		measurementGroupBox.Margin = new Padding(3, 2, 3, 2);
		measurementGroupBox.Name = "groupBox3";
		measurementGroupBox.Padding = new Padding(3, 2, 3, 2);
		measurementGroupBox.Size = new Size(311, 114);
		measurementGroupBox.TabIndex = 30;
		measurementGroupBox.TabStop = false;
		measurementGroupBox.Text = "Measurement";
		shunt1UnitLabel.AutoSize = true;
		shunt1UnitLabel.Location = new Point(288, 47);
		shunt1UnitLabel.Name = "label16";
		shunt1UnitLabel.Size = new Size(19, 17);
		shunt1UnitLabel.TabIndex = 28;
		shunt1UnitLabel.Text = "\u03a9";
		shunt2UnitLabel.AutoSize = true;
		shunt2UnitLabel.Location = new Point(288, 20);
		shunt2UnitLabel.Name = "label15";
		shunt2UnitLabel.Size = new Size(19, 17);
		shunt2UnitLabel.TabIndex = 27;
		shunt2UnitLabel.Text = "\u03a9";
		speedComboBox.FormattingEnabled = true;
		speedComboBox.Items.AddRange(new object[3]
		{
			"Low",
			"Med",
			"High"
		});
		speedComboBox.Location = new Point(87, 46);
		speedComboBox.Margin = new Padding(3, 2, 3, 2);
		speedComboBox.Name = "comboBoxSpeed";
		speedComboBox.Size = new Size(83, 24);
		speedComboBox.TabIndex = 17;
		speedComboBox.Text = "Med";
		toolTip.SetToolTip(speedComboBox, "Sample acquisition speed");
		shunt2LimitTextBox.Location = new Point(220, 44);
		shunt2LimitTextBox.Margin = new Padding(3, 2, 3, 2);
		shunt2LimitTextBox.Name = "textBoxS2";
		shunt2LimitTextBox.Size = new Size(59, 22);
		shunt2LimitTextBox.TabIndex = 25;
		toolTip.SetToolTip(shunt2LimitTextBox, "Use largest shunt above this value");
		shunt2LimitTextBox.TextChanged += OnShunt2LimitChanged;
		shunt2Label.AutoSize = true;
		shunt2Label.Location = new Point(185, 47);
		shunt2Label.Name = "label8";
		shunt2Label.Size = new Size(29, 17);
		shunt2Label.TabIndex = 23;
		shunt2Label.Text = "S2:";
		shunt1Label.AutoSize = true;
		shunt1Label.Location = new Point(185, 20);
		shunt1Label.Name = "label5";
		shunt1Label.Size = new Size(29, 17);
		shunt1Label.TabIndex = 14;
		shunt1Label.Text = "S1:";
		phaseCompensationCheckBox.AutoSize = true;
		phaseCompensationCheckBox.FlatStyle = FlatStyle.Flat;
		phaseCompensationCheckBox.Location = new Point(188, 71);
		phaseCompensationCheckBox.Margin = new Padding(3, 2, 3, 2);
		phaseCompensationCheckBox.Name = "checkBoxPhaseComp";
		phaseCompensationCheckBox.Size = new Size(106, 21);
		phaseCompensationCheckBox.TabIndex = 22;
		phaseCompensationCheckBox.Text = "Phase Comp";
		toolTip.SetToolTip(phaseCompensationCheckBox, "Use phase compensation, this is only relevant when using Open/Short calibration data.\r\n");
		phaseCompensationCheckBox.UseVisualStyleBackColor = true;
		phaseCompensationCheckBox.CheckedChanged += OnPhaseCompensationChanged;
		useCalibrationCheckBox.AutoSize = true;
		useCalibrationCheckBox.Checked = true;
		useCalibrationCheckBox.CheckState = CheckState.Checked;
		useCalibrationCheckBox.FlatStyle = FlatStyle.Flat;
		useCalibrationCheckBox.Location = new Point(12, 71);
		useCalibrationCheckBox.Margin = new Padding(3, 2, 3, 2);
		useCalibrationCheckBox.Name = "checkBoxUseCal";
		useCalibrationCheckBox.Size = new Size(93, 21);
		useCalibrationCheckBox.TabIndex = 21;
		useCalibrationCheckBox.Text = "Calibration";
		toolTip.SetToolTip(useCalibrationCheckBox, "Use callibration data for measurement");
		useCalibrationCheckBox.UseVisualStyleBackColor = true;
		useCalibrationCheckBox.CheckedChanged += OnUseCalibrationChanged;
		samplesLabel.AutoSize = true;
		samplesLabel.Location = new Point(9, 22);
		samplesLabel.Name = "label7";
		samplesLabel.Size = new Size(66, 17);
		samplesLabel.TabIndex = 18;
		samplesLabel.Text = "Samples:";
		samplesComboBox.FormattingEnabled = true;
		samplesComboBox.Location = new Point(87, 18);
		samplesComboBox.Margin = new Padding(3, 2, 3, 2);
		samplesComboBox.Name = "comboBoxSamples";
		samplesComboBox.Size = new Size(83, 24);
		samplesComboBox.TabIndex = 17;
		samplesComboBox.Text = "500";
		toolTip.SetToolTip(samplesComboBox, "Number of samples");
		controlPanel.Controls.Add(clearButton);
		controlPanel.Controls.Add(importButton);
		controlPanel.Controls.Add(memory8CheckBox);
		controlPanel.Controls.Add(memory7CheckBox);
		controlPanel.Controls.Add(memory6CheckBox);
		controlPanel.Controls.Add(memory5CheckBox);
		controlPanel.Controls.Add(memory1CheckBox);
		controlPanel.Controls.Add(memory4CheckBox);
		controlPanel.Controls.Add(memory3CheckBox);
		controlPanel.Controls.Add(memory2CheckBox);
		controlPanel.Controls.Add(frequencyGroupBox);
		controlPanel.Controls.Add(calibrateButton);
		controlPanel.Controls.Add(exportButton);
		controlPanel.Controls.Add(singleButton);
		controlPanel.Controls.Add(continuousButton);
		controlPanel.Controls.Add(measurementGroupBox);
		controlPanel.Controls.Add(outputGroupBox);
		controlPanel.Controls.Add(memoryLabel);
		controlPanel.Dock = DockStyle.Top;
		controlPanel.Location = new Point(0, 0);
		controlPanel.Margin = new Padding(3, 2, 3, 2);
		controlPanel.Name = "panelControl";
		controlPanel.Size = new Size(1011, 123);
		controlPanel.TabIndex = 43;
		clearButton.FlatAppearance.BorderColor = Color.Black;
		clearButton.FlatAppearance.MouseOverBackColor = Color.FromArgb(224, 224, 224);
		clearButton.FlatStyle = FlatStyle.Flat;
		clearButton.Font = new Font("Microsoft Sans Serif", 8.25f);
		clearButton.Location = new Point(351, 86);
		clearButton.Margin = new Padding(3, 2, 3, 2);
		clearButton.Name = "buttonClear";
		clearButton.Size = new Size(69, 31);
		clearButton.TabIndex = 53;
		clearButton.Text = "Clear";
		toolTip.SetToolTip(clearButton, "Clear all memory slots");
		clearButton.UseVisualStyleBackColor = true;
		clearButton.Click += OnClearAllClick;
		importButton.FlatAppearance.BorderColor = Color.Black;
		importButton.FlatAppearance.MouseOverBackColor = Color.FromArgb(224, 224, 224);
		importButton.FlatStyle = FlatStyle.Flat;
		importButton.Font = new Font("Microsoft Sans Serif", 8.25f);
		importButton.Location = new Point(428, 86);
		importButton.Margin = new Padding(3, 2, 3, 2);
		importButton.Name = "buttonImport";
		importButton.Size = new Size(69, 31);
		importButton.TabIndex = 52;
		importButton.Text = "Import";
		toolTip.SetToolTip(importButton, "Import CSV file into active memory");
		importButton.UseVisualStyleBackColor = true;
		importButton.Click += OnImportCsvClick;
		memory8CheckBox.Appearance = Appearance.Button;
		memory8CheckBox.AutoCheck = false;
		memory8CheckBox.BackColor = Color.SteelBlue;
		memory8CheckBox.FlatAppearance.BorderSize = 0;
		memory8CheckBox.FlatAppearance.CheckedBackColor = Color.FromArgb(255, 128, 0);
		memory8CheckBox.FlatStyle = FlatStyle.Flat;
		memory8CheckBox.Font = new Font("Microsoft Sans Serif", 6.75f, FontStyle.Regular, GraphicsUnit.Point, 0);
		memory8CheckBox.ForeColor = Color.White;
		memory8CheckBox.Index = 7;
		memory8CheckBox.IsActiveMemory = false;
		memory8CheckBox.Location = new Point(312, 87);
		memory8CheckBox.Margin = new Padding(3, 2, 3, 2);
		memory8CheckBox.Name = "memoryCheckBox8";
		memory8CheckBox.Size = new Size(28, 28);
		memory8CheckBox.TabIndex = 51;
		memory8CheckBox.Text = "8";
		memory8CheckBox.TextAlign = ContentAlignment.MiddleCenter;
		memory8CheckBox.ThreeState = true;
		toolTip.SetToolTip(memory8CheckBox, "Empty memory");
		memory8CheckBox.UseVisualStyleBackColor = false;
		memory7CheckBox.Appearance = Appearance.Button;
		memory7CheckBox.AutoCheck = false;
		memory7CheckBox.BackColor = Color.SteelBlue;
		memory7CheckBox.FlatAppearance.BorderSize = 0;
		memory7CheckBox.FlatAppearance.CheckedBackColor = Color.FromArgb(255, 128, 0);
		memory7CheckBox.FlatStyle = FlatStyle.Flat;
		memory7CheckBox.Font = new Font("Microsoft Sans Serif", 6.75f, FontStyle.Regular, GraphicsUnit.Point, 0);
		memory7CheckBox.ForeColor = Color.White;
		memory7CheckBox.Index = 6;
		memory7CheckBox.IsActiveMemory = false;
		memory7CheckBox.Location = new Point(277, 87);
		memory7CheckBox.Margin = new Padding(3, 2, 3, 2);
		memory7CheckBox.Name = "memoryCheckBox5";
		memory7CheckBox.Size = new Size(28, 28);
		memory7CheckBox.TabIndex = 50;
		memory7CheckBox.Text = "7";
		memory7CheckBox.TextAlign = ContentAlignment.MiddleCenter;
		memory7CheckBox.ThreeState = true;
		toolTip.SetToolTip(memory7CheckBox, "Empty memory");
		memory7CheckBox.UseVisualStyleBackColor = false;
		memory6CheckBox.Appearance = Appearance.Button;
		memory6CheckBox.AutoCheck = false;
		memory6CheckBox.BackColor = Color.SteelBlue;
		memory6CheckBox.FlatAppearance.BorderSize = 0;
		memory6CheckBox.FlatAppearance.CheckedBackColor = Color.FromArgb(255, 128, 0);
		memory6CheckBox.FlatStyle = FlatStyle.Flat;
		memory6CheckBox.Font = new Font("Microsoft Sans Serif", 6.75f, FontStyle.Regular, GraphicsUnit.Point, 0);
		memory6CheckBox.ForeColor = Color.White;
		memory6CheckBox.Index = 5;
		memory6CheckBox.IsActiveMemory = false;
		memory6CheckBox.Location = new Point(244, 87);
		memory6CheckBox.Margin = new Padding(3, 2, 3, 2);
		memory6CheckBox.Name = "memoryCheckBox6";
		memory6CheckBox.Size = new Size(28, 30);
		memory6CheckBox.TabIndex = 49;
		memory6CheckBox.Text = "6";
		memory6CheckBox.TextAlign = ContentAlignment.MiddleCenter;
		memory6CheckBox.ThreeState = true;
		toolTip.SetToolTip(memory6CheckBox, "Empty memory");
		memory6CheckBox.UseVisualStyleBackColor = false;
		memory5CheckBox.Appearance = Appearance.Button;
		memory5CheckBox.AutoCheck = false;
		memory5CheckBox.BackColor = Color.SteelBlue;
		memory5CheckBox.FlatAppearance.BorderSize = 0;
		memory5CheckBox.FlatAppearance.CheckedBackColor = Color.FromArgb(255, 128, 0);
		memory5CheckBox.FlatStyle = FlatStyle.Flat;
		memory5CheckBox.Font = new Font("Microsoft Sans Serif", 6.75f, FontStyle.Regular, GraphicsUnit.Point, 0);
		memory5CheckBox.ForeColor = Color.White;
		memory5CheckBox.Index = 4;
		memory5CheckBox.IsActiveMemory = false;
		memory5CheckBox.Location = new Point(211, 87);
		memory5CheckBox.Margin = new Padding(3, 2, 3, 2);
		memory5CheckBox.Name = "memoryCheckBox7";
		memory5CheckBox.Size = new Size(28, 28);
		memory5CheckBox.TabIndex = 48;
		memory5CheckBox.Text = "5";
		memory5CheckBox.TextAlign = ContentAlignment.MiddleCenter;
		memory5CheckBox.ThreeState = true;
		toolTip.SetToolTip(memory5CheckBox, "Empty memory");
		memory5CheckBox.UseVisualStyleBackColor = false;
		memory1CheckBox.Appearance = Appearance.Button;
		memory1CheckBox.AutoCheck = false;
		memory1CheckBox.BackColor = Color.SteelBlue;
		memory1CheckBox.Checked = true;
		memory1CheckBox.CheckState = CheckState.Checked;
		memory1CheckBox.FlatAppearance.BorderSize = 0;
		memory1CheckBox.FlatAppearance.CheckedBackColor = Color.FromArgb(255, 128, 0);
		memory1CheckBox.FlatStyle = FlatStyle.Flat;
		memory1CheckBox.Font = new Font("Microsoft Sans Serif", 6.75f, FontStyle.Regular, GraphicsUnit.Point, 0);
		memory1CheckBox.ForeColor = Color.White;
		memory1CheckBox.Index = 0;
		memory1CheckBox.IsActiveMemory = false;
		memory1CheckBox.Location = new Point(75, 87);
		memory1CheckBox.Margin = new Padding(3, 2, 3, 2);
		memory1CheckBox.Name = "memoryCheckBox1";
		memory1CheckBox.Size = new Size(28, 30);
		memory1CheckBox.TabIndex = 47;
		memory1CheckBox.Text = "1";
		memory1CheckBox.TextAlign = ContentAlignment.MiddleCenter;
		memory1CheckBox.ThreeState = true;
		toolTip.SetToolTip(memory1CheckBox, "Active memory");
		memory1CheckBox.UseVisualStyleBackColor = false;
		memory4CheckBox.Appearance = Appearance.Button;
		memory4CheckBox.AutoCheck = false;
		memory4CheckBox.BackColor = Color.SteelBlue;
		memory4CheckBox.FlatAppearance.BorderSize = 0;
		memory4CheckBox.FlatAppearance.CheckedBackColor = Color.FromArgb(255, 128, 0);
		memory4CheckBox.FlatStyle = FlatStyle.Flat;
		memory4CheckBox.Font = new Font("Microsoft Sans Serif", 6.75f, FontStyle.Regular, GraphicsUnit.Point, 0);
		memory4CheckBox.ForeColor = Color.White;
		memory4CheckBox.Index = 3;
		memory4CheckBox.IsActiveMemory = false;
		memory4CheckBox.Location = new Point(176, 87);
		memory4CheckBox.Margin = new Padding(3, 2, 3, 2);
		memory4CheckBox.Name = "memoryCheckBox4";
		memory4CheckBox.Size = new Size(28, 28);
		memory4CheckBox.TabIndex = 46;
		memory4CheckBox.Text = "4";
		memory4CheckBox.TextAlign = ContentAlignment.MiddleCenter;
		memory4CheckBox.ThreeState = true;
		toolTip.SetToolTip(memory4CheckBox, "Empty memory");
		memory4CheckBox.UseVisualStyleBackColor = false;
		memory3CheckBox.Appearance = Appearance.Button;
		memory3CheckBox.AutoCheck = false;
		memory3CheckBox.BackColor = Color.SteelBlue;
		memory3CheckBox.FlatAppearance.BorderSize = 0;
		memory3CheckBox.FlatAppearance.CheckedBackColor = Color.FromArgb(255, 128, 0);
		memory3CheckBox.FlatStyle = FlatStyle.Flat;
		memory3CheckBox.Font = new Font("Microsoft Sans Serif", 6.75f, FontStyle.Regular, GraphicsUnit.Point, 0);
		memory3CheckBox.ForeColor = Color.White;
		memory3CheckBox.Index = 2;
		memory3CheckBox.IsActiveMemory = false;
		memory3CheckBox.Location = new Point(141, 87);
		memory3CheckBox.Margin = new Padding(3, 2, 3, 2);
		memory3CheckBox.Name = "memoryCheckBox3";
		memory3CheckBox.Size = new Size(28, 28);
		memory3CheckBox.TabIndex = 45;
		memory3CheckBox.Text = "3";
		memory3CheckBox.TextAlign = ContentAlignment.MiddleCenter;
		memory3CheckBox.ThreeState = true;
		toolTip.SetToolTip(memory3CheckBox, "Empty memory");
		memory3CheckBox.UseVisualStyleBackColor = false;
		memory2CheckBox.Appearance = Appearance.Button;
		memory2CheckBox.AutoCheck = false;
		memory2CheckBox.BackColor = Color.SteelBlue;
		memory2CheckBox.FlatAppearance.BorderSize = 0;
		memory2CheckBox.FlatAppearance.CheckedBackColor = Color.FromArgb(255, 128, 0);
		memory2CheckBox.FlatStyle = FlatStyle.Flat;
		memory2CheckBox.Font = new Font("Microsoft Sans Serif", 6.75f, FontStyle.Regular, GraphicsUnit.Point, 0);
		memory2CheckBox.ForeColor = Color.White;
		memory2CheckBox.Index = 1;
		memory2CheckBox.IsActiveMemory = false;
		memory2CheckBox.Location = new Point(108, 87);
		memory2CheckBox.Margin = new Padding(3, 2, 3, 2);
		memory2CheckBox.Name = "memoryCheckBox2";
		memory2CheckBox.Size = new Size(28, 28);
		memory2CheckBox.TabIndex = 44;
		memory2CheckBox.Text = "2";
		memory2CheckBox.TextAlign = ContentAlignment.MiddleCenter;
		memory2CheckBox.ThreeState = true;
		toolTip.SetToolTip(memory2CheckBox, "Empty memory");
		memory2CheckBox.UseVisualStyleBackColor = false;
		dataPanel.Controls.Add(traceItemList);
		dataPanel.Controls.Add(infoTabControl);
		dataPanel.Controls.Add(expandButtonPanel);
		dataPanel.Dock = DockStyle.Right;
		dataPanel.Location = new Point(824, 123);
		dataPanel.Margin = new Padding(3, 2, 3, 2);
		dataPanel.Name = "panelData";
		dataPanel.Size = new Size(187, 437);
		dataPanel.TabIndex = 45;
		traceItemList.AutoScroll = true;
		traceItemList.BackColor = Color.White;
		traceItemList.BorderStyle = BorderStyle.FixedSingle;
		traceItemList.Dock = DockStyle.Fill;
		traceItemList.Location = new Point(0, 0);
		traceItemList.Margin = new Padding(3, 2, 3, 2);
		traceItemList.Name = "dataItemList1";
		traceItemList.Size = new Size(187, 308);
		traceItemList.TabIndex = 22;
		infoTabControl.Controls.Add(descriptionTabPage);
		infoTabControl.Controls.Add(deviceTabPage);
		infoTabControl.Dock = DockStyle.Bottom;
		infoTabControl.Location = new Point(0, 308);
		infoTabControl.Margin = new Padding(3, 2, 3, 2);
		infoTabControl.Name = "tabControlInfo";
		infoTabControl.SelectedIndex = 0;
		infoTabControl.Size = new Size(187, 127);
		infoTabControl.TabIndex = 24;
		descriptionTabPage.Controls.Add(descriptionTextBox);
		descriptionTabPage.Location = new Point(4, 25);
		descriptionTabPage.Margin = new Padding(3, 2, 3, 2);
		descriptionTabPage.Name = "tabPage1";
		descriptionTabPage.Padding = new Padding(3, 2, 3, 2);
		descriptionTabPage.Size = new Size(179, 98);
		descriptionTabPage.TabIndex = 0;
		descriptionTabPage.Text = "Description";
		descriptionTabPage.UseVisualStyleBackColor = true;
		descriptionTextBox.Dock = DockStyle.Fill;
		descriptionTextBox.Location = new Point(3, 2);
		descriptionTextBox.Margin = new Padding(3, 2, 3, 2);
		descriptionTextBox.Multiline = true;
		descriptionTextBox.Name = "textBoxDescription";
		descriptionTextBox.ScrollBars = ScrollBars.Vertical;
		descriptionTextBox.Size = new Size(173, 94);
		descriptionTextBox.TabIndex = 0;
		deviceTabPage.Controls.Add(deviceStatusView);
		deviceTabPage.Location = new Point(4, 25);
		deviceTabPage.Margin = new Padding(3, 2, 3, 2);
		deviceTabPage.Name = "tabPage2";
		deviceTabPage.Padding = new Padding(3, 2, 3, 2);
		deviceTabPage.Size = new Size(179, 98);
		deviceTabPage.TabIndex = 1;
		deviceTabPage.Text = "Device";
		deviceTabPage.UseVisualStyleBackColor = true;
		deviceStatusView.BackColor = Color.White;
		deviceStatusView.BorderStyle = BorderStyle.FixedSingle;
		deviceStatusView.Dock = DockStyle.Fill;
		deviceStatusView.Font = new Font("Lucida Console", 7.8f);
		deviceStatusView.Location = new Point(3, 2);
		deviceStatusView.Margin = new Padding(3, 2, 3, 2);
		deviceStatusView.Name = "deviceInfo1";
		deviceStatusView.Size = new Size(173, 94);
		deviceStatusView.TabIndex = 11;
		deviceStatusView.Load += OnFormLoadEmpty;
		expandButtonPanel.BackColor = Color.Black;
		expandButtonPanel.Dock = DockStyle.Bottom;
		expandButtonPanel.Location = new Point(0, 435);
		expandButtonPanel.Margin = new Padding(3, 2, 3, 2);
		expandButtonPanel.Name = "panel2";
		expandButtonPanel.Size = new Size(187, 2);
		expandButtonPanel.TabIndex = 23;
		expandButton.BackColor = Color.White;
		expandButton.Dock = DockStyle.Right;
		expandButton.FlatStyle = FlatStyle.Flat;
		expandButton.Font = new Font("Microsoft Sans Serif", 4.2f, FontStyle.Regular, GraphicsUnit.Point, 0);
		expandButton.Location = new Point(811, 123);
		expandButton.Margin = new Padding(3, 2, 3, 2);
		expandButton.Name = "buttonExpand";
		expandButton.Size = new Size(13, 437);
		expandButton.TabIndex = 46;
		expandButton.Text = "<<<<";
		expandButton.UseVisualStyleBackColor = false;
		expandButton.Click += OnToggleTracePanelClick;
		impedanceChart.BorderStyle = BorderStyle.FixedSingle;
		impedanceChart.Dock = DockStyle.Fill;
		impedanceChart.Font = new Font("Microsoft Sans Serif", 10.2f);
		impedanceChart.Location = new Point(0, 123);
		impedanceChart.Margin = new Padding(0, 4, 4, 4);
		impedanceChart.SuppressCursorUpdates = false;
		impedanceChart.Name = "impedanceAnalyzerChart21";
		impedanceChart.Size = new Size(811, 437);
		impedanceChart.TabIndex = 44;
		base.AutoScaleDimensions = new SizeF(8f, 16f);
		base.AutoScaleMode = AutoScaleMode.Font;
		BackColor = Color.White;
		base.Controls.Add(impedanceChart);
		base.Controls.Add(expandButton);
		base.Controls.Add(dataPanel);
		base.Controls.Add(controlPanel);
		base.Margin = new Padding(3, 2, 3, 2);
		base.Name = "ScreenImpedance";
		base.Size = new Size(1011, 560);
		frequencyGroupBox.ResumeLayout(performLayout: false);
		frequencyGroupBox.PerformLayout();
		outputGroupBox.ResumeLayout(performLayout: false);
		outputGroupBox.PerformLayout();
		measurementGroupBox.ResumeLayout(performLayout: false);
		measurementGroupBox.PerformLayout();
		controlPanel.ResumeLayout(performLayout: false);
		controlPanel.PerformLayout();
		dataPanel.ResumeLayout(performLayout: false);
		infoTabControl.ResumeLayout(performLayout: false);
		descriptionTabPage.ResumeLayout(performLayout: false);
		descriptionTabPage.PerformLayout();
		deviceTabPage.ResumeLayout(performLayout: false);
		ResumeLayout(performLayout: false);
	}

	[CompilerGenerated]
	private bool IsActiveMemorySlot(ThemedCheckBox checkBox)
	{
		return checkBox.Index == activeMemoryIndex;
	}

	[CompilerGenerated]
	private bool IsActiveMemorySlot2(ThemedCheckBox checkBox)
	{
		return checkBox.Index == activeMemoryIndex;
	}

	[CompilerGenerated]
	private void DisableStartButtons()
	{
		((Control)singleButton).Enabled = false;
		((Control)continuousButton).Enabled = false;
		((Control)calibrateButton).Enabled = false;
	}

	[CompilerGenerated]
	private void EnableStartButtons()
	{
		((Control)singleButton).Enabled = true;
		((Control)calibrateButton).Enabled = true;
		((Control)continuousButton).Enabled = true;
	}

	[CompilerGenerated]
	private void StopChartUpdates()
	{
		impedanceChart.SuppressCursorUpdates = false;
	}

	[CompilerGenerated]
	private void HandleCalibrationAborted()
	{
		((Control)calibrateButton).Text = "Calibrate";
		MessageBox.Show(((IWin32Window)this), "Calibration aborted", "Impedance Analyzer");
		isCalibrating = false;
		calibrationCancelRequested = false;
		((Control)calibrateButton).Enabled = true;
		((Control)singleButton).Enabled = true;
		((Control)continuousButton).Enabled = true;
		EnableControls();
		useCalibrationCheckBox.Checked = false;
		memorySeries[activeMemoryIndex].Clear();
		UpdateTraces();
	}

	[CompilerGenerated]
	private void AdvanceCalibrationShunt()
	{
		shuntIndex--;
		ValidateAndApplyFrequencyInputs(useCalibration: false, continuous: false, isCalibration: true);
	}

	[CompilerGenerated]
	private void PrepareShortCalibration()
	{
		MessageBox.Show(((IWin32Window)this), "Prepare for Shorted Probes Calibration", "Impedance Analyzer");
		calibrationStage = MeasurementEngine.CalibrationStage.Short;
		if (!AppSettings.Main.UseActivePlugIn)
		{
			shuntIndex = 0;
		}
		else
		{
			shuntIndex = 2;
		}
		ValidateAndApplyFrequencyInputs(useCalibration: false, continuous: false, isCalibration: true);
	}

	[CompilerGenerated]
	private void HandleCalibrationStageComplete()
	{
		if (((calibrationType == MeasurementEngine.CalibrationType.OpenShort) & (calibrationStage == MeasurementEngine.CalibrationStage.Short) & (shuntIndex == 0)) | ((calibrationType == MeasurementEngine.CalibrationType.OpenShortRef) & (calibrationStage == MeasurementEngine.CalibrationStage.Ref) & (shuntIndex == 0)))
		{
			MeasurementEngine.SaveCalibration();
			double frequency = 0.0;
			TryGetStartFrequency(out frequency);
			AppSettings.Main.CalibrationStart = frequency;
			TryGetStopFrequency(out frequency);
			AppSettings.Main.CalibrationEnd = frequency;
			StatusBarHelper.SetCalibrationText(AppSettings.Main.CalibrationStart, AppSettings.Main.CalibrationEnd);
			if (AppSettings.Main.UseActivePlugIn)
			{
				shuntIndex = 2;
			}
			else
			{
				shuntIndex = 0;
			}
			calibrationStage = MeasurementEngine.CalibrationStage.None;
			calibrationType = MeasurementEngine.CalibrationType.None;
			isCalibrating = false;
			((Control)calibrateButton).Text = "Calibrate";
			((Control)singleButton).Enabled = true;
			((Control)calibrateButton).Enabled = true;
			((Control)continuousButton).Enabled = true;
			EnableControls();
			useCalibrationCheckBox.Checked = true;
			AppSettings.Main.UseCalibration = true;
			AppSettings.SaveToConfig();
			MessageBox.Show(((IWin32Window)this), "Calibration complete", "Impedance Analyzer");
			memorySeries[activeMemoryIndex].Clear();
			UpdateTraces();
			return;
		}
		ReferenceResistorForm referenceDialog = new ReferenceResistorForm();
		try
		{
			referenceDialog.UpdateView(AppSettings.Main.Reference);
			if (((Form)referenceDialog).ShowDialog(((IWin32Window)this)) == DialogResult.OK)
			{
				AppSettings.Main.Reference = referenceDialog.ResistorValue;
			}
		}
		finally
		{
			if (referenceDialog != null)
			{
				((IDisposable)referenceDialog).Dispose();
			}
		}
		calibrationStage = MeasurementEngine.CalibrationStage.Ref;
		if (AppSettings.Main.UseActivePlugIn)
		{
			shuntIndex = 2;
		}
		else
		{
			shuntIndex = 0;
		}
		ValidateAndApplyFrequencyInputs(useCalibration: false, continuous: false, isCalibration: true);
	}

	[CompilerGenerated]
	private void ResetButtonStateOnConnect()
	{
		((Control)singleButton).Text = "Single";
		((Control)continuousButton).Text = "Continuous";
		if (device.IsDeviceConnected)
		{
			((Control)singleButton).Enabled = true;
			((Control)calibrateButton).Enabled = true;
			((Control)continuousButton).Enabled = true;
		}
		EnableControls();
	}
}
