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
		VEARtSwJaQaUehXOxPaOMKmWstfUA();
	}

	public void OkgXUhaRAjZwAsGLhWxICuwPySlC(AnalogDiscoveryDevice ghieJIIhPbuwznuKIRfNdfesAcLk_0)
	{
		xrjKLQQuBftEdGWZGIAiDpnOidABA = ghieJIIhPbuwznuKIRfNdfesAcLk_0;
		smethod_0(CAoDmEIGVlEgFDcEpcotoLNTKRZL);
	}

	private void DHGBFEGVgCnlhylsnhHruwwerRaiA(object sender, EventArgs e)
	{
		if (xrjKLQQuBftEdGWZGIAiDpnOidABA.QGhkwnKipLaVfMopEobeEaduQuTu)
		{
			smethod_1((Control)MaofikGfntnCFvkvZncVKYIDCzTbA, "Device available");
		}
		else
		{
			smethod_1((Control)MaofikGfntnCFvkvZncVKYIDCzTbA, "Device not available");
		}
	}

	protected virtual void wPoDbXJRtMJHefcjsXSgCPgXfSxwA(bool disposing)
	{
		if (disposing && IFZNpzLrrzrOgYPzIrCsfknISoCu != null)
		{
			smethod_2((IDisposable)IFZNpzLrrzrOgYPzIrCsfknISoCu);
		}
		Dispose(disposing);
	}

	private void VEARtSwJaQaUehXOxPaOMKmWstfUA()
	{
		IFZNpzLrrzrOgYPzIrCsfknISoCu = smethod_3();
		MaofikGfntnCFvkvZncVKYIDCzTbA = smethod_4();
		CAoDmEIGVlEgFDcEpcotoLNTKRZL = smethod_5(IFZNpzLrrzrOgYPzIrCsfknISoCu);
		smethod_6((Control)this);
		smethod_7((Control)MaofikGfntnCFvkvZncVKYIDCzTbA, AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right);
		MaofikGfntnCFvkvZncVKYIDCzTbA.Location = new Point(12, 16);
		MaofikGfntnCFvkvZncVKYIDCzTbA.Name = "labelInfo";
		MaofikGfntnCFvkvZncVKYIDCzTbA.Size = new Size(202, 150);
		MaofikGfntnCFvkvZncVKYIDCzTbA.TabIndex = 1;
		MaofikGfntnCFvkvZncVKYIDCzTbA.Text = "Device not available";
		CAoDmEIGVlEgFDcEpcotoLNTKRZL.Interval = 1000;
		CAoDmEIGVlEgFDcEpcotoLNTKRZL.Tick += DHGBFEGVgCnlhylsnhHruwwerRaiA;
		base.AutoScaleDimensions = new SizeF(8f, 16f);
		base.AutoScaleMode = AutoScaleMode.Font;
		base.Controls.Add(MaofikGfntnCFvkvZncVKYIDCzTbA);
		base.Name = "DeviceInfo";
		base.Size = new Size(183, 125);
		ResumeLayout(performLayout: false);
	}

	internal static void smethod_0(Timer timer_0)
	{
		timer_0.Start();
	}

	internal static void smethod_1(Control control_0, string string_0)
	{
		control_0.Text = string_0;
	}

	internal static void smethod_2(IDisposable idisposable_0)
	{
		idisposable_0.Dispose();
	}

	internal static Container smethod_3()
	{
		return new Container();
	}

	internal static Label smethod_4()
	{
		return new Label();
	}

	internal static Timer smethod_5(IContainer icontainer_0)
	{
		return new Timer(icontainer_0);
	}

	internal static void smethod_6(Control control_0)
	{
		control_0.SuspendLayout();
	}

	internal static void smethod_7(Control control_0, AnchorStyles anchorStyles_0)
	{
		control_0.Anchor = anchorStyles_0;
	}
}
