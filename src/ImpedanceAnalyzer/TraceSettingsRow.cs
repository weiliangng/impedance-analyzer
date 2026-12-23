using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Windows.Forms;

public class TraceSettingsRow : UserControl
{
	private ChartSetting udSuJHUADaGVxfXxVNEOKvhyxbBP;

	private bool oFevUQrxqIhcsPDbxYPFuxCVNocI;

	[CompilerGenerated]
	private EventHandler m_goLDGhRGhJIhCEMxTxoHBghxxhTt;

	[CompilerGenerated]
	private string VViLACSSqydujbkOkKgYBSOHiiwtb;

	[CompilerGenerated]
	private int KdJQuhFtWlZfxTblYLOdNmMhuUfF;

	private IContainer IFZNpzLrrzrOgYPzIrCsfknISoCu;

	private Label zNApSNfRBzJELMOFIDRrffKnyCcD;

	private Label ZzUCNUjLfqLAMIdXYuqSuedrAsgH;

	private Label FOdcmyhapMIGhIDQCoxfvGOSefEZA;

	private PictureBox ccwNdEAUNYDqGbPJfijiBtAlpoJU;

	private ComboBox spdAfnsdmNDFEGDxckxHjTMeeqgsA;

	private ComboBox RIkcagckyFcSrAqQGiNxooSxeyiV;

	private CheckBox DVHsLcahERuLGNlTOYGjqCKYklKJ;

	private ComboBox LLGwUjRTfwdUZnnFcrMMABRQfJzt;

	private ComboBox MXODfLIeXMxbTdeODWjUfZwAzsuv;

	private NumericUpDown qVdNKnNwiSnpVRvjRMInNORAKxEh;

	private Label zdaoGmBhADZACWGHJijFyUBjhbhA;

	private Label iDKpVCBuheSuSlBKIvOJxrtoaxLJ;

	private Label TLVrTGLwslMAIlvsRqFyYSmKwRrV;

	private Label FcrAKWEfsCkLwgKqgpdPPnGJqXVHB;

	private Label kMUdLnGGLnwcOSuPjsHOrBeTeyDbA;

	private CheckBox YFAvuVikjEUFzRBzeAbgnjcGytRQ;

	private Label vOXUgIvImKibVIbDhcNJbSoiDpab;

	private ToolTip HqHGtdkkDHlHZvdBLniUWPvEdRiZ;

	public static int XFgLAHOJbBCnBjAnHzItwLYqtzed => (int)(512.0 * AppInfo.GetDpiScale());

	public static int dIhiwGftHvfHLZjlamNBXCZXhqom => (int)(180.0 * AppInfo.GetDpiScale());

	public bool YSwBKlBHhhUFUVCIdjbCILTCAWMZb => DVHsLcahERuLGNlTOYGjqCKYklKJ.Checked;

	public string Identity
	{
		[CompilerGenerated]
		get
		{
			return VViLACSSqydujbkOkKgYBSOHiiwtb;
		}
		[CompilerGenerated]
		set
		{
			VViLACSSqydujbkOkKgYBSOHiiwtb = value;
		}
	}

	public int GroupId
	{
		[CompilerGenerated]
		get
		{
			return KdJQuhFtWlZfxTblYLOdNmMhuUfF;
		}
		[CompilerGenerated]
		set
		{
			KdJQuhFtWlZfxTblYLOdNmMhuUfF = value;
		}
	}

	public event EventHandler goLDGhRGhJIhCEMxTxoHBghxxhTt
	{
		[CompilerGenerated]
		add
		{
			EventHandler eventHandler = this.m_goLDGhRGhJIhCEMxTxoHBghxxhTt;
			EventHandler eventHandler2;
			do
			{
				eventHandler2 = eventHandler;
				EventHandler value2 = (EventHandler)Delegate.Combine(((Delegate)eventHandler2), ((Delegate)value));
				eventHandler = Interlocked.CompareExchange(ref this.m_goLDGhRGhJIhCEMxTxoHBghxxhTt, value2, eventHandler2);
			}
			while ((object)eventHandler != eventHandler2);
		}
		[CompilerGenerated]
		remove
		{
			EventHandler eventHandler = this.m_goLDGhRGhJIhCEMxTxoHBghxxhTt;
			EventHandler eventHandler2;
			do
			{
				eventHandler2 = eventHandler;
				EventHandler value2 = (EventHandler)Delegate.Remove(((Delegate)eventHandler2), ((Delegate)value));
				eventHandler = Interlocked.CompareExchange(ref this.m_goLDGhRGhJIhCEMxTxoHBghxxhTt, value2, eventHandler2);
			}
			while ((object)eventHandler != eventHandler2);
		}
	}

	public TraceSettingsRow()
	{
		InitializeComponent();
		ComboBox.ObjectCollection objectCollection_ = spdAfnsdmNDFEGDxckxHjTMeeqgsA.Items;
		object[] object_ = CreateScaleOptions();
		objectCollection_.AddRange(object_);
		((ListControl)spdAfnsdmNDFEGDxckxHjTMeeqgsA).SelectedIndex = 0;
		ComboBox.ObjectCollection objectCollection_2 = RIkcagckyFcSrAqQGiNxooSxeyiV.Items;
		object_ = CreateScaleOptions();
		objectCollection_2.AddRange(object_);
		((ListControl)RIkcagckyFcSrAqQGiNxooSxeyiV).SelectedIndex = 0;
		LLGwUjRTfwdUZnnFcrMMABRQfJzt.Items.Add(((object)"Log"));
		LLGwUjRTfwdUZnnFcrMMABRQfJzt.Items.Add(((object)"Lin"));
		((ListControl)LLGwUjRTfwdUZnnFcrMMABRQfJzt).SelectedIndex = 0;
		MXODfLIeXMxbTdeODWjUfZwAzsuv.Items.Add(((object)"None"));
		MXODfLIeXMxbTdeODWjUfZwAzsuv.Items.Add(((object)"Left"));
		MXODfLIeXMxbTdeODWjUfZwAzsuv.Items.Add(((object)"Right"));
		((ListControl)MXODfLIeXMxbTdeODWjUfZwAzsuv).SelectedIndex = 0;
		qVdNKnNwiSnpVRvjRMInNORAKxEh.Value = 2m;
		ZzUCNUjLfqLAMIdXYuqSuedrAsgH.Text = string.Empty;
		FOdcmyhapMIGhIDQCoxfvGOSefEZA.Text = string.Empty;
		DVHsLcahERuLGNlTOYGjqCKYklKJ.CheckedChanged += OnEnabledChanged;
		MXODfLIeXMxbTdeODWjUfZwAzsuv.SelectedValueChanged += OnAxisSideChanged;
		LLGwUjRTfwdUZnnFcrMMABRQfJzt.SelectedValueChanged += OnLinLogChanged;
		qVdNKnNwiSnpVRvjRMInNORAKxEh.ValueChanged += OnLineWidthChanged;
		RIkcagckyFcSrAqQGiNxooSxeyiV.SelectedValueChanged += OnMinScaleChanged;
		spdAfnsdmNDFEGDxckxHjTMeeqgsA.SelectedValueChanged += OnMaxScaleChanged;
		YFAvuVikjEUFzRBzeAbgnjcGytRQ.CheckedChanged += OnPlotNegativeChanged;
	}

	private void OnPlotNegativeChanged(object sender, EventArgs e)
	{
		udSuJHUADaGVxfXxVNEOKvhyxbBP.PlotNegative = YFAvuVikjEUFzRBzeAbgnjcGytRQ.Checked;
		NotifySettingsChanged();
	}

	private void OnMaxScaleChanged(object sender, EventArgs e)
	{
		if (!oFevUQrxqIhcsPDbxYPFuxCVNocI)
		{
			if (((ListControl)RIkcagckyFcSrAqQGiNxooSxeyiV).SelectedIndex > 0 && ((UnitOption)RIkcagckyFcSrAqQGiNxooSxeyiV.SelectedItem).GQoBAKAlGtmXHlVWDfuCMdfPDJgyA <= ((UnitOption)spdAfnsdmNDFEGDxckxHjTMeeqgsA.SelectedItem).GQoBAKAlGtmXHlVWDfuCMdfPDJgyA)
			{
				oFevUQrxqIhcsPDbxYPFuxCVNocI = true;
				udSuJHUADaGVxfXxVNEOKvhyxbBP.MaxScaleIndex = 0;
				((ListControl)RIkcagckyFcSrAqQGiNxooSxeyiV).SelectedIndex = 0;
				oFevUQrxqIhcsPDbxYPFuxCVNocI = false;
			}
			udSuJHUADaGVxfXxVNEOKvhyxbBP.MinScaleIndex = ((ListControl)spdAfnsdmNDFEGDxckxHjTMeeqgsA).SelectedIndex;
			NotifySettingsChanged();
		}
	}

	private void OnMinScaleChanged(object sender, EventArgs e)
	{
		if (!oFevUQrxqIhcsPDbxYPFuxCVNocI)
		{
			if (((ListControl)spdAfnsdmNDFEGDxckxHjTMeeqgsA).SelectedIndex > 0 && ((UnitOption)RIkcagckyFcSrAqQGiNxooSxeyiV.SelectedItem).GQoBAKAlGtmXHlVWDfuCMdfPDJgyA <= ((UnitOption)spdAfnsdmNDFEGDxckxHjTMeeqgsA.SelectedItem).GQoBAKAlGtmXHlVWDfuCMdfPDJgyA)
			{
				oFevUQrxqIhcsPDbxYPFuxCVNocI = true;
				udSuJHUADaGVxfXxVNEOKvhyxbBP.MinScaleIndex = 0;
				((ListControl)spdAfnsdmNDFEGDxckxHjTMeeqgsA).SelectedIndex = 0;
				oFevUQrxqIhcsPDbxYPFuxCVNocI = false;
			}
			udSuJHUADaGVxfXxVNEOKvhyxbBP.MaxScaleIndex = ((ListControl)RIkcagckyFcSrAqQGiNxooSxeyiV).SelectedIndex;
			NotifySettingsChanged();
		}
	}

	private void OnLineWidthChanged(object sender, EventArgs e)
	{
		udSuJHUADaGVxfXxVNEOKvhyxbBP.Width = (int)qVdNKnNwiSnpVRvjRMInNORAKxEh.Value;
		NotifySettingsChanged();
	}

	private void OnLinLogChanged(object sender, EventArgs e)
	{
		udSuJHUADaGVxfXxVNEOKvhyxbBP.LinLogIndex = ((ListControl)LLGwUjRTfwdUZnnFcrMMABRQfJzt).SelectedIndex;
		NotifySettingsChanged();
	}

	private void OnAxisSideChanged(object sender, EventArgs e)
	{
		udSuJHUADaGVxfXxVNEOKvhyxbBP.LeftRightIndex = ((ListControl)MXODfLIeXMxbTdeODWjUfZwAzsuv).SelectedIndex;
		NotifySettingsChanged();
	}

	public TraceData CreateTraceData()
	{
		return new TraceData(Identity)
		{
			VIMGsxJaxmiYrOECwkmsKuqOUPCNA = ((UnitOption)RIkcagckyFcSrAqQGiNxooSxeyiV.SelectedItem).GQoBAKAlGtmXHlVWDfuCMdfPDJgyA,
			kBeAeRaHNkQJUvelIFGgMmZpEnGZA = ((UnitOption)spdAfnsdmNDFEGDxckxHjTMeeqgsA.SelectedItem).GQoBAKAlGtmXHlVWDfuCMdfPDJgyA,
			XcqDZKxmAkdNoMhfkynzzCAyhBNS = ((RIkcagckyFcSrAqQGiNxooSxeyiV.SelectedItem.ToString() == "Auto") ? true : false),
			RhRPxOLXDFrKVZcWmCKAFfyiDUEj = ((spdAfnsdmNDFEGDxckxHjTMeeqgsA.SelectedItem.ToString() == "Auto") ? true : false),
			jgdyTARGfeKRHBWTYKTNLVaVGpHe = ((Control)ccwNdEAUNYDqGbPJfijiBtAlpoJU).BackColor,
			WYUfIIflsNTPfeqLGruxRLTwJGmJA = (float)qVdNKnNwiSnpVRvjRMInNORAKxEh.Value,
			rjudKDEQZJIFVZLCJeSLCGEZtfTXA = ((MXODfLIeXMxbTdeODWjUfZwAzsuv.SelectedItem.ToString() == "Left") ? true : false),
			vYSpljPVnJUfFyOwacvsjLbgYsQd = ((LLGwUjRTfwdUZnnFcrMMABRQfJzt.SelectedItem.ToString() == "Log") ? true : false),
			lRlLaQmxQKZPSlOJFmopQcbfOblh = !(MXODfLIeXMxbTdeODWjUfZwAzsuv.SelectedItem.ToString() == "None"),
			PlotNegative = YFAvuVikjEUFzRBzeAbgnjcGytRQ.Checked
		};
	}

	private void OnEnabledChanged(object sender, EventArgs e)
	{
		udSuJHUADaGVxfXxVNEOKvhyxbBP.Enabled = DVHsLcahERuLGNlTOYGjqCKYklKJ.Checked;
		NotifySettingsChanged();
	}

	private void NotifySettingsChanged()
	{
		if (this.m_goLDGhRGhJIhCEMxTxoHBghxxhTt != null)
		{
			this.m_goLDGhRGhJIhCEMxTxoHBghxxhTt(this, EventArgs.Empty);
		}
	}

	public ChartSetting GetChartSetting()
	{
		return udSuJHUADaGVxfXxVNEOKvhyxbBP;
	}

	public void UpdateView(ChartSetting qfXMrWoookIQhOQpopYlASCBtTYQ_0)
	{
		udSuJHUADaGVxfXxVNEOKvhyxbBP = qfXMrWoookIQhOQpopYlASCBtTYQ_0;
		Identity = qfXMrWoookIQhOQpopYlASCBtTYQ_0.Identity;
		GroupId = qfXMrWoookIQhOQpopYlASCBtTYQ_0.GroupId;
		DVHsLcahERuLGNlTOYGjqCKYklKJ.Checked = qfXMrWoookIQhOQpopYlASCBtTYQ_0.Enabled;
		((Control)ccwNdEAUNYDqGbPJfijiBtAlpoJU).BackColor = qfXMrWoookIQhOQpopYlASCBtTYQ_0.Color;
		((ListControl)MXODfLIeXMxbTdeODWjUfZwAzsuv).SelectedIndex = qfXMrWoookIQhOQpopYlASCBtTYQ_0.LeftRightIndex;
		((ListControl)LLGwUjRTfwdUZnnFcrMMABRQfJzt).SelectedIndex = qfXMrWoookIQhOQpopYlASCBtTYQ_0.LinLogIndex;
		((ListControl)RIkcagckyFcSrAqQGiNxooSxeyiV).SelectedIndex = qfXMrWoookIQhOQpopYlASCBtTYQ_0.MaxScaleIndex;
		((ListControl)spdAfnsdmNDFEGDxckxHjTMeeqgsA).SelectedIndex = qfXMrWoookIQhOQpopYlASCBtTYQ_0.MinScaleIndex;
		qVdNKnNwiSnpVRvjRMInNORAKxEh.Value = ((decimal)qfXMrWoookIQhOQpopYlASCBtTYQ_0.Width);
		YFAvuVikjEUFzRBzeAbgnjcGytRQ.Checked = qfXMrWoookIQhOQpopYlASCBtTYQ_0.PlotNegative;
		((Control)zNApSNfRBzJELMOFIDRrffKnyCcD).Text = qfXMrWoookIQhOQpopYlASCBtTYQ_0.ShortCode;
		if (string.IsNullOrEmpty(((Control)ZzUCNUjLfqLAMIdXYuqSuedrAsgH).Text))
		{
			((Control)ZzUCNUjLfqLAMIdXYuqSuedrAsgH).Text = "0.000";
			((Control)FOdcmyhapMIGhIDQCoxfvGOSefEZA).Text = string.Empty;
		}
		UpdateControlVisibility();
	}

	public void UpdateView(DataItem aaSxhnEtShaKErJkhuzEQsgTyVOe_0)
	{
		Identity = aaSxhnEtShaKErJkhuzEQsgTyVOe_0.Identity;
		GroupId = aaSxhnEtShaKErJkhuzEQsgTyVOe_0.aWOoYqNDDpgZyuVOKhqPhiUvLvOJ;
		udSuJHUADaGVxfXxVNEOKvhyxbBP = AppSettings.Charts.FindByIdentity(Identity);
		if (udSuJHUADaGVxfXxVNEOKvhyxbBP == null)
		{
			udSuJHUADaGVxfXxVNEOKvhyxbBP = new ChartSetting(Identity);
			udSuJHUADaGVxfXxVNEOKvhyxbBP.GroupId = GroupId;
			udSuJHUADaGVxfXxVNEOKvhyxbBP.ShortCode = aaSxhnEtShaKErJkhuzEQsgTyVOe_0.ShortCode;
			AppSettings.Charts.Add(udSuJHUADaGVxfXxVNEOKvhyxbBP);
		}
		((Control)zNApSNfRBzJELMOFIDRrffKnyCcD).Text = aaSxhnEtShaKErJkhuzEQsgTyVOe_0.ShortCode;
		((Control)ZzUCNUjLfqLAMIdXYuqSuedrAsgH).Text = UnitFormatter.FormatValue(out var string_, aaSxhnEtShaKErJkhuzEQsgTyVOe_0.GQoBAKAlGtmXHlVWDfuCMdfPDJgyA, 3, 8, bool_0: true, aaSxhnEtShaKErJkhuzEQsgTyVOe_0.fDrnHoXTAVTDkuBPUnDDbXoVDnOS, bool_1: true);
		((Control)FOdcmyhapMIGhIDQCoxfvGOSefEZA).Text = string_;
		UpdateControlVisibility();
	}

	private void UpdateControlVisibility()
	{
		if ((Identity == "Frequency"))
		{
			((Control)DVHsLcahERuLGNlTOYGjqCKYklKJ).Visible = false;
			((Control)ccwNdEAUNYDqGbPJfijiBtAlpoJU).Visible = false;
			((Control)MXODfLIeXMxbTdeODWjUfZwAzsuv).Visible = false;
			((Control)LLGwUjRTfwdUZnnFcrMMABRQfJzt).Visible = false;
			((Control)RIkcagckyFcSrAqQGiNxooSxeyiV).Visible = false;
			((Control)spdAfnsdmNDFEGDxckxHjTMeeqgsA).Visible = false;
			((Control)qVdNKnNwiSnpVRvjRMInNORAKxEh).Visible = false;
			((Control)FcrAKWEfsCkLwgKqgpdPPnGJqXVHB).Visible = true;
			((Control)iDKpVCBuheSuSlBKIvOJxrtoaxLJ).Visible = true;
			((Control)zdaoGmBhADZACWGHJijFyUBjhbhA).Visible = true;
			((Control)TLVrTGLwslMAIlvsRqFyYSmKwRrV).Visible = true;
			((Control)kMUdLnGGLnwcOSuPjsHOrBeTeyDbA).Visible = true;
			((Control)vOXUgIvImKibVIbDhcNJbSoiDpab).Visible = true;
		}
	}

	private UnitOption[] CreateScaleOptions()
	{
		List<UnitOption> list = new List<UnitOption>();
		list.Add(new UnitOption("Auto", -1.0));
		for (double num = 10000000.0; num > 1E-12; num /= 10.0)
		{
			list.Add(new UnitOption(UnitFormatter.FormatValue(num * 5.0, 0, 0, bool_0: false, string.Empty, bool_1: true), num * 5.0));
			list.Add(new UnitOption(UnitFormatter.FormatValue(num * 2.0, 0, 0, bool_0: false, string.Empty, bool_1: true), num * 2.0));
			list.Add(new UnitOption(UnitFormatter.FormatValue(num, 0, 0, bool_0: false, string.Empty, bool_1: true), num));
		}
		return list.ToArray();
	}

	private void OnColorClick(object sender, EventArgs e)
	{
		ColorDialog colorDialog = new ColorDialog();
		try
		{
			colorDialog.Color = ((Control)ccwNdEAUNYDqGbPJfijiBtAlpoJU).BackColor;
			if (((CommonDialog)colorDialog).ShowDialog() == DialogResult.OK)
			{
				((Control)ccwNdEAUNYDqGbPJfijiBtAlpoJU).BackColor = colorDialog.Color;
				udSuJHUADaGVxfXxVNEOKvhyxbBP.Color = colorDialog.Color;
				NotifySettingsChanged();
			}
		}
		finally
		{
			if (colorDialog != null)
			{
				((IDisposable)colorDialog).Dispose();
			}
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
		zNApSNfRBzJELMOFIDRrffKnyCcD = new Label();
		ZzUCNUjLfqLAMIdXYuqSuedrAsgH = new Label();
		FOdcmyhapMIGhIDQCoxfvGOSefEZA = new Label();
		ccwNdEAUNYDqGbPJfijiBtAlpoJU = new PictureBox();
		spdAfnsdmNDFEGDxckxHjTMeeqgsA = new ComboBox();
		RIkcagckyFcSrAqQGiNxooSxeyiV = new ComboBox();
		DVHsLcahERuLGNlTOYGjqCKYklKJ = new CheckBox();
		LLGwUjRTfwdUZnnFcrMMABRQfJzt = new ComboBox();
		MXODfLIeXMxbTdeODWjUfZwAzsuv = new ComboBox();
		qVdNKnNwiSnpVRvjRMInNORAKxEh = new NumericUpDown();
		zdaoGmBhADZACWGHJijFyUBjhbhA = new Label();
		iDKpVCBuheSuSlBKIvOJxrtoaxLJ = new Label();
		TLVrTGLwslMAIlvsRqFyYSmKwRrV = new Label();
		FcrAKWEfsCkLwgKqgpdPPnGJqXVHB = new Label();
		kMUdLnGGLnwcOSuPjsHOrBeTeyDbA = new Label();
		YFAvuVikjEUFzRBzeAbgnjcGytRQ = new CheckBox();
		vOXUgIvImKibVIbDhcNJbSoiDpab = new Label();
		HqHGtdkkDHlHZvdBLniUWPvEdRiZ = new ToolTip(IFZNpzLrrzrOgYPzIrCsfknISoCu);
		((ISupportInitialize)ccwNdEAUNYDqGbPJfijiBtAlpoJU).BeginInit();
		((ISupportInitialize)qVdNKnNwiSnpVRvjRMInNORAKxEh).BeginInit();
		((Control)this).SuspendLayout();
		zNApSNfRBzJELMOFIDRrffKnyCcD.Location = new Point(13, 3);
		zNApSNfRBzJELMOFIDRrffKnyCcD.Name = "labelDesc";
		zNApSNfRBzJELMOFIDRrffKnyCcD.Size = new Size(49, 23);
		zNApSNfRBzJELMOFIDRrffKnyCcD.TabIndex = 0;
		zNApSNfRBzJELMOFIDRrffKnyCcD.Text = "Value:";
		ZzUCNUjLfqLAMIdXYuqSuedrAsgH.Font = new Font("Consolas", 7.8f, FontStyle.Regular, GraphicsUnit.Point, 0);
		ZzUCNUjLfqLAMIdXYuqSuedrAsgH.Location = new Point(56, 4);
		ZzUCNUjLfqLAMIdXYuqSuedrAsgH.Name = "labelValue";
		ZzUCNUjLfqLAMIdXYuqSuedrAsgH.Size = new Size(79, 23);
		ZzUCNUjLfqLAMIdXYuqSuedrAsgH.TabIndex = 1;
		ZzUCNUjLfqLAMIdXYuqSuedrAsgH.Text = "-000.000";
		ZzUCNUjLfqLAMIdXYuqSuedrAsgH.TextAlign = ContentAlignment.TopRight;
		FOdcmyhapMIGhIDQCoxfvGOSefEZA.Location = new Point(131, 4);
		FOdcmyhapMIGhIDQCoxfvGOSefEZA.Name = "labelUnit";
		FOdcmyhapMIGhIDQCoxfvGOSefEZA.Size = new Size(43, 23);
		FOdcmyhapMIGhIDQCoxfvGOSefEZA.TabIndex = 2;
		FOdcmyhapMIGhIDQCoxfvGOSefEZA.Text = "Unit";
		ccwNdEAUNYDqGbPJfijiBtAlpoJU.BackColor = Color.Maroon;
		ccwNdEAUNYDqGbPJfijiBtAlpoJU.Location = new Point(201, 5);
		ccwNdEAUNYDqGbPJfijiBtAlpoJU.Name = "pictureBoxColor";
		ccwNdEAUNYDqGbPJfijiBtAlpoJU.Size = new Size(16, 16);
		ccwNdEAUNYDqGbPJfijiBtAlpoJU.TabIndex = 3;
		ccwNdEAUNYDqGbPJfijiBtAlpoJU.TabStop = false;
		HqHGtdkkDHlHZvdBLniUWPvEdRiZ.SetToolTip(ccwNdEAUNYDqGbPJfijiBtAlpoJU, "Trace Color");
		ccwNdEAUNYDqGbPJfijiBtAlpoJU.Click += OnColorClick;
		spdAfnsdmNDFEGDxckxHjTMeeqgsA.DropDownStyle = ComboBoxStyle.DropDownList;
		spdAfnsdmNDFEGDxckxHjTMeeqgsA.FlatStyle = FlatStyle.Flat;
		spdAfnsdmNDFEGDxckxHjTMeeqgsA.FormattingEnabled = true;
		spdAfnsdmNDFEGDxckxHjTMeeqgsA.Location = new Point(226, 1);
		spdAfnsdmNDFEGDxckxHjTMeeqgsA.Name = "comboBoxMin";
		spdAfnsdmNDFEGDxckxHjTMeeqgsA.Size = new Size(88, 24);
		spdAfnsdmNDFEGDxckxHjTMeeqgsA.TabIndex = 4;
		HqHGtdkkDHlHZvdBLniUWPvEdRiZ.SetToolTip(spdAfnsdmNDFEGDxckxHjTMeeqgsA, "Minimum Scale");
		RIkcagckyFcSrAqQGiNxooSxeyiV.DropDownStyle = ComboBoxStyle.DropDownList;
		RIkcagckyFcSrAqQGiNxooSxeyiV.FlatStyle = FlatStyle.Flat;
		RIkcagckyFcSrAqQGiNxooSxeyiV.FormattingEnabled = true;
		RIkcagckyFcSrAqQGiNxooSxeyiV.Location = new Point(320, 1);
		RIkcagckyFcSrAqQGiNxooSxeyiV.Name = "comboBoxMax";
		RIkcagckyFcSrAqQGiNxooSxeyiV.Size = new Size(88, 24);
		RIkcagckyFcSrAqQGiNxooSxeyiV.TabIndex = 5;
		HqHGtdkkDHlHZvdBLniUWPvEdRiZ.SetToolTip(RIkcagckyFcSrAqQGiNxooSxeyiV, "Maximum Scale");
		DVHsLcahERuLGNlTOYGjqCKYklKJ.FlatStyle = FlatStyle.Flat;
		DVHsLcahERuLGNlTOYGjqCKYklKJ.Location = new Point(178, 2);
		DVHsLcahERuLGNlTOYGjqCKYklKJ.Name = "checkBoxShow";
		DVHsLcahERuLGNlTOYGjqCKYklKJ.Size = new Size(21, 24);
		DVHsLcahERuLGNlTOYGjqCKYklKJ.TabIndex = 6;
		HqHGtdkkDHlHZvdBLniUWPvEdRiZ.SetToolTip(DVHsLcahERuLGNlTOYGjqCKYklKJ, "Plot trace.");
		DVHsLcahERuLGNlTOYGjqCKYklKJ.UseVisualStyleBackColor = true;
		LLGwUjRTfwdUZnnFcrMMABRQfJzt.DropDownStyle = ComboBoxStyle.DropDownList;
		LLGwUjRTfwdUZnnFcrMMABRQfJzt.FlatStyle = FlatStyle.Flat;
		LLGwUjRTfwdUZnnFcrMMABRQfJzt.FormattingEnabled = true;
		LLGwUjRTfwdUZnnFcrMMABRQfJzt.Location = new Point(414, 1);
		LLGwUjRTfwdUZnnFcrMMABRQfJzt.Name = "comboBoxLogLin";
		LLGwUjRTfwdUZnnFcrMMABRQfJzt.Size = new Size(66, 24);
		LLGwUjRTfwdUZnnFcrMMABRQfJzt.TabIndex = 7;
		HqHGtdkkDHlHZvdBLniUWPvEdRiZ.SetToolTip(LLGwUjRTfwdUZnnFcrMMABRQfJzt, "Linear or Logarithmic scale");
		MXODfLIeXMxbTdeODWjUfZwAzsuv.DropDownStyle = ComboBoxStyle.DropDownList;
		MXODfLIeXMxbTdeODWjUfZwAzsuv.FlatStyle = FlatStyle.Flat;
		MXODfLIeXMxbTdeODWjUfZwAzsuv.FormattingEnabled = true;
		MXODfLIeXMxbTdeODWjUfZwAzsuv.Location = new Point(486, 1);
		MXODfLIeXMxbTdeODWjUfZwAzsuv.Name = "comboBoxLeftRight";
		MXODfLIeXMxbTdeODWjUfZwAzsuv.Size = new Size(66, 24);
		MXODfLIeXMxbTdeODWjUfZwAzsuv.TabIndex = 8;
		HqHGtdkkDHlHZvdBLniUWPvEdRiZ.SetToolTip(MXODfLIeXMxbTdeODWjUfZwAzsuv, "None: Value indicators on right side, no horizontal lines.\r\nLeft: Value indicator on left, plot horizontal lines.\r\nRight Value indicator on right, plot horizontal lines.");
		qVdNKnNwiSnpVRvjRMInNORAKxEh.BorderStyle = BorderStyle.FixedSingle;
		qVdNKnNwiSnpVRvjRMInNORAKxEh.Location = new Point(558, 2);
		qVdNKnNwiSnpVRvjRMInNORAKxEh.Maximum = new decimal(new int[4] { 9, 0, 0, 0 });
		qVdNKnNwiSnpVRvjRMInNORAKxEh.Minimum = new decimal(new int[4] { 1, 0, 0, 0 });
		qVdNKnNwiSnpVRvjRMInNORAKxEh.Name = "numericUpDownWidth";
		qVdNKnNwiSnpVRvjRMInNORAKxEh.Size = new Size(35, 22);
		qVdNKnNwiSnpVRvjRMInNORAKxEh.TabIndex = 9;
		HqHGtdkkDHlHZvdBLniUWPvEdRiZ.SetToolTip(qVdNKnNwiSnpVRvjRMInNORAKxEh, "Trace width.");
		qVdNKnNwiSnpVRvjRMInNORAKxEh.Value = new decimal(new int[4] { 1, 0, 0, 0 });
		zdaoGmBhADZACWGHJijFyUBjhbhA.AutoSize = true;
		zdaoGmBhADZACWGHJijFyUBjhbhA.Location = new Point(234, 4);
		zdaoGmBhADZACWGHJijFyUBjhbhA.Name = "labelMin";
		zdaoGmBhADZACWGHJijFyUBjhbhA.Size = new Size(34, 17);
		zdaoGmBhADZACWGHJijFyUBjhbhA.TabIndex = 10;
		zdaoGmBhADZACWGHJijFyUBjhbhA.Text = "Min:";
		HqHGtdkkDHlHZvdBLniUWPvEdRiZ.SetToolTip(zdaoGmBhADZACWGHJijFyUBjhbhA, "Minimum Scale.");
		zdaoGmBhADZACWGHJijFyUBjhbhA.Visible = false;
		iDKpVCBuheSuSlBKIvOJxrtoaxLJ.AutoSize = true;
		iDKpVCBuheSuSlBKIvOJxrtoaxLJ.Location = new Point(328, 4);
		iDKpVCBuheSuSlBKIvOJxrtoaxLJ.Name = "labelMax";
		iDKpVCBuheSuSlBKIvOJxrtoaxLJ.Size = new Size(37, 17);
		iDKpVCBuheSuSlBKIvOJxrtoaxLJ.TabIndex = 11;
		iDKpVCBuheSuSlBKIvOJxrtoaxLJ.Text = "Max:";
		HqHGtdkkDHlHZvdBLniUWPvEdRiZ.SetToolTip(iDKpVCBuheSuSlBKIvOJxrtoaxLJ, "Maximum Scale.");
		iDKpVCBuheSuSlBKIvOJxrtoaxLJ.Visible = false;
		TLVrTGLwslMAIlvsRqFyYSmKwRrV.AutoSize = true;
		TLVrTGLwslMAIlvsRqFyYSmKwRrV.Location = new Point(416, 4);
		TLVrTGLwslMAIlvsRqFyYSmKwRrV.Name = "labelPlot";
		TLVrTGLwslMAIlvsRqFyYSmKwRrV.Size = new Size(36, 17);
		TLVrTGLwslMAIlvsRqFyYSmKwRrV.TabIndex = 12;
		TLVrTGLwslMAIlvsRqFyYSmKwRrV.Text = "Plot:";
		HqHGtdkkDHlHZvdBLniUWPvEdRiZ.SetToolTip(TLVrTGLwslMAIlvsRqFyYSmKwRrV, "Linear or Logarithmic scale.");
		TLVrTGLwslMAIlvsRqFyYSmKwRrV.Visible = false;
		FcrAKWEfsCkLwgKqgpdPPnGJqXVHB.AutoSize = true;
		FcrAKWEfsCkLwgKqgpdPPnGJqXVHB.Location = new Point(486, 3);
		FcrAKWEfsCkLwgKqgpdPPnGJqXVHB.Name = "labelIndicator";
		FcrAKWEfsCkLwgKqgpdPPnGJqXVHB.Size = new Size(66, 17);
		FcrAKWEfsCkLwgKqgpdPPnGJqXVHB.TabIndex = 13;
		FcrAKWEfsCkLwgKqgpdPPnGJqXVHB.Text = "Indicator:";
		HqHGtdkkDHlHZvdBLniUWPvEdRiZ.SetToolTip(FcrAKWEfsCkLwgKqgpdPPnGJqXVHB, "None: Value indicators on right side, no horizontal lines.\r\nLeft: Value indicator on left, plot horizontal lines.\r\nRight Value indicator on right, plot horizontal lines.");
		FcrAKWEfsCkLwgKqgpdPPnGJqXVHB.Visible = false;
		kMUdLnGGLnwcOSuPjsHOrBeTeyDbA.AutoSize = true;
		kMUdLnGGLnwcOSuPjsHOrBeTeyDbA.Location = new Point(558, 4);
		kMUdLnGGLnwcOSuPjsHOrBeTeyDbA.Name = "labelSize";
		kMUdLnGGLnwcOSuPjsHOrBeTeyDbA.Size = new Size(39, 17);
		kMUdLnGGLnwcOSuPjsHOrBeTeyDbA.TabIndex = 14;
		kMUdLnGGLnwcOSuPjsHOrBeTeyDbA.Text = "Size:";
		HqHGtdkkDHlHZvdBLniUWPvEdRiZ.SetToolTip(kMUdLnGGLnwcOSuPjsHOrBeTeyDbA, "Trace width.");
		kMUdLnGGLnwcOSuPjsHOrBeTeyDbA.Visible = false;
		YFAvuVikjEUFzRBzeAbgnjcGytRQ.FlatStyle = FlatStyle.Flat;
		YFAvuVikjEUFzRBzeAbgnjcGytRQ.Location = new Point(608, 0);
		YFAvuVikjEUFzRBzeAbgnjcGytRQ.Name = "checkBoxNeg";
		YFAvuVikjEUFzRBzeAbgnjcGytRQ.Size = new Size(21, 24);
		YFAvuVikjEUFzRBzeAbgnjcGytRQ.TabIndex = 15;
		HqHGtdkkDHlHZvdBLniUWPvEdRiZ.SetToolTip(YFAvuVikjEUFzRBzeAbgnjcGytRQ, "Plot Negative Values. (only valid for linear scale, log scale will never plot negative values)");
		YFAvuVikjEUFzRBzeAbgnjcGytRQ.UseVisualStyleBackColor = true;
		vOXUgIvImKibVIbDhcNJbSoiDpab.AutoSize = true;
		vOXUgIvImKibVIbDhcNJbSoiDpab.Location = new Point(602, 4);
		vOXUgIvImKibVIbDhcNJbSoiDpab.Name = "labelNeg";
		vOXUgIvImKibVIbDhcNJbSoiDpab.Size = new Size(38, 17);
		vOXUgIvImKibVIbDhcNJbSoiDpab.TabIndex = 16;
		vOXUgIvImKibVIbDhcNJbSoiDpab.Text = "Neg:";
		HqHGtdkkDHlHZvdBLniUWPvEdRiZ.SetToolTip(vOXUgIvImKibVIbDhcNJbSoiDpab, "Plot Negative Values. (only valid for linear scale, log scale will never plot negative values)");
		vOXUgIvImKibVIbDhcNJbSoiDpab.Visible = false;
		base.AutoScaleDimensions = new SizeF(8f, 16f);
		base.AutoScaleMode = AutoScaleMode.Font;
		BackColor = Color.White;
		base.Controls.Add(vOXUgIvImKibVIbDhcNJbSoiDpab);
		base.Controls.Add(YFAvuVikjEUFzRBzeAbgnjcGytRQ);
		base.Controls.Add(kMUdLnGGLnwcOSuPjsHOrBeTeyDbA);
		base.Controls.Add(FcrAKWEfsCkLwgKqgpdPPnGJqXVHB);
		base.Controls.Add(TLVrTGLwslMAIlvsRqFyYSmKwRrV);
		base.Controls.Add(iDKpVCBuheSuSlBKIvOJxrtoaxLJ);
		base.Controls.Add(zdaoGmBhADZACWGHJijFyUBjhbhA);
		base.Controls.Add(qVdNKnNwiSnpVRvjRMInNORAKxEh);
		base.Controls.Add(MXODfLIeXMxbTdeODWjUfZwAzsuv);
		base.Controls.Add(LLGwUjRTfwdUZnnFcrMMABRQfJzt);
		base.Controls.Add(DVHsLcahERuLGNlTOYGjqCKYklKJ);
		base.Controls.Add(RIkcagckyFcSrAqQGiNxooSxeyiV);
		base.Controls.Add(spdAfnsdmNDFEGDxckxHjTMeeqgsA);
		base.Controls.Add(ccwNdEAUNYDqGbPJfijiBtAlpoJU);
		base.Controls.Add(FOdcmyhapMIGhIDQCoxfvGOSefEZA);
		base.Controls.Add(ZzUCNUjLfqLAMIdXYuqSuedrAsgH);
		base.Controls.Add(zNApSNfRBzJELMOFIDRrffKnyCcD);
		base.Name = "DataItem";
		base.Size = new Size(638, 25);
		((ISupportInitialize)ccwNdEAUNYDqGbPJfijiBtAlpoJU).EndInit();
		((ISupportInitialize)qVdNKnNwiSnpVRvjRMInNORAKxEh).EndInit();
		ResumeLayout(performLayout: false);
		PerformLayout();
	}
}
