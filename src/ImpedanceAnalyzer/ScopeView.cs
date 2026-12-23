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
	private sealed class hZGXKERbtfUppBUhYkALZMzxdjtjA
	{
		public double NTfGNffeBNEHvwvtFCVVBfumXMXbb;

		internal double SubtractOffset(double double_0)
		{
			return double_0 -= NTfGNffeBNEHvwvtFCVVBfumXMXbb;
		}
	}

	private Bitmap DHIiCEIexJZzMsfFHpVJGCqKDxlHA = new Bitmap(10, 10);

	private object tTbcpxGVzKfsKayzLpWakCsMSkLAA = new object();

	private double[] HYGthdlXfDVjiFlnQktuqNNRgZfu;

	private double aWviCAsSiykAzpGfDNiYcKYwsUmU;

	private double FFgONVYzPLCkDYHAtXTszhnvNJGe;

	private Color PBTISwaUXhkKWKLkWDebfdWDIHHlb = Color.Red;

	private float KcnqVMssSRyUUesXHDwGUjPctYFG = 3f;

	private double bifMmakzqmpgqtkNjaouINryPcBO;

	[CompilerGenerated]
	private bool EYvixZfhjsKmPIqEmgtFpulqbsaeA;

	private IContainer IFZNpzLrrzrOgYPzIrCsfknISoCu;

	public bool yMMCBnxWixJCMfhRiTUVepHElmqC
	{
		[CompilerGenerated]
		get
		{
			return EYvixZfhjsKmPIqEmgtFpulqbsaeA;
		}
		[CompilerGenerated]
		set
		{
			EYvixZfhjsKmPIqEmgtFpulqbsaeA = value;
		}
	}

	public double SArNENkSNLiGhnhXhBLUdHBcznBdA => bifMmakzqmpgqtkNjaouINryPcBO;

	public ScopeView()
	{
		InitializeComponent();
		yMMCBnxWixJCMfhRiTUVepHElmqC = true;
		((Control)this).Resize += ((EventHandler)OnSizeChanged);
		((Control)this).SizeChanged += ((EventHandler)OnResize);
	}

	public void UpdateView(double[] double_0, double double_1, double double_2)
	{
		HYGthdlXfDVjiFlnQktuqNNRgZfu = double_0;
		aWviCAsSiykAzpGfDNiYcKYwsUmU = double_1;
		FFgONVYzPLCkDYHAtXTszhnvNJGe = double_2;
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
		if (DHIiCEIexJZzMsfFHpVJGCqKDxlHA == null)
		{
			Graphics graphics = Graphics.FromHwnd(method_0());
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
		Graphics graphics2 = Graphics.FromHwnd(method_0());
		try
		{
			graphics2.DrawImageUnscaled(((Image)DHIiCEIexJZzMsfFHpVJGCqKDxlHA), Point.Empty);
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
		bifMmakzqmpgqtkNjaouINryPcBO = 0.0;
		object object_ = tTbcpxGVzKfsKayzLpWakCsMSkLAA;
		bool bool_ = false;
		try
		{
			Monitor.Enter(object_, ref bool_);
			Bitmap dHIiCEIexJZzMsfFHpVJGCqKDxlHA = DHIiCEIexJZzMsfFHpVJGCqKDxlHA;
			if (((Control)this).Width > 0 && ((Control)this).Height > 0)
			{
				DHIiCEIexJZzMsfFHpVJGCqKDxlHA = new Bitmap(((Control)this).Width, ((Control)this).Height);
			}
			else
			{
				DHIiCEIexJZzMsfFHpVJGCqKDxlHA = null;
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
		object obj = tTbcpxGVzKfsKayzLpWakCsMSkLAA;
		bool bool_ = false;
		try
		{
			Monitor.Enter(obj, ref bool_);
			if (DHIiCEIexJZzMsfFHpVJGCqKDxlHA == null)
			{
				return;
			}
			using Graphics graphics = Graphics.FromImage(((Image)DHIiCEIexJZzMsfFHpVJGCqKDxlHA));
			graphics.Clear(Color.White);
			using (Pen pen = new Pen(Color.Silver))
			{
				using SolidBrush brush = new SolidBrush(PBTISwaUXhkKWKLkWDebfdWDIHHlb);
				int num = ((Control)this).Height / 2;
				graphics.DrawLine(pen, 0, (((Control)this).Height / 2), (((Control)this).Width - 1), (((Control)this).Height / 2));
				string text = UnitFormatter.FormatValue(0.0, 3, 0, bool_0: false, "V", bool_1: false);
				SizeF sizeF = graphics.MeasureString(text, ((Control)this).Font);
				int num2 = ((Control)this).Width - (int)(sizeF.Width + 5f);
				graphics.DrawString(text, Font, brush, num2, (float)num - sizeF.Height / 2f);
				graphics.DrawLine(pen, base.Width / 2, 0, base.Width / 2, base.Height - 1);
			}
			if (HYGthdlXfDVjiFlnQktuqNNRgZfu == null)
			{
				return;
			}
			double[] array;
			if (yMMCBnxWixJCMfhRiTUVepHElmqC)
			{
				array = HYGthdlXfDVjiFlnQktuqNNRgZfu;
			}
			else
			{
				double NTfGNffeBNEHvwvtFCVVBfumXMXbb = HYGthdlXfDVjiFlnQktuqNNRgZfu.Average();
				array = HYGthdlXfDVjiFlnQktuqNNRgZfu.Select((double double_0) => double_0 -= NTfGNffeBNEHvwvtFCVVBfumXMXbb).ToArray();
			}
			double num3 = aWviCAsSiykAzpGfDNiYcKYwsUmU / FFgONVYzPLCkDYHAtXTszhnvNJGe;
			double value = array.Min();
			double value2 = array.Max();
			bifMmakzqmpgqtkNjaouINryPcBO = SweepMath.ComputeNoiseMetric(array);
			double num4 = Math.Max(Math.Abs(value), Math.Abs(value2));
			int num5 = (int)((double)HYGthdlXfDVjiFlnQktuqNNRgZfu.Length / 2.0 - num3 * 1.5);
			int num6 = (int)(num3 * 3.0);
			double num7 = (double)base.Width / (double)num6;
			double num8 = (double)(base.Height - 30) / (num4 * 2.0);
			using (Pen pen2 = new Pen(Color.Silver))
			{
				using SolidBrush brush2 = new SolidBrush(PBTISwaUXhkKWKLkWDebfdWDIHHlb);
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
			using Pen pen3 = new Pen(PBTISwaUXhkKWKLkWDebfdWDIHHlb);
			pen3.Width = KcnqVMssSRyUUesXHDwGUjPctYFG;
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

	IntPtr method_0()
	{
		return base.Handle;
	}
}
