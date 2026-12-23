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
			bool lockTaken = false;
			try
			{
				Monitor.Enter(((object)this), ref lockTaken);
				return abortRequested;
			}
			finally
			{
				if (lockTaken)
				{
					Monitor.Exit(((object)this));
				}
			}
		}
		set
		{
			bool lockTaken = false;
			try
			{
				Monitor.Enter(((object)this), ref lockTaken);
				abortRequested = value;
			}
			finally
			{
				if (lockTaken)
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

	internal SweepMeasurementWorker(AnalogDiscoveryDevice deviceInstance, double startFrequencyHz, double stopFrequencyHz, int sampleCountValue, double amplitudeValue, int shuntIndexValue, bool relayEnabledValue, bool useCalibrationValue, bool isCalibrationValue, bool continuousValue, AcquisitionSpeed acquisitionSpeed)
	{
		device = deviceInstance;
		startFrequency = startFrequencyHz;
		stopFrequency = stopFrequencyHz;
		sampleCount = sampleCountValue;
		amplitude = amplitudeValue;
		shuntIndex = shuntIndexValue;
		useCalibration = useCalibrationValue;
		relayEnabled = relayEnabledValue;
		continuous = continuousValue;
		isCalibration = isCalibrationValue;
		speed = acquisitionSpeed;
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
		bool lockTaken = false;
		try
		{
			Monitor.Enter(((object)this), ref lockTaken);
			if (measurementRunning)
			{
				AbortRequested = true;
			}
		}
		finally
		{
			if (lockTaken)
			{
				Monitor.Exit(((object)this));
			}
		}
	}

	public void StopMeasurement()
	{
		bool lockTaken = false;
		try
		{
			Monitor.Enter(((object)this), ref lockTaken);
			if (measurementRunning)
			{
				throw new Exception("Measurement already running");
			}
			measurementRunning = true;
		}
		finally
		{
			if (lockTaken)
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
			double logFrequencyStep = (Math.Log(stopFrequency) - Math.Log(startFrequency)) / ((double)sampleCount - 1.0);
			double currentFrequency = startFrequency;
			double currentAmplitude = amplitude;
			AbortRequested = false;
			double measuredFrequency = device.ConfigureAnalogOut(0, DwfAnalogOut.DwfFunction.Sine, startFrequency, amplitude, 0.0);
			device.ConfigureAnalogIn(-1, 5.0, 0.0, 100000.0, bufferSize, 0, 0.0);
			device.SetAnalogInRange(-1, 5.0);
			do
			{
				for (int i = 0; (i < sampleCount) & !AbortRequested; i++)
				{
					bool retryMeasurement = false;
					DataSeries series = null;
					bool shuntSwitched = false;
					while (!retryMeasurement)
					{
						retryMeasurement = true;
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
						currentFrequency = Math.Exp((Math.Log(startFrequency) + logFrequencyStep * (double)i));
						measuredFrequency = device.UpdateAnalogOut(0, currentAmplitude, currentFrequency);
						double maxSampleRate = GetMaxSampleRate(measuredFrequency, speed);
						double actualSampleRate = device.ConfigureAnalogInFrequency(maxSampleRate, bufferSize, 0.0);
						StatusBarHelper.SetStatusText(("Freq: " + UnitFormatter.FormatValue(measuredFrequency, 3, 0, addSpaceBeforeUnit: true, "Hz", useMetricPrefix: true) + ", Shunt: " + UnitFormatter.FormatValue(shuntResistance, 3, 0, addSpaceBeforeUnit: true, "\u03a9", useMetricPrefix: true)));
						List<double[]> samplePairs = AcquireAveragedSamples(measuredFrequency, actualSampleRate);
						series = ComputeSeriesFromSamples(samplePairs[0], samplePairs[1], actualSampleRate, measuredFrequency);
						double dutVoltagePeakPeak = series.Items.First((DataItem dataItem) => (dataItem.Identity == "DutVoltagePeakPeak")).Value;
						dutVoltagePeakPeak *= AppInfo.Gain / 2.0;
						double adjustedAmplitude = currentAmplitude;
						double targetAmplitude = amplitude;
						if (dutVoltagePeakPeak < targetAmplitude * 0.99)
						{
							adjustedAmplitude = ((!(dutVoltagePeakPeak >= targetAmplitude * 0.75)) ? (adjustedAmplitude * 1.25) : (adjustedAmplitude * 1.05));
						}
						else if (dutVoltagePeakPeak > targetAmplitude)
						{
							adjustedAmplitude = ((!(dutVoltagePeakPeak <= targetAmplitude * 1.5)) ? (adjustedAmplitude * 0.66) : (adjustedAmplitude * 0.95));
						}
						if (adjustedAmplitude <= 1.6)
						{
							if (adjustedAmplitude < 0.1)
							{
								adjustedAmplitude = 0.1;
							}
						}
						else
						{
							adjustedAmplitude = 1.6;
						}
						if (adjustedAmplitude != currentAmplitude)
						{
							currentAmplitude = adjustedAmplitude;
							if (dutVoltagePeakPeak > targetAmplitude || dutVoltagePeakPeak < targetAmplitude * 0.5)
							{
								StatusBarHelper.SetStatusText("Adjusting amplitude");
								retryMeasurement = false;
							}
						}
						if (isCalibration || !AppSettings.Main.UseActivePlugIn)
						{
							continue;
						}
						int newShuntIndex = 2;
						double impedance = series.Items.First((DataItem dataItem) => (dataItem.Identity == "Impedance")).Value;
						_ = series.Items.First((DataItem dataItem) => (dataItem.Identity == "SeriesResistance")).Value;
						lastImpedance = impedance;
						if (impedance >= AppSettings.Main.Shunt1Limit)
						{
							if (impedance < AppSettings.Main.Shunt2Limit)
							{
								newShuntIndex = 1;
							}
						}
						else
						{
							newShuntIndex = 0;
						}
						if (shuntIndex != newShuntIndex && !shuntSwitched)
						{
							shuntIndex = newShuntIndex;
							retryMeasurement = false;
							shuntSwitched = true;
						}
					}
					if (this.measurementCompletedHandlers != null)
					{
						this.measurementCompletedHandlers(this, new MeasurementCompletedEventArgs(series));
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

	private List<double[]> AcquireAveragedSamples(double frequency, double sampleRate)
	{
		List<double[]> samplePairs = device.ReadAnalogInSamples(bufferSize, 2);
		double[] averagedSamples = new double[bufferSize];
		((IEnumerable<double>)samplePairs[1]).Max();
		((IEnumerable<double>)samplePairs[1]).Min();
		double averagingCount = 1.0;
		if (averagingCount > 1.0)
		{
			List<List<double[]>> capturedSampleSets = new List<List<double[]>>();
			capturedSampleSets.Add(samplePairs);
			for (int i = 1; (double)i < averagingCount; i++)
			{
				device.ConfigureAnalogInFrequency(sampleRate, bufferSize, 0.0);
				Thread.Sleep(20);
				capturedSampleSets.Add(device.ReadAnalogInSamples(bufferSize, 2));
				Thread.Sleep(20);
			}
			for (int j = 0; (double)j < averagingCount; j++)
			{
				for (int k = 0; k < bufferSize; k++)
				{
					averagedSamples[k] += capturedSampleSets[j][1][k];
				}
			}
			for (int l = 0; l < bufferSize; l++)
			{
				averagedSamples[l] /= averagingCount;
			}
		}
		else
		{
			averagedSamples = samplePairs[1];
		}
		return new List<double[]>
		{
			samplePairs[0],
			averagedSamples
		};
	}

	private double GetMaxSampleRate(double frequency, AcquisitionSpeed acquisitionSpeed)
	{
		double samplesPerPeriod = acquisitionSpeed switch
		{
			AcquisitionSpeed.High => 16.0, 
			AcquisitionSpeed.Medium => 32.0, 
			_ => 64.0, 
		};
		if (frequency < 10.0)
		{
			switch (acquisitionSpeed)
			{
			case AcquisitionSpeed.Low:
				samplesPerPeriod = 16.0;
				break;
			case AcquisitionSpeed.Medium:
				samplesPerPeriod = 8.0;
				break;
			case AcquisitionSpeed.High:
				samplesPerPeriod = 2.0;
				break;
			}
		}
		else if (frequency >= 100.0)
		{
			if (frequency < 1000.0)
			{
				switch (acquisitionSpeed)
				{
				case AcquisitionSpeed.Low:
					samplesPerPeriod = 64.0;
					break;
				case AcquisitionSpeed.Medium:
					samplesPerPeriod = 32.0;
					break;
				case AcquisitionSpeed.High:
					samplesPerPeriod = 8.0;
					break;
				}
			}
		}
		else
		{
			switch (acquisitionSpeed)
			{
			case AcquisitionSpeed.Low:
				samplesPerPeriod = 32.0;
				break;
			case AcquisitionSpeed.Medium:
				samplesPerPeriod = 16.0;
				break;
			case AcquisitionSpeed.High:
				samplesPerPeriod = 4.0;
				break;
			}
		}
		double sampleRate;
		for (sampleRate = (double)bufferSize * frequency / samplesPerPeriod; sampleRate > 100000000.0; sampleRate = (double)bufferSize * frequency / samplesPerPeriod)
		{
			samplesPerPeriod += 2.0;
		}
		return sampleRate;
	}

	private DataSeries ComputeSeriesFromSamples(double[] referenceSamples, double[] dutSamples, double sampleRate, double frequency)
	{
		int componentCount = 3;
		int sampleLength = referenceSamples.Length;
		double[,] referenceNormalMatrix = new double[3, 3];
		double[,] dutNormalMatrix = new double[3, 3];
		double[] referenceCoefficients = new double[3];
		double[] dutCoefficients = new double[3];
		double[] basisValues = new double[3];
		DataSeries series = new DataSeries();
		for (int i = 0; i < sampleLength; i++)
		{
			double samplePhase = (double)(i * 2) * Math.PI * frequency / sampleRate;
			basisValues[0] = Math.Cos(samplePhase);
			basisValues[1] = Math.Sin(samplePhase);
			basisValues[2] = 1.0;
			for (int j = 0; j < componentCount; j++)
			{
				for (int k = 0; k < componentCount; k++)
				{
					referenceNormalMatrix[j, k] += basisValues[j] * basisValues[k];
					dutNormalMatrix[j, k] += basisValues[j] * basisValues[k];
				}
				referenceCoefficients[j] += basisValues[j] * referenceSamples[i];
				dutCoefficients[j] += basisValues[j] * dutSamples[i];
			}
		}
		SolveLinearSystem(referenceNormalMatrix, referenceCoefficients, componentCount);
		SolveLinearSystem(dutNormalMatrix, dutCoefficients, componentCount);
		double referenceReal = referenceCoefficients[0];
		double referenceImaginary = 0.0 - referenceCoefficients[1];
		double dutReal = dutCoefficients[0];
		double dutImaginary = 0.0 - dutCoefficients[1];
		Complex dutVoltagePhasor = new Complex(dutReal, dutImaginary);
		Complex referenceVoltagePhasor = new Complex(referenceReal, referenceImaginary);
		if (isCalibration || !AppSettings.Main.UsePhaseCompensation)
		{
			dutVoltagePhasor /= (Complex)AppInfo.Gain;
		}
		else
		{
			dutVoltagePhasor = Complex.FromPolarCoordinates(dutVoltagePhasor.Magnitude / AppInfo.Gain, dutVoltagePhasor.Phase - MeasurementEngine.GetPhaseCompensation(frequency, shuntIndex, lastImpedance));
		}
		double referenceVoltageMagnitude = referenceVoltagePhasor.Magnitude;
		double dutVoltageMagnitude = dutVoltagePhasor.Magnitude;
		_ = AppInfo.Gain;
		referenceVoltageMagnitude = Math.Max(1E-06, referenceVoltageMagnitude);
		double referenceVoltageRms = referenceVoltageMagnitude * (1.0 / Math.Sqrt(2.0));
		double dutVoltageRms = dutVoltageMagnitude * (1.0 / Math.Sqrt(2.0));
		Complex voltageAcrossShunt = referenceVoltagePhasor - dutVoltagePhasor;
		Complex dutVoltage = dutVoltagePhasor;
		double shuntResistanceValue = shuntResistance;
		Complex currentPhasor = voltageAcrossShunt / shuntResistanceValue;
		Complex measuredImpedance = dutVoltage / currentPhasor;
		Complex uncalibratedImpedance = measuredImpedance;
		if (useCalibration)
		{
			measuredImpedance = MeasurementEngine.ApplyCalibration(frequency, measuredImpedance, shuntIndex, relayEnabled);
		}
		double angularFrequency = Math.PI * 2.0 * frequency;
		Complex admittance = 1 / measuredImpedance;
		double seriesResistance = Math.Abs(measuredImpedance.Real);
		double seriesReactance = Math.Abs(measuredImpedance.Imaginary);
		double seriesInductance = measuredImpedance.Imaginary / angularFrequency;
		double seriesCapacitance = -1.0 / (measuredImpedance.Imaginary * angularFrequency);
		double dissipationFactor = Math.Abs(measuredImpedance.Real / measuredImpedance.Imaginary);
		double parallelConductance = admittance.Real;
		double parallelSusceptance = admittance.Imaginary;
		double parallelResistance = 1.0 / parallelConductance;
		double parallelInductance = -1.0 / (angularFrequency * parallelSusceptance);
		double parallelCapacitance = parallelSusceptance / angularFrequency;
		double impedanceMagnitude = Complex.Abs(measuredImpedance);
		double currentMagnitude = Complex.Abs(currentPhasor);
		double qualityFactor = measuredImpedance.Imaginary / measuredImpedance.Real;
		double phaseDegrees = Math.Atan2(measuredImpedance.Imaginary, measuredImpedance.Real) * 180.0 / Math.PI;
		if (phaseDegrees >= -180.0)
		{
			if (phaseDegrees > 180.0)
			{
				phaseDegrees -= 360.0;
			}
		}
		else
		{
			phaseDegrees += 360.0;
		}
		series.Frequency = frequency;
		series.Items.Add(new DataItem(frequency, Complex.Abs(uncalibratedImpedance), "ImpedanceNoCal", "\u03a9", "|Z|", -1));
		series.Items.Add(new DataItem(frequency, frequency, "Frequency", "Hz", "Freq", 0));
		series.Items.Add(new DataItem(frequency, impedanceMagnitude, "Impedance", "\u03a9", "|Z|", 0));
		series.Items.Add(new DataItem(frequency, phaseDegrees, "Phase", "\u00b0", "Phase", 0));
		series.Items.Add(new DataItem(frequency, seriesResistance, "SeriesResistance", "\u03a9", "Rs", 1));
		series.Items.Add(new DataItem(frequency, seriesReactance, "SeriesReactance", "\u03a9", "Xs", 1));
		series.Items.Add(new DataItem(frequency, seriesInductance, "SeriesInductance", "H", "Ls", 1));
		series.Items.Add(new DataItem(frequency, seriesCapacitance, "SeriesCapacitance", "F", "Cs", 1));
		series.Items.Add(new DataItem(frequency, qualityFactor, "QSeriesInductance", string.Empty, "Q", 1));
		series.Items.Add(new DataItem(frequency, dissipationFactor, "DissipationFactor", string.Empty, "D", 1));
		series.Items.Add(new DataItem(frequency, parallelResistance, "ParallelResistance", "\u03a9", "Rp", 2));
		series.Items.Add(new DataItem(frequency, parallelConductance, "ParallelConductance", "S", "Gp", 2));
		series.Items.Add(new DataItem(frequency, parallelSusceptance, "ParallelSusceptance", "S", "Bp", 2));
		series.Items.Add(new DataItem(frequency, parallelInductance, "ParallelInductance", "H", "Lp", 2));
		series.Items.Add(new DataItem(frequency, parallelCapacitance, "ParallelCapacitance", "F", "Cp", 2));
		series.Items.Add(new DataItem(frequency, referenceVoltageMagnitude * 2.0, "RefVoltagePeakPeak", "Vpp", "Ref", 3));
		series.Items.Add(new DataItem(frequency, dutVoltageMagnitude * 2.0, "DutVoltagePeakPeak", "Vpp", "Dut", 3));
		series.Items.Add(new DataItem(frequency, currentMagnitude * 2.0, "CurrentPeakPeak", "App", "I", 3));
		series.Items.Add(new DataItem(frequency, shuntResistanceValue, "Shunt", "\u03a9", "Shunt", 3));
		series.Items.Add(new DataItem(frequency, measuredImpedance.Real, "ImpedanceReal", string.Empty, "Zreal", 4));
		series.Items.Add(new DataItem(frequency, measuredImpedance.Imaginary, "ImpedanceImaginary", string.Empty, "Z imag", 4));
		series.Items.Add(new DataItem(frequency, referenceVoltageRms, "RefVoltageRms", "Vrms", "Ref", 3));
		series.Items.Add(new DataItem(frequency, dutVoltageRms, "DutVoltageRms", "Vrms", "Dut", 3));
		series.Items.Add(new DataItem(frequency, referenceReal, "RefReal", string.Empty, "RefReal", 4));
		series.Items.Add(new DataItem(frequency, referenceImaginary, "RefImaginary", string.Empty, "RefImag", 4));
		series.Items.Add(new DataItem(frequency, dutReal, "dutReal", string.Empty, "DutReal", 4));
		series.Items.Add(new DataItem(frequency, dutImaginary, "dutImaginary", string.Empty, "DutImag", 4));
		return series;
	}

	private void SolveLinearSystem(double[,] matrix, double[] rightHandSide, int size)
	{
		for (int i = 0; i < size; i++)
		{
			double maxAbsoluteValue = 0.0;
			int pivotRow = i;
			for (int j = i; j < size; j++)
			{
				if (Math.Abs(matrix[j, i]) > maxAbsoluteValue)
				{
					maxAbsoluteValue = Math.Abs(matrix[j, i]);
					pivotRow = j;
				}
			}
			double temp;
			for (int k = i; k < size; k++)
			{
				temp = matrix[i, k];
				matrix[i, k] = matrix[pivotRow, k];
				matrix[pivotRow, k] = temp;
			}
			temp = rightHandSide[i];
			rightHandSide[i] = rightHandSide[pivotRow];
			rightHandSide[pivotRow] = temp;
			double factor = 1.0 / matrix[i, i];
			for (int l = 0; l < size; l++)
			{
				matrix[i, l] *= factor;
			}
			rightHandSide[i] *= factor;
			for (int m = 0; m < size; m++)
			{
				if (m != i)
				{
					factor = matrix[m, i];
					for (int n = 0; n < size; n++)
					{
						matrix[m, n] -= factor * matrix[i, n];
					}
					rightHandSide[m] -= factor * rightHandSide[i];
				}
			}
		}
	}
}
