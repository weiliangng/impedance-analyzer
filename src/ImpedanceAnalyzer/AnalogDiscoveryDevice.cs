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

	public AnalogDiscoveryDevice(int int_0 = -1)
	{
		deviceIndex = int_0;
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

	public void SetRelay(bool bool_0)
	{
		if (bool_0)
		{
			relayState = 1;
		}
		else
		{
			relayState = 0;
		}
		uint uint_ = (uint)relayState + (uint)Math.Pow(2.0, ((double)gainIndex));
		SetDigitalOutputs(uint_);
	}

	public void SetAnalogInRange(int int_0, double double_0)
	{
		bool bool_ = false;
		try
		{
			Monitor.Enter(((object)this), ref bool_);
			DwfAnalogIn.FDwfAnalogInChannelRangeSet(deviceHandle, int_0, double_0);
		}
		finally
		{
			if (bool_)
			{
				Monitor.Exit(((object)this));
			}
		}
	}

	public void SetCalibrationGain(int int_0)
	{
		gainIndex = int_0;
		uint uint_ = (uint)relayState + (uint)Math.Pow(2.0, ((double)gainIndex));
		SetDigitalOutputs(uint_);
	}

	public void ConfigureDigitalOutputs(uint uint_0)
	{
		DwfDigitalIo.FDwfDigitalIOReset(deviceHandle);
		DwfDigitalIo.FDwfDigitalIOOutputEnableSet(deviceHandle, uint_0);
	}

	public void SetDigitalOutputs(uint uint_0)
	{
		DwfDigitalIo.FDwfDigitalIOOutputSet(deviceHandle, uint_0);
	}

	private void GetPowerSupplyStatus(out bool bool_0, out double double_0, out double double_1)
	{
		bool_0 = false;
		double_0 = 0.0;
		double_1 = 0.0;
		if (!DwfAnalogIo.FDwfAnalogIOEnableGet(deviceHandle, ref bool_0))
		{
			ThrowDeviceError("RetrievePowerSupplyStatus");
		}
		if (!DwfAnalogIo.FDwfAnalogIOStatus(deviceHandle))
		{
			ThrowDeviceError("RetrievePowerSupplyStatus");
		}
		if (!DwfAnalogIo.FDwfAnalogIOChannelNodeStatus(deviceHandle, auxSupplyChannelIndex, auxSupplyVoltageNodeIndex, ref double_0))
		{
			ThrowDeviceError("RetrievePowerSupplyStatus");
		}
		if (!DwfAnalogIo.FDwfAnalogIOChannelNodeStatus(deviceHandle, auxSupplyChannelIndex, auxSupplyCurrentNodeIndex, ref double_1))
		{
			ThrowDeviceError("RetrievePowerSupplyStatus");
		}
	}

	private void ThrowDeviceError(string string_0)
	{
		StringBuilder stringBuilder = new StringBuilder();
		DwfDevice.FDwfGetLastErrorMsg(stringBuilder);
		if (isDeviceConnected)
		{
			isDeviceConnected = false;
			if (this.deviceErrorHandlers != null)
			{
				this.deviceErrorHandlers(this, new DeviceErrorEventArgs((string_0 + ": " + ((object)stringBuilder).ToString().TrimEnd((new char[2] { '\r', '\n' })))));
			}
		}
		throw new AnalogDiscoveryException(("Please make sure Analog Discovery is connected " + ((object)stringBuilder).ToString().TrimEnd((new char[2] { '\r', '\n' }))));
	}

	public void EnableDefaultPowerSupplies()
	{
		ConfigurePowerSupplies(5.0, 0.05, bool_0: true, -5.0, 0.05, bool_1: true, bool_2: true);
	}

	public void ConfigurePowerSupplies(double double_0, double double_1, bool bool_0, double double_2, double double_3, bool bool_1, bool bool_2)
	{
		bool bool_3 = false;
		try
		{
			Monitor.Enter(((object)this), ref bool_3);
			if (!DwfAnalogIo.FDwfAnalogIOChannelNodeSet(deviceHandle, positiveSupplyChannelIndex, positiveSupplyEnableNodeIndex, 5.0))
			{
				ThrowDeviceError("EnablePowerSupply");
			}
			DwfAnalogIo.FDwfAnalogIOChannelNodeSet(deviceHandle, positiveSupplyChannelIndex, positiveSupplyEnableNodeIndex, Convert.ToDouble(bool_0));
			DwfAnalogIo.FDwfAnalogIOChannelNodeSet(deviceHandle, positiveSupplyChannelIndex, positiveSupplyVoltageNodeIndex, double_0);
			DwfAnalogIo.FDwfAnalogIOChannelNodeSet(deviceHandle, positiveSupplyChannelIndex, positiveSupplyCurrentNodeIndex, double_1);
			DwfAnalogIo.FDwfAnalogIOChannelNodeSet(deviceHandle, negativeSupplyChannelIndex, negativeSupplyEnableNodeIndex, Convert.ToDouble(bool_1));
			DwfAnalogIo.FDwfAnalogIOChannelNodeSet(deviceHandle, negativeSupplyChannelIndex, negativeSupplyVoltageNodeIndex, double_2);
			DwfAnalogIo.FDwfAnalogIOChannelNodeSet(deviceHandle, negativeSupplyChannelIndex, negativeSupplyCurrentNodeIndex, double_3);
			DwfAnalogIo.FDwfAnalogIOEnableSet(deviceHandle, bool_2);
		}
		finally
		{
			if (bool_3)
			{
				Monitor.Exit(((object)this));
			}
		}
	}

	public void DisablePowerSupplies()
	{
		bool bool_ = false;
		try
		{
			Monitor.Enter(((object)this), ref bool_);
			if (!DwfAnalogIo.FDwfAnalogIOEnableSet(deviceHandle, enable: false))
			{
				ThrowDeviceError("DisablePowerSupply");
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

	private void GetDeviceStatus(out double double_0, out double double_1, out double double_2)
	{
		bool bool_ = false;
		try
		{
			Monitor.Enter(((object)this), ref bool_);
			double_0 = 0.0;
			double_1 = 0.0;
			double_2 = 0.0;
			if (!DwfAnalogIo.FDwfAnalogIOStatus(deviceHandle))
			{
				ThrowDeviceError("RetrieveDeviceStatus");
			}
			DwfAnalogIo.FDwfAnalogIOChannelNodeStatus(deviceHandle, systemChannelIndex, systemVoltageNodeIndex, ref double_0);
			DwfAnalogIo.FDwfAnalogIOChannelNodeStatus(deviceHandle, systemChannelIndex, systemCurrentNodeIndex, ref double_1);
			DwfAnalogIo.FDwfAnalogIOChannelNodeStatus(deviceHandle, systemChannelIndex, systemTemperatureNodeIndex, ref double_2);
		}
		finally
		{
			if (bool_)
			{
				Monitor.Exit(((object)this));
			}
		}
	}

	public void ConfigureAnalogIn(int int_0, double double_0, double double_1, double double_2, int int_1, int int_2, double double_3)
	{
		bool bool_ = false;
		try
		{
			Monitor.Enter(((object)this), ref bool_);
			if (!DwfAnalogIn.FDwfAnalogInChannelRangeSet(deviceHandle, int_0, double_0))
			{
				ThrowDeviceError("PrepareAcquisition");
			}
			DwfAnalogIn.FDwfAnalogInChannelOffsetSet(deviceHandle, int_0, double_1);
			DwfAnalogIn.FDwfAnalogInFrequencySet(deviceHandle, double_2);
			DwfAnalogIn.FDwfAnalogInBufferSizeSet(deviceHandle, int_1);
			DwfAnalogIn.FDwfAnalogInTriggerSourceSet(deviceHandle, DwfAnalogIn.DwfTriggerSource.DetectorAnalogIn);
			DwfAnalogIn.FDwfAnalogInTriggerAutoTimeoutSet(deviceHandle, 10.0);
			DwfAnalogIn.FDwfAnalogInTriggerChannelSet(deviceHandle, int_2);
			DwfAnalogIn.FDwfAnalogInTriggerTypeSet(deviceHandle, DwfAnalogIn.DwfTriggerType.Edge);
			DwfAnalogIn.FDwfAnalogInTriggerLevelSet(deviceHandle, double_3);
			DwfAnalogIn.FDwfAnalogInTriggerConditionSet(deviceHandle, DwfAnalogIn.DwfTriggerSlope.RisingPositive);
			Thread.Sleep(2000);
		}
		finally
		{
			if (bool_)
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

	public double ConfigureAnalogInFrequency(double double_0, int int_0, double double_1)
	{
		bool bool_ = false;
		try
		{
			Monitor.Enter(((object)this), ref bool_);
			if (!DwfAnalogIn.FDwfAnalogInFrequencySet(deviceHandle, double_0))
			{
				ThrowDeviceError("UpdateAcquisition");
			}
			DwfAnalogIn.FDwfAnalogInBufferSizeSet(deviceHandle, int_0);
			double double_2 = 0.0;
			DwfAnalogIn.FDwfAnalogInFrequencyGet(deviceHandle, ref double_2);
			DwfAnalogIn.FDwfAnalogInTriggerSourceSet(deviceHandle, DwfAnalogIn.DwfTriggerSource.DetectorAnalogIn);
			DwfAnalogIn.FDwfAnalogInTriggerAutoTimeoutSet(deviceHandle, 10.0);
			DwfAnalogIn.FDwfAnalogInTriggerChannelSet(deviceHandle, 0);
			DwfAnalogIn.FDwfAnalogInTriggerTypeSet(deviceHandle, DwfAnalogIn.DwfTriggerType.Edge);
			DwfAnalogIn.FDwfAnalogInTriggerLevelSet(deviceHandle, double_1);
			DwfAnalogIn.FDwfAnalogInTriggerConditionSet(deviceHandle, DwfAnalogIn.DwfTriggerSlope.RisingPositive);
			Thread.Sleep(20);
			return double_2;
		}
		finally
		{
			if (bool_)
			{
				Monitor.Exit(((object)this));
			}
		}
	}

	public List<double[]> ReadAnalogInSamples(int int_0, int int_1)
	{
		if (int_1 >= 1 && int_1 <= 2)
		{
			if (int_0 <= 0 || int_0 > 16384)
			{
				throw new ArgumentException("bufferSize");
			}
			bool bool_ = false;
			try
			{
				Monitor.Enter(((object)this), ref bool_);
				List<double[]> list = new List<double[]>();
				if (!DwfAnalogIn.FDwfAnalogInConfigure(deviceHandle, reconfigure: true, start: true))
				{
					ThrowDeviceError("StartAcquisition");
				}
				DwfAnalogIn.DwfState bSQXkokPInMadItsfuafPruhaFrM_ = DwfAnalogIn.DwfState.Wait;
				do
				{
					DwfAnalogIn.FDwfAnalogInStatus(deviceHandle, readData: true, ref bSQXkokPInMadItsfuafPruhaFrM_);
				}
				while ((bSQXkokPInMadItsfuafPruhaFrM_ != DwfAnalogIn.DwfState.Done) | abortAcquisition);
				for (int i = 0; i < int_1; i++)
				{
					double[] array = new double[int_0];
					DwfAnalogIn.FDwfAnalogInStatusData(deviceHandle, i, array, array.Length);
					list.Add(array);
				}
				return list;
			}
			finally
			{
				if (bool_)
				{
					Monitor.Exit(((object)this));
				}
			}
		}
		throw new ArgumentException("channels");
	}

	public double ConfigureAnalogOut(int int_0, DwfAnalogOut.DwfFunction hoaTTbbgDOyfwwFECqiPxDhVdcax_0, double double_0, double double_1, double double_2)
	{
		bool bool_ = false;
		try
		{
			Monitor.Enter(((object)this), ref bool_);
			if (!DwfAnalogOut.FDwfAnalogOutNodeEnableSet_1(deviceHandle, int_0, DwfAnalogOut.DwfAnalogOutNode.Carrier, enable: true))
			{
				ThrowDeviceError("SetAnalogOutSimple");
			}
			DwfAnalogOut.FDwfAnalogOutNodeFunctionSet(deviceHandle, int_0, DwfAnalogOut.DwfAnalogOutNode.Carrier, hoaTTbbgDOyfwwFECqiPxDhVdcax_0);
			DwfAnalogOut.FDwfAnalogOutNodeFrequencySet(deviceHandle, int_0, DwfAnalogOut.DwfAnalogOutNode.Carrier, double_0);
			DwfAnalogOut.FDwfAnalogOutNodeAmplitudeSet(deviceHandle, int_0, DwfAnalogOut.DwfAnalogOutNode.Carrier, double_1);
			DwfAnalogOut.FDwfAnalogOutNodeOffsetSet(deviceHandle, int_0, DwfAnalogOut.DwfAnalogOutNode.Carrier, double_2);
			double double_3 = 0.0;
			DwfAnalogOut.FDwfAnalogOutNodeFrequencyGet(deviceHandle, int_0, DwfAnalogOut.DwfAnalogOutNode.Carrier, ref double_3);
			return double_3;
		}
		finally
		{
			if (bool_)
			{
				Monitor.Exit(((object)this));
			}
		}
	}

	public double UpdateAnalogOut(int int_0, double double_0, double double_1)
	{
		bool bool_ = false;
		try
		{
			Monitor.Enter(((object)this), ref bool_);
			if (!DwfAnalogOut.FDwfAnalogOutConfigure(deviceHandle, int_0, start: false))
			{
				ThrowDeviceError("UpdateAnalogOutSimple");
			}
			DwfAnalogOut.FDwfAnalogOutNodeFrequencySet(deviceHandle, int_0, DwfAnalogOut.DwfAnalogOutNode.Carrier, double_1);
			DwfAnalogOut.FDwfAnalogOutNodeAmplitudeSet(deviceHandle, int_0, DwfAnalogOut.DwfAnalogOutNode.Carrier, double_0);
			double double_2 = 0.0;
			DwfAnalogOut.FDwfAnalogOutNodeFrequencyGet(deviceHandle, int_0, DwfAnalogOut.DwfAnalogOutNode.Carrier, ref double_2);
			DwfAnalogOut.FDwfAnalogOutConfigure(deviceHandle, int_0, start: true);
			Thread.Sleep(20);
			return double_2;
		}
		finally
		{
			if (bool_)
			{
				Monitor.Exit(((object)this));
			}
		}
	}

	public void EnableAnalogOut(int int_0)
	{
		bool bool_ = false;
		try
		{
			Monitor.Enter(((object)this), ref bool_);
			if (!DwfAnalogOut.FDwfAnalogOutConfigure(deviceHandle, int_0, start: true))
			{
				ThrowDeviceError("EnableAnalogOut");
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

	public void DisableAnalogOut(int int_0)
	{
		bool bool_ = false;
		try
		{
			Monitor.Enter(((object)this), ref bool_);
			if (!DwfAnalogOut.FDwfAnalogOutConfigure(deviceHandle, int_0, start: false))
			{
				ThrowDeviceError("DisableAnalogOut");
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

	public void Dispose()
	{
		DwfDevice.FDwfDeviceClose(deviceHandle);
	}

	public List<double[]> AcquireAveragedSamples(int int_0, double double_0, int int_1, int int_2)
	{
		List<double[]> list = null;
		double[] array = null;
		list = ReadAnalogInSamples(int_1, int_0);
		array = new double[int_1];
		if (int_2 > 1)
		{
			((IEnumerable<double>)list[1]).Max();
			((IEnumerable<double>)list[1]).Min();
		}
		if (int_2 > 1)
		{
			List<List<double[]>> list2 = new List<List<double[]>>();
			list2.Add(list);
			for (int i = 1; i < int_2; i++)
			{
				ConfigureAnalogInFrequency(double_0, int_1, 0.0);
				Thread.Sleep(20);
				list2.Add(ReadAnalogInSamples(int_1, int_0));
				Thread.Sleep(20);
			}
			for (int j = 0; j < int_2; j++)
			{
				for (int k = 0; k < int_1; k++)
				{
					array[k] += list2[j][1][k];
				}
			}
			for (int l = 0; l < int_1; l++)
			{
				array[l] /= int_2;
			}
		}
		else if (list.Count > 1)
		{
			array = list[1];
		}
		return new List<double[]>
		{
			list[0],
			array
		};
	}

	public double GetMaxSampleRate(double double_0, int int_0)
	{
		double num = 32.0;
		if (double_0 >= 10.0)
		{
			if (double_0 < 100.0)
			{
				num = 16.0;
			}
			else if (double_0 < 1000.0)
			{
				num = 32.0;
			}
		}
		else
		{
			num = 8.0;
		}
		double num2 = (double)int_0 * double_0 / num;
		if (num2 > 100000000.0)
		{
			num2 = 100000000.0;
		}
		return num2;
	}

	private void QueryAndMapChannelNodes()
	{
		int int_ = 0;
		if (!DwfAnalogIo.FDwfAnalogIOChannelCount(deviceHandle, ref int_))
		{
			ThrowDeviceError("QueryAndMapChannelNodes");
		}
		for (int i = 0; i < int_; i++)
		{
			DwfAnalogIo.FDwfAnalogIOStatus(deviceHandle);
			int int_2 = 0;
			StringBuilder stringBuilder_ = new StringBuilder();
			StringBuilder stringBuilder = new StringBuilder();
			DwfAnalogIo.FDwfAnalogIOChannelName(deviceHandle, i, stringBuilder_, stringBuilder);
			DwfAnalogIo.FDwfAnalogIOChannelInfo(deviceHandle, i, ref int_2);
			string string_ = ((object)stringBuilder).ToString();
			if (!(string_ == "SYS"))
			{
				if (!(string_ == "USB"))
				{
					if ((string_ == "V+"))
					{
						positiveSupplyChannelIndex = i;
					}
					else if (!(string_ == "V-"))
					{
						if ((string_ == "V+-"))
						{
							auxSupplyChannelIndex = i;
						}
						else if ((string_ == "Aux"))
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
			for (int j = 0; j < int_2; j++)
			{
				StringBuilder stringBuilder2 = new StringBuilder();
				StringBuilder stringBuilder_2 = new StringBuilder();
				DwfAnalogIo.FDwfAnalogIOChannelNodeName(deviceHandle, i, j, stringBuilder2, stringBuilder_2);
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
							if (!(((object)stringBuilder2).ToString() == "Voltage"))
							{
								if ((((object)stringBuilder2).ToString() == "Current"))
								{
									auxSupplyCurrentNodeIndex = j;
								}
							}
							else
							{
								auxSupplyVoltageNodeIndex = j;
							}
						}
						else if ((((object)stringBuilder2).ToString() == "Enable"))
						{
							negativeSupplyEnableNodeIndex = j;
						}
						else if (!(((object)stringBuilder2).ToString() == "Current"))
						{
							if ((((object)stringBuilder2).ToString() == "Voltage"))
							{
								negativeSupplyVoltageNodeIndex = j;
							}
						}
						else
						{
							negativeSupplyCurrentNodeIndex = j;
						}
					}
					else if ((((object)stringBuilder2).ToString() == "Enable"))
					{
						positiveSupplyEnableNodeIndex = j;
					}
					else if ((((object)stringBuilder2).ToString() == "Current"))
					{
						positiveSupplyCurrentNodeIndex = j;
					}
					else if ((((object)stringBuilder2).ToString() == "Voltage"))
					{
						positiveSupplyVoltageNodeIndex = j;
					}
				}
				else if (!(((object)stringBuilder2).ToString() == "Voltage"))
				{
					if (!(((object)stringBuilder2).ToString() == "Current"))
					{
						if ((((object)stringBuilder2).ToString() == "Temperature"))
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
