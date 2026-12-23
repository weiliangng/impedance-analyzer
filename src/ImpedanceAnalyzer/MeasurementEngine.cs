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

	public static double GetCalibrationGain(int shuntIndex)
	{
		return calibration.ShuntResistances[shuntIndex];
	}

	public static void SetCalibrationGain(int shuntIndex, double gain)
	{
		calibration.ShuntResistances[shuntIndex] = gain;
	}

	public static void LoadCalibration()
	{
		calibration.DeleteCalibrationFiles();
	}

	internal static List<Complex> SmoothImpedancePass(List<Complex> values, int frequencyLimit)
	{
		List<Complex> smoothed = new List<Complex>();
		for (int i = 0; i < values.Count; i++)
		{
			if (calibration.Frequencies[i] < (double)frequencyLimit)
			{
				Complex previous = ((i > 0) ? values[i - 1] : values[i]);
				Complex next = ((i < values.Count - 1) ? values[i + 1] : values[i]);
				smoothed.Add((previous + values[i] + next) / 3.0);
			}
			else
			{
				smoothed.Add(values[i]);
			}
		}
		return smoothed;
	}

	internal static List<Complex> SmoothImpedanceFourPasses(List<Complex> values)
	{
		return SmoothImpedancePass(SmoothImpedancePass(SmoothImpedancePass(SmoothImpedancePass(values, 10), 100), 10000), 500000);
	}

	internal static List<Complex> SmoothImpedanceEightPasses(List<Complex> values)
	{
		return SmoothImpedanceFourPasses(SmoothImpedanceFourPasses(values));
	}

	internal static List<Complex> SmoothImpedanceSixteenPasses(List<Complex> values)
	{
		return SmoothImpedanceEightPasses(SmoothImpedanceEightPasses(values));
	}

	public static void SaveCalibration()
	{
		calibration.SaveCalibrationFiles();
	}

	public static void BuildCalibrationData(List<DataSeries> seriesList, CalibrationStage stage, int shuntIndex)
	{
		calibration.Frequencies = (from dataItem in seriesList.SelectMany((DataSeries series) => series.Items.Where((DataItem dataItem) => (dataItem.Identity == "ImpedanceReal")))
			select dataItem.Frequency).ToArray();
		double[] realValues = (from dataItem in seriesList.SelectMany((DataSeries series) => series.Items.Where((DataItem dataItem) => (dataItem.Identity == "ImpedanceReal")))
			select dataItem.Value).ToArray();
		double[] imaginaryValues = (from dataItem in seriesList.SelectMany((DataSeries series) => series.Items.Where((DataItem dataItem) => (dataItem.Identity == "ImpedanceImaginary")))
			select dataItem.Value).ToArray();
		switch (stage)
		{
		default:
		{
			calibration.ReferenceCalibration[shuntIndex] = new Complex[realValues.Length];
			for (int index = 0; index < realValues.Length; index++)
			{
				calibration.ReferenceCalibration[shuntIndex][index] = new Complex(realValues[index], imaginaryValues[index]);
			}
			calibration.ReferenceCalibration[shuntIndex] = SmoothImpedanceSixteenPasses(new List<Complex>(calibration.ReferenceCalibration[shuntIndex])).ToArray();
			break;
		}
		case CalibrationStage.Short:
		{
			calibration.ShortCalibration[shuntIndex] = new Complex[realValues.Length];
			for (int index = 0; index < realValues.Length; index++)
			{
				calibration.ShortCalibration[shuntIndex][index] = new Complex(realValues[index], imaginaryValues[index]);
			}
			calibration.ShortCalibration[shuntIndex] = SmoothImpedanceSixteenPasses(new List<Complex>(calibration.ShortCalibration[shuntIndex])).ToArray();
			break;
		}
		case CalibrationStage.Open:
		{
			calibration.OpenCalibration[shuntIndex] = new Complex[realValues.Length];
			for (int index = 0; index < realValues.Length; index++)
			{
				calibration.OpenCalibration[shuntIndex][index] = new Complex(realValues[index], imaginaryValues[index]);
			}
			calibration.OpenCalibration[shuntIndex] = SmoothImpedanceSixteenPasses(new List<Complex>(calibration.OpenCalibration[shuntIndex])).ToArray();
			break;
		}
		}
	}

	internal static void SaveCalibrationArray(double[] values, string fileName)
	{
		BinaryFormatter formatter = new BinaryFormatter();
		FileStream stream = new FileStream(Path.Combine(Environment.CurrentDirectory, fileName), FileMode.OpenOrCreate);
		try
		{
			((Stream)stream).Seek(0L, SeekOrigin.Begin);
			formatter.Serialize(((Stream)stream), ((object)values));
			((Stream)stream).Flush();
		}
		finally
		{
			if (stream != null)
			{
				((IDisposable)stream).Dispose();
			}
		}
	}

	internal static double DegreesToRadians(double degrees)
	{
		return degrees * (Math.PI / 180.0);
	}

	internal static double InterpolatePhaseCompensationWeight(double magnitude)
	{
		int i;
		for (i = 0; i < magnitudeBreakpoints.Length - 1 && !(magnitude <= magnitudeBreakpoints[i]); i++)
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
		double fraction = (magnitude - magnitudeBreakpoints[i - 1]) / (magnitudeBreakpoints[i] - magnitudeBreakpoints[i - 1]);
		return fraction * magnitudeWeights[i] + (1.0 - fraction) * magnitudeWeights[i - 1];
	}

	public static double GetPhaseCompensation(double frequency, int shuntIndex, double measuredImpedance)
	{
		if (shuntIndex <= 0 && frequency >= 10000.0)
		{
			int i = 0;
			double magnitudeWeight = InterpolatePhaseCompensationWeight(measuredImpedance);
			if (frequency < 100000.0)
			{
				magnitudeWeight *= frequency / 100000.0;
			}
			for (; i < PhaseCompensationTables.FrequencyTable.Length - 1 && !(frequency <= PhaseCompensationTables.FrequencyTable[i]); i++)
			{
			}
			if (i == 0)
			{
				return 0.0;
			}
			if (i < PhaseCompensationTables.FrequencyTable.Length - 1)
			{
				double frequencyFraction = (frequency - PhaseCompensationTables.FrequencyTable[i - 1]) / (PhaseCompensationTables.FrequencyTable[i] - PhaseCompensationTables.FrequencyTable[i - 1]);
				return DegreesToRadians(frequencyFraction * PhaseCompensationTables.CorrectionTable[i] + (1.0 - frequencyFraction) * PhaseCompensationTables.CorrectionTable[i - 1]) * magnitudeWeight;
			}
			return DegreesToRadians(PhaseCompensationTables.CorrectionTable[PhaseCompensationTables.CorrectionTable.Length - 1]) * magnitudeWeight;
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

	public static Complex ApplyCalibration(double frequency, Complex measuredImpedance, int shuntIndex, bool relayEnabled)
	{
		Complex referenceImpedance = Complex.Zero;
		if (!AppSettings.Main.UseActivePlugIn)
		{
			shuntIndex = 0;
		}
		Complex referenceResistance = new Complex(AppSettings.Main.Reference, 0.0);
		bool hasReferenceCalibration = false;
		if (calibration.Frequencies != null && calibration.Frequencies.Length != 0)
		{
			if ((calibration.Frequencies.Length != calibration.OpenCalibration[shuntIndex].Length) | (calibration.Frequencies.Length != calibration.ShortCalibration[shuntIndex].Length))
			{
				return measuredImpedance;
			}
			if (calibration.ReferenceCalibration != null && calibration.OpenCalibration[shuntIndex].Length == calibration.ReferenceCalibration[shuntIndex].Length)
			{
				hasReferenceCalibration = true;
			}
			Complex shortImpedance;
			Complex openImpedance;
			if (!((frequency <= calibration.Frequencies[0]) | (frequency >= calibration.Frequencies[calibration.Frequencies.Length - 1])))
			{
				int i;
				for (i = 0; i < calibration.Frequencies.Length - 1 && !(frequency <= calibration.Frequencies[i]); i++)
				{
				}
				if (i != 0)
				{
					if (i >= calibration.Frequencies.Length)
					{
						openImpedance = calibration.OpenCalibration[shuntIndex][i];
						shortImpedance = calibration.ShortCalibration[shuntIndex][i];
						if (hasReferenceCalibration)
						{
							referenceImpedance = calibration.ReferenceCalibration[shuntIndex][i];
						}
					}
					else
					{
						double frequencyFraction = (frequency - calibration.Frequencies[i - 1]) / (calibration.Frequencies[i] - calibration.Frequencies[i - 1]);
						openImpedance = frequencyFraction * calibration.OpenCalibration[shuntIndex][i] + (1.0 - frequencyFraction) * calibration.OpenCalibration[shuntIndex][i - 1];
						shortImpedance = frequencyFraction * calibration.ShortCalibration[shuntIndex][i] + (1.0 - frequencyFraction) * calibration.ShortCalibration[shuntIndex][i - 1];
						if (hasReferenceCalibration)
						{
							referenceImpedance = frequencyFraction * calibration.ReferenceCalibration[shuntIndex][i] + (1.0 - frequencyFraction) * calibration.ReferenceCalibration[shuntIndex][i - 1];
						}
					}
				}
				else
				{
					openImpedance = calibration.OpenCalibration[shuntIndex][0];
					shortImpedance = calibration.ShortCalibration[shuntIndex][0];
					if (hasReferenceCalibration)
					{
						referenceImpedance = calibration.ReferenceCalibration[shuntIndex][0];
					}
				}
				if (!hasReferenceCalibration)
				{
					return (shortImpedance - measuredImpedance) / (measuredImpedance - openImpedance) * openImpedance;
				}
				return (shortImpedance - measuredImpedance) * (referenceImpedance - openImpedance) / ((measuredImpedance - openImpedance) * (shortImpedance - referenceImpedance)) * referenceResistance;
			}
			if (frequency < calibration.Frequencies[0])
			{
				shortImpedance = calibration.ShortCalibration[shuntIndex][0];
				openImpedance = calibration.OpenCalibration[shuntIndex][0];
				if (hasReferenceCalibration)
				{
					referenceImpedance = calibration.ReferenceCalibration[shuntIndex][0];
				}
			}
			else
			{
				shortImpedance = calibration.ShortCalibration[shuntIndex][calibration.Frequencies.Length - 1];
				openImpedance = calibration.OpenCalibration[shuntIndex][calibration.Frequencies.Length - 1];
				if (hasReferenceCalibration)
				{
					referenceImpedance = calibration.ReferenceCalibration[shuntIndex][calibration.Frequencies.Length - 1];
				}
			}
			if (!hasReferenceCalibration)
			{
				return (shortImpedance - measuredImpedance) / (measuredImpedance - openImpedance) * openImpedance;
			}
			return (shortImpedance - measuredImpedance) * (referenceImpedance - openImpedance) / ((measuredImpedance - openImpedance) * (shortImpedance - referenceImpedance)) * referenceResistance;
		}
		return measuredImpedance;
	}
}
