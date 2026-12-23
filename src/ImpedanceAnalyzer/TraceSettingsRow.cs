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

	public bool YSwBKlBHhhUFUVCIdjbCILTCAWMZb => GetChecked(DVHsLcahERuLGNlTOYGjqCKYklKJ);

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
				EventHandler value2 = (EventHandler)Combine2((Delegate)eventHandler2, (Delegate)value);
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
				EventHandler value2 = (EventHandler)Remove2((Delegate)eventHandler2, (Delegate)value);
				eventHandler = Interlocked.CompareExchange(ref this.m_goLDGhRGhJIhCEMxTxoHBghxxhTt, value2, eventHandler2);
			}
			while ((object)eventHandler != eventHandler2);
		}
	}

	public TraceSettingsRow()
	{
		InitializeComponent();
		ComboBox.ObjectCollection objectCollection_ = GetItems(spdAfnsdmNDFEGDxckxHjTMeeqgsA);
		object[] object_ = CreateScaleOptions();
		AddRange2(objectCollection_, object_);
		SetSelectedIndex((ListControl)spdAfnsdmNDFEGDxckxHjTMeeqgsA, 0);
		ComboBox.ObjectCollection objectCollection_2 = GetItems(RIkcagckyFcSrAqQGiNxooSxeyiV);
		object_ = CreateScaleOptions();
		AddRange2(objectCollection_2, object_);
		SetSelectedIndex((ListControl)RIkcagckyFcSrAqQGiNxooSxeyiV, 0);
		Add2(GetItems(LLGwUjRTfwdUZnnFcrMMABRQfJzt), (object)"Log");
		Add2(GetItems(LLGwUjRTfwdUZnnFcrMMABRQfJzt), (object)"Lin");
		SetSelectedIndex((ListControl)LLGwUjRTfwdUZnnFcrMMABRQfJzt, 0);
		Add2(GetItems(MXODfLIeXMxbTdeODWjUfZwAzsuv), (object)"None");
		Add2(GetItems(MXODfLIeXMxbTdeODWjUfZwAzsuv), (object)"Left");
		Add2(GetItems(MXODfLIeXMxbTdeODWjUfZwAzsuv), (object)"Right");
		SetSelectedIndex((ListControl)MXODfLIeXMxbTdeODWjUfZwAzsuv, 0);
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
		udSuJHUADaGVxfXxVNEOKvhyxbBP.PlotNegative = GetChecked(YFAvuVikjEUFzRBzeAbgnjcGytRQ);
		NotifySettingsChanged();
	}

	private void OnMaxScaleChanged(object sender, EventArgs e)
	{
		if (!oFevUQrxqIhcsPDbxYPFuxCVNocI)
		{
			if (GetSelectedIndex((ListControl)RIkcagckyFcSrAqQGiNxooSxeyiV) > 0 && ((UnitOption)GetSelectedItem(RIkcagckyFcSrAqQGiNxooSxeyiV)).GQoBAKAlGtmXHlVWDfuCMdfPDJgyA <= ((UnitOption)GetSelectedItem(spdAfnsdmNDFEGDxckxHjTMeeqgsA)).GQoBAKAlGtmXHlVWDfuCMdfPDJgyA)
			{
				oFevUQrxqIhcsPDbxYPFuxCVNocI = true;
				udSuJHUADaGVxfXxVNEOKvhyxbBP.MaxScaleIndex = 0;
				SetSelectedIndex((ListControl)RIkcagckyFcSrAqQGiNxooSxeyiV, 0);
				oFevUQrxqIhcsPDbxYPFuxCVNocI = false;
			}
			udSuJHUADaGVxfXxVNEOKvhyxbBP.MinScaleIndex = GetSelectedIndex((ListControl)spdAfnsdmNDFEGDxckxHjTMeeqgsA);
			NotifySettingsChanged();
		}
	}

	private void OnMinScaleChanged(object sender, EventArgs e)
	{
		if (!oFevUQrxqIhcsPDbxYPFuxCVNocI)
		{
			if (GetSelectedIndex((ListControl)spdAfnsdmNDFEGDxckxHjTMeeqgsA) > 0 && ((UnitOption)GetSelectedItem(RIkcagckyFcSrAqQGiNxooSxeyiV)).GQoBAKAlGtmXHlVWDfuCMdfPDJgyA <= ((UnitOption)GetSelectedItem(spdAfnsdmNDFEGDxckxHjTMeeqgsA)).GQoBAKAlGtmXHlVWDfuCMdfPDJgyA)
			{
				oFevUQrxqIhcsPDbxYPFuxCVNocI = true;
				udSuJHUADaGVxfXxVNEOKvhyxbBP.MinScaleIndex = 0;
				SetSelectedIndex((ListControl)spdAfnsdmNDFEGDxckxHjTMeeqgsA, 0);
				oFevUQrxqIhcsPDbxYPFuxCVNocI = false;
			}
			udSuJHUADaGVxfXxVNEOKvhyxbBP.MaxScaleIndex = GetSelectedIndex((ListControl)RIkcagckyFcSrAqQGiNxooSxeyiV);
			NotifySettingsChanged();
		}
	}

	private void OnLineWidthChanged(object sender, EventArgs e)
	{
		udSuJHUADaGVxfXxVNEOKvhyxbBP.Width = (int)GetValue(qVdNKnNwiSnpVRvjRMInNORAKxEh);
		NotifySettingsChanged();
	}

	private void OnLinLogChanged(object sender, EventArgs e)
	{
		udSuJHUADaGVxfXxVNEOKvhyxbBP.LinLogIndex = GetSelectedIndex((ListControl)LLGwUjRTfwdUZnnFcrMMABRQfJzt);
		NotifySettingsChanged();
	}

	private void OnAxisSideChanged(object sender, EventArgs e)
	{
		udSuJHUADaGVxfXxVNEOKvhyxbBP.LeftRightIndex = GetSelectedIndex((ListControl)MXODfLIeXMxbTdeODWjUfZwAzsuv);
		NotifySettingsChanged();
	}

	public TraceData CreateTraceData()
	{
		return new TraceData(Identity)
		{
			VIMGsxJaxmiYrOECwkmsKuqOUPCNA = ((UnitOption)GetSelectedItem(RIkcagckyFcSrAqQGiNxooSxeyiV)).GQoBAKAlGtmXHlVWDfuCMdfPDJgyA,
			kBeAeRaHNkQJUvelIFGgMmZpEnGZA = ((UnitOption)GetSelectedItem(spdAfnsdmNDFEGDxckxHjTMeeqgsA)).GQoBAKAlGtmXHlVWDfuCMdfPDJgyA,
			XcqDZKxmAkdNoMhfkynzzCAyhBNS = (StringEquals(ToString2(GetSelectedItem(RIkcagckyFcSrAqQGiNxooSxeyiV)), "Auto") ? true : false),
			RhRPxOLXDFrKVZcWmCKAFfyiDUEj = (StringEquals(ToString2(GetSelectedItem(spdAfnsdmNDFEGDxckxHjTMeeqgsA)), "Auto") ? true : false),
			jgdyTARGfeKRHBWTYKTNLVaVGpHe = GetBackColor((Control)ccwNdEAUNYDqGbPJfijiBtAlpoJU),
			WYUfIIflsNTPfeqLGruxRLTwJGmJA = (float)GetValue(qVdNKnNwiSnpVRvjRMInNORAKxEh),
			rjudKDEQZJIFVZLCJeSLCGEZtfTXA = (StringEquals(ToString2(GetSelectedItem(MXODfLIeXMxbTdeODWjUfZwAzsuv)), "Left") ? true : false),
			vYSpljPVnJUfFyOwacvsjLbgYsQd = (StringEquals(ToString2(GetSelectedItem(LLGwUjRTfwdUZnnFcrMMABRQfJzt)), "Log") ? true : false),
			lRlLaQmxQKZPSlOJFmopQcbfOblh = !StringEquals(ToString2(GetSelectedItem(MXODfLIeXMxbTdeODWjUfZwAzsuv)), "None"),
			PlotNegative = GetChecked(YFAvuVikjEUFzRBzeAbgnjcGytRQ)
		};
	}

	private void OnEnabledChanged(object sender, EventArgs e)
	{
		udSuJHUADaGVxfXxVNEOKvhyxbBP.Enabled = GetChecked(DVHsLcahERuLGNlTOYGjqCKYklKJ);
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
		SetChecked(DVHsLcahERuLGNlTOYGjqCKYklKJ, qfXMrWoookIQhOQpopYlASCBtTYQ_0.Enabled);
		SetBackColor((Control)ccwNdEAUNYDqGbPJfijiBtAlpoJU, qfXMrWoookIQhOQpopYlASCBtTYQ_0.Color);
		SetSelectedIndex((ListControl)MXODfLIeXMxbTdeODWjUfZwAzsuv, qfXMrWoookIQhOQpopYlASCBtTYQ_0.LeftRightIndex);
		SetSelectedIndex((ListControl)LLGwUjRTfwdUZnnFcrMMABRQfJzt, qfXMrWoookIQhOQpopYlASCBtTYQ_0.LinLogIndex);
		SetSelectedIndex((ListControl)RIkcagckyFcSrAqQGiNxooSxeyiV, qfXMrWoookIQhOQpopYlASCBtTYQ_0.MaxScaleIndex);
		SetSelectedIndex((ListControl)spdAfnsdmNDFEGDxckxHjTMeeqgsA, qfXMrWoookIQhOQpopYlASCBtTYQ_0.MinScaleIndex);
		SetValue(qVdNKnNwiSnpVRvjRMInNORAKxEh, (decimal)qfXMrWoookIQhOQpopYlASCBtTYQ_0.Width);
		SetChecked(YFAvuVikjEUFzRBzeAbgnjcGytRQ, qfXMrWoookIQhOQpopYlASCBtTYQ_0.PlotNegative);
		SetText((Control)zNApSNfRBzJELMOFIDRrffKnyCcD, qfXMrWoookIQhOQpopYlASCBtTYQ_0.ShortCode);
		if (IsNullOrEmpty2(GetText((Control)ZzUCNUjLfqLAMIdXYuqSuedrAsgH)))
		{
			SetText((Control)ZzUCNUjLfqLAMIdXYuqSuedrAsgH, "0.000");
			SetText((Control)FOdcmyhapMIGhIDQCoxfvGOSefEZA, string.Empty);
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
		SetText((Control)zNApSNfRBzJELMOFIDRrffKnyCcD, aaSxhnEtShaKErJkhuzEQsgTyVOe_0.ShortCode);
		SetText((Control)ZzUCNUjLfqLAMIdXYuqSuedrAsgH, UnitFormatter.FormatValue(out var string_, aaSxhnEtShaKErJkhuzEQsgTyVOe_0.GQoBAKAlGtmXHlVWDfuCMdfPDJgyA, 3, 8, bool_0: true, aaSxhnEtShaKErJkhuzEQsgTyVOe_0.fDrnHoXTAVTDkuBPUnDDbXoVDnOS, bool_1: true));
		SetText((Control)FOdcmyhapMIGhIDQCoxfvGOSefEZA, string_);
		UpdateControlVisibility();
	}

	private void UpdateControlVisibility()
	{
		if (StringEquals(Identity, "Frequency"))
		{
			SetVisible((Control)DVHsLcahERuLGNlTOYGjqCKYklKJ, bool_0: false);
			SetVisible((Control)ccwNdEAUNYDqGbPJfijiBtAlpoJU, bool_0: false);
			SetVisible((Control)MXODfLIeXMxbTdeODWjUfZwAzsuv, bool_0: false);
			SetVisible((Control)LLGwUjRTfwdUZnnFcrMMABRQfJzt, bool_0: false);
			SetVisible((Control)RIkcagckyFcSrAqQGiNxooSxeyiV, bool_0: false);
			SetVisible((Control)spdAfnsdmNDFEGDxckxHjTMeeqgsA, bool_0: false);
			SetVisible((Control)qVdNKnNwiSnpVRvjRMInNORAKxEh, bool_0: false);
			SetVisible((Control)FcrAKWEfsCkLwgKqgpdPPnGJqXVHB, bool_0: true);
			SetVisible((Control)iDKpVCBuheSuSlBKIvOJxrtoaxLJ, bool_0: true);
			SetVisible((Control)zdaoGmBhADZACWGHJijFyUBjhbhA, bool_0: true);
			SetVisible((Control)TLVrTGLwslMAIlvsRqFyYSmKwRrV, bool_0: true);
			SetVisible((Control)kMUdLnGGLnwcOSuPjsHOrBeTeyDbA, bool_0: true);
			SetVisible((Control)vOXUgIvImKibVIbDhcNJbSoiDpab, bool_0: true);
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
		ColorDialog colorDialog = CreateColorDialog();
		try
		{
			SetColor(colorDialog, GetBackColor((Control)ccwNdEAUNYDqGbPJfijiBtAlpoJU));
			if (ShowDialog2((CommonDialog)colorDialog) == DialogResult.OK)
			{
				SetBackColor((Control)ccwNdEAUNYDqGbPJfijiBtAlpoJU, GetColor(colorDialog));
				udSuJHUADaGVxfXxVNEOKvhyxbBP.Color = GetColor(colorDialog);
				NotifySettingsChanged();
			}
		}
		finally
		{
			if (colorDialog != null)
			{
				DisposeObject((IDisposable)colorDialog);
			}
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
		zNApSNfRBzJELMOFIDRrffKnyCcD = CreateLabel();
		ZzUCNUjLfqLAMIdXYuqSuedrAsgH = CreateLabel();
		FOdcmyhapMIGhIDQCoxfvGOSefEZA = CreateLabel();
		ccwNdEAUNYDqGbPJfijiBtAlpoJU = CreatePictureBox();
		spdAfnsdmNDFEGDxckxHjTMeeqgsA = CreateComboBox();
		RIkcagckyFcSrAqQGiNxooSxeyiV = CreateComboBox();
		DVHsLcahERuLGNlTOYGjqCKYklKJ = CreateCheckBox();
		LLGwUjRTfwdUZnnFcrMMABRQfJzt = CreateComboBox();
		MXODfLIeXMxbTdeODWjUfZwAzsuv = CreateComboBox();
		qVdNKnNwiSnpVRvjRMInNORAKxEh = CreateNumericUpDown();
		zdaoGmBhADZACWGHJijFyUBjhbhA = CreateLabel();
		iDKpVCBuheSuSlBKIvOJxrtoaxLJ = CreateLabel();
		TLVrTGLwslMAIlvsRqFyYSmKwRrV = CreateLabel();
		FcrAKWEfsCkLwgKqgpdPPnGJqXVHB = CreateLabel();
		kMUdLnGGLnwcOSuPjsHOrBeTeyDbA = CreateLabel();
		YFAvuVikjEUFzRBzeAbgnjcGytRQ = CreateCheckBox();
		vOXUgIvImKibVIbDhcNJbSoiDpab = CreateLabel();
		HqHGtdkkDHlHZvdBLniUWPvEdRiZ = CreateToolTip(IFZNpzLrrzrOgYPzIrCsfknISoCu);
		BeginInit2((ISupportInitialize)ccwNdEAUNYDqGbPJfijiBtAlpoJU);
		BeginInit2((ISupportInitialize)qVdNKnNwiSnpVRvjRMInNORAKxEh);
		SuspendLayout2((Control)this);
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

	internal static ComboBox.ObjectCollection GetItems(ComboBox comboBox_0)
	{
		return comboBox_0.Items;
	}

	internal static void AddRange2(ComboBox.ObjectCollection objectCollection_0, object[] object_0)
	{
		objectCollection_0.AddRange(object_0);
	}

	internal static void SetSelectedIndex(ListControl listControl_0, int int_0)
	{
		listControl_0.SelectedIndex = int_0;
	}

	internal static int Add2(ComboBox.ObjectCollection objectCollection_0, object object_0)
	{
		return objectCollection_0.Add(object_0);
	}

	internal static bool GetChecked(CheckBox checkBox_0)
	{
		return checkBox_0.Checked;
	}

	internal static int GetSelectedIndex(ListControl listControl_0)
	{
		return listControl_0.SelectedIndex;
	}

	internal static object GetSelectedItem(ComboBox comboBox_0)
	{
		return comboBox_0.SelectedItem;
	}

	internal static decimal GetValue(NumericUpDown numericUpDown_0)
	{
		return numericUpDown_0.Value;
	}

	internal static Delegate Combine2(Delegate delegate_0, Delegate delegate_1)
	{
		return Delegate.Combine(delegate_0, delegate_1);
	}

	internal static Delegate Remove2(Delegate delegate_0, Delegate delegate_1)
	{
		return Delegate.Remove(delegate_0, delegate_1);
	}

	internal static string ToString2(object object_0)
	{
		return object_0.ToString();
	}

	internal static bool StringEquals(string string_0, string string_1)
	{
		return string_0 == string_1;
	}

	internal static Color GetBackColor(Control control_0)
	{
		return control_0.BackColor;
	}

	internal static void SetChecked(CheckBox checkBox_0, bool bool_0)
	{
		checkBox_0.Checked = bool_0;
	}

	internal static void SetBackColor(Control control_0, Color color_0)
	{
		control_0.BackColor = color_0;
	}

	internal static void SetValue(NumericUpDown numericUpDown_0, decimal decimal_0)
	{
		numericUpDown_0.Value = decimal_0;
	}

	internal static void SetText(Control control_0, string string_0)
	{
		control_0.Text = string_0;
	}

	internal static string GetText(Control control_0)
	{
		return control_0.Text;
	}

	internal static bool IsNullOrEmpty2(string string_0)
	{
		return string.IsNullOrEmpty(string_0);
	}

	internal static void SetVisible(Control control_0, bool bool_0)
	{
		control_0.Visible = bool_0;
	}

	internal static ColorDialog CreateColorDialog()
	{
		return new ColorDialog();
	}

	internal static void SetColor(ColorDialog colorDialog_0, Color color_0)
	{
		colorDialog_0.Color = color_0;
	}

	internal static DialogResult ShowDialog2(CommonDialog commonDialog_0)
	{
		return commonDialog_0.ShowDialog();
	}

	internal static Color GetColor(ColorDialog colorDialog_0)
	{
		return colorDialog_0.Color;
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

	internal static PictureBox CreatePictureBox()
	{
		return new PictureBox();
	}

	internal static ComboBox CreateComboBox()
	{
		return new ComboBox();
	}

	internal static CheckBox CreateCheckBox()
	{
		return new CheckBox();
	}

	internal static NumericUpDown CreateNumericUpDown()
	{
		return new NumericUpDown();
	}

	internal static ToolTip CreateToolTip(IContainer icontainer_0)
	{
		return new ToolTip(icontainer_0);
	}

	internal static void BeginInit2(ISupportInitialize isupportInitialize_0)
	{
		isupportInitialize_0.BeginInit();
	}

	internal static void SuspendLayout2(Control control_0)
	{
		control_0.SuspendLayout();
	}
}
