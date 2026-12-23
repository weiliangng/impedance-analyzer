using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Windows.Forms;

public class DataItemList : UserControl
{
	[CompilerGenerated]
	private sealed class EUJJIcVzlBWNEgwxKjebECWadBfM
	{
		public ChartSetting udSuJHUADaGVxfXxVNEOKvhyxbBP;

		internal bool UItZMWGKOggTbRNiffhPCmmizaMK(TraceSettingsRow xsDuzwWqgaXbqquGoSnJqtCBlVsC_0)
		{
			return smethod_0(xsDuzwWqgaXbqquGoSnJqtCBlVsC_0.Identity, udSuJHUADaGVxfXxVNEOKvhyxbBP.Identity);
		}

		internal static bool smethod_0(string string_0, string string_1)
		{
			return string_0 == string_1;
		}
	}

	[CompilerGenerated]
	private sealed class KVCaWrqjdOAABoSDGUfldysxhYWB
	{
		public int hhiuyeoFEzEeEEJXWdcglFRcprrd;

		public Func<DataItem, bool> IrgelABBUfxTVRjlxWzIFWsKWzQfA;

		internal bool pMAgiHbsALFPFdbOCnGDEifmKKac(DataItem aaSxhnEtShaKErJkhuzEQsgTyVOe_0)
		{
			return aaSxhnEtShaKErJkhuzEQsgTyVOe_0.aWOoYqNDDpgZyuVOKhqPhiUvLvOJ == hhiuyeoFEzEeEEJXWdcglFRcprrd;
		}
	}

	[Serializable]
	[CompilerGenerated]
	private sealed class PcTwdiVxYzhddkKUqrTELfAPZQjT
	{
		public static readonly PcTwdiVxYzhddkKUqrTELfAPZQjT _003C_003E9 = new PcTwdiVxYzhddkKUqrTELfAPZQjT();

		public static Func<TraceSettingsRow, bool> _003C_003E9__6_0;

		internal bool UDmOdrliDIugokYaeDNLNzGKJuOC(TraceSettingsRow xsDuzwWqgaXbqquGoSnJqtCBlVsC_0)
		{
			return xsDuzwWqgaXbqquGoSnJqtCBlVsC_0.YSwBKlBHhhUFUVCIdjbCILTCAWMZb;
		}
	}

	[CompilerGenerated]
	private sealed class gFIFMBjsLflDCcXvcheMsQWWVVhOc
	{
		public DataItem hWeDLlQrdStGKsEXdyjCfatLIlsM;

		internal bool CevjftwNmMCxGQVEIeTNlZlQOFLq(TraceSettingsRow xsDuzwWqgaXbqquGoSnJqtCBlVsC_0)
		{
			return smethod_0(xsDuzwWqgaXbqquGoSnJqtCBlVsC_0.Identity, hWeDLlQrdStGKsEXdyjCfatLIlsM.Identity);
		}

		internal static bool smethod_0(string string_0, string string_1)
		{
			return string_0 == string_1;
		}
	}

	private List<TraceSettingsRow> XKrIsEAGxoXqhdAlETxHgLGVuRSb = new List<TraceSettingsRow>();

	[CompilerGenerated]
	private EventHandler m_xKdhBQksyhaVvWMOblXSADANePah;

	private IContainer IFZNpzLrrzrOgYPzIrCsfknISoCu;

	public event EventHandler xKdhBQksyhaVvWMOblXSADANePah
	{
		[CompilerGenerated]
		add
		{
			EventHandler eventHandler = this.m_xKdhBQksyhaVvWMOblXSADANePah;
			EventHandler eventHandler2;
			do
			{
				eventHandler2 = eventHandler;
				EventHandler value2 = (EventHandler)smethod_0((Delegate)eventHandler2, (Delegate)value);
				eventHandler = Interlocked.CompareExchange(ref this.m_xKdhBQksyhaVvWMOblXSADANePah, value2, eventHandler2);
			}
			while ((object)eventHandler != eventHandler2);
		}
		[CompilerGenerated]
		remove
		{
			EventHandler eventHandler = this.m_xKdhBQksyhaVvWMOblXSADANePah;
			EventHandler eventHandler2;
			do
			{
				eventHandler2 = eventHandler;
				EventHandler value2 = (EventHandler)smethod_1((Delegate)eventHandler2, (Delegate)value);
				eventHandler = Interlocked.CompareExchange(ref this.m_xKdhBQksyhaVvWMOblXSADANePah, value2, eventHandler2);
			}
			while ((object)eventHandler != eventHandler2);
		}
	}

	public DataItemList()
	{
		VEARtSwJaQaUehXOxPaOMKmWstfUA();
		foreach (ChartSetting udSuJHUADaGVxfXxVNEOKvhyxbBP in AppSettings.Charts)
		{
			TraceSettingsRow xsDuzwWqgaXbqquGoSnJqtCBlVsC = XKrIsEAGxoXqhdAlETxHgLGVuRSb.Where((TraceSettingsRow xsDuzwWqgaXbqquGoSnJqtCBlVsC_0) => EUJJIcVzlBWNEgwxKjebECWadBfM.smethod_0(xsDuzwWqgaXbqquGoSnJqtCBlVsC_0.Identity, udSuJHUADaGVxfXxVNEOKvhyxbBP.Identity)).SingleOrDefault();
			if (xsDuzwWqgaXbqquGoSnJqtCBlVsC == null)
			{
				xsDuzwWqgaXbqquGoSnJqtCBlVsC = pvduUGjtdsbGjOwqlnoYVAMinAbn();
			}
			xsDuzwWqgaXbqquGoSnJqtCBlVsC.OkgXUhaRAjZwAsGLhWxICuwPySlC(udSuJHUADaGVxfXxVNEOKvhyxbBP);
		}
	}

	public void OkgXUhaRAjZwAsGLhWxICuwPySlC(DataSeries tuxmkENhMZAHmJEmfrIWkRcuOcGw_0)
	{
		int hhiuyeoFEzEeEEJXWdcglFRcprrd;
		for (hhiuyeoFEzEeEEJXWdcglFRcprrd = 0; hhiuyeoFEzEeEEJXWdcglFRcprrd < 4; hhiuyeoFEzEeEEJXWdcglFRcprrd++)
		{
			IEnumerator<DataItem> enumerator = tuxmkENhMZAHmJEmfrIWkRcuOcGw_0.GioAdmJAeFCNAotEhreuklqzFFTk.Where((DataItem aaSxhnEtShaKErJkhuzEQsgTyVOe_0) => aaSxhnEtShaKErJkhuzEQsgTyVOe_0.aWOoYqNDDpgZyuVOKhqPhiUvLvOJ == hhiuyeoFEzEeEEJXWdcglFRcprrd).GetEnumerator();
			try
			{
				while (smethod_2((IEnumerator)enumerator))
				{
					DataItem current = enumerator.Current;
					zzJkFlPSQLtFNTfhFZNrjiPMAAvt(current);
				}
			}
			finally
			{
				if (enumerator != null)
				{
					smethod_3((IDisposable)enumerator);
				}
			}
		}
	}

	public List<TraceData> CHESIeLrhMBhUMMsAwVsliMeGPlK()
	{
		List<TraceData> list = new List<TraceData>();
		IEnumerator<TraceSettingsRow> enumerator = XKrIsEAGxoXqhdAlETxHgLGVuRSb.Where((TraceSettingsRow xsDuzwWqgaXbqquGoSnJqtCBlVsC_0) => xsDuzwWqgaXbqquGoSnJqtCBlVsC_0.YSwBKlBHhhUFUVCIdjbCILTCAWMZb).GetEnumerator();
		try
		{
			while (smethod_2((IEnumerator)enumerator))
			{
				TraceSettingsRow current = enumerator.Current;
				list.Add(current.sOmOCBNxmZhxtcCexyDJPIdMWSPq());
			}
			return list;
		}
		finally
		{
			if (enumerator != null)
			{
				smethod_3((IDisposable)enumerator);
			}
		}
	}

	public void nVdCxcGriPdtykTXPlDukmmeqxWbb()
	{
		foreach (TraceSettingsRow item in XKrIsEAGxoXqhdAlETxHgLGVuRSb)
		{
			smethod_4((Control)item, TraceSettingsRow.dIhiwGftHvfHLZjlamNBXCZXhqom);
		}
	}

	public void swuBBklGEJMlTFLbYYzXiGbPHolg()
	{
		foreach (TraceSettingsRow item in XKrIsEAGxoXqhdAlETxHgLGVuRSb)
		{
			smethod_4((Control)item, TraceSettingsRow.XFgLAHOJbBCnBjAnHzItwLYqtzed);
		}
	}

	private void zzJkFlPSQLtFNTfhFZNrjiPMAAvt(DataItem aaSxhnEtShaKErJkhuzEQsgTyVOe_0)
	{
		TraceSettingsRow xsDuzwWqgaXbqquGoSnJqtCBlVsC = XKrIsEAGxoXqhdAlETxHgLGVuRSb.Where((TraceSettingsRow xsDuzwWqgaXbqquGoSnJqtCBlVsC_0) => gFIFMBjsLflDCcXvcheMsQWWVVhOc.smethod_0(xsDuzwWqgaXbqquGoSnJqtCBlVsC_0.Identity, aaSxhnEtShaKErJkhuzEQsgTyVOe_0.Identity)).SingleOrDefault();
		if (xsDuzwWqgaXbqquGoSnJqtCBlVsC == null)
		{
			xsDuzwWqgaXbqquGoSnJqtCBlVsC = pvduUGjtdsbGjOwqlnoYVAMinAbn();
		}
		xsDuzwWqgaXbqquGoSnJqtCBlVsC.OkgXUhaRAjZwAsGLhWxICuwPySlC(aaSxhnEtShaKErJkhuzEQsgTyVOe_0);
	}

	private TraceSettingsRow pvduUGjtdsbGjOwqlnoYVAMinAbn()
	{
		TraceSettingsRow xsDuzwWqgaXbqquGoSnJqtCBlVsC = new TraceSettingsRow();
		int int_ = 5;
		if (XKrIsEAGxoXqhdAlETxHgLGVuRSb.Count > 0)
		{
			int_ = smethod_5((Control)XKrIsEAGxoXqhdAlETxHgLGVuRSb[XKrIsEAGxoXqhdAlETxHgLGVuRSb.Count - 1]) + smethod_6((Control)XKrIsEAGxoXqhdAlETxHgLGVuRSb[XKrIsEAGxoXqhdAlETxHgLGVuRSb.Count - 1]);
		}
		XKrIsEAGxoXqhdAlETxHgLGVuRSb.Add(xsDuzwWqgaXbqquGoSnJqtCBlVsC);
		smethod_8(smethod_7((Control)this), (Control)xsDuzwWqgaXbqquGoSnJqtCBlVsC);
		xsDuzwWqgaXbqquGoSnJqtCBlVsC.goLDGhRGhJIhCEMxTxoHBghxxhTt += OKNGpNvenekpbyBKDMQAuZvGzVud;
		smethod_9((Control)xsDuzwWqgaXbqquGoSnJqtCBlVsC, int_);
		smethod_4((Control)xsDuzwWqgaXbqquGoSnJqtCBlVsC, TraceSettingsRow.dIhiwGftHvfHLZjlamNBXCZXhqom);
		if (XKrIsEAGxoXqhdAlETxHgLGVuRSb.Count % 2 == 1)
		{
			smethod_10((Control)xsDuzwWqgaXbqquGoSnJqtCBlVsC, Color.Lavender);
		}
		return xsDuzwWqgaXbqquGoSnJqtCBlVsC;
	}

	private void OKNGpNvenekpbyBKDMQAuZvGzVud(object sender, EventArgs e)
	{
		TraceSettingsRow xsDuzwWqgaXbqquGoSnJqtCBlVsC = sender as TraceSettingsRow;
		ChartSetting qfXMrWoookIQhOQpopYlASCBtTYQ = xsDuzwWqgaXbqquGoSnJqtCBlVsC.RiXsoYUtClGzsoRrPUesCaEkPUTe();
		List<string> list = UnitSymbols.GetRelatedIdentities(qfXMrWoookIQhOQpopYlASCBtTYQ.Identity);
		foreach (TraceSettingsRow item in XKrIsEAGxoXqhdAlETxHgLGVuRSb)
		{
			if (item != xsDuzwWqgaXbqquGoSnJqtCBlVsC)
			{
				ChartSetting qfXMrWoookIQhOQpopYlASCBtTYQ2 = item.RiXsoYUtClGzsoRrPUesCaEkPUTe();
				if (list.Contains(qfXMrWoookIQhOQpopYlASCBtTYQ2.Identity))
				{
					qfXMrWoookIQhOQpopYlASCBtTYQ2.LeftRightIndex = qfXMrWoookIQhOQpopYlASCBtTYQ.LeftRightIndex;
					qfXMrWoookIQhOQpopYlASCBtTYQ2.LinLogIndex = qfXMrWoookIQhOQpopYlASCBtTYQ.LinLogIndex;
					qfXMrWoookIQhOQpopYlASCBtTYQ2.MaxScaleIndex = qfXMrWoookIQhOQpopYlASCBtTYQ.MaxScaleIndex;
					qfXMrWoookIQhOQpopYlASCBtTYQ2.MinScaleIndex = qfXMrWoookIQhOQpopYlASCBtTYQ.MinScaleIndex;
					qfXMrWoookIQhOQpopYlASCBtTYQ2.PlotNegative = qfXMrWoookIQhOQpopYlASCBtTYQ.PlotNegative;
					item.OkgXUhaRAjZwAsGLhWxICuwPySlC(qfXMrWoookIQhOQpopYlASCBtTYQ2);
				}
			}
		}
		if (this.m_xKdhBQksyhaVvWMOblXSADANePah != null)
		{
			this.m_xKdhBQksyhaVvWMOblXSADANePah(this, EventArgs.Empty);
		}
	}

	private void EuafQXAlNznPPftIaRUohBmxMMwD(object sender, EventArgs e)
	{
	}

	protected virtual void wPoDbXJRtMJHefcjsXSgCPgXfSxwA(bool disposing)
	{
		if (disposing && IFZNpzLrrzrOgYPzIrCsfknISoCu != null)
		{
			smethod_3((IDisposable)IFZNpzLrrzrOgYPzIrCsfknISoCu);
		}
		Dispose(disposing);
	}

	private void VEARtSwJaQaUehXOxPaOMKmWstfUA()
	{
		smethod_11((Control)this);
		base.AutoScaleDimensions = new SizeF(8f, 16f);
		base.AutoScaleMode = AutoScaleMode.Font;
		AutoScroll = true;
		base.Name = "DataItemList";
		base.Size = new Size(620, 353);
		base.Load += EuafQXAlNznPPftIaRUohBmxMMwD;
		ResumeLayout(performLayout: false);
	}

	internal static Delegate smethod_0(Delegate delegate_0, Delegate delegate_1)
	{
		return Delegate.Combine(delegate_0, delegate_1);
	}

	internal static Delegate smethod_1(Delegate delegate_0, Delegate delegate_1)
	{
		return Delegate.Remove(delegate_0, delegate_1);
	}

	internal static bool smethod_2(IEnumerator ienumerator_0)
	{
		return ienumerator_0.MoveNext();
	}

	internal static void smethod_3(IDisposable idisposable_0)
	{
		idisposable_0.Dispose();
	}

	internal static void smethod_4(Control control_0, int int_0)
	{
		control_0.Width = int_0;
	}

	internal static int smethod_5(Control control_0)
	{
		return control_0.Height;
	}

	internal static int smethod_6(Control control_0)
	{
		return control_0.Top;
	}

	internal static ControlCollection smethod_7(Control control_0)
	{
		return control_0.Controls;
	}

	internal static void smethod_8(ControlCollection controlCollection_0, Control control_0)
	{
		controlCollection_0.Add(control_0);
	}

	internal static void smethod_9(Control control_0, int int_0)
	{
		control_0.Top = int_0;
	}

	internal static void smethod_10(Control control_0, Color color_0)
	{
		control_0.BackColor = color_0;
	}

	internal static void smethod_11(Control control_0)
	{
		control_0.SuspendLayout();
	}
}
