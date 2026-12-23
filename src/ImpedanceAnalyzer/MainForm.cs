using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

public class MainForm : Form
{
	private const double MinFrequency = 1.0;

	private const double MaxFrequency = 20000000.0;

	private AnalogDiscoveryDevice device;

	private bool isImpedanceModeActive = true;

	private ImpedanceModeView impedanceModeView;

	private LcrModeView lcrModeView;

	private IContainer components;

	private Panel statusPanel;

	private Label statusLabel;

	private Panel headerPanel;

	private FlowLayoutPanel headerLinksPanel;

	private LinkLabel aboutLink;

	private Label aboutSeparatorLabel;

	private LinkLabel helpLink;

	private Label helpSeparatorLabel;

	private LinkLabel settingsLink;

	private FlowLayoutPanel headerTitlePanel;

	private Label titleLabel;

	private Label versionLabel;

	private LinkLabel websiteLink;

	private Label settingsSeparatorLabel;

	private LinkLabel modeLink;

	private Panel screenPanel;

	private ToolTip toolTip;

	public MainForm()
	{
		InitializeComponent();
		((Form)this).Load += ((EventHandler)OnDeviceStatusTimerTick);
		((Form)this).Shown += ((EventHandler)OnAboutLabelClicked);
		((Control)versionLabel).Text = AppInfo.GetVersionText();
		StatusBarHelper.InitializeStatusLabel(statusLabel);
		StatusBarHelper.SetCalibrationText(AppSettings.Main.CalibrationStart, AppSettings.Main.CalibrationEnd);
		device = new AnalogDiscoveryDevice();
		device.DeviceConnected += OnDeviceConnected;
		device.DeviceError += OnDeviceError;
		lcrModeView = new LcrModeView();
		lcrModeView.AttachDevice(device);
		((Control)screenPanel).Controls.Add(((Control)lcrModeView));
		((Control)lcrModeView).Dock = DockStyle.Fill;
		((Control)lcrModeView).Hide();
		impedanceModeView = new ImpedanceModeView();
		impedanceModeView.AttachDevice(device);
		((Control)screenPanel).Controls.Add(((Control)impedanceModeView));
		((Control)impedanceModeView).Dock = DockStyle.Fill;
		((Control)impedanceModeView).Show();
		((Form)this).FormClosed += ((FormClosedEventHandler)OnFormClosed);
	}

	private void OnAboutLabelClicked(object sender, EventArgs e)
	{
		AboutForm yDqSvGuQuYMgPWFaqerVCzKdypiKA = new AboutForm();
		try
		{
			((Form)yDqSvGuQuYMgPWFaqerVCzKdypiKA).ShowDialog(((IWin32Window)this));
		}
		finally
		{
			if (yDqSvGuQuYMgPWFaqerVCzKdypiKA != null)
			{
				((IDisposable)yDqSvGuQuYMgPWFaqerVCzKdypiKA).Dispose();
			}
		}
	}

	private void OnDeviceError(object object_0, DeviceErrorEventArgs hSrbTokTtkkGIfgaoFRqqfSVnovz_0)
	{
		StatusBarHelper.SetStatusText(("Analog Discovery Disconnected: [" + hSrbTokTtkkGIfgaoFRqqfSVnovz_0.ErrorMessage + "]"));
	}

	private void OnDeviceConnected(object object_0, DeviceConnectedEventArgs yCbHKdSWOSFmxhKEkaHiVTEPGxlz_0)
	{
		StatusBarHelper.SetStatusText("Analog Discovery Connected");
		device.EnableDefaultPowerSupplies();
		device.ConfigureDigitalOutputs(15u);
		device.SetDigitalOutputs(2u);
	}

	private void OnDeviceStatusTimerTick(object sender, EventArgs e)
	{
		if (device.IsDeviceConnected)
		{
			StatusBarHelper.SetStatusText("Analog Discovery Ready");
		}
		else
		{
			StatusBarHelper.SetStatusText("Analog Discovery not available");
		}
	}

	private void OnFormClosed(object sender, FormClosedEventArgs e)
	{
		if (device != null)
		{
			device.Dispose();
		}
	}

	private void OnLinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
	{
		Process.Start(Path.Combine(AppInfo.GetYouTubeUrl(), "Help"));
	}

	private void OnAboutButtonClicked(object sender, LinkLabelLinkClickedEventArgs e)
	{
		AboutForm yDqSvGuQuYMgPWFaqerVCzKdypiKA = new AboutForm();
		try
		{
			((Form)yDqSvGuQuYMgPWFaqerVCzKdypiKA).ShowInTaskbar = true;
			((Form)yDqSvGuQuYMgPWFaqerVCzKdypiKA).ShowDialog(((IWin32Window)this));
		}
		finally
		{
			if (yDqSvGuQuYMgPWFaqerVCzKdypiKA != null)
			{
				((IDisposable)yDqSvGuQuYMgPWFaqerVCzKdypiKA).Dispose();
			}
		}
	}

	private void OnSettingsLinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
	{
		SettingsForm sYfwsfXXyMrZRjhpVqZjMKmeBMGo2 = new SettingsForm();
		try
		{
			((Form)sYfwsfXXyMrZRjhpVqZjMKmeBMGo2).ShowInTaskbar = true;
			sYfwsfXXyMrZRjhpVqZjMKmeBMGo2.UpdateView();
			((Form)sYfwsfXXyMrZRjhpVqZjMKmeBMGo2).ShowDialog(((IWin32Window)this));
		}
		finally
		{
			if (sYfwsfXXyMrZRjhpVqZjMKmeBMGo2 != null)
			{
				((IDisposable)sYfwsfXXyMrZRjhpVqZjMKmeBMGo2).Dispose();
			}
		}
	}

	private void OnYouTubeLinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
	{
		Process.Start(AppInfo.GetYouTubeUrl());
	}

	private void OnModeSwitchLinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
	{
		if (isImpedanceModeActive)
		{
			SwitchToImpedanceMode();
		}
		else
		{
			SwitchToLcrMode();
		}
	}

	private void SwitchToImpedanceMode()
	{
		((Control)modeLink).Text = "Impedance Mode";
		isImpedanceModeActive = false;
		((Control)impedanceModeView).Hide();
		impedanceModeView.StartMeasurement();
		((Control)lcrModeView).Show();
	}

	private void SwitchToLcrMode()
	{
		((Control)modeLink).Text = "LCR Mode";
		isImpedanceModeActive = true;
		((Control)lcrModeView).Hide();
		lcrModeView.StartMeasurement();
		((Control)impedanceModeView).Show();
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
		ComponentResourceManager componentResourceManager = new ComponentResourceManager(Type.GetTypeFromHandle(typeof(MainForm).TypeHandle));
		statusPanel = new Panel();
		websiteLink = new LinkLabel();
		statusLabel = new Label();
		headerPanel = new Panel();
		headerTitlePanel = new FlowLayoutPanel();
		titleLabel = new Label();
		versionLabel = new Label();
		headerLinksPanel = new FlowLayoutPanel();
		aboutLink = new LinkLabel();
		aboutSeparatorLabel = new Label();
		helpLink = new LinkLabel();
		helpSeparatorLabel = new Label();
		settingsLink = new LinkLabel();
		settingsSeparatorLabel = new Label();
		modeLink = new LinkLabel();
		toolTip = new ToolTip(components);
		screenPanel = new Panel();
		((Control)statusPanel).SuspendLayout();
		((Control)headerPanel).SuspendLayout();
		((Control)headerTitlePanel).SuspendLayout();
		((Control)headerLinksPanel).SuspendLayout();
		((Control)this).SuspendLayout();
		((Control)statusPanel).BackColor = Color.SteelBlue;
		statusPanel.BorderStyle = BorderStyle.FixedSingle;
		((Control)statusPanel).Controls.Add(((Control)websiteLink));
		((Control)statusPanel).Controls.Add(((Control)statusLabel));
		((Control)statusPanel).Dock = DockStyle.Bottom;
		statusPanel.Location = new Point(0, 638);
		statusPanel.Name = "panelStatus";
		statusPanel.Size = new Size(1195, 28);
		statusPanel.TabIndex = 24;
		websiteLink.ActiveLinkColor = Color.FromArgb(13, 119, 182);
		websiteLink.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
		websiteLink.AutoSize = true;
		websiteLink.DisabledLinkColor = Color.Gray;
		websiteLink.Font = new Font("Microsoft Sans Serif", 8.25f);
		websiteLink.ForeColor = Color.White;
		websiteLink.ImeMode = ImeMode.NoControl;
		websiteLink.LinkBehavior = LinkBehavior.NeverUnderline;
		websiteLink.LinkColor = Color.White;
		websiteLink.Location = new Point(1073, 5);
		websiteLink.Margin = new Padding(0);
		websiteLink.Name = "linkWeb";
		websiteLink.Size = new Size(75, 13);
		websiteLink.TabIndex = 23;
		websiteLink.TabStop = true;
		websiteLink.Text = "TheStuffMade";
		websiteLink.TextAlign = ContentAlignment.MiddleCenter;
		websiteLink.LinkClicked += OnYouTubeLinkClicked;
		statusLabel.AutoSize = true;
		statusLabel.ForeColor = Color.White;
		statusLabel.Location = new Point(5, 4);
		statusLabel.Name = "labelStatus";
		statusLabel.Size = new Size(40, 13);
		statusLabel.TabIndex = 0;
		statusLabel.Text = "Status:";
		headerPanel.Controls.Add(headerTitlePanel);
		headerPanel.Controls.Add(headerLinksPanel);
		headerPanel.Dock = DockStyle.Top;
		headerPanel.Location = new Point(0, 0);
		headerPanel.Name = "panelHeader";
		headerPanel.Size = new Size(1195, 33);
		headerPanel.TabIndex = 26;
		headerTitlePanel.AutoSize = true;
		headerTitlePanel.Controls.Add(titleLabel);
		headerTitlePanel.Controls.Add(versionLabel);
		headerTitlePanel.Location = new Point(3, 4);
		headerTitlePanel.Margin = new Padding(2);
		headerTitlePanel.Name = "flowLayoutPanel1";
		headerTitlePanel.Size = new Size(354, 25);
		headerTitlePanel.TabIndex = 29;
		titleLabel.AutoSize = true;
		titleLabel.Font = new Font("Microsoft Sans Serif", 12f);
		titleLabel.ForeColor = Color.White;
		titleLabel.ImeMode = ImeMode.NoControl;
		titleLabel.Location = new Point(2, 0);
		titleLabel.Margin = new Padding(2, 0, 2, 0);
		titleLabel.Name = "label12";
		titleLabel.Size = new Size(221, 20);
		titleLabel.TabIndex = 25;
		titleLabel.Text = "Impedance Analyzer - Version";
		versionLabel.AutoSize = true;
		versionLabel.Font = new Font("Microsoft Sans Serif", 12f);
		versionLabel.ForeColor = Color.White;
		versionLabel.ImeMode = ImeMode.NoControl;
		versionLabel.Location = new Point(227, 0);
		versionLabel.Margin = new Padding(2, 0, 2, 0);
		versionLabel.Name = "labelVersion";
		versionLabel.Size = new Size(57, 20);
		versionLabel.TabIndex = 26;
		versionLabel.Text = "1.0.0.0";
		headerLinksPanel.Anchor = AnchorStyles.Top | AnchorStyles.Right;
		headerLinksPanel.AutoSize = true;
		headerLinksPanel.Controls.Add(aboutLink);
		headerLinksPanel.Controls.Add(aboutSeparatorLabel);
		headerLinksPanel.Controls.Add(helpLink);
		headerLinksPanel.Controls.Add(helpSeparatorLabel);
		headerLinksPanel.Controls.Add(settingsLink);
		headerLinksPanel.Controls.Add(settingsSeparatorLabel);
		headerLinksPanel.Controls.Add(modeLink);
		headerLinksPanel.FlowDirection = FlowDirection.RightToLeft;
		headerLinksPanel.Location = new Point(815, 4);
		headerLinksPanel.Margin = new Padding(0);
		headerLinksPanel.Name = "flowLayoutPanel2";
		headerLinksPanel.Size = new Size(375, 25);
		headerLinksPanel.TabIndex = 27;
		aboutLink.ActiveLinkColor = Color.FromArgb(13, 119, 182);
		aboutLink.Anchor = AnchorStyles.Top | AnchorStyles.Right;
		aboutLink.AutoSize = true;
		aboutLink.DisabledLinkColor = Color.Gray;
		aboutLink.Font = new Font("Microsoft Sans Serif", 12f);
		aboutLink.ForeColor = Color.White;
		aboutLink.ImeMode = ImeMode.NoControl;
		aboutLink.LinkBehavior = LinkBehavior.NeverUnderline;
		aboutLink.LinkColor = Color.White;
		aboutLink.Location = new Point(325, 0);
		aboutLink.Margin = new Padding(0);
		aboutLink.Name = "linkLabelAbout";
		aboutLink.Size = new Size(50, 20);
		aboutLink.TabIndex = 10;
		aboutLink.TabStop = true;
		aboutLink.Text = "about";
		aboutLink.LinkClicked += OnAboutButtonClicked;
		aboutSeparatorLabel.Anchor = AnchorStyles.Top | AnchorStyles.Right;
		aboutSeparatorLabel.AutoSize = true;
		aboutSeparatorLabel.Font = new Font("Microsoft Sans Serif", 12f);
		aboutSeparatorLabel.ForeColor = Color.White;
		aboutSeparatorLabel.ImeMode = ImeMode.NoControl;
		aboutSeparatorLabel.Location = new Point(311, 0);
		aboutSeparatorLabel.Margin = new Padding(0);
		aboutSeparatorLabel.Name = "label10";
		aboutSeparatorLabel.Size = new Size(14, 20);
		aboutSeparatorLabel.TabIndex = 15;
		aboutSeparatorLabel.Text = "|";
		helpLink.ActiveLinkColor = Color.FromArgb(13, 119, 182);
		helpLink.Anchor = AnchorStyles.Top | AnchorStyles.Right;
		helpLink.AutoSize = true;
		helpLink.BackColor = Color.Transparent;
		helpLink.DisabledLinkColor = Color.Gray;
		helpLink.Font = new Font("Microsoft Sans Serif", 12f);
		helpLink.ForeColor = Color.White;
		helpLink.ImeMode = ImeMode.NoControl;
		helpLink.LinkBehavior = LinkBehavior.NeverUnderline;
		helpLink.LinkColor = Color.White;
		helpLink.Location = new Point(272, 0);
		helpLink.Margin = new Padding(0);
		helpLink.Name = "linkLabelHelp";
		helpLink.Size = new Size(39, 20);
		helpLink.TabIndex = 18;
		helpLink.TabStop = true;
		helpLink.Text = "help";
		helpLink.LinkClicked += OnLinkClicked;
		helpSeparatorLabel.Anchor = AnchorStyles.Top | AnchorStyles.Right;
		helpSeparatorLabel.AutoSize = true;
		helpSeparatorLabel.Font = new Font("Microsoft Sans Serif", 12f);
		helpSeparatorLabel.ForeColor = Color.White;
		helpSeparatorLabel.ImeMode = ImeMode.NoControl;
		helpSeparatorLabel.Location = new Point(258, 0);
		helpSeparatorLabel.Margin = new Padding(0);
		helpSeparatorLabel.Name = "label11";
		helpSeparatorLabel.Size = new Size(14, 20);
		helpSeparatorLabel.TabIndex = 19;
		helpSeparatorLabel.Text = "|";
		settingsLink.ActiveLinkColor = Color.FromArgb(13, 119, 182);
		settingsLink.Anchor = AnchorStyles.Top | AnchorStyles.Right;
		settingsLink.AutoSize = true;
		settingsLink.DisabledLinkColor = Color.Gray;
		settingsLink.Font = new Font("Microsoft Sans Serif", 12f);
		settingsLink.ForeColor = Color.White;
		settingsLink.ImeMode = ImeMode.NoControl;
		settingsLink.LinkBehavior = LinkBehavior.NeverUnderline;
		settingsLink.LinkColor = Color.White;
		settingsLink.Location = new Point(193, 0);
		settingsLink.Margin = new Padding(0);
		settingsLink.Name = "linkLabelSettings";
		settingsLink.Size = new Size(65, 20);
		settingsLink.TabIndex = 22;
		settingsLink.TabStop = true;
		settingsLink.Text = "settings";
		settingsLink.LinkClicked += OnSettingsLinkClicked;
		settingsSeparatorLabel.Anchor = AnchorStyles.Top | AnchorStyles.Right;
		settingsSeparatorLabel.AutoSize = true;
		settingsSeparatorLabel.Font = new Font("Microsoft Sans Serif", 12f);
		settingsSeparatorLabel.ForeColor = Color.White;
		settingsSeparatorLabel.ImeMode = ImeMode.NoControl;
		settingsSeparatorLabel.Location = new Point(179, 0);
		settingsSeparatorLabel.Margin = new Padding(0);
		settingsSeparatorLabel.Name = "label13";
		settingsSeparatorLabel.Size = new Size(14, 20);
		settingsSeparatorLabel.TabIndex = 23;
		settingsSeparatorLabel.Text = "|";
		modeLink.ActiveLinkColor = Color.FromArgb(13, 119, 182);
		modeLink.Anchor = AnchorStyles.Top | AnchorStyles.Right;
		modeLink.AutoSize = true;
		modeLink.DisabledLinkColor = Color.Gray;
		modeLink.Font = new Font("Microsoft Sans Serif", 12f);
		modeLink.ForeColor = Color.White;
		modeLink.ImeMode = ImeMode.NoControl;
		modeLink.LinkBehavior = LinkBehavior.NeverUnderline;
		modeLink.LinkColor = Color.White;
		modeLink.Location = new Point(94, 0);
		modeLink.Margin = new Padding(0);
		modeLink.Name = "linkLabelMode";
		modeLink.Size = new Size(85, 20);
		modeLink.TabIndex = 24;
		modeLink.TabStop = true;
		modeLink.Text = "LCR mode";
		modeLink.LinkClicked += OnModeSwitchLinkClicked;
		screenPanel.Dock = DockStyle.Fill;
		screenPanel.Location = new Point(0, 33);
		screenPanel.Name = "panelScreen";
		screenPanel.Size = new Size(1195, 605);
		screenPanel.TabIndex = 29;
		base.AutoScaleMode = AutoScaleMode.None;
		BackColor = Color.SteelBlue;
		base.ClientSize = new Size(1195, 666);
		base.Controls.Add(screenPanel);
		base.Controls.Add(headerPanel);
		base.Controls.Add(statusPanel);
		base.Icon = (Icon)componentResourceManager.GetObject("$this.Icon");
		MinimumSize = new Size(1024, 600);
		base.Name = "FormImpedanceAnalyzer";
		base.SizeGripStyle = SizeGripStyle.Show;
		Text = "Impedance Analyzer by TheStuffMade";
		statusPanel.ResumeLayout(performLayout: false);
		statusPanel.PerformLayout();
		headerPanel.ResumeLayout(performLayout: false);
		headerPanel.PerformLayout();
		headerTitlePanel.ResumeLayout(performLayout: false);
		headerTitlePanel.PerformLayout();
		headerLinksPanel.ResumeLayout(performLayout: false);
		headerLinksPanel.PerformLayout();
		ResumeLayout(performLayout: false);
	}
}
