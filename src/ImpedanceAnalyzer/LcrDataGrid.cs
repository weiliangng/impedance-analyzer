using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows.Forms;

public class LcrDataGrid : UserControl
{
	[Serializable]
	[CompilerGenerated]
	private sealed class iWAXzxFCkQEMDnwFhJlrxOCAkwOc
	{
		public static readonly iWAXzxFCkQEMDnwFhJlrxOCAkwOc _003C_003E9 = new iWAXzxFCkQEMDnwFhJlrxOCAkwOc();

		public static Func<DataItem, bool> _003C_003E9__9_0;

		internal bool tkNpEdYZdLmQXLHcDZlJlWOfyovB(DataItem aaSxhnEtShaKErJkhuzEQsgTyVOe_0)
		{
			return (aaSxhnEtShaKErJkhuzEQsgTyVOe_0.aWOoYqNDDpgZyuVOKhqPhiUvLvOJ >= 0) & (aaSxhnEtShaKErJkhuzEQsgTyVOe_0.aWOoYqNDDpgZyuVOKhqPhiUvLvOJ < 4);
		}
	}

	private Color ovGcvvGnuELfNvYlJuilsaktmbff = Color.Cornsilk;

	private Color OjEXcbcidDtGbWHozuGboitTdoTh = Color.White;

	private const int kqvfuINJJIPiaGhNeteMkrpuhVQI = 3;

	private Dictionary<string, ParameterReadout> pDgtnsrifXjEWhfwWMGVlStNCSDoA = new Dictionary<string, ParameterReadout>();

	private IContainer IFZNpzLrrzrOgYPzIrCsfknISoCu;

	private int hEdZQAQLKHfVzdtUdnagFHvfKvSu => smethod_1((Control)this) / 3;

	public LcrDataGrid()
	{
		VEARtSwJaQaUehXOxPaOMKmWstfUA();
		smethod_0((Control)this, (EventHandler)yjGgeCPUUdJqDUPPcOnJmNtrgdLm);
	}

	private void yjGgeCPUUdJqDUPPcOnJmNtrgdLm(object sender, EventArgs e)
	{
		MJYWgOIEhLeWvZDtXPgJNMMiiAHA();
	}

	private void MJYWgOIEhLeWvZDtXPgJNMMiiAHA()
	{
		int num = 0;
		foreach (ParameterReadout value in pDgtnsrifXjEWhfwWMGVlStNCSDoA.Values)
		{
			Point point = default(Point);
			point.Y = num / 3;
			point.X = num - point.Y * 3;
			value.Width = hEdZQAQLKHfVzdtUdnagFHvfKvSu;
			value.Top = point.Y * value.Height;
			value.Left = point.X * value.Width;
			num++;
		}
	}

	public void OkgXUhaRAjZwAsGLhWxICuwPySlC(DataSeries tuxmkENhMZAHmJEmfrIWkRcuOcGw_0)
	{
		foreach (DataItem item in tuxmkENhMZAHmJEmfrIWkRcuOcGw_0.GioAdmJAeFCNAotEhreuklqzFFTk.Where((DataItem aaSxhnEtShaKErJkhuzEQsgTyVOe_0) => (aaSxhnEtShaKErJkhuzEQsgTyVOe_0.aWOoYqNDDpgZyuVOKhqPhiUvLvOJ >= 0) & (aaSxhnEtShaKErJkhuzEQsgTyVOe_0.aWOoYqNDDpgZyuVOKhqPhiUvLvOJ < 4)))
		{
			if (!pDgtnsrifXjEWhfwWMGVlStNCSDoA.ContainsKey(item.Identity))
			{
				ParameterReadout osxksaSZVmJGcDdtUIoIcEohhlyQ = new ParameterReadout();
				osxksaSZVmJGcDdtUIoIcEohhlyQ.OkgXUhaRAjZwAsGLhWxICuwPySlC(item);
				Point point = default(Point);
				point.Y = pDgtnsrifXjEWhfwWMGVlStNCSDoA.Count / 3;
				point.X = pDgtnsrifXjEWhfwWMGVlStNCSDoA.Count - point.Y * 3;
				base.Controls.Add(osxksaSZVmJGcDdtUIoIcEohhlyQ);
				osxksaSZVmJGcDdtUIoIcEohhlyQ.Top = point.Y * osxksaSZVmJGcDdtUIoIcEohhlyQ.Height;
				osxksaSZVmJGcDdtUIoIcEohhlyQ.Left = point.X * hEdZQAQLKHfVzdtUdnagFHvfKvSu;
				if (pDgtnsrifXjEWhfwWMGVlStNCSDoA.Count % 2 != 1)
				{
					osxksaSZVmJGcDdtUIoIcEohhlyQ.BackColor = OjEXcbcidDtGbWHozuGboitTdoTh;
				}
				else
				{
					osxksaSZVmJGcDdtUIoIcEohhlyQ.BackColor = ovGcvvGnuELfNvYlJuilsaktmbff;
				}
				pDgtnsrifXjEWhfwWMGVlStNCSDoA.Add(item.Identity, osxksaSZVmJGcDdtUIoIcEohhlyQ);
			}
			else
			{
				pDgtnsrifXjEWhfwWMGVlStNCSDoA[item.Identity].OkgXUhaRAjZwAsGLhWxICuwPySlC(item);
			}
			MJYWgOIEhLeWvZDtXPgJNMMiiAHA();
		}
	}

	protected virtual void wPoDbXJRtMJHefcjsXSgCPgXfSxwA(bool disposing)
	{
		if (disposing && IFZNpzLrrzrOgYPzIrCsfknISoCu != null)
		{
			smethod_2((IDisposable)IFZNpzLrrzrOgYPzIrCsfknISoCu);
		}
		Dispose(disposing);
	}

	private void VEARtSwJaQaUehXOxPaOMKmWstfUA()
	{
		smethod_3((Control)this);
		base.AutoScaleDimensions = new SizeF(8f, 16f);
		base.AutoScaleMode = AutoScaleMode.Font;
		base.Name = "LcrDataGrid";
		base.Size = new Size(903, 456);
		ResumeLayout(performLayout: false);
	}

	internal static void smethod_0(Control control_0, EventHandler eventHandler_0)
	{
		control_0.Resize += eventHandler_0;
	}

	internal static int smethod_1(Control control_0)
	{
		return control_0.Width;
	}

	internal static void smethod_2(IDisposable idisposable_0)
	{
		idisposable_0.Dispose();
	}

	internal static void smethod_3(Control control_0)
	{
		control_0.SuspendLayout();
	}
}
