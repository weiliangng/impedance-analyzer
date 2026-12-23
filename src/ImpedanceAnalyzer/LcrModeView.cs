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
			SetEnabled((Control)colWeUfLDkMQMkqhHwbYcRQdSIBi, bool_0: false);
		}
		Clear2(GetItems(ctttAfZVwRRIgOfIdLcHOXmCPmA));
		ComboBox.ObjectCollection objectCollection_ = GetItems(ctttAfZVwRRIgOfIdLcHOXmCPmA);
		object[] object_ = UnitFormatter.GetFrequencyUnits();
		AddRange2(objectCollection_, object_);
		SetSelectedIndex((ListControl)ctttAfZVwRRIgOfIdLcHOXmCPmA, 9);
		SubscribeSelectedValueChanged((ListControl)ctttAfZVwRRIgOfIdLcHOXmCPmA, (EventHandler)OnFrequencySelectionChanged);
	}

	private void OnDeviceConnected(object object_0, DeviceConnectedEventArgs yCbHKdSWOSFmxhKEkaHiVTEPGxlz_0)
	{
		Invoke2((Control)this, (Delegate)(Action)delegate
		{
			SetEnabled((Control)colWeUfLDkMQMkqhHwbYcRQdSIBi, bool_0: true);
		});
	}

	private void OnDeviceError(object object_0, DeviceErrorEventArgs hSrbTokTtkkGIfgaoFRqqfSVnovz_0)
	{
		Invoke2((Control)this, (Delegate)(Action)delegate
		{
			SetEnabled((Control)colWeUfLDkMQMkqhHwbYcRQdSIBi, bool_0: false);
		});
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
		if (UnitFormatter.TryParseFrequency(GetText((Control)ctttAfZVwRRIgOfIdLcHOXmCPmA), out var double_) && !(double_ < 1.0 || double_ > 20000000.0) && znwbhFrLzHCqUeMHLnLMljdIztOIA != null && znwbhFrLzHCqUeMHLnLMljdIztOIA.PAPXSYmUoEsXQrPLFLcQJEljPghg)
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
			SetText((Control)colWeUfLDkMQMkqhHwbYcRQdSIBi, "Start");
		}
		else if (!UnitFormatter.TryParseFrequency(GetText((Control)ctttAfZVwRRIgOfIdLcHOXmCPmA), out double_))
		{
			Show2("Invalid frequency");
		}
		else if (!(double_ < 1.0 || double_ > 20000000.0))
		{
			znwbhFrLzHCqUeMHLnLMljdIztOIA = new LcrMeasurementWorker(xrjKLQQuBftEdGWZGIAiDpnOidABA, double_, 0, bool_0: true, bool_1: false, bool_2: true, LcrMeasurementWorker.AAgfvRbzePrSXXDPWVVcgwsNgtRX.High);
			znwbhFrLzHCqUeMHLnLMljdIztOIA.ByyRQiygBtVKCVgMkHlZzmKqAbap += OnMeasurementCompleted;
			znwbhFrLzHCqUeMHLnLMljdIztOIA.StopMeasurement();
			SetText((Control)colWeUfLDkMQMkqhHwbYcRQdSIBi, "Stop");
		}
		else
		{
			Show2("Invalid frequency");
		}
	}

	private void OnMeasurementCompleted(object object_0, MeasurementCompletedEventArgs ytDSRLKBKLuNwRvxxiOxTQpOARyh_0)
	{
		Invoke2((Control)this, (Delegate)(Action)delegate
		{
			GoajtkaNHpGQViHckBgdlrPEUSrp.UpdateView(ytDSRLKBKLuNwRvxxiOxTQpOARyh_0.Series);
		});
	}

	protected override void Dispose(bool disposing)
	{
		if (disposing && IFZNpzLrrzrOgYPzIrCsfknISoCu != null)
		{
			DisposeObject((IDisposable)IFZNpzLrrzrOgYPzIrCsfknISoCu);
		}
		base.Dispose(disposing);
	}

	private void InitializeComponent()
	{
		hynTgjagoXrizrkJvqgPyaNCwOAu = CreateLabel();
		ctttAfZVwRRIgOfIdLcHOXmCPmA = CreateComboBox();
		colWeUfLDkMQMkqhHwbYcRQdSIBi = CreateButton();
		GoajtkaNHpGQViHckBgdlrPEUSrp = new LcrDataGrid();
		SuspendLayout2((Control)this);
		SetAutoSize((Control)hynTgjagoXrizrkJvqgPyaNCwOAu, bool_0: true);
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
		SetEnabled((Control)colWeUfLDkMQMkqhHwbYcRQdSIBi, bool_0: true);
	}

	[CompilerGenerated]
	private void DisableStartButton()
	{
		SetEnabled((Control)colWeUfLDkMQMkqhHwbYcRQdSIBi, bool_0: false);
	}

	internal static void SetEnabled(Control control_0, bool bool_0)
	{
		control_0.Enabled = bool_0;
	}

	internal static ComboBox.ObjectCollection GetItems(ComboBox comboBox_0)
	{
		return comboBox_0.Items;
	}

	internal static void Clear2(ComboBox.ObjectCollection objectCollection_0)
	{
		objectCollection_0.Clear();
	}

	internal static void AddRange2(ComboBox.ObjectCollection objectCollection_0, object[] object_0)
	{
		objectCollection_0.AddRange(object_0);
	}

	internal static void SetSelectedIndex(ListControl listControl_0, int int_0)
	{
		listControl_0.SelectedIndex = int_0;
	}

	internal static void SubscribeSelectedValueChanged(ListControl listControl_0, EventHandler eventHandler_0)
	{
		listControl_0.SelectedValueChanged += eventHandler_0;
	}

	internal static object Invoke2(Control control_0, Delegate delegate_0)
	{
		return control_0.Invoke(delegate_0);
	}

	internal static string GetText(Control control_0)
	{
		return control_0.Text;
	}

	internal static void SetText(Control control_0, string string_0)
	{
		control_0.Text = string_0;
	}

	internal static DialogResult Show2(string string_0)
	{
		return MessageBox.Show(string_0);
	}

	internal static void DisposeObject(IDisposable idisposable_0)
	{
		idisposable_0.Dispose();
	}

	internal static Label CreateLabel()
	{
		return new Label();
	}

	internal static ComboBox CreateComboBox()
	{
		return new ComboBox();
	}

	internal static Button CreateButton()
	{
		return new Button();
	}

	internal static void SuspendLayout2(Control control_0)
	{
		control_0.SuspendLayout();
	}

	internal static void SetAutoSize(Control control_0, bool bool_0)
	{
		control_0.AutoSize = bool_0;
	}
}
