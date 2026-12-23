using System;
using System.ComponentModel;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Windows.Forms;

public class LcrModeView : UserControl
{
	[CompilerGenerated]
	private sealed class MeasurementCompletionUpdater
	{
		public LcrModeView view;

		public MeasurementCompletedEventArgs completedArgs;

		internal void UpdateResultGrid()
		{
			view.lcrDataGrid.UpdateView(completedArgs.Series);
		}
	}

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

	internal void AttachDevice(AnalogDiscoveryDevice ghieJIIhPbuwznuKIRfNdfesAcLk_0)
	{
		device = ghieJIIhPbuwznuKIRfNdfesAcLk_0;
		device.DeviceError += OnDeviceError;
		device.DeviceConnected += OnDeviceConnected;
		if (!device.IsDeviceConnected)
		{
			((Control)startButton).Enabled = false;
		}
		frequencyComboBox.Items.Clear();
		ComboBox.ObjectCollection objectCollection_ = frequencyComboBox.Items;
		object[] object_ = UnitFormatter.GetFrequencyUnits();
		objectCollection_.AddRange(object_);
		((ListControl)frequencyComboBox).SelectedIndex = 9;
		((ListControl)frequencyComboBox).SelectedValueChanged += ((EventHandler)OnFrequencySelectionChanged);
	}

	private void OnDeviceConnected(object object_0, DeviceConnectedEventArgs yCbHKdSWOSFmxhKEkaHiVTEPGxlz_0)
	{
		((Control)this).Invoke(((Delegate)(Action)delegate
		{
			((Control)startButton).Enabled = true;
		}));
	}

	private void OnDeviceError(object object_0, DeviceErrorEventArgs hSrbTokTtkkGIfgaoFRqqfSVnovz_0)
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
		if (UnitFormatter.TryParseFrequency(((Control)frequencyComboBox).Text, out var double_) && !(double_ < 1.0 || double_ > 20000000.0) && measurementWorker != null && measurementWorker.IsRunning)
		{
			measurementWorker.SetFrequency(double_);
		}
	}

	private void OnStartStopClick(object sender, EventArgs e)
	{
		ToggleLcrMeasurement();
	}

	private void ToggleLcrMeasurement()
	{
		double double_ = 1000.0;
		if (measurementWorker != null && measurementWorker.IsRunning)
		{
			measurementWorker.StartMeasurement();
			measurementWorker = null;
			((Control)startButton).Text = "Start";
		}
		else if (!UnitFormatter.TryParseFrequency(((Control)frequencyComboBox).Text, out double_))
		{
			MessageBox.Show("Invalid frequency");
		}
		else if (!(double_ < 1.0 || double_ > 20000000.0))
		{
			measurementWorker = new LcrMeasurementWorker(device, double_, 0, bool_0: true, bool_1: false, bool_2: true, LcrMeasurementWorker.AcquisitionSpeed.High);
			measurementWorker.MeasurementCompleted += OnMeasurementCompleted;
			measurementWorker.StopMeasurement();
			((Control)startButton).Text = "Stop";
		}
		else
		{
			MessageBox.Show("Invalid frequency");
		}
	}

	private void OnMeasurementCompleted(object object_0, MeasurementCompletedEventArgs ytDSRLKBKLuNwRvxxiOxTQpOARyh_0)
	{
		((Control)this).Invoke(((Delegate)(Action)delegate
		{
			lcrDataGrid.UpdateView(ytDSRLKBKLuNwRvxxiOxTQpOARyh_0.Series);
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
