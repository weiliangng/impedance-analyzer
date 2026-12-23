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

		internal double gbsdWPhAeWaYSlsAIdrNOfPjieRJ(double double_0)
		{
			return double_0 -= NTfGNffeBNEHvwvtFCVVBfumXMXbb;
		}
	}

	private Bitmap DHIiCEIexJZzMsfFHpVJGCqKDxlHA = smethod_0(10, 10);

	private object tTbcpxGVzKfsKayzLpWakCsMSkLAA = smethod_1();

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
		VEARtSwJaQaUehXOxPaOMKmWstfUA();
		yMMCBnxWixJCMfhRiTUVepHElmqC = true;
		smethod_2((Control)this, (EventHandler)vzmDhneGNVuigfdkQawLkPMEnCgF);
		smethod_3((Control)this, (EventHandler)djqYtRBGvopUWQimxhiqqVLUeuAz);
	}

	public void OkgXUhaRAjZwAsGLhWxICuwPySlC(double[] double_0, double double_1, double double_2)
	{
		HYGthdlXfDVjiFlnQktuqNNRgZfu = double_0;
		aWviCAsSiykAzpGfDNiYcKYwsUmU = double_1;
		FFgONVYzPLCkDYHAtXTszhnvNJGe = double_2;
		BJUeEvNKXpMyOHruAxGxNoXBTkge();
		MrCLSkLGvelrtfsnsIJCDoFHAeOx();
	}

	public void cGksRWdkcTxIRHuSYbbQDADmcyJd()
	{
		BJUeEvNKXpMyOHruAxGxNoXBTkge();
		MrCLSkLGvelrtfsnsIJCDoFHAeOx();
	}

	private void djqYtRBGvopUWQimxhiqqVLUeuAz(object sender, EventArgs e)
	{
		SeTcsXjqSpkMlTtPqqddgHTBnfVNb();
	}

	private void vzmDhneGNVuigfdkQawLkPMEnCgF(object sender, EventArgs e)
	{
		SeTcsXjqSpkMlTtPqqddgHTBnfVNb();
	}

	private void fRnzGTaupcQQuWGcQjQcTrXEhVPR(object sender, EventArgs e)
	{
		SeTcsXjqSpkMlTtPqqddgHTBnfVNb();
	}

	protected virtual void CiUrHnKevOTleFrQecAfsjLyEbIk(PaintEventArgs e)
	{
		OnPaintBackground(e);
		MrCLSkLGvelrtfsnsIJCDoFHAeOx();
	}

	protected virtual void knRcIVHtzhYyiizuZSGFxybyKNYBA(PaintEventArgs e)
	{
		base.OnPaint(e);
		MrCLSkLGvelrtfsnsIJCDoFHAeOx();
	}

	private void MrCLSkLGvelrtfsnsIJCDoFHAeOx()
	{
		if (DHIiCEIexJZzMsfFHpVJGCqKDxlHA == null)
		{
			Graphics graphics = smethod_4(method_0());
			try
			{
				smethod_5(graphics, Color.White);
				return;
			}
			finally
			{
				if (graphics != null)
				{
					smethod_6((IDisposable)graphics);
				}
			}
		}
		Graphics graphics2 = smethod_4(method_0());
		try
		{
			smethod_7(graphics2, (Image)DHIiCEIexJZzMsfFHpVJGCqKDxlHA, Point.Empty);
		}
		finally
		{
			if (graphics2 != null)
			{
				smethod_6((IDisposable)graphics2);
			}
		}
	}

	private void SeTcsXjqSpkMlTtPqqddgHTBnfVNb()
	{
		bifMmakzqmpgqtkNjaouINryPcBO = 0.0;
		object object_ = tTbcpxGVzKfsKayzLpWakCsMSkLAA;
		bool bool_ = false;
		try
		{
			smethod_8(object_, ref bool_);
			Bitmap dHIiCEIexJZzMsfFHpVJGCqKDxlHA = DHIiCEIexJZzMsfFHpVJGCqKDxlHA;
			if (smethod_9((Control)this) > 0 && smethod_10((Control)this) > 0)
			{
				DHIiCEIexJZzMsfFHpVJGCqKDxlHA = smethod_0(smethod_9((Control)this), smethod_10((Control)this));
			}
			else
			{
				DHIiCEIexJZzMsfFHpVJGCqKDxlHA = null;
			}
			if (dHIiCEIexJZzMsfFHpVJGCqKDxlHA != null)
			{
				smethod_11((Image)dHIiCEIexJZzMsfFHpVJGCqKDxlHA);
			}
		}
		finally
		{
			if (bool_)
			{
				smethod_12(object_);
			}
		}
		BJUeEvNKXpMyOHruAxGxNoXBTkge();
		MrCLSkLGvelrtfsnsIJCDoFHAeOx();
	}

	private void BJUeEvNKXpMyOHruAxGxNoXBTkge()
	{
		object obj = tTbcpxGVzKfsKayzLpWakCsMSkLAA;
		bool bool_ = false;
		try
		{
			smethod_8(obj, ref bool_);
			if (DHIiCEIexJZzMsfFHpVJGCqKDxlHA == null)
			{
				return;
			}
			using Graphics graphics = smethod_13((Image)DHIiCEIexJZzMsfFHpVJGCqKDxlHA);
			smethod_5(graphics, Color.White);
			using (Pen pen = smethod_14(Color.Silver))
			{
				using SolidBrush brush = smethod_15(PBTISwaUXhkKWKLkWDebfdWDIHHlb);
				int num = smethod_10((Control)this) / 2;
				smethod_16(graphics, pen, 0, smethod_10((Control)this) / 2, smethod_9((Control)this) - 1, smethod_10((Control)this) / 2);
				string text = UnitFormatter.CCYxfiQNNdfrowXOkyWBZWAfAyGu(0.0, 3, 0, bool_0: false, "V", bool_1: false);
				SizeF sizeF = smethod_18(graphics, text, smethod_17((Control)this));
				int num2 = smethod_9((Control)this) - (int)(sizeF.Width + 5f);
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
			bifMmakzqmpgqtkNjaouINryPcBO = SweepMath.ZtiqnmlWvJEkkDvwdmJnBPwwkuOo(array);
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
				string s = UnitFormatter.CCYxfiQNNdfrowXOkyWBZWAfAyGu(num4, 3, 0, bool_0: false, "V", bool_1: false);
				SizeF sizeF2 = graphics.MeasureString(s, Font);
				int num10 = base.Width - (int)(sizeF2.Width + 5f);
				graphics.DrawString(s, Font, brush2, num10, (float)num9 - sizeF2.Height / 2f);
				num9 = base.Height / 2 - (int)(num4 * num8 / 2.0);
				graphics.DrawLine(pen2, 0, num9, base.Width - 1, num9);
				num9 = base.Height / 2 + (int)(num4 * num8);
				graphics.DrawLine(pen2, 0, num9, base.Width - 1, num9);
				s = UnitFormatter.CCYxfiQNNdfrowXOkyWBZWAfAyGu(0.0 - num4, 3, 0, bool_0: false, "V", bool_1: false);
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

	protected virtual void wPoDbXJRtMJHefcjsXSgCPgXfSxwA(bool disposing)
	{
		if (disposing && IFZNpzLrrzrOgYPzIrCsfknISoCu != null)
		{
			smethod_6((IDisposable)IFZNpzLrrzrOgYPzIrCsfknISoCu);
		}
		Dispose(disposing);
	}

	private void VEARtSwJaQaUehXOxPaOMKmWstfUA()
	{
		smethod_19((Control)this);
		base.AutoScaleDimensions = new SizeF(8f, 16f);
		base.AutoScaleMode = AutoScaleMode.Font;
		base.Name = "ScopeView";
		base.Size = new Size(489, 284);
		base.Load += fRnzGTaupcQQuWGcQjQcTrXEhVPR;
		ResumeLayout(performLayout: false);
	}

	internal static Bitmap smethod_0(int int_0, int int_1)
	{
		return new Bitmap(int_0, int_1);
	}

	internal static object smethod_1()
	{
		return new object();
	}

	internal static void smethod_2(Control control_0, EventHandler eventHandler_0)
	{
		control_0.Resize += eventHandler_0;
	}

	internal static void smethod_3(Control control_0, EventHandler eventHandler_0)
	{
		control_0.SizeChanged += eventHandler_0;
	}

	IntPtr method_0()
	{
		return base.Handle;
	}

	internal static Graphics smethod_4(IntPtr intptr_0)
	{
		return Graphics.FromHwnd(intptr_0);
	}

	internal static void smethod_5(Graphics graphics_0, Color color_0)
	{
		graphics_0.Clear(color_0);
	}

	internal static void smethod_6(IDisposable idisposable_0)
	{
		idisposable_0.Dispose();
	}

	internal static void smethod_7(Graphics graphics_0, Image image_0, Point point_0)
	{
		graphics_0.DrawImageUnscaled(image_0, point_0);
	}

	internal static void smethod_8(object object_0, ref bool bool_0)
	{
		Monitor.Enter(object_0, ref bool_0);
	}

	internal static int smethod_9(Control control_0)
	{
		return control_0.Width;
	}

	internal static int smethod_10(Control control_0)
	{
		return control_0.Height;
	}

	internal static void smethod_11(Image image_0)
	{
		image_0.Dispose();
	}

	internal static void smethod_12(object object_0)
	{
		Monitor.Exit(object_0);
	}

	internal static Graphics smethod_13(Image image_0)
	{
		return Graphics.FromImage(image_0);
	}

	internal static Pen smethod_14(Color color_0)
	{
		return new Pen(color_0);
	}

	internal static SolidBrush smethod_15(Color color_0)
	{
		return new SolidBrush(color_0);
	}

	internal static void smethod_16(Graphics graphics_0, Pen pen_0, int int_0, int int_1, int int_2, int int_3)
	{
		graphics_0.DrawLine(pen_0, int_0, int_1, int_2, int_3);
	}

	internal static Font smethod_17(Control control_0)
	{
		return control_0.Font;
	}

	internal static SizeF smethod_18(Graphics graphics_0, string string_0, Font font_0)
	{
		return graphics_0.MeasureString(string_0, font_0);
	}

	internal static void smethod_19(Control control_0)
	{
		control_0.SuspendLayout();
	}
}
