using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Windows.Forms;

public class FrequencyReadout : UserControl
{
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

	private IContainer components;

	private Label infoLabel;

	public FrequencyReadout()
	{
		InitializeComponent();
	}

	public void UpdateView(DataSeries tuxmkENhMZAHmJEmfrIWkRcuOcGw_0)
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendLine(("Freq :" + UnitFormatter.FormatValue(tuxmkENhMZAHmJEmfrIWkRcuOcGw_0.Items[0].Frequency, 3, 8, bool_0: true, "Hz", bool_1: true)));
		stringBuilder.AppendLine(" ");
		int groupId;
		for (groupId = 0; groupId < 4; groupId++)
		{
			IEnumerator<DataItem> enumerator = tuxmkENhMZAHmJEmfrIWkRcuOcGw_0.Items.Where((DataItem aaSxhnEtShaKErJkhuzEQsgTyVOe_0) => aaSxhnEtShaKErJkhuzEQsgTyVOe_0.GroupId == groupId).GetEnumerator();
			try
			{
				while (((IEnumerator)enumerator).MoveNext())
				{
					DataItem current = enumerator.Current;
					stringBuilder.AppendLine((current.ShortCode.PadRight(5) + ":" + UnitFormatter.FormatValue(current.Value, 3, 8, bool_0: true, current.Unit, bool_1: true)));
				}
			}
			finally
			{
				if (enumerator != null)
				{
					((IDisposable)enumerator).Dispose();
				}
			}
			stringBuilder.AppendLine(" ");
		}
		((Control)infoLabel).Text = ((object)stringBuilder).ToString();
		((Control)infoLabel).Refresh();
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
		infoLabel = new Label();
		((Control)this).SuspendLayout();
		((Control)infoLabel).Anchor = (AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right);
		infoLabel.Location = new Point(12, 10);
		infoLabel.Name = "labelInfo";
		infoLabel.Size = new Size(230, 377);
		infoLabel.TabIndex = 0;
		infoLabel.Text = "N/A";
		base.AutoScaleDimensions = new SizeF(8f, 16f);
		base.AutoScaleMode = AutoScaleMode.Font;
		base.Controls.Add(infoLabel);
		base.Name = "ParameterView";
		base.Size = new Size(245, 387);
		ResumeLayout(performLayout: false);
	}
}
