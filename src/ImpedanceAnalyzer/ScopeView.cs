using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Windows.Forms;

public class ScopeView : UserControl
{
	private Bitmap backBuffer = new Bitmap(10, 10);

	private object renderLock = new object();

	private double[] samples;

	private double sampleRate;

	private double signalFrequency;

	private Color traceColor = Color.Red;

	private float traceWidth = 3f;

	private double noiseMetric;

	[CompilerGenerated]
	private bool useRawSamples;

	private IContainer components;

	public bool UseRawSamples
	{
		[CompilerGenerated]
		get
		{
			return useRawSamples;
		}
		[CompilerGenerated]
		set
		{
			useRawSamples = value;
		}
	}

	public double NoiseMetric => noiseMetric;

	public ScopeView()
	{
		InitializeComponent();
		UseRawSamples = true;
		((Control)this).Resize += ((EventHandler)OnSizeChanged);
		((Control)this).SizeChanged += ((EventHandler)OnResize);
	}

	public void UpdateView(double[] sampleValues, double sampleRateValue, double signalFrequencyValue)
	{
		samples = sampleValues;
		sampleRate = sampleRateValue;
		signalFrequency = signalFrequencyValue;
		RecalculateAndRedraw();
		RenderGraph();
	}

	public void RefreshView()
	{
		RecalculateAndRedraw();
		RenderGraph();
	}

	private void OnResize(object sender, EventArgs e)
	{
		UpdateBackBuffer();
	}

	private void OnSizeChanged(object sender, EventArgs e)
	{
		UpdateBackBuffer();
	}

	private void OnLoad(object sender, EventArgs e)
	{
		UpdateBackBuffer();
	}

	protected override void OnPaintBackground(PaintEventArgs e)
	{
		base.OnPaintBackground(e);
		RenderGraph();
	}

	protected override void OnPaint(PaintEventArgs e)
	{
		base.OnPaint(e);
		RenderGraph();
	}

	private void RenderGraph()
	{
		if (backBuffer == null)
		{
			Graphics clearGraphics = Graphics.FromHwnd(GetHandle());
			try
			{
				clearGraphics.Clear(Color.White);
				return;
			}
			finally
			{
				if (clearGraphics != null)
				{
					((IDisposable)clearGraphics).Dispose();
				}
			}
		}
		Graphics paintGraphics = Graphics.FromHwnd(GetHandle());
		try
		{
			paintGraphics.DrawImageUnscaled(((Image)backBuffer), Point.Empty);
		}
		finally
		{
			if (paintGraphics != null)
			{
				((IDisposable)paintGraphics).Dispose();
			}
		}
	}

	private void UpdateBackBuffer()
	{
		noiseMetric = 0.0;
		object lockObject = renderLock;
		bool lockTaken = false;
		try
		{
			Monitor.Enter(lockObject, ref lockTaken);
			Bitmap previousBuffer = backBuffer;
			if (((Control)this).Width > 0 && ((Control)this).Height > 0)
			{
				backBuffer = new Bitmap(((Control)this).Width, ((Control)this).Height);
			}
			else
			{
				backBuffer = null;
			}
			if (previousBuffer != null)
			{
				((Image)previousBuffer).Dispose();
			}
		}
		finally
		{
			if (lockTaken)
			{
				Monitor.Exit(lockObject);
			}
		}
		RecalculateAndRedraw();
		RenderGraph();
	}

	private void RecalculateAndRedraw()
	{
		object lockObject = renderLock;
		bool lockTaken = false;
		try
		{
			Monitor.Enter(lockObject, ref lockTaken);
			if (backBuffer == null)
			{
				return;
			}
			using Graphics graphics = Graphics.FromImage(((Image)backBuffer));
			graphics.Clear(Color.White);
			using (Pen pen = new Pen(Color.Silver))
			{
				using SolidBrush brush = new SolidBrush(traceColor);
				int centerY = ((Control)this).Height / 2;
				graphics.DrawLine(pen, 0, (((Control)this).Height / 2), (((Control)this).Width - 1), (((Control)this).Height / 2));
				string zeroLabel = UnitFormatter.FormatValue(0.0, 3, 0, addSpaceBeforeUnit: false, "V", useMetricPrefix: false);
				SizeF zeroLabelSize = graphics.MeasureString(zeroLabel, ((Control)this).Font);
				int zeroLabelX = ((Control)this).Width - (int)(zeroLabelSize.Width + 5f);
				graphics.DrawString(zeroLabel, Font, brush, zeroLabelX, (float)centerY - zeroLabelSize.Height / 2f);
				graphics.DrawLine(pen, base.Width / 2, 0, base.Width / 2, base.Height - 1);
			}
			if (samples == null)
			{
				return;
			}
			double[] displaySamples;
			if (UseRawSamples)
			{
				displaySamples = samples;
			}
			else
			{
				double offset = samples.Average();
				displaySamples = samples.Select((double sample) => sample -= offset).ToArray();
			}
			double samplesPerPeriod = sampleRate / signalFrequency;
			double minSample = displaySamples.Min();
			double maxSample = displaySamples.Max();
			noiseMetric = SweepMath.ComputeNoiseMetric(displaySamples);
			double maxMagnitude = Math.Max(Math.Abs(minSample), Math.Abs(maxSample));
			int startIndex = (int)((double)samples.Length / 2.0 - samplesPerPeriod * 1.5);
			int visibleSampleCount = (int)(samplesPerPeriod * 3.0);
			double pixelsPerSample = (double)base.Width / (double)visibleSampleCount;
			double pixelsPerVolt = (double)(base.Height - 30) / (maxMagnitude * 2.0);
			using (Pen gridPen = new Pen(Color.Silver))
			{
				using SolidBrush labelBrush = new SolidBrush(traceColor);
				int labelY = base.Height / 2 - (int)(maxMagnitude * pixelsPerVolt);
				graphics.DrawLine(gridPen, 0, labelY, base.Width - 1, labelY);
				string labelText = UnitFormatter.FormatValue(maxMagnitude, 3, 0, addSpaceBeforeUnit: false, "V", useMetricPrefix: false);
				SizeF labelSize = graphics.MeasureString(labelText, Font);
				int labelX = base.Width - (int)(labelSize.Width + 5f);
				graphics.DrawString(labelText, Font, labelBrush, labelX, (float)labelY - labelSize.Height / 2f);
				labelY = base.Height / 2 - (int)(maxMagnitude * pixelsPerVolt / 2.0);
				graphics.DrawLine(gridPen, 0, labelY, base.Width - 1, labelY);
				labelY = base.Height / 2 + (int)(maxMagnitude * pixelsPerVolt);
				graphics.DrawLine(gridPen, 0, labelY, base.Width - 1, labelY);
				labelText = UnitFormatter.FormatValue(0.0 - maxMagnitude, 3, 0, addSpaceBeforeUnit: false, "V", useMetricPrefix: false);
				labelSize = graphics.MeasureString(labelText, Font);
				labelX = base.Width - (int)(labelSize.Width + 5f);
				graphics.DrawString(labelText, Font, labelBrush, labelX, (float)labelY - labelSize.Height / 2f);
				labelY = base.Height / 2 + (int)(maxMagnitude * pixelsPerVolt / 2.0);
				graphics.DrawLine(gridPen, 0, labelY, base.Width - 1, labelY);
			}
			List<Point> points = new List<Point>();
			for (int index = 0; index < visibleSampleCount; index++)
			{
				points.Add(new Point((int)(pixelsPerSample * (double)index), (int)(pixelsPerVolt * (0.0 - displaySamples[index + startIndex])) + base.Height / 2));
			}
			if (points.Count <= 1)
			{
				return;
			}
			using Pen tracePen = new Pen(traceColor);
			tracePen.Width = traceWidth;
			graphics.DrawLines(tracePen, points.ToArray());
		}
		finally
		{
			if (lockTaken)
			{
				Monitor.Exit(lockObject);
			}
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
		base.Name = "ScopeView";
		base.Size = new Size(489, 284);
		base.Load += OnLoad;
		ResumeLayout(performLayout: false);
	}

	IntPtr GetHandle()
	{
		return base.Handle;
	}
}
