using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

public class DataItemList : UserControl
{
	private List<TraceSettingsRow> traceRows = new List<TraceSettingsRow>();

	public event EventHandler OptionsChanged;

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
		for (int groupId = 0; groupId < 4; groupId++)
		{
			foreach (DataItem item in series.Items.Where((DataItem dataItem) => dataItem.GroupId == groupId))
			{
				UpdateOrAddItem(item);
			}
		}
	}

	public List<TraceData> GetEnabledTraceDataList()
	{
		List<TraceData> traceDataList = new List<TraceData>();
		foreach (TraceSettingsRow traceRow in traceRows.Where((TraceSettingsRow row) => row.ShowTrace))
		{
			traceDataList.Add(traceRow.CreateTraceData());
		}
		return traceDataList;
	}

	public void CollapseTraceRows()
	{
		foreach (TraceSettingsRow traceRow in traceRows)
		{
			traceRow.Width = TraceSettingsRow.CollapsedWidth;
		}
	}

	public void ExpandTraceRows()
	{
		foreach (TraceSettingsRow traceRow in traceRows)
		{
			traceRow.Width = TraceSettingsRow.ExpandedWidth;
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
			top = traceRows[traceRows.Count - 1].Height + traceRows[traceRows.Count - 1].Top;
		}
		traceRows.Add(traceRow);
		this.Controls.Add(traceRow);
		traceRow.SettingsChanged += OnTraceRowIdentityChanged;
		traceRow.Top = top;
		traceRow.Width = TraceSettingsRow.CollapsedWidth;
		if (traceRows.Count % 2 == 1)
		{
			traceRow.BackColor = Color.Lavender;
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
		OptionsChanged?.Invoke(this, EventArgs.Empty);
	}

	private void InitializeComponent()
	{
		this.SuspendLayout();
		base.AutoScaleDimensions = new SizeF(8f, 16f);
		base.AutoScaleMode = AutoScaleMode.Font;
		AutoScroll = true;
		base.Name = "DataItemList";
		base.Size = new Size(620, 353);
		ResumeLayout(performLayout: false);
	}
}
