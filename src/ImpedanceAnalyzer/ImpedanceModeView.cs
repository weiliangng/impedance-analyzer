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

		internal void HzqDAPdPgcaAOedrBeBxHJVHLzfsE()
		{
			JZUATUErCBxOOgPEFxzXBrotBwuT.yfMBtqObbHvSvUFvyFTmhEHvnqLXA.dRPISlaiEPCcLJNmORtgQVypQXroA(UsckDTTmQwlfTgkMtQguXCbKIvwV.Series.aHObJCevTxesdCNKgZOLKlsmpYtub);
			JZUATUErCBxOOgPEFxzXBrotBwuT.yfMBtqObbHvSvUFvyFTmhEHvnqLXA.foNuKkDdNNUERIAXmvvqVrAWePYx(arrgjzHYOWhVCSxnziiOBdzBHyQp);
			JZUATUErCBxOOgPEFxzXBrotBwuT.nlJaTuKOZzrXBtSJBjilwBaGMeumA.OkgXUhaRAjZwAsGLhWxICuwPySlC(UsckDTTmQwlfTgkMtQguXCbKIvwV.Series);
		}
	}

	[CompilerGenerated]
	private sealed class LvTcnaocolEKPMEEPNisHBsyfHzJ
	{
		public DataSeries pZHfEDcFDAIqnZpOriDXdwEFVnJT;

		internal bool RBsrLTsblfWdxBTGmUVzZUDhQiyp(DataSeries tuxmkENhMZAHmJEmfrIWkRcuOcGw_0)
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

		internal bool OufTGqVWkoVutdAQTGzQbRMJOnBRA(DataItem aaSxhnEtShaKErJkhuzEQsgTyVOe_0)
		{
			return aaSxhnEtShaKErJkhuzEQsgTyVOe_0.aWOoYqNDDpgZyuVOKhqPhiUvLvOJ >= 0;
		}

		internal string fTVoMGTXKOqpdJnGHfmAawZqlFXvA(DataItem aaSxhnEtShaKErJkhuzEQsgTyVOe_0)
		{
			return aaSxhnEtShaKErJkhuzEQsgTyVOe_0.Identity;
		}

		internal bool LgfecAiUnZRwjBohygDCSXqxZflfA(DataItem aaSxhnEtShaKErJkhuzEQsgTyVOe_0)
		{
			return aaSxhnEtShaKErJkhuzEQsgTyVOe_0.aWOoYqNDDpgZyuVOKhqPhiUvLvOJ >= 0;
		}

		internal double xEvgxzWjsoPvmDZEOhfyaXqcZXRF(DataItem aaSxhnEtShaKErJkhuzEQsgTyVOe_0)
		{
			return aaSxhnEtShaKErJkhuzEQsgTyVOe_0.GQoBAKAlGtmXHlVWDfuCMdfPDJgyA;
		}

		internal double SmPQNXLqLnrhqXNDldlyDgVsKOjIb(DataSeries tuxmkENhMZAHmJEmfrIWkRcuOcGw_0)
		{
			return tuxmkENhMZAHmJEmfrIWkRcuOcGw_0.aHObJCevTxesdCNKgZOLKlsmpYtub;
		}

		internal double diGIZmJtMFrMFYJKpHRjajyitJjV(DataSeries tuxmkENhMZAHmJEmfrIWkRcuOcGw_0)
		{
			return tuxmkENhMZAHmJEmfrIWkRcuOcGw_0.aHObJCevTxesdCNKgZOLKlsmpYtub;
		}

		internal bool eMjNktFCJLwpNdTRdiuoqmDLxQTt(DataItem aaSxhnEtShaKErJkhuzEQsgTyVOe_0)
		{
			return smethod_0(aaSxhnEtShaKErJkhuzEQsgTyVOe_0.Identity, "Frequency");
		}

		internal static bool smethod_0(string string_0, string string_1)
		{
			return string_0 == string_1;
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
		VEARtSwJaQaUehXOxPaOMKmWstfUA();
		for (int i = 0; i < 8; i++)
		{
			dAVcXdFlyCNUZzjIEMmUXCZIrQpNA.Add(new List<DataSeries>());
			abOOpDsRkYbESyfjTFNDBsuqktycb.Add(string.Empty);
		}
		smethod_0((Control)yAzdNRdEAvocmvHfdMLKZRodkzNW, TraceSettingsRow.dIhiwGftHvfHLZjlamNBXCZXhqom + 22);
		nlJaTuKOZzrXBtSJBjilwBaGMeumA.xKdhBQksyhaVvWMOblXSADANePah += vIPEkTeUssSbAcrCfzsxKWWimjPN;
		yfMBtqObbHvSvUFvyFTmhEHvnqLXA.ExSdRBDLEJksicwMLGkxUFCsFtaVA += RcAlhOYWWvhSYZMKQDfQohXdROrV;
		NlNlSSBBdJttYZoTFVrxNuQYWrxe = new List<TraceData>();
		kAKGWvJoaHCOOGbSJpBSvHWqUNZt();
		smethod_1(sVspHOAuCABbEGFflszjpoWtfKsG, AppSettings.Main.UsePhaseCompensation);
		smethod_1(phfmCijpnphVnfOPhMaxgKAyUAkt, AppSettings.Main.UseCalibration);
		TrCrvDfsVaRpGDgBgbJKdRmTioLm.Text = AppSettings.Main.Shunt1Limit.ToString("0.0");
		cRIboupUpvJfsdGBHlcLTGzacqAi.Text = AppSettings.Main.Shunt2Limit.ToString("0.0");
		XQTuiEMcFfKbWulGPigyTYFhUpVP.TextChanged += PUhACBhfKohKXeLHhibXoMdaFgJqc;
		mybxqrthEpuDxoxwpCxnjDlNiOvaA.TextChanged += PUhACBhfKohKXeLHhibXoMdaFgJqc;
		goMATErYXbdddcdsFeeGMmnCnKwt.TextChanged += lPozFaoRxfCFpXpqKmAzxKgtEHnl;
		qnibluFNNRwUSJJqwuKhznBpEpSe.TextChanged += lPozFaoRxfCFpXpqKmAzxKgtEHnl;
		MNjAbwSDHwwAGfXcUlcvdXKStlmj.TextChanged += tnxyZBHtKWuCOnaBfEnbdwBVSKjw;
		jUMXOsDgTqSmHrOCPQrBrwxALwoN.SelectedIndexChanged += GDzexWOwCrerrnWZumiVVPATKPHL;
		riSaBalyaIUNLRNniNbfKbUzKPYo.TextChanged += uYFoXanjTBiTCITFMMLSxVKRfMdh;
		foreach (ThemedCheckBox item in YAbPGcKMEtwkqdNqnAMJiYZIvIjP)
		{
			item.CheckStateChanged += fnfmwsmLifrcXZcXBzkavpwJFBzh;
		}
	}

	private void uYFoXanjTBiTCITFMMLSxVKRfMdh(object sender, EventArgs e)
	{
		abOOpDsRkYbESyfjTFNDBsuqktycb[bRsqtWJQZcdJexKDAfLcICzyEYtHA] = smethod_2((Control)riSaBalyaIUNLRNniNbfKbUzKPYo);
	}

	private void fnfmwsmLifrcXZcXBzkavpwJFBzh(object sender, EventArgs e)
	{
		if (!(sender is ThemedCheckBox xBRIXtIPckPCCLPHrkMwwYmkAUC))
		{
			return;
		}
		if (smethod_3((CheckBox)xBRIXtIPckPCCLPHrkMwwYmkAUC) != CheckState.Checked || bRsqtWJQZcdJexKDAfLcICzyEYtHA == xBRIXtIPckPCCLPHrkMwwYmkAUC.Index)
		{
			if (smethod_3((CheckBox)xBRIXtIPckPCCLPHrkMwwYmkAUC) == CheckState.Indeterminate && dAVcXdFlyCNUZzjIEMmUXCZIrQpNA[xBRIXtIPckPCCLPHrkMwwYmkAUC.Index].Count == 0)
			{
				smethod_4((CheckBox)xBRIXtIPckPCCLPHrkMwwYmkAUC, CheckState.Checked);
				return;
			}
		}
		else
		{
			smethod_4((CheckBox)YAbPGcKMEtwkqdNqnAMJiYZIvIjP.Where((ThemedCheckBox xbrixtIPckPCCLPHrkMwwYmkAUC_0) => xbrixtIPckPCCLPHrkMwwYmkAUC_0.Index == bRsqtWJQZcdJexKDAfLcICzyEYtHA).Single(), CheckState.Unchecked);
			bRsqtWJQZcdJexKDAfLcICzyEYtHA = xBRIXtIPckPCCLPHrkMwwYmkAUC.Index;
		}
		bool flag = false;
		foreach (ThemedCheckBox item in YAbPGcKMEtwkqdNqnAMJiYZIvIjP)
		{
			if (smethod_3((CheckBox)item) == CheckState.Checked)
			{
				flag = true;
				break;
			}
		}
		if (!flag)
		{
			smethod_4((CheckBox)YAbPGcKMEtwkqdNqnAMJiYZIvIjP.Where((ThemedCheckBox xbrixtIPckPCCLPHrkMwwYmkAUC_0) => xbrixtIPckPCCLPHrkMwwYmkAUC_0.Index == bRsqtWJQZcdJexKDAfLcICzyEYtHA).Single(), CheckState.Checked);
		}
		foreach (ThemedCheckBox item2 in YAbPGcKMEtwkqdNqnAMJiYZIvIjP)
		{
			switch (smethod_3((CheckBox)item2))
			{
			case CheckState.Unchecked:
				if (dAVcXdFlyCNUZzjIEMmUXCZIrQpNA[item2.Index].Count != 0)
				{
					smethod_5(bRLiDAWppDTvGKNmUDTBoRPYgqxJ, (Control)item2, "Hidden results");
				}
				else
				{
					smethod_5(bRLiDAWppDTvGKNmUDTBoRPYgqxJ, (Control)item2, "Empty memory");
				}
				break;
			case CheckState.Checked:
				smethod_5(bRLiDAWppDTvGKNmUDTBoRPYgqxJ, (Control)item2, "Active memory");
				break;
			case CheckState.Indeterminate:
				smethod_5(bRLiDAWppDTvGKNmUDTBoRPYgqxJ, (Control)item2, "Display for comparison");
				break;
			}
		}
		foNuKkDdNNUERIAXmvvqVrAWePYx();
	}

	internal void AttachDevice(AnalogDiscoveryDevice ghieJIIhPbuwznuKIRfNdfesAcLk_0)
	{
		xrjKLQQuBftEdGWZGIAiDpnOidABA = ghieJIIhPbuwznuKIRfNdfesAcLk_0;
		xrjKLQQuBftEdGWZGIAiDpnOidABA.DeviceConnected += tXdfMDciFvJZqCPuJIaHeUqCILON;
		xrjKLQQuBftEdGWZGIAiDpnOidABA.DeviceError += jwDwFlvdaXMDYvbwCxclcXxeEgOF;
		xIFNvUamwvpWPwYqHqcfSqKUoHob.OkgXUhaRAjZwAsGLhWxICuwPySlC(xrjKLQQuBftEdGWZGIAiDpnOidABA);
		if (!xrjKLQQuBftEdGWZGIAiDpnOidABA.QGhkwnKipLaVfMopEobeEaduQuTu)
		{
			smethod_6((Control)colWeUfLDkMQMkqhHwbYcRQdSIBi, bool_0: false);
			smethod_6((Control)FUFBAwzyKqgLYtUEDScQSPYObpYt, bool_0: false);
			smethod_6((Control)JcjgwtPbCKULmXNkOaiabzMSXPDQ, bool_0: false);
		}
	}

	private void jwDwFlvdaXMDYvbwCxclcXxeEgOF(object object_0, DeviceErrorEventArgs hSrbTokTtkkGIfgaoFRqqfSVnovz_0)
	{
		smethod_7((Control)this, (Delegate)(Action)delegate
		{
			smethod_6((Control)colWeUfLDkMQMkqhHwbYcRQdSIBi, bool_0: false);
			smethod_6((Control)FUFBAwzyKqgLYtUEDScQSPYObpYt, bool_0: false);
			smethod_6((Control)JcjgwtPbCKULmXNkOaiabzMSXPDQ, bool_0: false);
		});
	}

	private void tXdfMDciFvJZqCPuJIaHeUqCILON(object object_0, DeviceConnectedEventArgs yCbHKdSWOSFmxhKEkaHiVTEPGxlz_0)
	{
		smethod_7((Control)this, (Delegate)(Action)delegate
		{
			smethod_6((Control)colWeUfLDkMQMkqhHwbYcRQdSIBi, bool_0: true);
			smethod_6((Control)JcjgwtPbCKULmXNkOaiabzMSXPDQ, bool_0: true);
			smethod_6((Control)FUFBAwzyKqgLYtUEDScQSPYObpYt, bool_0: true);
		});
	}

	public void StartMeasurement()
	{
		if (znwbhFrLzHCqUeMHLnLMljdIztOIA != null && znwbhFrLzHCqUeMHLnLMljdIztOIA.PAPXSYmUoEsXQrPLFLcQJEljPghg)
		{
			znwbhFrLzHCqUeMHLnLMljdIztOIA.StartMeasurement();
		}
	}

	private void GDzexWOwCrerrnWZumiVVPATKPHL(object sender, EventArgs e)
	{
		AppSettings.Main.Speed = (int)ykpDcqZOFcgKHgNDYMowObyTxHPF();
		AppSettings.SaveToConfig();
	}

	private void tnxyZBHtKWuCOnaBfEnbdwBVSKjw(object sender, EventArgs e)
	{
		AppSettings.Main.Samples = UrqBdTdmORIBcClMGGUgVuPnCrtcB();
		AppSettings.SaveToConfig();
	}

	private void vIPEkTeUssSbAcrCfzsxKWWimjPN(object sender, EventArgs e)
	{
		AppSettings.SaveToConfig();
		foNuKkDdNNUERIAXmvvqVrAWePYx();
	}

	private List<TraceData> bBnpBUGQyehemoaKEugpVdopatpP()
	{
		double num = 1.2;
		List<TraceData> list = new List<TraceData>();
		foreach (ThemedCheckBox item in YAbPGcKMEtwkqdNqnAMJiYZIvIjP)
		{
			if (smethod_3((CheckBox)item) != CheckState.Indeterminate)
			{
				continue;
			}
			List<TraceData> list2 = nlJaTuKOZzrXBtSJBjilwBaGMeumA.CHESIeLrhMBhUMMsAwVsliMeGPlK();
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
					item2.xDfcAQWXXUdNbTlITDhkjYkimPZh(item3);
				}
			}
			list.AddRange(list2);
		}
		return list;
	}

	private void foNuKkDdNNUERIAXmvvqVrAWePYx()
	{
		NlNlSSBBdJttYZoTFVrxNuQYWrxe.Clear();
		NlNlSSBBdJttYZoTFVrxNuQYWrxe.AddRange(bBnpBUGQyehemoaKEugpVdopatpP());
		List<TraceData> list = nlJaTuKOZzrXBtSJBjilwBaGMeumA.CHESIeLrhMBhUMMsAwVsliMeGPlK();
		foreach (TraceData item in list)
		{
			foreach (DataSeries item2 in dAVcXdFlyCNUZzjIEMmUXCZIrQpNA[bRsqtWJQZcdJexKDAfLcICzyEYtHA])
			{
				item.xDfcAQWXXUdNbTlITDhkjYkimPZh(item2);
			}
		}
		NlNlSSBBdJttYZoTFVrxNuQYWrxe.AddRange(list);
		smethod_8((Control)riSaBalyaIUNLRNniNbfKbUzKPYo, abOOpDsRkYbESyfjTFNDBsuqktycb[bRsqtWJQZcdJexKDAfLcICzyEYtHA]);
		yfMBtqObbHvSvUFvyFTmhEHvnqLXA.foNuKkDdNNUERIAXmvvqVrAWePYx(NlNlSSBBdJttYZoTFVrxNuQYWrxe);
	}

	private void lPozFaoRxfCFpXpqKmAzxKgtEHnl(object sender, EventArgs e)
	{
		smethod_9(hQNjXMLzOsDzFRhrtcDyIOzznrqu, bool_0: true);
	}

	private void PUhACBhfKohKXeLHhibXoMdaFgJqc(object sender, EventArgs e)
	{
		double double_ = 0.0;
		if (wUJXHllLZSBAWVOzrheTvkbbXYUQ(out double_))
		{
			AppSettings.Main.StartFrequency = double_;
		}
		if (jGyKyTXTDpnciHGelmoSNafLJQVP(out double_))
		{
			AppSettings.Main.StopFrequency = double_;
		}
		AppSettings.SaveToConfig();
		smethod_9(TRUojkFNrEeNYIxlBFQWcqtWIPdCb, bool_0: true);
	}

	private void kAKGWvJoaHCOOGbSJpBSvHWqUNZt()
	{
		smethod_11(smethod_10(gIfeRigCWImUrMWLYVdfgwvSQeGkA));
		smethod_12(smethod_10(gIfeRigCWImUrMWLYVdfgwvSQeGkA), (object)new UnitOption("10 mVpp", 0.005));
		smethod_12(smethod_10(gIfeRigCWImUrMWLYVdfgwvSQeGkA), (object)new UnitOption("20 mVpp", 0.01));
		smethod_12(smethod_10(gIfeRigCWImUrMWLYVdfgwvSQeGkA), (object)new UnitOption("50 mVpp", 0.025));
		smethod_12(smethod_10(gIfeRigCWImUrMWLYVdfgwvSQeGkA), (object)new UnitOption("100 mVpp", 0.05));
		smethod_12(smethod_10(gIfeRigCWImUrMWLYVdfgwvSQeGkA), (object)new UnitOption("200 mVpp", 0.1));
		smethod_12(smethod_10(gIfeRigCWImUrMWLYVdfgwvSQeGkA), (object)new UnitOption("500 mVpp", 0.25));
		smethod_12(smethod_10(gIfeRigCWImUrMWLYVdfgwvSQeGkA), (object)new UnitOption("1 Vpp", 0.5));
		smethod_12(smethod_10(gIfeRigCWImUrMWLYVdfgwvSQeGkA), (object)new UnitOption("2 Vpp", 1.0));
		smethod_12(smethod_10(gIfeRigCWImUrMWLYVdfgwvSQeGkA), (object)new UnitOption("2.5 Vpp", 1.25));
		smethod_12(smethod_10(gIfeRigCWImUrMWLYVdfgwvSQeGkA), (object)new UnitOption("3 Vpp", 1.5));
		smethod_12(smethod_10(gIfeRigCWImUrMWLYVdfgwvSQeGkA), (object)new UnitOption("4 Vpp", 2.0));
		smethod_13((ListControl)gIfeRigCWImUrMWLYVdfgwvSQeGkA, AppSettings.Main.MaxAmplitudeIndex);
		smethod_11(smethod_10(MNjAbwSDHwwAGfXcUlcvdXKStlmj));
		smethod_12(smethod_10(MNjAbwSDHwwAGfXcUlcvdXKStlmj), (object)10);
		smethod_12(smethod_10(MNjAbwSDHwwAGfXcUlcvdXKStlmj), (object)20);
		smethod_12(smethod_10(MNjAbwSDHwwAGfXcUlcvdXKStlmj), (object)50);
		smethod_12(smethod_10(MNjAbwSDHwwAGfXcUlcvdXKStlmj), (object)100);
		smethod_12(smethod_10(MNjAbwSDHwwAGfXcUlcvdXKStlmj), (object)200);
		smethod_12(smethod_10(MNjAbwSDHwwAGfXcUlcvdXKStlmj), (object)300);
		smethod_12(smethod_10(MNjAbwSDHwwAGfXcUlcvdXKStlmj), (object)500);
		smethod_12(smethod_10(MNjAbwSDHwwAGfXcUlcvdXKStlmj), (object)1000);
		smethod_13((ListControl)MNjAbwSDHwwAGfXcUlcvdXKStlmj, 4);
		smethod_11(smethod_10(XQTuiEMcFfKbWulGPigyTYFhUpVP));
		ComboBox.ObjectCollection objectCollection_ = smethod_10(XQTuiEMcFfKbWulGPigyTYFhUpVP);
		object[] object_ = UnitFormatter.HoQuAXikgCorsrLYIxiLcSvMwAwL();
		smethod_14(objectCollection_, object_);
		smethod_13((ListControl)XQTuiEMcFfKbWulGPigyTYFhUpVP, 6);
		smethod_11(smethod_10(mybxqrthEpuDxoxwpCxnjDlNiOvaA));
		ComboBox.ObjectCollection objectCollection_2 = smethod_10(mybxqrthEpuDxoxwpCxnjDlNiOvaA);
		object_ = UnitFormatter.HoQuAXikgCorsrLYIxiLcSvMwAwL();
		smethod_14(objectCollection_2, object_);
		smethod_13((ListControl)mybxqrthEpuDxoxwpCxnjDlNiOvaA, 20);
		smethod_11(smethod_10(qnibluFNNRwUSJJqwuKhznBpEpSe));
		ComboBox.ObjectCollection objectCollection_3 = smethod_10(qnibluFNNRwUSJJqwuKhznBpEpSe);
		object_ = UnitFormatter.HoQuAXikgCorsrLYIxiLcSvMwAwL();
		smethod_14(objectCollection_3, object_);
		smethod_13((ListControl)qnibluFNNRwUSJJqwuKhznBpEpSe, 15);
		smethod_11(smethod_10(goMATErYXbdddcdsFeeGMmnCnKwt));
		ComboBox.ObjectCollection objectCollection_4 = smethod_10(goMATErYXbdddcdsFeeGMmnCnKwt);
		object_ = UnitFormatter.HoQuAXikgCorsrLYIxiLcSvMwAwL();
		smethod_14(objectCollection_4, object_);
		smethod_13((ListControl)goMATErYXbdddcdsFeeGMmnCnKwt, 15);
		smethod_8((Control)XQTuiEMcFfKbWulGPigyTYFhUpVP, UnitFormatter.CCYxfiQNNdfrowXOkyWBZWAfAyGu(AppSettings.Main.StartFrequency, 3, 0, bool_0: true, "Hz", bool_1: true));
		smethod_8((Control)mybxqrthEpuDxoxwpCxnjDlNiOvaA, UnitFormatter.CCYxfiQNNdfrowXOkyWBZWAfAyGu(AppSettings.Main.StopFrequency, 3, 0, bool_0: true, "Hz", bool_1: true));
		MNjAbwSDHwwAGfXcUlcvdXKStlmj.Text = AppSettings.Main.Samples.ToString();
		jUMXOsDgTqSmHrOCPQrBrwxALwoN.SelectedIndex = AppSettings.Main.Speed;
	}

	private void RcAlhOYWWvhSYZMKQDfQohXdROrV(object object_0, MeasurementProgressEventArgs njISvSQjmYOmlLRjOwzCxzBAbNcy_0)
	{
		if ((znwbhFrLzHCqUeMHLnLMljdIztOIA != null && znwbhFrLzHCqUeMHLnLMljdIztOIA.PAPXSYmUoEsXQrPLFLcQJEljPghg) || dAVcXdFlyCNUZzjIEMmUXCZIrQpNA[bRsqtWJQZcdJexKDAfLcICzyEYtHA] == null)
		{
			return;
		}
		List<DataSeries> object_1 = dAVcXdFlyCNUZzjIEMmUXCZIrQpNA[bRsqtWJQZcdJexKDAfLcICzyEYtHA];
		bool bool_ = false;
		try
		{
			smethod_15((object)object_1, ref bool_);
			for (int i = 1; i < dAVcXdFlyCNUZzjIEMmUXCZIrQpNA[bRsqtWJQZcdJexKDAfLcICzyEYtHA].Count; i++)
			{
				if (dAVcXdFlyCNUZzjIEMmUXCZIrQpNA[bRsqtWJQZcdJexKDAfLcICzyEYtHA][i - 1].GioAdmJAeFCNAotEhreuklqzFFTk[0].aHObJCevTxesdCNKgZOLKlsmpYtub <= njISvSQjmYOmlLRjOwzCxzBAbNcy_0.aHObJCevTxesdCNKgZOLKlsmpYtub && !(dAVcXdFlyCNUZzjIEMmUXCZIrQpNA[bRsqtWJQZcdJexKDAfLcICzyEYtHA][i].GioAdmJAeFCNAotEhreuklqzFFTk[0].aHObJCevTxesdCNKgZOLKlsmpYtub < njISvSQjmYOmlLRjOwzCxzBAbNcy_0.aHObJCevTxesdCNKgZOLKlsmpYtub))
				{
					nlJaTuKOZzrXBtSJBjilwBaGMeumA.OkgXUhaRAjZwAsGLhWxICuwPySlC(dAVcXdFlyCNUZzjIEMmUXCZIrQpNA[bRsqtWJQZcdJexKDAfLcICzyEYtHA][i]);
					break;
				}
			}
		}
		finally
		{
			if (bool_)
			{
				smethod_16((object)object_1);
			}
		}
	}

	private SweepMeasurementWorker.hSODxIsDeZerEKXyJkQkTUJRBTsT ykpDcqZOFcgKHgNDYMowObyTxHPF()
	{
		return smethod_17((ListControl)jUMXOsDgTqSmHrOCPQrBrwxALwoN) switch
		{
			0 => SweepMeasurementWorker.hSODxIsDeZerEKXyJkQkTUJRBTsT.Low, 
			1 => SweepMeasurementWorker.hSODxIsDeZerEKXyJkQkTUJRBTsT.Medium, 
			2 => SweepMeasurementWorker.hSODxIsDeZerEKXyJkQkTUJRBTsT.High, 
			_ => SweepMeasurementWorker.hSODxIsDeZerEKXyJkQkTUJRBTsT.Medium, 
		};
	}

	private double LMwLMfkUOpeNjvGfGbSFOTbFhiCCA()
	{
		return ((UnitOption)smethod_18(gIfeRigCWImUrMWLYVdfgwvSQeGkA)).GQoBAKAlGtmXHlVWDfuCMdfPDJgyA;
	}

	private int UrqBdTdmORIBcClMGGUgVuPnCrtcB()
	{
		return int.Parse(smethod_2((Control)MNjAbwSDHwwAGfXcUlcvdXKStlmj));
	}

	private bool wUJXHllLZSBAWVOzrheTvkbbXYUQ(out double double_0)
	{
		double_0 = 0.0;
		if (smethod_19(TRUojkFNrEeNYIxlBFQWcqtWIPdCb))
		{
			if (!UnitFormatter.SSUBwFdISHXwydOpwFZwBXhxNTTL(smethod_2((Control)XQTuiEMcFfKbWulGPigyTYFhUpVP), out double_0))
			{
				return false;
			}
		}
		else
		{
			if (!UnitFormatter.SSUBwFdISHXwydOpwFZwBXhxNTTL(smethod_2((Control)qnibluFNNRwUSJJqwuKhznBpEpSe), out var double_1))
			{
				return false;
			}
			if (!UnitFormatter.SSUBwFdISHXwydOpwFZwBXhxNTTL(smethod_2((Control)goMATErYXbdddcdsFeeGMmnCnKwt), out var double_2))
			{
				return false;
			}
			double_0 = double_1 - double_2 / 2.0;
		}
		return true;
	}

	private bool jGyKyTXTDpnciHGelmoSNafLJQVP(out double double_0)
	{
		double_0 = 0.0;
		if (smethod_19(TRUojkFNrEeNYIxlBFQWcqtWIPdCb))
		{
			if (!UnitFormatter.SSUBwFdISHXwydOpwFZwBXhxNTTL(smethod_2((Control)mybxqrthEpuDxoxwpCxnjDlNiOvaA), out double_0))
			{
				return false;
			}
		}
		else
		{
			if (!UnitFormatter.SSUBwFdISHXwydOpwFZwBXhxNTTL(smethod_2((Control)qnibluFNNRwUSJJqwuKhznBpEpSe), out var double_1))
			{
				return false;
			}
			if (!UnitFormatter.SSUBwFdISHXwydOpwFZwBXhxNTTL(smethod_2((Control)goMATErYXbdddcdsFeeGMmnCnKwt), out var double_2))
			{
				return false;
			}
			double_0 = double_1 + double_2 / 2.0;
		}
		return true;
	}

	private void XsltxoYIJKHgYjnHhlztRkpvBojT(object sender, EventArgs e)
	{
		if (znwbhFrLzHCqUeMHLnLMljdIztOIA != null && znwbhFrLzHCqUeMHLnLMljdIztOIA.PAPXSYmUoEsXQrPLFLcQJEljPghg)
		{
			if (znwbhFrLzHCqUeMHLnLMljdIztOIA != null)
			{
				znwbhFrLzHCqUeMHLnLMljdIztOIA.StartMeasurement();
			}
			return;
		}
		bool bool_ = smethod_20(phfmCijpnphVnfOPhMaxgKAyUAkt);
		if (!pqYaiJYoyqzJrZqozhUINlFflBKu(bool_, bool_1: false, bool_2: false))
		{
			smethod_21("Invalid frequency settings", "Impedance Analyzer");
			return;
		}
		smethod_8((Control)colWeUfLDkMQMkqhHwbYcRQdSIBi, "Stop");
		smethod_6((Control)JcjgwtPbCKULmXNkOaiabzMSXPDQ, bool_0: false);
		smethod_6((Control)FUFBAwzyKqgLYtUEDScQSPYObpYt, bool_0: false);
	}

	private void ZxmeOKSnIZAwjcGUivZGLLasgYsgb()
	{
		smethod_6((Control)TrCrvDfsVaRpGDgBgbJKdRmTioLm, bool_0: false);
		smethod_6((Control)cRIboupUpvJfsdGBHlcLTGzacqAi, bool_0: false);
		smethod_6((Control)qnibluFNNRwUSJJqwuKhznBpEpSe, bool_0: false);
		smethod_6((Control)MNjAbwSDHwwAGfXcUlcvdXKStlmj, bool_0: false);
		smethod_6((Control)goMATErYXbdddcdsFeeGMmnCnKwt, bool_0: false);
		smethod_6((Control)XQTuiEMcFfKbWulGPigyTYFhUpVP, bool_0: false);
		smethod_6((Control)mybxqrthEpuDxoxwpCxnjDlNiOvaA, bool_0: false);
		smethod_6((Control)phfmCijpnphVnfOPhMaxgKAyUAkt, bool_0: false);
		smethod_6((Control)hQNjXMLzOsDzFRhrtcDyIOzznrqu, bool_0: false);
		smethod_6((Control)TRUojkFNrEeNYIxlBFQWcqtWIPdCb, bool_0: false);
		smethod_6((Control)sVspHOAuCABbEGFflszjpoWtfKsG, bool_0: false);
		smethod_6((Control)jUMXOsDgTqSmHrOCPQrBrwxALwoN, bool_0: false);
		smethod_6((Control)msysgNkPEmzvpcfSupPgdPKJCxjhA, bool_0: false);
		smethod_6((Control)fzJomdlBDxBRyAbgGpTmitoDVpCeA, bool_0: false);
		smethod_6((Control)caFKQgEijIfiSJDwaWZIbsYeHHAe, bool_0: false);
		foreach (ThemedCheckBox item in YAbPGcKMEtwkqdNqnAMJiYZIvIjP)
		{
			smethod_6((Control)item, bool_0: false);
		}
	}

	private void GsnFIIdBsmiJrWPtSEWafwNuTJvl()
	{
		smethod_6((Control)TrCrvDfsVaRpGDgBgbJKdRmTioLm, bool_0: true);
		smethod_6((Control)cRIboupUpvJfsdGBHlcLTGzacqAi, bool_0: true);
		smethod_6((Control)qnibluFNNRwUSJJqwuKhznBpEpSe, bool_0: true);
		smethod_6((Control)MNjAbwSDHwwAGfXcUlcvdXKStlmj, bool_0: true);
		smethod_6((Control)goMATErYXbdddcdsFeeGMmnCnKwt, bool_0: true);
		smethod_6((Control)XQTuiEMcFfKbWulGPigyTYFhUpVP, bool_0: true);
		smethod_6((Control)mybxqrthEpuDxoxwpCxnjDlNiOvaA, bool_0: true);
		smethod_6((Control)phfmCijpnphVnfOPhMaxgKAyUAkt, bool_0: true);
		smethod_6((Control)hQNjXMLzOsDzFRhrtcDyIOzznrqu, bool_0: true);
		smethod_6((Control)TRUojkFNrEeNYIxlBFQWcqtWIPdCb, bool_0: true);
		smethod_6((Control)sVspHOAuCABbEGFflszjpoWtfKsG, bool_0: true);
		smethod_6((Control)jUMXOsDgTqSmHrOCPQrBrwxALwoN, bool_0: true);
		smethod_6((Control)msysgNkPEmzvpcfSupPgdPKJCxjhA, bool_0: true);
		smethod_6((Control)fzJomdlBDxBRyAbgGpTmitoDVpCeA, bool_0: true);
		smethod_6((Control)caFKQgEijIfiSJDwaWZIbsYeHHAe, bool_0: true);
		foreach (ThemedCheckBox item in YAbPGcKMEtwkqdNqnAMJiYZIvIjP)
		{
			smethod_6((Control)item, bool_0: true);
		}
	}

	private bool pqYaiJYoyqzJrZqozhUINlFflBKu(bool bool_0, bool bool_1, bool bool_2)
	{
		bool flag = true;
		int num = UrqBdTdmORIBcClMGGUgVuPnCrtcB();
		double double_ = LMwLMfkUOpeNjvGfGbSFOTbFhiCCA();
		if (!wUJXHllLZSBAWVOzrheTvkbbXYUQ(out var double_2))
		{
			flag = false;
		}
		if (!jGyKyTXTDpnciHGelmoSNafLJQVP(out var double_3))
		{
			flag = false;
		}
		if (flag && !(double_2 >= double_3 || double_2 < 1.0 || double_3 > 20000000.0))
		{
			if (smethod_19(TRUojkFNrEeNYIxlBFQWcqtWIPdCb))
			{
				smethod_8((Control)qnibluFNNRwUSJJqwuKhznBpEpSe, UnitFormatter.CCYxfiQNNdfrowXOkyWBZWAfAyGu((double_3 - double_2) / 2.0 + double_2, 3, 0, bool_0: true, "Hz", bool_1: true));
				smethod_8((Control)goMATErYXbdddcdsFeeGMmnCnKwt, UnitFormatter.CCYxfiQNNdfrowXOkyWBZWAfAyGu(double_3 - double_2, 3, 0, bool_0: true, "Hz", bool_1: true));
				smethod_9(TRUojkFNrEeNYIxlBFQWcqtWIPdCb, bool_0: true);
			}
			else
			{
				smethod_8((Control)XQTuiEMcFfKbWulGPigyTYFhUpVP, UnitFormatter.CCYxfiQNNdfrowXOkyWBZWAfAyGu(double_2, 3, 0, bool_0: true, "Hz", bool_1: true));
				smethod_8((Control)mybxqrthEpuDxoxwpCxnjDlNiOvaA, UnitFormatter.CCYxfiQNNdfrowXOkyWBZWAfAyGu(double_3, 3, 0, bool_0: true, "Hz", bool_1: true));
				smethod_9(hQNjXMLzOsDzFRhrtcDyIOzznrqu, bool_0: true);
			}
			yfMBtqObbHvSvUFvyFTmhEHvnqLXA.jKwURlLiCOBaagRlKpyvifHEHckib(double_2, double_3, bool_0: true);
			List<DataSeries> object_ = dAVcXdFlyCNUZzjIEMmUXCZIrQpNA[bRsqtWJQZcdJexKDAfLcICzyEYtHA];
			bool bool_3 = false;
			try
			{
				smethod_15((object)object_, ref bool_3);
				dAVcXdFlyCNUZzjIEMmUXCZIrQpNA[bRsqtWJQZcdJexKDAfLcICzyEYtHA] = new List<DataSeries>();
			}
			finally
			{
				if (bool_3)
				{
					smethod_16((object)object_);
				}
			}
			NlNlSSBBdJttYZoTFVrxNuQYWrxe.Clear();
			NlNlSSBBdJttYZoTFVrxNuQYWrxe.AddRange(bBnpBUGQyehemoaKEugpVdopatpP());
			jJNQQPNxUAdglhWlVSwpGlrwCNPW.Clear();
			jJNQQPNxUAdglhWlVSwpGlrwCNPW.AddRange(nlJaTuKOZzrXBtSJBjilwBaGMeumA.CHESIeLrhMBhUMMsAwVsliMeGPlK());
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
			znwbhFrLzHCqUeMHLnLMljdIztOIA = new SweepMeasurementWorker(xrjKLQQuBftEdGWZGIAiDpnOidABA, double_2, double_3, num, double_, viQdbVBoSeoOqyoXXpSFTmOmsqRVA, bool_0: true, bool_0, bool_2, bool_1, ykpDcqZOFcgKHgNDYMowObyTxHPF());
			znwbhFrLzHCqUeMHLnLMljdIztOIA.xaauuQjgNuCbIlbPcZvnUPTIvHqs += LvOcKOgpATUPmiSfKIsRaeQUsbdRA;
			znwbhFrLzHCqUeMHLnLMljdIztOIA.ByyRQiygBtVKCVgMkHlZzmKqAbap += rMGfdMGvmUqiqqEblvlJPdBOQTEGb;
			znwbhFrLzHCqUeMHLnLMljdIztOIA.StopMeasurement();
			ZxmeOKSnIZAwjcGUivZGLLasgYsgb();
			return true;
		}
		return false;
	}

	private void rMGfdMGvmUqiqqEblvlJPdBOQTEGb(object object_0, MeasurementCompletedEventArgs ytDSRLKBKLuNwRvxxiOxTQpOARyh_0)
	{
		foreach (TraceData item in jJNQQPNxUAdglhWlVSwpGlrwCNPW)
		{
			item.xDfcAQWXXUdNbTlITDhkjYkimPZh(ytDSRLKBKLuNwRvxxiOxTQpOARyh_0.Series);
		}
		List<TraceData> arrgjzHYOWhVCSxnziiOBdzBHyQp = new List<TraceData>();
		arrgjzHYOWhVCSxnziiOBdzBHyQp.AddRange(NlNlSSBBdJttYZoTFVrxNuQYWrxe);
		arrgjzHYOWhVCSxnziiOBdzBHyQp.AddRange(jJNQQPNxUAdglhWlVSwpGlrwCNPW);
		List<DataSeries> object_1 = dAVcXdFlyCNUZzjIEMmUXCZIrQpNA[bRsqtWJQZcdJexKDAfLcICzyEYtHA];
		bool bool_ = false;
		try
		{
			smethod_15((object)object_1, ref bool_);
			grVaqxchAPfIoUDEUebMajSihYpzA(ytDSRLKBKLuNwRvxxiOxTQpOARyh_0.Series);
			smethod_7((Control)this, (Delegate)(Action)delegate
			{
				yfMBtqObbHvSvUFvyFTmhEHvnqLXA.dRPISlaiEPCcLJNmORtgQVypQXroA(ytDSRLKBKLuNwRvxxiOxTQpOARyh_0.Series.aHObJCevTxesdCNKgZOLKlsmpYtub);
				yfMBtqObbHvSvUFvyFTmhEHvnqLXA.foNuKkDdNNUERIAXmvvqVrAWePYx(arrgjzHYOWhVCSxnziiOBdzBHyQp);
				nlJaTuKOZzrXBtSJBjilwBaGMeumA.OkgXUhaRAjZwAsGLhWxICuwPySlC(ytDSRLKBKLuNwRvxxiOxTQpOARyh_0.Series);
			});
		}
		finally
		{
			if (bool_)
			{
				smethod_16((object)object_1);
			}
		}
	}

	private void grVaqxchAPfIoUDEUebMajSihYpzA(DataSeries tuxmkENhMZAHmJEmfrIWkRcuOcGw_0)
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

	private void LvOcKOgpATUPmiSfKIsRaeQUsbdRA(object sender, EventArgs e)
	{
		smethod_7((Control)this, (Delegate)(Action)delegate
		{
			yfMBtqObbHvSvUFvyFTmhEHvnqLXA.JqZIRWxazbJuCraUxihRsnmwThKA = false;
		});
		if (jbHbRyMONsxFSDCFjKLXaEYbtPrg)
		{
			if (!CWLlAQurtnTyZbDqUddSOpJTgCJdA)
			{
				MeasurementEngine.BuildCalibrationData(dAVcXdFlyCNUZzjIEMmUXCZIrQpNA[bRsqtWJQZcdJexKDAfLcICzyEYtHA], lEqLRoHxZzNZtIykWGHTWSblBtIA, viQdbVBoSeoOqyoXXpSFTmOmsqRVA);
				if (viQdbVBoSeoOqyoXXpSFTmOmsqRVA <= 0)
				{
					if (lEqLRoHxZzNZtIykWGHTWSblBtIA != MeasurementEngine.IBGMxvEZvtkwsKIWsqIJvhyohtbx.Open || viQdbVBoSeoOqyoXXpSFTmOmsqRVA != 0)
					{
						smethod_7((Control)this, (Delegate)(Action)delegate
						{
							if (((HlUuUxPFBTfjLjOWlHihkGDhgXdj == MeasurementEngine.RiOsnXEDLBcYZXjXGZyRHJHfuLGd.OpenShort) & (lEqLRoHxZzNZtIykWGHTWSblBtIA == MeasurementEngine.IBGMxvEZvtkwsKIWsqIJvhyohtbx.Short) & (viQdbVBoSeoOqyoXXpSFTmOmsqRVA == 0)) | ((HlUuUxPFBTfjLjOWlHihkGDhgXdj == MeasurementEngine.RiOsnXEDLBcYZXjXGZyRHJHfuLGd.OpenShortRef) & (lEqLRoHxZzNZtIykWGHTWSblBtIA == MeasurementEngine.IBGMxvEZvtkwsKIWsqIJvhyohtbx.Ref) & (viQdbVBoSeoOqyoXXpSFTmOmsqRVA == 0)))
							{
								MeasurementEngine.SaveCalibration();
								double double_ = 0.0;
								wUJXHllLZSBAWVOzrheTvkbbXYUQ(out double_);
								AppSettings.Main.CalibrationStart = double_;
								jGyKyTXTDpnciHGelmoSNafLJQVP(out double_);
								AppSettings.Main.CalibrationEnd = double_;
								StatusBarHelper.FfVFLDjKbRGFFARihdMKosJjoLFLb(AppSettings.Main.CalibrationStart, AppSettings.Main.CalibrationEnd);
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
								smethod_8((Control)JcjgwtPbCKULmXNkOaiabzMSXPDQ, "Calibrate");
								smethod_6((Control)colWeUfLDkMQMkqhHwbYcRQdSIBi, bool_0: true);
								smethod_6((Control)JcjgwtPbCKULmXNkOaiabzMSXPDQ, bool_0: true);
								smethod_6((Control)FUFBAwzyKqgLYtUEDScQSPYObpYt, bool_0: true);
								GsnFIIdBsmiJrWPtSEWafwNuTJvl();
								smethod_1(phfmCijpnphVnfOPhMaxgKAyUAkt, bool_0: true);
								AppSettings.Main.UseCalibration = true;
								AppSettings.SaveToConfig();
								smethod_23((IWin32Window)this, "Calibration complete", "Impedance Analyzer");
								dAVcXdFlyCNUZzjIEMmUXCZIrQpNA[bRsqtWJQZcdJexKDAfLcICzyEYtHA].Clear();
								foNuKkDdNNUERIAXmvvqVrAWePYx();
							}
							else
							{
								ReferenceResistorForm kyXKixqyFgCfQrHYGJpjJCoJvDZt = new ReferenceResistorForm();
								try
								{
									kyXKixqyFgCfQrHYGJpjJCoJvDZt.OkgXUhaRAjZwAsGLhWxICuwPySlC(AppSettings.Main.Reference);
									if (smethod_73((Form)kyXKixqyFgCfQrHYGJpjJCoJvDZt, (IWin32Window)this) == DialogResult.OK)
									{
										AppSettings.Main.Reference = kyXKixqyFgCfQrHYGJpjJCoJvDZt.GQoBAKAlGtmXHlVWDfuCMdfPDJgyA;
									}
								}
								finally
								{
									if (kyXKixqyFgCfQrHYGJpjJCoJvDZt != null)
									{
										smethod_24((IDisposable)kyXKixqyFgCfQrHYGJpjJCoJvDZt);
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
								pqYaiJYoyqzJrZqozhUINlFflBKu(bool_0: false, bool_1: false, bool_2: true);
							}
						});
						return;
					}
					smethod_7((Control)this, (Delegate)(Action)delegate
					{
						smethod_23((IWin32Window)this, "Prepare for Shorted Probes Calibration", "Impedance Analyzer");
						lEqLRoHxZzNZtIykWGHTWSblBtIA = MeasurementEngine.IBGMxvEZvtkwsKIWsqIJvhyohtbx.Short;
						if (!AppSettings.Main.UseActivePlugIn)
						{
							viQdbVBoSeoOqyoXXpSFTmOmsqRVA = 0;
						}
						else
						{
							viQdbVBoSeoOqyoXXpSFTmOmsqRVA = 2;
						}
						pqYaiJYoyqzJrZqozhUINlFflBKu(bool_0: false, bool_1: false, bool_2: true);
					});
				}
				else
				{
					smethod_7((Control)this, (Delegate)(Action)delegate
					{
						viQdbVBoSeoOqyoXXpSFTmOmsqRVA--;
						pqYaiJYoyqzJrZqozhUINlFflBKu(bool_0: false, bool_1: false, bool_2: true);
					});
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
				StatusBarHelper.FfVFLDjKbRGFFARihdMKosJjoLFLb(AppSettings.Main.CalibrationStart, AppSettings.Main.CalibrationEnd);
				smethod_7((Control)this, (Delegate)(Action)delegate
				{
					smethod_8((Control)JcjgwtPbCKULmXNkOaiabzMSXPDQ, "Calibrate");
					smethod_23((IWin32Window)this, "Calibration aborted", "Impedance Analyzer");
					jbHbRyMONsxFSDCFjKLXaEYbtPrg = false;
					CWLlAQurtnTyZbDqUddSOpJTgCJdA = false;
					smethod_6((Control)JcjgwtPbCKULmXNkOaiabzMSXPDQ, bool_0: true);
					smethod_6((Control)colWeUfLDkMQMkqhHwbYcRQdSIBi, bool_0: true);
					smethod_6((Control)FUFBAwzyKqgLYtUEDScQSPYObpYt, bool_0: true);
					GsnFIIdBsmiJrWPtSEWafwNuTJvl();
					smethod_1(phfmCijpnphVnfOPhMaxgKAyUAkt, bool_0: false);
					dAVcXdFlyCNUZzjIEMmUXCZIrQpNA[bRsqtWJQZcdJexKDAfLcICzyEYtHA].Clear();
					foNuKkDdNNUERIAXmvvqVrAWePYx();
				});
			}
			return;
		}
		smethod_7((Control)this, (Delegate)(Action)delegate
		{
			smethod_8((Control)colWeUfLDkMQMkqhHwbYcRQdSIBi, "Single");
			smethod_8((Control)FUFBAwzyKqgLYtUEDScQSPYObpYt, "Continuous");
			if (xrjKLQQuBftEdGWZGIAiDpnOidABA.QGhkwnKipLaVfMopEobeEaduQuTu)
			{
				smethod_6((Control)colWeUfLDkMQMkqhHwbYcRQdSIBi, bool_0: true);
				smethod_6((Control)JcjgwtPbCKULmXNkOaiabzMSXPDQ, bool_0: true);
				smethod_6((Control)FUFBAwzyKqgLYtUEDScQSPYObpYt, bool_0: true);
			}
			GsnFIIdBsmiJrWPtSEWafwNuTJvl();
		});
	}

	private void tElQLuhXigUPvTnMKNnijWoyqXVp(object sender, EventArgs e)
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
			if (smethod_22((Form)ilaYOYwjTgwvqwGsaONgllyOMSah2) == DialogResult.OK)
			{
				smethod_6((Control)JcjgwtPbCKULmXNkOaiabzMSXPDQ, bool_0: true);
				smethod_8((Control)JcjgwtPbCKULmXNkOaiabzMSXPDQ, "Cancel");
				smethod_6((Control)colWeUfLDkMQMkqhHwbYcRQdSIBi, bool_0: false);
				smethod_6((Control)FUFBAwzyKqgLYtUEDScQSPYObpYt, bool_0: false);
				smethod_1(sVspHOAuCABbEGFflszjpoWtfKsG, bool_0: false);
				AppSettings.Main.UsePhaseCompensation = smethod_20(sVspHOAuCABbEGFflszjpoWtfKsG);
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
				smethod_23((IWin32Window)this, "Prepare for Open Probes Calibration", "Impedance Analyzer");
				if (pqYaiJYoyqzJrZqozhUINlFflBKu(bool_0: false, bool_1: false, bool_2: true))
				{
					MeasurementEngine.LoadCalibration();
					AppSettings.Main.CalibrationStart = double.NaN;
					AppSettings.Main.CalibrationEnd = double.NaN;
					AppSettings.SaveToConfig();
					StatusBarHelper.FfVFLDjKbRGFFARihdMKosJjoLFLb(AppSettings.Main.CalibrationStart, AppSettings.Main.CalibrationEnd);
				}
				else
				{
					smethod_23((IWin32Window)this, "Invalid frequency settings, calibration aborted", "Impedance Analyzer");
					jbHbRyMONsxFSDCFjKLXaEYbtPrg = false;
					smethod_6((Control)JcjgwtPbCKULmXNkOaiabzMSXPDQ, bool_0: true);
					smethod_6((Control)colWeUfLDkMQMkqhHwbYcRQdSIBi, bool_0: true);
					smethod_6((Control)FUFBAwzyKqgLYtUEDScQSPYObpYt, bool_0: true);
				}
			}
		}
		finally
		{
			if (ilaYOYwjTgwvqwGsaONgllyOMSah2 != null)
			{
				smethod_24((IDisposable)ilaYOYwjTgwvqwGsaONgllyOMSah2);
			}
		}
	}

	private void ZRAmpPimzOxItTNTMPIEvTelIQi(object sender, EventArgs e)
	{
		if (smethod_25((Control)yAzdNRdEAvocmvHfdMLKZRodkzNW) > TraceSettingsRow.dIhiwGftHvfHLZjlamNBXCZXhqom + 22)
		{
			smethod_0((Control)yAzdNRdEAvocmvHfdMLKZRodkzNW, TraceSettingsRow.dIhiwGftHvfHLZjlamNBXCZXhqom + 22);
			smethod_8((Control)nmVKZFIXdWXLRiKfjMkjMIRZzkNj, "<<<<");
			nlJaTuKOZzrXBtSJBjilwBaGMeumA.nVdCxcGriPdtykTXPlDukmmeqxWbb();
		}
		else
		{
			smethod_0((Control)yAzdNRdEAvocmvHfdMLKZRodkzNW, TraceSettingsRow.XFgLAHOJbBCnBjAnHzItwLYqtzed + 22);
			smethod_8((Control)nmVKZFIXdWXLRiKfjMkjMIRZzkNj, ">>>>");
			nlJaTuKOZzrXBtSJBjilwBaGMeumA.swuBBklGEJMlTFLbYYzXiGbPHolg();
		}
	}

	private void ETOCwJcdkZzQeBiMHNlnygfNcXzjA(object sender, EventArgs e)
	{
		AppSettings.Main.UsePhaseCompensation = smethod_20(sVspHOAuCABbEGFflszjpoWtfKsG);
		AppSettings.SaveToConfig();
	}

	private void OMaSuYuGNOKvDLCnOIghBMYyiNTDb(object sender, EventArgs e)
	{
		AppSettings.Main.UseCalibration = smethod_20(phfmCijpnphVnfOPhMaxgKAyUAkt);
		AppSettings.SaveToConfig();
	}

	private void XjvexhdGOlAeCUuUjoWCKcWrHScWA(object sender, EventArgs e)
	{
		AppSettings.Main.MaxAmplitudeIndex = smethod_17((ListControl)gIfeRigCWImUrMWLYVdfgwvSQeGkA);
		AppSettings.SaveToConfig();
	}

	private void IiwqVFvmucMaUDcrNqxZtUvmmgul(object sender, EventArgs e)
	{
		if (znwbhFrLzHCqUeMHLnLMljdIztOIA != null && znwbhFrLzHCqUeMHLnLMljdIztOIA.PAPXSYmUoEsXQrPLFLcQJEljPghg)
		{
			if (znwbhFrLzHCqUeMHLnLMljdIztOIA != null)
			{
				znwbhFrLzHCqUeMHLnLMljdIztOIA.StartMeasurement();
			}
			return;
		}
		bool bool_ = smethod_20(phfmCijpnphVnfOPhMaxgKAyUAkt);
		if (pqYaiJYoyqzJrZqozhUINlFflBKu(bool_, bool_1: true, bool_2: false))
		{
			smethod_8((Control)FUFBAwzyKqgLYtUEDScQSPYObpYt, "Stop");
			smethod_6((Control)JcjgwtPbCKULmXNkOaiabzMSXPDQ, bool_0: false);
			smethod_6((Control)colWeUfLDkMQMkqhHwbYcRQdSIBi, bool_0: false);
		}
		else
		{
			smethod_21("Invalid frequency settings", "Impedance Analyzer");
		}
	}

	private void AajYvFhllUehHadnVGNzAOwwFlNgb(object sender, EventArgs e)
	{
		double result = 0.0;
		if (double.TryParse(smethod_2((Control)TrCrvDfsVaRpGDgBgbJKdRmTioLm), out result))
		{
			AppSettings.Main.Shunt1Limit = result;
			AppSettings.SaveToConfig();
		}
	}

	private void qzwiLgHgVLBFVbOBBfGPfvTpfSTd(object sender, EventArgs e)
	{
		double result = 0.0;
		if (double.TryParse(smethod_2((Control)cRIboupUpvJfsdGBHlcLTGzacqAi), out result))
		{
			AppSettings.Main.Shunt2Limit = result;
			AppSettings.SaveToConfig();
		}
	}

	private void vRsLonQEZpnJRDrBWMLeRGVIDbtj(object sender, EventArgs e)
	{
		if (dAVcXdFlyCNUZzjIEMmUXCZIrQpNA[bRsqtWJQZcdJexKDAfLcICzyEYtHA] != null && dAVcXdFlyCNUZzjIEMmUXCZIrQpNA[bRsqtWJQZcdJexKDAfLcICzyEYtHA].Count != 0)
		{
			SaveFileDialog saveFileDialog = smethod_26();
			try
			{
				smethod_27((FileDialog)saveFileDialog, "csv");
				smethod_28((FileDialog)saveFileDialog, "impedance");
				smethod_29((FileDialog)saveFileDialog, "Export data to CSV");
				smethod_30(saveFileDialog, bool_0: true);
				if (smethod_31((CommonDialog)saveFileDialog, (IWin32Window)this) == DialogResult.OK)
				{
					if (smethod_33(smethod_32((FileDialog)saveFileDialog)))
					{
						smethod_34(smethod_32((FileDialog)saveFileDialog));
					}
					pRzLNGQkEMGjvWAczqeNCETMSphs(smethod_32((FileDialog)saveFileDialog));
				}
				return;
			}
			finally
			{
				if (saveFileDialog != null)
				{
					smethod_24((IDisposable)saveFileDialog);
				}
			}
		}
		smethod_21("Nothing to export", "Impedance Analyzer");
	}

	private void pRzLNGQkEMGjvWAczqeNCETMSphs(string string_0)
	{
		if (dAVcXdFlyCNUZzjIEMmUXCZIrQpNA[bRsqtWJQZcdJexKDAfLcICzyEYtHA] == null || dAVcXdFlyCNUZzjIEMmUXCZIrQpNA[bRsqtWJQZcdJexKDAfLcICzyEYtHA].Count == 0)
		{
			return;
		}
		StreamWriter streamWriter = smethod_35(string_0);
		try
		{
			string string_1 = smethod_37("Description:", smethod_36(abOOpDsRkYbESyfjTFNDBsuqktycb[bRsqtWJQZcdJexKDAfLcICzyEYtHA]));
			smethod_38((TextWriter)streamWriter, string_1);
			string[] string_2 = (from aaSxhnEtShaKErJkhuzEQsgTyVOe_0 in dAVcXdFlyCNUZzjIEMmUXCZIrQpNA[bRsqtWJQZcdJexKDAfLcICzyEYtHA][0].GioAdmJAeFCNAotEhreuklqzFFTk
				where aaSxhnEtShaKErJkhuzEQsgTyVOe_0.aWOoYqNDDpgZyuVOKhqPhiUvLvOJ >= 0
				select aaSxhnEtShaKErJkhuzEQsgTyVOe_0.Identity).ToArray();
			string string_3 = smethod_39(",", string_2);
			smethod_38((TextWriter)streamWriter, string_3);
			foreach (DataSeries item in dAVcXdFlyCNUZzjIEMmUXCZIrQpNA[bRsqtWJQZcdJexKDAfLcICzyEYtHA])
			{
				double[] values = (from aaSxhnEtShaKErJkhuzEQsgTyVOe_0 in item.GioAdmJAeFCNAotEhreuklqzFFTk
					where aaSxhnEtShaKErJkhuzEQsgTyVOe_0.aWOoYqNDDpgZyuVOKhqPhiUvLvOJ >= 0
					select aaSxhnEtShaKErJkhuzEQsgTyVOe_0.GQoBAKAlGtmXHlVWDfuCMdfPDJgyA).ToArray();
				string string_4 = string.Join(",", values);
				smethod_38((TextWriter)streamWriter, string_4);
			}
			smethod_40((TextWriter)streamWriter);
		}
		finally
		{
			if (streamWriter != null)
			{
				smethod_24((IDisposable)streamWriter);
			}
		}
	}

	private void mjASaztcLztgozLlMjNPXnMMAds(object sender, EventArgs e)
	{
		OpenFileDialog openFileDialog = smethod_41();
		try
		{
			smethod_27((FileDialog)openFileDialog, "csv");
			smethod_29((FileDialog)openFileDialog, "Import CSV");
			if (smethod_31((CommonDialog)openFileDialog, (IWin32Window)this) == DialogResult.OK)
			{
				string string_;
				List<DataSeries> list = BdZbGNQRmeezPbjXrwgrilQtoWlsA(smethod_32((FileDialog)openFileDialog), out string_);
				dAVcXdFlyCNUZzjIEMmUXCZIrQpNA[bRsqtWJQZcdJexKDAfLcICzyEYtHA] = list;
				abOOpDsRkYbESyfjTFNDBsuqktycb[bRsqtWJQZcdJexKDAfLcICzyEYtHA] = string_;
				yfMBtqObbHvSvUFvyFTmhEHvnqLXA.jKwURlLiCOBaagRlKpyvifHEHckib(list.Min((DataSeries tuxmkENhMZAHmJEmfrIWkRcuOcGw_0) => tuxmkENhMZAHmJEmfrIWkRcuOcGw_0.aHObJCevTxesdCNKgZOLKlsmpYtub) * 1.111111, list.Max((DataSeries tuxmkENhMZAHmJEmfrIWkRcuOcGw_0) => tuxmkENhMZAHmJEmfrIWkRcuOcGw_0.aHObJCevTxesdCNKgZOLKlsmpYtub) * 0.9090909, bool_0: true);
				smethod_8((Control)riSaBalyaIUNLRNniNbfKbUzKPYo, string_);
				nlJaTuKOZzrXBtSJBjilwBaGMeumA.OkgXUhaRAjZwAsGLhWxICuwPySlC(list[0]);
				foNuKkDdNNUERIAXmvvqVrAWePYx();
			}
		}
		finally
		{
			if (openFileDialog != null)
			{
				smethod_24((IDisposable)openFileDialog);
			}
		}
	}

	private List<DataSeries> BdZbGNQRmeezPbjXrwgrilQtoWlsA(string string_0, out string string_1)
	{
		List<DataSeries> list = new List<DataSeries>();
		StreamReader streamReader = smethod_42(string_0);
		try
		{
			string string_2 = smethod_43((TextReader)streamReader);
			if (!smethod_44(string_2, "Description:"))
			{
				string_1 = smethod_47(string_0);
			}
			else
			{
				string_1 = smethod_46(smethod_45(string_2, 12));
				string_2 = smethod_43((TextReader)streamReader);
			}
			List<string> list2 = smethod_48(string_2, new char[1] { ',' }).ToList();
			while (!smethod_50(streamReader))
			{
				DataSeries tuxmkENhMZAHmJEmfrIWkRcuOcGw2 = new DataSeries();
				string_2 = smethod_43((TextReader)streamReader);
				List<string> list3 = smethod_48(string_2, new char[1] { ',' }).ToList();
				for (int i = 0; i < list3.Count; i++)
				{
					tuxmkENhMZAHmJEmfrIWkRcuOcGw2.GioAdmJAeFCNAotEhreuklqzFFTk.Add(OCBakRbXFrCLORXXSeeCCajabggd(list2[i], 0.0, smethod_49(list3[i])));
				}
				tuxmkENhMZAHmJEmfrIWkRcuOcGw2.aHObJCevTxesdCNKgZOLKlsmpYtub = tuxmkENhMZAHmJEmfrIWkRcuOcGw2.GioAdmJAeFCNAotEhreuklqzFFTk.Where((DataItem aaSxhnEtShaKErJkhuzEQsgTyVOe_0) => gkFeZYLsPZzgxXHrOJYtOYlOeqCG.smethod_0(aaSxhnEtShaKErJkhuzEQsgTyVOe_0.Identity, "Frequency")).FirstOrDefault().GQoBAKAlGtmXHlVWDfuCMdfPDJgyA;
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
				smethod_24((IDisposable)streamReader);
			}
		}
	}

	private DataItem OCBakRbXFrCLORXXSeeCCajabggd(string string_0, double double_0, double double_1)
	{
		switch (StringHash.puBDSNCztWWWeLiXaiuwQJyAnNoab(string_0))
		{
		case 1614811524u:
			if (smethod_51(string_0, "SeriesInductance"))
			{
				return new DataItem(double_0, double_1, "SeriesInductance", "H", "Ls", 1);
			}
			break;
		case 1304009052u:
			if (smethod_51(string_0, "RefVoltagePeakPeak"))
			{
				return new DataItem(double_0, double_1, "RefVoltagePeakPeak", "Vpp", "Ref", 3);
			}
			break;
		case 1235862979u:
			if (smethod_51(string_0, "ParallelResistance"))
			{
				return new DataItem(double_0, double_1, "ParallelResistance", "\u03a9", "Rp", 2);
			}
			break;
		case 2069990259u:
			if (smethod_51(string_0, "Impedance"))
			{
				return new DataItem(double_0, double_1, "Impedance", "\u03a9", "|Z|", 0);
			}
			break;
		case 1699492114u:
			if (smethod_51(string_0, "RefReal"))
			{
				return new DataItem(double_0, double_1, "RefReal", string.Empty, "RefReal", 4);
			}
			break;
		case 2129231573u:
			if (smethod_51(string_0, "SeriesResistance"))
			{
				return new DataItem(double_0, double_1, "SeriesResistance", "\u03a9", "Rs", 1);
			}
			break;
		case 2136279596u:
			if (smethod_51(string_0, "DutVoltagePeakPeak"))
			{
				return new DataItem(double_0, double_1, "DutVoltagePeakPeak", "Vpp", "Dut", 3);
			}
			break;
		case 244786350u:
			if (smethod_51(string_0, "SeriesCapacitance"))
			{
				return new DataItem(double_0, double_1, "SeriesCapacitance", "F", "Cs", 1);
			}
			break;
		case 350577679u:
			if (smethod_51(string_0, "ImpedanceReal"))
			{
				return new DataItem(double_0, double_1, "ImpedanceReal", string.Empty, "Zreal", 4);
			}
			break;
		case 377317314u:
			if (smethod_51(string_0, "dutReal"))
			{
				return new DataItem(double_0, double_1, "dutReal", string.Empty, "DutReal", 4);
			}
			break;
		case 671649908u:
			if (smethod_51(string_0, "ImpedanceImaginary"))
			{
				return new DataItem(double_0, double_1, "ImpedanceImaginary", string.Empty, "Z imag", 4);
			}
			break;
		case 897923501u:
			if (smethod_51(string_0, "QSeriesInductance"))
			{
				return new DataItem(double_0, double_1, "QSeriesInductance", string.Empty, "Q", 1);
			}
			break;
		case 1088273046u:
			if (smethod_51(string_0, "CurrentPeakPeak"))
			{
				return new DataItem(double_0, double_1, "CurrentPeakPeak", "App", "I", 3);
			}
			break;
		case 3979438145u:
			if (smethod_51(string_0, "DissipationFactor"))
			{
				return new DataItem(double_0, double_1, "DissipationFactor", string.Empty, "D", 1);
			}
			break;
		case 4144213611u:
			if (smethod_51(string_0, "RefImaginary"))
			{
				return new DataItem(double_0, double_1, "RefImaginary", string.Empty, "RefImag", 4);
			}
			break;
		case 3911679940u:
			if (smethod_51(string_0, "ImpedanceNoCal"))
			{
				return new DataItem(double_0, double_1, "ImpedanceNoCal", "\u03a9", "|Z|", -1);
			}
			break;
		case 3769533881u:
			if (smethod_51(string_0, "ParallelConductance"))
			{
				return new DataItem(double_0, double_1, "ParallelConductance", "S", "Gp", 2);
			}
			break;
		case 3060057350u:
			if (smethod_51(string_0, "ParallelInductance"))
			{
				return new DataItem(double_0, double_1, "ParallelInductance", "H", "Lp", 2);
			}
			break;
		case 3732249883u:
			if (smethod_51(string_0, "Shunt"))
			{
				return new DataItem(double_0, double_1, "Shunt", "\u03a9", "Shunt", 3);
			}
			break;
		case 3231412406u:
			if (smethod_51(string_0, "DutVoltageRms"))
			{
				return new DataItem(double_0, double_1, "DutVoltageRms", "Vrms", "Dut", 3);
			}
			break;
		case 2560383444u:
			if (smethod_51(string_0, "ParallelSusceptance"))
			{
				return new DataItem(double_0, double_1, "ParallelSusceptance", "S", "Bp", 2);
			}
			break;
		case 2833102444u:
			if (smethod_51(string_0, "ParallelCapacitance"))
			{
				return new DataItem(double_0, double_1, "ParallelCapacitance", "F", "Cp", 2);
			}
			break;
		case 3003893531u:
			if (smethod_51(string_0, "dutImaginary"))
			{
				return new DataItem(double_0, double_1, "dutImaginary", string.Empty, "DutImag", 4);
			}
			break;
		case 2918522264u:
			if (smethod_51(string_0, "Phase"))
			{
				return new DataItem(double_0, double_1, "Phase", "\u00b0", "Phase", 0);
			}
			break;
		case 2491134086u:
			if (smethod_51(string_0, "RefVoltageRms"))
			{
				return new DataItem(double_0, double_1, "RefVoltageRms", "Vrms", "Ref", 3);
			}
			break;
		case 2535283928u:
			if (smethod_51(string_0, "SeriesReactance"))
			{
				return new DataItem(double_0, double_1, "SeriesReactance", "\u03a9", "Xs", 1);
			}
			break;
		case 2375157409u:
			if (smethod_51(string_0, "Frequency"))
			{
				return new DataItem(double_0, double_1, "Frequency", "Hz", "Freq", 0);
			}
			break;
		}
		return new DataItem(double_0, double_1, string_0, string_0, string_0, 6);
	}

	private void cwbNjIZcgrFAQDrDdGexDIjEkvyZA(object sender, EventArgs e)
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
			if (smethod_3((CheckBox)item2) == CheckState.Indeterminate)
			{
				smethod_4((CheckBox)item2, CheckState.Unchecked);
			}
		}
		foNuKkDdNNUERIAXmvvqVrAWePYx();
	}

	private void vchHXqbVdlmamAfPdnUOzRhRDNoUb(object sender, EventArgs e)
	{
	}

	protected virtual void wPoDbXJRtMJHefcjsXSgCPgXfSxwA(bool disposing)
	{
		if (disposing && IFZNpzLrrzrOgYPzIrCsfknISoCu != null)
		{
			smethod_24((IDisposable)IFZNpzLrrzrOgYPzIrCsfknISoCu);
		}
		Dispose(disposing);
	}

	private void VEARtSwJaQaUehXOxPaOMKmWstfUA()
	{
		IFZNpzLrrzrOgYPzIrCsfknISoCu = smethod_52();
		fzJomdlBDxBRyAbgGpTmitoDVpCeA = smethod_53();
		WlTPYcdegrDaBbNDiHTLyUVWfVnrA = smethod_54();
		EefEenfBPMZFlqMraozVuLzYxPpF = smethod_54();
		XcwoPKQtnwObCBuHqCWgfYmCAEUM = smethod_54();
		hynTgjagoXrizrkJvqgPyaNCwOAu = smethod_54();
		vWnEgDZltXaHgpyERHVOFpldieVC = smethod_55();
		hQNjXMLzOsDzFRhrtcDyIOzznrqu = smethod_56();
		TRUojkFNrEeNYIxlBFQWcqtWIPdCb = smethod_56();
		mybxqrthEpuDxoxwpCxnjDlNiOvaA = smethod_57();
		qnibluFNNRwUSJJqwuKhznBpEpSe = smethod_57();
		goMATErYXbdddcdsFeeGMmnCnKwt = smethod_57();
		XQTuiEMcFfKbWulGPigyTYFhUpVP = smethod_57();
		vJRTvGUFXodeGGoiRpMWUaZpBOLvA = smethod_55();
		IfwRXVmktiFvlHBhuxpHvZRjjJQQ = smethod_54();
		gIfeRigCWImUrMWLYVdfgwvSQeGkA = smethod_57();
		oAwNNJtdjcClRqVtuNyEbbIgtjCO = smethod_54();
		JcjgwtPbCKULmXNkOaiabzMSXPDQ = smethod_53();
		colWeUfLDkMQMkqhHwbYcRQdSIBi = smethod_53();
		FUFBAwzyKqgLYtUEDScQSPYObpYt = smethod_53();
		UowbvSABJwEkOVKXFypDxYVjeoPsA = smethod_54();
		TrCrvDfsVaRpGDgBgbJKdRmTioLm = smethod_58();
		XObRSXaelgbxxGPFrbriNMRrHLgab = smethod_55();
		YvSqXHvgLVmmIUBpSSCoaCUNcHFeA = smethod_54();
		EObhRdUENRKuMIHTBSLbONzzNqzc = smethod_54();
		jUMXOsDgTqSmHrOCPQrBrwxALwoN = smethod_57();
		cRIboupUpvJfsdGBHlcLTGzacqAi = smethod_58();
		WTJLuxmszdzOVwnDpLteiPXIVwAC = smethod_54();
		wZFEtrkRijMsJFQlqHyabZcKqOyIA = smethod_54();
		sVspHOAuCABbEGFflszjpoWtfKsG = smethod_59();
		phfmCijpnphVnfOPhMaxgKAyUAkt = smethod_59();
		NzKeKnvlbiMdynvpmQKqdRDQlLzo = smethod_54();
		MNjAbwSDHwwAGfXcUlcvdXKStlmj = smethod_57();
		sAEXVpZMMZDhJcMFmsrprqtpbrIM = smethod_60();
		msysgNkPEmzvpcfSupPgdPKJCxjhA = smethod_53();
		caFKQgEijIfiSJDwaWZIbsYeHHAe = smethod_53();
		WNFakCvRWNqGETLFBAOwCbZNJypDA = new ThemedCheckBox();
		hYCazoAYdtqzEdBkUQQhLrXmMlrab = new ThemedCheckBox();
		vuMIZNbDFRWhtHMFmeBLcFPyVmeV = new ThemedCheckBox();
		KgJBWlETPCakfukaJwAjMfCTVqxKA = new ThemedCheckBox();
		EjDOCmejrCfOsJSvJqnJcyNqmEjf = new ThemedCheckBox();
		iTJmrJwOYCxBlCPAjSKqyoxXtMSm = new ThemedCheckBox();
		vOtEdCIeUxpzHAJSmhtVXsvEZzVGA = new ThemedCheckBox();
		okSzGLEbxzGrRGsIdSovKmkIVUYtA = new ThemedCheckBox();
		yAzdNRdEAvocmvHfdMLKZRodkzNW = smethod_60();
		nlJaTuKOZzrXBtSJBjilwBaGMeumA = new DataItemList();
		KreaiyWFQvxxCuBpBRgadFPHXMbh = smethod_61();
		IVRNksekZwDYvhYLhPBfNDftiFnYA = smethod_62();
		riSaBalyaIUNLRNniNbfKbUzKPYo = smethod_58();
		SgROWMsQegmUCIIPZenudQbUWzADA = smethod_62();
		xIFNvUamwvpWPwYqHqcfSqKUoHob = new DeviceStatusView();
		dRpyPkDcWgbXURXtUgGATuTrqpGp = smethod_60();
		nmVKZFIXdWXLRiKfjMkjMIRZzkNj = smethod_53();
		bRLiDAWppDTvGKNmUDTBoRPYgqxJ = smethod_63(IFZNpzLrrzrOgYPzIrCsfknISoCu);
		yfMBtqObbHvSvUFvyFTmhEHvnqLXA = new ImpedanceChart();
		smethod_64((Control)vWnEgDZltXaHgpyERHVOFpldieVC);
		smethod_64((Control)vJRTvGUFXodeGGoiRpMWUaZpBOLvA);
		smethod_64((Control)XObRSXaelgbxxGPFrbriNMRrHLgab);
		smethod_64((Control)sAEXVpZMMZDhJcMFmsrprqtpbrIM);
		smethod_64((Control)yAzdNRdEAvocmvHfdMLKZRodkzNW);
		smethod_64((Control)KreaiyWFQvxxCuBpBRgadFPHXMbh);
		smethod_64((Control)IVRNksekZwDYvhYLhPBfNDftiFnYA);
		smethod_64((Control)SgROWMsQegmUCIIPZenudQbUWzADA);
		smethod_65((Control)this);
		smethod_66((Control)fzJomdlBDxBRyAbgGpTmitoDVpCeA, Color.White);
		smethod_68(smethod_67((ButtonBase)fzJomdlBDxBRyAbgGpTmitoDVpCeA), Color.Black);
		smethod_69(smethod_67((ButtonBase)fzJomdlBDxBRyAbgGpTmitoDVpCeA), Color.FromArgb(224, 224, 224));
		smethod_70((ButtonBase)fzJomdlBDxBRyAbgGpTmitoDVpCeA, FlatStyle.Flat);
		smethod_72((Control)fzJomdlBDxBRyAbgGpTmitoDVpCeA, smethod_71("Microsoft Sans Serif", 8.25f));
		fzJomdlBDxBRyAbgGpTmitoDVpCeA.Location = new Point(507, 86);
		fzJomdlBDxBRyAbgGpTmitoDVpCeA.Margin = new Padding(3, 2, 3, 2);
		fzJomdlBDxBRyAbgGpTmitoDVpCeA.Name = "buttonExport";
		fzJomdlBDxBRyAbgGpTmitoDVpCeA.Size = new Size(69, 31);
		fzJomdlBDxBRyAbgGpTmitoDVpCeA.TabIndex = 42;
		fzJomdlBDxBRyAbgGpTmitoDVpCeA.Text = "Export";
		bRLiDAWppDTvGKNmUDTBoRPYgqxJ.SetToolTip(fzJomdlBDxBRyAbgGpTmitoDVpCeA, "Export active memory to CSV");
		fzJomdlBDxBRyAbgGpTmitoDVpCeA.UseVisualStyleBackColor = false;
		fzJomdlBDxBRyAbgGpTmitoDVpCeA.Click += vRsLonQEZpnJRDrBWMLeRGVIDbtj;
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
		JcjgwtPbCKULmXNkOaiabzMSXPDQ.Click += tElQLuhXigUPvTnMKNnijWoyqXVp;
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
		colWeUfLDkMQMkqhHwbYcRQdSIBi.Click += XsltxoYIJKHgYjnHhlztRkpvBojT;
		FUFBAwzyKqgLYtUEDScQSPYObpYt.Anchor = AnchorStyles.Top | AnchorStyles.Right;
		FUFBAwzyKqgLYtUEDScQSPYObpYt.FlatStyle = FlatStyle.Flat;
		FUFBAwzyKqgLYtUEDScQSPYObpYt.Location = new Point(909, 42);
		FUFBAwzyKqgLYtUEDScQSPYObpYt.Margin = new Padding(3, 2, 3, 2);
		FUFBAwzyKqgLYtUEDScQSPYObpYt.Name = "buttonContinuous";
		FUFBAwzyKqgLYtUEDScQSPYObpYt.Size = new Size(97, 33);
		FUFBAwzyKqgLYtUEDScQSPYObpYt.TabIndex = 41;
		FUFBAwzyKqgLYtUEDScQSPYObpYt.Text = "Continuous";
		FUFBAwzyKqgLYtUEDScQSPYObpYt.UseVisualStyleBackColor = true;
		FUFBAwzyKqgLYtUEDScQSPYObpYt.Click += IiwqVFvmucMaUDcrNqxZtUvmmgul;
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
		TrCrvDfsVaRpGDgBgbJKdRmTioLm.TextChanged += AajYvFhllUehHadnVGNzAOwwFlNgb;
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
		cRIboupUpvJfsdGBHlcLTGzacqAi.TextChanged += qzwiLgHgVLBFVbOBBfGPfvTpfSTd;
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
		sVspHOAuCABbEGFflszjpoWtfKsG.CheckedChanged += ETOCwJcdkZzQeBiMHNlnygfNcXzjA;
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
		phfmCijpnphVnfOPhMaxgKAyUAkt.CheckedChanged += OMaSuYuGNOKvDLCnOIghBMYyiNTDb;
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
		msysgNkPEmzvpcfSupPgdPKJCxjhA.Click += cwbNjIZcgrFAQDrDdGexDIjEkvyZA;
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
		caFKQgEijIfiSJDwaWZIbsYeHHAe.Click += mjASaztcLztgozLlMjNPXnMMAds;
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
		xIFNvUamwvpWPwYqHqcfSqKUoHob.Load += vchHXqbVdlmamAfPdnUOzRhRDNoUb;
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
		nmVKZFIXdWXLRiKfjMkjMIRZzkNj.Click += ZRAmpPimzOxItTNTMPIEvTelIQi;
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
	private bool cyeMZUCunAwWREhTXMSTlFIoaXVs(ThemedCheckBox xbrixtIPckPCCLPHrkMwwYmkAUC_0)
	{
		return xbrixtIPckPCCLPHrkMwwYmkAUC_0.Index == bRsqtWJQZcdJexKDAfLcICzyEYtHA;
	}

	[CompilerGenerated]
	private bool HfuqhtrNowOBexxIzrucaUAXvgYl(ThemedCheckBox xbrixtIPckPCCLPHrkMwwYmkAUC_0)
	{
		return xbrixtIPckPCCLPHrkMwwYmkAUC_0.Index == bRsqtWJQZcdJexKDAfLcICzyEYtHA;
	}

	[CompilerGenerated]
	private void vVbgcLiumENEMcHLQgLpXNIPAtZQA()
	{
		smethod_6((Control)colWeUfLDkMQMkqhHwbYcRQdSIBi, bool_0: false);
		smethod_6((Control)FUFBAwzyKqgLYtUEDScQSPYObpYt, bool_0: false);
		smethod_6((Control)JcjgwtPbCKULmXNkOaiabzMSXPDQ, bool_0: false);
	}

	[CompilerGenerated]
	private void sFbMnBaFhxKFZyBlSpnpxrkVimjD()
	{
		smethod_6((Control)colWeUfLDkMQMkqhHwbYcRQdSIBi, bool_0: true);
		smethod_6((Control)JcjgwtPbCKULmXNkOaiabzMSXPDQ, bool_0: true);
		smethod_6((Control)FUFBAwzyKqgLYtUEDScQSPYObpYt, bool_0: true);
	}

	[CompilerGenerated]
	private void fLSsYaMjmGKeDWBwqBrLEjFADYpGb()
	{
		yfMBtqObbHvSvUFvyFTmhEHvnqLXA.JqZIRWxazbJuCraUxihRsnmwThKA = false;
	}

	[CompilerGenerated]
	private void nxOrvPduMUIfvRpwlDNrBwcljxSL()
	{
		smethod_8((Control)JcjgwtPbCKULmXNkOaiabzMSXPDQ, "Calibrate");
		smethod_23((IWin32Window)this, "Calibration aborted", "Impedance Analyzer");
		jbHbRyMONsxFSDCFjKLXaEYbtPrg = false;
		CWLlAQurtnTyZbDqUddSOpJTgCJdA = false;
		smethod_6((Control)JcjgwtPbCKULmXNkOaiabzMSXPDQ, bool_0: true);
		smethod_6((Control)colWeUfLDkMQMkqhHwbYcRQdSIBi, bool_0: true);
		smethod_6((Control)FUFBAwzyKqgLYtUEDScQSPYObpYt, bool_0: true);
		GsnFIIdBsmiJrWPtSEWafwNuTJvl();
		smethod_1(phfmCijpnphVnfOPhMaxgKAyUAkt, bool_0: false);
		dAVcXdFlyCNUZzjIEMmUXCZIrQpNA[bRsqtWJQZcdJexKDAfLcICzyEYtHA].Clear();
		foNuKkDdNNUERIAXmvvqVrAWePYx();
	}

	[CompilerGenerated]
	private void EERfxDGokgBevSrRwEANYmCVOWXdb()
	{
		viQdbVBoSeoOqyoXXpSFTmOmsqRVA--;
		pqYaiJYoyqzJrZqozhUINlFflBKu(bool_0: false, bool_1: false, bool_2: true);
	}

	[CompilerGenerated]
	private void paSExtsCDGfFKiNhkWkZEuHfnNX()
	{
		smethod_23((IWin32Window)this, "Prepare for Shorted Probes Calibration", "Impedance Analyzer");
		lEqLRoHxZzNZtIykWGHTWSblBtIA = MeasurementEngine.IBGMxvEZvtkwsKIWsqIJvhyohtbx.Short;
		if (!AppSettings.Main.UseActivePlugIn)
		{
			viQdbVBoSeoOqyoXXpSFTmOmsqRVA = 0;
		}
		else
		{
			viQdbVBoSeoOqyoXXpSFTmOmsqRVA = 2;
		}
		pqYaiJYoyqzJrZqozhUINlFflBKu(bool_0: false, bool_1: false, bool_2: true);
	}

	[CompilerGenerated]
	private void RMkvUdRZvwbcPEfErHPeqKhyMaRQ()
	{
		if (((HlUuUxPFBTfjLjOWlHihkGDhgXdj == MeasurementEngine.RiOsnXEDLBcYZXjXGZyRHJHfuLGd.OpenShort) & (lEqLRoHxZzNZtIykWGHTWSblBtIA == MeasurementEngine.IBGMxvEZvtkwsKIWsqIJvhyohtbx.Short) & (viQdbVBoSeoOqyoXXpSFTmOmsqRVA == 0)) | ((HlUuUxPFBTfjLjOWlHihkGDhgXdj == MeasurementEngine.RiOsnXEDLBcYZXjXGZyRHJHfuLGd.OpenShortRef) & (lEqLRoHxZzNZtIykWGHTWSblBtIA == MeasurementEngine.IBGMxvEZvtkwsKIWsqIJvhyohtbx.Ref) & (viQdbVBoSeoOqyoXXpSFTmOmsqRVA == 0)))
		{
			MeasurementEngine.SaveCalibration();
			double double_ = 0.0;
			wUJXHllLZSBAWVOzrheTvkbbXYUQ(out double_);
			AppSettings.Main.CalibrationStart = double_;
			jGyKyTXTDpnciHGelmoSNafLJQVP(out double_);
			AppSettings.Main.CalibrationEnd = double_;
			StatusBarHelper.FfVFLDjKbRGFFARihdMKosJjoLFLb(AppSettings.Main.CalibrationStart, AppSettings.Main.CalibrationEnd);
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
			smethod_8((Control)JcjgwtPbCKULmXNkOaiabzMSXPDQ, "Calibrate");
			smethod_6((Control)colWeUfLDkMQMkqhHwbYcRQdSIBi, bool_0: true);
			smethod_6((Control)JcjgwtPbCKULmXNkOaiabzMSXPDQ, bool_0: true);
			smethod_6((Control)FUFBAwzyKqgLYtUEDScQSPYObpYt, bool_0: true);
			GsnFIIdBsmiJrWPtSEWafwNuTJvl();
			smethod_1(phfmCijpnphVnfOPhMaxgKAyUAkt, bool_0: true);
			AppSettings.Main.UseCalibration = true;
			AppSettings.SaveToConfig();
			smethod_23((IWin32Window)this, "Calibration complete", "Impedance Analyzer");
			dAVcXdFlyCNUZzjIEMmUXCZIrQpNA[bRsqtWJQZcdJexKDAfLcICzyEYtHA].Clear();
			foNuKkDdNNUERIAXmvvqVrAWePYx();
			return;
		}
		ReferenceResistorForm kyXKixqyFgCfQrHYGJpjJCoJvDZt = new ReferenceResistorForm();
		try
		{
			kyXKixqyFgCfQrHYGJpjJCoJvDZt.OkgXUhaRAjZwAsGLhWxICuwPySlC(AppSettings.Main.Reference);
			if (smethod_73((Form)kyXKixqyFgCfQrHYGJpjJCoJvDZt, (IWin32Window)this) == DialogResult.OK)
			{
				AppSettings.Main.Reference = kyXKixqyFgCfQrHYGJpjJCoJvDZt.GQoBAKAlGtmXHlVWDfuCMdfPDJgyA;
			}
		}
		finally
		{
			if (kyXKixqyFgCfQrHYGJpjJCoJvDZt != null)
			{
				smethod_24((IDisposable)kyXKixqyFgCfQrHYGJpjJCoJvDZt);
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
		pqYaiJYoyqzJrZqozhUINlFflBKu(bool_0: false, bool_1: false, bool_2: true);
	}

	[CompilerGenerated]
	private void ZTTCeWpLSZRRkZFZMnUkhAjTivSg()
	{
		smethod_8((Control)colWeUfLDkMQMkqhHwbYcRQdSIBi, "Single");
		smethod_8((Control)FUFBAwzyKqgLYtUEDScQSPYObpYt, "Continuous");
		if (xrjKLQQuBftEdGWZGIAiDpnOidABA.QGhkwnKipLaVfMopEobeEaduQuTu)
		{
			smethod_6((Control)colWeUfLDkMQMkqhHwbYcRQdSIBi, bool_0: true);
			smethod_6((Control)JcjgwtPbCKULmXNkOaiabzMSXPDQ, bool_0: true);
			smethod_6((Control)FUFBAwzyKqgLYtUEDScQSPYObpYt, bool_0: true);
		}
		GsnFIIdBsmiJrWPtSEWafwNuTJvl();
	}

	internal static void smethod_0(Control control_0, int int_0)
	{
		control_0.Width = int_0;
	}

	internal static void smethod_1(CheckBox checkBox_0, bool bool_0)
	{
		checkBox_0.Checked = bool_0;
	}

	internal static string smethod_2(Control control_0)
	{
		return control_0.Text;
	}

	internal static CheckState smethod_3(CheckBox checkBox_0)
	{
		return checkBox_0.CheckState;
	}

	internal static void smethod_4(CheckBox checkBox_0, CheckState checkState_0)
	{
		checkBox_0.CheckState = checkState_0;
	}

	internal static void smethod_5(ToolTip toolTip_0, Control control_0, string string_0)
	{
		toolTip_0.SetToolTip(control_0, string_0);
	}

	internal static void smethod_6(Control control_0, bool bool_0)
	{
		control_0.Enabled = bool_0;
	}

	internal static object smethod_7(Control control_0, Delegate delegate_0)
	{
		return control_0.Invoke(delegate_0);
	}

	internal static void smethod_8(Control control_0, string string_0)
	{
		control_0.Text = string_0;
	}

	internal static void smethod_9(RadioButton radioButton_0, bool bool_0)
	{
		radioButton_0.Checked = bool_0;
	}

	internal static ComboBox.ObjectCollection smethod_10(ComboBox comboBox_0)
	{
		return comboBox_0.Items;
	}

	internal static void smethod_11(ComboBox.ObjectCollection objectCollection_0)
	{
		objectCollection_0.Clear();
	}

	internal static int smethod_12(ComboBox.ObjectCollection objectCollection_0, object object_0)
	{
		return objectCollection_0.Add(object_0);
	}

	internal static void smethod_13(ListControl listControl_0, int int_0)
	{
		listControl_0.SelectedIndex = int_0;
	}

	internal static void smethod_14(ComboBox.ObjectCollection objectCollection_0, object[] object_0)
	{
		objectCollection_0.AddRange(object_0);
	}

	internal static void smethod_15(object object_0, ref bool bool_0)
	{
		Monitor.Enter(object_0, ref bool_0);
	}

	internal static void smethod_16(object object_0)
	{
		Monitor.Exit(object_0);
	}

	internal static int smethod_17(ListControl listControl_0)
	{
		return listControl_0.SelectedIndex;
	}

	internal static object smethod_18(ComboBox comboBox_0)
	{
		return comboBox_0.SelectedItem;
	}

	internal static bool smethod_19(RadioButton radioButton_0)
	{
		return radioButton_0.Checked;
	}

	internal static bool smethod_20(CheckBox checkBox_0)
	{
		return checkBox_0.Checked;
	}

	internal static DialogResult smethod_21(string string_0, string string_1)
	{
		return MessageBox.Show(string_0, string_1);
	}

	internal static DialogResult smethod_22(Form form_0)
	{
		return form_0.ShowDialog();
	}

	internal static DialogResult smethod_23(IWin32Window iwin32Window_0, string string_0, string string_1)
	{
		return MessageBox.Show(iwin32Window_0, string_0, string_1);
	}

	internal static void smethod_24(IDisposable idisposable_0)
	{
		idisposable_0.Dispose();
	}

	internal static int smethod_25(Control control_0)
	{
		return control_0.Width;
	}

	internal static SaveFileDialog smethod_26()
	{
		return new SaveFileDialog();
	}

	internal static void smethod_27(FileDialog fileDialog_0, string string_0)
	{
		fileDialog_0.DefaultExt = string_0;
	}

	internal static void smethod_28(FileDialog fileDialog_0, string string_0)
	{
		fileDialog_0.FileName = string_0;
	}

	internal static void smethod_29(FileDialog fileDialog_0, string string_0)
	{
		fileDialog_0.Title = string_0;
	}

	internal static void smethod_30(SaveFileDialog saveFileDialog_0, bool bool_0)
	{
		saveFileDialog_0.OverwritePrompt = bool_0;
	}

	internal static DialogResult smethod_31(CommonDialog commonDialog_0, IWin32Window iwin32Window_0)
	{
		return commonDialog_0.ShowDialog(iwin32Window_0);
	}

	internal static string smethod_32(FileDialog fileDialog_0)
	{
		return fileDialog_0.FileName;
	}

	internal static bool smethod_33(string string_0)
	{
		return File.Exists(string_0);
	}

	internal static void smethod_34(string string_0)
	{
		File.Delete(string_0);
	}

	internal static StreamWriter smethod_35(string string_0)
	{
		return File.CreateText(string_0);
	}

	internal static string smethod_36(string string_0)
	{
		return HttpUtility.UrlEncode(string_0);
	}

	internal static string smethod_37(string string_0, string string_1)
	{
		return string_0 + string_1;
	}

	internal static void smethod_38(TextWriter textWriter_0, string string_0)
	{
		textWriter_0.WriteLine(string_0);
	}

	internal static string smethod_39(string string_0, string[] string_1)
	{
		return string.Join(string_0, string_1);
	}

	internal static void smethod_40(TextWriter textWriter_0)
	{
		textWriter_0.Flush();
	}

	internal static OpenFileDialog smethod_41()
	{
		return new OpenFileDialog();
	}

	internal static StreamReader smethod_42(string string_0)
	{
		return File.OpenText(string_0);
	}

	internal static string smethod_43(TextReader textReader_0)
	{
		return textReader_0.ReadLine();
	}

	internal static bool smethod_44(string string_0, string string_1)
	{
		return string_0.StartsWith(string_1);
	}

	internal static string smethod_45(string string_0, int int_0)
	{
		return string_0.Substring(int_0);
	}

	internal static string smethod_46(string string_0)
	{
		return HttpUtility.UrlDecode(string_0);
	}

	internal static string smethod_47(string string_0)
	{
		return Path.GetFileNameWithoutExtension(string_0);
	}

	internal static string[] smethod_48(string string_0, char[] char_0)
	{
		return string_0.Split(char_0);
	}

	internal static double smethod_49(string string_0)
	{
		return Convert.ToDouble(string_0);
	}

	internal static bool smethod_50(StreamReader streamReader_0)
	{
		return streamReader_0.EndOfStream;
	}

	internal static bool smethod_51(string string_0, string string_1)
	{
		return string_0 == string_1;
	}

	internal static Container smethod_52()
	{
		return new Container();
	}

	internal static Button smethod_53()
	{
		return new Button();
	}

	internal static Label smethod_54()
	{
		return new Label();
	}

	internal static GroupBox smethod_55()
	{
		return new GroupBox();
	}

	internal static RadioButton smethod_56()
	{
		return new RadioButton();
	}

	internal static ComboBox smethod_57()
	{
		return new ComboBox();
	}

	internal static TextBox smethod_58()
	{
		return new TextBox();
	}

	internal static CheckBox smethod_59()
	{
		return new CheckBox();
	}

	internal static Panel smethod_60()
	{
		return new Panel();
	}

	internal static TabControl smethod_61()
	{
		return new TabControl();
	}

	internal static TabPage smethod_62()
	{
		return new TabPage();
	}

	internal static ToolTip smethod_63(IContainer icontainer_0)
	{
		return new ToolTip(icontainer_0);
	}

	internal static void smethod_64(Control control_0)
	{
		control_0.SuspendLayout();
	}

	internal static void smethod_65(Control control_0)
	{
		control_0.SuspendLayout();
	}

	internal static void smethod_66(Control control_0, Color color_0)
	{
		control_0.BackColor = color_0;
	}

	internal static FlatButtonAppearance smethod_67(ButtonBase buttonBase_0)
	{
		return buttonBase_0.FlatAppearance;
	}

	internal static void smethod_68(FlatButtonAppearance flatButtonAppearance_0, Color color_0)
	{
		flatButtonAppearance_0.BorderColor = color_0;
	}

	internal static void smethod_69(FlatButtonAppearance flatButtonAppearance_0, Color color_0)
	{
		flatButtonAppearance_0.MouseOverBackColor = color_0;
	}

	internal static void smethod_70(ButtonBase buttonBase_0, FlatStyle flatStyle_0)
	{
		buttonBase_0.FlatStyle = flatStyle_0;
	}

	internal static Font smethod_71(string string_0, float float_0)
	{
		return new Font(string_0, float_0);
	}

	internal static void smethod_72(Control control_0, Font font_0)
	{
		control_0.Font = font_0;
	}

	internal static DialogResult smethod_73(Form form_0, IWin32Window iwin32Window_0)
	{
		return form_0.ShowDialog(iwin32Window_0);
	}
}
