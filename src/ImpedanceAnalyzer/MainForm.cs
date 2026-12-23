using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

public class MainForm : Form
{
	private const double aeTvhaDGdUFqcgrEiqaxiAOBkRxcb = 1.0;

	private const double TZhRbDFHiOukzHAtkLHIragRkfge = 20000000.0;

	private AnalogDiscoveryDevice xrjKLQQuBftEdGWZGIAiDpnOidABA;

	private bool VFEqDKxEhgYEcuZRJHofNfNsMSOM = true;

	private ImpedanceModeView yiErITWlEdGbbELDSMiVWOgaAskFb;

	private LcrModeView iIESaOTTYonsxQyGulsSyHBVaLdI;

	private IContainer IFZNpzLrrzrOgYPzIrCsfknISoCu;

	private Panel WkGtjmXTzioAcXVoHJjoDEYGkefk;

	private Label GzsCjClqmkUvUcDupPtlUocvsLoM;

	private Panel YSAHTyLIJbbrzgWRaznuOTbidpXDb;

	private FlowLayoutPanel fYXCEaRIBuUnsoIuPoPiCjCYaGQaA;

	private LinkLabel XKmANrePdRbvYgSlnePtxCvHZRnA;

	private Label xnrIFWRwPTEhjOSpKbSUDfAsXic;

	private LinkLabel BXvXeyulTpwfQEoKoZkzOBPQjTGf;

	private Label KkqzApBeMybHvaqjyuKmUJudxUzU;

	private LinkLabel eQHgtjcARVZBGDbYDPctxgGlwZCo;

	private FlowLayoutPanel EmnplPtdPNmnLoDaLHcLJHTUOGpJA;

	private Label pIZblxUPzWBWMWUVUUBULxdJzfDj;

	private Label LKyGsfDwDYYrPeQShBLOyiDiefTEA;

	private LinkLabel OedRwMmQhDXofqqEQHNwNEMRUVE;

	private Label pXItoeUciavjUEcASVesOEizLywD;

	private LinkLabel ICnruAfMtaLisPAPSmkehzrscWdk;

	private Panel rXBeoBHFnJxcFnNdrCihtODifOrPA;

	private ToolTip HqHGtdkkDHlHZvdBLniUWPvEdRiZ;

	public MainForm()
	{
		InitializeComponent();
		SubscribeLoad((Form)this, (EventHandler)OnDeviceStatusTimerTick);
		SubscribeShown((Form)this, (EventHandler)OnAboutLabelClicked);
		SetText((Control)LKyGsfDwDYYrPeQShBLOyiDiefTEA, AppInfo.GetVersionText());
		StatusBarHelper.InitializeStatusLabel(GzsCjClqmkUvUcDupPtlUocvsLoM);
		StatusBarHelper.SetCalibrationText(AppSettings.Main.CalibrationStart, AppSettings.Main.CalibrationEnd);
		xrjKLQQuBftEdGWZGIAiDpnOidABA = new AnalogDiscoveryDevice();
		xrjKLQQuBftEdGWZGIAiDpnOidABA.DeviceConnected += OnDeviceConnected;
		xrjKLQQuBftEdGWZGIAiDpnOidABA.DeviceError += OnDeviceError;
		iIESaOTTYonsxQyGulsSyHBVaLdI = new LcrModeView();
		iIESaOTTYonsxQyGulsSyHBVaLdI.AttachDevice(xrjKLQQuBftEdGWZGIAiDpnOidABA);
		Add2(GetControls((Control)rXBeoBHFnJxcFnNdrCihtODifOrPA), (Control)iIESaOTTYonsxQyGulsSyHBVaLdI);
		SetDock((Control)iIESaOTTYonsxQyGulsSyHBVaLdI, DockStyle.Fill);
		Hide2((Control)iIESaOTTYonsxQyGulsSyHBVaLdI);
		yiErITWlEdGbbELDSMiVWOgaAskFb = new ImpedanceModeView();
		yiErITWlEdGbbELDSMiVWOgaAskFb.AttachDevice(xrjKLQQuBftEdGWZGIAiDpnOidABA);
		Add2(GetControls((Control)rXBeoBHFnJxcFnNdrCihtODifOrPA), (Control)yiErITWlEdGbbELDSMiVWOgaAskFb);
		SetDock((Control)yiErITWlEdGbbELDSMiVWOgaAskFb, DockStyle.Fill);
		Show2((Control)yiErITWlEdGbbELDSMiVWOgaAskFb);
		SubscribeFormClosed((Form)this, (FormClosedEventHandler)OnFormClosed);
	}

	private void OnAboutLabelClicked(object sender, EventArgs e)
	{
		AboutForm yDqSvGuQuYMgPWFaqerVCzKdypiKA = new AboutForm();
		try
		{
			ShowDialog2((Form)yDqSvGuQuYMgPWFaqerVCzKdypiKA, (IWin32Window)this);
		}
		finally
		{
			if (yDqSvGuQuYMgPWFaqerVCzKdypiKA != null)
			{
				DisposeObject((IDisposable)yDqSvGuQuYMgPWFaqerVCzKdypiKA);
			}
		}
	}

	private void OnDeviceError(object object_0, DeviceErrorEventArgs hSrbTokTtkkGIfgaoFRqqfSVnovz_0)
	{
		StatusBarHelper.SetStatusText(ConcatStrings("Analog Discovery Disconnected: [", hSrbTokTtkkGIfgaoFRqqfSVnovz_0.ErrorMessage, "]"));
	}

	private void OnDeviceConnected(object object_0, DeviceConnectedEventArgs yCbHKdSWOSFmxhKEkaHiVTEPGxlz_0)
	{
		StatusBarHelper.SetStatusText("Analog Discovery Connected");
		xrjKLQQuBftEdGWZGIAiDpnOidABA.EnableDefaultPowerSupplies();
		xrjKLQQuBftEdGWZGIAiDpnOidABA.ConfigureDigitalOutputs(15u);
		xrjKLQQuBftEdGWZGIAiDpnOidABA.SetDigitalOutputs(2u);
	}

	private void OnDeviceStatusTimerTick(object sender, EventArgs e)
	{
		if (xrjKLQQuBftEdGWZGIAiDpnOidABA.QGhkwnKipLaVfMopEobeEaduQuTu)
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
		if (xrjKLQQuBftEdGWZGIAiDpnOidABA != null)
		{
			xrjKLQQuBftEdGWZGIAiDpnOidABA.Dispose();
		}
	}

	private void OnLinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
	{
		Start2(Combine2(AppInfo.GetYouTubeUrl(), "Help"));
	}

	private void OnAboutButtonClicked(object sender, LinkLabelLinkClickedEventArgs e)
	{
		AboutForm yDqSvGuQuYMgPWFaqerVCzKdypiKA = new AboutForm();
		try
		{
			SetShowInTaskbar((Form)yDqSvGuQuYMgPWFaqerVCzKdypiKA, bool_0: true);
			ShowDialog2((Form)yDqSvGuQuYMgPWFaqerVCzKdypiKA, (IWin32Window)this);
		}
		finally
		{
			if (yDqSvGuQuYMgPWFaqerVCzKdypiKA != null)
			{
				DisposeObject((IDisposable)yDqSvGuQuYMgPWFaqerVCzKdypiKA);
			}
		}
	}

	private void OnSettingsLinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
	{
		SettingsForm sYfwsfXXyMrZRjhpVqZjMKmeBMGo2 = new SettingsForm();
		try
		{
			SetShowInTaskbar((Form)sYfwsfXXyMrZRjhpVqZjMKmeBMGo2, bool_0: true);
			sYfwsfXXyMrZRjhpVqZjMKmeBMGo2.UpdateView();
			ShowDialog2((Form)sYfwsfXXyMrZRjhpVqZjMKmeBMGo2, (IWin32Window)this);
		}
		finally
		{
			if (sYfwsfXXyMrZRjhpVqZjMKmeBMGo2 != null)
			{
				DisposeObject((IDisposable)sYfwsfXXyMrZRjhpVqZjMKmeBMGo2);
			}
		}
	}

	private void OnYouTubeLinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
	{
		Start2(AppInfo.GetYouTubeUrl());
	}

	private void OnModeSwitchLinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
	{
		if (VFEqDKxEhgYEcuZRJHofNfNsMSOM)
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
		SetText((Control)ICnruAfMtaLisPAPSmkehzrscWdk, "Impedance Mode");
		VFEqDKxEhgYEcuZRJHofNfNsMSOM = false;
		Hide2((Control)yiErITWlEdGbbELDSMiVWOgaAskFb);
		yiErITWlEdGbbELDSMiVWOgaAskFb.StartMeasurement();
		Show2((Control)iIESaOTTYonsxQyGulsSyHBVaLdI);
	}

	private void SwitchToLcrMode()
	{
		SetText((Control)ICnruAfMtaLisPAPSmkehzrscWdk, "LCR Mode");
		VFEqDKxEhgYEcuZRJHofNfNsMSOM = true;
		Hide2((Control)iIESaOTTYonsxQyGulsSyHBVaLdI);
		iIESaOTTYonsxQyGulsSyHBVaLdI.StartMeasurement();
		Show2((Control)yiErITWlEdGbbELDSMiVWOgaAskFb);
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
		ComponentResourceManager componentResourceManager = CreateComponentResourceManager(GetTypeFromHandle2(typeof(MainForm).TypeHandle));
		WkGtjmXTzioAcXVoHJjoDEYGkefk = CreatePanel();
		OedRwMmQhDXofqqEQHNwNEMRUVE = CreateLinkLabel();
		GzsCjClqmkUvUcDupPtlUocvsLoM = CreateLabel();
		YSAHTyLIJbbrzgWRaznuOTbidpXDb = CreatePanel();
		EmnplPtdPNmnLoDaLHcLJHTUOGpJA = CreateFlowLayoutPanel();
		pIZblxUPzWBWMWUVUUBULxdJzfDj = CreateLabel();
		LKyGsfDwDYYrPeQShBLOyiDiefTEA = CreateLabel();
		fYXCEaRIBuUnsoIuPoPiCjCYaGQaA = CreateFlowLayoutPanel();
		XKmANrePdRbvYgSlnePtxCvHZRnA = CreateLinkLabel();
		xnrIFWRwPTEhjOSpKbSUDfAsXic = CreateLabel();
		BXvXeyulTpwfQEoKoZkzOBPQjTGf = CreateLinkLabel();
		KkqzApBeMybHvaqjyuKmUJudxUzU = CreateLabel();
		eQHgtjcARVZBGDbYDPctxgGlwZCo = CreateLinkLabel();
		pXItoeUciavjUEcASVesOEizLywD = CreateLabel();
		ICnruAfMtaLisPAPSmkehzrscWdk = CreateLinkLabel();
		HqHGtdkkDHlHZvdBLniUWPvEdRiZ = CreateToolTip(IFZNpzLrrzrOgYPzIrCsfknISoCu);
		rXBeoBHFnJxcFnNdrCihtODifOrPA = CreatePanel();
		SuspendLayout2((Control)WkGtjmXTzioAcXVoHJjoDEYGkefk);
		SuspendLayout2((Control)YSAHTyLIJbbrzgWRaznuOTbidpXDb);
		SuspendLayout2((Control)EmnplPtdPNmnLoDaLHcLJHTUOGpJA);
		SuspendLayout2((Control)fYXCEaRIBuUnsoIuPoPiCjCYaGQaA);
		SuspendLayout3((Control)this);
		SetBackColor((Control)WkGtjmXTzioAcXVoHJjoDEYGkefk, Color.SteelBlue);
		SetBorderStyle(WkGtjmXTzioAcXVoHJjoDEYGkefk, BorderStyle.FixedSingle);
		Add2(GetControls((Control)WkGtjmXTzioAcXVoHJjoDEYGkefk), (Control)OedRwMmQhDXofqqEQHNwNEMRUVE);
		Add2(GetControls((Control)WkGtjmXTzioAcXVoHJjoDEYGkefk), (Control)GzsCjClqmkUvUcDupPtlUocvsLoM);
		SetDock((Control)WkGtjmXTzioAcXVoHJjoDEYGkefk, DockStyle.Bottom);
		WkGtjmXTzioAcXVoHJjoDEYGkefk.Location = new Point(0, 638);
		WkGtjmXTzioAcXVoHJjoDEYGkefk.Name = "panelStatus";
		WkGtjmXTzioAcXVoHJjoDEYGkefk.Size = new Size(1195, 28);
		WkGtjmXTzioAcXVoHJjoDEYGkefk.TabIndex = 24;
		OedRwMmQhDXofqqEQHNwNEMRUVE.ActiveLinkColor = Color.FromArgb(13, 119, 182);
		OedRwMmQhDXofqqEQHNwNEMRUVE.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
		OedRwMmQhDXofqqEQHNwNEMRUVE.AutoSize = true;
		OedRwMmQhDXofqqEQHNwNEMRUVE.DisabledLinkColor = Color.Gray;
		OedRwMmQhDXofqqEQHNwNEMRUVE.Font = new Font("Microsoft Sans Serif", 8.25f);
		OedRwMmQhDXofqqEQHNwNEMRUVE.ForeColor = Color.White;
		OedRwMmQhDXofqqEQHNwNEMRUVE.ImeMode = ImeMode.NoControl;
		OedRwMmQhDXofqqEQHNwNEMRUVE.LinkBehavior = LinkBehavior.NeverUnderline;
		OedRwMmQhDXofqqEQHNwNEMRUVE.LinkColor = Color.White;
		OedRwMmQhDXofqqEQHNwNEMRUVE.Location = new Point(1073, 5);
		OedRwMmQhDXofqqEQHNwNEMRUVE.Margin = new Padding(0);
		OedRwMmQhDXofqqEQHNwNEMRUVE.Name = "linkWeb";
		OedRwMmQhDXofqqEQHNwNEMRUVE.Size = new Size(75, 13);
		OedRwMmQhDXofqqEQHNwNEMRUVE.TabIndex = 23;
		OedRwMmQhDXofqqEQHNwNEMRUVE.TabStop = true;
		OedRwMmQhDXofqqEQHNwNEMRUVE.Text = "TheStuffMade";
		OedRwMmQhDXofqqEQHNwNEMRUVE.TextAlign = ContentAlignment.MiddleCenter;
		OedRwMmQhDXofqqEQHNwNEMRUVE.LinkClicked += OnYouTubeLinkClicked;
		GzsCjClqmkUvUcDupPtlUocvsLoM.AutoSize = true;
		GzsCjClqmkUvUcDupPtlUocvsLoM.ForeColor = Color.White;
		GzsCjClqmkUvUcDupPtlUocvsLoM.Location = new Point(5, 4);
		GzsCjClqmkUvUcDupPtlUocvsLoM.Name = "labelStatus";
		GzsCjClqmkUvUcDupPtlUocvsLoM.Size = new Size(40, 13);
		GzsCjClqmkUvUcDupPtlUocvsLoM.TabIndex = 0;
		GzsCjClqmkUvUcDupPtlUocvsLoM.Text = "Status:";
		YSAHTyLIJbbrzgWRaznuOTbidpXDb.Controls.Add(EmnplPtdPNmnLoDaLHcLJHTUOGpJA);
		YSAHTyLIJbbrzgWRaznuOTbidpXDb.Controls.Add(fYXCEaRIBuUnsoIuPoPiCjCYaGQaA);
		YSAHTyLIJbbrzgWRaznuOTbidpXDb.Dock = DockStyle.Top;
		YSAHTyLIJbbrzgWRaznuOTbidpXDb.Location = new Point(0, 0);
		YSAHTyLIJbbrzgWRaznuOTbidpXDb.Name = "panelHeader";
		YSAHTyLIJbbrzgWRaznuOTbidpXDb.Size = new Size(1195, 33);
		YSAHTyLIJbbrzgWRaznuOTbidpXDb.TabIndex = 26;
		EmnplPtdPNmnLoDaLHcLJHTUOGpJA.AutoSize = true;
		EmnplPtdPNmnLoDaLHcLJHTUOGpJA.Controls.Add(pIZblxUPzWBWMWUVUUBULxdJzfDj);
		EmnplPtdPNmnLoDaLHcLJHTUOGpJA.Controls.Add(LKyGsfDwDYYrPeQShBLOyiDiefTEA);
		EmnplPtdPNmnLoDaLHcLJHTUOGpJA.Location = new Point(3, 4);
		EmnplPtdPNmnLoDaLHcLJHTUOGpJA.Margin = new Padding(2);
		EmnplPtdPNmnLoDaLHcLJHTUOGpJA.Name = "flowLayoutPanel1";
		EmnplPtdPNmnLoDaLHcLJHTUOGpJA.Size = new Size(354, 25);
		EmnplPtdPNmnLoDaLHcLJHTUOGpJA.TabIndex = 29;
		pIZblxUPzWBWMWUVUUBULxdJzfDj.AutoSize = true;
		pIZblxUPzWBWMWUVUUBULxdJzfDj.Font = new Font("Microsoft Sans Serif", 12f);
		pIZblxUPzWBWMWUVUUBULxdJzfDj.ForeColor = Color.White;
		pIZblxUPzWBWMWUVUUBULxdJzfDj.ImeMode = ImeMode.NoControl;
		pIZblxUPzWBWMWUVUUBULxdJzfDj.Location = new Point(2, 0);
		pIZblxUPzWBWMWUVUUBULxdJzfDj.Margin = new Padding(2, 0, 2, 0);
		pIZblxUPzWBWMWUVUUBULxdJzfDj.Name = "label12";
		pIZblxUPzWBWMWUVUUBULxdJzfDj.Size = new Size(221, 20);
		pIZblxUPzWBWMWUVUUBULxdJzfDj.TabIndex = 25;
		pIZblxUPzWBWMWUVUUBULxdJzfDj.Text = "Impedance Analyzer - Version";
		LKyGsfDwDYYrPeQShBLOyiDiefTEA.AutoSize = true;
		LKyGsfDwDYYrPeQShBLOyiDiefTEA.Font = new Font("Microsoft Sans Serif", 12f);
		LKyGsfDwDYYrPeQShBLOyiDiefTEA.ForeColor = Color.White;
		LKyGsfDwDYYrPeQShBLOyiDiefTEA.ImeMode = ImeMode.NoControl;
		LKyGsfDwDYYrPeQShBLOyiDiefTEA.Location = new Point(227, 0);
		LKyGsfDwDYYrPeQShBLOyiDiefTEA.Margin = new Padding(2, 0, 2, 0);
		LKyGsfDwDYYrPeQShBLOyiDiefTEA.Name = "labelVersion";
		LKyGsfDwDYYrPeQShBLOyiDiefTEA.Size = new Size(57, 20);
		LKyGsfDwDYYrPeQShBLOyiDiefTEA.TabIndex = 26;
		LKyGsfDwDYYrPeQShBLOyiDiefTEA.Text = "1.0.0.0";
		fYXCEaRIBuUnsoIuPoPiCjCYaGQaA.Anchor = AnchorStyles.Top | AnchorStyles.Right;
		fYXCEaRIBuUnsoIuPoPiCjCYaGQaA.AutoSize = true;
		fYXCEaRIBuUnsoIuPoPiCjCYaGQaA.Controls.Add(XKmANrePdRbvYgSlnePtxCvHZRnA);
		fYXCEaRIBuUnsoIuPoPiCjCYaGQaA.Controls.Add(xnrIFWRwPTEhjOSpKbSUDfAsXic);
		fYXCEaRIBuUnsoIuPoPiCjCYaGQaA.Controls.Add(BXvXeyulTpwfQEoKoZkzOBPQjTGf);
		fYXCEaRIBuUnsoIuPoPiCjCYaGQaA.Controls.Add(KkqzApBeMybHvaqjyuKmUJudxUzU);
		fYXCEaRIBuUnsoIuPoPiCjCYaGQaA.Controls.Add(eQHgtjcARVZBGDbYDPctxgGlwZCo);
		fYXCEaRIBuUnsoIuPoPiCjCYaGQaA.Controls.Add(pXItoeUciavjUEcASVesOEizLywD);
		fYXCEaRIBuUnsoIuPoPiCjCYaGQaA.Controls.Add(ICnruAfMtaLisPAPSmkehzrscWdk);
		fYXCEaRIBuUnsoIuPoPiCjCYaGQaA.FlowDirection = FlowDirection.RightToLeft;
		fYXCEaRIBuUnsoIuPoPiCjCYaGQaA.Location = new Point(815, 4);
		fYXCEaRIBuUnsoIuPoPiCjCYaGQaA.Margin = new Padding(0);
		fYXCEaRIBuUnsoIuPoPiCjCYaGQaA.Name = "flowLayoutPanel2";
		fYXCEaRIBuUnsoIuPoPiCjCYaGQaA.Size = new Size(375, 25);
		fYXCEaRIBuUnsoIuPoPiCjCYaGQaA.TabIndex = 27;
		XKmANrePdRbvYgSlnePtxCvHZRnA.ActiveLinkColor = Color.FromArgb(13, 119, 182);
		XKmANrePdRbvYgSlnePtxCvHZRnA.Anchor = AnchorStyles.Top | AnchorStyles.Right;
		XKmANrePdRbvYgSlnePtxCvHZRnA.AutoSize = true;
		XKmANrePdRbvYgSlnePtxCvHZRnA.DisabledLinkColor = Color.Gray;
		XKmANrePdRbvYgSlnePtxCvHZRnA.Font = new Font("Microsoft Sans Serif", 12f);
		XKmANrePdRbvYgSlnePtxCvHZRnA.ForeColor = Color.White;
		XKmANrePdRbvYgSlnePtxCvHZRnA.ImeMode = ImeMode.NoControl;
		XKmANrePdRbvYgSlnePtxCvHZRnA.LinkBehavior = LinkBehavior.NeverUnderline;
		XKmANrePdRbvYgSlnePtxCvHZRnA.LinkColor = Color.White;
		XKmANrePdRbvYgSlnePtxCvHZRnA.Location = new Point(325, 0);
		XKmANrePdRbvYgSlnePtxCvHZRnA.Margin = new Padding(0);
		XKmANrePdRbvYgSlnePtxCvHZRnA.Name = "linkLabelAbout";
		XKmANrePdRbvYgSlnePtxCvHZRnA.Size = new Size(50, 20);
		XKmANrePdRbvYgSlnePtxCvHZRnA.TabIndex = 10;
		XKmANrePdRbvYgSlnePtxCvHZRnA.TabStop = true;
		XKmANrePdRbvYgSlnePtxCvHZRnA.Text = "about";
		XKmANrePdRbvYgSlnePtxCvHZRnA.LinkClicked += OnAboutButtonClicked;
		xnrIFWRwPTEhjOSpKbSUDfAsXic.Anchor = AnchorStyles.Top | AnchorStyles.Right;
		xnrIFWRwPTEhjOSpKbSUDfAsXic.AutoSize = true;
		xnrIFWRwPTEhjOSpKbSUDfAsXic.Font = new Font("Microsoft Sans Serif", 12f);
		xnrIFWRwPTEhjOSpKbSUDfAsXic.ForeColor = Color.White;
		xnrIFWRwPTEhjOSpKbSUDfAsXic.ImeMode = ImeMode.NoControl;
		xnrIFWRwPTEhjOSpKbSUDfAsXic.Location = new Point(311, 0);
		xnrIFWRwPTEhjOSpKbSUDfAsXic.Margin = new Padding(0);
		xnrIFWRwPTEhjOSpKbSUDfAsXic.Name = "label10";
		xnrIFWRwPTEhjOSpKbSUDfAsXic.Size = new Size(14, 20);
		xnrIFWRwPTEhjOSpKbSUDfAsXic.TabIndex = 15;
		xnrIFWRwPTEhjOSpKbSUDfAsXic.Text = "|";
		BXvXeyulTpwfQEoKoZkzOBPQjTGf.ActiveLinkColor = Color.FromArgb(13, 119, 182);
		BXvXeyulTpwfQEoKoZkzOBPQjTGf.Anchor = AnchorStyles.Top | AnchorStyles.Right;
		BXvXeyulTpwfQEoKoZkzOBPQjTGf.AutoSize = true;
		BXvXeyulTpwfQEoKoZkzOBPQjTGf.BackColor = Color.Transparent;
		BXvXeyulTpwfQEoKoZkzOBPQjTGf.DisabledLinkColor = Color.Gray;
		BXvXeyulTpwfQEoKoZkzOBPQjTGf.Font = new Font("Microsoft Sans Serif", 12f);
		BXvXeyulTpwfQEoKoZkzOBPQjTGf.ForeColor = Color.White;
		BXvXeyulTpwfQEoKoZkzOBPQjTGf.ImeMode = ImeMode.NoControl;
		BXvXeyulTpwfQEoKoZkzOBPQjTGf.LinkBehavior = LinkBehavior.NeverUnderline;
		BXvXeyulTpwfQEoKoZkzOBPQjTGf.LinkColor = Color.White;
		BXvXeyulTpwfQEoKoZkzOBPQjTGf.Location = new Point(272, 0);
		BXvXeyulTpwfQEoKoZkzOBPQjTGf.Margin = new Padding(0);
		BXvXeyulTpwfQEoKoZkzOBPQjTGf.Name = "linkLabelHelp";
		BXvXeyulTpwfQEoKoZkzOBPQjTGf.Size = new Size(39, 20);
		BXvXeyulTpwfQEoKoZkzOBPQjTGf.TabIndex = 18;
		BXvXeyulTpwfQEoKoZkzOBPQjTGf.TabStop = true;
		BXvXeyulTpwfQEoKoZkzOBPQjTGf.Text = "help";
		BXvXeyulTpwfQEoKoZkzOBPQjTGf.LinkClicked += OnLinkClicked;
		KkqzApBeMybHvaqjyuKmUJudxUzU.Anchor = AnchorStyles.Top | AnchorStyles.Right;
		KkqzApBeMybHvaqjyuKmUJudxUzU.AutoSize = true;
		KkqzApBeMybHvaqjyuKmUJudxUzU.Font = new Font("Microsoft Sans Serif", 12f);
		KkqzApBeMybHvaqjyuKmUJudxUzU.ForeColor = Color.White;
		KkqzApBeMybHvaqjyuKmUJudxUzU.ImeMode = ImeMode.NoControl;
		KkqzApBeMybHvaqjyuKmUJudxUzU.Location = new Point(258, 0);
		KkqzApBeMybHvaqjyuKmUJudxUzU.Margin = new Padding(0);
		KkqzApBeMybHvaqjyuKmUJudxUzU.Name = "label11";
		KkqzApBeMybHvaqjyuKmUJudxUzU.Size = new Size(14, 20);
		KkqzApBeMybHvaqjyuKmUJudxUzU.TabIndex = 19;
		KkqzApBeMybHvaqjyuKmUJudxUzU.Text = "|";
		eQHgtjcARVZBGDbYDPctxgGlwZCo.ActiveLinkColor = Color.FromArgb(13, 119, 182);
		eQHgtjcARVZBGDbYDPctxgGlwZCo.Anchor = AnchorStyles.Top | AnchorStyles.Right;
		eQHgtjcARVZBGDbYDPctxgGlwZCo.AutoSize = true;
		eQHgtjcARVZBGDbYDPctxgGlwZCo.DisabledLinkColor = Color.Gray;
		eQHgtjcARVZBGDbYDPctxgGlwZCo.Font = new Font("Microsoft Sans Serif", 12f);
		eQHgtjcARVZBGDbYDPctxgGlwZCo.ForeColor = Color.White;
		eQHgtjcARVZBGDbYDPctxgGlwZCo.ImeMode = ImeMode.NoControl;
		eQHgtjcARVZBGDbYDPctxgGlwZCo.LinkBehavior = LinkBehavior.NeverUnderline;
		eQHgtjcARVZBGDbYDPctxgGlwZCo.LinkColor = Color.White;
		eQHgtjcARVZBGDbYDPctxgGlwZCo.Location = new Point(193, 0);
		eQHgtjcARVZBGDbYDPctxgGlwZCo.Margin = new Padding(0);
		eQHgtjcARVZBGDbYDPctxgGlwZCo.Name = "linkLabelSettings";
		eQHgtjcARVZBGDbYDPctxgGlwZCo.Size = new Size(65, 20);
		eQHgtjcARVZBGDbYDPctxgGlwZCo.TabIndex = 22;
		eQHgtjcARVZBGDbYDPctxgGlwZCo.TabStop = true;
		eQHgtjcARVZBGDbYDPctxgGlwZCo.Text = "settings";
		eQHgtjcARVZBGDbYDPctxgGlwZCo.LinkClicked += OnSettingsLinkClicked;
		pXItoeUciavjUEcASVesOEizLywD.Anchor = AnchorStyles.Top | AnchorStyles.Right;
		pXItoeUciavjUEcASVesOEizLywD.AutoSize = true;
		pXItoeUciavjUEcASVesOEizLywD.Font = new Font("Microsoft Sans Serif", 12f);
		pXItoeUciavjUEcASVesOEizLywD.ForeColor = Color.White;
		pXItoeUciavjUEcASVesOEizLywD.ImeMode = ImeMode.NoControl;
		pXItoeUciavjUEcASVesOEizLywD.Location = new Point(179, 0);
		pXItoeUciavjUEcASVesOEizLywD.Margin = new Padding(0);
		pXItoeUciavjUEcASVesOEizLywD.Name = "label13";
		pXItoeUciavjUEcASVesOEizLywD.Size = new Size(14, 20);
		pXItoeUciavjUEcASVesOEizLywD.TabIndex = 23;
		pXItoeUciavjUEcASVesOEizLywD.Text = "|";
		ICnruAfMtaLisPAPSmkehzrscWdk.ActiveLinkColor = Color.FromArgb(13, 119, 182);
		ICnruAfMtaLisPAPSmkehzrscWdk.Anchor = AnchorStyles.Top | AnchorStyles.Right;
		ICnruAfMtaLisPAPSmkehzrscWdk.AutoSize = true;
		ICnruAfMtaLisPAPSmkehzrscWdk.DisabledLinkColor = Color.Gray;
		ICnruAfMtaLisPAPSmkehzrscWdk.Font = new Font("Microsoft Sans Serif", 12f);
		ICnruAfMtaLisPAPSmkehzrscWdk.ForeColor = Color.White;
		ICnruAfMtaLisPAPSmkehzrscWdk.ImeMode = ImeMode.NoControl;
		ICnruAfMtaLisPAPSmkehzrscWdk.LinkBehavior = LinkBehavior.NeverUnderline;
		ICnruAfMtaLisPAPSmkehzrscWdk.LinkColor = Color.White;
		ICnruAfMtaLisPAPSmkehzrscWdk.Location = new Point(94, 0);
		ICnruAfMtaLisPAPSmkehzrscWdk.Margin = new Padding(0);
		ICnruAfMtaLisPAPSmkehzrscWdk.Name = "linkLabelMode";
		ICnruAfMtaLisPAPSmkehzrscWdk.Size = new Size(85, 20);
		ICnruAfMtaLisPAPSmkehzrscWdk.TabIndex = 24;
		ICnruAfMtaLisPAPSmkehzrscWdk.TabStop = true;
		ICnruAfMtaLisPAPSmkehzrscWdk.Text = "LCR mode";
		ICnruAfMtaLisPAPSmkehzrscWdk.LinkClicked += OnModeSwitchLinkClicked;
		rXBeoBHFnJxcFnNdrCihtODifOrPA.Dock = DockStyle.Fill;
		rXBeoBHFnJxcFnNdrCihtODifOrPA.Location = new Point(0, 33);
		rXBeoBHFnJxcFnNdrCihtODifOrPA.Name = "panelScreen";
		rXBeoBHFnJxcFnNdrCihtODifOrPA.Size = new Size(1195, 605);
		rXBeoBHFnJxcFnNdrCihtODifOrPA.TabIndex = 29;
		base.AutoScaleMode = AutoScaleMode.None;
		BackColor = Color.SteelBlue;
		base.ClientSize = new Size(1195, 666);
		base.Controls.Add(rXBeoBHFnJxcFnNdrCihtODifOrPA);
		base.Controls.Add(YSAHTyLIJbbrzgWRaznuOTbidpXDb);
		base.Controls.Add(WkGtjmXTzioAcXVoHJjoDEYGkefk);
		base.Icon = (Icon)componentResourceManager.GetObject("$this.Icon");
		MinimumSize = new Size(1024, 600);
		base.Name = "FormImpedanceAnalyzer";
		base.SizeGripStyle = SizeGripStyle.Show;
		Text = "Impedance Analyzer by TheStuffMade";
		WkGtjmXTzioAcXVoHJjoDEYGkefk.ResumeLayout(performLayout: false);
		WkGtjmXTzioAcXVoHJjoDEYGkefk.PerformLayout();
		YSAHTyLIJbbrzgWRaznuOTbidpXDb.ResumeLayout(performLayout: false);
		YSAHTyLIJbbrzgWRaznuOTbidpXDb.PerformLayout();
		EmnplPtdPNmnLoDaLHcLJHTUOGpJA.ResumeLayout(performLayout: false);
		EmnplPtdPNmnLoDaLHcLJHTUOGpJA.PerformLayout();
		fYXCEaRIBuUnsoIuPoPiCjCYaGQaA.ResumeLayout(performLayout: false);
		fYXCEaRIBuUnsoIuPoPiCjCYaGQaA.PerformLayout();
		ResumeLayout(performLayout: false);
	}

	internal static void SubscribeLoad(Form form_0, EventHandler eventHandler_0)
	{
		form_0.Load += eventHandler_0;
	}

	internal static void SubscribeShown(Form form_0, EventHandler eventHandler_0)
	{
		form_0.Shown += eventHandler_0;
	}

	internal static void SetText(Control control_0, string string_0)
	{
		control_0.Text = string_0;
	}

	internal static Control.ControlCollection GetControls(Control control_0)
	{
		return control_0.Controls;
	}

	internal static void Add2(Control.ControlCollection controlCollection_0, Control control_0)
	{
		controlCollection_0.Add(control_0);
	}

	internal static void SetDock(Control control_0, DockStyle dockStyle_0)
	{
		control_0.Dock = dockStyle_0;
	}

	internal static void Hide2(Control control_0)
	{
		control_0.Hide();
	}

	internal static void Show2(Control control_0)
	{
		control_0.Show();
	}

	internal static void SubscribeFormClosed(Form form_0, FormClosedEventHandler formClosedEventHandler_0)
	{
		form_0.FormClosed += formClosedEventHandler_0;
	}

	internal static DialogResult ShowDialog2(Form form_0, IWin32Window iwin32Window_0)
	{
		return form_0.ShowDialog(iwin32Window_0);
	}

	internal static void DisposeObject(IDisposable idisposable_0)
	{
		idisposable_0.Dispose();
	}

	internal static string ConcatStrings(string string_0, string string_1, string string_2)
	{
		return string_0 + string_1 + string_2;
	}

	internal static string Combine2(string string_0, string string_1)
	{
		return Path.Combine(string_0, string_1);
	}

	internal static Process Start2(string string_0)
	{
		return Process.Start(string_0);
	}

	internal static void SetShowInTaskbar(Form form_0, bool bool_0)
	{
		form_0.ShowInTaskbar = bool_0;
	}

	internal static Container CreateContainer()
	{
		return new Container();
	}

	internal static Type GetTypeFromHandle2(RuntimeTypeHandle runtimeTypeHandle_0)
	{
		return Type.GetTypeFromHandle(runtimeTypeHandle_0);
	}

	internal static ComponentResourceManager CreateComponentResourceManager(Type type_0)
	{
		return new ComponentResourceManager(type_0);
	}

	internal static Panel CreatePanel()
	{
		return new Panel();
	}

	internal static LinkLabel CreateLinkLabel()
	{
		return new LinkLabel();
	}

	internal static Label CreateLabel()
	{
		return new Label();
	}

	internal static FlowLayoutPanel CreateFlowLayoutPanel()
	{
		return new FlowLayoutPanel();
	}

	internal static ToolTip CreateToolTip(IContainer icontainer_0)
	{
		return new ToolTip(icontainer_0);
	}

	internal static void SuspendLayout2(Control control_0)
	{
		control_0.SuspendLayout();
	}

	internal static void SuspendLayout3(Control control_0)
	{
		control_0.SuspendLayout();
	}

	internal static void SetBackColor(Control control_0, Color color_0)
	{
		control_0.BackColor = color_0;
	}

	internal static void SetBorderStyle(Panel panel_0, BorderStyle borderStyle_0)
	{
		panel_0.BorderStyle = borderStyle_0;
	}
}
