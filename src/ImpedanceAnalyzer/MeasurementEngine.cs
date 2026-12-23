using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Numerics;
using System.Runtime.CompilerServices;
using System.Runtime.Serialization.Formatters.Binary;

public static class MeasurementEngine
{
	public enum CalibrationType
	{
		None,
		OpenShort,
		OpenShortRef
	}

	public enum CalibrationStage
	{
		None,
		Open,
		Short,
		Ref
	}

	[Serializable]
	[CompilerGenerated]
	private sealed class CalibrationDataClosure
	{
		public static readonly CalibrationDataClosure _003C_003E9 = new CalibrationDataClosure();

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
			return tuxmkENhMZAHmJEmfrIWkRcuOcGw_0.Items.Where((DataItem aaSxhnEtShaKErJkhuzEQsgTyVOe_0) => (aaSxhnEtShaKErJkhuzEQsgTyVOe_0.Identity == "ImpedanceReal"));
		}

		internal bool IsCalibrationImpedanceReal(DataItem aaSxhnEtShaKErJkhuzEQsgTyVOe_0)
		{
			return (aaSxhnEtShaKErJkhuzEQsgTyVOe_0.Identity == "ImpedanceReal");
		}

		internal double GetItemFrequency(DataItem aaSxhnEtShaKErJkhuzEQsgTyVOe_0)
		{
			return aaSxhnEtShaKErJkhuzEQsgTyVOe_0.Frequency;
		}

		internal IEnumerable<DataItem> GetCalibrationImpedanceRealItems(DataSeries tuxmkENhMZAHmJEmfrIWkRcuOcGw_0)
		{
			return tuxmkENhMZAHmJEmfrIWkRcuOcGw_0.Items.Where((DataItem aaSxhnEtShaKErJkhuzEQsgTyVOe_0) => (aaSxhnEtShaKErJkhuzEQsgTyVOe_0.Identity == "ImpedanceReal"));
		}

		internal bool IsCalibrationImpedanceReal2(DataItem aaSxhnEtShaKErJkhuzEQsgTyVOe_0)
		{
			return (aaSxhnEtShaKErJkhuzEQsgTyVOe_0.Identity == "ImpedanceReal");
		}

		internal double GetCalibrationRealValue(DataItem aaSxhnEtShaKErJkhuzEQsgTyVOe_0)
		{
			return aaSxhnEtShaKErJkhuzEQsgTyVOe_0.Value;
		}

		internal IEnumerable<DataItem> GetCalibrationImpedanceImaginaryItems(DataSeries tuxmkENhMZAHmJEmfrIWkRcuOcGw_0)
		{
			return tuxmkENhMZAHmJEmfrIWkRcuOcGw_0.Items.Where((DataItem aaSxhnEtShaKErJkhuzEQsgTyVOe_0) => (aaSxhnEtShaKErJkhuzEQsgTyVOe_0.Identity == "ImpedanceImaginary"));
		}

		internal bool IsCalibrationImpedanceImaginary(DataItem aaSxhnEtShaKErJkhuzEQsgTyVOe_0)
		{
			return (aaSxhnEtShaKErJkhuzEQsgTyVOe_0.Identity == "ImpedanceImaginary");
		}

		internal double GetCalibrationImaginaryValue(DataItem aaSxhnEtShaKErJkhuzEQsgTyVOe_0)
		{
			return aaSxhnEtShaKErJkhuzEQsgTyVOe_0.Value;
		}
	}

	internal static CalibrationData calibration;

	internal static double[] magnitudeBreakpoints;

	internal static double[] magnitudeWeights;

	public static double Gain
	{
		get
		{
			return calibration.Gain;
		}
		set
		{
			calibration.Gain = value;
		}
	}

	static MeasurementEngine()
	{
		magnitudeBreakpoints = new double[4] { 0.0, 1.0, 3.5, 100.0 };
		magnitudeWeights = new double[4] { 0.0, 0.2, 0.4, 0.5 };
		calibration = CalibrationData.LoadCalibrationFiles();
	}

	public static double GetCalibrationGain(int int_0)
	{
		return calibration.ShuntResistances[int_0];
	}

	public static void SetCalibrationGain(int int_0, double double_0)
	{
		calibration.ShuntResistances[int_0] = double_0;
	}

	public static void LoadCalibration()
	{
		calibration.DeleteCalibrationFiles();
	}

	internal static List<Complex> SmoothImpedancePass(List<Complex> list_0, int int_0)
	{
		List<Complex> list = new List<Complex>();
		for (int i = 0; i < list_0.Count; i++)
		{
			if (calibration.Frequencies[i] < (double)int_0)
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
		calibration.SaveCalibrationFiles();
	}

	public static void BuildCalibrationData(List<DataSeries> list_0, CalibrationStage ibgmxvEZvtkwsKIWsqIJvhyohtbx_0, int int_0)
	{
		calibration.Frequencies = (from aaSxhnEtShaKErJkhuzEQsgTyVOe_0 in list_0.SelectMany((DataSeries tuxmkENhMZAHmJEmfrIWkRcuOcGw_0) => tuxmkENhMZAHmJEmfrIWkRcuOcGw_0.Items.Where((DataItem aaSxhnEtShaKErJkhuzEQsgTyVOe_0) => (aaSxhnEtShaKErJkhuzEQsgTyVOe_0.Identity == "ImpedanceReal")))
			select aaSxhnEtShaKErJkhuzEQsgTyVOe_0.Frequency).ToArray();
		double[] array = (from aaSxhnEtShaKErJkhuzEQsgTyVOe_0 in list_0.SelectMany((DataSeries tuxmkENhMZAHmJEmfrIWkRcuOcGw_0) => tuxmkENhMZAHmJEmfrIWkRcuOcGw_0.Items.Where((DataItem aaSxhnEtShaKErJkhuzEQsgTyVOe_0) => (aaSxhnEtShaKErJkhuzEQsgTyVOe_0.Identity == "ImpedanceReal")))
			select aaSxhnEtShaKErJkhuzEQsgTyVOe_0.Value).ToArray();
		double[] array2 = (from aaSxhnEtShaKErJkhuzEQsgTyVOe_0 in list_0.SelectMany((DataSeries tuxmkENhMZAHmJEmfrIWkRcuOcGw_0) => tuxmkENhMZAHmJEmfrIWkRcuOcGw_0.Items.Where((DataItem aaSxhnEtShaKErJkhuzEQsgTyVOe_0) => (aaSxhnEtShaKErJkhuzEQsgTyVOe_0.Identity == "ImpedanceImaginary")))
			select aaSxhnEtShaKErJkhuzEQsgTyVOe_0.Value).ToArray();
		switch (ibgmxvEZvtkwsKIWsqIJvhyohtbx_0)
		{
		default:
		{
			calibration.ReferenceCalibration[int_0] = new Complex[array.Length];
			for (int num3 = 0; num3 < array.Length; num3++)
			{
				calibration.ReferenceCalibration[int_0][num3] = new Complex(array[num3], array2[num3]);
			}
			calibration.ReferenceCalibration[int_0] = SmoothImpedanceSixteenPasses(new List<Complex>(calibration.ReferenceCalibration[int_0])).ToArray();
			break;
		}
		case CalibrationStage.Short:
		{
			calibration.ShortCalibration[int_0] = new Complex[array.Length];
			for (int num2 = 0; num2 < array.Length; num2++)
			{
				calibration.ShortCalibration[int_0][num2] = new Complex(array[num2], array2[num2]);
			}
			calibration.ShortCalibration[int_0] = SmoothImpedanceSixteenPasses(new List<Complex>(calibration.ShortCalibration[int_0])).ToArray();
			break;
		}
		case CalibrationStage.Open:
		{
			calibration.OpenCalibration[int_0] = new Complex[array.Length];
			for (int num = 0; num < array.Length; num++)
			{
				calibration.OpenCalibration[int_0][num] = new Complex(array[num], array2[num]);
			}
			calibration.OpenCalibration[int_0] = SmoothImpedanceSixteenPasses(new List<Complex>(calibration.OpenCalibration[int_0])).ToArray();
			break;
		}
		}
	}

	internal static void SaveCalibrationArray(double[] double_0, string string_0)
	{
		BinaryFormatter binaryFormatter_ = new BinaryFormatter();
		FileStream fileStream = new FileStream(Path.Combine(Environment.CurrentDirectory, string_0), FileMode.OpenOrCreate);
		try
		{
			((Stream)fileStream).Seek(0L, SeekOrigin.Begin);
			binaryFormatter_.Serialize(((Stream)fileStream), ((object)double_0));
			((Stream)fileStream).Flush();
		}
		finally
		{
			if (fileStream != null)
			{
				((IDisposable)fileStream).Dispose();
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
		for (i = 0; i < magnitudeBreakpoints.Length - 1 && !(double_0 <= magnitudeBreakpoints[i]); i++)
		{
		}
		if (i == 0)
		{
			return 0.0;
		}
		if (i >= magnitudeBreakpoints.Length - 1)
		{
			return magnitudeWeights[magnitudeWeights.Length - 1];
		}
		double num = (double_0 - magnitudeBreakpoints[i - 1]) / (magnitudeBreakpoints[i] - magnitudeBreakpoints[i - 1]);
		return num * magnitudeWeights[i] + (1.0 - num) * magnitudeWeights[i - 1];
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
			for (; i < PhaseCompensationTables.FrequencyTable.Length - 1 && !(double_0 <= PhaseCompensationTables.FrequencyTable[i]); i++)
			{
			}
			if (i == 0)
			{
				return 0.0;
			}
			if (i < PhaseCompensationTables.FrequencyTable.Length - 1)
			{
				double num2 = (double_0 - PhaseCompensationTables.FrequencyTable[i - 1]) / (PhaseCompensationTables.FrequencyTable[i] - PhaseCompensationTables.FrequencyTable[i - 1]);
				return DegreesToRadians(num2 * PhaseCompensationTables.CorrectionTable[i] + (1.0 - num2) * PhaseCompensationTables.CorrectionTable[i - 1]) * num;
			}
			return DegreesToRadians(PhaseCompensationTables.CorrectionTable[PhaseCompensationTables.CorrectionTable.Length - 1]) * num;
		}
		return 0.0;
	}

	public static string GetCalibrationDescription()
	{
		if (calibration.Frequencies != null && calibration.Frequencies.Length != 0)
		{
			if (calibration.ReferenceCalibration != null && calibration.OpenCalibration[0].Length == calibration.ReferenceCalibration[0].Length)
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
		if (calibration.Frequencies != null && calibration.Frequencies.Length != 0)
		{
			if ((calibration.Frequencies.Length != calibration.OpenCalibration[int_0].Length) | (calibration.Frequencies.Length != calibration.ShortCalibration[int_0].Length))
			{
				return complex_0;
			}
			if (calibration.ReferenceCalibration != null && calibration.OpenCalibration[int_0].Length == calibration.ReferenceCalibration[int_0].Length)
			{
				flag = true;
			}
			Complex complex4;
			Complex complex3;
			if (!((double_0 <= calibration.Frequencies[0]) | (double_0 >= calibration.Frequencies[calibration.Frequencies.Length - 1])))
			{
				int i;
				for (i = 0; i < calibration.Frequencies.Length - 1 && !(double_0 <= calibration.Frequencies[i]); i++)
				{
				}
				if (i != 0)
				{
					if (i >= calibration.Frequencies.Length)
					{
						complex3 = calibration.OpenCalibration[int_0][i];
						complex4 = calibration.ShortCalibration[int_0][i];
						if (flag)
						{
							complex = calibration.ReferenceCalibration[int_0][i];
						}
					}
					else
					{
						double num = (double_0 - calibration.Frequencies[i - 1]) / (calibration.Frequencies[i] - calibration.Frequencies[i - 1]);
						complex3 = num * calibration.OpenCalibration[int_0][i] + (1.0 - num) * calibration.OpenCalibration[int_0][i - 1];
						complex4 = num * calibration.ShortCalibration[int_0][i] + (1.0 - num) * calibration.ShortCalibration[int_0][i - 1];
						if (flag)
						{
							complex = num * calibration.ReferenceCalibration[int_0][i] + (1.0 - num) * calibration.ReferenceCalibration[int_0][i - 1];
						}
					}
				}
				else
				{
					complex3 = calibration.OpenCalibration[int_0][0];
					complex4 = calibration.ShortCalibration[int_0][0];
					if (flag)
					{
						complex = calibration.ReferenceCalibration[int_0][0];
					}
				}
				if (!flag)
				{
					return (complex4 - complex_0) / (complex_0 - complex3) * complex3;
				}
				return (complex4 - complex_0) * (complex - complex3) / ((complex_0 - complex3) * (complex4 - complex)) * complex2;
			}
			if (double_0 < calibration.Frequencies[0])
			{
				complex4 = calibration.ShortCalibration[int_0][0];
				complex3 = calibration.OpenCalibration[int_0][0];
				if (flag)
				{
					complex = calibration.ReferenceCalibration[int_0][0];
				}
			}
			else
			{
				complex4 = calibration.ShortCalibration[int_0][calibration.Frequencies.Length - 1];
				complex3 = calibration.OpenCalibration[int_0][calibration.Frequencies.Length - 1];
				if (flag)
				{
					complex = calibration.ReferenceCalibration[int_0][calibration.Frequencies.Length - 1];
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
}
