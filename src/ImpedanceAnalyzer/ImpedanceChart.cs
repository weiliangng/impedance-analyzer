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
	[Serializable]
	[CompilerGenerated]
	private sealed class PointVisibilityClosure
	{
		public static readonly PointVisibilityClosure _003C_003E9 = new PointVisibilityClosure();

		public static Func<KeyValuePair<string, ChartPoint>, bool> _003C_003E9__24_0;

		internal bool IsPointVisible(KeyValuePair<string, ChartPoint> keyValuePair_0)
		{
			return keyValuePair_0.Value.IsLogarithmic;
		}
	}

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
	private EventHandler<MeasurementProgressEventArgs> m_cursorFrequencyChanged;

	[CompilerGenerated]
	private bool suppressCursorUpdates;

	private IContainer IFZNpzLrrzrOgYPzIrCsfknISoCu;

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
			EventHandler<MeasurementProgressEventArgs> eventHandler = this.m_cursorFrequencyChanged;
			EventHandler<MeasurementProgressEventArgs> eventHandler2;
			do
			{
				eventHandler2 = eventHandler;
				EventHandler<MeasurementProgressEventArgs> value2 = (EventHandler<MeasurementProgressEventArgs>)Delegate.Combine(((Delegate)eventHandler2), ((Delegate)value));
				eventHandler = Interlocked.CompareExchange(ref this.m_cursorFrequencyChanged, value2, eventHandler2);
			}
			while ((object)eventHandler != eventHandler2);
		}
		[CompilerGenerated]
		remove
		{
			EventHandler<MeasurementProgressEventArgs> eventHandler = this.m_cursorFrequencyChanged;
			EventHandler<MeasurementProgressEventArgs> eventHandler2;
			do
			{
				eventHandler2 = eventHandler;
				EventHandler<MeasurementProgressEventArgs> value2 = (EventHandler<MeasurementProgressEventArgs>)Delegate.Remove(((Delegate)eventHandler2), ((Delegate)value));
				eventHandler = Interlocked.CompareExchange(ref this.m_cursorFrequencyChanged, value2, eventHandler2);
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

	public void SetCursorPosition(double double_0)
	{
		double num = (float)((double)((Control)this).Width / (Math.Log10(maxFrequency) - Math.Log10(minFrequency)));
		int num2 = (int)((Math.Log10(double_0) - Math.Log10(minFrequency)) * num);
		cursorX = num2;
	}

	public void SetAxisRange(double double_0, double double_1, bool bool_0)
	{
		logarithmicAxis = bool_0;
		minFrequency = double_0;
		maxFrequency = double_1;
		UpdateBackBuffer();
	}

	public void UpdateTraces(List<TraceData> list_0)
	{
		traces.Clear();
		foreach (TraceData item in list_0)
		{
			traces.Add(item.CloneTraceData());
		}
		RecalculateAndRedraw();
		RenderGraph();
	}

	public void RecalculateAndRedraw()
	{
		Color silver = Color.Silver;
		Color black = Color.Black;
		int num = ((Control)this).Height;
		int num2 = ((Control)this).Width;
		leftLabelOffset = 0;
		rightLabelOffset = 0;
		Dictionary<string, ChartPoint> dictionary = BuildChartPoints(traces, minFrequency, maxFrequency);
		float num3 = (logarithmicAxis ? ((float)((double)num2 / (Math.Log10(maxFrequency) - Math.Log10(minFrequency)))) : ((float)((double)num2 / (maxFrequency - minFrequency))));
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
			graphics.SmoothingMode = SmoothingMode.AntiAlias;
			graphics.Clear(Color.White);
			DrawXAxisTicks(graphics, num3, silver, num, logarithmicAxis);
			foreach (KeyValuePair<string, ChartPoint> item in dictionary)
			{
				double double_ = (item.Value.IsLogarithmic ? ((double)(float)((double)num / (Math.Log10(item.Value.MaxValue) - Math.Log10(item.Value.MinValue)))) : ((double)(float)((double)num / (item.Value.MaxValue - item.Value.MinValue))));
				if (item.Value.ShowGridLines)
				{
					DrawYAxisTicks(graphics, silver, double_, num2, num, item.Value.MinValue, item.Value.MaxValue, item.Value.IsLogarithmic, item.Value.DivisionCount);
				}
			}
			foreach (TraceData item2 in traces)
			{
				ChartPoint nFVqAJLAHzoNgFUqKkfThjaJHGLO2 = dictionary[item2.Unit];
				List<PointF> list = new List<PointF>();
				Dictionary<double, double> vilimbyfwcxTKsgvGyvrsNYuFFnJA = item2.Points;
				if (nFVqAJLAHzoNgFUqKkfThjaJHGLO2.IsLogarithmic)
				{
					double double_ = (float)((double)num / (Math.Log10(nFVqAJLAHzoNgFUqKkfThjaJHGLO2.MaxValue) - Math.Log10(nFVqAJLAHzoNgFUqKkfThjaJHGLO2.MinValue)));
					foreach (KeyValuePair<double, double> item3 in vilimbyfwcxTKsgvGyvrsNYuFFnJA)
					{
						double num4 = item3.Value;
						if (num4 < 1E-12)
						{
							num4 = 1E-12;
						}
						float num5 = 0f;
						float num6 = 0f;
						num5 = (logarithmicAxis ? ((float)((Math.Log10(item3.Key) - Math.Log10(minFrequency)) * (double)num3)) : ((float)((item3.Key - minFrequency) * (double)num3)));
						num6 = (float)((double)num - (Math.Log10(num4) - Math.Log10(nFVqAJLAHzoNgFUqKkfThjaJHGLO2.MinValue)) * double_);
						num5 = ClampFloat(num5, -1000f, 10000f);
						num6 = ClampFloat(num6, -1000f, 10000f);
						list.Add(new PointF(num5, num6));
					}
				}
				else
				{
					double double_ = (float)((double)num / (nFVqAJLAHzoNgFUqKkfThjaJHGLO2.MaxValue - nFVqAJLAHzoNgFUqKkfThjaJHGLO2.MinValue));
					foreach (KeyValuePair<double, double> item4 in item2.Points)
					{
						float num7 = 0f;
						float num8 = 0f;
						num7 = (logarithmicAxis ? ((float)((Math.Log10(item4.Key) - Math.Log10(minFrequency)) * (double)num3)) : ((float)((item4.Key - minFrequency) * (double)num3)));
						num8 = (float)((double)num - (item4.Value - nFVqAJLAHzoNgFUqKkfThjaJHGLO2.MinValue) * double_);
						num7 = ClampFloat(num7, -1000f, 10000f);
						num8 = ClampFloat(num8, -1000f, 10000f);
						list.Add(new PointF(num7, num8));
					}
				}
				if (list.Count > 1)
				{
					using Pen pen = new Pen(item2.Color);
					pen.Width = item2.LineWidth;
					pen.LineJoin = LineJoin.Round;
					graphics.DrawLines(pen, list.ToArray());
				}
			}
			foreach (KeyValuePair<string, ChartPoint> item5 in dictionary)
			{
				DrawYAxisLabels(double_0: (!item5.Value.IsLogarithmic) ? ((double)(float)((double)num / (item5.Value.MaxValue - item5.Value.MinValue))) : ((double)(float)((double)num / (Math.Log10(item5.Value.MaxValue) - Math.Log10(item5.Value.MinValue)))), graphics_0: graphics, color_0: item5.Value.Color, font_0: Font, bool_0: item5.Value.DrawOnLeftAxis, string_0: item5.Key, double_1: item5.Value.MaxValue, double_2: item5.Value.MinValue, int_0: num, int_1: num2, bool_1: item5.Value.IsLogarithmic, bool_2: item5.Value.UseMetricPrefix, int_2: item5.Value.DivisionCount);
			}
			DrawXAxisLabels(graphics, black, Font, num3, num, logarithmicAxis);
		}
		finally
		{
			if (bool_)
			{
				Monitor.Exit(obj);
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

	internal static Dictionary<string, ChartPoint> BuildChartPoints(List<TraceData> list_0, double double_0, double double_1)
	{
		Dictionary<string, ChartPoint> dictionary = new Dictionary<string, ChartPoint>();
		if (list_0.Count == 0)
		{
			return dictionary;
		}
		foreach (TraceData item in list_0)
		{
			double num;
			if (item.AutoMinScale)
			{
				num = item.GetMinValueInRange(double_0, double_1);
				if (item.IsLogarithmic | item.PlotNegative)
				{
					num *= ((num < 0.0) ? 1.01 : 0.99);
				}
				else
				{
					double num2 = Math.Abs((item.GetMaxValueInRange(double_0, double_1) - item.GetMinValueInRange(double_0, double_1))) * 0.1;
					num = ((num < 0.0) ? (num + num2) : (num - num2));
				}
			}
			else
			{
				num = item.MinScale;
			}
			if (!dictionary.ContainsKey(item.Unit))
			{
				dictionary.Add(item.Unit, new ChartPoint
				{
					MinValue = num
				});
			}
			else
			{
				dictionary[item.Unit].MinValue = Math.Min(dictionary[item.Unit].MinValue, num);
			}
			if (item.AutoMaxScale)
			{
				if (!item.IsLogarithmic)
				{
					double num3 = Math.Abs((item.GetMaxValueInRange(double_0, double_1) - item.GetMinValueInRange(double_0, double_1))) * 0.1;
					num = item.GetMaxValueInRange(double_0, double_1) + num3;
				}
				else
				{
					num = item.GetMaxValueInRange(double_0, double_1) * 1.1;
				}
			}
			else
			{
				num = item.MaxScale;
			}
			dictionary[item.Unit].MaxValue = Math.Max(dictionary[item.Unit].MaxValue, num);
			dictionary[item.Unit].IsLogarithmic = item.IsLogarithmic;
			dictionary[item.Unit].PlotNegative = item.PlotNegative;
			if (!item.IsLogarithmic && !item.PlotNegative)
			{
				dictionary[item.Unit].MinValue = Math.Max(dictionary[item.Unit].MinValue, 0.0);
				if (dictionary[item.Unit].MaxValue < 0.0)
				{
					dictionary[item.Unit].MaxValue = 0.0;
				}
			}
			dictionary[item.Unit].ShowGridLines = item.ShowGridLines;
			dictionary[item.Unit].DrawOnLeftAxis = item.DrawOnLeftAxis;
			if (item.OverrideColor == Color.Empty)
			{
				dictionary[item.Unit].Color = item.Color;
			}
			else
			{
				dictionary[item.Unit].Color = item.OverrideColor;
			}
			dictionary[item.Unit].UseMetricPrefix = item.UseMetricPrefix;
			dictionary[item.Unit].DivisionCount = item.DivisionCount;
		}
		IEnumerator<KeyValuePair<string, ChartPoint>> enumerator2 = dictionary.Where((KeyValuePair<string, ChartPoint> keyValuePair_0) => keyValuePair_0.Value.IsLogarithmic).GetEnumerator();
		try
		{
			while (((IEnumerator)enumerator2).MoveNext())
			{
				KeyValuePair<string, ChartPoint> current2 = enumerator2.Current;
				dictionary[current2.Key].MinValue = Math.Max(dictionary[current2.Key].MinValue, 1E-12);
				double num4 = 10000.0;
				while (!(num4 < 1E-12))
				{
					if (dictionary[current2.Key].MinValue < num4)
					{
						num4 /= 10.0;
						continue;
					}
					dictionary[current2.Key].MinValue = num4;
					break;
				}
			}
			return dictionary;
		}
		finally
		{
			if (enumerator2 != null)
			{
				((IDisposable)enumerator2).Dispose();
			}
		}
	}

	private void OnChartMouseMove(object sender, MouseEventArgs e)
	{
		if (!SuppressCursorUpdates && !(DateTime.Now < lastMouseMoveTime.AddMilliseconds(50.0)))
		{
			double double_;
			if (!logarithmicAxis)
			{
				double num = (maxFrequency - minFrequency) / (double)base.Width;
				double_ = minFrequency + num * (double)e.X;
			}
			else
			{
				double num2 = (Math.Log(maxFrequency) - Math.Log(minFrequency)) / (double)base.Width;
				double_ = Math.Exp(Math.Log(minFrequency) + num2 * (double)e.X);
			}
			if (this.m_cursorFrequencyChanged != null)
			{
				this.m_cursorFrequencyChanged(this, new MeasurementProgressEventArgs(double_));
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
			if (!((cursorX >= 0) & (cursorX <= 100000000)))
			{
				return;
			}
			Pen pen = new Pen(Color.Orange);
			try
			{
				pen.Width = 2f;
				graphics2.DrawLine(pen, cursorX, 0, cursorX, (((Control)this).Height - 1));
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
			if (graphics2 != null)
			{
				((IDisposable)graphics2).Dispose();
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

	private Dictionary<double, double> SmoothTraceValues(Dictionary<double, double> dictionary_0, int int_0)
	{
		_ = new double[dictionary_0.Count];
		double[] array = new double[dictionary_0.Count];
		Dictionary<double, double> dictionary = new Dictionary<double, double>();
		int num = 0;
		foreach (KeyValuePair<double, double> item in dictionary_0)
		{
			array[num++] = item.Value;
		}
		for (num = array.Length - 1; num > 0; num--)
		{
			double num2 = 0.0;
			double num3 = 0.0;
			int num4 = num;
			while (num4 > 0 && num4 > num - int_0)
			{
				num2 += array[num4];
				num3 += 1.0;
				num4--;
			}
			array[num] = num2 / num3;
		}
		num = 0;
		foreach (KeyValuePair<double, double> item2 in dictionary_0)
		{
			dictionary.Add(item2.Key, array[num++]);
		}
		return dictionary;
	}

	private float ClampFloat(float float_0, float float_1, float float_2)
	{
		if (float_0 < float_1)
		{
			return float_1;
		}
		if (float_0 <= float_2)
		{
			return float_0;
		}
		return float_2;
	}

	private void DrawXAxisLabels(Graphics graphics_0, Color color_0, Font font_0, double double_0, int int_0, bool bool_0)
	{
		if (bool_0)
		{
			using (SolidBrush brush = new SolidBrush(color_0))
			{
				for (double num = 0.001; num <= 10000000.0; num *= 10.0)
				{
					if ((int)((Math.Log10(num) - Math.Log10(minFrequency)) * double_0) > 50)
					{
						string text = UnitFormatter.FormatValue(num, 0, 0, bool_0: false, string.Empty, bool_1: true);
						double num2 = graphics_0.MeasureString(text, ((Control)this).Font).Width;
						graphics_0.DrawString(text, font_0, brush, (int)((Math.Log10(num) - Math.Log10(minFrequency)) * double_0) - (int)(num2 / 2.0), int_0 - 20);
					}
				}
				return;
			}
		}
		int num3 = 10;
		double num4 = (maxFrequency - minFrequency) / 10.0;
		using SolidBrush brush2 = new SolidBrush(color_0);
		for (int i = 1; i < num3; i++)
		{
			float num5 = (float)((double)i * num4 * double_0);
			string s = UnitFormatter.FormatValue(minFrequency + num4 * (double)i, 2, 0, bool_0: false, string.Empty, bool_1: true);
			double num6 = graphics_0.MeasureString(s, Font).Width;
			graphics_0.DrawString(s, font_0, brush2, num5 - (float)(int)(num6 / 2.0), int_0 - 20);
		}
	}

	private void DrawXAxisTicks(Graphics graphics_0, double double_0, Color color_0, int int_0, bool bool_0)
	{
		Pen pen = new Pen(color_0);
		try
		{
			if (bool_0)
			{
				for (double num = 0.001; num < 100000000.0; num *= 10.0)
				{
					for (double num2 = num; num2 <= num * 10.0; num2 += num)
					{
						int int_1 = (int)((Math.Log10(num2) - Math.Log10(minFrequency)) * double_0);
						int_1 = ClampInt(int_1, -10, ((Control)this).Width);
						graphics_0.DrawLine(pen, int_1, 0, int_1, (int_0 - 1));
					}
				}
			}
			else
			{
				int num3 = 10;
				double num4 = (maxFrequency - minFrequency) / 10.0;
				for (int i = 1; i < num3; i++)
				{
					float num5 = (float)((Control)this).Width - (float)((double)i * num4 * double_0);
					graphics_0.DrawLine(pen, num5, 0f, num5, ((float)(int_0 - 1)));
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

	private int ClampInt(int int_0, int int_1, int int_2)
	{
		if (int_0 < int_1)
		{
			return int_1;
		}
		if (int_0 > int_2)
		{
			return int_2;
		}
		return int_0;
	}

	private void DrawYAxisLabels(Graphics graphics_0, Color color_0, Font font_0, bool bool_0, string string_0, double double_0, double double_1, double double_2, int int_0, int int_1, bool bool_1, bool bool_2, int int_2)
	{
		double num = 0.0;
		using (SolidBrush brush = new SolidBrush(color_0))
		{
			if (bool_1)
			{
				for (double num2 = 1E-12; num2 < 10000000.0; num2 *= 10.0)
				{
					string text = UnitFormatter.FormatValue(num2, 0, 0, bool_0: false, string_0, bool_2);
					SizeF sizeF = graphics_0.MeasureString(text, ((Control)this).Font);
					float num3 = (float)int_0 - ((float)((Math.Log10(num2) - Math.Log10(double_2)) * double_0) + sizeF.Height / 2f);
					if (num3 > 0f - sizeF.Height && num3 < (float)int_0)
					{
						num = Math.Max(sizeF.Width, num);
						float num4 = (bool_0 ? ((float)leftLabelOffset) : ((float)(int_1 - ((int)sizeF.Width + 5) - rightLabelOffset)));
						graphics_0.DrawString(text, font_0, brush, num4, num3);
					}
				}
			}
			else
			{
				double num5 = (double_1 - double_2) / (double)int_2;
				for (int i = 1; i < int_2; i++)
				{
					string s = UnitFormatter.FormatValue((double)i * num5 + double_2, 4, 0, bool_0: false, string_0, bool_2);
					SizeF sizeF2 = graphics_0.MeasureString(s, Font);
					float num6 = (float)int_0 - ((float)((double)i * num5 * double_0) + sizeF2.Height / 2f);
					if (num6 > 0f - sizeF2.Height && num6 < (float)int_0)
					{
						num = Math.Max(sizeF2.Width, num);
						float num7 = (bool_0 ? ((float)leftLabelOffset) : ((float)(int_1 - ((int)sizeF2.Width + 5) - rightLabelOffset)));
						graphics_0.DrawString(s, font_0, brush, num7, num6);
					}
				}
			}
		}
		if (bool_0)
		{
			leftLabelOffset += (int)num - 10;
		}
		else
		{
			rightLabelOffset += (int)num - 10;
		}
	}

	private void DrawYAxisTicks(Graphics graphics_0, Color color_0, double double_0, int int_0, int int_1, double double_1, double double_2, bool bool_0, int int_2)
	{
		Pen pen = new Pen(color_0);
		try
		{
			if (bool_0)
			{
				long num = 1L;
				while ((double)num < 1000000000000.0)
				{
					for (long num2 = num; num2 <= num * 10L; num2 += num)
					{
						int int_3 = int_1 - (int)(Math.Log10(((double)num2)) * double_0);
						int_3 = ClampInt(int_3, -10, int_1);
						graphics_0.DrawLine(pen, 0, int_3, (int_0 - 1), int_3);
					}
					num *= 10L;
				}
				return;
			}
			double num3 = (double_2 - double_1) / (double)int_2;
			for (int i = 1; i < int_2; i++)
			{
				float num4 = (float)int_1 - (float)((double)i * num3 * double_0);
				if (!float.IsNaN(num4))
				{
					graphics_0.DrawLine(pen, 0f, num4, ((float)(int_0 - 1)), num4);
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

	private void UpdateBackBuffer()
	{
		object object_ = renderLock;
		bool bool_ = false;
		try
		{
			Monitor.Enter(object_, ref bool_);
			Bitmap dHIiCEIexJZzMsfFHpVJGCqKDxlHA = backBuffer;
			if (((Control)this).Width <= 0 || ((Control)this).Height <= 0)
			{
				backBuffer = null;
			}
			else
			{
				backBuffer = new Bitmap(((Control)this).Width, ((Control)this).Height);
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
		base.Name = "ImpedanceAnalyzerChart2";
		base.Size = new Size(473, 395);
		ResumeLayout(performLayout: false);
	}

	IntPtr GetHandle()
	{
		return base.Handle;
	}
}
