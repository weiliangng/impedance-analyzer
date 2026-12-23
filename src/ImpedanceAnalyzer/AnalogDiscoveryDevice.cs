using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading;
using System.Windows.Forms;

internal class AnalogDiscoveryDevice : IDisposable
{
	private const string SystemChannelName = "SYS";

	private const string UsbChannelName = "USB";

	private const string PositiveSupplyChannelName = "V+";

	private const string NegativeSupplyChannelName = "V-";

	private const string AuxSupplyChannelName = "V+-";

	private const string AuxChannelName = "Aux";

	private int deviceHandle;

	private int systemChannelIndex = -1;

	private int systemVoltageNodeIndex = -1;

	private int systemCurrentNodeIndex = -1;

	private int systemTemperatureNodeIndex = -1;

	private int positiveSupplyChannelIndex = -1;

	private int positiveSupplyEnableNodeIndex = -1;

	private int positiveSupplyCurrentNodeIndex = -1;

	private int positiveSupplyVoltageNodeIndex = -1;

	private int negativeSupplyChannelIndex = -1;

	private int negativeSupplyEnableNodeIndex = -1;

	private int negativeSupplyCurrentNodeIndex = -1;

	private int negativeSupplyVoltageNodeIndex = -1;

	private int auxSupplyChannelIndex = -1;

	private int auxSupplyCurrentNodeIndex = -1;

	private int auxSupplyVoltageNodeIndex = -1;

	private double systemVoltage;

	private double systemCurrent;

	private double systemTemperature;

	private bool powerSupplyEnabled;

	private double auxVoltage;

	private double auxCurrent;

	private bool abortAcquisition;

	private int relayState;

	private int gainIndex = 1;

	private bool isDeviceConnected;

	private int deviceIndex = -1;

	private System.Windows.Forms.Timer devicePollTimer = new System.Windows.Forms.Timer();

	[CompilerGenerated]
	private EventHandler<DeviceErrorEventArgs> deviceErrorHandlers;

	[CompilerGenerated]
	private EventHandler<DeviceConnectedEventArgs> deviceConnectedHandlers;

	public double SystemVoltage => systemVoltage;

	public double SystemCurrent => systemCurrent;

	public double SystemTemperature => systemTemperature;

	public bool PowerSupplyEnabled => powerSupplyEnabled;

	public double AuxVoltage => auxVoltage;

	public double AuxCurrent => auxCurrent;

	public bool IsDeviceConnected => isDeviceConnected;

	public event EventHandler<DeviceErrorEventArgs> DeviceError
	{
		[CompilerGenerated]
		add
		{
			EventHandler<DeviceErrorEventArgs> eventHandler = this.deviceErrorHandlers;
			EventHandler<DeviceErrorEventArgs> eventHandler2;
			do
			{
				eventHandler2 = eventHandler;
				EventHandler<DeviceErrorEventArgs> value2 = (EventHandler<DeviceErrorEventArgs>)Delegate.Combine(((Delegate)eventHandler2), ((Delegate)value));
				eventHandler = Interlocked.CompareExchange(ref this.deviceErrorHandlers, value2, eventHandler2);
			}
			while ((object)eventHandler != eventHandler2);
		}
		[CompilerGenerated]
		remove
		{
			EventHandler<DeviceErrorEventArgs> eventHandler = this.deviceErrorHandlers;
			EventHandler<DeviceErrorEventArgs> eventHandler2;
			do
			{
				eventHandler2 = eventHandler;
				EventHandler<DeviceErrorEventArgs> value2 = (EventHandler<DeviceErrorEventArgs>)Delegate.Remove(((Delegate)eventHandler2), ((Delegate)value));
				eventHandler = Interlocked.CompareExchange(ref this.deviceErrorHandlers, value2, eventHandler2);
			}
			while ((object)eventHandler != eventHandler2);
		}
	}

	public event EventHandler<DeviceConnectedEventArgs> DeviceConnected
	{
		[CompilerGenerated]
		add
		{
			EventHandler<DeviceConnectedEventArgs> eventHandler = this.deviceConnectedHandlers;
			EventHandler<DeviceConnectedEventArgs> eventHandler2;
			do
			{
				eventHandler2 = eventHandler;
				EventHandler<DeviceConnectedEventArgs> value2 = (EventHandler<DeviceConnectedEventArgs>)Delegate.Combine(((Delegate)eventHandler2), ((Delegate)value));
				eventHandler = Interlocked.CompareExchange(ref this.deviceConnectedHandlers, value2, eventHandler2);
			}
			while ((object)eventHandler != eventHandler2);
		}
		[CompilerGenerated]
		remove
		{
			EventHandler<DeviceConnectedEventArgs> eventHandler = this.deviceConnectedHandlers;
			EventHandler<DeviceConnectedEventArgs> eventHandler2;
			do
			{
				eventHandler2 = eventHandler;
				EventHandler<DeviceConnectedEventArgs> value2 = (EventHandler<DeviceConnectedEventArgs>)Delegate.Remove(((Delegate)eventHandler2), ((Delegate)value));
				eventHandler = Interlocked.CompareExchange(ref this.deviceConnectedHandlers, value2, eventHandler2);
			}
			while ((object)eventHandler != eventHandler2);
		}
	}

	public AnalogDiscoveryDevice(int deviceIndexValue = -1)
	{
		deviceIndex = deviceIndexValue;
		devicePollTimer.Interval = 1000;
		devicePollTimer.Tick += ((EventHandler)OnDevicePollTimerTick);
		devicePollTimer.Start();
	}

	private bool TryOpenDevice()
	{
		if (!DwfDevice.FDwfDeviceOpen(deviceIndex, ref deviceHandle))
		{
			return false;
		}
		DisableAnalogOut(-1);
		QueryAndMapChannelNodes();
		return true;
	}

	private void OnDevicePollTimerTick(object sender, EventArgs e)
	{
		if (!isDeviceConnected)
		{
			isDeviceConnected = TryOpenDevice();
			if (isDeviceConnected && this.deviceConnectedHandlers != null)
			{
				this.deviceConnectedHandlers(this, new DeviceConnectedEventArgs());
			}
		}
	}

	public void SetRelay(bool relayEnabled)
	{
		if (relayEnabled)
		{
			relayState = 1;
		}
		else
		{
			relayState = 0;
		}
		uint outputMask = (uint)relayState + (uint)Math.Pow(2.0, ((double)gainIndex));
		SetDigitalOutputs(outputMask);
	}

	public void SetAnalogInRange(int channelIndex, double rangeVolts)
	{
		bool lockTaken = false;
		try
		{
			Monitor.Enter(((object)this), ref lockTaken);
			DwfAnalogIn.FDwfAnalogInChannelRangeSet(deviceHandle, channelIndex, rangeVolts);
		}
		finally
		{
			if (lockTaken)
			{
				Monitor.Exit(((object)this));
			}
		}
	}

	public void SetCalibrationGain(int newGainIndex)
	{
		gainIndex = newGainIndex;
		uint outputMask = (uint)relayState + (uint)Math.Pow(2.0, ((double)gainIndex));
		SetDigitalOutputs(outputMask);
	}

	public void ConfigureDigitalOutputs(uint outputMask)
	{
		DwfDigitalIo.FDwfDigitalIOReset(deviceHandle);
		DwfDigitalIo.FDwfDigitalIOOutputEnableSet(deviceHandle, outputMask);
	}

	public void SetDigitalOutputs(uint outputMask)
	{
		DwfDigitalIo.FDwfDigitalIOOutputSet(deviceHandle, outputMask);
	}

	private void GetPowerSupplyStatus(out bool ioEnabled, out double voltage, out double current)
	{
		ioEnabled = false;
		voltage = 0.0;
		current = 0.0;
		if (!DwfAnalogIo.FDwfAnalogIOEnableGet(deviceHandle, ref ioEnabled))
		{
			ThrowDeviceError("RetrievePowerSupplyStatus");
		}
		if (!DwfAnalogIo.FDwfAnalogIOStatus(deviceHandle))
		{
			ThrowDeviceError("RetrievePowerSupplyStatus");
		}
		if (!DwfAnalogIo.FDwfAnalogIOChannelNodeStatus(deviceHandle, auxSupplyChannelIndex, auxSupplyVoltageNodeIndex, ref voltage))
		{
			ThrowDeviceError("RetrievePowerSupplyStatus");
		}
		if (!DwfAnalogIo.FDwfAnalogIOChannelNodeStatus(deviceHandle, auxSupplyChannelIndex, auxSupplyCurrentNodeIndex, ref current))
		{
			ThrowDeviceError("RetrievePowerSupplyStatus");
		}
	}

	private void ThrowDeviceError(string operationName)
	{
		StringBuilder errorMessage = new StringBuilder();
		DwfDevice.FDwfGetLastErrorMsg(errorMessage);
		if (isDeviceConnected)
		{
			isDeviceConnected = false;
			if (this.deviceErrorHandlers != null)
			{
				this.deviceErrorHandlers(this, new DeviceErrorEventArgs((operationName + ": " + ((object)errorMessage).ToString().TrimEnd((new char[2] { '\r', '\n' })))));
			}
		}
		throw new AnalogDiscoveryException(("Please make sure Analog Discovery is connected " + ((object)errorMessage).ToString().TrimEnd((new char[2] { '\r', '\n' }))));
	}

	public void EnableDefaultPowerSupplies()
	{
		ConfigurePowerSupplies(5.0, 0.05, positiveEnabled: true, -5.0, 0.05, negativeEnabled: true, ioEnabled: true);
	}

	public void ConfigurePowerSupplies(double positiveVoltage, double positiveCurrentLimit, bool positiveEnabled, double negativeVoltage, double negativeCurrentLimit, bool negativeEnabled, bool ioEnabled)
	{
		bool lockTaken = false;
		try
		{
			Monitor.Enter(((object)this), ref lockTaken);
			if (!DwfAnalogIo.FDwfAnalogIOChannelNodeSet(deviceHandle, positiveSupplyChannelIndex, positiveSupplyEnableNodeIndex, 5.0))
			{
				ThrowDeviceError("EnablePowerSupply");
			}
			DwfAnalogIo.FDwfAnalogIOChannelNodeSet(deviceHandle, positiveSupplyChannelIndex, positiveSupplyEnableNodeIndex, Convert.ToDouble(positiveEnabled));
			DwfAnalogIo.FDwfAnalogIOChannelNodeSet(deviceHandle, positiveSupplyChannelIndex, positiveSupplyVoltageNodeIndex, positiveVoltage);
			DwfAnalogIo.FDwfAnalogIOChannelNodeSet(deviceHandle, positiveSupplyChannelIndex, positiveSupplyCurrentNodeIndex, positiveCurrentLimit);
			DwfAnalogIo.FDwfAnalogIOChannelNodeSet(deviceHandle, negativeSupplyChannelIndex, negativeSupplyEnableNodeIndex, Convert.ToDouble(negativeEnabled));
			DwfAnalogIo.FDwfAnalogIOChannelNodeSet(deviceHandle, negativeSupplyChannelIndex, negativeSupplyVoltageNodeIndex, negativeVoltage);
			DwfAnalogIo.FDwfAnalogIOChannelNodeSet(deviceHandle, negativeSupplyChannelIndex, negativeSupplyCurrentNodeIndex, negativeCurrentLimit);
			DwfAnalogIo.FDwfAnalogIOEnableSet(deviceHandle, ioEnabled);
		}
		finally
		{
			if (lockTaken)
			{
				Monitor.Exit(((object)this));
			}
		}
	}

	public void DisablePowerSupplies()
	{
		bool lockTaken = false;
		try
		{
			Monitor.Enter(((object)this), ref lockTaken);
			if (!DwfAnalogIo.FDwfAnalogIOEnableSet(deviceHandle, enable: false))
			{
				ThrowDeviceError("DisablePowerSupply");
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

	private void GetDeviceStatus(out double systemVoltageValue, out double systemCurrentValue, out double systemTemperatureValue)
	{
		bool lockTaken = false;
		try
		{
			Monitor.Enter(((object)this), ref lockTaken);
			systemVoltageValue = 0.0;
			systemCurrentValue = 0.0;
			systemTemperatureValue = 0.0;
			if (!DwfAnalogIo.FDwfAnalogIOStatus(deviceHandle))
			{
				ThrowDeviceError("RetrieveDeviceStatus");
			}
			DwfAnalogIo.FDwfAnalogIOChannelNodeStatus(deviceHandle, systemChannelIndex, systemVoltageNodeIndex, ref systemVoltageValue);
			DwfAnalogIo.FDwfAnalogIOChannelNodeStatus(deviceHandle, systemChannelIndex, systemCurrentNodeIndex, ref systemCurrentValue);
			DwfAnalogIo.FDwfAnalogIOChannelNodeStatus(deviceHandle, systemChannelIndex, systemTemperatureNodeIndex, ref systemTemperatureValue);
		}
		finally
		{
			if (lockTaken)
			{
				Monitor.Exit(((object)this));
			}
		}
	}

	public void ConfigureAnalogIn(int channelIndex, double rangeVolts, double offsetVolts, double sampleRate, int bufferSizeValue, int triggerChannel, double triggerLevel)
	{
		bool lockTaken = false;
		try
		{
			Monitor.Enter(((object)this), ref lockTaken);
			if (!DwfAnalogIn.FDwfAnalogInChannelRangeSet(deviceHandle, channelIndex, rangeVolts))
			{
				ThrowDeviceError("PrepareAcquisition");
			}
			DwfAnalogIn.FDwfAnalogInChannelOffsetSet(deviceHandle, channelIndex, offsetVolts);
			DwfAnalogIn.FDwfAnalogInFrequencySet(deviceHandle, sampleRate);
			DwfAnalogIn.FDwfAnalogInBufferSizeSet(deviceHandle, bufferSizeValue);
			DwfAnalogIn.FDwfAnalogInTriggerSourceSet(deviceHandle, DwfAnalogIn.DwfTriggerSource.DetectorAnalogIn);
			DwfAnalogIn.FDwfAnalogInTriggerAutoTimeoutSet(deviceHandle, 10.0);
			DwfAnalogIn.FDwfAnalogInTriggerChannelSet(deviceHandle, triggerChannel);
			DwfAnalogIn.FDwfAnalogInTriggerTypeSet(deviceHandle, DwfAnalogIn.DwfTriggerType.Edge);
			DwfAnalogIn.FDwfAnalogInTriggerLevelSet(deviceHandle, triggerLevel);
			DwfAnalogIn.FDwfAnalogInTriggerConditionSet(deviceHandle, DwfAnalogIn.DwfTriggerSlope.RisingPositive);
			Thread.Sleep(2000);
		}
		finally
		{
			if (lockTaken)
			{
				Monitor.Exit(((object)this));
			}
		}
		abortAcquisition = false;
	}

	public void AbortAcquisition()
	{
		abortAcquisition = true;
	}

	public double ConfigureAnalogInFrequency(double frequency, int bufferSizeValue, double triggerLevel)
	{
		bool lockTaken = false;
		try
		{
			Monitor.Enter(((object)this), ref lockTaken);
			if (!DwfAnalogIn.FDwfAnalogInFrequencySet(deviceHandle, frequency))
			{
				ThrowDeviceError("UpdateAcquisition");
			}
			DwfAnalogIn.FDwfAnalogInBufferSizeSet(deviceHandle, bufferSizeValue);
			double configuredFrequency = 0.0;
			DwfAnalogIn.FDwfAnalogInFrequencyGet(deviceHandle, ref configuredFrequency);
			DwfAnalogIn.FDwfAnalogInTriggerSourceSet(deviceHandle, DwfAnalogIn.DwfTriggerSource.DetectorAnalogIn);
			DwfAnalogIn.FDwfAnalogInTriggerAutoTimeoutSet(deviceHandle, 10.0);
			DwfAnalogIn.FDwfAnalogInTriggerChannelSet(deviceHandle, 0);
			DwfAnalogIn.FDwfAnalogInTriggerTypeSet(deviceHandle, DwfAnalogIn.DwfTriggerType.Edge);
			DwfAnalogIn.FDwfAnalogInTriggerLevelSet(deviceHandle, triggerLevel);
			DwfAnalogIn.FDwfAnalogInTriggerConditionSet(deviceHandle, DwfAnalogIn.DwfTriggerSlope.RisingPositive);
			Thread.Sleep(20);
			return configuredFrequency;
		}
		finally
		{
			if (lockTaken)
			{
				Monitor.Exit(((object)this));
			}
		}
	}

	public List<double[]> ReadAnalogInSamples(int bufferSizeValue, int channelCount)
	{
		if (channelCount >= 1 && channelCount <= 2)
		{
			if (bufferSizeValue <= 0 || bufferSizeValue > 16384)
			{
				throw new ArgumentException("bufferSize");
			}
			bool lockTaken = false;
			try
			{
				Monitor.Enter(((object)this), ref lockTaken);
				List<double[]> channelSamples = new List<double[]>();
				if (!DwfAnalogIn.FDwfAnalogInConfigure(deviceHandle, reconfigure: true, start: true))
				{
					ThrowDeviceError("StartAcquisition");
				}
				DwfAnalogIn.DwfState dwfState = DwfAnalogIn.DwfState.Wait;
				do
				{
					DwfAnalogIn.FDwfAnalogInStatus(deviceHandle, readData: true, ref dwfState);
				}
				while ((dwfState != DwfAnalogIn.DwfState.Done) | abortAcquisition);
				for (int i = 0; i < channelCount; i++)
				{
					double[] channelData = new double[bufferSizeValue];
					DwfAnalogIn.FDwfAnalogInStatusData(deviceHandle, i, channelData, channelData.Length);
					channelSamples.Add(channelData);
				}
				return channelSamples;
			}
			finally
			{
				if (lockTaken)
				{
					Monitor.Exit(((object)this));
				}
			}
		}
		throw new ArgumentException("channels");
	}

	public double ConfigureAnalogOut(int channelIndex, DwfAnalogOut.DwfFunction waveformFunction, double frequency, double amplitude, double offsetVolts)
	{
		bool lockTaken = false;
		try
		{
			Monitor.Enter(((object)this), ref lockTaken);
			if (!DwfAnalogOut.FDwfAnalogOutNodeEnableSet_1(deviceHandle, channelIndex, DwfAnalogOut.DwfAnalogOutNode.Carrier, enable: true))
			{
				ThrowDeviceError("SetAnalogOutSimple");
			}
			DwfAnalogOut.FDwfAnalogOutNodeFunctionSet(deviceHandle, channelIndex, DwfAnalogOut.DwfAnalogOutNode.Carrier, waveformFunction);
			DwfAnalogOut.FDwfAnalogOutNodeFrequencySet(deviceHandle, channelIndex, DwfAnalogOut.DwfAnalogOutNode.Carrier, frequency);
			DwfAnalogOut.FDwfAnalogOutNodeAmplitudeSet(deviceHandle, channelIndex, DwfAnalogOut.DwfAnalogOutNode.Carrier, amplitude);
			DwfAnalogOut.FDwfAnalogOutNodeOffsetSet(deviceHandle, channelIndex, DwfAnalogOut.DwfAnalogOutNode.Carrier, offsetVolts);
			double configuredFrequency = 0.0;
			DwfAnalogOut.FDwfAnalogOutNodeFrequencyGet(deviceHandle, channelIndex, DwfAnalogOut.DwfAnalogOutNode.Carrier, ref configuredFrequency);
			return configuredFrequency;
		}
		finally
		{
			if (lockTaken)
			{
				Monitor.Exit(((object)this));
			}
		}
	}

	public double UpdateAnalogOut(int channelIndex, double amplitude, double frequency)
	{
		bool lockTaken = false;
		try
		{
			Monitor.Enter(((object)this), ref lockTaken);
			if (!DwfAnalogOut.FDwfAnalogOutConfigure(deviceHandle, channelIndex, start: false))
			{
				ThrowDeviceError("UpdateAnalogOutSimple");
			}
			DwfAnalogOut.FDwfAnalogOutNodeFrequencySet(deviceHandle, channelIndex, DwfAnalogOut.DwfAnalogOutNode.Carrier, frequency);
			DwfAnalogOut.FDwfAnalogOutNodeAmplitudeSet(deviceHandle, channelIndex, DwfAnalogOut.DwfAnalogOutNode.Carrier, amplitude);
			double configuredFrequency = 0.0;
			DwfAnalogOut.FDwfAnalogOutNodeFrequencyGet(deviceHandle, channelIndex, DwfAnalogOut.DwfAnalogOutNode.Carrier, ref configuredFrequency);
			DwfAnalogOut.FDwfAnalogOutConfigure(deviceHandle, channelIndex, start: true);
			Thread.Sleep(20);
			return configuredFrequency;
		}
		finally
		{
			if (lockTaken)
			{
				Monitor.Exit(((object)this));
			}
		}
	}

	public void EnableAnalogOut(int channelIndex)
	{
		bool lockTaken = false;
		try
		{
			Monitor.Enter(((object)this), ref lockTaken);
			if (!DwfAnalogOut.FDwfAnalogOutConfigure(deviceHandle, channelIndex, start: true))
			{
				ThrowDeviceError("EnableAnalogOut");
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

	public void DisableAnalogOut(int channelIndex)
	{
		bool lockTaken = false;
		try
		{
			Monitor.Enter(((object)this), ref lockTaken);
			if (!DwfAnalogOut.FDwfAnalogOutConfigure(deviceHandle, channelIndex, start: false))
			{
				ThrowDeviceError("DisableAnalogOut");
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

	public void Dispose()
	{
		DwfDevice.FDwfDeviceClose(deviceHandle);
	}

	public List<double[]> AcquireAveragedSamples(int channelCount, double frequency, int bufferSizeValue, int averageCount)
	{
		List<double[]> samplePairs = null;
		double[] averagedSamples = null;
		samplePairs = ReadAnalogInSamples(bufferSizeValue, channelCount);
		averagedSamples = new double[bufferSizeValue];
		if (averageCount > 1)
		{
			((IEnumerable<double>)samplePairs[1]).Max();
			((IEnumerable<double>)samplePairs[1]).Min();
		}
		if (averageCount > 1)
		{
			List<List<double[]>> capturedSampleSets = new List<List<double[]>>();
			capturedSampleSets.Add(samplePairs);
			for (int i = 1; i < averageCount; i++)
			{
				ConfigureAnalogInFrequency(frequency, bufferSizeValue, 0.0);
				Thread.Sleep(20);
				capturedSampleSets.Add(ReadAnalogInSamples(bufferSizeValue, channelCount));
				Thread.Sleep(20);
			}
			for (int j = 0; j < averageCount; j++)
			{
				for (int k = 0; k < bufferSizeValue; k++)
				{
					averagedSamples[k] += capturedSampleSets[j][1][k];
				}
			}
			for (int l = 0; l < bufferSizeValue; l++)
			{
				averagedSamples[l] /= averageCount;
			}
		}
		else if (samplePairs.Count > 1)
		{
			averagedSamples = samplePairs[1];
		}
		return new List<double[]>
		{
			samplePairs[0],
			averagedSamples
		};
	}

	public double GetMaxSampleRate(double frequency, int bufferSizeValue)
	{
		double samplesPerPeriod = 32.0;
		if (frequency >= 10.0)
		{
			if (frequency < 100.0)
			{
				samplesPerPeriod = 16.0;
			}
			else if (frequency < 1000.0)
			{
				samplesPerPeriod = 32.0;
			}
		}
		else
		{
			samplesPerPeriod = 8.0;
		}
		double sampleRate = (double)bufferSizeValue * frequency / samplesPerPeriod;
		if (sampleRate > 100000000.0)
		{
			sampleRate = 100000000.0;
		}
		return sampleRate;
	}

	private void QueryAndMapChannelNodes()
	{
		int channelCount = 0;
		if (!DwfAnalogIo.FDwfAnalogIOChannelCount(deviceHandle, ref channelCount))
		{
			ThrowDeviceError("QueryAndMapChannelNodes");
		}
		for (int i = 0; i < channelCount; i++)
		{
			DwfAnalogIo.FDwfAnalogIOStatus(deviceHandle);
			int nodeCount = 0;
			StringBuilder channelNameBuffer = new StringBuilder();
			StringBuilder channelLabelBuffer = new StringBuilder();
			DwfAnalogIo.FDwfAnalogIOChannelName(deviceHandle, i, channelNameBuffer, channelLabelBuffer);
			DwfAnalogIo.FDwfAnalogIOChannelInfo(deviceHandle, i, ref nodeCount);
			string channelIdentifier = ((object)channelLabelBuffer).ToString();
			if (!(channelIdentifier == "SYS"))
			{
				if (!(channelIdentifier == "USB"))
				{
					if ((channelIdentifier == "V+"))
					{
						positiveSupplyChannelIndex = i;
					}
					else if (!(channelIdentifier == "V-"))
					{
						if ((channelIdentifier == "V+-"))
						{
							auxSupplyChannelIndex = i;
						}
						else if ((channelIdentifier == "Aux"))
						{
							auxSupplyChannelIndex = i;
						}
					}
					else
					{
						negativeSupplyChannelIndex = i;
					}
				}
				else
				{
					systemChannelIndex = i;
				}
			}
			else
			{
				systemChannelIndex = i;
			}
			for (int j = 0; j < nodeCount; j++)
			{
				StringBuilder nodeNameBuffer = new StringBuilder();
				StringBuilder nodeLabelBuffer = new StringBuilder();
				DwfAnalogIo.FDwfAnalogIOChannelNodeName(deviceHandle, i, j, nodeNameBuffer, nodeLabelBuffer);
				if (i != systemChannelIndex)
				{
					if (i != positiveSupplyChannelIndex)
					{
						if (i != negativeSupplyChannelIndex)
						{
							if (i != auxSupplyChannelIndex)
							{
								continue;
							}
							if (!(((object)nodeNameBuffer).ToString() == "Voltage"))
							{
								if ((((object)nodeNameBuffer).ToString() == "Current"))
								{
									auxSupplyCurrentNodeIndex = j;
								}
							}
							else
							{
								auxSupplyVoltageNodeIndex = j;
							}
						}
						else if ((((object)nodeNameBuffer).ToString() == "Enable"))
						{
							negativeSupplyEnableNodeIndex = j;
						}
						else if (!(((object)nodeNameBuffer).ToString() == "Current"))
						{
							if ((((object)nodeNameBuffer).ToString() == "Voltage"))
							{
								negativeSupplyVoltageNodeIndex = j;
							}
						}
						else
						{
							negativeSupplyCurrentNodeIndex = j;
						}
					}
					else if ((((object)nodeNameBuffer).ToString() == "Enable"))
					{
						positiveSupplyEnableNodeIndex = j;
					}
					else if ((((object)nodeNameBuffer).ToString() == "Current"))
					{
						positiveSupplyCurrentNodeIndex = j;
					}
					else if ((((object)nodeNameBuffer).ToString() == "Voltage"))
					{
						positiveSupplyVoltageNodeIndex = j;
					}
				}
				else if (!(((object)nodeNameBuffer).ToString() == "Voltage"))
				{
					if (!(((object)nodeNameBuffer).ToString() == "Current"))
					{
						if ((((object)nodeNameBuffer).ToString() == "Temperature"))
						{
							systemTemperatureNodeIndex = j;
						}
					}
					else
					{
						systemCurrentNodeIndex = j;
					}
				}
				else
				{
					systemVoltageNodeIndex = j;
				}
			}
		}
	}
}
