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

		internal bool MatchesSelectedTrace(TraceSettingsRow xsDuzwWqgaXbqquGoSnJqtCBlVsC_0)
		{
			return (xsDuzwWqgaXbqquGoSnJqtCBlVsC_0.Identity == udSuJHUADaGVxfXxVNEOKvhyxbBP.Identity);
		}
	}

	[CompilerGenerated]
	private sealed class KVCaWrqjdOAABoSDGUfldysxhYWB
	{
		public int hhiuyeoFEzEeEEJXWdcglFRcprrd;

		public Func<DataItem, bool> IrgelABBUfxTVRjlxWzIFWsKWzQfA;

		internal bool MatchesGroupId(DataItem aaSxhnEtShaKErJkhuzEQsgTyVOe_0)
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

		internal bool IsTraceEnabled(TraceSettingsRow xsDuzwWqgaXbqquGoSnJqtCBlVsC_0)
		{
			return xsDuzwWqgaXbqquGoSnJqtCBlVsC_0.YSwBKlBHhhUFUVCIdjbCILTCAWMZb;
		}
	}

	[CompilerGenerated]
	private sealed class gFIFMBjsLflDCcXvcheMsQWWVVhOc
	{
		public DataItem hWeDLlQrdStGKsEXdyjCfatLIlsM;

		internal bool MatchesConfiguredTrace(TraceSettingsRow xsDuzwWqgaXbqquGoSnJqtCBlVsC_0)
		{
			return (xsDuzwWqgaXbqquGoSnJqtCBlVsC_0.Identity == hWeDLlQrdStGKsEXdyjCfatLIlsM.Identity);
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
				EventHandler value2 = (EventHandler)Delegate.Combine(((Delegate)eventHandler2), ((Delegate)value));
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
				EventHandler value2 = (EventHandler)Delegate.Remove(((Delegate)eventHandler2), ((Delegate)value));
				eventHandler = Interlocked.CompareExchange(ref this.m_xKdhBQksyhaVvWMOblXSADANePah, value2, eventHandler2);
			}
			while ((object)eventHandler != eventHandler2);
		}
	}

	public DataItemList()
	{
		InitializeComponent();
		foreach (ChartSetting udSuJHUADaGVxfXxVNEOKvhyxbBP in AppSettings.Charts)
		{
			TraceSettingsRow xsDuzwWqgaXbqquGoSnJqtCBlVsC = XKrIsEAGxoXqhdAlETxHgLGVuRSb.Where((TraceSettingsRow xsDuzwWqgaXbqquGoSnJqtCBlVsC_0) => (xsDuzwWqgaXbqquGoSnJqtCBlVsC_0.Identity == udSuJHUADaGVxfXxVNEOKvhyxbBP.Identity)).SingleOrDefault();
			if (xsDuzwWqgaXbqquGoSnJqtCBlVsC == null)
			{
				xsDuzwWqgaXbqquGoSnJqtCBlVsC = CreateTraceRow();
			}
			xsDuzwWqgaXbqquGoSnJqtCBlVsC.UpdateView(udSuJHUADaGVxfXxVNEOKvhyxbBP);
		}
	}

	public void UpdateView(DataSeries tuxmkENhMZAHmJEmfrIWkRcuOcGw_0)
	{
		int hhiuyeoFEzEeEEJXWdcglFRcprrd;
		for (hhiuyeoFEzEeEEJXWdcglFRcprrd = 0; hhiuyeoFEzEeEEJXWdcglFRcprrd < 4; hhiuyeoFEzEeEEJXWdcglFRcprrd++)
		{
			IEnumerator<DataItem> enumerator = tuxmkENhMZAHmJEmfrIWkRcuOcGw_0.GioAdmJAeFCNAotEhreuklqzFFTk.Where((DataItem aaSxhnEtShaKErJkhuzEQsgTyVOe_0) => aaSxhnEtShaKErJkhuzEQsgTyVOe_0.aWOoYqNDDpgZyuVOKhqPhiUvLvOJ == hhiuyeoFEzEeEEJXWdcglFRcprrd).GetEnumerator();
			try
			{
				while (((IEnumerator)enumerator).MoveNext())
				{
					DataItem current = enumerator.Current;
					UpdateOrAddItem(current);
				}
			}
			finally
			{
				if (enumerator != null)
				{
					((IDisposable)enumerator).Dispose();
				}
			}
		}
	}

	public List<TraceData> GetEnabledTraceDataList()
	{
		List<TraceData> list = new List<TraceData>();
		IEnumerator<TraceSettingsRow> enumerator = XKrIsEAGxoXqhdAlETxHgLGVuRSb.Where((TraceSettingsRow xsDuzwWqgaXbqquGoSnJqtCBlVsC_0) => xsDuzwWqgaXbqquGoSnJqtCBlVsC_0.YSwBKlBHhhUFUVCIdjbCILTCAWMZb).GetEnumerator();
		try
		{
			while (((IEnumerator)enumerator).MoveNext())
			{
				TraceSettingsRow current = enumerator.Current;
				list.Add(current.CreateTraceData());
			}
			return list;
		}
		finally
		{
			if (enumerator != null)
			{
				((IDisposable)enumerator).Dispose();
			}
		}
	}

	public void CollapseTraceRows()
	{
		foreach (TraceSettingsRow item in XKrIsEAGxoXqhdAlETxHgLGVuRSb)
		{
			((Control)item).Width = TraceSettingsRow.dIhiwGftHvfHLZjlamNBXCZXhqom;
		}
	}

	public void ExpandTraceRows()
	{
		foreach (TraceSettingsRow item in XKrIsEAGxoXqhdAlETxHgLGVuRSb)
		{
			((Control)item).Width = TraceSettingsRow.XFgLAHOJbBCnBjAnHzItwLYqtzed;
		}
	}

	private void UpdateOrAddItem(DataItem aaSxhnEtShaKErJkhuzEQsgTyVOe_0)
	{
		TraceSettingsRow xsDuzwWqgaXbqquGoSnJqtCBlVsC = XKrIsEAGxoXqhdAlETxHgLGVuRSb.Where((TraceSettingsRow xsDuzwWqgaXbqquGoSnJqtCBlVsC_0) => (xsDuzwWqgaXbqquGoSnJqtCBlVsC_0.Identity == aaSxhnEtShaKErJkhuzEQsgTyVOe_0.Identity)).SingleOrDefault();
		if (xsDuzwWqgaXbqquGoSnJqtCBlVsC == null)
		{
			xsDuzwWqgaXbqquGoSnJqtCBlVsC = CreateTraceRow();
		}
		xsDuzwWqgaXbqquGoSnJqtCBlVsC.UpdateView(aaSxhnEtShaKErJkhuzEQsgTyVOe_0);
	}

	private TraceSettingsRow CreateTraceRow()
	{
		TraceSettingsRow xsDuzwWqgaXbqquGoSnJqtCBlVsC = new TraceSettingsRow();
		int int_ = 5;
		if (XKrIsEAGxoXqhdAlETxHgLGVuRSb.Count > 0)
		{
			int_ = ((Control)XKrIsEAGxoXqhdAlETxHgLGVuRSb[XKrIsEAGxoXqhdAlETxHgLGVuRSb.Count - 1]).Height + ((Control)XKrIsEAGxoXqhdAlETxHgLGVuRSb[XKrIsEAGxoXqhdAlETxHgLGVuRSb.Count - 1]).Top;
		}
		XKrIsEAGxoXqhdAlETxHgLGVuRSb.Add(xsDuzwWqgaXbqquGoSnJqtCBlVsC);
		((Control)this).Controls.Add(((Control)xsDuzwWqgaXbqquGoSnJqtCBlVsC));
		xsDuzwWqgaXbqquGoSnJqtCBlVsC.goLDGhRGhJIhCEMxTxoHBghxxhTt += OnTraceRowIdentityChanged;
		((Control)xsDuzwWqgaXbqquGoSnJqtCBlVsC).Top = int_;
		((Control)xsDuzwWqgaXbqquGoSnJqtCBlVsC).Width = TraceSettingsRow.dIhiwGftHvfHLZjlamNBXCZXhqom;
		if (XKrIsEAGxoXqhdAlETxHgLGVuRSb.Count % 2 == 1)
		{
			((Control)xsDuzwWqgaXbqquGoSnJqtCBlVsC).BackColor = Color.Lavender;
		}
		return xsDuzwWqgaXbqquGoSnJqtCBlVsC;
	}

	private void OnTraceRowIdentityChanged(object sender, EventArgs e)
	{
		TraceSettingsRow xsDuzwWqgaXbqquGoSnJqtCBlVsC = sender as TraceSettingsRow;
		ChartSetting qfXMrWoookIQhOQpopYlASCBtTYQ = xsDuzwWqgaXbqquGoSnJqtCBlVsC.GetChartSetting();
		List<string> list = UnitSymbols.GetRelatedIdentities(qfXMrWoookIQhOQpopYlASCBtTYQ.Identity);
		foreach (TraceSettingsRow item in XKrIsEAGxoXqhdAlETxHgLGVuRSb)
		{
			if (item != xsDuzwWqgaXbqquGoSnJqtCBlVsC)
			{
				ChartSetting qfXMrWoookIQhOQpopYlASCBtTYQ2 = item.GetChartSetting();
				if (list.Contains(qfXMrWoookIQhOQpopYlASCBtTYQ2.Identity))
				{
					qfXMrWoookIQhOQpopYlASCBtTYQ2.LeftRightIndex = qfXMrWoookIQhOQpopYlASCBtTYQ.LeftRightIndex;
					qfXMrWoookIQhOQpopYlASCBtTYQ2.LinLogIndex = qfXMrWoookIQhOQpopYlASCBtTYQ.LinLogIndex;
					qfXMrWoookIQhOQpopYlASCBtTYQ2.MaxScaleIndex = qfXMrWoookIQhOQpopYlASCBtTYQ.MaxScaleIndex;
					qfXMrWoookIQhOQpopYlASCBtTYQ2.MinScaleIndex = qfXMrWoookIQhOQpopYlASCBtTYQ.MinScaleIndex;
					qfXMrWoookIQhOQpopYlASCBtTYQ2.PlotNegative = qfXMrWoookIQhOQpopYlASCBtTYQ.PlotNegative;
					item.UpdateView(qfXMrWoookIQhOQpopYlASCBtTYQ2);
				}
			}
		}
		if (this.m_xKdhBQksyhaVvWMOblXSADANePah != null)
		{
			this.m_xKdhBQksyhaVvWMOblXSADANePah(this, EventArgs.Empty);
		}
	}

	private void OnFormLoad(object sender, EventArgs e)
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
		((Control)this).SuspendLayout();
		base.AutoScaleDimensions = new SizeF(8f, 16f);
		base.AutoScaleMode = AutoScaleMode.Font;
		AutoScroll = true;
		base.Name = "DataItemList";
		base.Size = new Size(620, 353);
		base.Load += OnFormLoad;
		ResumeLayout(performLayout: false);
	}
}
