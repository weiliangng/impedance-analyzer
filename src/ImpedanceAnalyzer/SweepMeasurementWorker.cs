using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Runtime.CompilerServices;
using System.Threading;

public class SweepMeasurementWorker
{
	public enum hSODxIsDeZerEKXyJkQkTUJRBTsT
	{
		Low,
		Medium,
		High
	}

	[Serializable]
	[CompilerGenerated]
	private sealed class dPQgiIUeKJibcBEtAaFAuPNSpHXbb
	{
		public static readonly dPQgiIUeKJibcBEtAaFAuPNSpHXbb _003C_003E9 = new dPQgiIUeKJibcBEtAaFAuPNSpHXbb();

		public static Func<DataItem, bool> _003C_003E9__32_0;

		public static Func<DataItem, bool> _003C_003E9__32_1;

		public static Func<DataItem, bool> _003C_003E9__32_2;

		internal bool IsDutVoltageItem(DataItem aaSxhnEtShaKErJkhuzEQsgTyVOe_0)
		{
			return StringEquals(aaSxhnEtShaKErJkhuzEQsgTyVOe_0.Identity, "DutVoltagePeakPeak");
		}

		internal bool IsImpedanceItem(DataItem aaSxhnEtShaKErJkhuzEQsgTyVOe_0)
		{
			return StringEquals(aaSxhnEtShaKErJkhuzEQsgTyVOe_0.Identity, "Impedance");
		}

		internal bool IsSeriesResistanceItem(DataItem aaSxhnEtShaKErJkhuzEQsgTyVOe_0)
		{
			return StringEquals(aaSxhnEtShaKErJkhuzEQsgTyVOe_0.Identity, "SeriesResistance");
		}

		internal static bool StringEquals(string string_0, string string_1)
		{
			return string_0 == string_1;
		}
	}

	private double poJsSqyBlnAmNZjSPjMdxNvjBMbu;

	private double WOqBBeatTdYMJDkzzybABnwGoQLAb;

	private double pOQkchYjyCkXBByjazBWWDYKskTh;

	private double ukZnTBlpHahDNLHiANLqoqBklWEj = 1.0;

	private int VDtjmxhFDtuEjkOcapHOWHQZthAD;

	private bool GDAboUIpLQptoAZHUKiLZAvNldEoA;

	private bool KGYBftdAKYaYCsEIQWJOZwZAswom;

	private Thread mVeuQeXZyhELTuUGIiitkGNTQUWy;

	private AnalogDiscoveryDevice xrjKLQQuBftEdGWZGIAiDpnOidABA;

	private int WYRjczePiuyJEBRvtQYlgYZsPRqp = 8192;

	private bool oqDSSVIiTWdllYLZzxIXDQLyjvHn;

	private int viQdbVBoSeoOqyoXXpSFTmOmsqRVA;

	private double GdnvEtEOfONOqLojyXDkERJSUQKe = 100.0;

	private bool YGMAVZouByYsGUAaLopNEERMFjLF;

	private bool SyKuNLQMOyIVlkkjjBKJMqbcBZXhA;

	private bool UxvLxBEcAMUmRdrIurlhhRVFXZQF;

	private hSODxIsDeZerEKXyJkQkTUJRBTsT EwChcAbuhbEChiQgwCtgXGIwFmOYA;

	[CompilerGenerated]
	private EventHandler m_xaauuQjgNuCbIlbPcZvnUPTIvHqs;

	[CompilerGenerated]
	private EventHandler<MeasurementCompletedEventArgs> m_ByyRQiygBtVKCVgMkHlZzmKqAbap;

	public bool PAPXSYmUoEsXQrPLFLcQJEljPghg => KGYBftdAKYaYCsEIQWJOZwZAswom;

	private bool MwzePkGqElZFAYMtqZpKptECYXoA
	{
		get
		{
			bool bool_ = false;
			try
			{
				Enter2((object)this, ref bool_);
				return GDAboUIpLQptoAZHUKiLZAvNldEoA;
			}
			finally
			{
				if (bool_)
				{
					Exit2((object)this);
				}
			}
		}
		set
		{
			bool bool_ = false;
			try
			{
				Enter2((object)this, ref bool_);
				GDAboUIpLQptoAZHUKiLZAvNldEoA = value;
			}
			finally
			{
				if (bool_)
				{
					Exit2((object)this);
				}
			}
		}
	}

	public event EventHandler xaauuQjgNuCbIlbPcZvnUPTIvHqs
	{
		[CompilerGenerated]
		add
		{
			EventHandler eventHandler = this.m_xaauuQjgNuCbIlbPcZvnUPTIvHqs;
			EventHandler eventHandler2;
			do
			{
				eventHandler2 = eventHandler;
				EventHandler value2 = (EventHandler)Combine2((Delegate)eventHandler2, (Delegate)value);
				eventHandler = Interlocked.CompareExchange(ref this.m_xaauuQjgNuCbIlbPcZvnUPTIvHqs, value2, eventHandler2);
			}
			while ((object)eventHandler != eventHandler2);
		}
		[CompilerGenerated]
		remove
		{
			EventHandler eventHandler = this.m_xaauuQjgNuCbIlbPcZvnUPTIvHqs;
			EventHandler eventHandler2;
			do
			{
				eventHandler2 = eventHandler;
				EventHandler value2 = (EventHandler)Remove2((Delegate)eventHandler2, (Delegate)value);
				eventHandler = Interlocked.CompareExchange(ref this.m_xaauuQjgNuCbIlbPcZvnUPTIvHqs, value2, eventHandler2);
			}
			while ((object)eventHandler != eventHandler2);
		}
	}

	public event EventHandler<MeasurementCompletedEventArgs> ByyRQiygBtVKCVgMkHlZzmKqAbap
	{
		[CompilerGenerated]
		add
		{
			EventHandler<MeasurementCompletedEventArgs> eventHandler = this.m_ByyRQiygBtVKCVgMkHlZzmKqAbap;
			EventHandler<MeasurementCompletedEventArgs> eventHandler2;
			do
			{
				eventHandler2 = eventHandler;
				EventHandler<MeasurementCompletedEventArgs> value2 = (EventHandler<MeasurementCompletedEventArgs>)Combine2((Delegate)eventHandler2, (Delegate)value);
				eventHandler = Interlocked.CompareExchange(ref this.m_ByyRQiygBtVKCVgMkHlZzmKqAbap, value2, eventHandler2);
			}
			while ((object)eventHandler != eventHandler2);
		}
		[CompilerGenerated]
		remove
		{
			EventHandler<MeasurementCompletedEventArgs> eventHandler = this.m_ByyRQiygBtVKCVgMkHlZzmKqAbap;
			EventHandler<MeasurementCompletedEventArgs> eventHandler2;
			do
			{
				eventHandler2 = eventHandler;
				EventHandler<MeasurementCompletedEventArgs> value2 = (EventHandler<MeasurementCompletedEventArgs>)Remove2((Delegate)eventHandler2, (Delegate)value);
				eventHandler = Interlocked.CompareExchange(ref this.m_ByyRQiygBtVKCVgMkHlZzmKqAbap, value2, eventHandler2);
			}
			while ((object)eventHandler != eventHandler2);
		}
	}

	internal SweepMeasurementWorker(AnalogDiscoveryDevice ghieJIIhPbuwznuKIRfNdfesAcLk_0, double double_0, double double_1, int int_0, double double_2, int int_1, bool bool_0, bool bool_1, bool bool_2, bool bool_3, hSODxIsDeZerEKXyJkQkTUJRBTsT hSODxIsDeZerEKXyJkQkTUJRBTsT_0)
	{
		xrjKLQQuBftEdGWZGIAiDpnOidABA = ghieJIIhPbuwznuKIRfNdfesAcLk_0;
		WOqBBeatTdYMJDkzzybABnwGoQLAb = double_0;
		pOQkchYjyCkXBByjazBWWDYKskTh = double_1;
		VDtjmxhFDtuEjkOcapHOWHQZthAD = int_0;
		ukZnTBlpHahDNLHiANLqoqBklWEj = double_2;
		viQdbVBoSeoOqyoXXpSFTmOmsqRVA = int_1;
		oqDSSVIiTWdllYLZzxIXDQLyjvHn = bool_1;
		SyKuNLQMOyIVlkkjjBKJMqbcBZXhA = bool_0;
		YGMAVZouByYsGUAaLopNEERMFjLF = bool_3;
		UxvLxBEcAMUmRdrIurlhhRVFXZQF = bool_2;
		EwChcAbuhbEChiQgwCtgXGIwFmOYA = hSODxIsDeZerEKXyJkQkTUJRBTsT_0;
		if (UxvLxBEcAMUmRdrIurlhhRVFXZQF)
		{
			ukZnTBlpHahDNLHiANLqoqBklWEj = 2.4;
		}
		else
		{
			ukZnTBlpHahDNLHiANLqoqBklWEj = 1.6;
		}
		SyKuNLQMOyIVlkkjjBKJMqbcBZXhA = true;
	}

	public void StartMeasurement()
	{
		bool bool_ = false;
		try
		{
			Enter2((object)this, ref bool_);
			if (KGYBftdAKYaYCsEIQWJOZwZAswom)
			{
				MwzePkGqElZFAYMtqZpKptECYXoA = true;
			}
		}
		finally
		{
			if (bool_)
			{
				Exit2((object)this);
			}
		}
	}

	public void StopMeasurement()
	{
		bool bool_ = false;
		try
		{
			Enter2((object)this, ref bool_);
			if (KGYBftdAKYaYCsEIQWJOZwZAswom)
			{
				throw CreateException("Measurement already running");
			}
			KGYBftdAKYaYCsEIQWJOZwZAswom = true;
		}
		finally
		{
			if (bool_)
			{
				Exit2((object)this);
			}
		}
		StatusBarHelper.SetStatusText("Preparing for measurement");
		mVeuQeXZyhELTuUGIiitkGNTQUWy = CreateThread((ThreadStart)RunMeasurement);
		SetName(mVeuQeXZyhELTuUGIiitkGNTQUWy, "Measurement Worker");
		SetIsBackground(mVeuQeXZyhELTuUGIiitkGNTQUWy, bool_0: true);
		Start2(mVeuQeXZyhELTuUGIiitkGNTQUWy);
	}

	private void RunMeasurement()
	{
		try
		{
			double num = (Log2(pOQkchYjyCkXBByjazBWWDYKskTh) - Log2(WOqBBeatTdYMJDkzzybABnwGoQLAb)) / ((double)VDtjmxhFDtuEjkOcapHOWHQZthAD - 1.0);
			double wOqBBeatTdYMJDkzzybABnwGoQLAb = WOqBBeatTdYMJDkzzybABnwGoQLAb;
			double num2 = ukZnTBlpHahDNLHiANLqoqBklWEj;
			MwzePkGqElZFAYMtqZpKptECYXoA = false;
			double num3 = xrjKLQQuBftEdGWZGIAiDpnOidABA.ConfigureAnalogOut(0, DwfAnalogOut.hoaTTbbgDOyfwwFECqiPxDhVdcax.Sine, WOqBBeatTdYMJDkzzybABnwGoQLAb, ukZnTBlpHahDNLHiANLqoqBklWEj, 0.0);
			xrjKLQQuBftEdGWZGIAiDpnOidABA.ConfigureAnalogIn(-1, 5.0, 0.0, 100000.0, WYRjczePiuyJEBRvtQYlgYZsPRqp, 0, 0.0);
			xrjKLQQuBftEdGWZGIAiDpnOidABA.SetAnalogInRange(-1, 5.0);
			do
			{
				for (int i = 0; (i < VDtjmxhFDtuEjkOcapHOWHQZthAD) & !MwzePkGqElZFAYMtqZpKptECYXoA; i++)
				{
					bool flag = false;
					DataSeries tuxmkENhMZAHmJEmfrIWkRcuOcGw2 = null;
					bool flag2 = false;
					while (!flag)
					{
						flag = true;
						xrjKLQQuBftEdGWZGIAiDpnOidABA.SetRelay(SyKuNLQMOyIVlkkjjBKJMqbcBZXhA);
						if (!AppSettings.Main.UseActivePlugIn)
						{
							poJsSqyBlnAmNZjSPjMdxNvjBMbu = AppSettings.Main.PassiveShunt;
						}
						else
						{
							xrjKLQQuBftEdGWZGIAiDpnOidABA.SetCalibrationGain(viQdbVBoSeoOqyoXXpSFTmOmsqRVA + 1);
							poJsSqyBlnAmNZjSPjMdxNvjBMbu = MeasurementEngine.GetCalibrationGain(viQdbVBoSeoOqyoXXpSFTmOmsqRVA);
						}
						wOqBBeatTdYMJDkzzybABnwGoQLAb = Exp2(Log2(WOqBBeatTdYMJDkzzybABnwGoQLAb) + num * (double)i);
						num3 = xrjKLQQuBftEdGWZGIAiDpnOidABA.UpdateAnalogOut(0, num2, wOqBBeatTdYMJDkzzybABnwGoQLAb);
						double double_ = GetMaxSampleRate(num3, EwChcAbuhbEChiQgwCtgXGIwFmOYA);
						double num4 = xrjKLQQuBftEdGWZGIAiDpnOidABA.ConfigureAnalogInFrequency(double_, WYRjczePiuyJEBRvtQYlgYZsPRqp, 0.0);
						StatusBarHelper.SetStatusText(ConcatStrings("Freq: ", UnitFormatter.FormatValue(num3, 3, 0, bool_0: true, "Hz", bool_1: true), ", Shunt: ", UnitFormatter.FormatValue(poJsSqyBlnAmNZjSPjMdxNvjBMbu, 3, 0, bool_0: true, "\u03a9", bool_1: true)));
						List<double[]> list = AcquireAveragedSamples(num3, num4);
						tuxmkENhMZAHmJEmfrIWkRcuOcGw2 = ComputeSeriesFromSamples(list[0], list[1], num4, num3);
						double gQoBAKAlGtmXHlVWDfuCMdfPDJgyA = tuxmkENhMZAHmJEmfrIWkRcuOcGw2.GioAdmJAeFCNAotEhreuklqzFFTk.First((DataItem aaSxhnEtShaKErJkhuzEQsgTyVOe_0) => dPQgiIUeKJibcBEtAaFAuPNSpHXbb.StringEquals(aaSxhnEtShaKErJkhuzEQsgTyVOe_0.Identity, "DutVoltagePeakPeak")).GQoBAKAlGtmXHlVWDfuCMdfPDJgyA;
						gQoBAKAlGtmXHlVWDfuCMdfPDJgyA *= AppInfo.Gain / 2.0;
						double num5 = num2;
						double num6 = ukZnTBlpHahDNLHiANLqoqBklWEj;
						if (gQoBAKAlGtmXHlVWDfuCMdfPDJgyA < num6 * 0.99)
						{
							num5 = ((!(gQoBAKAlGtmXHlVWDfuCMdfPDJgyA >= num6 * 0.75)) ? (num5 * 1.25) : (num5 * 1.05));
						}
						else if (gQoBAKAlGtmXHlVWDfuCMdfPDJgyA > num6)
						{
							num5 = ((!(gQoBAKAlGtmXHlVWDfuCMdfPDJgyA <= num6 * 1.5)) ? (num5 * 0.66) : (num5 * 0.95));
						}
						if (num5 <= 1.6)
						{
							if (num5 < 0.1)
							{
								num5 = 0.1;
							}
						}
						else
						{
							num5 = 1.6;
						}
						if (num5 != num2)
						{
							num2 = num5;
							if (gQoBAKAlGtmXHlVWDfuCMdfPDJgyA > num6 || gQoBAKAlGtmXHlVWDfuCMdfPDJgyA < num6 * 0.5)
							{
								StatusBarHelper.SetStatusText("Adjusting amplitude");
								flag = false;
							}
						}
						if (UxvLxBEcAMUmRdrIurlhhRVFXZQF || !AppSettings.Main.UseActivePlugIn)
						{
							continue;
						}
						int num7 = 2;
						double gQoBAKAlGtmXHlVWDfuCMdfPDJgyA2 = tuxmkENhMZAHmJEmfrIWkRcuOcGw2.GioAdmJAeFCNAotEhreuklqzFFTk.First((DataItem aaSxhnEtShaKErJkhuzEQsgTyVOe_0) => dPQgiIUeKJibcBEtAaFAuPNSpHXbb.StringEquals(aaSxhnEtShaKErJkhuzEQsgTyVOe_0.Identity, "Impedance")).GQoBAKAlGtmXHlVWDfuCMdfPDJgyA;
						_ = tuxmkENhMZAHmJEmfrIWkRcuOcGw2.GioAdmJAeFCNAotEhreuklqzFFTk.First((DataItem aaSxhnEtShaKErJkhuzEQsgTyVOe_0) => dPQgiIUeKJibcBEtAaFAuPNSpHXbb.StringEquals(aaSxhnEtShaKErJkhuzEQsgTyVOe_0.Identity, "SeriesResistance")).GQoBAKAlGtmXHlVWDfuCMdfPDJgyA;
						GdnvEtEOfONOqLojyXDkERJSUQKe = gQoBAKAlGtmXHlVWDfuCMdfPDJgyA2;
						if (gQoBAKAlGtmXHlVWDfuCMdfPDJgyA2 >= AppSettings.Main.Shunt1Limit)
						{
							if (gQoBAKAlGtmXHlVWDfuCMdfPDJgyA2 < AppSettings.Main.Shunt2Limit)
							{
								num7 = 1;
							}
						}
						else
						{
							num7 = 0;
						}
						if (viQdbVBoSeoOqyoXXpSFTmOmsqRVA != num7 && !flag2)
						{
							viQdbVBoSeoOqyoXXpSFTmOmsqRVA = num7;
							flag = false;
							flag2 = true;
						}
					}
					if (this.m_ByyRQiygBtVKCVgMkHlZzmKqAbap != null)
					{
						this.m_ByyRQiygBtVKCVgMkHlZzmKqAbap(this, new MeasurementCompletedEventArgs(tuxmkENhMZAHmJEmfrIWkRcuOcGw2));
					}
				}
			}
			while (!MwzePkGqElZFAYMtqZpKptECYXoA & YGMAVZouByYsGUAaLopNEERMFjLF);
			xrjKLQQuBftEdGWZGIAiDpnOidABA.DisableAnalogOut(-1);
		}
		catch (Exception)
		{
			MwzePkGqElZFAYMtqZpKptECYXoA = true;
		}
		if (this.m_xaauuQjgNuCbIlbPcZvnUPTIvHqs != null)
		{
			this.m_xaauuQjgNuCbIlbPcZvnUPTIvHqs(this, EventArgs.Empty);
		}
		if (MwzePkGqElZFAYMtqZpKptECYXoA)
		{
			StatusBarHelper.SetStatusText("Measurement Aborted");
		}
		else
		{
			StatusBarHelper.SetStatusText("Measurement Complete");
		}
		KGYBftdAKYaYCsEIQWJOZwZAswom = false;
	}

	private List<double[]> AcquireAveragedSamples(double double_0, double double_1)
	{
		List<double[]> list = xrjKLQQuBftEdGWZGIAiDpnOidABA.ReadAnalogInSamples(WYRjczePiuyJEBRvtQYlgYZsPRqp, 2);
		double[] array = new double[WYRjczePiuyJEBRvtQYlgYZsPRqp];
		Max2((IEnumerable<double>)list[1]);
		Min2((IEnumerable<double>)list[1]);
		double num = 1.0;
		if (num > 1.0)
		{
			List<List<double[]>> list2 = new List<List<double[]>>();
			list2.Add(list);
			for (int i = 1; (double)i < num; i++)
			{
				xrjKLQQuBftEdGWZGIAiDpnOidABA.ConfigureAnalogInFrequency(double_1, WYRjczePiuyJEBRvtQYlgYZsPRqp, 0.0);
				Sleep2(20);
				list2.Add(xrjKLQQuBftEdGWZGIAiDpnOidABA.ReadAnalogInSamples(WYRjczePiuyJEBRvtQYlgYZsPRqp, 2));
				Sleep2(20);
			}
			for (int j = 0; (double)j < num; j++)
			{
				for (int k = 0; k < WYRjczePiuyJEBRvtQYlgYZsPRqp; k++)
				{
					array[k] += list2[j][1][k];
				}
			}
			for (int l = 0; l < WYRjczePiuyJEBRvtQYlgYZsPRqp; l++)
			{
				array[l] /= num;
			}
		}
		else
		{
			array = list[1];
		}
		return new List<double[]>
		{
			list[0],
			array
		};
	}

	private double GetMaxSampleRate(double double_0, hSODxIsDeZerEKXyJkQkTUJRBTsT hSODxIsDeZerEKXyJkQkTUJRBTsT_0)
	{
		double num = hSODxIsDeZerEKXyJkQkTUJRBTsT_0 switch
		{
			hSODxIsDeZerEKXyJkQkTUJRBTsT.High => 16.0, 
			hSODxIsDeZerEKXyJkQkTUJRBTsT.Medium => 32.0, 
			_ => 64.0, 
		};
		if (double_0 < 10.0)
		{
			switch (hSODxIsDeZerEKXyJkQkTUJRBTsT_0)
			{
			case hSODxIsDeZerEKXyJkQkTUJRBTsT.Low:
				num = 16.0;
				break;
			case hSODxIsDeZerEKXyJkQkTUJRBTsT.Medium:
				num = 8.0;
				break;
			case hSODxIsDeZerEKXyJkQkTUJRBTsT.High:
				num = 2.0;
				break;
			}
		}
		else if (double_0 >= 100.0)
		{
			if (double_0 < 1000.0)
			{
				switch (hSODxIsDeZerEKXyJkQkTUJRBTsT_0)
				{
				case hSODxIsDeZerEKXyJkQkTUJRBTsT.Low:
					num = 64.0;
					break;
				case hSODxIsDeZerEKXyJkQkTUJRBTsT.Medium:
					num = 32.0;
					break;
				case hSODxIsDeZerEKXyJkQkTUJRBTsT.High:
					num = 8.0;
					break;
				}
			}
		}
		else
		{
			switch (hSODxIsDeZerEKXyJkQkTUJRBTsT_0)
			{
			case hSODxIsDeZerEKXyJkQkTUJRBTsT.Low:
				num = 32.0;
				break;
			case hSODxIsDeZerEKXyJkQkTUJRBTsT.Medium:
				num = 16.0;
				break;
			case hSODxIsDeZerEKXyJkQkTUJRBTsT.High:
				num = 4.0;
				break;
			}
		}
		double num2;
		for (num2 = (double)WYRjczePiuyJEBRvtQYlgYZsPRqp * double_0 / num; num2 > 100000000.0; num2 = (double)WYRjczePiuyJEBRvtQYlgYZsPRqp * double_0 / num)
		{
			num += 2.0;
		}
		return num2;
	}

	private DataSeries ComputeSeriesFromSamples(double[] double_0, double[] double_1, double double_2, double double_3)
	{
		int num = 3;
		int num2 = double_0.Length;
		double[,] array = new double[3, 3];
		double[,] array2 = new double[3, 3];
		double[] array3 = new double[3];
		double[] array4 = new double[3];
		double[] array5 = new double[3];
		DataSeries tuxmkENhMZAHmJEmfrIWkRcuOcGw2 = new DataSeries();
		for (int i = 0; i < num2; i++)
		{
			double double_4 = (double)(i * 2) * Math.PI * double_3 / double_2;
			array5[0] = Cos2(double_4);
			array5[1] = Sin2(double_4);
			array5[2] = 1.0;
			for (int j = 0; j < num; j++)
			{
				for (int k = 0; k < num; k++)
				{
					array[j, k] += array5[j] * array5[k];
					array2[j, k] += array5[j] * array5[k];
				}
				array3[j] += array5[j] * double_0[i];
				array4[j] += array5[j] * double_1[i];
			}
		}
		SolveLinearSystem(array, array3, num);
		SolveLinearSystem(array2, array4, num);
		double num3 = array3[0];
		double num4 = 0.0 - array3[1];
		double num5 = array4[0];
		double num6 = 0.0 - array4[1];
		Complex complex = new Complex(num5, num6);
		Complex complex2 = new Complex(num3, num4);
		if (UxvLxBEcAMUmRdrIurlhhRVFXZQF || !AppSettings.Main.UsePhaseCompensation)
		{
			complex /= (Complex)AppInfo.Gain;
		}
		else
		{
			complex = Complex.FromPolarCoordinates(complex.Magnitude / AppInfo.Gain, complex.Phase - MeasurementEngine.GetPhaseCompensation(double_3, viQdbVBoSeoOqyoXXpSFTmOmsqRVA, GdnvEtEOfONOqLojyXDkERJSUQKe));
		}
		double magnitude = complex2.Magnitude;
		double magnitude2 = complex.Magnitude;
		_ = AppInfo.Gain;
		magnitude = Math.Max(1E-06, magnitude);
		double double_5 = magnitude * (1.0 / Math.Sqrt(2.0));
		double double_6 = magnitude2 * (1.0 / Math.Sqrt(2.0));
		Complex complex3 = complex2 - complex;
		Complex complex4 = complex;
		double num7 = poJsSqyBlnAmNZjSPjMdxNvjBMbu;
		Complex complex5 = complex3 / num7;
		Complex complex6 = complex4 / complex5;
		Complex value = complex6;
		if (oqDSSVIiTWdllYLZzxIXDQLyjvHn)
		{
			complex6 = MeasurementEngine.ApplyCalibration(double_3, complex6, viQdbVBoSeoOqyoXXpSFTmOmsqRVA, SyKuNLQMOyIVlkkjjBKJMqbcBZXhA);
		}
		double num8 = Math.PI * 2.0 * double_3;
		Complex complex7 = 1 / complex6;
		double double_7 = Math.Abs(complex6.Real);
		double double_8 = Math.Abs(complex6.Imaginary);
		double double_9 = complex6.Imaginary / num8;
		double double_10 = -1.0 / (complex6.Imaginary * num8);
		double double_11 = Math.Abs(complex6.Real / complex6.Imaginary);
		double real = complex7.Real;
		double imaginary = complex7.Imaginary;
		double double_12 = 1.0 / real;
		double double_13 = -1.0 / (num8 * imaginary);
		double double_14 = imaginary / num8;
		double double_15 = Complex.Abs(complex6);
		double num9 = Complex.Abs(complex5);
		double double_16 = complex6.Imaginary / complex6.Real;
		double num10 = Math.Atan2(complex6.Imaginary, complex6.Real) * 180.0 / Math.PI;
		if (num10 >= -180.0)
		{
			if (num10 > 180.0)
			{
				num10 -= 360.0;
			}
		}
		else
		{
			num10 += 360.0;
		}
		tuxmkENhMZAHmJEmfrIWkRcuOcGw2.aHObJCevTxesdCNKgZOLKlsmpYtub = double_3;
		tuxmkENhMZAHmJEmfrIWkRcuOcGw2.GioAdmJAeFCNAotEhreuklqzFFTk.Add(new DataItem(double_3, Complex.Abs(value), "ImpedanceNoCal", "\u03a9", "|Z|", -1));
		tuxmkENhMZAHmJEmfrIWkRcuOcGw2.GioAdmJAeFCNAotEhreuklqzFFTk.Add(new DataItem(double_3, double_3, "Frequency", "Hz", "Freq", 0));
		tuxmkENhMZAHmJEmfrIWkRcuOcGw2.GioAdmJAeFCNAotEhreuklqzFFTk.Add(new DataItem(double_3, double_15, "Impedance", "\u03a9", "|Z|", 0));
		tuxmkENhMZAHmJEmfrIWkRcuOcGw2.GioAdmJAeFCNAotEhreuklqzFFTk.Add(new DataItem(double_3, num10, "Phase", "\u00b0", "Phase", 0));
		tuxmkENhMZAHmJEmfrIWkRcuOcGw2.GioAdmJAeFCNAotEhreuklqzFFTk.Add(new DataItem(double_3, double_7, "SeriesResistance", "\u03a9", "Rs", 1));
		tuxmkENhMZAHmJEmfrIWkRcuOcGw2.GioAdmJAeFCNAotEhreuklqzFFTk.Add(new DataItem(double_3, double_8, "SeriesReactance", "\u03a9", "Xs", 1));
		tuxmkENhMZAHmJEmfrIWkRcuOcGw2.GioAdmJAeFCNAotEhreuklqzFFTk.Add(new DataItem(double_3, double_9, "SeriesInductance", "H", "Ls", 1));
		tuxmkENhMZAHmJEmfrIWkRcuOcGw2.GioAdmJAeFCNAotEhreuklqzFFTk.Add(new DataItem(double_3, double_10, "SeriesCapacitance", "F", "Cs", 1));
		tuxmkENhMZAHmJEmfrIWkRcuOcGw2.GioAdmJAeFCNAotEhreuklqzFFTk.Add(new DataItem(double_3, double_16, "QSeriesInductance", string.Empty, "Q", 1));
		tuxmkENhMZAHmJEmfrIWkRcuOcGw2.GioAdmJAeFCNAotEhreuklqzFFTk.Add(new DataItem(double_3, double_11, "DissipationFactor", string.Empty, "D", 1));
		tuxmkENhMZAHmJEmfrIWkRcuOcGw2.GioAdmJAeFCNAotEhreuklqzFFTk.Add(new DataItem(double_3, double_12, "ParallelResistance", "\u03a9", "Rp", 2));
		tuxmkENhMZAHmJEmfrIWkRcuOcGw2.GioAdmJAeFCNAotEhreuklqzFFTk.Add(new DataItem(double_3, real, "ParallelConductance", "S", "Gp", 2));
		tuxmkENhMZAHmJEmfrIWkRcuOcGw2.GioAdmJAeFCNAotEhreuklqzFFTk.Add(new DataItem(double_3, imaginary, "ParallelSusceptance", "S", "Bp", 2));
		tuxmkENhMZAHmJEmfrIWkRcuOcGw2.GioAdmJAeFCNAotEhreuklqzFFTk.Add(new DataItem(double_3, double_13, "ParallelInductance", "H", "Lp", 2));
		tuxmkENhMZAHmJEmfrIWkRcuOcGw2.GioAdmJAeFCNAotEhreuklqzFFTk.Add(new DataItem(double_3, double_14, "ParallelCapacitance", "F", "Cp", 2));
		tuxmkENhMZAHmJEmfrIWkRcuOcGw2.GioAdmJAeFCNAotEhreuklqzFFTk.Add(new DataItem(double_3, magnitude * 2.0, "RefVoltagePeakPeak", "Vpp", "Ref", 3));
		tuxmkENhMZAHmJEmfrIWkRcuOcGw2.GioAdmJAeFCNAotEhreuklqzFFTk.Add(new DataItem(double_3, magnitude2 * 2.0, "DutVoltagePeakPeak", "Vpp", "Dut", 3));
		tuxmkENhMZAHmJEmfrIWkRcuOcGw2.GioAdmJAeFCNAotEhreuklqzFFTk.Add(new DataItem(double_3, num9 * 2.0, "CurrentPeakPeak", "App", "I", 3));
		tuxmkENhMZAHmJEmfrIWkRcuOcGw2.GioAdmJAeFCNAotEhreuklqzFFTk.Add(new DataItem(double_3, num7, "Shunt", "\u03a9", "Shunt", 3));
		tuxmkENhMZAHmJEmfrIWkRcuOcGw2.GioAdmJAeFCNAotEhreuklqzFFTk.Add(new DataItem(double_3, complex6.Real, "ImpedanceReal", string.Empty, "Zreal", 4));
		tuxmkENhMZAHmJEmfrIWkRcuOcGw2.GioAdmJAeFCNAotEhreuklqzFFTk.Add(new DataItem(double_3, complex6.Imaginary, "ImpedanceImaginary", string.Empty, "Z imag", 4));
		tuxmkENhMZAHmJEmfrIWkRcuOcGw2.GioAdmJAeFCNAotEhreuklqzFFTk.Add(new DataItem(double_3, double_5, "RefVoltageRms", "Vrms", "Ref", 3));
		tuxmkENhMZAHmJEmfrIWkRcuOcGw2.GioAdmJAeFCNAotEhreuklqzFFTk.Add(new DataItem(double_3, double_6, "DutVoltageRms", "Vrms", "Dut", 3));
		tuxmkENhMZAHmJEmfrIWkRcuOcGw2.GioAdmJAeFCNAotEhreuklqzFFTk.Add(new DataItem(double_3, num3, "RefReal", string.Empty, "RefReal", 4));
		tuxmkENhMZAHmJEmfrIWkRcuOcGw2.GioAdmJAeFCNAotEhreuklqzFFTk.Add(new DataItem(double_3, num4, "RefImaginary", string.Empty, "RefImag", 4));
		tuxmkENhMZAHmJEmfrIWkRcuOcGw2.GioAdmJAeFCNAotEhreuklqzFFTk.Add(new DataItem(double_3, num5, "dutReal", string.Empty, "DutReal", 4));
		tuxmkENhMZAHmJEmfrIWkRcuOcGw2.GioAdmJAeFCNAotEhreuklqzFFTk.Add(new DataItem(double_3, num6, "dutImaginary", string.Empty, "DutImag", 4));
		return tuxmkENhMZAHmJEmfrIWkRcuOcGw2;
	}

	private void SolveLinearSystem(double[,] double_0, double[] double_1, int int_0)
	{
		for (int i = 0; i < int_0; i++)
		{
			double num = 0.0;
			int num2 = i;
			for (int j = i; j < int_0; j++)
			{
				if (Abs2(double_0[j, i]) > num)
				{
					num = Abs2(double_0[j, i]);
					num2 = j;
				}
			}
			double num3;
			for (int k = i; k < int_0; k++)
			{
				num3 = double_0[i, k];
				double_0[i, k] = double_0[num2, k];
				double_0[num2, k] = num3;
			}
			num3 = double_1[i];
			double_1[i] = double_1[num2];
			double_1[num2] = num3;
			double num4 = 1.0 / double_0[i, i];
			for (int l = 0; l < int_0; l++)
			{
				double_0[i, l] *= num4;
			}
			double_1[i] *= num4;
			for (int m = 0; m < int_0; m++)
			{
				if (m != i)
				{
					num4 = double_0[m, i];
					for (int n = 0; n < int_0; n++)
					{
						double_0[m, n] -= num4 * double_0[i, n];
					}
					double_1[m] -= num4 * double_1[i];
				}
			}
		}
	}

	internal static Delegate Combine2(Delegate delegate_0, Delegate delegate_1)
	{
		return Delegate.Combine(delegate_0, delegate_1);
	}

	internal static Delegate Remove2(Delegate delegate_0, Delegate delegate_1)
	{
		return Delegate.Remove(delegate_0, delegate_1);
	}

	internal static void Enter2(object object_0, ref bool bool_0)
	{
		Monitor.Enter(object_0, ref bool_0);
	}

	internal static void Exit2(object object_0)
	{
		Monitor.Exit(object_0);
	}

	internal static Exception CreateException(string string_0)
	{
		return new Exception(string_0);
	}

	internal static Thread CreateThread(ThreadStart threadStart_0)
	{
		return new Thread(threadStart_0);
	}

	internal static void SetName(Thread thread_0, string string_0)
	{
		thread_0.Name = string_0;
	}

	internal static void SetIsBackground(Thread thread_0, bool bool_0)
	{
		thread_0.IsBackground = bool_0;
	}

	internal static void Start2(Thread thread_0)
	{
		thread_0.Start();
	}

	internal static double Log2(double double_0)
	{
		return Math.Log(double_0);
	}

	internal static double Exp2(double double_0)
	{
		return Math.Exp(double_0);
	}

	internal static string ConcatStrings(string string_0, string string_1, string string_2, string string_3)
	{
		return string_0 + string_1 + string_2 + string_3;
	}

	internal static double Max2(IEnumerable<double> ienumerable_0)
	{
		return ienumerable_0.Max();
	}

	internal static double Min2(IEnumerable<double> ienumerable_0)
	{
		return ienumerable_0.Min();
	}

	internal static void Sleep2(int int_0)
	{
		Thread.Sleep(int_0);
	}

	internal static double Cos2(double double_0)
	{
		return Math.Cos(double_0);
	}

	internal static double Sin2(double double_0)
	{
		return Math.Sin(double_0);
	}

	internal static double Abs2(double double_0)
	{
		return Math.Abs(double_0);
	}
}
