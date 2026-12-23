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

		internal bool MatchesGroupId(DataItem aaSxhnEtShaKErJkhuzEQsgTyVOe_0)
		{
			return aaSxhnEtShaKErJkhuzEQsgTyVOe_0.aWOoYqNDDpgZyuVOKhqPhiUvLvOJ == hhiuyeoFEzEeEEJXWdcglFRcprrd;
		}
	}

	private IContainer IFZNpzLrrzrOgYPzIrCsfknISoCu;

	private Label MaofikGfntnCFvkvZncVKYIDCzTbA;

	public FrequencyReadout()
	{
		InitializeComponent();
	}

	public void UpdateView(DataSeries tuxmkENhMZAHmJEmfrIWkRcuOcGw_0)
	{
		StringBuilder stringBuilder = CreateStringBuilder();
		AppendLine2(stringBuilder, ConcatStrings("Freq :", UnitFormatter.FormatValue(tuxmkENhMZAHmJEmfrIWkRcuOcGw_0.GioAdmJAeFCNAotEhreuklqzFFTk[0].aHObJCevTxesdCNKgZOLKlsmpYtub, 3, 8, bool_0: true, "Hz", bool_1: true)));
		AppendLine2(stringBuilder, " ");
		int hhiuyeoFEzEeEEJXWdcglFRcprrd;
		for (hhiuyeoFEzEeEEJXWdcglFRcprrd = 0; hhiuyeoFEzEeEEJXWdcglFRcprrd < 4; hhiuyeoFEzEeEEJXWdcglFRcprrd++)
		{
			IEnumerator<DataItem> enumerator = tuxmkENhMZAHmJEmfrIWkRcuOcGw_0.GioAdmJAeFCNAotEhreuklqzFFTk.Where((DataItem aaSxhnEtShaKErJkhuzEQsgTyVOe_0) => aaSxhnEtShaKErJkhuzEQsgTyVOe_0.aWOoYqNDDpgZyuVOKhqPhiUvLvOJ == hhiuyeoFEzEeEEJXWdcglFRcprrd).GetEnumerator();
			try
			{
				while (MoveNext2((IEnumerator)enumerator))
				{
					DataItem current = enumerator.Current;
					AppendLine2(stringBuilder, ConcatStrings2(PadRight2(current.ShortCode, 5), ":", UnitFormatter.FormatValue(current.GQoBAKAlGtmXHlVWDfuCMdfPDJgyA, 3, 8, bool_0: true, current.fDrnHoXTAVTDkuBPUnDDbXoVDnOS, bool_1: true)));
				}
			}
			finally
			{
				if (enumerator != null)
				{
					DisposeObject((IDisposable)enumerator);
				}
			}
			AppendLine2(stringBuilder, " ");
		}
		SetText((Control)MaofikGfntnCFvkvZncVKYIDCzTbA, ToString2((object)stringBuilder));
		Refresh2((Control)MaofikGfntnCFvkvZncVKYIDCzTbA);
	}

	protected override void Dispose(bool disposing)
	{
		if (disposing && IFZNpzLrrzrOgYPzIrCsfknISoCu != null)
		{
			DisposeObject((IDisposable)IFZNpzLrrzrOgYPzIrCsfknISoCu);
		}
		base.Dispose(disposing);
	}

	private void InitializeComponent()
	{
		MaofikGfntnCFvkvZncVKYIDCzTbA = CreateLabel();
		SuspendLayout2((Control)this);
		SetAnchor((Control)MaofikGfntnCFvkvZncVKYIDCzTbA, AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right);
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

	internal static StringBuilder CreateStringBuilder()
	{
		return new StringBuilder();
	}

	internal static string ConcatStrings(string string_0, string string_1)
	{
		return string_0 + string_1;
	}

	internal static StringBuilder AppendLine2(StringBuilder stringBuilder_0, string string_0)
	{
		return stringBuilder_0.AppendLine(string_0);
	}

	internal static string PadRight2(string string_0, int int_0)
	{
		return string_0.PadRight(int_0);
	}

	internal static string ConcatStrings2(string string_0, string string_1, string string_2)
	{
		return string_0 + string_1 + string_2;
	}

	internal static bool MoveNext2(IEnumerator ienumerator_0)
	{
		return ienumerator_0.MoveNext();
	}

	internal static void DisposeObject(IDisposable idisposable_0)
	{
		idisposable_0.Dispose();
	}

	internal static string ToString2(object object_0)
	{
		return object_0.ToString();
	}

	internal static void SetText(Control control_0, string string_0)
	{
		control_0.Text = string_0;
	}

	internal static void Refresh2(Control control_0)
	{
		control_0.Refresh();
	}

	internal static Label CreateLabel()
	{
		return new Label();
	}

	internal static void SuspendLayout2(Control control_0)
	{
		control_0.SuspendLayout();
	}

	internal static void SetAnchor(Control control_0, AnchorStyles anchorStyles_0)
	{
		control_0.Anchor = anchorStyles_0;
	}
}
