using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

public class FrequencyReadout : UserControl
{
	private Label infoLabel;

	public FrequencyReadout()
	{
		InitializeComponent();
	}

	public void UpdateView(DataSeries series)
	{
		StringBuilder detailsText = new StringBuilder();
		detailsText.AppendLine(("Freq :" + UnitFormatter.FormatValue(series.Items[0].Frequency, 3, 8, addSpaceBeforeUnit: true, "Hz", useMetricPrefix: true)));
		detailsText.AppendLine(" ");
		int groupId;
		for (groupId = 0; groupId < 4; groupId++)
		{
			IEnumerator<DataItem> itemEnumerator = series.Items.Where((DataItem dataItem) => dataItem.GroupId == groupId).GetEnumerator();
			try
			{
				while (itemEnumerator.MoveNext())
				{
					DataItem currentItem = itemEnumerator.Current;
					detailsText.AppendLine((currentItem.ShortCode.PadRight(5) + ":" + UnitFormatter.FormatValue(currentItem.Value, 3, 8, addSpaceBeforeUnit: true, currentItem.Unit, useMetricPrefix: true)));
				}
			}
			finally
			{
				if (itemEnumerator != null)
				{
					itemEnumerator.Dispose();
				}
			}
			detailsText.AppendLine(" ");
		}
		infoLabel.Text = detailsText.ToString();
		infoLabel.Refresh();
	}

	private void InitializeComponent()
	{
		infoLabel = new Label();
		this.SuspendLayout();
		infoLabel.Anchor = (AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right);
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
