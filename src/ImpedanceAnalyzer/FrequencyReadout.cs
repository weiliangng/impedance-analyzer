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
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendLine(("Freq :" + UnitFormatter.FormatValue(tuxmkENhMZAHmJEmfrIWkRcuOcGw_0.GioAdmJAeFCNAotEhreuklqzFFTk[0].aHObJCevTxesdCNKgZOLKlsmpYtub, 3, 8, bool_0: true, "Hz", bool_1: true)));
		stringBuilder.AppendLine(" ");
		int hhiuyeoFEzEeEEJXWdcglFRcprrd;
		for (hhiuyeoFEzEeEEJXWdcglFRcprrd = 0; hhiuyeoFEzEeEEJXWdcglFRcprrd < 4; hhiuyeoFEzEeEEJXWdcglFRcprrd++)
		{
			IEnumerator<DataItem> enumerator = tuxmkENhMZAHmJEmfrIWkRcuOcGw_0.GioAdmJAeFCNAotEhreuklqzFFTk.Where((DataItem aaSxhnEtShaKErJkhuzEQsgTyVOe_0) => aaSxhnEtShaKErJkhuzEQsgTyVOe_0.aWOoYqNDDpgZyuVOKhqPhiUvLvOJ == hhiuyeoFEzEeEEJXWdcglFRcprrd).GetEnumerator();
			try
			{
				while (((IEnumerator)enumerator).MoveNext())
				{
					DataItem current = enumerator.Current;
					stringBuilder.AppendLine((current.ShortCode.PadRight(5) + ":" + UnitFormatter.FormatValue(current.GQoBAKAlGtmXHlVWDfuCMdfPDJgyA, 3, 8, bool_0: true, current.fDrnHoXTAVTDkuBPUnDDbXoVDnOS, bool_1: true)));
				}
			}
			finally
			{
				if (enumerator != null)
				{
					((IDisposable)enumerator).Dispose();
				}
			}
			stringBuilder.AppendLine(" ");
		}
		((Control)MaofikGfntnCFvkvZncVKYIDCzTbA).Text = ((object)stringBuilder).ToString();
		((Control)MaofikGfntnCFvkvZncVKYIDCzTbA).Refresh();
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
		MaofikGfntnCFvkvZncVKYIDCzTbA = new Label();
		((Control)this).SuspendLayout();
		((Control)MaofikGfntnCFvkvZncVKYIDCzTbA).Anchor = (AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right);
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
}
