using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Windows.Forms;

public class FrequencyReadout : UserControl
{
	[CompilerGenerated]
	private sealed class VJIfZVMrUAkvAGuDjEnrCAdFTaiF
	{
		public int hhiuyeoFEzEeEEJXWdcglFRcprrd;

		public Func<DataItem, bool> IrgelABBUfxTVRjlxWzIFWsKWzQfA;

		internal bool pMAgiHbsALFPFdbOCnGDEifmKKac(DataItem aaSxhnEtShaKErJkhuzEQsgTyVOe_0)
		{
			return aaSxhnEtShaKErJkhuzEQsgTyVOe_0.aWOoYqNDDpgZyuVOKhqPhiUvLvOJ == hhiuyeoFEzEeEEJXWdcglFRcprrd;
		}
	}

	private IContainer IFZNpzLrrzrOgYPzIrCsfknISoCu;

	private Label MaofikGfntnCFvkvZncVKYIDCzTbA;

	public FrequencyReadout()
	{
		VEARtSwJaQaUehXOxPaOMKmWstfUA();
	}

	public void OkgXUhaRAjZwAsGLhWxICuwPySlC(DataSeries tuxmkENhMZAHmJEmfrIWkRcuOcGw_0)
	{
		StringBuilder stringBuilder = smethod_0();
		smethod_2(stringBuilder, smethod_1("Freq :", UnitFormatter.CCYxfiQNNdfrowXOkyWBZWAfAyGu(tuxmkENhMZAHmJEmfrIWkRcuOcGw_0.GioAdmJAeFCNAotEhreuklqzFFTk[0].aHObJCevTxesdCNKgZOLKlsmpYtub, 3, 8, bool_0: true, "Hz", bool_1: true)));
		smethod_2(stringBuilder, " ");
		int hhiuyeoFEzEeEEJXWdcglFRcprrd;
		for (hhiuyeoFEzEeEEJXWdcglFRcprrd = 0; hhiuyeoFEzEeEEJXWdcglFRcprrd < 4; hhiuyeoFEzEeEEJXWdcglFRcprrd++)
		{
			IEnumerator<DataItem> enumerator = tuxmkENhMZAHmJEmfrIWkRcuOcGw_0.GioAdmJAeFCNAotEhreuklqzFFTk.Where((DataItem aaSxhnEtShaKErJkhuzEQsgTyVOe_0) => aaSxhnEtShaKErJkhuzEQsgTyVOe_0.aWOoYqNDDpgZyuVOKhqPhiUvLvOJ == hhiuyeoFEzEeEEJXWdcglFRcprrd).GetEnumerator();
			try
			{
				while (smethod_5((IEnumerator)enumerator))
				{
					DataItem current = enumerator.Current;
					smethod_2(stringBuilder, smethod_4(smethod_3(current.ShortCode, 5), ":", UnitFormatter.CCYxfiQNNdfrowXOkyWBZWAfAyGu(current.GQoBAKAlGtmXHlVWDfuCMdfPDJgyA, 3, 8, bool_0: true, current.fDrnHoXTAVTDkuBPUnDDbXoVDnOS, bool_1: true)));
				}
			}
			finally
			{
				if (enumerator != null)
				{
					smethod_6((IDisposable)enumerator);
				}
			}
			smethod_2(stringBuilder, " ");
		}
		smethod_8((Control)MaofikGfntnCFvkvZncVKYIDCzTbA, smethod_7((object)stringBuilder));
		smethod_9((Control)MaofikGfntnCFvkvZncVKYIDCzTbA);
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
		MaofikGfntnCFvkvZncVKYIDCzTbA = smethod_10();
		smethod_11((Control)this);
		smethod_12((Control)MaofikGfntnCFvkvZncVKYIDCzTbA, AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right);
		MaofikGfntnCFvkvZncVKYIDCzTbA.Location = new Point(12, 10);
		MaofikGfntnCFvkvZncVKYIDCzTbA.Name = "labelInfo";
		MaofikGfntnCFvkvZncVKYIDCzTbA.Size = new Size(230, 377);
		MaofikGfntnCFvkvZncVKYIDCzTbA.TabIndex = 0;
		MaofikGfntnCFvkvZncVKYIDCzTbA.Text = "N/A";
		base.AutoScaleDimensions = new SizeF(8f, 16f);
		base.AutoScaleMode = AutoScaleMode.Font;
		base.Controls.Add(MaofikGfntnCFvkvZncVKYIDCzTbA);
		base.Name = "ParameterView";
		base.Size = new Size(245, 387);
		ResumeLayout(performLayout: false);
	}

	internal static StringBuilder smethod_0()
	{
		return new StringBuilder();
	}

	internal static string smethod_1(string string_0, string string_1)
	{
		return string_0 + string_1;
	}

	internal static StringBuilder smethod_2(StringBuilder stringBuilder_0, string string_0)
	{
		return stringBuilder_0.AppendLine(string_0);
	}

	internal static string smethod_3(string string_0, int int_0)
	{
		return string_0.PadRight(int_0);
	}

	internal static string smethod_4(string string_0, string string_1, string string_2)
	{
		return string_0 + string_1 + string_2;
	}

	internal static bool smethod_5(IEnumerator ienumerator_0)
	{
		return ienumerator_0.MoveNext();
	}

	internal static void smethod_6(IDisposable idisposable_0)
	{
		idisposable_0.Dispose();
	}

	internal static string smethod_7(object object_0)
	{
		return object_0.ToString();
	}

	internal static void smethod_8(Control control_0, string string_0)
	{
		control_0.Text = string_0;
	}

	internal static void smethod_9(Control control_0)
	{
		control_0.Refresh();
	}

	internal static Label smethod_10()
	{
		return new Label();
	}

	internal static void smethod_11(Control control_0)
	{
		control_0.SuspendLayout();
	}

	internal static void smethod_12(Control control_0, AnchorStyles anchorStyles_0)
	{
		control_0.Anchor = anchorStyles_0;
	}
}
