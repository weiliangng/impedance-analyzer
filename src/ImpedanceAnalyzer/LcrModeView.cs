using System;
using System.ComponentModel;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Windows.Forms;

public class LcrModeView : UserControl
{
	[CompilerGenerated]
	private sealed class AOaJyazrQDvlcwlNmOMlQEdSliGf
	{
		public LcrModeView JZUATUErCBxOOgPEFxzXBrotBwuT;

		public MeasurementCompletedEventArgs UsckDTTmQwlfTgkMtQguXCbKIvwV;

		internal void UpdateResultGrid()
		{
			JZUATUErCBxOOgPEFxzXBrotBwuT.GoajtkaNHpGQViHckBgdlrPEUSrp.UpdateView(UsckDTTmQwlfTgkMtQguXCbKIvwV.Series);
		}
	}

	private AnalogDiscoveryDevice xrjKLQQuBftEdGWZGIAiDpnOidABA;

	private LcrMeasurementWorker znwbhFrLzHCqUeMHLnLMljdIztOIA;

	private IContainer IFZNpzLrrzrOgYPzIrCsfknISoCu;

	private Label hynTgjagoXrizrkJvqgPyaNCwOAu;

	private ComboBox ctttAfZVwRRIgOfIdLcHOXmCPmA;

	private Button colWeUfLDkMQMkqhHwbYcRQdSIBi;

	private LcrDataGrid GoajtkaNHpGQViHckBgdlrPEUSrp;

	public LcrModeView()
	{
		InitializeComponent();
	}

	internal void AttachDevice(AnalogDiscoveryDevice ghieJIIhPbuwznuKIRfNdfesAcLk_0)
	{
		xrjKLQQuBftEdGWZGIAiDpnOidABA = ghieJIIhPbuwznuKIRfNdfesAcLk_0;
		xrjKLQQuBftEdGWZGIAiDpnOidABA.DeviceError += OnDeviceError;
		xrjKLQQuBftEdGWZGIAiDpnOidABA.DeviceConnected += OnDeviceConnected;
		if (!xrjKLQQuBftEdGWZGIAiDpnOidABA.QGhkwnKipLaVfMopEobeEaduQuTu)
		{
			((Control)colWeUfLDkMQMkqhHwbYcRQdSIBi).Enabled = false;
		}
		ctttAfZVwRRIgOfIdLcHOXmCPmA.Items.Clear();
		ComboBox.ObjectCollection objectCollection_ = ctttAfZVwRRIgOfIdLcHOXmCPmA.Items;
		object[] object_ = UnitFormatter.GetFrequencyUnits();
		objectCollection_.AddRange(object_);
		((ListControl)ctttAfZVwRRIgOfIdLcHOXmCPmA).SelectedIndex = 9;
		((ListControl)ctttAfZVwRRIgOfIdLcHOXmCPmA).SelectedValueChanged += ((EventHandler)OnFrequencySelectionChanged);
	}

	private void OnDeviceConnected(object object_0, DeviceConnectedEventArgs yCbHKdSWOSFmxhKEkaHiVTEPGxlz_0)
	{
		((Control)this).Invoke(((Delegate)(Action)delegate
		{
			((Control)colWeUfLDkMQMkqhHwbYcRQdSIBi).Enabled = true;
		}));
	}

	private void OnDeviceError(object object_0, DeviceErrorEventArgs hSrbTokTtkkGIfgaoFRqqfSVnovz_0)
	{
		((Control)this).Invoke(((Delegate)(Action)delegate
		{
			((Control)colWeUfLDkMQMkqhHwbYcRQdSIBi).Enabled = false;
		}));
	}

	public void StartMeasurement()
	{
		if (znwbhFrLzHCqUeMHLnLMljdIztOIA != null && znwbhFrLzHCqUeMHLnLMljdIztOIA.PAPXSYmUoEsXQrPLFLcQJEljPghg)
		{
			ToggleLcrMeasurement();
		}
	}

	private void OnFrequencySelectionChanged(object sender, EventArgs e)
	{
		if (UnitFormatter.TryParseFrequency(((Control)ctttAfZVwRRIgOfIdLcHOXmCPmA).Text, out var double_) && !(double_ < 1.0 || double_ > 20000000.0) && znwbhFrLzHCqUeMHLnLMljdIztOIA != null && znwbhFrLzHCqUeMHLnLMljdIztOIA.PAPXSYmUoEsXQrPLFLcQJEljPghg)
		{
			znwbhFrLzHCqUeMHLnLMljdIztOIA.SetFrequency(double_);
		}
	}

	private void OnStartStopClick(object sender, EventArgs e)
	{
		ToggleLcrMeasurement();
	}

	private void ToggleLcrMeasurement()
	{
		double double_ = 1000.0;
		if (znwbhFrLzHCqUeMHLnLMljdIztOIA != null && znwbhFrLzHCqUeMHLnLMljdIztOIA.PAPXSYmUoEsXQrPLFLcQJEljPghg)
		{
			znwbhFrLzHCqUeMHLnLMljdIztOIA.StartMeasurement();
			znwbhFrLzHCqUeMHLnLMljdIztOIA = null;
			((Control)colWeUfLDkMQMkqhHwbYcRQdSIBi).Text = "Start";
		}
		else if (!UnitFormatter.TryParseFrequency(((Control)ctttAfZVwRRIgOfIdLcHOXmCPmA).Text, out double_))
		{
			MessageBox.Show("Invalid frequency");
		}
		else if (!(double_ < 1.0 || double_ > 20000000.0))
		{
			znwbhFrLzHCqUeMHLnLMljdIztOIA = new LcrMeasurementWorker(xrjKLQQuBftEdGWZGIAiDpnOidABA, double_, 0, bool_0: true, bool_1: false, bool_2: true, LcrMeasurementWorker.AAgfvRbzePrSXXDPWVVcgwsNgtRX.High);
			znwbhFrLzHCqUeMHLnLMljdIztOIA.ByyRQiygBtVKCVgMkHlZzmKqAbap += OnMeasurementCompleted;
			znwbhFrLzHCqUeMHLnLMljdIztOIA.StopMeasurement();
			((Control)colWeUfLDkMQMkqhHwbYcRQdSIBi).Text = "Stop";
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
			GoajtkaNHpGQViHckBgdlrPEUSrp.UpdateView(ytDSRLKBKLuNwRvxxiOxTQpOARyh_0.Series);
		}));
	}

	protected override void Dispose(bool disposing)
	{
		if (disposing && IFZNpzLrrzrOgYPzIrCsfknISoCu != null)
		{
			((IDisposable)IFZNpzLrrzrOgYPzIrCsfknISoCu).Dispose();
		}
		base.Dispose(disposing);
	}

	private void InitializeComponent()
	{
		hynTgjagoXrizrkJvqgPyaNCwOAu = new Label();
		ctttAfZVwRRIgOfIdLcHOXmCPmA = new ComboBox();
		colWeUfLDkMQMkqhHwbYcRQdSIBi = new Button();
		GoajtkaNHpGQViHckBgdlrPEUSrp = new LcrDataGrid();
		((Control)this).SuspendLayout();
		((Control)hynTgjagoXrizrkJvqgPyaNCwOAu).AutoSize = true;
		hynTgjagoXrizrkJvqgPyaNCwOAu.Location = new Point(33, 23);
		hynTgjagoXrizrkJvqgPyaNCwOAu.Name = "label1";
		hynTgjagoXrizrkJvqgPyaNCwOAu.Size = new Size(79, 17);
		hynTgjagoXrizrkJvqgPyaNCwOAu.TabIndex = 12;
		hynTgjagoXrizrkJvqgPyaNCwOAu.Text = "Frequency:";
		ctttAfZVwRRIgOfIdLcHOXmCPmA.FormattingEnabled = true;
		ctttAfZVwRRIgOfIdLcHOXmCPmA.Location = new Point(128, 20);
		ctttAfZVwRRIgOfIdLcHOXmCPmA.Name = "comboBoxFrequency";
		ctttAfZVwRRIgOfIdLcHOXmCPmA.Size = new Size(132, 24);
		ctttAfZVwRRIgOfIdLcHOXmCPmA.TabIndex = 11;
		ctttAfZVwRRIgOfIdLcHOXmCPmA.Text = "100 Hz";
		colWeUfLDkMQMkqhHwbYcRQdSIBi.Anchor = AnchorStyles.Top | AnchorStyles.Right;
		colWeUfLDkMQMkqhHwbYcRQdSIBi.FlatStyle = FlatStyle.Flat;
		colWeUfLDkMQMkqhHwbYcRQdSIBi.Location = new Point(848, 15);
		colWeUfLDkMQMkqhHwbYcRQdSIBi.Name = "buttonStart";
		colWeUfLDkMQMkqhHwbYcRQdSIBi.Size = new Size(97, 33);
		colWeUfLDkMQMkqhHwbYcRQdSIBi.TabIndex = 28;
		colWeUfLDkMQMkqhHwbYcRQdSIBi.Text = "Start";
		colWeUfLDkMQMkqhHwbYcRQdSIBi.UseVisualStyleBackColor = true;
		colWeUfLDkMQMkqhHwbYcRQdSIBi.Click += OnStartStopClick;
		GoajtkaNHpGQViHckBgdlrPEUSrp.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
		GoajtkaNHpGQViHckBgdlrPEUSrp.BorderStyle = BorderStyle.FixedSingle;
		GoajtkaNHpGQViHckBgdlrPEUSrp.Location = new Point(13, 63);
		GoajtkaNHpGQViHckBgdlrPEUSrp.Name = "lcrDataGrid1";
		GoajtkaNHpGQViHckBgdlrPEUSrp.Size = new Size(932, 419);
		GoajtkaNHpGQViHckBgdlrPEUSrp.TabIndex = 31;
		base.AutoScaleDimensions = new SizeF(8f, 16f);
		base.AutoScaleMode = AutoScaleMode.Font;
		BackColor = Color.White;
		base.Controls.Add(GoajtkaNHpGQViHckBgdlrPEUSrp);
		base.Controls.Add(colWeUfLDkMQMkqhHwbYcRQdSIBi);
		base.Controls.Add(hynTgjagoXrizrkJvqgPyaNCwOAu);
		base.Controls.Add(ctttAfZVwRRIgOfIdLcHOXmCPmA);
		base.Name = "ScreenLcr";
		base.Size = new Size(961, 502);
		ResumeLayout(performLayout: false);
		PerformLayout();
	}

	[CompilerGenerated]
	private void EnableStartButton()
	{
		((Control)colWeUfLDkMQMkqhHwbYcRQdSIBi).Enabled = true;
	}

	[CompilerGenerated]
	private void DisableStartButton()
	{
		((Control)colWeUfLDkMQMkqhHwbYcRQdSIBi).Enabled = false;
	}
}
