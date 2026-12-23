using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Web;
using System.Windows.Forms;

public class ImpedanceModeView : UserControl
{
	[CompilerGenerated]
	private sealed class LNTgiAKXZOTVNcgBiheaADSLAPGt
	{
		public ImpedanceModeView JZUATUErCBxOOgPEFxzXBrotBwuT;

		public MeasurementCompletedEventArgs UsckDTTmQwlfTgkMtQguXCbKIvwV;

		public List<TraceData> arrgjzHYOWhVCSxnziiOBdzBHyQp;

		internal void UpdateChartsAndReadouts()
		{
			JZUATUErCBxOOgPEFxzXBrotBwuT.yfMBtqObbHvSvUFvyFTmhEHvnqLXA.SetCursorPosition(UsckDTTmQwlfTgkMtQguXCbKIvwV.Series.aHObJCevTxesdCNKgZOLKlsmpYtub);
			JZUATUErCBxOOgPEFxzXBrotBwuT.yfMBtqObbHvSvUFvyFTmhEHvnqLXA.UpdateTraces(arrgjzHYOWhVCSxnziiOBdzBHyQp);
			JZUATUErCBxOOgPEFxzXBrotBwuT.nlJaTuKOZzrXBtSJBjilwBaGMeumA.UpdateView(UsckDTTmQwlfTgkMtQguXCbKIvwV.Series);
		}
	}

	[CompilerGenerated]
	private sealed class LvTcnaocolEKPMEEPNisHBsyfHzJ
	{
		public DataSeries pZHfEDcFDAIqnZpOriDXdwEFVnJT;

		internal bool SeriesMatchesSelectedFrequency(DataSeries tuxmkENhMZAHmJEmfrIWkRcuOcGw_0)
		{
			return tuxmkENhMZAHmJEmfrIWkRcuOcGw_0.aHObJCevTxesdCNKgZOLKlsmpYtub == pZHfEDcFDAIqnZpOriDXdwEFVnJT.aHObJCevTxesdCNKgZOLKlsmpYtub;
		}
	}

	[Serializable]
	[CompilerGenerated]
	private sealed class gkFeZYLsPZzgxXHrOJYtOYlOeqCG
	{
		public static readonly gkFeZYLsPZzgxXHrOJYtOYlOeqCG _003C_003E9 = new gkFeZYLsPZzgxXHrOJYtOYlOeqCG();

		public static Func<DataItem, bool> _003C_003E9__53_0;

		public static Func<DataItem, string> _003C_003E9__53_1;

		public static Func<DataItem, bool> _003C_003E9__53_2;

		public static Func<DataItem, double> _003C_003E9__53_3;

		public static Func<DataSeries, double> _003C_003E9__54_0;

		public static Func<DataSeries, double> _003C_003E9__54_1;

		public static Func<DataItem, bool> _003C_003E9__55_0;

		internal bool HasNonNegativeGroupId(DataItem aaSxhnEtShaKErJkhuzEQsgTyVOe_0)
		{
			return aaSxhnEtShaKErJkhuzEQsgTyVOe_0.aWOoYqNDDpgZyuVOKhqPhiUvLvOJ >= 0;
		}

		internal string GetItemIdentity(DataItem aaSxhnEtShaKErJkhuzEQsgTyVOe_0)
		{
			return aaSxhnEtShaKErJkhuzEQsgTyVOe_0.Identity;
		}

		internal bool IsGroupVisible(DataItem aaSxhnEtShaKErJkhuzEQsgTyVOe_0)
		{
			return aaSxhnEtShaKErJkhuzEQsgTyVOe_0.aWOoYqNDDpgZyuVOKhqPhiUvLvOJ >= 0;
		}

		internal double GetItemValue(DataItem aaSxhnEtShaKErJkhuzEQsgTyVOe_0)
		{
			return aaSxhnEtShaKErJkhuzEQsgTyVOe_0.GQoBAKAlGtmXHlVWDfuCMdfPDJgyA;
		}

		internal double GetSeriesFrequency(DataSeries tuxmkENhMZAHmJEmfrIWkRcuOcGw_0)
		{
			return tuxmkENhMZAHmJEmfrIWkRcuOcGw_0.aHObJCevTxesdCNKgZOLKlsmpYtub;
		}

		internal double GetSeriesFrequencyForChart(DataSeries tuxmkENhMZAHmJEmfrIWkRcuOcGw_0)
		{
			return tuxmkENhMZAHmJEmfrIWkRcuOcGw_0.aHObJCevTxesdCNKgZOLKlsmpYtub;
		}

		internal bool IsFrequencyItem(DataItem aaSxhnEtShaKErJkhuzEQsgTyVOe_0)
		{
			return (aaSxhnEtShaKErJkhuzEQsgTyVOe_0.Identity == "Frequency");
		}
	}

	private const double aeTvhaDGdUFqcgrEiqaxiAOBkRxcb = 1.0;

	private const double TZhRbDFHiOukzHAtkLHIragRkfge = 20000000.0;

	private AnalogDiscoveryDevice xrjKLQQuBftEdGWZGIAiDpnOidABA;

	private SweepMeasurementWorker znwbhFrLzHCqUeMHLnLMljdIztOIA;

	private List<List<DataSeries>> dAVcXdFlyCNUZzjIEMmUXCZIrQpNA = new List<List<DataSeries>>();

	private List<string> abOOpDsRkYbESyfjTFNDBsuqktycb = new List<string>();

	private int bRsqtWJQZcdJexKDAfLcICzyEYtHA;

	private List<TraceData> NlNlSSBBdJttYZoTFVrxNuQYWrxe = new List<TraceData>();

	private List<TraceData> jJNQQPNxUAdglhWlVSwpGlrwCNPW = new List<TraceData>();

	private bool jbHbRyMONsxFSDCFjKLXaEYbtPrg;

	private bool CWLlAQurtnTyZbDqUddSOpJTgCJdA;

	private MeasurementEngine.IBGMxvEZvtkwsKIWsqIJvhyohtbx lEqLRoHxZzNZtIykWGHTWSblBtIA;

	private MeasurementEngine.RiOsnXEDLBcYZXjXGZyRHJHfuLGd HlUuUxPFBTfjLjOWlHihkGDhgXdj;

	private int viQdbVBoSeoOqyoXXpSFTmOmsqRVA = 2;

	private IContainer IFZNpzLrrzrOgYPzIrCsfknISoCu;

	private Button fzJomdlBDxBRyAbgGpTmitoDVpCeA;

	private Label WlTPYcdegrDaBbNDiHTLyUVWfVnrA;

	private Label EefEenfBPMZFlqMraozVuLzYxPpF;

	private Label XcwoPKQtnwObCBuHqCWgfYmCAEUM;

	private Label hynTgjagoXrizrkJvqgPyaNCwOAu;

	private GroupBox vWnEgDZltXaHgpyERHVOFpldieVC;

	private RadioButton hQNjXMLzOsDzFRhrtcDyIOzznrqu;

	private RadioButton TRUojkFNrEeNYIxlBFQWcqtWIPdCb;

	private ComboBox mybxqrthEpuDxoxwpCxnjDlNiOvaA;

	private ComboBox qnibluFNNRwUSJJqwuKhznBpEpSe;

	private ComboBox goMATErYXbdddcdsFeeGMmnCnKwt;

	private ComboBox XQTuiEMcFfKbWulGPigyTYFhUpVP;

	private GroupBox vJRTvGUFXodeGGoiRpMWUaZpBOLvA;

	private Label IfwRXVmktiFvlHBhuxpHvZRjjJQQ;

	private ComboBox gIfeRigCWImUrMWLYVdfgwvSQeGkA;

	private Label oAwNNJtdjcClRqVtuNyEbbIgtjCO;

	private Button JcjgwtPbCKULmXNkOaiabzMSXPDQ;

	private Button colWeUfLDkMQMkqhHwbYcRQdSIBi;

	private Button FUFBAwzyKqgLYtUEDScQSPYObpYt;

	private Label UowbvSABJwEkOVKXFypDxYVjeoPsA;

	private TextBox TrCrvDfsVaRpGDgBgbJKdRmTioLm;

	private GroupBox XObRSXaelgbxxGPFrbriNMRrHLgab;

	private Label YvSqXHvgLVmmIUBpSSCoaCUNcHFeA;

	private Label EObhRdUENRKuMIHTBSLbONzzNqzc;

	private ComboBox jUMXOsDgTqSmHrOCPQrBrwxALwoN;

	private TextBox cRIboupUpvJfsdGBHlcLTGzacqAi;

	private Label WTJLuxmszdzOVwnDpLteiPXIVwAC;

	private Label wZFEtrkRijMsJFQlqHyabZcKqOyIA;

	private CheckBox sVspHOAuCABbEGFflszjpoWtfKsG;

	private CheckBox phfmCijpnphVnfOPhMaxgKAyUAkt;

	private Label NzKeKnvlbiMdynvpmQKqdRDQlLzo;

	private ComboBox MNjAbwSDHwwAGfXcUlcvdXKStlmj;

	private Panel sAEXVpZMMZDhJcMFmsrprqtpbrIM;

	private ImpedanceChart yfMBtqObbHvSvUFvyFTmhEHvnqLXA;

	private Panel yAzdNRdEAvocmvHfdMLKZRodkzNW;

	private DataItemList nlJaTuKOZzrXBtSJBjilwBaGMeumA;

	private Panel dRpyPkDcWgbXURXtUgGATuTrqpGp;

	private DeviceStatusView xIFNvUamwvpWPwYqHqcfSqKUoHob;

	private Button nmVKZFIXdWXLRiKfjMkjMIRZzkNj;

	private ThemedCheckBox okSzGLEbxzGrRGsIdSovKmkIVUYtA;

	private ThemedCheckBox EjDOCmejrCfOsJSvJqnJcyNqmEjf;

	private ThemedCheckBox iTJmrJwOYCxBlCPAjSKqyoxXtMSm;

	private ThemedCheckBox vOtEdCIeUxpzHAJSmhtVXsvEZzVGA;

	private ThemedCheckBox WNFakCvRWNqGETLFBAOwCbZNJypDA;

	private ThemedCheckBox hYCazoAYdtqzEdBkUQQhLrXmMlrab;

	private ThemedCheckBox vuMIZNbDFRWhtHMFmeBLcFPyVmeV;

	private ThemedCheckBox KgJBWlETPCakfukaJwAjMfCTVqxKA;

	private ToolTip bRLiDAWppDTvGKNmUDTBoRPYgqxJ;

	private Button caFKQgEijIfiSJDwaWZIbsYeHHAe;

	private Button msysgNkPEmzvpcfSupPgdPKJCxjhA;

	private TabControl KreaiyWFQvxxCuBpBRgadFPHXMbh;

	private TabPage IVRNksekZwDYvhYLhPBfNDftiFnYA;

	private TabPage SgROWMsQegmUCIIPZenudQbUWzADA;

	private TextBox riSaBalyaIUNLRNniNbfKbUzKPYo;

	private List<ThemedCheckBox> YAbPGcKMEtwkqdNqnAMJiYZIvIjP => new List<ThemedCheckBox> { EjDOCmejrCfOsJSvJqnJcyNqmEjf, okSzGLEbxzGrRGsIdSovKmkIVUYtA, vOtEdCIeUxpzHAJSmhtVXsvEZzVGA, iTJmrJwOYCxBlCPAjSKqyoxXtMSm, hYCazoAYdtqzEdBkUQQhLrXmMlrab, vuMIZNbDFRWhtHMFmeBLcFPyVmeV, KgJBWlETPCakfukaJwAjMfCTVqxKA, WNFakCvRWNqGETLFBAOwCbZNJypDA };

	public ImpedanceModeView()
	{
		InitializeComponent();
		for (int i = 0; i < 8; i++)
		{
			dAVcXdFlyCNUZzjIEMmUXCZIrQpNA.Add(new List<DataSeries>());
			abOOpDsRkYbESyfjTFNDBsuqktycb.Add(string.Empty);
		}
		((Control)yAzdNRdEAvocmvHfdMLKZRodkzNW).Width = (TraceSettingsRow.dIhiwGftHvfHLZjlamNBXCZXhqom + 22);
		nlJaTuKOZzrXBtSJBjilwBaGMeumA.xKdhBQksyhaVvWMOblXSADANePah += OnOptionsChanged;
		yfMBtqObbHvSvUFvyFTmhEHvnqLXA.ExSdRBDLEJksicwMLGkxUFCsFtaVA += OnMeasurementProgress;
		NlNlSSBBdJttYZoTFVrxNuQYWrxe = new List<TraceData>();
		PopulateAmplitudeOptions();
		sVspHOAuCABbEGFflszjpoWtfKsG.Checked = AppSettings.Main.UsePhaseCompensation;
		phfmCijpnphVnfOPhMaxgKAyUAkt.Checked = AppSettings.Main.UseCalibration;
		TrCrvDfsVaRpGDgBgbJKdRmTioLm.Text = AppSettings.Main.Shunt1Limit.ToString("0.0");
		cRIboupUpvJfsdGBHlcLTGzacqAi.Text = AppSettings.Main.Shunt2Limit.ToString("0.0");
		XQTuiEMcFfKbWulGPigyTYFhUpVP.TextChanged += OnFrequencyInputChanged;
		mybxqrthEpuDxoxwpCxnjDlNiOvaA.TextChanged += OnFrequencyInputChanged;
		goMATErYXbdddcdsFeeGMmnCnKwt.TextChanged += OnFrequencyTextChanged;
		qnibluFNNRwUSJJqwuKhznBpEpSe.TextChanged += OnFrequencyTextChanged;
		MNjAbwSDHwwAGfXcUlcvdXKStlmj.TextChanged += OnSamplesChanged;
		jUMXOsDgTqSmHrOCPQrBrwxALwoN.SelectedIndexChanged += OnSpeedChanged;
		riSaBalyaIUNLRNniNbfKbUzKPYo.TextChanged += OnDescriptionTextChanged;
		foreach (ThemedCheckBox item in YAbPGcKMEtwkqdNqnAMJiYZIvIjP)
		{
			item.CheckStateChanged += OnMemoryCheckBoxChanged;
		}
	}

	private void OnDescriptionTextChanged(object sender, EventArgs e)
	{
		abOOpDsRkYbESyfjTFNDBsuqktycb[bRsqtWJQZcdJexKDAfLcICzyEYtHA] = ((Control)riSaBalyaIUNLRNniNbfKbUzKPYo).Text;
	}

	private void OnMemoryCheckBoxChanged(object sender, EventArgs e)
	{
		if (!(sender is ThemedCheckBox xBRIXtIPckPCCLPHrkMwwYmkAUC))
		{
			return;
		}
		if (((CheckBox)xBRIXtIPckPCCLPHrkMwwYmkAUC).CheckState != CheckState.Checked || bRsqtWJQZcdJexKDAfLcICzyEYtHA == xBRIXtIPckPCCLPHrkMwwYmkAUC.Index)
		{
			if (((CheckBox)xBRIXtIPckPCCLPHrkMwwYmkAUC).CheckState == CheckState.Indeterminate && dAVcXdFlyCNUZzjIEMmUXCZIrQpNA[xBRIXtIPckPCCLPHrkMwwYmkAUC.Index].Count == 0)
			{
				((CheckBox)xBRIXtIPckPCCLPHrkMwwYmkAUC).CheckState = CheckState.Checked;
				return;
			}
		}
		else
		{
			((CheckBox)YAbPGcKMEtwkqdNqnAMJiYZIvIjP.Where((ThemedCheckBox xbrixtIPckPCCLPHrkMwwYmkAUC_0) => xbrixtIPckPCCLPHrkMwwYmkAUC_0.Index == bRsqtWJQZcdJexKDAfLcICzyEYtHA).Single()).CheckState = CheckState.Unchecked;
			bRsqtWJQZcdJexKDAfLcICzyEYtHA = xBRIXtIPckPCCLPHrkMwwYmkAUC.Index;
		}
		bool flag = false;
		foreach (ThemedCheckBox item in YAbPGcKMEtwkqdNqnAMJiYZIvIjP)
		{
			if (((CheckBox)item).CheckState == CheckState.Checked)
			{
				flag = true;
				break;
			}
		}
		if (!flag)
		{
			((CheckBox)YAbPGcKMEtwkqdNqnAMJiYZIvIjP.Where((ThemedCheckBox xbrixtIPckPCCLPHrkMwwYmkAUC_0) => xbrixtIPckPCCLPHrkMwwYmkAUC_0.Index == bRsqtWJQZcdJexKDAfLcICzyEYtHA).Single()).CheckState = CheckState.Checked;
		}
		foreach (ThemedCheckBox item2 in YAbPGcKMEtwkqdNqnAMJiYZIvIjP)
		{
			switch (((CheckBox)item2).CheckState)
			{
			case CheckState.Unchecked:
				if (dAVcXdFlyCNUZzjIEMmUXCZIrQpNA[item2.Index].Count != 0)
				{
					bRLiDAWppDTvGKNmUDTBoRPYgqxJ.SetToolTip(((Control)item2), "Hidden results");
				}
				else
				{
					bRLiDAWppDTvGKNmUDTBoRPYgqxJ.SetToolTip(((Control)item2), "Empty memory");
				}
				break;
			case CheckState.Checked:
				bRLiDAWppDTvGKNmUDTBoRPYgqxJ.SetToolTip(((Control)item2), "Active memory");
				break;
			case CheckState.Indeterminate:
				bRLiDAWppDTvGKNmUDTBoRPYgqxJ.SetToolTip(((Control)item2), "Display for comparison");
				break;
			}
		}
		UpdateTraces();
	}

	internal void AttachDevice(AnalogDiscoveryDevice ghieJIIhPbuwznuKIRfNdfesAcLk_0)
	{
		xrjKLQQuBftEdGWZGIAiDpnOidABA = ghieJIIhPbuwznuKIRfNdfesAcLk_0;
		xrjKLQQuBftEdGWZGIAiDpnOidABA.DeviceConnected += OnDeviceConnected;
		xrjKLQQuBftEdGWZGIAiDpnOidABA.DeviceError += OnDeviceError;
		xIFNvUamwvpWPwYqHqcfSqKUoHob.UpdateView(xrjKLQQuBftEdGWZGIAiDpnOidABA);
		if (!xrjKLQQuBftEdGWZGIAiDpnOidABA.QGhkwnKipLaVfMopEobeEaduQuTu)
		{
			((Control)colWeUfLDkMQMkqhHwbYcRQdSIBi).Enabled = false;
			((Control)FUFBAwzyKqgLYtUEDScQSPYObpYt).Enabled = false;
			((Control)JcjgwtPbCKULmXNkOaiabzMSXPDQ).Enabled = false;
		}
	}

	private void OnDeviceError(object object_0, DeviceErrorEventArgs hSrbTokTtkkGIfgaoFRqqfSVnovz_0)
	{
		((Control)this).Invoke(((Delegate)(Action)delegate
		{
			((Control)colWeUfLDkMQMkqhHwbYcRQdSIBi).Enabled = false;
			((Control)FUFBAwzyKqgLYtUEDScQSPYObpYt).Enabled = false;
			((Control)JcjgwtPbCKULmXNkOaiabzMSXPDQ).Enabled = false;
		}));
	}

	private void OnDeviceConnected(object object_0, DeviceConnectedEventArgs yCbHKdSWOSFmxhKEkaHiVTEPGxlz_0)
	{
		((Control)this).Invoke(((Delegate)(Action)delegate
		{
			((Control)colWeUfLDkMQMkqhHwbYcRQdSIBi).Enabled = true;
			((Control)JcjgwtPbCKULmXNkOaiabzMSXPDQ).Enabled = true;
			((Control)FUFBAwzyKqgLYtUEDScQSPYObpYt).Enabled = true;
		}));
	}

	public void StartMeasurement()
	{
		if (znwbhFrLzHCqUeMHLnLMljdIztOIA != null && znwbhFrLzHCqUeMHLnLMljdIztOIA.PAPXSYmUoEsXQrPLFLcQJEljPghg)
		{
			znwbhFrLzHCqUeMHLnLMljdIztOIA.StartMeasurement();
		}
	}

	private void OnSpeedChanged(object sender, EventArgs e)
	{
		AppSettings.Main.Speed = (int)GetSelectedSpeed();
		AppSettings.SaveToConfig();
	}

	private void OnSamplesChanged(object sender, EventArgs e)
	{
		AppSettings.Main.Samples = GetSamplesInput();
		AppSettings.SaveToConfig();
	}

	private void OnOptionsChanged(object sender, EventArgs e)
	{
		AppSettings.SaveToConfig();
		UpdateTraces();
	}

	private List<TraceData> BuildComparisonTraces()
	{
		double num = 1.2;
		List<TraceData> list = new List<TraceData>();
		foreach (ThemedCheckBox item in YAbPGcKMEtwkqdNqnAMJiYZIvIjP)
		{
			if (((CheckBox)item).CheckState != CheckState.Indeterminate)
			{
				continue;
			}
			List<TraceData> list2 = nlJaTuKOZzrXBtSJBjilwBaGMeumA.GetEnabledTraceDataList();
			foreach (TraceData item2 in list2)
			{
				byte red = (byte)(((double)(int)item2.jgdyTARGfeKRHBWTYKTNLVaVGpHe.R * num > 255.0) ? 255.0 : ((double)(int)item2.jgdyTARGfeKRHBWTYKTNLVaVGpHe.R * num));
				byte green = (byte)(((double)(int)item2.jgdyTARGfeKRHBWTYKTNLVaVGpHe.G * num > 255.0) ? 255.0 : ((double)(int)item2.jgdyTARGfeKRHBWTYKTNLVaVGpHe.G * num));
				byte blue = (byte)(((double)(int)item2.jgdyTARGfeKRHBWTYKTNLVaVGpHe.B * num > 255.0) ? 255.0 : ((double)(int)item2.jgdyTARGfeKRHBWTYKTNLVaVGpHe.B * num));
				if (item2.WYUfIIflsNTPfeqLGruxRLTwJGmJA - 1f >= 1f)
				{
					item2.WYUfIIflsNTPfeqLGruxRLTwJGmJA -= 1f;
				}
				item2.jgdyTARGfeKRHBWTYKTNLVaVGpHe = Color.FromArgb(red, green, blue);
				foreach (DataSeries item3 in dAVcXdFlyCNUZzjIEMmUXCZIrQpNA[item.Index])
				{
					item2.AddDataPoint(item3);
				}
			}
			list.AddRange(list2);
		}
		return list;
	}

	private void UpdateTraces()
	{
		NlNlSSBBdJttYZoTFVrxNuQYWrxe.Clear();
		NlNlSSBBdJttYZoTFVrxNuQYWrxe.AddRange(BuildComparisonTraces());
		List<TraceData> list = nlJaTuKOZzrXBtSJBjilwBaGMeumA.GetEnabledTraceDataList();
		foreach (TraceData item in list)
		{
			foreach (DataSeries item2 in dAVcXdFlyCNUZzjIEMmUXCZIrQpNA[bRsqtWJQZcdJexKDAfLcICzyEYtHA])
			{
				item.AddDataPoint(item2);
			}
		}
		NlNlSSBBdJttYZoTFVrxNuQYWrxe.AddRange(list);
		((Control)riSaBalyaIUNLRNniNbfKbUzKPYo).Text = abOOpDsRkYbESyfjTFNDBsuqktycb[bRsqtWJQZcdJexKDAfLcICzyEYtHA];
		yfMBtqObbHvSvUFvyFTmhEHvnqLXA.UpdateTraces(NlNlSSBBdJttYZoTFVrxNuQYWrxe);
	}

	private void OnFrequencyTextChanged(object sender, EventArgs e)
	{
		hQNjXMLzOsDzFRhrtcDyIOzznrqu.Checked = true;
	}

	private void OnFrequencyInputChanged(object sender, EventArgs e)
	{
		double double_ = 0.0;
		if (TryGetStartFrequency(out double_))
		{
			AppSettings.Main.StartFrequency = double_;
		}
		if (TryGetStopFrequency(out double_))
		{
			AppSettings.Main.StopFrequency = double_;
		}
		AppSettings.SaveToConfig();
		TRUojkFNrEeNYIxlBFQWcqtWIPdCb.Checked = true;
	}

	private void PopulateAmplitudeOptions()
	{
		gIfeRigCWImUrMWLYVdfgwvSQeGkA.Items.Clear();
		gIfeRigCWImUrMWLYVdfgwvSQeGkA.Items.Add(((object)new UnitOption("10 mVpp", 0.005)));
		gIfeRigCWImUrMWLYVdfgwvSQeGkA.Items.Add(((object)new UnitOption("20 mVpp", 0.01)));
		gIfeRigCWImUrMWLYVdfgwvSQeGkA.Items.Add(((object)new UnitOption("50 mVpp", 0.025)));
		gIfeRigCWImUrMWLYVdfgwvSQeGkA.Items.Add(((object)new UnitOption("100 mVpp", 0.05)));
		gIfeRigCWImUrMWLYVdfgwvSQeGkA.Items.Add(((object)new UnitOption("200 mVpp", 0.1)));
		gIfeRigCWImUrMWLYVdfgwvSQeGkA.Items.Add(((object)new UnitOption("500 mVpp", 0.25)));
		gIfeRigCWImUrMWLYVdfgwvSQeGkA.Items.Add(((object)new UnitOption("1 Vpp", 0.5)));
		gIfeRigCWImUrMWLYVdfgwvSQeGkA.Items.Add(((object)new UnitOption("2 Vpp", 1.0)));
		gIfeRigCWImUrMWLYVdfgwvSQeGkA.Items.Add(((object)new UnitOption("2.5 Vpp", 1.25)));
		gIfeRigCWImUrMWLYVdfgwvSQeGkA.Items.Add(((object)new UnitOption("3 Vpp", 1.5)));
		gIfeRigCWImUrMWLYVdfgwvSQeGkA.Items.Add(((object)new UnitOption("4 Vpp", 2.0)));
		((ListControl)gIfeRigCWImUrMWLYVdfgwvSQeGkA).SelectedIndex = AppSettings.Main.MaxAmplitudeIndex;
		MNjAbwSDHwwAGfXcUlcvdXKStlmj.Items.Clear();
		MNjAbwSDHwwAGfXcUlcvdXKStlmj.Items.Add(((object)10));
		MNjAbwSDHwwAGfXcUlcvdXKStlmj.Items.Add(((object)20));
		MNjAbwSDHwwAGfXcUlcvdXKStlmj.Items.Add(((object)50));
		MNjAbwSDHwwAGfXcUlcvdXKStlmj.Items.Add(((object)100));
		MNjAbwSDHwwAGfXcUlcvdXKStlmj.Items.Add(((object)200));
		MNjAbwSDHwwAGfXcUlcvdXKStlmj.Items.Add(((object)300));
		MNjAbwSDHwwAGfXcUlcvdXKStlmj.Items.Add(((object)500));
		MNjAbwSDHwwAGfXcUlcvdXKStlmj.Items.Add(((object)1000));
		((ListControl)MNjAbwSDHwwAGfXcUlcvdXKStlmj).SelectedIndex = 4;
		XQTuiEMcFfKbWulGPigyTYFhUpVP.Items.Clear();
		ComboBox.ObjectCollection objectCollection_ = XQTuiEMcFfKbWulGPigyTYFhUpVP.Items;
		object[] object_ = UnitFormatter.GetFrequencyUnits();
		objectCollection_.AddRange(object_);
		((ListControl)XQTuiEMcFfKbWulGPigyTYFhUpVP).SelectedIndex = 6;
		mybxqrthEpuDxoxwpCxnjDlNiOvaA.Items.Clear();
		ComboBox.ObjectCollection objectCollection_2 = mybxqrthEpuDxoxwpCxnjDlNiOvaA.Items;
		object_ = UnitFormatter.GetFrequencyUnits();
		objectCollection_2.AddRange(object_);
		((ListControl)mybxqrthEpuDxoxwpCxnjDlNiOvaA).SelectedIndex = 20;
		qnibluFNNRwUSJJqwuKhznBpEpSe.Items.Clear();
		ComboBox.ObjectCollection objectCollection_3 = qnibluFNNRwUSJJqwuKhznBpEpSe.Items;
		object_ = UnitFormatter.GetFrequencyUnits();
		objectCollection_3.AddRange(object_);
		((ListControl)qnibluFNNRwUSJJqwuKhznBpEpSe).SelectedIndex = 15;
		goMATErYXbdddcdsFeeGMmnCnKwt.Items.Clear();
		ComboBox.ObjectCollection objectCollection_4 = goMATErYXbdddcdsFeeGMmnCnKwt.Items;
		object_ = UnitFormatter.GetFrequencyUnits();
		objectCollection_4.AddRange(object_);
		((ListControl)goMATErYXbdddcdsFeeGMmnCnKwt).SelectedIndex = 15;
		((Control)XQTuiEMcFfKbWulGPigyTYFhUpVP).Text = UnitFormatter.FormatValue(AppSettings.Main.StartFrequency, 3, 0, bool_0: true, "Hz", bool_1: true);
		((Control)mybxqrthEpuDxoxwpCxnjDlNiOvaA).Text = UnitFormatter.FormatValue(AppSettings.Main.StopFrequency, 3, 0, bool_0: true, "Hz", bool_1: true);
		MNjAbwSDHwwAGfXcUlcvdXKStlmj.Text = AppSettings.Main.Samples.ToString();
		jUMXOsDgTqSmHrOCPQrBrwxALwoN.SelectedIndex = AppSettings.Main.Speed;
	}

	private void OnMeasurementProgress(object object_0, MeasurementProgressEventArgs njISvSQjmYOmlLRjOwzCxzBAbNcy_0)
	{
		if ((znwbhFrLzHCqUeMHLnLMljdIztOIA != null && znwbhFrLzHCqUeMHLnLMljdIztOIA.PAPXSYmUoEsXQrPLFLcQJEljPghg) || dAVcXdFlyCNUZzjIEMmUXCZIrQpNA[bRsqtWJQZcdJexKDAfLcICzyEYtHA] == null)
		{
			return;
		}
		List<DataSeries> object_1 = dAVcXdFlyCNUZzjIEMmUXCZIrQpNA[bRsqtWJQZcdJexKDAfLcICzyEYtHA];
		bool bool_ = false;
		try
		{
			Monitor.Enter(((object)object_1), ref bool_);
			for (int i = 1; i < dAVcXdFlyCNUZzjIEMmUXCZIrQpNA[bRsqtWJQZcdJexKDAfLcICzyEYtHA].Count; i++)
			{
				if (dAVcXdFlyCNUZzjIEMmUXCZIrQpNA[bRsqtWJQZcdJexKDAfLcICzyEYtHA][i - 1].GioAdmJAeFCNAotEhreuklqzFFTk[0].aHObJCevTxesdCNKgZOLKlsmpYtub <= njISvSQjmYOmlLRjOwzCxzBAbNcy_0.aHObJCevTxesdCNKgZOLKlsmpYtub && !(dAVcXdFlyCNUZzjIEMmUXCZIrQpNA[bRsqtWJQZcdJexKDAfLcICzyEYtHA][i].GioAdmJAeFCNAotEhreuklqzFFTk[0].aHObJCevTxesdCNKgZOLKlsmpYtub < njISvSQjmYOmlLRjOwzCxzBAbNcy_0.aHObJCevTxesdCNKgZOLKlsmpYtub))
				{
					nlJaTuKOZzrXBtSJBjilwBaGMeumA.UpdateView(dAVcXdFlyCNUZzjIEMmUXCZIrQpNA[bRsqtWJQZcdJexKDAfLcICzyEYtHA][i]);
					break;
				}
			}
		}
		finally
		{
			if (bool_)
			{
				Monitor.Exit(((object)object_1));
			}
		}
	}

	private SweepMeasurementWorker.hSODxIsDeZerEKXyJkQkTUJRBTsT GetSelectedSpeed()
	{
		return ((ListControl)jUMXOsDgTqSmHrOCPQrBrwxALwoN).SelectedIndex switch
		{
			0 => SweepMeasurementWorker.hSODxIsDeZerEKXyJkQkTUJRBTsT.Low, 
			1 => SweepMeasurementWorker.hSODxIsDeZerEKXyJkQkTUJRBTsT.Medium, 
			2 => SweepMeasurementWorker.hSODxIsDeZerEKXyJkQkTUJRBTsT.High, 
			_ => SweepMeasurementWorker.hSODxIsDeZerEKXyJkQkTUJRBTsT.Medium, 
		};
	}

	private double GetSelectedAmplitude()
	{
		return ((UnitOption)gIfeRigCWImUrMWLYVdfgwvSQeGkA.SelectedItem).GQoBAKAlGtmXHlVWDfuCMdfPDJgyA;
	}

	private int GetSamplesInput()
	{
		return int.Parse(((Control)MNjAbwSDHwwAGfXcUlcvdXKStlmj).Text);
	}

	private bool TryGetStartFrequency(out double double_0)
	{
		double_0 = 0.0;
		if (TRUojkFNrEeNYIxlBFQWcqtWIPdCb.Checked)
		{
			if (!UnitFormatter.TryParseFrequency(((Control)XQTuiEMcFfKbWulGPigyTYFhUpVP).Text, out double_0))
			{
				return false;
			}
		}
		else
		{
			if (!UnitFormatter.TryParseFrequency(((Control)qnibluFNNRwUSJJqwuKhznBpEpSe).Text, out var double_1))
			{
				return false;
			}
			if (!UnitFormatter.TryParseFrequency(((Control)goMATErYXbdddcdsFeeGMmnCnKwt).Text, out var double_2))
			{
				return false;
			}
			double_0 = double_1 - double_2 / 2.0;
		}
		return true;
	}

	private bool TryGetStopFrequency(out double double_0)
	{
		double_0 = 0.0;
		if (TRUojkFNrEeNYIxlBFQWcqtWIPdCb.Checked)
		{
			if (!UnitFormatter.TryParseFrequency(((Control)mybxqrthEpuDxoxwpCxnjDlNiOvaA).Text, out double_0))
			{
				return false;
			}
		}
		else
		{
			if (!UnitFormatter.TryParseFrequency(((Control)qnibluFNNRwUSJJqwuKhznBpEpSe).Text, out var double_1))
			{
				return false;
			}
			if (!UnitFormatter.TryParseFrequency(((Control)goMATErYXbdddcdsFeeGMmnCnKwt).Text, out var double_2))
			{
				return false;
			}
			double_0 = double_1 + double_2 / 2.0;
		}
		return true;
	}

	private void OnStartStopClick(object sender, EventArgs e)
	{
		if (znwbhFrLzHCqUeMHLnLMljdIztOIA != null && znwbhFrLzHCqUeMHLnLMljdIztOIA.PAPXSYmUoEsXQrPLFLcQJEljPghg)
		{
			if (znwbhFrLzHCqUeMHLnLMljdIztOIA != null)
			{
				znwbhFrLzHCqUeMHLnLMljdIztOIA.StartMeasurement();
			}
			return;
		}
		bool bool_ = phfmCijpnphVnfOPhMaxgKAyUAkt.Checked;
		if (!ValidateAndApplyFrequencyInputs(bool_, bool_1: false, bool_2: false))
		{
			MessageBox.Show("Invalid frequency settings", "Impedance Analyzer");
			return;
		}
		((Control)colWeUfLDkMQMkqhHwbYcRQdSIBi).Text = "Stop";
		((Control)JcjgwtPbCKULmXNkOaiabzMSXPDQ).Enabled = false;
		((Control)FUFBAwzyKqgLYtUEDScQSPYObpYt).Enabled = false;
	}

	private void DisableControlsDuringMeasurement()
	{
		((Control)TrCrvDfsVaRpGDgBgbJKdRmTioLm).Enabled = false;
		((Control)cRIboupUpvJfsdGBHlcLTGzacqAi).Enabled = false;
		((Control)qnibluFNNRwUSJJqwuKhznBpEpSe).Enabled = false;
		((Control)MNjAbwSDHwwAGfXcUlcvdXKStlmj).Enabled = false;
		((Control)goMATErYXbdddcdsFeeGMmnCnKwt).Enabled = false;
		((Control)XQTuiEMcFfKbWulGPigyTYFhUpVP).Enabled = false;
		((Control)mybxqrthEpuDxoxwpCxnjDlNiOvaA).Enabled = false;
		((Control)phfmCijpnphVnfOPhMaxgKAyUAkt).Enabled = false;
		((Control)hQNjXMLzOsDzFRhrtcDyIOzznrqu).Enabled = false;
		((Control)TRUojkFNrEeNYIxlBFQWcqtWIPdCb).Enabled = false;
		((Control)sVspHOAuCABbEGFflszjpoWtfKsG).Enabled = false;
		((Control)jUMXOsDgTqSmHrOCPQrBrwxALwoN).Enabled = false;
		((Control)msysgNkPEmzvpcfSupPgdPKJCxjhA).Enabled = false;
		((Control)fzJomdlBDxBRyAbgGpTmitoDVpCeA).Enabled = false;
		((Control)caFKQgEijIfiSJDwaWZIbsYeHHAe).Enabled = false;
		foreach (ThemedCheckBox item in YAbPGcKMEtwkqdNqnAMJiYZIvIjP)
		{
			((Control)item).Enabled = false;
		}
	}

	private void EnableControls()
	{
		((Control)TrCrvDfsVaRpGDgBgbJKdRmTioLm).Enabled = true;
		((Control)cRIboupUpvJfsdGBHlcLTGzacqAi).Enabled = true;
		((Control)qnibluFNNRwUSJJqwuKhznBpEpSe).Enabled = true;
		((Control)MNjAbwSDHwwAGfXcUlcvdXKStlmj).Enabled = true;
		((Control)goMATErYXbdddcdsFeeGMmnCnKwt).Enabled = true;
		((Control)XQTuiEMcFfKbWulGPigyTYFhUpVP).Enabled = true;
		((Control)mybxqrthEpuDxoxwpCxnjDlNiOvaA).Enabled = true;
		((Control)phfmCijpnphVnfOPhMaxgKAyUAkt).Enabled = true;
		((Control)hQNjXMLzOsDzFRhrtcDyIOzznrqu).Enabled = true;
		((Control)TRUojkFNrEeNYIxlBFQWcqtWIPdCb).Enabled = true;
		((Control)sVspHOAuCABbEGFflszjpoWtfKsG).Enabled = true;
		((Control)jUMXOsDgTqSmHrOCPQrBrwxALwoN).Enabled = true;
		((Control)msysgNkPEmzvpcfSupPgdPKJCxjhA).Enabled = true;
		((Control)fzJomdlBDxBRyAbgGpTmitoDVpCeA).Enabled = true;
		((Control)caFKQgEijIfiSJDwaWZIbsYeHHAe).Enabled = true;
		foreach (ThemedCheckBox item in YAbPGcKMEtwkqdNqnAMJiYZIvIjP)
		{
			((Control)item).Enabled = true;
		}
	}

	private bool ValidateAndApplyFrequencyInputs(bool bool_0, bool bool_1, bool bool_2)
	{
		bool flag = true;
		int num = GetSamplesInput();
		double double_ = GetSelectedAmplitude();
		if (!TryGetStartFrequency(out var double_2))
		{
			flag = false;
		}
		if (!TryGetStopFrequency(out var double_3))
		{
			flag = false;
		}
		if (flag && !(double_2 >= double_3 || double_2 < 1.0 || double_3 > 20000000.0))
		{
			if (TRUojkFNrEeNYIxlBFQWcqtWIPdCb.Checked)
			{
				((Control)qnibluFNNRwUSJJqwuKhznBpEpSe).Text = UnitFormatter.FormatValue((double_3 - double_2) / 2.0 + double_2, 3, 0, bool_0: true, "Hz", bool_1: true);
				((Control)goMATErYXbdddcdsFeeGMmnCnKwt).Text = UnitFormatter.FormatValue(double_3 - double_2, 3, 0, bool_0: true, "Hz", bool_1: true);
				TRUojkFNrEeNYIxlBFQWcqtWIPdCb.Checked = true;
			}
			else
			{
				((Control)XQTuiEMcFfKbWulGPigyTYFhUpVP).Text = UnitFormatter.FormatValue(double_2, 3, 0, bool_0: true, "Hz", bool_1: true);
				((Control)mybxqrthEpuDxoxwpCxnjDlNiOvaA).Text = UnitFormatter.FormatValue(double_3, 3, 0, bool_0: true, "Hz", bool_1: true);
				hQNjXMLzOsDzFRhrtcDyIOzznrqu.Checked = true;
			}
			yfMBtqObbHvSvUFvyFTmhEHvnqLXA.SetAxisRange(double_2, double_3, bool_0: true);
			List<DataSeries> object_ = dAVcXdFlyCNUZzjIEMmUXCZIrQpNA[bRsqtWJQZcdJexKDAfLcICzyEYtHA];
			bool bool_3 = false;
			try
			{
				Monitor.Enter(((object)object_), ref bool_3);
				dAVcXdFlyCNUZzjIEMmUXCZIrQpNA[bRsqtWJQZcdJexKDAfLcICzyEYtHA] = new List<DataSeries>();
			}
			finally
			{
				if (bool_3)
				{
					Monitor.Exit(((object)object_));
				}
			}
			NlNlSSBBdJttYZoTFVrxNuQYWrxe.Clear();
			NlNlSSBBdJttYZoTFVrxNuQYWrxe.AddRange(BuildComparisonTraces());
			jJNQQPNxUAdglhWlVSwpGlrwCNPW.Clear();
			jJNQQPNxUAdglhWlVSwpGlrwCNPW.AddRange(nlJaTuKOZzrXBtSJBjilwBaGMeumA.GetEnabledTraceDataList());
			yfMBtqObbHvSvUFvyFTmhEHvnqLXA.JqZIRWxazbJuCraUxihRsnmwThKA = true;
			if (double_2 != double_3 && num > 1)
			{
				double_2 *= 0.9;
				double_3 *= 1.1;
				if (double_2 < 1.0)
				{
					double_2 = 1.0;
				}
				if (double_3 > 20000000.0)
				{
					double_3 = 20000000.0;
				}
			}
			znwbhFrLzHCqUeMHLnLMljdIztOIA = new SweepMeasurementWorker(xrjKLQQuBftEdGWZGIAiDpnOidABA, double_2, double_3, num, double_, viQdbVBoSeoOqyoXXpSFTmOmsqRVA, bool_0: true, bool_0, bool_2, bool_1, GetSelectedSpeed());
			znwbhFrLzHCqUeMHLnLMljdIztOIA.xaauuQjgNuCbIlbPcZvnUPTIvHqs += OnBackgroundMeasurementFinished;
			znwbhFrLzHCqUeMHLnLMljdIztOIA.ByyRQiygBtVKCVgMkHlZzmKqAbap += OnMeasurementCompleted;
			znwbhFrLzHCqUeMHLnLMljdIztOIA.StopMeasurement();
			DisableControlsDuringMeasurement();
			return true;
		}
		return false;
	}

	private void OnMeasurementCompleted(object object_0, MeasurementCompletedEventArgs ytDSRLKBKLuNwRvxxiOxTQpOARyh_0)
	{
		foreach (TraceData item in jJNQQPNxUAdglhWlVSwpGlrwCNPW)
		{
			item.AddDataPoint(ytDSRLKBKLuNwRvxxiOxTQpOARyh_0.Series);
		}
		List<TraceData> arrgjzHYOWhVCSxnziiOBdzBHyQp = new List<TraceData>();
		arrgjzHYOWhVCSxnziiOBdzBHyQp.AddRange(NlNlSSBBdJttYZoTFVrxNuQYWrxe);
		arrgjzHYOWhVCSxnziiOBdzBHyQp.AddRange(jJNQQPNxUAdglhWlVSwpGlrwCNPW);
		List<DataSeries> object_1 = dAVcXdFlyCNUZzjIEMmUXCZIrQpNA[bRsqtWJQZcdJexKDAfLcICzyEYtHA];
		bool bool_ = false;
		try
		{
			Monitor.Enter(((object)object_1), ref bool_);
			AddOrReplaceSeries(ytDSRLKBKLuNwRvxxiOxTQpOARyh_0.Series);
			((Control)this).Invoke(((Delegate)(Action)delegate
			{
				yfMBtqObbHvSvUFvyFTmhEHvnqLXA.SetCursorPosition(ytDSRLKBKLuNwRvxxiOxTQpOARyh_0.Series.aHObJCevTxesdCNKgZOLKlsmpYtub);
				yfMBtqObbHvSvUFvyFTmhEHvnqLXA.UpdateTraces(arrgjzHYOWhVCSxnziiOBdzBHyQp);
				nlJaTuKOZzrXBtSJBjilwBaGMeumA.UpdateView(ytDSRLKBKLuNwRvxxiOxTQpOARyh_0.Series);
			}));
		}
		finally
		{
			if (bool_)
			{
				Monitor.Exit(((object)object_1));
			}
		}
	}

	private void AddOrReplaceSeries(DataSeries tuxmkENhMZAHmJEmfrIWkRcuOcGw_0)
	{
		DataSeries tuxmkENhMZAHmJEmfrIWkRcuOcGw2 = dAVcXdFlyCNUZzjIEMmUXCZIrQpNA[bRsqtWJQZcdJexKDAfLcICzyEYtHA].FirstOrDefault((DataSeries tuxmkENhMZAHmJEmfrIWkRcuOcGw3) => tuxmkENhMZAHmJEmfrIWkRcuOcGw3.aHObJCevTxesdCNKgZOLKlsmpYtub == tuxmkENhMZAHmJEmfrIWkRcuOcGw_0.aHObJCevTxesdCNKgZOLKlsmpYtub);
		if (tuxmkENhMZAHmJEmfrIWkRcuOcGw2 == null)
		{
			dAVcXdFlyCNUZzjIEMmUXCZIrQpNA[bRsqtWJQZcdJexKDAfLcICzyEYtHA].Add(tuxmkENhMZAHmJEmfrIWkRcuOcGw_0);
		}
		else
		{
			tuxmkENhMZAHmJEmfrIWkRcuOcGw2.GioAdmJAeFCNAotEhreuklqzFFTk = tuxmkENhMZAHmJEmfrIWkRcuOcGw_0.GioAdmJAeFCNAotEhreuklqzFFTk;
		}
	}

	private void OnBackgroundMeasurementFinished(object sender, EventArgs e)
	{
		((Control)this).Invoke(((Delegate)(Action)delegate
		{
			yfMBtqObbHvSvUFvyFTmhEHvnqLXA.JqZIRWxazbJuCraUxihRsnmwThKA = false;
		}));
		if (jbHbRyMONsxFSDCFjKLXaEYbtPrg)
		{
			if (!CWLlAQurtnTyZbDqUddSOpJTgCJdA)
			{
				MeasurementEngine.BuildCalibrationData(dAVcXdFlyCNUZzjIEMmUXCZIrQpNA[bRsqtWJQZcdJexKDAfLcICzyEYtHA], lEqLRoHxZzNZtIykWGHTWSblBtIA, viQdbVBoSeoOqyoXXpSFTmOmsqRVA);
				if (viQdbVBoSeoOqyoXXpSFTmOmsqRVA <= 0)
				{
					if (lEqLRoHxZzNZtIykWGHTWSblBtIA != MeasurementEngine.IBGMxvEZvtkwsKIWsqIJvhyohtbx.Open || viQdbVBoSeoOqyoXXpSFTmOmsqRVA != 0)
					{
						((Control)this).Invoke(((Delegate)(Action)delegate
						{
							if (((HlUuUxPFBTfjLjOWlHihkGDhgXdj == MeasurementEngine.RiOsnXEDLBcYZXjXGZyRHJHfuLGd.OpenShort) & (lEqLRoHxZzNZtIykWGHTWSblBtIA == MeasurementEngine.IBGMxvEZvtkwsKIWsqIJvhyohtbx.Short) & (viQdbVBoSeoOqyoXXpSFTmOmsqRVA == 0)) | ((HlUuUxPFBTfjLjOWlHihkGDhgXdj == MeasurementEngine.RiOsnXEDLBcYZXjXGZyRHJHfuLGd.OpenShortRef) & (lEqLRoHxZzNZtIykWGHTWSblBtIA == MeasurementEngine.IBGMxvEZvtkwsKIWsqIJvhyohtbx.Ref) & (viQdbVBoSeoOqyoXXpSFTmOmsqRVA == 0)))
							{
								MeasurementEngine.SaveCalibration();
								double double_ = 0.0;
								TryGetStartFrequency(out double_);
								AppSettings.Main.CalibrationStart = double_;
								TryGetStopFrequency(out double_);
								AppSettings.Main.CalibrationEnd = double_;
								StatusBarHelper.SetCalibrationText(AppSettings.Main.CalibrationStart, AppSettings.Main.CalibrationEnd);
								if (AppSettings.Main.UseActivePlugIn)
								{
									viQdbVBoSeoOqyoXXpSFTmOmsqRVA = 2;
								}
								else
								{
									viQdbVBoSeoOqyoXXpSFTmOmsqRVA = 0;
								}
								lEqLRoHxZzNZtIykWGHTWSblBtIA = MeasurementEngine.IBGMxvEZvtkwsKIWsqIJvhyohtbx.None;
								HlUuUxPFBTfjLjOWlHihkGDhgXdj = MeasurementEngine.RiOsnXEDLBcYZXjXGZyRHJHfuLGd.None;
								jbHbRyMONsxFSDCFjKLXaEYbtPrg = false;
								((Control)JcjgwtPbCKULmXNkOaiabzMSXPDQ).Text = "Calibrate";
								((Control)colWeUfLDkMQMkqhHwbYcRQdSIBi).Enabled = true;
								((Control)JcjgwtPbCKULmXNkOaiabzMSXPDQ).Enabled = true;
								((Control)FUFBAwzyKqgLYtUEDScQSPYObpYt).Enabled = true;
								EnableControls();
								phfmCijpnphVnfOPhMaxgKAyUAkt.Checked = true;
								AppSettings.Main.UseCalibration = true;
								AppSettings.SaveToConfig();
								MessageBox.Show(((IWin32Window)this), "Calibration complete", "Impedance Analyzer");
								dAVcXdFlyCNUZzjIEMmUXCZIrQpNA[bRsqtWJQZcdJexKDAfLcICzyEYtHA].Clear();
								UpdateTraces();
							}
							else
							{
								ReferenceResistorForm kyXKixqyFgCfQrHYGJpjJCoJvDZt = new ReferenceResistorForm();
								try
								{
									kyXKixqyFgCfQrHYGJpjJCoJvDZt.UpdateView(AppSettings.Main.Reference);
									if (((Form)kyXKixqyFgCfQrHYGJpjJCoJvDZt).ShowDialog(((IWin32Window)this)) == DialogResult.OK)
									{
										AppSettings.Main.Reference = kyXKixqyFgCfQrHYGJpjJCoJvDZt.GQoBAKAlGtmXHlVWDfuCMdfPDJgyA;
									}
								}
								finally
								{
									if (kyXKixqyFgCfQrHYGJpjJCoJvDZt != null)
									{
										((IDisposable)kyXKixqyFgCfQrHYGJpjJCoJvDZt).Dispose();
									}
								}
								lEqLRoHxZzNZtIykWGHTWSblBtIA = MeasurementEngine.IBGMxvEZvtkwsKIWsqIJvhyohtbx.Ref;
								if (AppSettings.Main.UseActivePlugIn)
								{
									viQdbVBoSeoOqyoXXpSFTmOmsqRVA = 2;
								}
								else
								{
									viQdbVBoSeoOqyoXXpSFTmOmsqRVA = 0;
								}
								ValidateAndApplyFrequencyInputs(bool_0: false, bool_1: false, bool_2: true);
							}
						}));
						return;
					}
					((Control)this).Invoke(((Delegate)(Action)delegate
					{
						MessageBox.Show(((IWin32Window)this), "Prepare for Shorted Probes Calibration", "Impedance Analyzer");
						lEqLRoHxZzNZtIykWGHTWSblBtIA = MeasurementEngine.IBGMxvEZvtkwsKIWsqIJvhyohtbx.Short;
						if (!AppSettings.Main.UseActivePlugIn)
						{
							viQdbVBoSeoOqyoXXpSFTmOmsqRVA = 0;
						}
						else
						{
							viQdbVBoSeoOqyoXXpSFTmOmsqRVA = 2;
						}
						ValidateAndApplyFrequencyInputs(bool_0: false, bool_1: false, bool_2: true);
					}));
				}
				else
				{
					((Control)this).Invoke(((Delegate)(Action)delegate
					{
						viQdbVBoSeoOqyoXXpSFTmOmsqRVA--;
						ValidateAndApplyFrequencyInputs(bool_0: false, bool_1: false, bool_2: true);
					}));
				}
			}
			else
			{
				if (AppSettings.Main.UseActivePlugIn)
				{
					viQdbVBoSeoOqyoXXpSFTmOmsqRVA = 2;
				}
				else
				{
					viQdbVBoSeoOqyoXXpSFTmOmsqRVA = 0;
				}
				lEqLRoHxZzNZtIykWGHTWSblBtIA = MeasurementEngine.IBGMxvEZvtkwsKIWsqIJvhyohtbx.None;
				HlUuUxPFBTfjLjOWlHihkGDhgXdj = MeasurementEngine.RiOsnXEDLBcYZXjXGZyRHJHfuLGd.None;
				MeasurementEngine.LoadCalibration();
				AppSettings.Main.CalibrationStart = double.NaN;
				AppSettings.Main.CalibrationEnd = double.NaN;
				AppSettings.SaveToConfig();
				StatusBarHelper.SetCalibrationText(AppSettings.Main.CalibrationStart, AppSettings.Main.CalibrationEnd);
				((Control)this).Invoke(((Delegate)(Action)delegate
				{
					((Control)JcjgwtPbCKULmXNkOaiabzMSXPDQ).Text = "Calibrate";
					MessageBox.Show(((IWin32Window)this), "Calibration aborted", "Impedance Analyzer");
					jbHbRyMONsxFSDCFjKLXaEYbtPrg = false;
					CWLlAQurtnTyZbDqUddSOpJTgCJdA = false;
					((Control)JcjgwtPbCKULmXNkOaiabzMSXPDQ).Enabled = true;
					((Control)colWeUfLDkMQMkqhHwbYcRQdSIBi).Enabled = true;
					((Control)FUFBAwzyKqgLYtUEDScQSPYObpYt).Enabled = true;
					EnableControls();
					phfmCijpnphVnfOPhMaxgKAyUAkt.Checked = false;
					dAVcXdFlyCNUZzjIEMmUXCZIrQpNA[bRsqtWJQZcdJexKDAfLcICzyEYtHA].Clear();
					UpdateTraces();
				}));
			}
			return;
		}
		((Control)this).Invoke(((Delegate)(Action)delegate
		{
			((Control)colWeUfLDkMQMkqhHwbYcRQdSIBi).Text = "Single";
			((Control)FUFBAwzyKqgLYtUEDScQSPYObpYt).Text = "Continuous";
			if (xrjKLQQuBftEdGWZGIAiDpnOidABA.QGhkwnKipLaVfMopEobeEaduQuTu)
			{
				((Control)colWeUfLDkMQMkqhHwbYcRQdSIBi).Enabled = true;
				((Control)JcjgwtPbCKULmXNkOaiabzMSXPDQ).Enabled = true;
				((Control)FUFBAwzyKqgLYtUEDScQSPYObpYt).Enabled = true;
			}
			EnableControls();
		}));
	}

	private void OnCalibrateClick(object sender, EventArgs e)
	{
		if (jbHbRyMONsxFSDCFjKLXaEYbtPrg)
		{
			CWLlAQurtnTyZbDqUddSOpJTgCJdA = true;
			if (znwbhFrLzHCqUeMHLnLMljdIztOIA != null)
			{
				znwbhFrLzHCqUeMHLnLMljdIztOIA.StartMeasurement();
			}
			return;
		}
		CalibrationModeForm ilaYOYwjTgwvqwGsaONgllyOMSah2 = new CalibrationModeForm();
		try
		{
			if (((Form)ilaYOYwjTgwvqwGsaONgllyOMSah2).ShowDialog() == DialogResult.OK)
			{
				((Control)JcjgwtPbCKULmXNkOaiabzMSXPDQ).Enabled = true;
				((Control)JcjgwtPbCKULmXNkOaiabzMSXPDQ).Text = "Cancel";
				((Control)colWeUfLDkMQMkqhHwbYcRQdSIBi).Enabled = false;
				((Control)FUFBAwzyKqgLYtUEDScQSPYObpYt).Enabled = false;
				sVspHOAuCABbEGFflszjpoWtfKsG.Checked = false;
				AppSettings.Main.UsePhaseCompensation = sVspHOAuCABbEGFflszjpoWtfKsG.Checked;
				if (!AppSettings.Main.UseActivePlugIn)
				{
					viQdbVBoSeoOqyoXXpSFTmOmsqRVA = 0;
				}
				else
				{
					viQdbVBoSeoOqyoXXpSFTmOmsqRVA = 2;
				}
				jbHbRyMONsxFSDCFjKLXaEYbtPrg = true;
				CWLlAQurtnTyZbDqUddSOpJTgCJdA = false;
				lEqLRoHxZzNZtIykWGHTWSblBtIA = MeasurementEngine.IBGMxvEZvtkwsKIWsqIJvhyohtbx.Open;
				HlUuUxPFBTfjLjOWlHihkGDhgXdj = (ilaYOYwjTgwvqwGsaONgllyOMSah2.alvMZOXaCcEahkYSDErRQEEEGVSSA ? MeasurementEngine.RiOsnXEDLBcYZXjXGZyRHJHfuLGd.OpenShort : MeasurementEngine.RiOsnXEDLBcYZXjXGZyRHJHfuLGd.OpenShortRef);
				MessageBox.Show(((IWin32Window)this), "Prepare for Open Probes Calibration", "Impedance Analyzer");
				if (ValidateAndApplyFrequencyInputs(bool_0: false, bool_1: false, bool_2: true))
				{
					MeasurementEngine.LoadCalibration();
					AppSettings.Main.CalibrationStart = double.NaN;
					AppSettings.Main.CalibrationEnd = double.NaN;
					AppSettings.SaveToConfig();
					StatusBarHelper.SetCalibrationText(AppSettings.Main.CalibrationStart, AppSettings.Main.CalibrationEnd);
				}
				else
				{
					MessageBox.Show(((IWin32Window)this), "Invalid frequency settings, calibration aborted", "Impedance Analyzer");
					jbHbRyMONsxFSDCFjKLXaEYbtPrg = false;
					((Control)JcjgwtPbCKULmXNkOaiabzMSXPDQ).Enabled = true;
					((Control)colWeUfLDkMQMkqhHwbYcRQdSIBi).Enabled = true;
					((Control)FUFBAwzyKqgLYtUEDScQSPYObpYt).Enabled = true;
				}
			}
		}
		finally
		{
			if (ilaYOYwjTgwvqwGsaONgllyOMSah2 != null)
			{
				((IDisposable)ilaYOYwjTgwvqwGsaONgllyOMSah2).Dispose();
			}
		}
	}

	private void OnToggleTracePanelClick(object sender, EventArgs e)
	{
		if (((Control)yAzdNRdEAvocmvHfdMLKZRodkzNW).Width > TraceSettingsRow.dIhiwGftHvfHLZjlamNBXCZXhqom + 22)
		{
			((Control)yAzdNRdEAvocmvHfdMLKZRodkzNW).Width = (TraceSettingsRow.dIhiwGftHvfHLZjlamNBXCZXhqom + 22);
			((Control)nmVKZFIXdWXLRiKfjMkjMIRZzkNj).Text = "<<<<";
			nlJaTuKOZzrXBtSJBjilwBaGMeumA.CollapseTraceRows();
		}
		else
		{
			((Control)yAzdNRdEAvocmvHfdMLKZRodkzNW).Width = (TraceSettingsRow.XFgLAHOJbBCnBjAnHzItwLYqtzed + 22);
			((Control)nmVKZFIXdWXLRiKfjMkjMIRZzkNj).Text = ">>>>";
			nlJaTuKOZzrXBtSJBjilwBaGMeumA.ExpandTraceRows();
		}
	}

	private void OnPhaseCompensationChanged(object sender, EventArgs e)
	{
		AppSettings.Main.UsePhaseCompensation = sVspHOAuCABbEGFflszjpoWtfKsG.Checked;
		AppSettings.SaveToConfig();
	}

	private void OnUseCalibrationChanged(object sender, EventArgs e)
	{
		AppSettings.Main.UseCalibration = phfmCijpnphVnfOPhMaxgKAyUAkt.Checked;
		AppSettings.SaveToConfig();
	}

	private void OnAmplitudeChanged(object sender, EventArgs e)
	{
		AppSettings.Main.MaxAmplitudeIndex = ((ListControl)gIfeRigCWImUrMWLYVdfgwvSQeGkA).SelectedIndex;
		AppSettings.SaveToConfig();
	}

	private void OnContinuousClick(object sender, EventArgs e)
	{
		if (znwbhFrLzHCqUeMHLnLMljdIztOIA != null && znwbhFrLzHCqUeMHLnLMljdIztOIA.PAPXSYmUoEsXQrPLFLcQJEljPghg)
		{
			if (znwbhFrLzHCqUeMHLnLMljdIztOIA != null)
			{
				znwbhFrLzHCqUeMHLnLMljdIztOIA.StartMeasurement();
			}
			return;
		}
		bool bool_ = phfmCijpnphVnfOPhMaxgKAyUAkt.Checked;
		if (ValidateAndApplyFrequencyInputs(bool_, bool_1: true, bool_2: false))
		{
			((Control)FUFBAwzyKqgLYtUEDScQSPYObpYt).Text = "Stop";
			((Control)JcjgwtPbCKULmXNkOaiabzMSXPDQ).Enabled = false;
			((Control)colWeUfLDkMQMkqhHwbYcRQdSIBi).Enabled = false;
		}
		else
		{
			MessageBox.Show("Invalid frequency settings", "Impedance Analyzer");
		}
	}

	private void OnShunt1LimitChanged(object sender, EventArgs e)
	{
		double result = 0.0;
		if (double.TryParse(((Control)TrCrvDfsVaRpGDgBgbJKdRmTioLm).Text, out result))
		{
			AppSettings.Main.Shunt1Limit = result;
			AppSettings.SaveToConfig();
		}
	}

	private void OnShunt2LimitChanged(object sender, EventArgs e)
	{
		double result = 0.0;
		if (double.TryParse(((Control)cRIboupUpvJfsdGBHlcLTGzacqAi).Text, out result))
		{
			AppSettings.Main.Shunt2Limit = result;
			AppSettings.SaveToConfig();
		}
	}

	private void OnExportCsvClick(object sender, EventArgs e)
	{
		if (dAVcXdFlyCNUZzjIEMmUXCZIrQpNA[bRsqtWJQZcdJexKDAfLcICzyEYtHA] != null && dAVcXdFlyCNUZzjIEMmUXCZIrQpNA[bRsqtWJQZcdJexKDAfLcICzyEYtHA].Count != 0)
		{
			SaveFileDialog saveFileDialog = new SaveFileDialog();
			try
			{
				((FileDialog)saveFileDialog).DefaultExt = "csv";
				((FileDialog)saveFileDialog).FileName = "impedance";
				((FileDialog)saveFileDialog).Title = "Export data to CSV";
				saveFileDialog.OverwritePrompt = true;
				if (((CommonDialog)saveFileDialog).ShowDialog(((IWin32Window)this)) == DialogResult.OK)
				{
					if (File.Exists(((FileDialog)saveFileDialog).FileName))
					{
						File.Delete(((FileDialog)saveFileDialog).FileName);
					}
					ExportCsv(((FileDialog)saveFileDialog).FileName);
				}
				return;
			}
			finally
			{
				if (saveFileDialog != null)
				{
					((IDisposable)saveFileDialog).Dispose();
				}
			}
		}
		MessageBox.Show("Nothing to export", "Impedance Analyzer");
	}

	private void ExportCsv(string string_0)
	{
		if (dAVcXdFlyCNUZzjIEMmUXCZIrQpNA[bRsqtWJQZcdJexKDAfLcICzyEYtHA] == null || dAVcXdFlyCNUZzjIEMmUXCZIrQpNA[bRsqtWJQZcdJexKDAfLcICzyEYtHA].Count == 0)
		{
			return;
		}
		StreamWriter streamWriter = File.CreateText(string_0);
		try
		{
			string string_1 = ("Description:" + HttpUtility.UrlEncode(abOOpDsRkYbESyfjTFNDBsuqktycb[bRsqtWJQZcdJexKDAfLcICzyEYtHA]));
			((TextWriter)streamWriter).WriteLine(string_1);
			string[] string_2 = (from aaSxhnEtShaKErJkhuzEQsgTyVOe_0 in dAVcXdFlyCNUZzjIEMmUXCZIrQpNA[bRsqtWJQZcdJexKDAfLcICzyEYtHA][0].GioAdmJAeFCNAotEhreuklqzFFTk
				where aaSxhnEtShaKErJkhuzEQsgTyVOe_0.aWOoYqNDDpgZyuVOKhqPhiUvLvOJ >= 0
				select aaSxhnEtShaKErJkhuzEQsgTyVOe_0.Identity).ToArray();
			string string_3 = string.Join(",", string_2);
			((TextWriter)streamWriter).WriteLine(string_3);
			foreach (DataSeries item in dAVcXdFlyCNUZzjIEMmUXCZIrQpNA[bRsqtWJQZcdJexKDAfLcICzyEYtHA])
			{
				double[] values = (from aaSxhnEtShaKErJkhuzEQsgTyVOe_0 in item.GioAdmJAeFCNAotEhreuklqzFFTk
					where aaSxhnEtShaKErJkhuzEQsgTyVOe_0.aWOoYqNDDpgZyuVOKhqPhiUvLvOJ >= 0
					select aaSxhnEtShaKErJkhuzEQsgTyVOe_0.GQoBAKAlGtmXHlVWDfuCMdfPDJgyA).ToArray();
				string string_4 = string.Join(",", values);
				((TextWriter)streamWriter).WriteLine(string_4);
			}
			((TextWriter)streamWriter).Flush();
		}
		finally
		{
			if (streamWriter != null)
			{
				((IDisposable)streamWriter).Dispose();
			}
		}
	}

	private void OnImportCsvClick(object sender, EventArgs e)
	{
		OpenFileDialog openFileDialog = new OpenFileDialog();
		try
		{
			((FileDialog)openFileDialog).DefaultExt = "csv";
			((FileDialog)openFileDialog).Title = "Import CSV";
			if (((CommonDialog)openFileDialog).ShowDialog(((IWin32Window)this)) == DialogResult.OK)
			{
				string string_;
				List<DataSeries> list = ImportCsv(((FileDialog)openFileDialog).FileName, out string_);
				dAVcXdFlyCNUZzjIEMmUXCZIrQpNA[bRsqtWJQZcdJexKDAfLcICzyEYtHA] = list;
				abOOpDsRkYbESyfjTFNDBsuqktycb[bRsqtWJQZcdJexKDAfLcICzyEYtHA] = string_;
				yfMBtqObbHvSvUFvyFTmhEHvnqLXA.SetAxisRange(list.Min((DataSeries tuxmkENhMZAHmJEmfrIWkRcuOcGw_0) => tuxmkENhMZAHmJEmfrIWkRcuOcGw_0.aHObJCevTxesdCNKgZOLKlsmpYtub) * 1.111111, list.Max((DataSeries tuxmkENhMZAHmJEmfrIWkRcuOcGw_0) => tuxmkENhMZAHmJEmfrIWkRcuOcGw_0.aHObJCevTxesdCNKgZOLKlsmpYtub) * 0.9090909, bool_0: true);
				((Control)riSaBalyaIUNLRNniNbfKbUzKPYo).Text = string_;
				nlJaTuKOZzrXBtSJBjilwBaGMeumA.UpdateView(list[0]);
				UpdateTraces();
			}
		}
		finally
		{
			if (openFileDialog != null)
			{
				((IDisposable)openFileDialog).Dispose();
			}
		}
	}

	private List<DataSeries> ImportCsv(string string_0, out string string_1)
	{
		List<DataSeries> list = new List<DataSeries>();
		StreamReader streamReader = File.OpenText(string_0);
		try
		{
			string string_2 = ((TextReader)streamReader).ReadLine();
			if (!string_2.StartsWith("Description:"))
			{
				string_1 = Path.GetFileNameWithoutExtension(string_0);
			}
			else
			{
				string_1 = HttpUtility.UrlDecode(string_2.Substring(12));
				string_2 = ((TextReader)streamReader).ReadLine();
			}
			List<string> list2 = string_2.Split((new char[1] { ',' })).ToList();
			while (!streamReader.EndOfStream)
			{
				DataSeries tuxmkENhMZAHmJEmfrIWkRcuOcGw2 = new DataSeries();
				string_2 = ((TextReader)streamReader).ReadLine();
				List<string> list3 = string_2.Split((new char[1] { ',' })).ToList();
				for (int i = 0; i < list3.Count; i++)
				{
					tuxmkENhMZAHmJEmfrIWkRcuOcGw2.GioAdmJAeFCNAotEhreuklqzFFTk.Add(CreateDataItemByIdentity(list2[i], 0.0, Convert.ToDouble(list3[i])));
				}
				tuxmkENhMZAHmJEmfrIWkRcuOcGw2.aHObJCevTxesdCNKgZOLKlsmpYtub = tuxmkENhMZAHmJEmfrIWkRcuOcGw2.GioAdmJAeFCNAotEhreuklqzFFTk.Where((DataItem aaSxhnEtShaKErJkhuzEQsgTyVOe_0) => (aaSxhnEtShaKErJkhuzEQsgTyVOe_0.Identity == "Frequency")).FirstOrDefault().GQoBAKAlGtmXHlVWDfuCMdfPDJgyA;
				foreach (DataItem item in tuxmkENhMZAHmJEmfrIWkRcuOcGw2.GioAdmJAeFCNAotEhreuklqzFFTk)
				{
					item.aHObJCevTxesdCNKgZOLKlsmpYtub = tuxmkENhMZAHmJEmfrIWkRcuOcGw2.aHObJCevTxesdCNKgZOLKlsmpYtub;
				}
				list.Add(tuxmkENhMZAHmJEmfrIWkRcuOcGw2);
			}
			return list;
		}
		finally
		{
			if (streamReader != null)
			{
				((IDisposable)streamReader).Dispose();
			}
		}
	}

	private DataItem CreateDataItemByIdentity(string string_0, double double_0, double double_1)
	{
		switch (StringHash.ComputeFnv1aHash(string_0))
		{
		case 1614811524u:
			if ((string_0 == "SeriesInductance"))
			{
				return new DataItem(double_0, double_1, "SeriesInductance", "H", "Ls", 1);
			}
			break;
		case 1304009052u:
			if ((string_0 == "RefVoltagePeakPeak"))
			{
				return new DataItem(double_0, double_1, "RefVoltagePeakPeak", "Vpp", "Ref", 3);
			}
			break;
		case 1235862979u:
			if ((string_0 == "ParallelResistance"))
			{
				return new DataItem(double_0, double_1, "ParallelResistance", "\u03a9", "Rp", 2);
			}
			break;
		case 2069990259u:
			if ((string_0 == "Impedance"))
			{
				return new DataItem(double_0, double_1, "Impedance", "\u03a9", "|Z|", 0);
			}
			break;
		case 1699492114u:
			if ((string_0 == "RefReal"))
			{
				return new DataItem(double_0, double_1, "RefReal", string.Empty, "RefReal", 4);
			}
			break;
		case 2129231573u:
			if ((string_0 == "SeriesResistance"))
			{
				return new DataItem(double_0, double_1, "SeriesResistance", "\u03a9", "Rs", 1);
			}
			break;
		case 2136279596u:
			if ((string_0 == "DutVoltagePeakPeak"))
			{
				return new DataItem(double_0, double_1, "DutVoltagePeakPeak", "Vpp", "Dut", 3);
			}
			break;
		case 244786350u:
			if ((string_0 == "SeriesCapacitance"))
			{
				return new DataItem(double_0, double_1, "SeriesCapacitance", "F", "Cs", 1);
			}
			break;
		case 350577679u:
			if ((string_0 == "ImpedanceReal"))
			{
				return new DataItem(double_0, double_1, "ImpedanceReal", string.Empty, "Zreal", 4);
			}
			break;
		case 377317314u:
			if ((string_0 == "dutReal"))
			{
				return new DataItem(double_0, double_1, "dutReal", string.Empty, "DutReal", 4);
			}
			break;
		case 671649908u:
			if ((string_0 == "ImpedanceImaginary"))
			{
				return new DataItem(double_0, double_1, "ImpedanceImaginary", string.Empty, "Z imag", 4);
			}
			break;
		case 897923501u:
			if ((string_0 == "QSeriesInductance"))
			{
				return new DataItem(double_0, double_1, "QSeriesInductance", string.Empty, "Q", 1);
			}
			break;
		case 1088273046u:
			if ((string_0 == "CurrentPeakPeak"))
			{
				return new DataItem(double_0, double_1, "CurrentPeakPeak", "App", "I", 3);
			}
			break;
		case 3979438145u:
			if ((string_0 == "DissipationFactor"))
			{
				return new DataItem(double_0, double_1, "DissipationFactor", string.Empty, "D", 1);
			}
			break;
		case 4144213611u:
			if ((string_0 == "RefImaginary"))
			{
				return new DataItem(double_0, double_1, "RefImaginary", string.Empty, "RefImag", 4);
			}
			break;
		case 3911679940u:
			if ((string_0 == "ImpedanceNoCal"))
			{
				return new DataItem(double_0, double_1, "ImpedanceNoCal", "\u03a9", "|Z|", -1);
			}
			break;
		case 3769533881u:
			if ((string_0 == "ParallelConductance"))
			{
				return new DataItem(double_0, double_1, "ParallelConductance", "S", "Gp", 2);
			}
			break;
		case 3060057350u:
			if ((string_0 == "ParallelInductance"))
			{
				return new DataItem(double_0, double_1, "ParallelInductance", "H", "Lp", 2);
			}
			break;
		case 3732249883u:
			if ((string_0 == "Shunt"))
			{
				return new DataItem(double_0, double_1, "Shunt", "\u03a9", "Shunt", 3);
			}
			break;
		case 3231412406u:
			if ((string_0 == "DutVoltageRms"))
			{
				return new DataItem(double_0, double_1, "DutVoltageRms", "Vrms", "Dut", 3);
			}
			break;
		case 2560383444u:
			if ((string_0 == "ParallelSusceptance"))
			{
				return new DataItem(double_0, double_1, "ParallelSusceptance", "S", "Bp", 2);
			}
			break;
		case 2833102444u:
			if ((string_0 == "ParallelCapacitance"))
			{
				return new DataItem(double_0, double_1, "ParallelCapacitance", "F", "Cp", 2);
			}
			break;
		case 3003893531u:
			if ((string_0 == "dutImaginary"))
			{
				return new DataItem(double_0, double_1, "dutImaginary", string.Empty, "DutImag", 4);
			}
			break;
		case 2918522264u:
			if ((string_0 == "Phase"))
			{
				return new DataItem(double_0, double_1, "Phase", "\u00b0", "Phase", 0);
			}
			break;
		case 2491134086u:
			if ((string_0 == "RefVoltageRms"))
			{
				return new DataItem(double_0, double_1, "RefVoltageRms", "Vrms", "Ref", 3);
			}
			break;
		case 2535283928u:
			if ((string_0 == "SeriesReactance"))
			{
				return new DataItem(double_0, double_1, "SeriesReactance", "\u03a9", "Xs", 1);
			}
			break;
		case 2375157409u:
			if ((string_0 == "Frequency"))
			{
				return new DataItem(double_0, double_1, "Frequency", "Hz", "Freq", 0);
			}
			break;
		}
		return new DataItem(double_0, double_1, string_0, string_0, string_0, 6);
	}

	private void OnClearAllClick(object sender, EventArgs e)
	{
		foreach (List<DataSeries> item in dAVcXdFlyCNUZzjIEMmUXCZIrQpNA)
		{
			item.Clear();
		}
		for (int i = 0; i < 8; i++)
		{
			abOOpDsRkYbESyfjTFNDBsuqktycb[i] = string.Empty;
		}
		foreach (ThemedCheckBox item2 in YAbPGcKMEtwkqdNqnAMJiYZIvIjP)
		{
			if (((CheckBox)item2).CheckState == CheckState.Indeterminate)
			{
				((CheckBox)item2).CheckState = CheckState.Unchecked;
			}
		}
		UpdateTraces();
	}

	private void OnFormLoadEmpty(object sender, EventArgs e)
	{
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
		fzJomdlBDxBRyAbgGpTmitoDVpCeA = new Button();
		WlTPYcdegrDaBbNDiHTLyUVWfVnrA = new Label();
		EefEenfBPMZFlqMraozVuLzYxPpF = new Label();
		XcwoPKQtnwObCBuHqCWgfYmCAEUM = new Label();
		hynTgjagoXrizrkJvqgPyaNCwOAu = new Label();
		vWnEgDZltXaHgpyERHVOFpldieVC = new GroupBox();
		hQNjXMLzOsDzFRhrtcDyIOzznrqu = new RadioButton();
		TRUojkFNrEeNYIxlBFQWcqtWIPdCb = new RadioButton();
		mybxqrthEpuDxoxwpCxnjDlNiOvaA = new ComboBox();
		qnibluFNNRwUSJJqwuKhznBpEpSe = new ComboBox();
		goMATErYXbdddcdsFeeGMmnCnKwt = new ComboBox();
		XQTuiEMcFfKbWulGPigyTYFhUpVP = new ComboBox();
		vJRTvGUFXodeGGoiRpMWUaZpBOLvA = new GroupBox();
		IfwRXVmktiFvlHBhuxpHvZRjjJQQ = new Label();
		gIfeRigCWImUrMWLYVdfgwvSQeGkA = new ComboBox();
		oAwNNJtdjcClRqVtuNyEbbIgtjCO = new Label();
		JcjgwtPbCKULmXNkOaiabzMSXPDQ = new Button();
		colWeUfLDkMQMkqhHwbYcRQdSIBi = new Button();
		FUFBAwzyKqgLYtUEDScQSPYObpYt = new Button();
		UowbvSABJwEkOVKXFypDxYVjeoPsA = new Label();
		TrCrvDfsVaRpGDgBgbJKdRmTioLm = new TextBox();
		XObRSXaelgbxxGPFrbriNMRrHLgab = new GroupBox();
		YvSqXHvgLVmmIUBpSSCoaCUNcHFeA = new Label();
		EObhRdUENRKuMIHTBSLbONzzNqzc = new Label();
		jUMXOsDgTqSmHrOCPQrBrwxALwoN = new ComboBox();
		cRIboupUpvJfsdGBHlcLTGzacqAi = new TextBox();
		WTJLuxmszdzOVwnDpLteiPXIVwAC = new Label();
		wZFEtrkRijMsJFQlqHyabZcKqOyIA = new Label();
		sVspHOAuCABbEGFflszjpoWtfKsG = new CheckBox();
		phfmCijpnphVnfOPhMaxgKAyUAkt = new CheckBox();
		NzKeKnvlbiMdynvpmQKqdRDQlLzo = new Label();
		MNjAbwSDHwwAGfXcUlcvdXKStlmj = new ComboBox();
		sAEXVpZMMZDhJcMFmsrprqtpbrIM = new Panel();
		msysgNkPEmzvpcfSupPgdPKJCxjhA = new Button();
		caFKQgEijIfiSJDwaWZIbsYeHHAe = new Button();
		WNFakCvRWNqGETLFBAOwCbZNJypDA = new ThemedCheckBox();
		hYCazoAYdtqzEdBkUQQhLrXmMlrab = new ThemedCheckBox();
		vuMIZNbDFRWhtHMFmeBLcFPyVmeV = new ThemedCheckBox();
		KgJBWlETPCakfukaJwAjMfCTVqxKA = new ThemedCheckBox();
		EjDOCmejrCfOsJSvJqnJcyNqmEjf = new ThemedCheckBox();
		iTJmrJwOYCxBlCPAjSKqyoxXtMSm = new ThemedCheckBox();
		vOtEdCIeUxpzHAJSmhtVXsvEZzVGA = new ThemedCheckBox();
		okSzGLEbxzGrRGsIdSovKmkIVUYtA = new ThemedCheckBox();
		yAzdNRdEAvocmvHfdMLKZRodkzNW = new Panel();
		nlJaTuKOZzrXBtSJBjilwBaGMeumA = new DataItemList();
		KreaiyWFQvxxCuBpBRgadFPHXMbh = new TabControl();
		IVRNksekZwDYvhYLhPBfNDftiFnYA = new TabPage();
		riSaBalyaIUNLRNniNbfKbUzKPYo = new TextBox();
		SgROWMsQegmUCIIPZenudQbUWzADA = new TabPage();
		xIFNvUamwvpWPwYqHqcfSqKUoHob = new DeviceStatusView();
		dRpyPkDcWgbXURXtUgGATuTrqpGp = new Panel();
		nmVKZFIXdWXLRiKfjMkjMIRZzkNj = new Button();
		bRLiDAWppDTvGKNmUDTBoRPYgqxJ = new ToolTip(IFZNpzLrrzrOgYPzIrCsfknISoCu);
		yfMBtqObbHvSvUFvyFTmhEHvnqLXA = new ImpedanceChart();
		((Control)vWnEgDZltXaHgpyERHVOFpldieVC).SuspendLayout();
		((Control)vJRTvGUFXodeGGoiRpMWUaZpBOLvA).SuspendLayout();
		((Control)XObRSXaelgbxxGPFrbriNMRrHLgab).SuspendLayout();
		((Control)sAEXVpZMMZDhJcMFmsrprqtpbrIM).SuspendLayout();
		((Control)yAzdNRdEAvocmvHfdMLKZRodkzNW).SuspendLayout();
		((Control)KreaiyWFQvxxCuBpBRgadFPHXMbh).SuspendLayout();
		((Control)IVRNksekZwDYvhYLhPBfNDftiFnYA).SuspendLayout();
		((Control)SgROWMsQegmUCIIPZenudQbUWzADA).SuspendLayout();
		((Control)this).SuspendLayout();
		((Control)fzJomdlBDxBRyAbgGpTmitoDVpCeA).BackColor = Color.White;
		((ButtonBase)fzJomdlBDxBRyAbgGpTmitoDVpCeA).FlatAppearance.BorderColor = Color.Black;
		((ButtonBase)fzJomdlBDxBRyAbgGpTmitoDVpCeA).FlatAppearance.MouseOverBackColor = Color.FromArgb(224, 224, 224);
		((ButtonBase)fzJomdlBDxBRyAbgGpTmitoDVpCeA).FlatStyle = FlatStyle.Flat;
		((Control)fzJomdlBDxBRyAbgGpTmitoDVpCeA).Font = new Font("Microsoft Sans Serif", 8.25f);
		fzJomdlBDxBRyAbgGpTmitoDVpCeA.Location = new Point(507, 86);
		fzJomdlBDxBRyAbgGpTmitoDVpCeA.Margin = new Padding(3, 2, 3, 2);
		fzJomdlBDxBRyAbgGpTmitoDVpCeA.Name = "buttonExport";
		fzJomdlBDxBRyAbgGpTmitoDVpCeA.Size = new Size(69, 31);
		fzJomdlBDxBRyAbgGpTmitoDVpCeA.TabIndex = 42;
		fzJomdlBDxBRyAbgGpTmitoDVpCeA.Text = "Export";
		bRLiDAWppDTvGKNmUDTBoRPYgqxJ.SetToolTip(fzJomdlBDxBRyAbgGpTmitoDVpCeA, "Export active memory to CSV");
		fzJomdlBDxBRyAbgGpTmitoDVpCeA.UseVisualStyleBackColor = false;
		fzJomdlBDxBRyAbgGpTmitoDVpCeA.Click += OnExportCsvClick;
		WlTPYcdegrDaBbNDiHTLyUVWfVnrA.AutoSize = true;
		WlTPYcdegrDaBbNDiHTLyUVWfVnrA.Location = new Point(231, 49);
		WlTPYcdegrDaBbNDiHTLyUVWfVnrA.Name = "label4";
		WlTPYcdegrDaBbNDiHTLyUVWfVnrA.Size = new Size(45, 17);
		WlTPYcdegrDaBbNDiHTLyUVWfVnrA.TabIndex = 13;
		WlTPYcdegrDaBbNDiHTLyUVWfVnrA.Text = "Span:";
		EefEenfBPMZFlqMraozVuLzYxPpF.AutoSize = true;
		EefEenfBPMZFlqMraozVuLzYxPpF.Location = new Point(231, 22);
		EefEenfBPMZFlqMraozVuLzYxPpF.Name = "label3";
		EefEenfBPMZFlqMraozVuLzYxPpF.Size = new Size(41, 17);
		EefEenfBPMZFlqMraozVuLzYxPpF.TabIndex = 12;
		EefEenfBPMZFlqMraozVuLzYxPpF.Text = "Stop:";
		XcwoPKQtnwObCBuHqCWgfYmCAEUM.AutoSize = true;
		XcwoPKQtnwObCBuHqCWgfYmCAEUM.Location = new Point(29, 49);
		XcwoPKQtnwObCBuHqCWgfYmCAEUM.Name = "label2";
		XcwoPKQtnwObCBuHqCWgfYmCAEUM.Size = new Size(54, 17);
		XcwoPKQtnwObCBuHqCWgfYmCAEUM.TabIndex = 11;
		XcwoPKQtnwObCBuHqCWgfYmCAEUM.Text = "Center:";
		hynTgjagoXrizrkJvqgPyaNCwOAu.AutoSize = true;
		hynTgjagoXrizrkJvqgPyaNCwOAu.Location = new Point(29, 22);
		hynTgjagoXrizrkJvqgPyaNCwOAu.Name = "label1";
		hynTgjagoXrizrkJvqgPyaNCwOAu.Size = new Size(42, 17);
		hynTgjagoXrizrkJvqgPyaNCwOAu.TabIndex = 10;
		hynTgjagoXrizrkJvqgPyaNCwOAu.Text = "Start:";
		vWnEgDZltXaHgpyERHVOFpldieVC.Controls.Add(WlTPYcdegrDaBbNDiHTLyUVWfVnrA);
		vWnEgDZltXaHgpyERHVOFpldieVC.Controls.Add(EefEenfBPMZFlqMraozVuLzYxPpF);
		vWnEgDZltXaHgpyERHVOFpldieVC.Controls.Add(XcwoPKQtnwObCBuHqCWgfYmCAEUM);
		vWnEgDZltXaHgpyERHVOFpldieVC.Controls.Add(hynTgjagoXrizrkJvqgPyaNCwOAu);
		vWnEgDZltXaHgpyERHVOFpldieVC.Controls.Add(hQNjXMLzOsDzFRhrtcDyIOzznrqu);
		vWnEgDZltXaHgpyERHVOFpldieVC.Controls.Add(TRUojkFNrEeNYIxlBFQWcqtWIPdCb);
		vWnEgDZltXaHgpyERHVOFpldieVC.Controls.Add(mybxqrthEpuDxoxwpCxnjDlNiOvaA);
		vWnEgDZltXaHgpyERHVOFpldieVC.Controls.Add(qnibluFNNRwUSJJqwuKhznBpEpSe);
		vWnEgDZltXaHgpyERHVOFpldieVC.Controls.Add(goMATErYXbdddcdsFeeGMmnCnKwt);
		vWnEgDZltXaHgpyERHVOFpldieVC.Controls.Add(XQTuiEMcFfKbWulGPigyTYFhUpVP);
		vWnEgDZltXaHgpyERHVOFpldieVC.FlatStyle = FlatStyle.Flat;
		vWnEgDZltXaHgpyERHVOFpldieVC.Location = new Point(3, 2);
		vWnEgDZltXaHgpyERHVOFpldieVC.Margin = new Padding(3, 2, 3, 2);
		vWnEgDZltXaHgpyERHVOFpldieVC.Name = "groupBox1";
		vWnEgDZltXaHgpyERHVOFpldieVC.Padding = new Padding(3, 2, 3, 2);
		vWnEgDZltXaHgpyERHVOFpldieVC.Size = new Size(427, 79);
		vWnEgDZltXaHgpyERHVOFpldieVC.TabIndex = 28;
		vWnEgDZltXaHgpyERHVOFpldieVC.TabStop = false;
		vWnEgDZltXaHgpyERHVOFpldieVC.Text = "Frequency";
		hQNjXMLzOsDzFRhrtcDyIOzznrqu.AutoSize = true;
		hQNjXMLzOsDzFRhrtcDyIOzznrqu.FlatStyle = FlatStyle.Flat;
		hQNjXMLzOsDzFRhrtcDyIOzznrqu.Location = new Point(5, 49);
		hQNjXMLzOsDzFRhrtcDyIOzznrqu.Margin = new Padding(3, 2, 3, 2);
		hQNjXMLzOsDzFRhrtcDyIOzznrqu.Name = "radioButtonCenterSpan";
		hQNjXMLzOsDzFRhrtcDyIOzznrqu.Size = new Size(16, 15);
		hQNjXMLzOsDzFRhrtcDyIOzznrqu.TabIndex = 9;
		hQNjXMLzOsDzFRhrtcDyIOzznrqu.UseVisualStyleBackColor = true;
		TRUojkFNrEeNYIxlBFQWcqtWIPdCb.AutoSize = true;
		TRUojkFNrEeNYIxlBFQWcqtWIPdCb.Checked = true;
		TRUojkFNrEeNYIxlBFQWcqtWIPdCb.FlatStyle = FlatStyle.Flat;
		TRUojkFNrEeNYIxlBFQWcqtWIPdCb.Location = new Point(5, 22);
		TRUojkFNrEeNYIxlBFQWcqtWIPdCb.Margin = new Padding(3, 2, 3, 2);
		TRUojkFNrEeNYIxlBFQWcqtWIPdCb.Name = "radioButtonStartStop";
		TRUojkFNrEeNYIxlBFQWcqtWIPdCb.Size = new Size(16, 15);
		TRUojkFNrEeNYIxlBFQWcqtWIPdCb.TabIndex = 8;
		TRUojkFNrEeNYIxlBFQWcqtWIPdCb.TabStop = true;
		TRUojkFNrEeNYIxlBFQWcqtWIPdCb.UseVisualStyleBackColor = true;
		mybxqrthEpuDxoxwpCxnjDlNiOvaA.FormattingEnabled = true;
		mybxqrthEpuDxoxwpCxnjDlNiOvaA.Location = new Point(285, 18);
		mybxqrthEpuDxoxwpCxnjDlNiOvaA.Margin = new Padding(3, 2, 3, 2);
		mybxqrthEpuDxoxwpCxnjDlNiOvaA.Name = "comboBoxStop";
		mybxqrthEpuDxoxwpCxnjDlNiOvaA.Size = new Size(132, 24);
		mybxqrthEpuDxoxwpCxnjDlNiOvaA.TabIndex = 4;
		mybxqrthEpuDxoxwpCxnjDlNiOvaA.Text = "5 MHz";
		bRLiDAWppDTvGKNmUDTBoRPYgqxJ.SetToolTip(mybxqrthEpuDxoxwpCxnjDlNiOvaA, "Stop frequency");
		qnibluFNNRwUSJJqwuKhznBpEpSe.FormattingEnabled = true;
		qnibluFNNRwUSJJqwuKhznBpEpSe.Location = new Point(92, 46);
		qnibluFNNRwUSJJqwuKhznBpEpSe.Margin = new Padding(3, 2, 3, 2);
		qnibluFNNRwUSJJqwuKhznBpEpSe.Name = "comboBoxCenter";
		qnibluFNNRwUSJJqwuKhznBpEpSe.Size = new Size(132, 24);
		qnibluFNNRwUSJJqwuKhznBpEpSe.TabIndex = 5;
		bRLiDAWppDTvGKNmUDTBoRPYgqxJ.SetToolTip(qnibluFNNRwUSJJqwuKhznBpEpSe, "Center frequency");
		goMATErYXbdddcdsFeeGMmnCnKwt.FormattingEnabled = true;
		goMATErYXbdddcdsFeeGMmnCnKwt.Location = new Point(285, 46);
		goMATErYXbdddcdsFeeGMmnCnKwt.Margin = new Padding(3, 2, 3, 2);
		goMATErYXbdddcdsFeeGMmnCnKwt.Name = "comboBoxSpan";
		goMATErYXbdddcdsFeeGMmnCnKwt.Size = new Size(132, 24);
		goMATErYXbdddcdsFeeGMmnCnKwt.TabIndex = 6;
		bRLiDAWppDTvGKNmUDTBoRPYgqxJ.SetToolTip(goMATErYXbdddcdsFeeGMmnCnKwt, "Frequency span");
		XQTuiEMcFfKbWulGPigyTYFhUpVP.FormattingEnabled = true;
		XQTuiEMcFfKbWulGPigyTYFhUpVP.Location = new Point(92, 18);
		XQTuiEMcFfKbWulGPigyTYFhUpVP.Margin = new Padding(3, 2, 3, 2);
		XQTuiEMcFfKbWulGPigyTYFhUpVP.Name = "comboBoxStart";
		XQTuiEMcFfKbWulGPigyTYFhUpVP.Size = new Size(132, 24);
		XQTuiEMcFfKbWulGPigyTYFhUpVP.TabIndex = 3;
		XQTuiEMcFfKbWulGPigyTYFhUpVP.Text = "100 Hz";
		bRLiDAWppDTvGKNmUDTBoRPYgqxJ.SetToolTip(XQTuiEMcFfKbWulGPigyTYFhUpVP, "Start frequency");
		vJRTvGUFXodeGGoiRpMWUaZpBOLvA.Controls.Add(IfwRXVmktiFvlHBhuxpHvZRjjJQQ);
		vJRTvGUFXodeGGoiRpMWUaZpBOLvA.Controls.Add(gIfeRigCWImUrMWLYVdfgwvSQeGkA);
		vJRTvGUFXodeGGoiRpMWUaZpBOLvA.FlatStyle = FlatStyle.Flat;
		vJRTvGUFXodeGGoiRpMWUaZpBOLvA.Location = new Point(435, 2);
		vJRTvGUFXodeGGoiRpMWUaZpBOLvA.Margin = new Padding(3, 2, 3, 2);
		vJRTvGUFXodeGGoiRpMWUaZpBOLvA.Name = "groupBox2";
		vJRTvGUFXodeGGoiRpMWUaZpBOLvA.Padding = new Padding(3, 2, 3, 2);
		vJRTvGUFXodeGGoiRpMWUaZpBOLvA.Size = new Size(148, 79);
		vJRTvGUFXodeGGoiRpMWUaZpBOLvA.TabIndex = 29;
		vJRTvGUFXodeGGoiRpMWUaZpBOLvA.TabStop = false;
		vJRTvGUFXodeGGoiRpMWUaZpBOLvA.Text = "Output";
		IfwRXVmktiFvlHBhuxpHvZRjjJQQ.AutoSize = true;
		IfwRXVmktiFvlHBhuxpHvZRjjJQQ.Location = new Point(5, 22);
		IfwRXVmktiFvlHBhuxpHvZRjjJQQ.Name = "label6";
		IfwRXVmktiFvlHBhuxpHvZRjjJQQ.Size = new Size(102, 17);
		IfwRXVmktiFvlHBhuxpHvZRjjJQQ.TabIndex = 16;
		IfwRXVmktiFvlHBhuxpHvZRjjJQQ.Text = "Max amplitude:";
		gIfeRigCWImUrMWLYVdfgwvSQeGkA.Enabled = false;
		gIfeRigCWImUrMWLYVdfgwvSQeGkA.FormattingEnabled = true;
		gIfeRigCWImUrMWLYVdfgwvSQeGkA.Location = new Point(9, 46);
		gIfeRigCWImUrMWLYVdfgwvSQeGkA.Margin = new Padding(3, 2, 3, 2);
		gIfeRigCWImUrMWLYVdfgwvSQeGkA.Name = "comboBoxAmplitude";
		gIfeRigCWImUrMWLYVdfgwvSQeGkA.Size = new Size(133, 24);
		gIfeRigCWImUrMWLYVdfgwvSQeGkA.TabIndex = 14;
		oAwNNJtdjcClRqVtuNyEbbIgtjCO.AutoSize = true;
		oAwNNJtdjcClRqVtuNyEbbIgtjCO.Location = new Point(5, 92);
		oAwNNJtdjcClRqVtuNyEbbIgtjCO.Name = "label9";
		oAwNNJtdjcClRqVtuNyEbbIgtjCO.Size = new Size(62, 17);
		oAwNNJtdjcClRqVtuNyEbbIgtjCO.TabIndex = 32;
		oAwNNJtdjcClRqVtuNyEbbIgtjCO.Text = "Memory:";
		JcjgwtPbCKULmXNkOaiabzMSXPDQ.Anchor = AnchorStyles.Top | AnchorStyles.Right;
		JcjgwtPbCKULmXNkOaiabzMSXPDQ.FlatStyle = FlatStyle.Flat;
		JcjgwtPbCKULmXNkOaiabzMSXPDQ.Location = new Point(909, 82);
		JcjgwtPbCKULmXNkOaiabzMSXPDQ.Margin = new Padding(3, 2, 3, 2);
		JcjgwtPbCKULmXNkOaiabzMSXPDQ.Name = "buttonCal";
		JcjgwtPbCKULmXNkOaiabzMSXPDQ.Size = new Size(97, 33);
		JcjgwtPbCKULmXNkOaiabzMSXPDQ.TabIndex = 31;
		JcjgwtPbCKULmXNkOaiabzMSXPDQ.Text = "Calibrate";
		JcjgwtPbCKULmXNkOaiabzMSXPDQ.UseVisualStyleBackColor = true;
		JcjgwtPbCKULmXNkOaiabzMSXPDQ.Click += OnCalibrateClick;
		colWeUfLDkMQMkqhHwbYcRQdSIBi.Anchor = AnchorStyles.Top | AnchorStyles.Right;
		colWeUfLDkMQMkqhHwbYcRQdSIBi.FlatStyle = FlatStyle.Flat;
		colWeUfLDkMQMkqhHwbYcRQdSIBi.Location = new Point(909, 2);
		colWeUfLDkMQMkqhHwbYcRQdSIBi.Margin = new Padding(3, 2, 3, 2);
		colWeUfLDkMQMkqhHwbYcRQdSIBi.Name = "buttonStart";
		colWeUfLDkMQMkqhHwbYcRQdSIBi.Size = new Size(97, 33);
		colWeUfLDkMQMkqhHwbYcRQdSIBi.TabIndex = 27;
		colWeUfLDkMQMkqhHwbYcRQdSIBi.Text = "Single";
		bRLiDAWppDTvGKNmUDTBoRPYgqxJ.SetToolTip(colWeUfLDkMQMkqhHwbYcRQdSIBi, "Perform single acquisition for frequency span");
		colWeUfLDkMQMkqhHwbYcRQdSIBi.UseVisualStyleBackColor = true;
		colWeUfLDkMQMkqhHwbYcRQdSIBi.Click += OnStartStopClick;
		FUFBAwzyKqgLYtUEDScQSPYObpYt.Anchor = AnchorStyles.Top | AnchorStyles.Right;
		FUFBAwzyKqgLYtUEDScQSPYObpYt.FlatStyle = FlatStyle.Flat;
		FUFBAwzyKqgLYtUEDScQSPYObpYt.Location = new Point(909, 42);
		FUFBAwzyKqgLYtUEDScQSPYObpYt.Margin = new Padding(3, 2, 3, 2);
		FUFBAwzyKqgLYtUEDScQSPYObpYt.Name = "buttonContinuous";
		FUFBAwzyKqgLYtUEDScQSPYObpYt.Size = new Size(97, 33);
		FUFBAwzyKqgLYtUEDScQSPYObpYt.TabIndex = 41;
		FUFBAwzyKqgLYtUEDScQSPYObpYt.Text = "Continuous";
		FUFBAwzyKqgLYtUEDScQSPYObpYt.UseVisualStyleBackColor = true;
		FUFBAwzyKqgLYtUEDScQSPYObpYt.Click += OnContinuousClick;
		UowbvSABJwEkOVKXFypDxYVjeoPsA.AutoSize = true;
		UowbvSABJwEkOVKXFypDxYVjeoPsA.Location = new Point(9, 47);
		UowbvSABJwEkOVKXFypDxYVjeoPsA.Name = "label14";
		UowbvSABJwEkOVKXFypDxYVjeoPsA.Size = new Size(53, 17);
		UowbvSABJwEkOVKXFypDxYVjeoPsA.TabIndex = 26;
		UowbvSABJwEkOVKXFypDxYVjeoPsA.Text = "Speed:";
		TrCrvDfsVaRpGDgBgbJKdRmTioLm.Location = new Point(220, 18);
		TrCrvDfsVaRpGDgBgbJKdRmTioLm.Margin = new Padding(3, 2, 3, 2);
		TrCrvDfsVaRpGDgBgbJKdRmTioLm.Name = "textBoxS1";
		TrCrvDfsVaRpGDgBgbJKdRmTioLm.Size = new Size(59, 22);
		TrCrvDfsVaRpGDgBgbJKdRmTioLm.TabIndex = 24;
		bRLiDAWppDTvGKNmUDTBoRPYgqxJ.SetToolTip(TrCrvDfsVaRpGDgBgbJKdRmTioLm, "Use smallest shunt below this impedance");
		TrCrvDfsVaRpGDgBgbJKdRmTioLm.TextChanged += OnShunt1LimitChanged;
		XObRSXaelgbxxGPFrbriNMRrHLgab.Controls.Add(YvSqXHvgLVmmIUBpSSCoaCUNcHFeA);
		XObRSXaelgbxxGPFrbriNMRrHLgab.Controls.Add(EObhRdUENRKuMIHTBSLbONzzNqzc);
		XObRSXaelgbxxGPFrbriNMRrHLgab.Controls.Add(UowbvSABJwEkOVKXFypDxYVjeoPsA);
		XObRSXaelgbxxGPFrbriNMRrHLgab.Controls.Add(jUMXOsDgTqSmHrOCPQrBrwxALwoN);
		XObRSXaelgbxxGPFrbriNMRrHLgab.Controls.Add(cRIboupUpvJfsdGBHlcLTGzacqAi);
		XObRSXaelgbxxGPFrbriNMRrHLgab.Controls.Add(TrCrvDfsVaRpGDgBgbJKdRmTioLm);
		XObRSXaelgbxxGPFrbriNMRrHLgab.Controls.Add(WTJLuxmszdzOVwnDpLteiPXIVwAC);
		XObRSXaelgbxxGPFrbriNMRrHLgab.Controls.Add(wZFEtrkRijMsJFQlqHyabZcKqOyIA);
		XObRSXaelgbxxGPFrbriNMRrHLgab.Controls.Add(sVspHOAuCABbEGFflszjpoWtfKsG);
		XObRSXaelgbxxGPFrbriNMRrHLgab.Controls.Add(phfmCijpnphVnfOPhMaxgKAyUAkt);
		XObRSXaelgbxxGPFrbriNMRrHLgab.Controls.Add(NzKeKnvlbiMdynvpmQKqdRDQlLzo);
		XObRSXaelgbxxGPFrbriNMRrHLgab.Controls.Add(MNjAbwSDHwwAGfXcUlcvdXKStlmj);
		XObRSXaelgbxxGPFrbriNMRrHLgab.Location = new Point(589, 2);
		XObRSXaelgbxxGPFrbriNMRrHLgab.Margin = new Padding(3, 2, 3, 2);
		XObRSXaelgbxxGPFrbriNMRrHLgab.Name = "groupBox3";
		XObRSXaelgbxxGPFrbriNMRrHLgab.Padding = new Padding(3, 2, 3, 2);
		XObRSXaelgbxxGPFrbriNMRrHLgab.Size = new Size(311, 114);
		XObRSXaelgbxxGPFrbriNMRrHLgab.TabIndex = 30;
		XObRSXaelgbxxGPFrbriNMRrHLgab.TabStop = false;
		XObRSXaelgbxxGPFrbriNMRrHLgab.Text = "Measurement";
		YvSqXHvgLVmmIUBpSSCoaCUNcHFeA.AutoSize = true;
		YvSqXHvgLVmmIUBpSSCoaCUNcHFeA.Location = new Point(288, 47);
		YvSqXHvgLVmmIUBpSSCoaCUNcHFeA.Name = "label16";
		YvSqXHvgLVmmIUBpSSCoaCUNcHFeA.Size = new Size(19, 17);
		YvSqXHvgLVmmIUBpSSCoaCUNcHFeA.TabIndex = 28;
		YvSqXHvgLVmmIUBpSSCoaCUNcHFeA.Text = "\u03a9";
		EObhRdUENRKuMIHTBSLbONzzNqzc.AutoSize = true;
		EObhRdUENRKuMIHTBSLbONzzNqzc.Location = new Point(288, 20);
		EObhRdUENRKuMIHTBSLbONzzNqzc.Name = "label15";
		EObhRdUENRKuMIHTBSLbONzzNqzc.Size = new Size(19, 17);
		EObhRdUENRKuMIHTBSLbONzzNqzc.TabIndex = 27;
		EObhRdUENRKuMIHTBSLbONzzNqzc.Text = "\u03a9";
		jUMXOsDgTqSmHrOCPQrBrwxALwoN.FormattingEnabled = true;
		jUMXOsDgTqSmHrOCPQrBrwxALwoN.Items.AddRange(new object[3]
		{
			"Low",
			"Med",
			"High"
		});
		jUMXOsDgTqSmHrOCPQrBrwxALwoN.Location = new Point(87, 46);
		jUMXOsDgTqSmHrOCPQrBrwxALwoN.Margin = new Padding(3, 2, 3, 2);
		jUMXOsDgTqSmHrOCPQrBrwxALwoN.Name = "comboBoxSpeed";
		jUMXOsDgTqSmHrOCPQrBrwxALwoN.Size = new Size(83, 24);
		jUMXOsDgTqSmHrOCPQrBrwxALwoN.TabIndex = 17;
		jUMXOsDgTqSmHrOCPQrBrwxALwoN.Text = "Med";
		bRLiDAWppDTvGKNmUDTBoRPYgqxJ.SetToolTip(jUMXOsDgTqSmHrOCPQrBrwxALwoN, "Sample acquisition speed");
		cRIboupUpvJfsdGBHlcLTGzacqAi.Location = new Point(220, 44);
		cRIboupUpvJfsdGBHlcLTGzacqAi.Margin = new Padding(3, 2, 3, 2);
		cRIboupUpvJfsdGBHlcLTGzacqAi.Name = "textBoxS2";
		cRIboupUpvJfsdGBHlcLTGzacqAi.Size = new Size(59, 22);
		cRIboupUpvJfsdGBHlcLTGzacqAi.TabIndex = 25;
		bRLiDAWppDTvGKNmUDTBoRPYgqxJ.SetToolTip(cRIboupUpvJfsdGBHlcLTGzacqAi, "Use largest shunt above this value");
		cRIboupUpvJfsdGBHlcLTGzacqAi.TextChanged += OnShunt2LimitChanged;
		WTJLuxmszdzOVwnDpLteiPXIVwAC.AutoSize = true;
		WTJLuxmszdzOVwnDpLteiPXIVwAC.Location = new Point(185, 47);
		WTJLuxmszdzOVwnDpLteiPXIVwAC.Name = "label8";
		WTJLuxmszdzOVwnDpLteiPXIVwAC.Size = new Size(29, 17);
		WTJLuxmszdzOVwnDpLteiPXIVwAC.TabIndex = 23;
		WTJLuxmszdzOVwnDpLteiPXIVwAC.Text = "S2:";
		wZFEtrkRijMsJFQlqHyabZcKqOyIA.AutoSize = true;
		wZFEtrkRijMsJFQlqHyabZcKqOyIA.Location = new Point(185, 20);
		wZFEtrkRijMsJFQlqHyabZcKqOyIA.Name = "label5";
		wZFEtrkRijMsJFQlqHyabZcKqOyIA.Size = new Size(29, 17);
		wZFEtrkRijMsJFQlqHyabZcKqOyIA.TabIndex = 14;
		wZFEtrkRijMsJFQlqHyabZcKqOyIA.Text = "S1:";
		sVspHOAuCABbEGFflszjpoWtfKsG.AutoSize = true;
		sVspHOAuCABbEGFflszjpoWtfKsG.FlatStyle = FlatStyle.Flat;
		sVspHOAuCABbEGFflszjpoWtfKsG.Location = new Point(188, 71);
		sVspHOAuCABbEGFflszjpoWtfKsG.Margin = new Padding(3, 2, 3, 2);
		sVspHOAuCABbEGFflszjpoWtfKsG.Name = "checkBoxPhaseComp";
		sVspHOAuCABbEGFflszjpoWtfKsG.Size = new Size(106, 21);
		sVspHOAuCABbEGFflszjpoWtfKsG.TabIndex = 22;
		sVspHOAuCABbEGFflszjpoWtfKsG.Text = "Phase Comp";
		bRLiDAWppDTvGKNmUDTBoRPYgqxJ.SetToolTip(sVspHOAuCABbEGFflszjpoWtfKsG, "Use phase compensation, this is only relevant when using Open/Short calibration data.\r\n");
		sVspHOAuCABbEGFflszjpoWtfKsG.UseVisualStyleBackColor = true;
		sVspHOAuCABbEGFflszjpoWtfKsG.CheckedChanged += OnPhaseCompensationChanged;
		phfmCijpnphVnfOPhMaxgKAyUAkt.AutoSize = true;
		phfmCijpnphVnfOPhMaxgKAyUAkt.Checked = true;
		phfmCijpnphVnfOPhMaxgKAyUAkt.CheckState = CheckState.Checked;
		phfmCijpnphVnfOPhMaxgKAyUAkt.FlatStyle = FlatStyle.Flat;
		phfmCijpnphVnfOPhMaxgKAyUAkt.Location = new Point(12, 71);
		phfmCijpnphVnfOPhMaxgKAyUAkt.Margin = new Padding(3, 2, 3, 2);
		phfmCijpnphVnfOPhMaxgKAyUAkt.Name = "checkBoxUseCal";
		phfmCijpnphVnfOPhMaxgKAyUAkt.Size = new Size(93, 21);
		phfmCijpnphVnfOPhMaxgKAyUAkt.TabIndex = 21;
		phfmCijpnphVnfOPhMaxgKAyUAkt.Text = "Calibration";
		bRLiDAWppDTvGKNmUDTBoRPYgqxJ.SetToolTip(phfmCijpnphVnfOPhMaxgKAyUAkt, "Use callibration data for measurement");
		phfmCijpnphVnfOPhMaxgKAyUAkt.UseVisualStyleBackColor = true;
		phfmCijpnphVnfOPhMaxgKAyUAkt.CheckedChanged += OnUseCalibrationChanged;
		NzKeKnvlbiMdynvpmQKqdRDQlLzo.AutoSize = true;
		NzKeKnvlbiMdynvpmQKqdRDQlLzo.Location = new Point(9, 22);
		NzKeKnvlbiMdynvpmQKqdRDQlLzo.Name = "label7";
		NzKeKnvlbiMdynvpmQKqdRDQlLzo.Size = new Size(66, 17);
		NzKeKnvlbiMdynvpmQKqdRDQlLzo.TabIndex = 18;
		NzKeKnvlbiMdynvpmQKqdRDQlLzo.Text = "Samples:";
		MNjAbwSDHwwAGfXcUlcvdXKStlmj.FormattingEnabled = true;
		MNjAbwSDHwwAGfXcUlcvdXKStlmj.Location = new Point(87, 18);
		MNjAbwSDHwwAGfXcUlcvdXKStlmj.Margin = new Padding(3, 2, 3, 2);
		MNjAbwSDHwwAGfXcUlcvdXKStlmj.Name = "comboBoxSamples";
		MNjAbwSDHwwAGfXcUlcvdXKStlmj.Size = new Size(83, 24);
		MNjAbwSDHwwAGfXcUlcvdXKStlmj.TabIndex = 17;
		MNjAbwSDHwwAGfXcUlcvdXKStlmj.Text = "500";
		bRLiDAWppDTvGKNmUDTBoRPYgqxJ.SetToolTip(MNjAbwSDHwwAGfXcUlcvdXKStlmj, "Number of samples");
		sAEXVpZMMZDhJcMFmsrprqtpbrIM.Controls.Add(msysgNkPEmzvpcfSupPgdPKJCxjhA);
		sAEXVpZMMZDhJcMFmsrprqtpbrIM.Controls.Add(caFKQgEijIfiSJDwaWZIbsYeHHAe);
		sAEXVpZMMZDhJcMFmsrprqtpbrIM.Controls.Add(WNFakCvRWNqGETLFBAOwCbZNJypDA);
		sAEXVpZMMZDhJcMFmsrprqtpbrIM.Controls.Add(hYCazoAYdtqzEdBkUQQhLrXmMlrab);
		sAEXVpZMMZDhJcMFmsrprqtpbrIM.Controls.Add(vuMIZNbDFRWhtHMFmeBLcFPyVmeV);
		sAEXVpZMMZDhJcMFmsrprqtpbrIM.Controls.Add(KgJBWlETPCakfukaJwAjMfCTVqxKA);
		sAEXVpZMMZDhJcMFmsrprqtpbrIM.Controls.Add(EjDOCmejrCfOsJSvJqnJcyNqmEjf);
		sAEXVpZMMZDhJcMFmsrprqtpbrIM.Controls.Add(iTJmrJwOYCxBlCPAjSKqyoxXtMSm);
		sAEXVpZMMZDhJcMFmsrprqtpbrIM.Controls.Add(vOtEdCIeUxpzHAJSmhtVXsvEZzVGA);
		sAEXVpZMMZDhJcMFmsrprqtpbrIM.Controls.Add(okSzGLEbxzGrRGsIdSovKmkIVUYtA);
		sAEXVpZMMZDhJcMFmsrprqtpbrIM.Controls.Add(vWnEgDZltXaHgpyERHVOFpldieVC);
		sAEXVpZMMZDhJcMFmsrprqtpbrIM.Controls.Add(JcjgwtPbCKULmXNkOaiabzMSXPDQ);
		sAEXVpZMMZDhJcMFmsrprqtpbrIM.Controls.Add(fzJomdlBDxBRyAbgGpTmitoDVpCeA);
		sAEXVpZMMZDhJcMFmsrprqtpbrIM.Controls.Add(colWeUfLDkMQMkqhHwbYcRQdSIBi);
		sAEXVpZMMZDhJcMFmsrprqtpbrIM.Controls.Add(FUFBAwzyKqgLYtUEDScQSPYObpYt);
		sAEXVpZMMZDhJcMFmsrprqtpbrIM.Controls.Add(XObRSXaelgbxxGPFrbriNMRrHLgab);
		sAEXVpZMMZDhJcMFmsrprqtpbrIM.Controls.Add(vJRTvGUFXodeGGoiRpMWUaZpBOLvA);
		sAEXVpZMMZDhJcMFmsrprqtpbrIM.Controls.Add(oAwNNJtdjcClRqVtuNyEbbIgtjCO);
		sAEXVpZMMZDhJcMFmsrprqtpbrIM.Dock = DockStyle.Top;
		sAEXVpZMMZDhJcMFmsrprqtpbrIM.Location = new Point(0, 0);
		sAEXVpZMMZDhJcMFmsrprqtpbrIM.Margin = new Padding(3, 2, 3, 2);
		sAEXVpZMMZDhJcMFmsrprqtpbrIM.Name = "panelControl";
		sAEXVpZMMZDhJcMFmsrprqtpbrIM.Size = new Size(1011, 123);
		sAEXVpZMMZDhJcMFmsrprqtpbrIM.TabIndex = 43;
		msysgNkPEmzvpcfSupPgdPKJCxjhA.FlatAppearance.BorderColor = Color.Black;
		msysgNkPEmzvpcfSupPgdPKJCxjhA.FlatAppearance.MouseOverBackColor = Color.FromArgb(224, 224, 224);
		msysgNkPEmzvpcfSupPgdPKJCxjhA.FlatStyle = FlatStyle.Flat;
		msysgNkPEmzvpcfSupPgdPKJCxjhA.Font = new Font("Microsoft Sans Serif", 8.25f);
		msysgNkPEmzvpcfSupPgdPKJCxjhA.Location = new Point(351, 86);
		msysgNkPEmzvpcfSupPgdPKJCxjhA.Margin = new Padding(3, 2, 3, 2);
		msysgNkPEmzvpcfSupPgdPKJCxjhA.Name = "buttonClear";
		msysgNkPEmzvpcfSupPgdPKJCxjhA.Size = new Size(69, 31);
		msysgNkPEmzvpcfSupPgdPKJCxjhA.TabIndex = 53;
		msysgNkPEmzvpcfSupPgdPKJCxjhA.Text = "Clear";
		bRLiDAWppDTvGKNmUDTBoRPYgqxJ.SetToolTip(msysgNkPEmzvpcfSupPgdPKJCxjhA, "Clear all memory slots");
		msysgNkPEmzvpcfSupPgdPKJCxjhA.UseVisualStyleBackColor = true;
		msysgNkPEmzvpcfSupPgdPKJCxjhA.Click += OnClearAllClick;
		caFKQgEijIfiSJDwaWZIbsYeHHAe.FlatAppearance.BorderColor = Color.Black;
		caFKQgEijIfiSJDwaWZIbsYeHHAe.FlatAppearance.MouseOverBackColor = Color.FromArgb(224, 224, 224);
		caFKQgEijIfiSJDwaWZIbsYeHHAe.FlatStyle = FlatStyle.Flat;
		caFKQgEijIfiSJDwaWZIbsYeHHAe.Font = new Font("Microsoft Sans Serif", 8.25f);
		caFKQgEijIfiSJDwaWZIbsYeHHAe.Location = new Point(428, 86);
		caFKQgEijIfiSJDwaWZIbsYeHHAe.Margin = new Padding(3, 2, 3, 2);
		caFKQgEijIfiSJDwaWZIbsYeHHAe.Name = "buttonImport";
		caFKQgEijIfiSJDwaWZIbsYeHHAe.Size = new Size(69, 31);
		caFKQgEijIfiSJDwaWZIbsYeHHAe.TabIndex = 52;
		caFKQgEijIfiSJDwaWZIbsYeHHAe.Text = "Import";
		bRLiDAWppDTvGKNmUDTBoRPYgqxJ.SetToolTip(caFKQgEijIfiSJDwaWZIbsYeHHAe, "Import CSV file into active memory");
		caFKQgEijIfiSJDwaWZIbsYeHHAe.UseVisualStyleBackColor = true;
		caFKQgEijIfiSJDwaWZIbsYeHHAe.Click += OnImportCsvClick;
		WNFakCvRWNqGETLFBAOwCbZNJypDA.Appearance = Appearance.Button;
		WNFakCvRWNqGETLFBAOwCbZNJypDA.AutoCheck = false;
		WNFakCvRWNqGETLFBAOwCbZNJypDA.BackColor = Color.SteelBlue;
		WNFakCvRWNqGETLFBAOwCbZNJypDA.FlatAppearance.BorderSize = 0;
		WNFakCvRWNqGETLFBAOwCbZNJypDA.FlatAppearance.CheckedBackColor = Color.FromArgb(255, 128, 0);
		WNFakCvRWNqGETLFBAOwCbZNJypDA.FlatStyle = FlatStyle.Flat;
		WNFakCvRWNqGETLFBAOwCbZNJypDA.Font = new Font("Microsoft Sans Serif", 6.75f, FontStyle.Regular, GraphicsUnit.Point, 0);
		WNFakCvRWNqGETLFBAOwCbZNJypDA.ForeColor = Color.White;
		WNFakCvRWNqGETLFBAOwCbZNJypDA.Index = 7;
		WNFakCvRWNqGETLFBAOwCbZNJypDA.kxRpwvPTUwTBHYbnjWKNuUGzEHgx = false;
		WNFakCvRWNqGETLFBAOwCbZNJypDA.Location = new Point(312, 87);
		WNFakCvRWNqGETLFBAOwCbZNJypDA.Margin = new Padding(3, 2, 3, 2);
		WNFakCvRWNqGETLFBAOwCbZNJypDA.Name = "memoryCheckBox8";
		WNFakCvRWNqGETLFBAOwCbZNJypDA.Size = new Size(28, 28);
		WNFakCvRWNqGETLFBAOwCbZNJypDA.TabIndex = 51;
		WNFakCvRWNqGETLFBAOwCbZNJypDA.Text = "8";
		WNFakCvRWNqGETLFBAOwCbZNJypDA.TextAlign = ContentAlignment.MiddleCenter;
		WNFakCvRWNqGETLFBAOwCbZNJypDA.ThreeState = true;
		bRLiDAWppDTvGKNmUDTBoRPYgqxJ.SetToolTip(WNFakCvRWNqGETLFBAOwCbZNJypDA, "Empty memory");
		WNFakCvRWNqGETLFBAOwCbZNJypDA.UseVisualStyleBackColor = false;
		hYCazoAYdtqzEdBkUQQhLrXmMlrab.Appearance = Appearance.Button;
		hYCazoAYdtqzEdBkUQQhLrXmMlrab.AutoCheck = false;
		hYCazoAYdtqzEdBkUQQhLrXmMlrab.BackColor = Color.SteelBlue;
		hYCazoAYdtqzEdBkUQQhLrXmMlrab.FlatAppearance.BorderSize = 0;
		hYCazoAYdtqzEdBkUQQhLrXmMlrab.FlatAppearance.CheckedBackColor = Color.FromArgb(255, 128, 0);
		hYCazoAYdtqzEdBkUQQhLrXmMlrab.FlatStyle = FlatStyle.Flat;
		hYCazoAYdtqzEdBkUQQhLrXmMlrab.Font = new Font("Microsoft Sans Serif", 6.75f, FontStyle.Regular, GraphicsUnit.Point, 0);
		hYCazoAYdtqzEdBkUQQhLrXmMlrab.ForeColor = Color.White;
		hYCazoAYdtqzEdBkUQQhLrXmMlrab.Index = 6;
		hYCazoAYdtqzEdBkUQQhLrXmMlrab.kxRpwvPTUwTBHYbnjWKNuUGzEHgx = false;
		hYCazoAYdtqzEdBkUQQhLrXmMlrab.Location = new Point(277, 87);
		hYCazoAYdtqzEdBkUQQhLrXmMlrab.Margin = new Padding(3, 2, 3, 2);
		hYCazoAYdtqzEdBkUQQhLrXmMlrab.Name = "memoryCheckBox5";
		hYCazoAYdtqzEdBkUQQhLrXmMlrab.Size = new Size(28, 28);
		hYCazoAYdtqzEdBkUQQhLrXmMlrab.TabIndex = 50;
		hYCazoAYdtqzEdBkUQQhLrXmMlrab.Text = "7";
		hYCazoAYdtqzEdBkUQQhLrXmMlrab.TextAlign = ContentAlignment.MiddleCenter;
		hYCazoAYdtqzEdBkUQQhLrXmMlrab.ThreeState = true;
		bRLiDAWppDTvGKNmUDTBoRPYgqxJ.SetToolTip(hYCazoAYdtqzEdBkUQQhLrXmMlrab, "Empty memory");
		hYCazoAYdtqzEdBkUQQhLrXmMlrab.UseVisualStyleBackColor = false;
		vuMIZNbDFRWhtHMFmeBLcFPyVmeV.Appearance = Appearance.Button;
		vuMIZNbDFRWhtHMFmeBLcFPyVmeV.AutoCheck = false;
		vuMIZNbDFRWhtHMFmeBLcFPyVmeV.BackColor = Color.SteelBlue;
		vuMIZNbDFRWhtHMFmeBLcFPyVmeV.FlatAppearance.BorderSize = 0;
		vuMIZNbDFRWhtHMFmeBLcFPyVmeV.FlatAppearance.CheckedBackColor = Color.FromArgb(255, 128, 0);
		vuMIZNbDFRWhtHMFmeBLcFPyVmeV.FlatStyle = FlatStyle.Flat;
		vuMIZNbDFRWhtHMFmeBLcFPyVmeV.Font = new Font("Microsoft Sans Serif", 6.75f, FontStyle.Regular, GraphicsUnit.Point, 0);
		vuMIZNbDFRWhtHMFmeBLcFPyVmeV.ForeColor = Color.White;
		vuMIZNbDFRWhtHMFmeBLcFPyVmeV.Index = 5;
		vuMIZNbDFRWhtHMFmeBLcFPyVmeV.kxRpwvPTUwTBHYbnjWKNuUGzEHgx = false;
		vuMIZNbDFRWhtHMFmeBLcFPyVmeV.Location = new Point(244, 87);
		vuMIZNbDFRWhtHMFmeBLcFPyVmeV.Margin = new Padding(3, 2, 3, 2);
		vuMIZNbDFRWhtHMFmeBLcFPyVmeV.Name = "memoryCheckBox6";
		vuMIZNbDFRWhtHMFmeBLcFPyVmeV.Size = new Size(28, 30);
		vuMIZNbDFRWhtHMFmeBLcFPyVmeV.TabIndex = 49;
		vuMIZNbDFRWhtHMFmeBLcFPyVmeV.Text = "6";
		vuMIZNbDFRWhtHMFmeBLcFPyVmeV.TextAlign = ContentAlignment.MiddleCenter;
		vuMIZNbDFRWhtHMFmeBLcFPyVmeV.ThreeState = true;
		bRLiDAWppDTvGKNmUDTBoRPYgqxJ.SetToolTip(vuMIZNbDFRWhtHMFmeBLcFPyVmeV, "Empty memory");
		vuMIZNbDFRWhtHMFmeBLcFPyVmeV.UseVisualStyleBackColor = false;
		KgJBWlETPCakfukaJwAjMfCTVqxKA.Appearance = Appearance.Button;
		KgJBWlETPCakfukaJwAjMfCTVqxKA.AutoCheck = false;
		KgJBWlETPCakfukaJwAjMfCTVqxKA.BackColor = Color.SteelBlue;
		KgJBWlETPCakfukaJwAjMfCTVqxKA.FlatAppearance.BorderSize = 0;
		KgJBWlETPCakfukaJwAjMfCTVqxKA.FlatAppearance.CheckedBackColor = Color.FromArgb(255, 128, 0);
		KgJBWlETPCakfukaJwAjMfCTVqxKA.FlatStyle = FlatStyle.Flat;
		KgJBWlETPCakfukaJwAjMfCTVqxKA.Font = new Font("Microsoft Sans Serif", 6.75f, FontStyle.Regular, GraphicsUnit.Point, 0);
		KgJBWlETPCakfukaJwAjMfCTVqxKA.ForeColor = Color.White;
		KgJBWlETPCakfukaJwAjMfCTVqxKA.Index = 4;
		KgJBWlETPCakfukaJwAjMfCTVqxKA.kxRpwvPTUwTBHYbnjWKNuUGzEHgx = false;
		KgJBWlETPCakfukaJwAjMfCTVqxKA.Location = new Point(211, 87);
		KgJBWlETPCakfukaJwAjMfCTVqxKA.Margin = new Padding(3, 2, 3, 2);
		KgJBWlETPCakfukaJwAjMfCTVqxKA.Name = "memoryCheckBox7";
		KgJBWlETPCakfukaJwAjMfCTVqxKA.Size = new Size(28, 28);
		KgJBWlETPCakfukaJwAjMfCTVqxKA.TabIndex = 48;
		KgJBWlETPCakfukaJwAjMfCTVqxKA.Text = "5";
		KgJBWlETPCakfukaJwAjMfCTVqxKA.TextAlign = ContentAlignment.MiddleCenter;
		KgJBWlETPCakfukaJwAjMfCTVqxKA.ThreeState = true;
		bRLiDAWppDTvGKNmUDTBoRPYgqxJ.SetToolTip(KgJBWlETPCakfukaJwAjMfCTVqxKA, "Empty memory");
		KgJBWlETPCakfukaJwAjMfCTVqxKA.UseVisualStyleBackColor = false;
		EjDOCmejrCfOsJSvJqnJcyNqmEjf.Appearance = Appearance.Button;
		EjDOCmejrCfOsJSvJqnJcyNqmEjf.AutoCheck = false;
		EjDOCmejrCfOsJSvJqnJcyNqmEjf.BackColor = Color.SteelBlue;
		EjDOCmejrCfOsJSvJqnJcyNqmEjf.Checked = true;
		EjDOCmejrCfOsJSvJqnJcyNqmEjf.CheckState = CheckState.Checked;
		EjDOCmejrCfOsJSvJqnJcyNqmEjf.FlatAppearance.BorderSize = 0;
		EjDOCmejrCfOsJSvJqnJcyNqmEjf.FlatAppearance.CheckedBackColor = Color.FromArgb(255, 128, 0);
		EjDOCmejrCfOsJSvJqnJcyNqmEjf.FlatStyle = FlatStyle.Flat;
		EjDOCmejrCfOsJSvJqnJcyNqmEjf.Font = new Font("Microsoft Sans Serif", 6.75f, FontStyle.Regular, GraphicsUnit.Point, 0);
		EjDOCmejrCfOsJSvJqnJcyNqmEjf.ForeColor = Color.White;
		EjDOCmejrCfOsJSvJqnJcyNqmEjf.Index = 0;
		EjDOCmejrCfOsJSvJqnJcyNqmEjf.kxRpwvPTUwTBHYbnjWKNuUGzEHgx = false;
		EjDOCmejrCfOsJSvJqnJcyNqmEjf.Location = new Point(75, 87);
		EjDOCmejrCfOsJSvJqnJcyNqmEjf.Margin = new Padding(3, 2, 3, 2);
		EjDOCmejrCfOsJSvJqnJcyNqmEjf.Name = "memoryCheckBox1";
		EjDOCmejrCfOsJSvJqnJcyNqmEjf.Size = new Size(28, 30);
		EjDOCmejrCfOsJSvJqnJcyNqmEjf.TabIndex = 47;
		EjDOCmejrCfOsJSvJqnJcyNqmEjf.Text = "1";
		EjDOCmejrCfOsJSvJqnJcyNqmEjf.TextAlign = ContentAlignment.MiddleCenter;
		EjDOCmejrCfOsJSvJqnJcyNqmEjf.ThreeState = true;
		bRLiDAWppDTvGKNmUDTBoRPYgqxJ.SetToolTip(EjDOCmejrCfOsJSvJqnJcyNqmEjf, "Active memory");
		EjDOCmejrCfOsJSvJqnJcyNqmEjf.UseVisualStyleBackColor = false;
		iTJmrJwOYCxBlCPAjSKqyoxXtMSm.Appearance = Appearance.Button;
		iTJmrJwOYCxBlCPAjSKqyoxXtMSm.AutoCheck = false;
		iTJmrJwOYCxBlCPAjSKqyoxXtMSm.BackColor = Color.SteelBlue;
		iTJmrJwOYCxBlCPAjSKqyoxXtMSm.FlatAppearance.BorderSize = 0;
		iTJmrJwOYCxBlCPAjSKqyoxXtMSm.FlatAppearance.CheckedBackColor = Color.FromArgb(255, 128, 0);
		iTJmrJwOYCxBlCPAjSKqyoxXtMSm.FlatStyle = FlatStyle.Flat;
		iTJmrJwOYCxBlCPAjSKqyoxXtMSm.Font = new Font("Microsoft Sans Serif", 6.75f, FontStyle.Regular, GraphicsUnit.Point, 0);
		iTJmrJwOYCxBlCPAjSKqyoxXtMSm.ForeColor = Color.White;
		iTJmrJwOYCxBlCPAjSKqyoxXtMSm.Index = 3;
		iTJmrJwOYCxBlCPAjSKqyoxXtMSm.kxRpwvPTUwTBHYbnjWKNuUGzEHgx = false;
		iTJmrJwOYCxBlCPAjSKqyoxXtMSm.Location = new Point(176, 87);
		iTJmrJwOYCxBlCPAjSKqyoxXtMSm.Margin = new Padding(3, 2, 3, 2);
		iTJmrJwOYCxBlCPAjSKqyoxXtMSm.Name = "memoryCheckBox4";
		iTJmrJwOYCxBlCPAjSKqyoxXtMSm.Size = new Size(28, 28);
		iTJmrJwOYCxBlCPAjSKqyoxXtMSm.TabIndex = 46;
		iTJmrJwOYCxBlCPAjSKqyoxXtMSm.Text = "4";
		iTJmrJwOYCxBlCPAjSKqyoxXtMSm.TextAlign = ContentAlignment.MiddleCenter;
		iTJmrJwOYCxBlCPAjSKqyoxXtMSm.ThreeState = true;
		bRLiDAWppDTvGKNmUDTBoRPYgqxJ.SetToolTip(iTJmrJwOYCxBlCPAjSKqyoxXtMSm, "Empty memory");
		iTJmrJwOYCxBlCPAjSKqyoxXtMSm.UseVisualStyleBackColor = false;
		vOtEdCIeUxpzHAJSmhtVXsvEZzVGA.Appearance = Appearance.Button;
		vOtEdCIeUxpzHAJSmhtVXsvEZzVGA.AutoCheck = false;
		vOtEdCIeUxpzHAJSmhtVXsvEZzVGA.BackColor = Color.SteelBlue;
		vOtEdCIeUxpzHAJSmhtVXsvEZzVGA.FlatAppearance.BorderSize = 0;
		vOtEdCIeUxpzHAJSmhtVXsvEZzVGA.FlatAppearance.CheckedBackColor = Color.FromArgb(255, 128, 0);
		vOtEdCIeUxpzHAJSmhtVXsvEZzVGA.FlatStyle = FlatStyle.Flat;
		vOtEdCIeUxpzHAJSmhtVXsvEZzVGA.Font = new Font("Microsoft Sans Serif", 6.75f, FontStyle.Regular, GraphicsUnit.Point, 0);
		vOtEdCIeUxpzHAJSmhtVXsvEZzVGA.ForeColor = Color.White;
		vOtEdCIeUxpzHAJSmhtVXsvEZzVGA.Index = 2;
		vOtEdCIeUxpzHAJSmhtVXsvEZzVGA.kxRpwvPTUwTBHYbnjWKNuUGzEHgx = false;
		vOtEdCIeUxpzHAJSmhtVXsvEZzVGA.Location = new Point(141, 87);
		vOtEdCIeUxpzHAJSmhtVXsvEZzVGA.Margin = new Padding(3, 2, 3, 2);
		vOtEdCIeUxpzHAJSmhtVXsvEZzVGA.Name = "memoryCheckBox3";
		vOtEdCIeUxpzHAJSmhtVXsvEZzVGA.Size = new Size(28, 28);
		vOtEdCIeUxpzHAJSmhtVXsvEZzVGA.TabIndex = 45;
		vOtEdCIeUxpzHAJSmhtVXsvEZzVGA.Text = "3";
		vOtEdCIeUxpzHAJSmhtVXsvEZzVGA.TextAlign = ContentAlignment.MiddleCenter;
		vOtEdCIeUxpzHAJSmhtVXsvEZzVGA.ThreeState = true;
		bRLiDAWppDTvGKNmUDTBoRPYgqxJ.SetToolTip(vOtEdCIeUxpzHAJSmhtVXsvEZzVGA, "Empty memory");
		vOtEdCIeUxpzHAJSmhtVXsvEZzVGA.UseVisualStyleBackColor = false;
		okSzGLEbxzGrRGsIdSovKmkIVUYtA.Appearance = Appearance.Button;
		okSzGLEbxzGrRGsIdSovKmkIVUYtA.AutoCheck = false;
		okSzGLEbxzGrRGsIdSovKmkIVUYtA.BackColor = Color.SteelBlue;
		okSzGLEbxzGrRGsIdSovKmkIVUYtA.FlatAppearance.BorderSize = 0;
		okSzGLEbxzGrRGsIdSovKmkIVUYtA.FlatAppearance.CheckedBackColor = Color.FromArgb(255, 128, 0);
		okSzGLEbxzGrRGsIdSovKmkIVUYtA.FlatStyle = FlatStyle.Flat;
		okSzGLEbxzGrRGsIdSovKmkIVUYtA.Font = new Font("Microsoft Sans Serif", 6.75f, FontStyle.Regular, GraphicsUnit.Point, 0);
		okSzGLEbxzGrRGsIdSovKmkIVUYtA.ForeColor = Color.White;
		okSzGLEbxzGrRGsIdSovKmkIVUYtA.Index = 1;
		okSzGLEbxzGrRGsIdSovKmkIVUYtA.kxRpwvPTUwTBHYbnjWKNuUGzEHgx = false;
		okSzGLEbxzGrRGsIdSovKmkIVUYtA.Location = new Point(108, 87);
		okSzGLEbxzGrRGsIdSovKmkIVUYtA.Margin = new Padding(3, 2, 3, 2);
		okSzGLEbxzGrRGsIdSovKmkIVUYtA.Name = "memoryCheckBox2";
		okSzGLEbxzGrRGsIdSovKmkIVUYtA.Size = new Size(28, 28);
		okSzGLEbxzGrRGsIdSovKmkIVUYtA.TabIndex = 44;
		okSzGLEbxzGrRGsIdSovKmkIVUYtA.Text = "2";
		okSzGLEbxzGrRGsIdSovKmkIVUYtA.TextAlign = ContentAlignment.MiddleCenter;
		okSzGLEbxzGrRGsIdSovKmkIVUYtA.ThreeState = true;
		bRLiDAWppDTvGKNmUDTBoRPYgqxJ.SetToolTip(okSzGLEbxzGrRGsIdSovKmkIVUYtA, "Empty memory");
		okSzGLEbxzGrRGsIdSovKmkIVUYtA.UseVisualStyleBackColor = false;
		yAzdNRdEAvocmvHfdMLKZRodkzNW.Controls.Add(nlJaTuKOZzrXBtSJBjilwBaGMeumA);
		yAzdNRdEAvocmvHfdMLKZRodkzNW.Controls.Add(KreaiyWFQvxxCuBpBRgadFPHXMbh);
		yAzdNRdEAvocmvHfdMLKZRodkzNW.Controls.Add(dRpyPkDcWgbXURXtUgGATuTrqpGp);
		yAzdNRdEAvocmvHfdMLKZRodkzNW.Dock = DockStyle.Right;
		yAzdNRdEAvocmvHfdMLKZRodkzNW.Location = new Point(824, 123);
		yAzdNRdEAvocmvHfdMLKZRodkzNW.Margin = new Padding(3, 2, 3, 2);
		yAzdNRdEAvocmvHfdMLKZRodkzNW.Name = "panelData";
		yAzdNRdEAvocmvHfdMLKZRodkzNW.Size = new Size(187, 437);
		yAzdNRdEAvocmvHfdMLKZRodkzNW.TabIndex = 45;
		nlJaTuKOZzrXBtSJBjilwBaGMeumA.AutoScroll = true;
		nlJaTuKOZzrXBtSJBjilwBaGMeumA.BackColor = Color.White;
		nlJaTuKOZzrXBtSJBjilwBaGMeumA.BorderStyle = BorderStyle.FixedSingle;
		nlJaTuKOZzrXBtSJBjilwBaGMeumA.Dock = DockStyle.Fill;
		nlJaTuKOZzrXBtSJBjilwBaGMeumA.Location = new Point(0, 0);
		nlJaTuKOZzrXBtSJBjilwBaGMeumA.Margin = new Padding(3, 2, 3, 2);
		nlJaTuKOZzrXBtSJBjilwBaGMeumA.Name = "dataItemList1";
		nlJaTuKOZzrXBtSJBjilwBaGMeumA.Size = new Size(187, 308);
		nlJaTuKOZzrXBtSJBjilwBaGMeumA.TabIndex = 22;
		KreaiyWFQvxxCuBpBRgadFPHXMbh.Controls.Add(IVRNksekZwDYvhYLhPBfNDftiFnYA);
		KreaiyWFQvxxCuBpBRgadFPHXMbh.Controls.Add(SgROWMsQegmUCIIPZenudQbUWzADA);
		KreaiyWFQvxxCuBpBRgadFPHXMbh.Dock = DockStyle.Bottom;
		KreaiyWFQvxxCuBpBRgadFPHXMbh.Location = new Point(0, 308);
		KreaiyWFQvxxCuBpBRgadFPHXMbh.Margin = new Padding(3, 2, 3, 2);
		KreaiyWFQvxxCuBpBRgadFPHXMbh.Name = "tabControlInfo";
		KreaiyWFQvxxCuBpBRgadFPHXMbh.SelectedIndex = 0;
		KreaiyWFQvxxCuBpBRgadFPHXMbh.Size = new Size(187, 127);
		KreaiyWFQvxxCuBpBRgadFPHXMbh.TabIndex = 24;
		IVRNksekZwDYvhYLhPBfNDftiFnYA.Controls.Add(riSaBalyaIUNLRNniNbfKbUzKPYo);
		IVRNksekZwDYvhYLhPBfNDftiFnYA.Location = new Point(4, 25);
		IVRNksekZwDYvhYLhPBfNDftiFnYA.Margin = new Padding(3, 2, 3, 2);
		IVRNksekZwDYvhYLhPBfNDftiFnYA.Name = "tabPage1";
		IVRNksekZwDYvhYLhPBfNDftiFnYA.Padding = new Padding(3, 2, 3, 2);
		IVRNksekZwDYvhYLhPBfNDftiFnYA.Size = new Size(179, 98);
		IVRNksekZwDYvhYLhPBfNDftiFnYA.TabIndex = 0;
		IVRNksekZwDYvhYLhPBfNDftiFnYA.Text = "Description";
		IVRNksekZwDYvhYLhPBfNDftiFnYA.UseVisualStyleBackColor = true;
		riSaBalyaIUNLRNniNbfKbUzKPYo.Dock = DockStyle.Fill;
		riSaBalyaIUNLRNniNbfKbUzKPYo.Location = new Point(3, 2);
		riSaBalyaIUNLRNniNbfKbUzKPYo.Margin = new Padding(3, 2, 3, 2);
		riSaBalyaIUNLRNniNbfKbUzKPYo.Multiline = true;
		riSaBalyaIUNLRNniNbfKbUzKPYo.Name = "textBoxDescription";
		riSaBalyaIUNLRNniNbfKbUzKPYo.ScrollBars = ScrollBars.Vertical;
		riSaBalyaIUNLRNniNbfKbUzKPYo.Size = new Size(173, 94);
		riSaBalyaIUNLRNniNbfKbUzKPYo.TabIndex = 0;
		SgROWMsQegmUCIIPZenudQbUWzADA.Controls.Add(xIFNvUamwvpWPwYqHqcfSqKUoHob);
		SgROWMsQegmUCIIPZenudQbUWzADA.Location = new Point(4, 25);
		SgROWMsQegmUCIIPZenudQbUWzADA.Margin = new Padding(3, 2, 3, 2);
		SgROWMsQegmUCIIPZenudQbUWzADA.Name = "tabPage2";
		SgROWMsQegmUCIIPZenudQbUWzADA.Padding = new Padding(3, 2, 3, 2);
		SgROWMsQegmUCIIPZenudQbUWzADA.Size = new Size(179, 98);
		SgROWMsQegmUCIIPZenudQbUWzADA.TabIndex = 1;
		SgROWMsQegmUCIIPZenudQbUWzADA.Text = "Device";
		SgROWMsQegmUCIIPZenudQbUWzADA.UseVisualStyleBackColor = true;
		xIFNvUamwvpWPwYqHqcfSqKUoHob.BackColor = Color.White;
		xIFNvUamwvpWPwYqHqcfSqKUoHob.BorderStyle = BorderStyle.FixedSingle;
		xIFNvUamwvpWPwYqHqcfSqKUoHob.Dock = DockStyle.Fill;
		xIFNvUamwvpWPwYqHqcfSqKUoHob.Font = new Font("Lucida Console", 7.8f);
		xIFNvUamwvpWPwYqHqcfSqKUoHob.Location = new Point(3, 2);
		xIFNvUamwvpWPwYqHqcfSqKUoHob.Margin = new Padding(3, 2, 3, 2);
		xIFNvUamwvpWPwYqHqcfSqKUoHob.Name = "deviceInfo1";
		xIFNvUamwvpWPwYqHqcfSqKUoHob.Size = new Size(173, 94);
		xIFNvUamwvpWPwYqHqcfSqKUoHob.TabIndex = 11;
		xIFNvUamwvpWPwYqHqcfSqKUoHob.Load += OnFormLoadEmpty;
		dRpyPkDcWgbXURXtUgGATuTrqpGp.BackColor = Color.Black;
		dRpyPkDcWgbXURXtUgGATuTrqpGp.Dock = DockStyle.Bottom;
		dRpyPkDcWgbXURXtUgGATuTrqpGp.Location = new Point(0, 435);
		dRpyPkDcWgbXURXtUgGATuTrqpGp.Margin = new Padding(3, 2, 3, 2);
		dRpyPkDcWgbXURXtUgGATuTrqpGp.Name = "panel2";
		dRpyPkDcWgbXURXtUgGATuTrqpGp.Size = new Size(187, 2);
		dRpyPkDcWgbXURXtUgGATuTrqpGp.TabIndex = 23;
		nmVKZFIXdWXLRiKfjMkjMIRZzkNj.BackColor = Color.White;
		nmVKZFIXdWXLRiKfjMkjMIRZzkNj.Dock = DockStyle.Right;
		nmVKZFIXdWXLRiKfjMkjMIRZzkNj.FlatStyle = FlatStyle.Flat;
		nmVKZFIXdWXLRiKfjMkjMIRZzkNj.Font = new Font("Microsoft Sans Serif", 4.2f, FontStyle.Regular, GraphicsUnit.Point, 0);
		nmVKZFIXdWXLRiKfjMkjMIRZzkNj.Location = new Point(811, 123);
		nmVKZFIXdWXLRiKfjMkjMIRZzkNj.Margin = new Padding(3, 2, 3, 2);
		nmVKZFIXdWXLRiKfjMkjMIRZzkNj.Name = "buttonExpand";
		nmVKZFIXdWXLRiKfjMkjMIRZzkNj.Size = new Size(13, 437);
		nmVKZFIXdWXLRiKfjMkjMIRZzkNj.TabIndex = 46;
		nmVKZFIXdWXLRiKfjMkjMIRZzkNj.Text = "<<<<";
		nmVKZFIXdWXLRiKfjMkjMIRZzkNj.UseVisualStyleBackColor = false;
		nmVKZFIXdWXLRiKfjMkjMIRZzkNj.Click += OnToggleTracePanelClick;
		yfMBtqObbHvSvUFvyFTmhEHvnqLXA.BorderStyle = BorderStyle.FixedSingle;
		yfMBtqObbHvSvUFvyFTmhEHvnqLXA.Dock = DockStyle.Fill;
		yfMBtqObbHvSvUFvyFTmhEHvnqLXA.Font = new Font("Microsoft Sans Serif", 10.2f);
		yfMBtqObbHvSvUFvyFTmhEHvnqLXA.Location = new Point(0, 123);
		yfMBtqObbHvSvUFvyFTmhEHvnqLXA.Margin = new Padding(0, 4, 4, 4);
		yfMBtqObbHvSvUFvyFTmhEHvnqLXA.JqZIRWxazbJuCraUxihRsnmwThKA = false;
		yfMBtqObbHvSvUFvyFTmhEHvnqLXA.Name = "impedanceAnalyzerChart21";
		yfMBtqObbHvSvUFvyFTmhEHvnqLXA.Size = new Size(811, 437);
		yfMBtqObbHvSvUFvyFTmhEHvnqLXA.TabIndex = 44;
		base.AutoScaleDimensions = new SizeF(8f, 16f);
		base.AutoScaleMode = AutoScaleMode.Font;
		BackColor = Color.White;
		base.Controls.Add(yfMBtqObbHvSvUFvyFTmhEHvnqLXA);
		base.Controls.Add(nmVKZFIXdWXLRiKfjMkjMIRZzkNj);
		base.Controls.Add(yAzdNRdEAvocmvHfdMLKZRodkzNW);
		base.Controls.Add(sAEXVpZMMZDhJcMFmsrprqtpbrIM);
		base.Margin = new Padding(3, 2, 3, 2);
		base.Name = "ScreenImpedance";
		base.Size = new Size(1011, 560);
		vWnEgDZltXaHgpyERHVOFpldieVC.ResumeLayout(performLayout: false);
		vWnEgDZltXaHgpyERHVOFpldieVC.PerformLayout();
		vJRTvGUFXodeGGoiRpMWUaZpBOLvA.ResumeLayout(performLayout: false);
		vJRTvGUFXodeGGoiRpMWUaZpBOLvA.PerformLayout();
		XObRSXaelgbxxGPFrbriNMRrHLgab.ResumeLayout(performLayout: false);
		XObRSXaelgbxxGPFrbriNMRrHLgab.PerformLayout();
		sAEXVpZMMZDhJcMFmsrprqtpbrIM.ResumeLayout(performLayout: false);
		sAEXVpZMMZDhJcMFmsrprqtpbrIM.PerformLayout();
		yAzdNRdEAvocmvHfdMLKZRodkzNW.ResumeLayout(performLayout: false);
		KreaiyWFQvxxCuBpBRgadFPHXMbh.ResumeLayout(performLayout: false);
		IVRNksekZwDYvhYLhPBfNDftiFnYA.ResumeLayout(performLayout: false);
		IVRNksekZwDYvhYLhPBfNDftiFnYA.PerformLayout();
		SgROWMsQegmUCIIPZenudQbUWzADA.ResumeLayout(performLayout: false);
		ResumeLayout(performLayout: false);
	}

	[CompilerGenerated]
	private bool IsActiveMemorySlot(ThemedCheckBox xbrixtIPckPCCLPHrkMwwYmkAUC_0)
	{
		return xbrixtIPckPCCLPHrkMwwYmkAUC_0.Index == bRsqtWJQZcdJexKDAfLcICzyEYtHA;
	}

	[CompilerGenerated]
	private bool IsActiveMemorySlot2(ThemedCheckBox xbrixtIPckPCCLPHrkMwwYmkAUC_0)
	{
		return xbrixtIPckPCCLPHrkMwwYmkAUC_0.Index == bRsqtWJQZcdJexKDAfLcICzyEYtHA;
	}

	[CompilerGenerated]
	private void DisableStartButtons()
	{
		((Control)colWeUfLDkMQMkqhHwbYcRQdSIBi).Enabled = false;
		((Control)FUFBAwzyKqgLYtUEDScQSPYObpYt).Enabled = false;
		((Control)JcjgwtPbCKULmXNkOaiabzMSXPDQ).Enabled = false;
	}

	[CompilerGenerated]
	private void EnableStartButtons()
	{
		((Control)colWeUfLDkMQMkqhHwbYcRQdSIBi).Enabled = true;
		((Control)JcjgwtPbCKULmXNkOaiabzMSXPDQ).Enabled = true;
		((Control)FUFBAwzyKqgLYtUEDScQSPYObpYt).Enabled = true;
	}

	[CompilerGenerated]
	private void StopChartUpdates()
	{
		yfMBtqObbHvSvUFvyFTmhEHvnqLXA.JqZIRWxazbJuCraUxihRsnmwThKA = false;
	}

	[CompilerGenerated]
	private void HandleCalibrationAborted()
	{
		((Control)JcjgwtPbCKULmXNkOaiabzMSXPDQ).Text = "Calibrate";
		MessageBox.Show(((IWin32Window)this), "Calibration aborted", "Impedance Analyzer");
		jbHbRyMONsxFSDCFjKLXaEYbtPrg = false;
		CWLlAQurtnTyZbDqUddSOpJTgCJdA = false;
		((Control)JcjgwtPbCKULmXNkOaiabzMSXPDQ).Enabled = true;
		((Control)colWeUfLDkMQMkqhHwbYcRQdSIBi).Enabled = true;
		((Control)FUFBAwzyKqgLYtUEDScQSPYObpYt).Enabled = true;
		EnableControls();
		phfmCijpnphVnfOPhMaxgKAyUAkt.Checked = false;
		dAVcXdFlyCNUZzjIEMmUXCZIrQpNA[bRsqtWJQZcdJexKDAfLcICzyEYtHA].Clear();
		UpdateTraces();
	}

	[CompilerGenerated]
	private void AdvanceCalibrationShunt()
	{
		viQdbVBoSeoOqyoXXpSFTmOmsqRVA--;
		ValidateAndApplyFrequencyInputs(bool_0: false, bool_1: false, bool_2: true);
	}

	[CompilerGenerated]
	private void PrepareShortCalibration()
	{
		MessageBox.Show(((IWin32Window)this), "Prepare for Shorted Probes Calibration", "Impedance Analyzer");
		lEqLRoHxZzNZtIykWGHTWSblBtIA = MeasurementEngine.IBGMxvEZvtkwsKIWsqIJvhyohtbx.Short;
		if (!AppSettings.Main.UseActivePlugIn)
		{
			viQdbVBoSeoOqyoXXpSFTmOmsqRVA = 0;
		}
		else
		{
			viQdbVBoSeoOqyoXXpSFTmOmsqRVA = 2;
		}
		ValidateAndApplyFrequencyInputs(bool_0: false, bool_1: false, bool_2: true);
	}

	[CompilerGenerated]
	private void HandleCalibrationStageComplete()
	{
		if (((HlUuUxPFBTfjLjOWlHihkGDhgXdj == MeasurementEngine.RiOsnXEDLBcYZXjXGZyRHJHfuLGd.OpenShort) & (lEqLRoHxZzNZtIykWGHTWSblBtIA == MeasurementEngine.IBGMxvEZvtkwsKIWsqIJvhyohtbx.Short) & (viQdbVBoSeoOqyoXXpSFTmOmsqRVA == 0)) | ((HlUuUxPFBTfjLjOWlHihkGDhgXdj == MeasurementEngine.RiOsnXEDLBcYZXjXGZyRHJHfuLGd.OpenShortRef) & (lEqLRoHxZzNZtIykWGHTWSblBtIA == MeasurementEngine.IBGMxvEZvtkwsKIWsqIJvhyohtbx.Ref) & (viQdbVBoSeoOqyoXXpSFTmOmsqRVA == 0)))
		{
			MeasurementEngine.SaveCalibration();
			double double_ = 0.0;
			TryGetStartFrequency(out double_);
			AppSettings.Main.CalibrationStart = double_;
			TryGetStopFrequency(out double_);
			AppSettings.Main.CalibrationEnd = double_;
			StatusBarHelper.SetCalibrationText(AppSettings.Main.CalibrationStart, AppSettings.Main.CalibrationEnd);
			if (AppSettings.Main.UseActivePlugIn)
			{
				viQdbVBoSeoOqyoXXpSFTmOmsqRVA = 2;
			}
			else
			{
				viQdbVBoSeoOqyoXXpSFTmOmsqRVA = 0;
			}
			lEqLRoHxZzNZtIykWGHTWSblBtIA = MeasurementEngine.IBGMxvEZvtkwsKIWsqIJvhyohtbx.None;
			HlUuUxPFBTfjLjOWlHihkGDhgXdj = MeasurementEngine.RiOsnXEDLBcYZXjXGZyRHJHfuLGd.None;
			jbHbRyMONsxFSDCFjKLXaEYbtPrg = false;
			((Control)JcjgwtPbCKULmXNkOaiabzMSXPDQ).Text = "Calibrate";
			((Control)colWeUfLDkMQMkqhHwbYcRQdSIBi).Enabled = true;
			((Control)JcjgwtPbCKULmXNkOaiabzMSXPDQ).Enabled = true;
			((Control)FUFBAwzyKqgLYtUEDScQSPYObpYt).Enabled = true;
			EnableControls();
			phfmCijpnphVnfOPhMaxgKAyUAkt.Checked = true;
			AppSettings.Main.UseCalibration = true;
			AppSettings.SaveToConfig();
			MessageBox.Show(((IWin32Window)this), "Calibration complete", "Impedance Analyzer");
			dAVcXdFlyCNUZzjIEMmUXCZIrQpNA[bRsqtWJQZcdJexKDAfLcICzyEYtHA].Clear();
			UpdateTraces();
			return;
		}
		ReferenceResistorForm kyXKixqyFgCfQrHYGJpjJCoJvDZt = new ReferenceResistorForm();
		try
		{
			kyXKixqyFgCfQrHYGJpjJCoJvDZt.UpdateView(AppSettings.Main.Reference);
			if (((Form)kyXKixqyFgCfQrHYGJpjJCoJvDZt).ShowDialog(((IWin32Window)this)) == DialogResult.OK)
			{
				AppSettings.Main.Reference = kyXKixqyFgCfQrHYGJpjJCoJvDZt.GQoBAKAlGtmXHlVWDfuCMdfPDJgyA;
			}
		}
		finally
		{
			if (kyXKixqyFgCfQrHYGJpjJCoJvDZt != null)
			{
				((IDisposable)kyXKixqyFgCfQrHYGJpjJCoJvDZt).Dispose();
			}
		}
		lEqLRoHxZzNZtIykWGHTWSblBtIA = MeasurementEngine.IBGMxvEZvtkwsKIWsqIJvhyohtbx.Ref;
		if (AppSettings.Main.UseActivePlugIn)
		{
			viQdbVBoSeoOqyoXXpSFTmOmsqRVA = 2;
		}
		else
		{
			viQdbVBoSeoOqyoXXpSFTmOmsqRVA = 0;
		}
		ValidateAndApplyFrequencyInputs(bool_0: false, bool_1: false, bool_2: true);
	}

	[CompilerGenerated]
	private void ResetButtonStateOnConnect()
	{
		((Control)colWeUfLDkMQMkqhHwbYcRQdSIBi).Text = "Single";
		((Control)FUFBAwzyKqgLYtUEDScQSPYObpYt).Text = "Continuous";
		if (xrjKLQQuBftEdGWZGIAiDpnOidABA.QGhkwnKipLaVfMopEobeEaduQuTu)
		{
			((Control)colWeUfLDkMQMkqhHwbYcRQdSIBi).Enabled = true;
			((Control)JcjgwtPbCKULmXNkOaiabzMSXPDQ).Enabled = true;
			((Control)FUFBAwzyKqgLYtUEDScQSPYObpYt).Enabled = true;
		}
		EnableControls();
	}
}
