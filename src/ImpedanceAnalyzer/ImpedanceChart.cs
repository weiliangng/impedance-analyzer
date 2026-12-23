using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Windows.Forms;

public class ImpedanceChart : UserControl
{
	private Bitmap backBuffer = new Bitmap(10, 10);

	private object renderLock = new object();

	private double maxFrequency = 10000000.0;

	private double minFrequency = 10.0;

	private bool logarithmicAxis = true;

	private int leftLabelOffset;

	private int rightLabelOffset;

	private int cursorX = -1;

	private List<TraceData> traces;

	private DateTime lastMouseMoveTime = DateTime.Now;

	[CompilerGenerated]
	private EventHandler<MeasurementProgressEventArgs> cursorFrequencyChangedHandlers;

	[CompilerGenerated]
	private bool suppressCursorUpdates;

	private IContainer components;

	public bool SuppressCursorUpdates
	{
		[CompilerGenerated]
		get
		{
			return suppressCursorUpdates;
		}
		[CompilerGenerated]
		set
		{
			suppressCursorUpdates = value;
		}
	}

	public event EventHandler<MeasurementProgressEventArgs> CursorFrequencyChanged
	{
		[CompilerGenerated]
		add
		{
			EventHandler<MeasurementProgressEventArgs> eventHandler = this.cursorFrequencyChangedHandlers;
			EventHandler<MeasurementProgressEventArgs> eventHandler2;
			do
			{
				eventHandler2 = eventHandler;
				EventHandler<MeasurementProgressEventArgs> value2 = (EventHandler<MeasurementProgressEventArgs>)Delegate.Combine(((Delegate)eventHandler2), ((Delegate)value));
				eventHandler = Interlocked.CompareExchange(ref this.cursorFrequencyChangedHandlers, value2, eventHandler2);
			}
			while ((object)eventHandler != eventHandler2);
		}
		[CompilerGenerated]
		remove
		{
			EventHandler<MeasurementProgressEventArgs> eventHandler = this.cursorFrequencyChangedHandlers;
			EventHandler<MeasurementProgressEventArgs> eventHandler2;
			do
			{
				eventHandler2 = eventHandler;
				EventHandler<MeasurementProgressEventArgs> value2 = (EventHandler<MeasurementProgressEventArgs>)Delegate.Remove(((Delegate)eventHandler2), ((Delegate)value));
				eventHandler = Interlocked.CompareExchange(ref this.cursorFrequencyChangedHandlers, value2, eventHandler2);
			}
			while ((object)eventHandler != eventHandler2);
		}
	}

	public ImpedanceChart()
	{
		InitializeComponent();
		((Control)this).Resize += ((EventHandler)OnChartSettingsChanged);
		((Control)this).SizeChanged += ((EventHandler)OnSettingsChanged);
		((Control)this).MouseMove += ((MouseEventHandler)OnChartMouseMove);
		traces = new List<TraceData>();
	}

	public void SetCursorPosition(double frequency)
	{
		double pixelsPerDecade = (float)((double)((Control)this).Width / (Math.Log10(maxFrequency) - Math.Log10(minFrequency)));
		int cursorXPosition = (int)((Math.Log10(frequency) - Math.Log10(minFrequency)) * pixelsPerDecade);
		cursorX = cursorXPosition;
	}

	public void SetAxisRange(double minimumFrequency, double maximumFrequency, bool isLogarithmic)
	{
		logarithmicAxis = isLogarithmic;
		minFrequency = minimumFrequency;
		maxFrequency = maximumFrequency;
		UpdateBackBuffer();
	}

	public void UpdateTraces(List<TraceData> traceList)
	{
		traces.Clear();
		foreach (TraceData trace in traceList)
		{
			traces.Add(trace.CloneTraceData());
		}
		RecalculateAndRedraw();
		RenderGraph();
	}

	public void RecalculateAndRedraw()
	{
		Color silver = Color.Silver;
		Color black = Color.Black;
		int height = ((Control)this).Height;
		int width = ((Control)this).Width;
		leftLabelOffset = 0;
		rightLabelOffset = 0;
		Dictionary<string, ChartPoint> chartPoints = BuildChartPoints(traces, minFrequency, maxFrequency);
		float horizontalScale = (logarithmicAxis ? ((float)((double)width / (Math.Log10(maxFrequency) - Math.Log10(minFrequency)))) : ((float)((double)width / (maxFrequency - minFrequency))));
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
			graphics.SmoothingMode = SmoothingMode.AntiAlias;
			graphics.Clear(Color.White);
			DrawXAxisTicks(graphics, horizontalScale, silver, height, logarithmicAxis);
			foreach (KeyValuePair<string, ChartPoint> chartPointEntry in chartPoints)
			{
				double verticalScale = (chartPointEntry.Value.IsLogarithmic ? ((double)(float)((double)height / (Math.Log10(chartPointEntry.Value.MaxValue) - Math.Log10(chartPointEntry.Value.MinValue)))) : ((double)(float)((double)height / (chartPointEntry.Value.MaxValue - chartPointEntry.Value.MinValue))));
				if (chartPointEntry.Value.ShowGridLines)
				{
					DrawYAxisTicks(graphics, silver, verticalScale, width, height, chartPointEntry.Value.MinValue, chartPointEntry.Value.MaxValue, chartPointEntry.Value.IsLogarithmic, chartPointEntry.Value.DivisionCount);
				}
			}
			foreach (TraceData trace in traces)
			{
				ChartPoint chartPoint = chartPoints[trace.Unit];
				List<PointF> points = new List<PointF>();
				Dictionary<double, double> pointsByFrequency = trace.Points;
				if (chartPoint.IsLogarithmic)
				{
					double verticalScale = (float)((double)height / (Math.Log10(chartPoint.MaxValue) - Math.Log10(chartPoint.MinValue)));
					foreach (KeyValuePair<double, double> point in pointsByFrequency)
					{
						double value = point.Value;
						if (value < 1E-12)
						{
							value = 1E-12;
						}
						float x = 0f;
						float y = 0f;
						x = (logarithmicAxis ? ((float)((Math.Log10(point.Key) - Math.Log10(minFrequency)) * (double)horizontalScale)) : ((float)((point.Key - minFrequency) * (double)horizontalScale)));
						y = (float)((double)height - (Math.Log10(value) - Math.Log10(chartPoint.MinValue)) * verticalScale);
						x = ClampFloat(x, -1000f, 10000f);
						y = ClampFloat(y, -1000f, 10000f);
						points.Add(new PointF(x, y));
					}
				}
				else
				{
					double verticalScale = (float)((double)height / (chartPoint.MaxValue - chartPoint.MinValue));
					foreach (KeyValuePair<double, double> point in trace.Points)
					{
						float x = 0f;
						float y = 0f;
						x = (logarithmicAxis ? ((float)((Math.Log10(point.Key) - Math.Log10(minFrequency)) * (double)horizontalScale)) : ((float)((point.Key - minFrequency) * (double)horizontalScale)));
						y = (float)((double)height - (point.Value - chartPoint.MinValue) * verticalScale);
						x = ClampFloat(x, -1000f, 10000f);
						y = ClampFloat(y, -1000f, 10000f);
						points.Add(new PointF(x, y));
					}
				}
				if (points.Count > 1)
				{
					using Pen pen = new Pen(trace.Color);
					pen.Width = trace.LineWidth;
					pen.LineJoin = LineJoin.Round;
					graphics.DrawLines(pen, points.ToArray());
				}
			}
			foreach (KeyValuePair<string, ChartPoint> chartPointEntry in chartPoints)
			{
				DrawYAxisLabels(pixelsPerUnit: (!chartPointEntry.Value.IsLogarithmic) ? ((double)(float)((double)height / (chartPointEntry.Value.MaxValue - chartPointEntry.Value.MinValue))) : ((double)(float)((double)height / (Math.Log10(chartPointEntry.Value.MaxValue) - Math.Log10(chartPointEntry.Value.MinValue)))), graphics: graphics, color: chartPointEntry.Value.Color, font: Font, drawOnLeftAxis: chartPointEntry.Value.DrawOnLeftAxis, unit: chartPointEntry.Key, maxValue: chartPointEntry.Value.MaxValue, minValue: chartPointEntry.Value.MinValue, height: height, width: width, isLogarithmic: chartPointEntry.Value.IsLogarithmic, useMetricPrefix: chartPointEntry.Value.UseMetricPrefix, divisionCount: chartPointEntry.Value.DivisionCount);
			}
			DrawXAxisLabels(graphics, black, Font, horizontalScale, height, logarithmicAxis);
		}
		finally
		{
			if (lockTaken)
			{
				Monitor.Exit(lockObject);
			}
		}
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

	internal static Dictionary<string, ChartPoint> BuildChartPoints(List<TraceData> traceList, double axisMinFrequency, double axisMaxFrequency)
	{
		Dictionary<string, ChartPoint> chartPoints = new Dictionary<string, ChartPoint>();
		if (traceList.Count == 0)
		{
			return chartPoints;
		}
		foreach (TraceData trace in traceList)
		{
			double value;
			if (trace.AutoMinScale)
			{
				value = trace.GetMinValueInRange(axisMinFrequency, axisMaxFrequency);
				if (trace.IsLogarithmic | trace.PlotNegative)
				{
					value *= ((value < 0.0) ? 1.01 : 0.99);
				}
				else
				{
					double margin = Math.Abs((trace.GetMaxValueInRange(axisMinFrequency, axisMaxFrequency) - trace.GetMinValueInRange(axisMinFrequency, axisMaxFrequency))) * 0.1;
					value = ((value < 0.0) ? (value + margin) : (value - margin));
				}
			}
			else
			{
				value = trace.MinScale;
			}
			if (!chartPoints.ContainsKey(trace.Unit))
			{
				chartPoints.Add(trace.Unit, new ChartPoint
				{
					MinValue = value
				});
			}
			else
			{
				chartPoints[trace.Unit].MinValue = Math.Min(chartPoints[trace.Unit].MinValue, value);
			}
			if (trace.AutoMaxScale)
			{
				if (!trace.IsLogarithmic)
				{
					double margin = Math.Abs((trace.GetMaxValueInRange(axisMinFrequency, axisMaxFrequency) - trace.GetMinValueInRange(axisMinFrequency, axisMaxFrequency))) * 0.1;
					value = trace.GetMaxValueInRange(axisMinFrequency, axisMaxFrequency) + margin;
				}
				else
				{
					value = trace.GetMaxValueInRange(axisMinFrequency, axisMaxFrequency) * 1.1;
				}
			}
			else
			{
				value = trace.MaxScale;
			}
			chartPoints[trace.Unit].MaxValue = Math.Max(chartPoints[trace.Unit].MaxValue, value);
			chartPoints[trace.Unit].IsLogarithmic = trace.IsLogarithmic;
			chartPoints[trace.Unit].PlotNegative = trace.PlotNegative;
			if (!trace.IsLogarithmic && !trace.PlotNegative)
			{
				chartPoints[trace.Unit].MinValue = Math.Max(chartPoints[trace.Unit].MinValue, 0.0);
				if (chartPoints[trace.Unit].MaxValue < 0.0)
				{
					chartPoints[trace.Unit].MaxValue = 0.0;
				}
			}
			chartPoints[trace.Unit].ShowGridLines = trace.ShowGridLines;
			chartPoints[trace.Unit].DrawOnLeftAxis = trace.DrawOnLeftAxis;
			if (trace.OverrideColor == Color.Empty)
			{
				chartPoints[trace.Unit].Color = trace.Color;
			}
			else
			{
				chartPoints[trace.Unit].Color = trace.OverrideColor;
			}
			chartPoints[trace.Unit].UseMetricPrefix = trace.UseMetricPrefix;
			chartPoints[trace.Unit].DivisionCount = trace.DivisionCount;
		}
		IEnumerator<KeyValuePair<string, ChartPoint>> logarithmicEnumerator = chartPoints.Where((KeyValuePair<string, ChartPoint> pair) => pair.Value.IsLogarithmic).GetEnumerator();
		try
		{
			while (((IEnumerator)logarithmicEnumerator).MoveNext())
			{
				KeyValuePair<string, ChartPoint> entry = logarithmicEnumerator.Current;
				chartPoints[entry.Key].MinValue = Math.Max(chartPoints[entry.Key].MinValue, 1E-12);
				double threshold = 10000.0;
				while (!(threshold < 1E-12))
				{
					if (chartPoints[entry.Key].MinValue < threshold)
					{
						threshold /= 10.0;
						continue;
					}
					chartPoints[entry.Key].MinValue = threshold;
					break;
				}
			}
			return chartPoints;
		}
		finally
		{
			if (logarithmicEnumerator != null)
			{
				((IDisposable)logarithmicEnumerator).Dispose();
			}
		}
	}

	private void OnChartMouseMove(object sender, MouseEventArgs e)
	{
		if (!SuppressCursorUpdates && !(DateTime.Now < lastMouseMoveTime.AddMilliseconds(50.0)))
		{
			double frequency;
			if (!logarithmicAxis)
			{
				double frequencyStep = (maxFrequency - minFrequency) / (double)base.Width;
				frequency = minFrequency + frequencyStep * (double)e.X;
			}
			else
			{
				double logFrequencyStep = (Math.Log(maxFrequency) - Math.Log(minFrequency)) / (double)base.Width;
				frequency = Math.Exp(Math.Log(minFrequency) + logFrequencyStep * (double)e.X);
			}
			if (this.cursorFrequencyChangedHandlers != null)
			{
				this.cursorFrequencyChangedHandlers(this, new MeasurementProgressEventArgs(frequency));
			}
			cursorX = e.X;
			RenderGraph();
			lastMouseMoveTime = DateTime.Now;
		}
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
			if (!((cursorX >= 0) & (cursorX <= 100000000)))
			{
				return;
			}
			Pen pen = new Pen(Color.Orange);
			try
			{
				pen.Width = 2f;
				paintGraphics.DrawLine(pen, cursorX, 0, cursorX, (((Control)this).Height - 1));
			}
			finally
			{
				if (pen != null)
				{
					((IDisposable)pen).Dispose();
				}
			}
		}
		finally
		{
			if (paintGraphics != null)
			{
				((IDisposable)paintGraphics).Dispose();
			}
		}
	}

	private void OnSettingsChanged(object sender, EventArgs e)
	{
		UpdateBackBuffer();
	}

	private void OnChartSettingsChanged(object sender, EventArgs e)
	{
		UpdateBackBuffer();
	}

	private void OnChartOptionsChanged(object sender, EventArgs e)
	{
		UpdateBackBuffer();
	}

	private Dictionary<double, double> SmoothTraceValues(Dictionary<double, double> sourcePoints, int windowSize)
	{
		_ = new double[sourcePoints.Count];
		double[] values = new double[sourcePoints.Count];
		Dictionary<double, double> smoothedPoints = new Dictionary<double, double>();
		int index = 0;
		foreach (KeyValuePair<double, double> point in sourcePoints)
		{
			values[index++] = point.Value;
		}
		for (index = values.Length - 1; index > 0; index--)
		{
			double sum = 0.0;
			double count = 0.0;
			int sampleIndex = index;
			while (sampleIndex > 0 && sampleIndex > index - windowSize)
			{
				sum += values[sampleIndex];
				count += 1.0;
				sampleIndex--;
			}
			values[index] = sum / count;
		}
		index = 0;
		foreach (KeyValuePair<double, double> point in sourcePoints)
		{
			smoothedPoints.Add(point.Key, values[index++]);
		}
		return smoothedPoints;
	}

	private float ClampFloat(float value, float minimum, float maximum)
	{
		if (value < minimum)
		{
			return minimum;
		}
		if (value <= maximum)
		{
			return value;
		}
		return maximum;
	}

	private void DrawXAxisLabels(Graphics graphics, Color color, Font font, double pixelsPerUnit, int height, bool isLogarithmic)
	{
		if (isLogarithmic)
		{
			using (SolidBrush brush = new SolidBrush(color))
			{
				for (double frequency = 0.001; frequency <= 10000000.0; frequency *= 10.0)
				{
					if ((int)((Math.Log10(frequency) - Math.Log10(minFrequency)) * pixelsPerUnit) > 50)
					{
						string text = UnitFormatter.FormatValue(frequency, 0, 0, addSpaceBeforeUnit: false, string.Empty, useMetricPrefix: true);
						double textWidth = graphics.MeasureString(text, ((Control)this).Font).Width;
						graphics.DrawString(text, font, brush, (int)((Math.Log10(frequency) - Math.Log10(minFrequency)) * pixelsPerUnit) - (int)(textWidth / 2.0), height - 20);
					}
				}
				return;
			}
		}
		int tickCount = 10;
		double frequencyStep = (maxFrequency - minFrequency) / 10.0;
		using SolidBrush brush2 = new SolidBrush(color);
		for (int i = 1; i < tickCount; i++)
		{
			float tickX = (float)((double)i * frequencyStep * pixelsPerUnit);
			string labelText = UnitFormatter.FormatValue(minFrequency + frequencyStep * (double)i, 2, 0, addSpaceBeforeUnit: false, string.Empty, useMetricPrefix: true);
			double labelWidth = graphics.MeasureString(labelText, Font).Width;
			graphics.DrawString(labelText, font, brush2, tickX - (float)(int)(labelWidth / 2.0), height - 20);
		}
	}

	private void DrawXAxisTicks(Graphics graphics, double pixelsPerUnit, Color color, int height, bool isLogarithmic)
	{
		Pen pen = new Pen(color);
		try
		{
			if (isLogarithmic)
			{
				for (double decade = 0.001; decade < 100000000.0; decade *= 10.0)
				{
					for (double tickFrequency = decade; tickFrequency <= decade * 10.0; tickFrequency += decade)
					{
						int tickX = (int)((Math.Log10(tickFrequency) - Math.Log10(minFrequency)) * pixelsPerUnit);
						tickX = ClampInt(tickX, -10, ((Control)this).Width);
						graphics.DrawLine(pen, tickX, 0, tickX, (height - 1));
					}
				}
			}
			else
			{
				int tickCount = 10;
				double frequencyStep = (maxFrequency - minFrequency) / 10.0;
				for (int i = 1; i < tickCount; i++)
				{
					float tickX = (float)((Control)this).Width - (float)((double)i * frequencyStep * pixelsPerUnit);
					graphics.DrawLine(pen, tickX, 0f, tickX, ((float)(height - 1)));
				}
			}
		}
		finally
		{
			if (pen != null)
			{
				((IDisposable)pen).Dispose();
			}
		}
	}

	private int ClampInt(int value, int minimum, int maximum)
	{
		if (value < minimum)
		{
			return minimum;
		}
		if (value > maximum)
		{
			return maximum;
		}
		return value;
	}

	private void DrawYAxisLabels(Graphics graphics, Color color, Font font, bool drawOnLeftAxis, string unit, double pixelsPerUnit, double maxValue, double minValue, int height, int width, bool isLogarithmic, bool useMetricPrefix, int divisionCount)
	{
		double maxLabelWidth = 0.0;
		using (SolidBrush textBrush = new SolidBrush(color))
		{
			if (isLogarithmic)
			{
				for (double value = 1E-12; value < 10000000.0; value *= 10.0)
				{
					string labelText = UnitFormatter.FormatValue(value, 0, 0, addSpaceBeforeUnit: false, unit, useMetricPrefix);
					SizeF labelSize = graphics.MeasureString(labelText, ((Control)this).Font);
					float labelY = (float)height - ((float)((Math.Log10(value) - Math.Log10(minValue)) * pixelsPerUnit) + labelSize.Height / 2f);
					if (labelY > 0f - labelSize.Height && labelY < (float)height)
					{
						maxLabelWidth = Math.Max(labelSize.Width, maxLabelWidth);
						float labelX = (drawOnLeftAxis ? ((float)leftLabelOffset) : ((float)(width - ((int)labelSize.Width + 5) - rightLabelOffset)));
						graphics.DrawString(labelText, font, textBrush, labelX, labelY);
					}
				}
			}
			else
			{
				double valueStep = (maxValue - minValue) / (double)divisionCount;
				for (int tickIndex = 1; tickIndex < divisionCount; tickIndex++)
				{
					string labelText = UnitFormatter.FormatValue((double)tickIndex * valueStep + minValue, 4, 0, addSpaceBeforeUnit: false, unit, useMetricPrefix);
					SizeF labelSize = graphics.MeasureString(labelText, Font);
					float labelY = (float)height - ((float)((double)tickIndex * valueStep * pixelsPerUnit) + labelSize.Height / 2f);
					if (labelY > 0f - labelSize.Height && labelY < (float)height)
					{
						maxLabelWidth = Math.Max(labelSize.Width, maxLabelWidth);
						float labelX = (drawOnLeftAxis ? ((float)leftLabelOffset) : ((float)(width - ((int)labelSize.Width + 5) - rightLabelOffset)));
						graphics.DrawString(labelText, font, textBrush, labelX, labelY);
					}
				}
			}
		}
		if (drawOnLeftAxis)
		{
			leftLabelOffset += (int)maxLabelWidth - 10;
		}
		else
		{
			rightLabelOffset += (int)maxLabelWidth - 10;
		}
	}

	private void DrawYAxisTicks(Graphics graphics, Color color, double pixelsPerUnit, int width, int height, double minValue, double maxValue, bool isLogarithmic, int divisionCount)
	{
		Pen tickPen = new Pen(color);
		try
		{
			if (isLogarithmic)
			{
				long decade = 1L;
				while ((double)decade < 1000000000000.0)
				{
					for (long tickValue = decade; tickValue <= decade * 10L; tickValue += decade)
					{
						int tickY = height - (int)(Math.Log10(((double)tickValue)) * pixelsPerUnit);
						tickY = ClampInt(tickY, -10, height);
						graphics.DrawLine(tickPen, 0, tickY, (width - 1), tickY);
					}
					decade *= 10L;
				}
				return;
			}
			double valueStep = (maxValue - minValue) / (double)divisionCount;
			for (int i = 1; i < divisionCount; i++)
			{
				float tickY = (float)height - (float)((double)i * valueStep * pixelsPerUnit);
				if (!float.IsNaN(tickY))
				{
					graphics.DrawLine(tickPen, 0f, tickY, ((float)(width - 1)), tickY);
				}
			}
		}
		finally
		{
			if (tickPen != null)
			{
				((IDisposable)tickPen).Dispose();
			}
		}
	}

	private void UpdateBackBuffer()
	{
		object lockObject = renderLock;
		bool lockTaken = false;
		try
		{
			Monitor.Enter(lockObject, ref lockTaken);
			Bitmap previousBuffer = backBuffer;
			if (((Control)this).Width <= 0 || ((Control)this).Height <= 0)
			{
				backBuffer = null;
			}
			else
			{
				backBuffer = new Bitmap(((Control)this).Width, ((Control)this).Height);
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
		base.Name = "ImpedanceAnalyzerChart2";
		base.Size = new Size(473, 395);
		ResumeLayout(performLayout: false);
	}

	IntPtr GetHandle()
	{
		return base.Handle;
	}
}
