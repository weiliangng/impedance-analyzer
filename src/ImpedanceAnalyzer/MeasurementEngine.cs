using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Numerics;
using System.Runtime.CompilerServices;
using System.Runtime.Serialization.Formatters.Binary;

public static class MeasurementEngine
{
	public enum RiOsnXEDLBcYZXjXGZyRHJHfuLGd
	{
		None,
		OpenShort,
		OpenShortRef
	}

	public enum IBGMxvEZvtkwsKIWsqIJvhyohtbx
	{
		None,
		Open,
		Short,
		Ref
	}

	[Serializable]
	[CompilerGenerated]
	private sealed class GNUiiVgnZCgxVzaoNhjhOzQjAmFm
	{
		public static readonly GNUiiVgnZCgxVzaoNhjhOzQjAmFm _003C_003E9 = new GNUiiVgnZCgxVzaoNhjhOzQjAmFm();

		public static Func<DataItem, bool> _003C_003E9__15_6;

		public static Func<DataSeries, IEnumerable<DataItem>> _003C_003E9__15_0;

		public static Func<DataItem, double> _003C_003E9__15_1;

		public static Func<DataItem, bool> _003C_003E9__15_7;

		public static Func<DataSeries, IEnumerable<DataItem>> _003C_003E9__15_2;

		public static Func<DataItem, double> _003C_003E9__15_3;

		public static Func<DataItem, bool> _003C_003E9__15_8;

		public static Func<DataSeries, IEnumerable<DataItem>> _003C_003E9__15_4;

		public static Func<DataItem, double> _003C_003E9__15_5;

		internal IEnumerable<DataItem> GetCalibrationImpedanceItems(DataSeries tuxmkENhMZAHmJEmfrIWkRcuOcGw_0)
		{
			return tuxmkENhMZAHmJEmfrIWkRcuOcGw_0.GioAdmJAeFCNAotEhreuklqzFFTk.Where((DataItem aaSxhnEtShaKErJkhuzEQsgTyVOe_0) => StringEquals(aaSxhnEtShaKErJkhuzEQsgTyVOe_0.Identity, "ImpedanceReal"));
		}

		internal bool IsCalibrationImpedanceReal(DataItem aaSxhnEtShaKErJkhuzEQsgTyVOe_0)
		{
			return StringEquals(aaSxhnEtShaKErJkhuzEQsgTyVOe_0.Identity, "ImpedanceReal");
		}

		internal double GetItemFrequency(DataItem aaSxhnEtShaKErJkhuzEQsgTyVOe_0)
		{
			return aaSxhnEtShaKErJkhuzEQsgTyVOe_0.aHObJCevTxesdCNKgZOLKlsmpYtub;
		}

		internal IEnumerable<DataItem> GetCalibrationImpedanceRealItems(DataSeries tuxmkENhMZAHmJEmfrIWkRcuOcGw_0)
		{
			return tuxmkENhMZAHmJEmfrIWkRcuOcGw_0.GioAdmJAeFCNAotEhreuklqzFFTk.Where((DataItem aaSxhnEtShaKErJkhuzEQsgTyVOe_0) => StringEquals(aaSxhnEtShaKErJkhuzEQsgTyVOe_0.Identity, "ImpedanceReal"));
		}

		internal bool IsCalibrationImpedanceReal2(DataItem aaSxhnEtShaKErJkhuzEQsgTyVOe_0)
		{
			return StringEquals(aaSxhnEtShaKErJkhuzEQsgTyVOe_0.Identity, "ImpedanceReal");
		}

		internal double GetCalibrationRealValue(DataItem aaSxhnEtShaKErJkhuzEQsgTyVOe_0)
		{
			return aaSxhnEtShaKErJkhuzEQsgTyVOe_0.GQoBAKAlGtmXHlVWDfuCMdfPDJgyA;
		}

		internal IEnumerable<DataItem> GetCalibrationImpedanceImaginaryItems(DataSeries tuxmkENhMZAHmJEmfrIWkRcuOcGw_0)
		{
			return tuxmkENhMZAHmJEmfrIWkRcuOcGw_0.GioAdmJAeFCNAotEhreuklqzFFTk.Where((DataItem aaSxhnEtShaKErJkhuzEQsgTyVOe_0) => StringEquals(aaSxhnEtShaKErJkhuzEQsgTyVOe_0.Identity, "ImpedanceImaginary"));
		}

		internal bool IsCalibrationImpedanceImaginary(DataItem aaSxhnEtShaKErJkhuzEQsgTyVOe_0)
		{
			return StringEquals(aaSxhnEtShaKErJkhuzEQsgTyVOe_0.Identity, "ImpedanceImaginary");
		}

		internal double GetCalibrationImaginaryValue(DataItem aaSxhnEtShaKErJkhuzEQsgTyVOe_0)
		{
			return aaSxhnEtShaKErJkhuzEQsgTyVOe_0.GQoBAKAlGtmXHlVWDfuCMdfPDJgyA;
		}

		internal static bool StringEquals(string string_0, string string_1)
		{
			return string_0 == string_1;
		}
	}

	internal static CalibrationData kFftajmniBgLaDhEgBFOTluhgpRfb;

	internal static double[] jDpsdMawTWOgDxPZbHJkxuaBbwtE;

	internal static double[] fgwIxyhWTrJnaRjuakMRGvOPrSwv;

	public static double LjYVqdeXFNqfHJTCLttjdBqHRCeT
	{
		get
		{
			return kFftajmniBgLaDhEgBFOTluhgpRfb.LjYVqdeXFNqfHJTCLttjdBqHRCeT;
		}
		set
		{
			kFftajmniBgLaDhEgBFOTluhgpRfb.LjYVqdeXFNqfHJTCLttjdBqHRCeT = value;
		}
	}

	static MeasurementEngine()
	{
		jDpsdMawTWOgDxPZbHJkxuaBbwtE = new double[4] { 0.0, 1.0, 3.5, 100.0 };
		fgwIxyhWTrJnaRjuakMRGvOPrSwv = new double[4] { 0.0, 0.2, 0.4, 0.5 };
		kFftajmniBgLaDhEgBFOTluhgpRfb = CalibrationData.LoadCalibrationFiles();
	}

	public static double GetCalibrationGain(int int_0)
	{
		return kFftajmniBgLaDhEgBFOTluhgpRfb.gGrsxeUtjgcURfuFgwyFdeHpyrii[int_0];
	}

	public static void SetCalibrationGain(int int_0, double double_0)
	{
		kFftajmniBgLaDhEgBFOTluhgpRfb.gGrsxeUtjgcURfuFgwyFdeHpyrii[int_0] = double_0;
	}

	public static void LoadCalibration()
	{
		kFftajmniBgLaDhEgBFOTluhgpRfb.DeleteCalibrationFiles();
	}

	internal static List<Complex> SmoothImpedancePass(List<Complex> list_0, int int_0)
	{
		List<Complex> list = new List<Complex>();
		for (int i = 0; i < list_0.Count; i++)
		{
			if (kFftajmniBgLaDhEgBFOTluhgpRfb.aHObJCevTxesdCNKgZOLKlsmpYtub[i] < (double)int_0)
			{
				Complex complex = ((i > 0) ? list_0[i - 1] : list_0[i]);
				Complex complex2 = ((i < list_0.Count - 1) ? list_0[i + 1] : list_0[i]);
				list.Add((complex + list_0[i] + complex2) / 3.0);
			}
			else
			{
				list.Add(list_0[i]);
			}
		}
		return list;
	}

	internal static List<Complex> SmoothImpedanceFourPasses(List<Complex> list_0)
	{
		return SmoothImpedancePass(SmoothImpedancePass(SmoothImpedancePass(SmoothImpedancePass(list_0, 10), 100), 10000), 500000);
	}

	internal static List<Complex> SmoothImpedanceEightPasses(List<Complex> list_0)
	{
		return SmoothImpedanceFourPasses(SmoothImpedanceFourPasses(list_0));
	}

	internal static List<Complex> SmoothImpedanceSixteenPasses(List<Complex> list_0)
	{
		return SmoothImpedanceEightPasses(SmoothImpedanceEightPasses(list_0));
	}

	public static void SaveCalibration()
	{
		kFftajmniBgLaDhEgBFOTluhgpRfb.SaveCalibrationFiles();
	}

	public static void BuildCalibrationData(List<DataSeries> list_0, IBGMxvEZvtkwsKIWsqIJvhyohtbx ibgmxvEZvtkwsKIWsqIJvhyohtbx_0, int int_0)
	{
		kFftajmniBgLaDhEgBFOTluhgpRfb.aHObJCevTxesdCNKgZOLKlsmpYtub = (from aaSxhnEtShaKErJkhuzEQsgTyVOe_0 in list_0.SelectMany((DataSeries tuxmkENhMZAHmJEmfrIWkRcuOcGw_0) => tuxmkENhMZAHmJEmfrIWkRcuOcGw_0.GioAdmJAeFCNAotEhreuklqzFFTk.Where((DataItem aaSxhnEtShaKErJkhuzEQsgTyVOe_0) => GNUiiVgnZCgxVzaoNhjhOzQjAmFm.StringEquals(aaSxhnEtShaKErJkhuzEQsgTyVOe_0.Identity, "ImpedanceReal")))
			select aaSxhnEtShaKErJkhuzEQsgTyVOe_0.aHObJCevTxesdCNKgZOLKlsmpYtub).ToArray();
		double[] array = (from aaSxhnEtShaKErJkhuzEQsgTyVOe_0 in list_0.SelectMany((DataSeries tuxmkENhMZAHmJEmfrIWkRcuOcGw_0) => tuxmkENhMZAHmJEmfrIWkRcuOcGw_0.GioAdmJAeFCNAotEhreuklqzFFTk.Where((DataItem aaSxhnEtShaKErJkhuzEQsgTyVOe_0) => GNUiiVgnZCgxVzaoNhjhOzQjAmFm.StringEquals(aaSxhnEtShaKErJkhuzEQsgTyVOe_0.Identity, "ImpedanceReal")))
			select aaSxhnEtShaKErJkhuzEQsgTyVOe_0.GQoBAKAlGtmXHlVWDfuCMdfPDJgyA).ToArray();
		double[] array2 = (from aaSxhnEtShaKErJkhuzEQsgTyVOe_0 in list_0.SelectMany((DataSeries tuxmkENhMZAHmJEmfrIWkRcuOcGw_0) => tuxmkENhMZAHmJEmfrIWkRcuOcGw_0.GioAdmJAeFCNAotEhreuklqzFFTk.Where((DataItem aaSxhnEtShaKErJkhuzEQsgTyVOe_0) => GNUiiVgnZCgxVzaoNhjhOzQjAmFm.StringEquals(aaSxhnEtShaKErJkhuzEQsgTyVOe_0.Identity, "ImpedanceImaginary")))
			select aaSxhnEtShaKErJkhuzEQsgTyVOe_0.GQoBAKAlGtmXHlVWDfuCMdfPDJgyA).ToArray();
		switch (ibgmxvEZvtkwsKIWsqIJvhyohtbx_0)
		{
		default:
		{
			kFftajmniBgLaDhEgBFOTluhgpRfb.WfIxHmJvdcVCcMRJRxxxMysWKWeO[int_0] = new Complex[array.Length];
			for (int num3 = 0; num3 < array.Length; num3++)
			{
				kFftajmniBgLaDhEgBFOTluhgpRfb.WfIxHmJvdcVCcMRJRxxxMysWKWeO[int_0][num3] = new Complex(array[num3], array2[num3]);
			}
			kFftajmniBgLaDhEgBFOTluhgpRfb.WfIxHmJvdcVCcMRJRxxxMysWKWeO[int_0] = SmoothImpedanceSixteenPasses(new List<Complex>(kFftajmniBgLaDhEgBFOTluhgpRfb.WfIxHmJvdcVCcMRJRxxxMysWKWeO[int_0])).ToArray();
			break;
		}
		case IBGMxvEZvtkwsKIWsqIJvhyohtbx.Short:
		{
			kFftajmniBgLaDhEgBFOTluhgpRfb.QmjenBapJIYwFFNFookEZxgxnJJL[int_0] = new Complex[array.Length];
			for (int num2 = 0; num2 < array.Length; num2++)
			{
				kFftajmniBgLaDhEgBFOTluhgpRfb.QmjenBapJIYwFFNFookEZxgxnJJL[int_0][num2] = new Complex(array[num2], array2[num2]);
			}
			kFftajmniBgLaDhEgBFOTluhgpRfb.QmjenBapJIYwFFNFookEZxgxnJJL[int_0] = SmoothImpedanceSixteenPasses(new List<Complex>(kFftajmniBgLaDhEgBFOTluhgpRfb.QmjenBapJIYwFFNFookEZxgxnJJL[int_0])).ToArray();
			break;
		}
		case IBGMxvEZvtkwsKIWsqIJvhyohtbx.Open:
		{
			kFftajmniBgLaDhEgBFOTluhgpRfb.xLkqloKlXSfVEevGmBTovckBBUeyA[int_0] = new Complex[array.Length];
			for (int num = 0; num < array.Length; num++)
			{
				kFftajmniBgLaDhEgBFOTluhgpRfb.xLkqloKlXSfVEevGmBTovckBBUeyA[int_0][num] = new Complex(array[num], array2[num]);
			}
			kFftajmniBgLaDhEgBFOTluhgpRfb.xLkqloKlXSfVEevGmBTovckBBUeyA[int_0] = SmoothImpedanceSixteenPasses(new List<Complex>(kFftajmniBgLaDhEgBFOTluhgpRfb.xLkqloKlXSfVEevGmBTovckBBUeyA[int_0])).ToArray();
			break;
		}
		}
	}

	internal static void SaveCalibrationArray(double[] double_0, string string_0)
	{
		BinaryFormatter binaryFormatter_ = CreateBinaryFormatter();
		FileStream fileStream = CreateFileStream(Combine2(GetCurrentDirectory(), string_0), FileMode.OpenOrCreate);
		try
		{
			Seek2((Stream)fileStream, 0L, SeekOrigin.Begin);
			Serialize2(binaryFormatter_, (Stream)fileStream, (object)double_0);
			Flush2((Stream)fileStream);
		}
		finally
		{
			if (fileStream != null)
			{
				DisposeObject((IDisposable)fileStream);
			}
		}
	}

	internal static double DegreesToRadians(double double_0)
	{
		return double_0 * (Math.PI / 180.0);
	}

	internal static double InterpolatePhaseCompensationWeight(double double_0)
	{
		int i;
		for (i = 0; i < jDpsdMawTWOgDxPZbHJkxuaBbwtE.Length - 1 && !(double_0 <= jDpsdMawTWOgDxPZbHJkxuaBbwtE[i]); i++)
		{
		}
		if (i == 0)
		{
			return 0.0;
		}
		if (i >= jDpsdMawTWOgDxPZbHJkxuaBbwtE.Length - 1)
		{
			return fgwIxyhWTrJnaRjuakMRGvOPrSwv[fgwIxyhWTrJnaRjuakMRGvOPrSwv.Length - 1];
		}
		double num = (double_0 - jDpsdMawTWOgDxPZbHJkxuaBbwtE[i - 1]) / (jDpsdMawTWOgDxPZbHJkxuaBbwtE[i] - jDpsdMawTWOgDxPZbHJkxuaBbwtE[i - 1]);
		return num * fgwIxyhWTrJnaRjuakMRGvOPrSwv[i] + (1.0 - num) * fgwIxyhWTrJnaRjuakMRGvOPrSwv[i - 1];
	}

	public static double GetPhaseCompensation(double double_0, int int_0, double double_1)
	{
		if (int_0 <= 0 && double_0 >= 10000.0)
		{
			int i = 0;
			double num = InterpolatePhaseCompensationWeight(double_1);
			if (double_0 < 100000.0)
			{
				num *= double_0 / 100000.0;
			}
			for (; i < PhaseCompensationTables.FFgONVYzPLCkDYHAtXTszhnvNJGe.Length - 1 && !(double_0 <= PhaseCompensationTables.FFgONVYzPLCkDYHAtXTszhnvNJGe[i]); i++)
			{
			}
			if (i == 0)
			{
				return 0.0;
			}
			if (i < PhaseCompensationTables.FFgONVYzPLCkDYHAtXTszhnvNJGe.Length - 1)
			{
				double num2 = (double_0 - PhaseCompensationTables.FFgONVYzPLCkDYHAtXTszhnvNJGe[i - 1]) / (PhaseCompensationTables.FFgONVYzPLCkDYHAtXTszhnvNJGe[i] - PhaseCompensationTables.FFgONVYzPLCkDYHAtXTszhnvNJGe[i - 1]);
				return DegreesToRadians(num2 * PhaseCompensationTables.IIvQfNYNoYGXRgSjVlQqyyMmmLkiA[i] + (1.0 - num2) * PhaseCompensationTables.IIvQfNYNoYGXRgSjVlQqyyMmmLkiA[i - 1]) * num;
			}
			return DegreesToRadians(PhaseCompensationTables.IIvQfNYNoYGXRgSjVlQqyyMmmLkiA[PhaseCompensationTables.IIvQfNYNoYGXRgSjVlQqyyMmmLkiA.Length - 1]) * num;
		}
		return 0.0;
	}

	public static string GetCalibrationDescription()
	{
		if (kFftajmniBgLaDhEgBFOTluhgpRfb.aHObJCevTxesdCNKgZOLKlsmpYtub != null && kFftajmniBgLaDhEgBFOTluhgpRfb.aHObJCevTxesdCNKgZOLKlsmpYtub.Length != 0)
		{
			if (kFftajmniBgLaDhEgBFOTluhgpRfb.WfIxHmJvdcVCcMRJRxxxMysWKWeO != null && kFftajmniBgLaDhEgBFOTluhgpRfb.xLkqloKlXSfVEevGmBTovckBBUeyA[0].Length == kFftajmniBgLaDhEgBFOTluhgpRfb.WfIxHmJvdcVCcMRJRxxxMysWKWeO[0].Length)
			{
				return "Open/Short/Ref";
			}
			return "Open/Short";
		}
		return "No Calibration available";
	}

	public static Complex ApplyCalibration(double double_0, Complex complex_0, int int_0, bool bool_0)
	{
		Complex complex = Complex.Zero;
		if (!AppSettings.Main.UseActivePlugIn)
		{
			int_0 = 0;
		}
		Complex complex2 = new Complex(AppSettings.Main.Reference, 0.0);
		bool flag = false;
		if (kFftajmniBgLaDhEgBFOTluhgpRfb.aHObJCevTxesdCNKgZOLKlsmpYtub != null && kFftajmniBgLaDhEgBFOTluhgpRfb.aHObJCevTxesdCNKgZOLKlsmpYtub.Length != 0)
		{
			if ((kFftajmniBgLaDhEgBFOTluhgpRfb.aHObJCevTxesdCNKgZOLKlsmpYtub.Length != kFftajmniBgLaDhEgBFOTluhgpRfb.xLkqloKlXSfVEevGmBTovckBBUeyA[int_0].Length) | (kFftajmniBgLaDhEgBFOTluhgpRfb.aHObJCevTxesdCNKgZOLKlsmpYtub.Length != kFftajmniBgLaDhEgBFOTluhgpRfb.QmjenBapJIYwFFNFookEZxgxnJJL[int_0].Length))
			{
				return complex_0;
			}
			if (kFftajmniBgLaDhEgBFOTluhgpRfb.WfIxHmJvdcVCcMRJRxxxMysWKWeO != null && kFftajmniBgLaDhEgBFOTluhgpRfb.xLkqloKlXSfVEevGmBTovckBBUeyA[int_0].Length == kFftajmniBgLaDhEgBFOTluhgpRfb.WfIxHmJvdcVCcMRJRxxxMysWKWeO[int_0].Length)
			{
				flag = true;
			}
			Complex complex4;
			Complex complex3;
			if (!((double_0 <= kFftajmniBgLaDhEgBFOTluhgpRfb.aHObJCevTxesdCNKgZOLKlsmpYtub[0]) | (double_0 >= kFftajmniBgLaDhEgBFOTluhgpRfb.aHObJCevTxesdCNKgZOLKlsmpYtub[kFftajmniBgLaDhEgBFOTluhgpRfb.aHObJCevTxesdCNKgZOLKlsmpYtub.Length - 1])))
			{
				int i;
				for (i = 0; i < kFftajmniBgLaDhEgBFOTluhgpRfb.aHObJCevTxesdCNKgZOLKlsmpYtub.Length - 1 && !(double_0 <= kFftajmniBgLaDhEgBFOTluhgpRfb.aHObJCevTxesdCNKgZOLKlsmpYtub[i]); i++)
				{
				}
				if (i != 0)
				{
					if (i >= kFftajmniBgLaDhEgBFOTluhgpRfb.aHObJCevTxesdCNKgZOLKlsmpYtub.Length)
					{
						complex3 = kFftajmniBgLaDhEgBFOTluhgpRfb.xLkqloKlXSfVEevGmBTovckBBUeyA[int_0][i];
						complex4 = kFftajmniBgLaDhEgBFOTluhgpRfb.QmjenBapJIYwFFNFookEZxgxnJJL[int_0][i];
						if (flag)
						{
							complex = kFftajmniBgLaDhEgBFOTluhgpRfb.WfIxHmJvdcVCcMRJRxxxMysWKWeO[int_0][i];
						}
					}
					else
					{
						double num = (double_0 - kFftajmniBgLaDhEgBFOTluhgpRfb.aHObJCevTxesdCNKgZOLKlsmpYtub[i - 1]) / (kFftajmniBgLaDhEgBFOTluhgpRfb.aHObJCevTxesdCNKgZOLKlsmpYtub[i] - kFftajmniBgLaDhEgBFOTluhgpRfb.aHObJCevTxesdCNKgZOLKlsmpYtub[i - 1]);
						complex3 = num * kFftajmniBgLaDhEgBFOTluhgpRfb.xLkqloKlXSfVEevGmBTovckBBUeyA[int_0][i] + (1.0 - num) * kFftajmniBgLaDhEgBFOTluhgpRfb.xLkqloKlXSfVEevGmBTovckBBUeyA[int_0][i - 1];
						complex4 = num * kFftajmniBgLaDhEgBFOTluhgpRfb.QmjenBapJIYwFFNFookEZxgxnJJL[int_0][i] + (1.0 - num) * kFftajmniBgLaDhEgBFOTluhgpRfb.QmjenBapJIYwFFNFookEZxgxnJJL[int_0][i - 1];
						if (flag)
						{
							complex = num * kFftajmniBgLaDhEgBFOTluhgpRfb.WfIxHmJvdcVCcMRJRxxxMysWKWeO[int_0][i] + (1.0 - num) * kFftajmniBgLaDhEgBFOTluhgpRfb.WfIxHmJvdcVCcMRJRxxxMysWKWeO[int_0][i - 1];
						}
					}
				}
				else
				{
					complex3 = kFftajmniBgLaDhEgBFOTluhgpRfb.xLkqloKlXSfVEevGmBTovckBBUeyA[int_0][0];
					complex4 = kFftajmniBgLaDhEgBFOTluhgpRfb.QmjenBapJIYwFFNFookEZxgxnJJL[int_0][0];
					if (flag)
					{
						complex = kFftajmniBgLaDhEgBFOTluhgpRfb.WfIxHmJvdcVCcMRJRxxxMysWKWeO[int_0][0];
					}
				}
				if (!flag)
				{
					return (complex4 - complex_0) / (complex_0 - complex3) * complex3;
				}
				return (complex4 - complex_0) * (complex - complex3) / ((complex_0 - complex3) * (complex4 - complex)) * complex2;
			}
			if (double_0 < kFftajmniBgLaDhEgBFOTluhgpRfb.aHObJCevTxesdCNKgZOLKlsmpYtub[0])
			{
				complex4 = kFftajmniBgLaDhEgBFOTluhgpRfb.QmjenBapJIYwFFNFookEZxgxnJJL[int_0][0];
				complex3 = kFftajmniBgLaDhEgBFOTluhgpRfb.xLkqloKlXSfVEevGmBTovckBBUeyA[int_0][0];
				if (flag)
				{
					complex = kFftajmniBgLaDhEgBFOTluhgpRfb.WfIxHmJvdcVCcMRJRxxxMysWKWeO[int_0][0];
				}
			}
			else
			{
				complex4 = kFftajmniBgLaDhEgBFOTluhgpRfb.QmjenBapJIYwFFNFookEZxgxnJJL[int_0][kFftajmniBgLaDhEgBFOTluhgpRfb.aHObJCevTxesdCNKgZOLKlsmpYtub.Length - 1];
				complex3 = kFftajmniBgLaDhEgBFOTluhgpRfb.xLkqloKlXSfVEevGmBTovckBBUeyA[int_0][kFftajmniBgLaDhEgBFOTluhgpRfb.aHObJCevTxesdCNKgZOLKlsmpYtub.Length - 1];
				if (flag)
				{
					complex = kFftajmniBgLaDhEgBFOTluhgpRfb.WfIxHmJvdcVCcMRJRxxxMysWKWeO[int_0][kFftajmniBgLaDhEgBFOTluhgpRfb.aHObJCevTxesdCNKgZOLKlsmpYtub.Length - 1];
				}
			}
			if (!flag)
			{
				return (complex4 - complex_0) / (complex_0 - complex3) * complex3;
			}
			return (complex4 - complex_0) * (complex - complex3) / ((complex_0 - complex3) * (complex4 - complex)) * complex2;
		}
		return complex_0;
	}


	internal static BinaryFormatter CreateBinaryFormatter()
	{
		return new BinaryFormatter();
	}

	internal static string GetCurrentDirectory()
	{
		return Environment.CurrentDirectory;
	}

	internal static string Combine2(string string_0, string string_1)
	{
		return Path.Combine(string_0, string_1);
	}

	internal static FileStream CreateFileStream(string string_0, FileMode fileMode_0)
	{
		return new FileStream(string_0, fileMode_0);
	}

	internal static long Seek2(Stream stream_0, long long_0, SeekOrigin seekOrigin_0)
	{
		return stream_0.Seek(long_0, seekOrigin_0);
	}

	internal static void Serialize2(BinaryFormatter binaryFormatter_0, Stream stream_0, object object_0)
	{
		binaryFormatter_0.Serialize(stream_0, object_0);
	}

	internal static void Flush2(Stream stream_0)
	{
		stream_0.Flush();
	}

	internal static void DisposeObject(IDisposable idisposable_0)
	{
		idisposable_0.Dispose();
	}
}
