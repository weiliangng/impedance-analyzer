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
	[CompilerGenerated]
	private sealed class OffsetSubtractor
	{
		public double offset;

		internal double SubtractOffset(double double_0)
		{
			return double_0 -= offset;
		}
	}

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

	private IContainer IFZNpzLrrzrOgYPzIrCsfknISoCu;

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

	public void UpdateView(double[] double_0, double double_1, double double_2)
	{
		samples = double_0;
		sampleRate = double_1;
		signalFrequency = double_2;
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
			Graphics graphics = Graphics.FromHwnd(GetHandle());
			try
			{
				graphics.Clear(Color.White);
				return;
			}
			finally
			{
				if (graphics != null)
				{
					((IDisposable)graphics).Dispose();
				}
			}
		}
		Graphics graphics2 = Graphics.FromHwnd(GetHandle());
		try
		{
			graphics2.DrawImageUnscaled(((Image)backBuffer), Point.Empty);
		}
		finally
		{
			if (graphics2 != null)
			{
				((IDisposable)graphics2).Dispose();
			}
		}
	}

	private void UpdateBackBuffer()
	{
		noiseMetric = 0.0;
		object object_ = renderLock;
		bool bool_ = false;
		try
		{
			Monitor.Enter(object_, ref bool_);
			Bitmap dHIiCEIexJZzMsfFHpVJGCqKDxlHA = backBuffer;
			if (((Control)this).Width > 0 && ((Control)this).Height > 0)
			{
				backBuffer = new Bitmap(((Control)this).Width, ((Control)this).Height);
			}
			else
			{
				backBuffer = null;
			}
			if (dHIiCEIexJZzMsfFHpVJGCqKDxlHA != null)
			{
				((Image)dHIiCEIexJZzMsfFHpVJGCqKDxlHA).Dispose();
			}
		}
		finally
		{
			if (bool_)
			{
				Monitor.Exit(object_);
			}
		}
		RecalculateAndRedraw();
		RenderGraph();
	}

	private void RecalculateAndRedraw()
	{
		object obj = renderLock;
		bool bool_ = false;
		try
		{
			Monitor.Enter(obj, ref bool_);
			if (backBuffer == null)
			{
				return;
			}
			using Graphics graphics = Graphics.FromImage(((Image)backBuffer));
			graphics.Clear(Color.White);
			using (Pen pen = new Pen(Color.Silver))
			{
				using SolidBrush brush = new SolidBrush(traceColor);
				int num = ((Control)this).Height / 2;
				graphics.DrawLine(pen, 0, (((Control)this).Height / 2), (((Control)this).Width - 1), (((Control)this).Height / 2));
				string text = UnitFormatter.FormatValue(0.0, 3, 0, bool_0: false, "V", bool_1: false);
				SizeF sizeF = graphics.MeasureString(text, ((Control)this).Font);
				int num2 = ((Control)this).Width - (int)(sizeF.Width + 5f);
				graphics.DrawString(text, Font, brush, num2, (float)num - sizeF.Height / 2f);
				graphics.DrawLine(pen, base.Width / 2, 0, base.Width / 2, base.Height - 1);
			}
			if (samples == null)
			{
				return;
			}
			double[] array;
			if (UseRawSamples)
			{
				array = samples;
			}
			else
			{
				double offset = samples.Average();
				array = samples.Select((double double_0) => double_0 -= offset).ToArray();
			}
			double num3 = sampleRate / signalFrequency;
			double value = array.Min();
			double value2 = array.Max();
			noiseMetric = SweepMath.ComputeNoiseMetric(array);
			double num4 = Math.Max(Math.Abs(value), Math.Abs(value2));
			int num5 = (int)((double)samples.Length / 2.0 - num3 * 1.5);
			int num6 = (int)(num3 * 3.0);
			double num7 = (double)base.Width / (double)num6;
			double num8 = (double)(base.Height - 30) / (num4 * 2.0);
			using (Pen pen2 = new Pen(Color.Silver))
			{
				using SolidBrush brush2 = new SolidBrush(traceColor);
				int num9 = base.Height / 2 - (int)(num4 * num8);
				graphics.DrawLine(pen2, 0, num9, base.Width - 1, num9);
				string s = UnitFormatter.FormatValue(num4, 3, 0, bool_0: false, "V", bool_1: false);
				SizeF sizeF2 = graphics.MeasureString(s, Font);
				int num10 = base.Width - (int)(sizeF2.Width + 5f);
				graphics.DrawString(s, Font, brush2, num10, (float)num9 - sizeF2.Height / 2f);
				num9 = base.Height / 2 - (int)(num4 * num8 / 2.0);
				graphics.DrawLine(pen2, 0, num9, base.Width - 1, num9);
				num9 = base.Height / 2 + (int)(num4 * num8);
				graphics.DrawLine(pen2, 0, num9, base.Width - 1, num9);
				s = UnitFormatter.FormatValue(0.0 - num4, 3, 0, bool_0: false, "V", bool_1: false);
				sizeF2 = graphics.MeasureString(s, Font);
				num10 = base.Width - (int)(sizeF2.Width + 5f);
				graphics.DrawString(s, Font, brush2, num10, (float)num9 - sizeF2.Height / 2f);
				num9 = base.Height / 2 + (int)(num4 * num8 / 2.0);
				graphics.DrawLine(pen2, 0, num9, base.Width - 1, num9);
			}
			List<Point> list = new List<Point>();
			for (int num11 = 0; num11 < num6; num11++)
			{
				list.Add(new Point((int)(num7 * (double)num11), (int)(num8 * (0.0 - array[num11 + num5])) + base.Height / 2));
			}
			if (list.Count <= 1)
			{
				return;
			}
			using Pen pen3 = new Pen(traceColor);
			pen3.Width = traceWidth;
			graphics.DrawLines(pen3, list.ToArray());
		}
		finally
		{
			if (bool_)
			{
				Monitor.Exit(obj);
			}
		}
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
