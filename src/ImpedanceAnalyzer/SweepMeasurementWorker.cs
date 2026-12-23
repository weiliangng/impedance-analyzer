using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Runtime.CompilerServices;
using System.Threading;

public class SweepMeasurementWorker
{
	public enum AcquisitionSpeed
	{
		Low,
		Medium,
		High
	}

	[Serializable]
	[CompilerGenerated]
	private sealed class MeasurementItemPredicates
	{
		public static readonly MeasurementItemPredicates _003C_003E9 = new MeasurementItemPredicates();

		public static Func<DataItem, bool> _003C_003E9__32_0;

		public static Func<DataItem, bool> _003C_003E9__32_1;

		public static Func<DataItem, bool> _003C_003E9__32_2;

		internal bool IsDutVoltageItem(DataItem aaSxhnEtShaKErJkhuzEQsgTyVOe_0)
		{
			return (aaSxhnEtShaKErJkhuzEQsgTyVOe_0.Identity == "DutVoltagePeakPeak");
		}

		internal bool IsImpedanceItem(DataItem aaSxhnEtShaKErJkhuzEQsgTyVOe_0)
		{
			return (aaSxhnEtShaKErJkhuzEQsgTyVOe_0.Identity == "Impedance");
		}

		internal bool IsSeriesResistanceItem(DataItem aaSxhnEtShaKErJkhuzEQsgTyVOe_0)
		{
			return (aaSxhnEtShaKErJkhuzEQsgTyVOe_0.Identity == "SeriesResistance");
		}
	}

	private double shuntResistance;

	private double startFrequency;

	private double stopFrequency;

	private double amplitude = 1.0;

	private int sampleCount;

	private bool abortRequested;

	private bool measurementRunning;

	private Thread measurementThread;

	private AnalogDiscoveryDevice device;

	private int bufferSize = 8192;

	private bool useCalibration;

	private int shuntIndex;

	private double lastImpedance = 100.0;

	private bool continuous;

	private bool relayEnabled;

	private bool isCalibration;

	private AcquisitionSpeed speed;

	[CompilerGenerated]
	private EventHandler measurementFinishedHandlers;

	[CompilerGenerated]
	private EventHandler<MeasurementCompletedEventArgs> measurementCompletedHandlers;

	public bool IsRunning => measurementRunning;

	private bool AbortRequested
	{
		get
		{
			bool bool_ = false;
			try
			{
				Monitor.Enter(((object)this), ref bool_);
				return abortRequested;
			}
			finally
			{
				if (bool_)
				{
					Monitor.Exit(((object)this));
				}
			}
		}
		set
		{
			bool bool_ = false;
			try
			{
				Monitor.Enter(((object)this), ref bool_);
				abortRequested = value;
			}
			finally
			{
				if (bool_)
				{
					Monitor.Exit(((object)this));
				}
			}
		}
	}

	public event EventHandler MeasurementFinished
	{
		[CompilerGenerated]
		add
		{
			EventHandler eventHandler = this.measurementFinishedHandlers;
			EventHandler eventHandler2;
			do
			{
				eventHandler2 = eventHandler;
				EventHandler value2 = (EventHandler)Delegate.Combine(((Delegate)eventHandler2), ((Delegate)value));
				eventHandler = Interlocked.CompareExchange(ref this.measurementFinishedHandlers, value2, eventHandler2);
			}
			while ((object)eventHandler != eventHandler2);
		}
		[CompilerGenerated]
		remove
		{
			EventHandler eventHandler = this.measurementFinishedHandlers;
			EventHandler eventHandler2;
			do
			{
				eventHandler2 = eventHandler;
				EventHandler value2 = (EventHandler)Delegate.Remove(((Delegate)eventHandler2), ((Delegate)value));
				eventHandler = Interlocked.CompareExchange(ref this.measurementFinishedHandlers, value2, eventHandler2);
			}
			while ((object)eventHandler != eventHandler2);
		}
	}

	public event EventHandler<MeasurementCompletedEventArgs> MeasurementCompleted
	{
		[CompilerGenerated]
		add
		{
			EventHandler<MeasurementCompletedEventArgs> eventHandler = this.measurementCompletedHandlers;
			EventHandler<MeasurementCompletedEventArgs> eventHandler2;
			do
			{
				eventHandler2 = eventHandler;
				EventHandler<MeasurementCompletedEventArgs> value2 = (EventHandler<MeasurementCompletedEventArgs>)Delegate.Combine(((Delegate)eventHandler2), ((Delegate)value));
				eventHandler = Interlocked.CompareExchange(ref this.measurementCompletedHandlers, value2, eventHandler2);
			}
			while ((object)eventHandler != eventHandler2);
		}
		[CompilerGenerated]
		remove
		{
			EventHandler<MeasurementCompletedEventArgs> eventHandler = this.measurementCompletedHandlers;
			EventHandler<MeasurementCompletedEventArgs> eventHandler2;
			do
			{
				eventHandler2 = eventHandler;
				EventHandler<MeasurementCompletedEventArgs> value2 = (EventHandler<MeasurementCompletedEventArgs>)Delegate.Remove(((Delegate)eventHandler2), ((Delegate)value));
				eventHandler = Interlocked.CompareExchange(ref this.measurementCompletedHandlers, value2, eventHandler2);
			}
			while ((object)eventHandler != eventHandler2);
		}
	}

	internal SweepMeasurementWorker(AnalogDiscoveryDevice ghieJIIhPbuwznuKIRfNdfesAcLk_0, double double_0, double double_1, int int_0, double double_2, int int_1, bool bool_0, bool bool_1, bool bool_2, bool bool_3, AcquisitionSpeed hSODxIsDeZerEKXyJkQkTUJRBTsT_0)
	{
		device = ghieJIIhPbuwznuKIRfNdfesAcLk_0;
		startFrequency = double_0;
		stopFrequency = double_1;
		sampleCount = int_0;
		amplitude = double_2;
		shuntIndex = int_1;
		useCalibration = bool_1;
		relayEnabled = bool_0;
		continuous = bool_3;
		isCalibration = bool_2;
		speed = hSODxIsDeZerEKXyJkQkTUJRBTsT_0;
		if (isCalibration)
		{
			amplitude = 2.4;
		}
		else
		{
			amplitude = 1.6;
		}
		relayEnabled = true;
	}

	public void StartMeasurement()
	{
		bool bool_ = false;
		try
		{
			Monitor.Enter(((object)this), ref bool_);
			if (measurementRunning)
			{
				AbortRequested = true;
			}
		}
		finally
		{
			if (bool_)
			{
				Monitor.Exit(((object)this));
			}
		}
	}

	public void StopMeasurement()
	{
		bool bool_ = false;
		try
		{
			Monitor.Enter(((object)this), ref bool_);
			if (measurementRunning)
			{
				throw new Exception("Measurement already running");
			}
			measurementRunning = true;
		}
		finally
		{
			if (bool_)
			{
				Monitor.Exit(((object)this));
			}
		}
		StatusBarHelper.SetStatusText("Preparing for measurement");
		measurementThread = new Thread(((ThreadStart)RunMeasurement));
		measurementThread.Name = "Measurement Worker";
		measurementThread.IsBackground = true;
		measurementThread.Start();
	}

	private void RunMeasurement()
	{
		try
		{
			double num = (Math.Log(stopFrequency) - Math.Log(startFrequency)) / ((double)sampleCount - 1.0);
			double wOqBBeatTdYMJDkzzybABnwGoQLAb = startFrequency;
			double num2 = amplitude;
			AbortRequested = false;
			double num3 = device.ConfigureAnalogOut(0, DwfAnalogOut.DwfFunction.Sine, startFrequency, amplitude, 0.0);
			device.ConfigureAnalogIn(-1, 5.0, 0.0, 100000.0, bufferSize, 0, 0.0);
			device.SetAnalogInRange(-1, 5.0);
			do
			{
				for (int i = 0; (i < sampleCount) & !AbortRequested; i++)
				{
					bool flag = false;
					DataSeries tuxmkENhMZAHmJEmfrIWkRcuOcGw2 = null;
					bool flag2 = false;
					while (!flag)
					{
						flag = true;
						device.SetRelay(relayEnabled);
						if (!AppSettings.Main.UseActivePlugIn)
						{
							shuntResistance = AppSettings.Main.PassiveShunt;
						}
						else
						{
							device.SetCalibrationGain(shuntIndex + 1);
							shuntResistance = MeasurementEngine.GetCalibrationGain(shuntIndex);
						}
						wOqBBeatTdYMJDkzzybABnwGoQLAb = Math.Exp((Math.Log(startFrequency) + num * (double)i));
						num3 = device.UpdateAnalogOut(0, num2, wOqBBeatTdYMJDkzzybABnwGoQLAb);
						double double_ = GetMaxSampleRate(num3, speed);
						double num4 = device.ConfigureAnalogInFrequency(double_, bufferSize, 0.0);
						StatusBarHelper.SetStatusText(("Freq: " + UnitFormatter.FormatValue(num3, 3, 0, bool_0: true, "Hz", bool_1: true) + ", Shunt: " + UnitFormatter.FormatValue(shuntResistance, 3, 0, bool_0: true, "\u03a9", bool_1: true)));
						List<double[]> list = AcquireAveragedSamples(num3, num4);
						tuxmkENhMZAHmJEmfrIWkRcuOcGw2 = ComputeSeriesFromSamples(list[0], list[1], num4, num3);
						double gQoBAKAlGtmXHlVWDfuCMdfPDJgyA = tuxmkENhMZAHmJEmfrIWkRcuOcGw2.Items.First((DataItem aaSxhnEtShaKErJkhuzEQsgTyVOe_0) => (aaSxhnEtShaKErJkhuzEQsgTyVOe_0.Identity == "DutVoltagePeakPeak")).Value;
						gQoBAKAlGtmXHlVWDfuCMdfPDJgyA *= AppInfo.Gain / 2.0;
						double num5 = num2;
						double num6 = amplitude;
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
						if (isCalibration || !AppSettings.Main.UseActivePlugIn)
						{
							continue;
						}
						int num7 = 2;
						double gQoBAKAlGtmXHlVWDfuCMdfPDJgyA2 = tuxmkENhMZAHmJEmfrIWkRcuOcGw2.Items.First((DataItem aaSxhnEtShaKErJkhuzEQsgTyVOe_0) => (aaSxhnEtShaKErJkhuzEQsgTyVOe_0.Identity == "Impedance")).Value;
						_ = tuxmkENhMZAHmJEmfrIWkRcuOcGw2.Items.First((DataItem aaSxhnEtShaKErJkhuzEQsgTyVOe_0) => (aaSxhnEtShaKErJkhuzEQsgTyVOe_0.Identity == "SeriesResistance")).Value;
						lastImpedance = gQoBAKAlGtmXHlVWDfuCMdfPDJgyA2;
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
						if (shuntIndex != num7 && !flag2)
						{
							shuntIndex = num7;
							flag = false;
							flag2 = true;
						}
					}
					if (this.measurementCompletedHandlers != null)
					{
						this.measurementCompletedHandlers(this, new MeasurementCompletedEventArgs(tuxmkENhMZAHmJEmfrIWkRcuOcGw2));
					}
				}
			}
			while (!AbortRequested & continuous);
			device.DisableAnalogOut(-1);
		}
		catch (Exception)
		{
			AbortRequested = true;
		}
		if (this.measurementFinishedHandlers != null)
		{
			this.measurementFinishedHandlers(this, EventArgs.Empty);
		}
		if (AbortRequested)
		{
			StatusBarHelper.SetStatusText("Measurement Aborted");
		}
		else
		{
			StatusBarHelper.SetStatusText("Measurement Complete");
		}
		measurementRunning = false;
	}

	private List<double[]> AcquireAveragedSamples(double double_0, double double_1)
	{
		List<double[]> list = device.ReadAnalogInSamples(bufferSize, 2);
		double[] array = new double[bufferSize];
		((IEnumerable<double>)list[1]).Max();
		((IEnumerable<double>)list[1]).Min();
		double num = 1.0;
		if (num > 1.0)
		{
			List<List<double[]>> list2 = new List<List<double[]>>();
			list2.Add(list);
			for (int i = 1; (double)i < num; i++)
			{
				device.ConfigureAnalogInFrequency(double_1, bufferSize, 0.0);
				Thread.Sleep(20);
				list2.Add(device.ReadAnalogInSamples(bufferSize, 2));
				Thread.Sleep(20);
			}
			for (int j = 0; (double)j < num; j++)
			{
				for (int k = 0; k < bufferSize; k++)
				{
					array[k] += list2[j][1][k];
				}
			}
			for (int l = 0; l < bufferSize; l++)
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

	private double GetMaxSampleRate(double double_0, AcquisitionSpeed hSODxIsDeZerEKXyJkQkTUJRBTsT_0)
	{
		double num = hSODxIsDeZerEKXyJkQkTUJRBTsT_0 switch
		{
			AcquisitionSpeed.High => 16.0, 
			AcquisitionSpeed.Medium => 32.0, 
			_ => 64.0, 
		};
		if (double_0 < 10.0)
		{
			switch (hSODxIsDeZerEKXyJkQkTUJRBTsT_0)
			{
			case AcquisitionSpeed.Low:
				num = 16.0;
				break;
			case AcquisitionSpeed.Medium:
				num = 8.0;
				break;
			case AcquisitionSpeed.High:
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
				case AcquisitionSpeed.Low:
					num = 64.0;
					break;
				case AcquisitionSpeed.Medium:
					num = 32.0;
					break;
				case AcquisitionSpeed.High:
					num = 8.0;
					break;
				}
			}
		}
		else
		{
			switch (hSODxIsDeZerEKXyJkQkTUJRBTsT_0)
			{
			case AcquisitionSpeed.Low:
				num = 32.0;
				break;
			case AcquisitionSpeed.Medium:
				num = 16.0;
				break;
			case AcquisitionSpeed.High:
				num = 4.0;
				break;
			}
		}
		double num2;
		for (num2 = (double)bufferSize * double_0 / num; num2 > 100000000.0; num2 = (double)bufferSize * double_0 / num)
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
			array5[0] = Math.Cos(double_4);
			array5[1] = Math.Sin(double_4);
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
		if (isCalibration || !AppSettings.Main.UsePhaseCompensation)
		{
			complex /= (Complex)AppInfo.Gain;
		}
		else
		{
			complex = Complex.FromPolarCoordinates(complex.Magnitude / AppInfo.Gain, complex.Phase - MeasurementEngine.GetPhaseCompensation(double_3, shuntIndex, lastImpedance));
		}
		double magnitude = complex2.Magnitude;
		double magnitude2 = complex.Magnitude;
		_ = AppInfo.Gain;
		magnitude = Math.Max(1E-06, magnitude);
		double double_5 = magnitude * (1.0 / Math.Sqrt(2.0));
		double double_6 = magnitude2 * (1.0 / Math.Sqrt(2.0));
		Complex complex3 = complex2 - complex;
		Complex complex4 = complex;
		double num7 = shuntResistance;
		Complex complex5 = complex3 / num7;
		Complex complex6 = complex4 / complex5;
		Complex value = complex6;
		if (useCalibration)
		{
			complex6 = MeasurementEngine.ApplyCalibration(double_3, complex6, shuntIndex, relayEnabled);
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
		tuxmkENhMZAHmJEmfrIWkRcuOcGw2.Frequency = double_3;
		tuxmkENhMZAHmJEmfrIWkRcuOcGw2.Items.Add(new DataItem(double_3, Complex.Abs(value), "ImpedanceNoCal", "\u03a9", "|Z|", -1));
		tuxmkENhMZAHmJEmfrIWkRcuOcGw2.Items.Add(new DataItem(double_3, double_3, "Frequency", "Hz", "Freq", 0));
		tuxmkENhMZAHmJEmfrIWkRcuOcGw2.Items.Add(new DataItem(double_3, double_15, "Impedance", "\u03a9", "|Z|", 0));
		tuxmkENhMZAHmJEmfrIWkRcuOcGw2.Items.Add(new DataItem(double_3, num10, "Phase", "\u00b0", "Phase", 0));
		tuxmkENhMZAHmJEmfrIWkRcuOcGw2.Items.Add(new DataItem(double_3, double_7, "SeriesResistance", "\u03a9", "Rs", 1));
		tuxmkENhMZAHmJEmfrIWkRcuOcGw2.Items.Add(new DataItem(double_3, double_8, "SeriesReactance", "\u03a9", "Xs", 1));
		tuxmkENhMZAHmJEmfrIWkRcuOcGw2.Items.Add(new DataItem(double_3, double_9, "SeriesInductance", "H", "Ls", 1));
		tuxmkENhMZAHmJEmfrIWkRcuOcGw2.Items.Add(new DataItem(double_3, double_10, "SeriesCapacitance", "F", "Cs", 1));
		tuxmkENhMZAHmJEmfrIWkRcuOcGw2.Items.Add(new DataItem(double_3, double_16, "QSeriesInductance", string.Empty, "Q", 1));
		tuxmkENhMZAHmJEmfrIWkRcuOcGw2.Items.Add(new DataItem(double_3, double_11, "DissipationFactor", string.Empty, "D", 1));
		tuxmkENhMZAHmJEmfrIWkRcuOcGw2.Items.Add(new DataItem(double_3, double_12, "ParallelResistance", "\u03a9", "Rp", 2));
		tuxmkENhMZAHmJEmfrIWkRcuOcGw2.Items.Add(new DataItem(double_3, real, "ParallelConductance", "S", "Gp", 2));
		tuxmkENhMZAHmJEmfrIWkRcuOcGw2.Items.Add(new DataItem(double_3, imaginary, "ParallelSusceptance", "S", "Bp", 2));
		tuxmkENhMZAHmJEmfrIWkRcuOcGw2.Items.Add(new DataItem(double_3, double_13, "ParallelInductance", "H", "Lp", 2));
		tuxmkENhMZAHmJEmfrIWkRcuOcGw2.Items.Add(new DataItem(double_3, double_14, "ParallelCapacitance", "F", "Cp", 2));
		tuxmkENhMZAHmJEmfrIWkRcuOcGw2.Items.Add(new DataItem(double_3, magnitude * 2.0, "RefVoltagePeakPeak", "Vpp", "Ref", 3));
		tuxmkENhMZAHmJEmfrIWkRcuOcGw2.Items.Add(new DataItem(double_3, magnitude2 * 2.0, "DutVoltagePeakPeak", "Vpp", "Dut", 3));
		tuxmkENhMZAHmJEmfrIWkRcuOcGw2.Items.Add(new DataItem(double_3, num9 * 2.0, "CurrentPeakPeak", "App", "I", 3));
		tuxmkENhMZAHmJEmfrIWkRcuOcGw2.Items.Add(new DataItem(double_3, num7, "Shunt", "\u03a9", "Shunt", 3));
		tuxmkENhMZAHmJEmfrIWkRcuOcGw2.Items.Add(new DataItem(double_3, complex6.Real, "ImpedanceReal", string.Empty, "Zreal", 4));
		tuxmkENhMZAHmJEmfrIWkRcuOcGw2.Items.Add(new DataItem(double_3, complex6.Imaginary, "ImpedanceImaginary", string.Empty, "Z imag", 4));
		tuxmkENhMZAHmJEmfrIWkRcuOcGw2.Items.Add(new DataItem(double_3, double_5, "RefVoltageRms", "Vrms", "Ref", 3));
		tuxmkENhMZAHmJEmfrIWkRcuOcGw2.Items.Add(new DataItem(double_3, double_6, "DutVoltageRms", "Vrms", "Dut", 3));
		tuxmkENhMZAHmJEmfrIWkRcuOcGw2.Items.Add(new DataItem(double_3, num3, "RefReal", string.Empty, "RefReal", 4));
		tuxmkENhMZAHmJEmfrIWkRcuOcGw2.Items.Add(new DataItem(double_3, num4, "RefImaginary", string.Empty, "RefImag", 4));
		tuxmkENhMZAHmJEmfrIWkRcuOcGw2.Items.Add(new DataItem(double_3, num5, "dutReal", string.Empty, "DutReal", 4));
		tuxmkENhMZAHmJEmfrIWkRcuOcGw2.Items.Add(new DataItem(double_3, num6, "dutImaginary", string.Empty, "DutImag", 4));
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
				if (Math.Abs(double_0[j, i]) > num)
				{
					num = Math.Abs(double_0[j, i]);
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
}
