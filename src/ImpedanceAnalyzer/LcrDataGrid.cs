using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows.Forms;

public class LcrDataGrid : UserControl
{
	private Color oddRowColor = Color.Cornsilk;

	private Color evenRowColor = Color.White;

	private const int ColumnCount = 3;

	private Dictionary<string, ParameterReadout> readouts = new Dictionary<string, ParameterReadout>();

	private IContainer components;

	private int ColumnWidth => ((Control)this).Width / 3;

	public LcrDataGrid()
	{
		InitializeComponent();
		((Control)this).Resize += ((EventHandler)OnResize);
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
		foreach (DataItem item in series.Items.Where((DataItem dataItem) => (dataItem.GroupId >= 0) & (dataItem.GroupId < 4)))
		{
			if (!readouts.ContainsKey(item.Identity))
			{
				ParameterReadout readout = new ParameterReadout();
				readout.UpdateView(item);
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
				readouts.Add(item.Identity, readout);
			}
			else
			{
				readouts[item.Identity].UpdateView(item);
			}
			LayoutReadouts();
		}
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
		base.Name = "LcrDataGrid";
		base.Size = new Size(903, 456);
		ResumeLayout(performLayout: false);
	}
}
