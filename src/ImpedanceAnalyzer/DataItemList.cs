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
	private sealed class SelectedTraceMatcher
	{
		public ChartSetting selectedChartSetting;

		internal bool MatchesSelectedTrace(TraceSettingsRow xsDuzwWqgaXbqquGoSnJqtCBlVsC_0)
		{
			return (xsDuzwWqgaXbqquGoSnJqtCBlVsC_0.Identity == selectedChartSetting.Identity);
		}
	}

	[CompilerGenerated]
	private sealed class GroupIdMatcher
	{
		public int groupId;

		public Func<DataItem, bool> itemFilter;

		internal bool MatchesGroupId(DataItem aaSxhnEtShaKErJkhuzEQsgTyVOe_0)
		{
			return aaSxhnEtShaKErJkhuzEQsgTyVOe_0.GroupId == groupId;
		}
	}

	[Serializable]
	[CompilerGenerated]
	private sealed class TraceEnabledSelector
	{
		public static readonly TraceEnabledSelector _003C_003E9 = new TraceEnabledSelector();

		public static Func<TraceSettingsRow, bool> _003C_003E9__6_0;

		internal bool IsTraceEnabled(TraceSettingsRow xsDuzwWqgaXbqquGoSnJqtCBlVsC_0)
		{
			return xsDuzwWqgaXbqquGoSnJqtCBlVsC_0.ShowTrace;
		}
	}

	[CompilerGenerated]
	private sealed class ConfiguredTraceMatcher
	{
		public DataItem dataItem;

		internal bool MatchesConfiguredTrace(TraceSettingsRow xsDuzwWqgaXbqquGoSnJqtCBlVsC_0)
		{
			return (xsDuzwWqgaXbqquGoSnJqtCBlVsC_0.Identity == dataItem.Identity);
		}
	}

	private List<TraceSettingsRow> traceRows = new List<TraceSettingsRow>();

	[CompilerGenerated]
	private EventHandler optionsChangedHandlers;

	private IContainer components;

	public event EventHandler OptionsChanged
	{
		[CompilerGenerated]
		add
		{
			EventHandler eventHandler = this.optionsChangedHandlers;
			EventHandler eventHandler2;
			do
			{
				eventHandler2 = eventHandler;
				EventHandler value2 = (EventHandler)Delegate.Combine(((Delegate)eventHandler2), ((Delegate)value));
				eventHandler = Interlocked.CompareExchange(ref this.optionsChangedHandlers, value2, eventHandler2);
			}
			while ((object)eventHandler != eventHandler2);
		}
		[CompilerGenerated]
		remove
		{
			EventHandler eventHandler = this.optionsChangedHandlers;
			EventHandler eventHandler2;
			do
			{
				eventHandler2 = eventHandler;
				EventHandler value2 = (EventHandler)Delegate.Remove(((Delegate)eventHandler2), ((Delegate)value));
				eventHandler = Interlocked.CompareExchange(ref this.optionsChangedHandlers, value2, eventHandler2);
			}
			while ((object)eventHandler != eventHandler2);
		}
	}

	public DataItemList()
	{
		InitializeComponent();
		foreach (ChartSetting selectedChartSetting in AppSettings.Charts)
		{
			TraceSettingsRow xsDuzwWqgaXbqquGoSnJqtCBlVsC = traceRows.Where((TraceSettingsRow xsDuzwWqgaXbqquGoSnJqtCBlVsC_0) => (xsDuzwWqgaXbqquGoSnJqtCBlVsC_0.Identity == selectedChartSetting.Identity)).SingleOrDefault();
			if (xsDuzwWqgaXbqquGoSnJqtCBlVsC == null)
			{
				xsDuzwWqgaXbqquGoSnJqtCBlVsC = CreateTraceRow();
			}
			xsDuzwWqgaXbqquGoSnJqtCBlVsC.UpdateView(selectedChartSetting);
		}
	}

	public void UpdateView(DataSeries tuxmkENhMZAHmJEmfrIWkRcuOcGw_0)
	{
		int groupId;
		for (groupId = 0; groupId < 4; groupId++)
		{
			IEnumerator<DataItem> enumerator = tuxmkENhMZAHmJEmfrIWkRcuOcGw_0.Items.Where((DataItem aaSxhnEtShaKErJkhuzEQsgTyVOe_0) => aaSxhnEtShaKErJkhuzEQsgTyVOe_0.GroupId == groupId).GetEnumerator();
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
		IEnumerator<TraceSettingsRow> enumerator = traceRows.Where((TraceSettingsRow xsDuzwWqgaXbqquGoSnJqtCBlVsC_0) => xsDuzwWqgaXbqquGoSnJqtCBlVsC_0.ShowTrace).GetEnumerator();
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
		foreach (TraceSettingsRow item in traceRows)
		{
			((Control)item).Width = TraceSettingsRow.CollapsedWidth;
		}
	}

	public void ExpandTraceRows()
	{
		foreach (TraceSettingsRow item in traceRows)
		{
			((Control)item).Width = TraceSettingsRow.ExpandedWidth;
		}
	}

	private void UpdateOrAddItem(DataItem aaSxhnEtShaKErJkhuzEQsgTyVOe_0)
	{
		TraceSettingsRow xsDuzwWqgaXbqquGoSnJqtCBlVsC = traceRows.Where((TraceSettingsRow xsDuzwWqgaXbqquGoSnJqtCBlVsC_0) => (xsDuzwWqgaXbqquGoSnJqtCBlVsC_0.Identity == aaSxhnEtShaKErJkhuzEQsgTyVOe_0.Identity)).SingleOrDefault();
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
		if (traceRows.Count > 0)
		{
			int_ = ((Control)traceRows[traceRows.Count - 1]).Height + ((Control)traceRows[traceRows.Count - 1]).Top;
		}
		traceRows.Add(xsDuzwWqgaXbqquGoSnJqtCBlVsC);
		((Control)this).Controls.Add(((Control)xsDuzwWqgaXbqquGoSnJqtCBlVsC));
		xsDuzwWqgaXbqquGoSnJqtCBlVsC.SettingsChanged += OnTraceRowIdentityChanged;
		((Control)xsDuzwWqgaXbqquGoSnJqtCBlVsC).Top = int_;
		((Control)xsDuzwWqgaXbqquGoSnJqtCBlVsC).Width = TraceSettingsRow.CollapsedWidth;
		if (traceRows.Count % 2 == 1)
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
		foreach (TraceSettingsRow item in traceRows)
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
		if (this.optionsChangedHandlers != null)
		{
			this.optionsChangedHandlers(this, EventArgs.Empty);
		}
	}

	private void OnFormLoad(object sender, EventArgs e)
	{
	}

	protected override void Dispose(bool disposing)
	{
		if (disposing && components != null)
		{
			((IDisposable)components).Dispose();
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
