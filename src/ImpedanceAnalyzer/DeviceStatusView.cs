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
		Start2(CAoDmEIGVlEgFDcEpcotoLNTKRZL);
	}

	private void OnStatusTimerTick(object sender, EventArgs e)
	{
		if (xrjKLQQuBftEdGWZGIAiDpnOidABA.QGhkwnKipLaVfMopEobeEaduQuTu)
		{
			SetText((Control)MaofikGfntnCFvkvZncVKYIDCzTbA, "Device available");
		}
		else
		{
			SetText((Control)MaofikGfntnCFvkvZncVKYIDCzTbA, "Device not available");
		}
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
		IFZNpzLrrzrOgYPzIrCsfknISoCu = CreateContainer();
		MaofikGfntnCFvkvZncVKYIDCzTbA = CreateLabel();
		CAoDmEIGVlEgFDcEpcotoLNTKRZL = CreateTimer(IFZNpzLrrzrOgYPzIrCsfknISoCu);
		SuspendLayout2((Control)this);
		SetAnchor((Control)MaofikGfntnCFvkvZncVKYIDCzTbA, AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right);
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

	internal static void Start2(Timer timer_0)
	{
		timer_0.Start();
	}

	internal static void SetText(Control control_0, string string_0)
	{
		control_0.Text = string_0;
	}

	internal static void DisposeObject(IDisposable idisposable_0)
	{
		idisposable_0.Dispose();
	}

	internal static Container CreateContainer()
	{
		return new Container();
	}

	internal static Label CreateLabel()
	{
		return new Label();
	}

	internal static Timer CreateTimer(IContainer icontainer_0)
	{
		return new Timer(icontainer_0);
	}

	internal static void SuspendLayout2(Control control_0)
	{
		control_0.SuspendLayout();
	}

	internal static void SetAnchor(Control control_0, AnchorStyles anchorStyles_0)
	{
		control_0.Anchor = anchorStyles_0;
	}
}
