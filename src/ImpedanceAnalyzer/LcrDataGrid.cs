using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

public class LcrDataGrid : UserControl
{
	private Color oddRowColor = Color.Cornsilk;

	private Color evenRowColor = Color.White;

	private Dictionary<string, ParameterReadout> readouts = new Dictionary<string, ParameterReadout>();

	private int ColumnWidth => this.Width / 3;

	public LcrDataGrid()
	{
		InitializeComponent();
		this.Resize += OnResize;
	}

	private void OnResize(object sender, EventArgs e)
	{
		LayoutReadouts();
	}

	private void LayoutReadouts()
	{
		int index = 0;
		foreach (ParameterReadout readout in readouts.Values)
		{
			Point point = default(Point);
			point.Y = index / 3;
			point.X = index - point.Y * 3;
			readout.Width = ColumnWidth;
			readout.Top = point.Y * readout.Height;
			readout.Left = point.X * readout.Width;
			index++;
		}
	}

	public void UpdateView(DataSeries series)
	{
		foreach (DataItem seriesItem in series.Items.Where((DataItem dataItem) => (dataItem.GroupId >= 0) & (dataItem.GroupId < 4)))
		{
			if (!readouts.ContainsKey(seriesItem.Identity))
			{
				ParameterReadout readout = new ParameterReadout();
				readout.UpdateView(seriesItem);
				Point point = default(Point);
				point.Y = readouts.Count / 3;
				point.X = readouts.Count - point.Y * 3;
				base.Controls.Add(readout);
				readout.Top = point.Y * readout.Height;
				readout.Left = point.X * ColumnWidth;
				if (readouts.Count % 2 != 1)
				{
					readout.BackColor = evenRowColor;
				}
				else
				{
					readout.BackColor = oddRowColor;
				}
				readouts.Add(seriesItem.Identity, readout);
			}
			else
			{
				readouts[seriesItem.Identity].UpdateView(seriesItem);
			}
			LayoutReadouts();
		}
	}

	private void InitializeComponent()
	{
		this.SuspendLayout();
		base.AutoScaleDimensions = new SizeF(8f, 16f);
		base.AutoScaleMode = AutoScaleMode.Font;
		base.Name = "LcrDataGrid";
		base.Size = new Size(903, 456);
		ResumeLayout(performLayout: false);
	}
}
