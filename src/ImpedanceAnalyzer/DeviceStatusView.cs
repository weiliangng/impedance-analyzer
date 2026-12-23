using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

internal class DeviceStatusView : UserControl
{
	private AnalogDiscoveryDevice device;

	private IContainer components;

	private Label statusLabel;

	private Timer statusTimer;

	public DeviceStatusView()
	{
		InitializeComponent();
	}

	public void UpdateView(AnalogDiscoveryDevice ghieJIIhPbuwznuKIRfNdfesAcLk_0)
	{
		device = ghieJIIhPbuwznuKIRfNdfesAcLk_0;
		statusTimer.Start();
	}

	private void OnStatusTimerTick(object sender, EventArgs e)
	{
		if (device.IsDeviceConnected)
		{
			((Control)statusLabel).Text = "Device available";
		}
		else
		{
			((Control)statusLabel).Text = "Device not available";
		}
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
		statusLabel = new Label();
		statusTimer = new Timer(components);
		((Control)this).SuspendLayout();
		((Control)statusLabel).Anchor = (AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right);
		statusLabel.Location = new Point(12, 16);
		statusLabel.Name = "labelInfo";
		statusLabel.Size = new Size(202, 150);
		statusLabel.TabIndex = 1;
		statusLabel.Text = "Device not available";
		statusTimer.Interval = 1000;
		statusTimer.Tick += OnStatusTimerTick;
		base.AutoScaleDimensions = new SizeF(8f, 16f);
		base.AutoScaleMode = AutoScaleMode.Font;
		base.Controls.Add(statusLabel);
		base.Name = "DeviceInfo";
		base.Size = new Size(183, 125);
		ResumeLayout(performLayout: false);
	}
}
