using System;
using System.ComponentModel;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Windows.Forms;

public class LcrModeView : UserControl
{
	private AnalogDiscoveryDevice device;

	private LcrMeasurementWorker measurementWorker;

	private IContainer components;

	private Label frequencyLabel;

	private ComboBox frequencyComboBox;

	private Button startButton;

	private LcrDataGrid lcrDataGrid;

	public LcrModeView()
	{
		InitializeComponent();
	}

	internal void AttachDevice(AnalogDiscoveryDevice deviceInstance)
	{
		device = deviceInstance;
		device.DeviceError += OnDeviceError;
		device.DeviceConnected += OnDeviceConnected;
		if (!device.IsDeviceConnected)
		{
			((Control)startButton).Enabled = false;
		}
		frequencyComboBox.Items.Clear();
		ComboBox.ObjectCollection items = frequencyComboBox.Items;
		object[] units = UnitFormatter.GetFrequencyUnits();
		items.AddRange(units);
		((ListControl)frequencyComboBox).SelectedIndex = 9;
		((ListControl)frequencyComboBox).SelectedValueChanged += ((EventHandler)OnFrequencySelectionChanged);
	}

	private void OnDeviceConnected(object sender, DeviceConnectedEventArgs e)
	{
		((Control)this).Invoke(((Delegate)(Action)delegate
		{
			((Control)startButton).Enabled = true;
		}));
	}

	private void OnDeviceError(object sender, DeviceErrorEventArgs e)
	{
		((Control)this).Invoke(((Delegate)(Action)delegate
		{
			((Control)startButton).Enabled = false;
		}));
	}

	public void StartMeasurement()
	{
		if (measurementWorker != null && measurementWorker.IsRunning)
		{
			ToggleLcrMeasurement();
		}
	}

	private void OnFrequencySelectionChanged(object sender, EventArgs e)
	{
		if (UnitFormatter.TryParseFrequency(((Control)frequencyComboBox).Text, out var frequency) && !(frequency < 1.0 || frequency > 20000000.0) && measurementWorker != null && measurementWorker.IsRunning)
		{
			measurementWorker.SetFrequency(frequency);
		}
	}

	private void OnStartStopClick(object sender, EventArgs e)
	{
		ToggleLcrMeasurement();
	}

	private void ToggleLcrMeasurement()
	{
		double frequency = 1000.0;
		if (measurementWorker != null && measurementWorker.IsRunning)
		{
			measurementWorker.StartMeasurement();
			measurementWorker = null;
			((Control)startButton).Text = "Start";
		}
		else if (!UnitFormatter.TryParseFrequency(((Control)frequencyComboBox).Text, out frequency))
		{
			MessageBox.Show("Invalid frequency");
		}
		else if (!(frequency < 1.0 || frequency > 20000000.0))
		{
			measurementWorker = new LcrMeasurementWorker(device, frequency, 0, useCalibrationValue: true, isCalibrationValue: false, continuousValue: true, LcrMeasurementWorker.AcquisitionSpeed.High);
			measurementWorker.MeasurementCompleted += OnMeasurementCompleted;
			measurementWorker.StopMeasurement();
			((Control)startButton).Text = "Stop";
		}
		else
		{
			MessageBox.Show("Invalid frequency");
		}
	}

	private void OnMeasurementCompleted(object sender, MeasurementCompletedEventArgs e)
	{
		((Control)this).Invoke(((Delegate)(Action)delegate
		{
			lcrDataGrid.UpdateView(e.Series);
		}));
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
		frequencyLabel = new Label();
		frequencyComboBox = new ComboBox();
		startButton = new Button();
		lcrDataGrid = new LcrDataGrid();
		((Control)this).SuspendLayout();
		((Control)frequencyLabel).AutoSize = true;
		frequencyLabel.Location = new Point(33, 23);
		frequencyLabel.Name = "label1";
		frequencyLabel.Size = new Size(79, 17);
		frequencyLabel.TabIndex = 12;
		frequencyLabel.Text = "Frequency:";
		frequencyComboBox.FormattingEnabled = true;
		frequencyComboBox.Location = new Point(128, 20);
		frequencyComboBox.Name = "comboBoxFrequency";
		frequencyComboBox.Size = new Size(132, 24);
		frequencyComboBox.TabIndex = 11;
		frequencyComboBox.Text = "100 Hz";
		startButton.Anchor = AnchorStyles.Top | AnchorStyles.Right;
		startButton.FlatStyle = FlatStyle.Flat;
		startButton.Location = new Point(848, 15);
		startButton.Name = "buttonStart";
		startButton.Size = new Size(97, 33);
		startButton.TabIndex = 28;
		startButton.Text = "Start";
		startButton.UseVisualStyleBackColor = true;
		startButton.Click += OnStartStopClick;
		lcrDataGrid.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
		lcrDataGrid.BorderStyle = BorderStyle.FixedSingle;
		lcrDataGrid.Location = new Point(13, 63);
		lcrDataGrid.Name = "lcrDataGrid1";
		lcrDataGrid.Size = new Size(932, 419);
		lcrDataGrid.TabIndex = 31;
		base.AutoScaleDimensions = new SizeF(8f, 16f);
		base.AutoScaleMode = AutoScaleMode.Font;
		BackColor = Color.White;
		base.Controls.Add(lcrDataGrid);
		base.Controls.Add(startButton);
		base.Controls.Add(frequencyLabel);
		base.Controls.Add(frequencyComboBox);
		base.Name = "ScreenLcr";
		base.Size = new Size(961, 502);
		ResumeLayout(performLayout: false);
		PerformLayout();
	}

	[CompilerGenerated]
	private void EnableStartButton()
	{
		((Control)startButton).Enabled = true;
	}

	[CompilerGenerated]
	private void DisableStartButton()
	{
		((Control)startButton).Enabled = false;
	}
}
