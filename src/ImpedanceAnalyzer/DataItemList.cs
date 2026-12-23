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
			TraceSettingsRow traceRow = traceRows.Where((TraceSettingsRow row) => (row.Identity == selectedChartSetting.Identity)).SingleOrDefault();
			if (traceRow == null)
			{
				traceRow = CreateTraceRow();
			}
			traceRow.UpdateView(selectedChartSetting);
		}
	}

	public void UpdateView(DataSeries series)
	{
		int groupId;
		for (groupId = 0; groupId < 4; groupId++)
		{
			IEnumerator<DataItem> itemEnumerator = series.Items.Where((DataItem dataItem) => dataItem.GroupId == groupId).GetEnumerator();
			try
			{
				while (((IEnumerator)itemEnumerator).MoveNext())
				{
					DataItem currentItem = itemEnumerator.Current;
					UpdateOrAddItem(currentItem);
				}
			}
			finally
			{
				if (itemEnumerator != null)
				{
					((IDisposable)itemEnumerator).Dispose();
				}
			}
		}
	}

	public List<TraceData> GetEnabledTraceDataList()
	{
		List<TraceData> traceDataList = new List<TraceData>();
		IEnumerator<TraceSettingsRow> rowEnumerator = traceRows.Where((TraceSettingsRow row) => row.ShowTrace).GetEnumerator();
		try
		{
			while (((IEnumerator)rowEnumerator).MoveNext())
			{
				TraceSettingsRow rowItem = rowEnumerator.Current;
				traceDataList.Add(rowItem.CreateTraceData());
			}
			return traceDataList;
		}
		finally
		{
			if (rowEnumerator != null)
			{
				((IDisposable)rowEnumerator).Dispose();
			}
		}
	}

	public void CollapseTraceRows()
	{
		foreach (TraceSettingsRow traceRow in traceRows)
		{
			((Control)traceRow).Width = TraceSettingsRow.CollapsedWidth;
		}
	}

	public void ExpandTraceRows()
	{
		foreach (TraceSettingsRow traceRow in traceRows)
		{
			((Control)traceRow).Width = TraceSettingsRow.ExpandedWidth;
		}
	}

	private void UpdateOrAddItem(DataItem item)
	{
		TraceSettingsRow traceRow = traceRows.Where((TraceSettingsRow row) => (row.Identity == item.Identity)).SingleOrDefault();
		if (traceRow == null)
		{
			traceRow = CreateTraceRow();
		}
		traceRow.UpdateView(item);
	}

	private TraceSettingsRow CreateTraceRow()
	{
		TraceSettingsRow traceRow = new TraceSettingsRow();
		int top = 5;
		if (traceRows.Count > 0)
		{
			top = ((Control)traceRows[traceRows.Count - 1]).Height + ((Control)traceRows[traceRows.Count - 1]).Top;
		}
		traceRows.Add(traceRow);
		((Control)this).Controls.Add(((Control)traceRow));
		traceRow.SettingsChanged += OnTraceRowIdentityChanged;
		((Control)traceRow).Top = top;
		((Control)traceRow).Width = TraceSettingsRow.CollapsedWidth;
		if (traceRows.Count % 2 == 1)
		{
			((Control)traceRow).BackColor = Color.Lavender;
		}
		return traceRow;
	}

	private void OnTraceRowIdentityChanged(object sender, EventArgs e)
	{
		TraceSettingsRow traceRow = sender as TraceSettingsRow;
		ChartSetting chartSetting = traceRow.GetChartSetting();
		List<string> relatedIdentities = UnitSymbols.GetRelatedIdentities(chartSetting.Identity);
		foreach (TraceSettingsRow otherRow in traceRows)
		{
			if (otherRow != traceRow)
			{
				ChartSetting otherSetting = otherRow.GetChartSetting();
				if (relatedIdentities.Contains(otherSetting.Identity))
				{
					otherSetting.LeftRightIndex = chartSetting.LeftRightIndex;
					otherSetting.LinLogIndex = chartSetting.LinLogIndex;
					otherSetting.MaxScaleIndex = chartSetting.MaxScaleIndex;
					otherSetting.MinScaleIndex = chartSetting.MinScaleIndex;
					otherSetting.PlotNegative = chartSetting.PlotNegative;
					otherRow.UpdateView(otherSetting);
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
