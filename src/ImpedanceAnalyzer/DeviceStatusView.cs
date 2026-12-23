using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

internal class DeviceStatusView : UserControl
{
	private AnalogDiscoveryDevice xrjKLQQuBftEdGWZGIAiDpnOidABA;

	private IContainer IFZNpzLrrzrOgYPzIrCsfknISoCu;

	private Label MaofikGfntnCFvkvZncVKYIDCzTbA;

	private Timer CAoDmEIGVlEgFDcEpcotoLNTKRZL;

	public DeviceStatusView()
	{
		InitializeComponent();
	}

	public void UpdateView(AnalogDiscoveryDevice ghieJIIhPbuwznuKIRfNdfesAcLk_0)
	{
		xrjKLQQuBftEdGWZGIAiDpnOidABA = ghieJIIhPbuwznuKIRfNdfesAcLk_0;
		CAoDmEIGVlEgFDcEpcotoLNTKRZL.Start();
	}

	private void OnStatusTimerTick(object sender, EventArgs e)
	{
		if (xrjKLQQuBftEdGWZGIAiDpnOidABA.QGhkwnKipLaVfMopEobeEaduQuTu)
		{
			((Control)MaofikGfntnCFvkvZncVKYIDCzTbA).Text = "Device available";
		}
		else
		{
			((Control)MaofikGfntnCFvkvZncVKYIDCzTbA).Text = "Device not available";
		}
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
		IFZNpzLrrzrOgYPzIrCsfknISoCu = new Container();
		MaofikGfntnCFvkvZncVKYIDCzTbA = new Label();
		CAoDmEIGVlEgFDcEpcotoLNTKRZL = new Timer(IFZNpzLrrzrOgYPzIrCsfknISoCu);
		((Control)this).SuspendLayout();
		((Control)MaofikGfntnCFvkvZncVKYIDCzTbA).Anchor = (AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right);
		MaofikGfntnCFvkvZncVKYIDCzTbA.Location = new Point(12, 16);
		MaofikGfntnCFvkvZncVKYIDCzTbA.Name = "labelInfo";
		MaofikGfntnCFvkvZncVKYIDCzTbA.Size = new Size(202, 150);
		MaofikGfntnCFvkvZncVKYIDCzTbA.TabIndex = 1;
		MaofikGfntnCFvkvZncVKYIDCzTbA.Text = "Device not available";
		CAoDmEIGVlEgFDcEpcotoLNTKRZL.Interval = 1000;
		CAoDmEIGVlEgFDcEpcotoLNTKRZL.Tick += OnStatusTimerTick;
		base.AutoScaleDimensions = new SizeF(8f, 16f);
		base.AutoScaleMode = AutoScaleMode.Font;
		base.Controls.Add(MaofikGfntnCFvkvZncVKYIDCzTbA);
		base.Name = "DeviceInfo";
		base.Size = new Size(183, 125);
		ResumeLayout(performLayout: false);
	}
}
