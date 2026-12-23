using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading;
using System.Windows.Forms;

internal class AnalogDiscoveryDevice : IDisposable
{
	private const string OvZkJZiiczXBZgnmnGnuETOlxeGq = "SYS";

	private const string tJOPkxALxcPgsdTJPBwFrieKSHtE = "USB";

	private const string kFRQjSsTUyeGPJcATcSOHRHpkHsJ = "V+";

	private const string QEiTnlLMEkaKWovFvxPZTbItJeLA = "V-";

	private const string WLecBHvHfHpjBcnRGGLnbewQBIzWA = "V+-";

	private const string gaLlyMgatxIXKlYRbdoUFlnBBlpQ = "Aux";

	private int xGYwrEexKLlMgHNzqWghDyuxRsOJ;

	private int CYUNQmsVjSwxqbwAROWlcmtTNmWt = -1;

	private int mRIPBUKuelsSQHdeSmEXRPtbWJmC = -1;

	private int qNKYdDofEAfDBiAmRLJCDIIaNSLcb = -1;

	private int LrZialfPIlBZAYmvVVTZiUhpmAaB = -1;

	private int uTzKHWjOqRdKwedbprCYVwlLYKVb = -1;

	private int QLavxsvPpRaxgnXZJoagPJkdTHwJ = -1;

	private int VVUBVlhqLSTRQNhUFqfJtoHcAbdOA = -1;

	private int mxselHBGTHorxgvCcDioTDzNJUitA = -1;

	private int vCAEsbHCcJHuEBIFJPHcakhjIhnMc = -1;

	private int UuBdmpvgUCYhVsNHLqJHJzcJAVhn = -1;

	private int PSbzzWkkqKCpobHxPcVFLQIErETJ = -1;

	private int QeZjCcHOmGKFQConJYxSPwUwJlwHb = -1;

	private int QgpOgLVDozOGTJefyWEfXGpCEKIq = -1;

	private int nTrZEZyLhQFUCUvRhvDvuhRcIXdM = -1;

	private int iigtqqDzIteuGzjCVdffWefMXXav = -1;

	private double DCslYwKEtNFiNuFulQMIqtisMNhj;

	private double pLmSZehFHrwzFMaNTUslJnMvtNLd;

	private double mypwccQDTqxEKYBifqnFoxchFRiU;

	private bool mNaXEQYLtLXXuPMKxDgccsfjOWBs;

	private double zcCifIMkhopwfEMoaHLAcmJfaBWiA;

	private double eEtYDbEXswgkNWoTshLEEbcRFoSp;

	private bool VyqclmXwUbXGTEGAXfscdLoKBfcpA;

	private int CHUVASUYyrrgVRpGtwxvrKTYylVF;

	private int viQdbVBoSeoOqyoXXpSFTmOmsqRVA = 1;

	private bool YtCNghXxnHXtGVGqzcOJhDwOcTFKA;

	private int VGbgAMOENGFXLNmTJYnbGnUyULQo = -1;

	private System.Windows.Forms.Timer glzJYFHFBmGTXwHkEZuOVBpsaFCP = CreateTimer();

	[CompilerGenerated]
	private EventHandler<DeviceErrorEventArgs> m_YwttieFAwERGQlMAGuhzCNcGIjYd;

	[CompilerGenerated]
	private EventHandler<DeviceConnectedEventArgs> m_bGcOivObHOIDphcjFZdCBYkCHjowA;

	public double SugYxzKEaJnmVCnHsCnlDEhMRHie => DCslYwKEtNFiNuFulQMIqtisMNhj;

	public double qSskHBXOPpyUwcVsFxdBMMXCfEQi => pLmSZehFHrwzFMaNTUslJnMvtNLd;

	public double dusjgdGOtuxeZQstRELWOBarRVdW => mypwccQDTqxEKYBifqnFoxchFRiU;

	public bool OplgSzKZCsdKrtXWTMegGgvALTxp => mNaXEQYLtLXXuPMKxDgccsfjOWBs;

	public double takbqMJyDyqmXBoQGxcAOQqbuXQA => zcCifIMkhopwfEMoaHLAcmJfaBWiA;

	public double TpGjOpLFWevacuAIQJjtxNdGtGFA => eEtYDbEXswgkNWoTshLEEbcRFoSp;

	public bool QGhkwnKipLaVfMopEobeEaduQuTu => YtCNghXxnHXtGVGqzcOJhDwOcTFKA;

	public event EventHandler<DeviceErrorEventArgs> DeviceError
	{
		[CompilerGenerated]
		add
		{
			EventHandler<DeviceErrorEventArgs> eventHandler = this.m_YwttieFAwERGQlMAGuhzCNcGIjYd;
			EventHandler<DeviceErrorEventArgs> eventHandler2;
			do
			{
				eventHandler2 = eventHandler;
				EventHandler<DeviceErrorEventArgs> value2 = (EventHandler<DeviceErrorEventArgs>)Combine2((Delegate)eventHandler2, (Delegate)value);
				eventHandler = Interlocked.CompareExchange(ref this.m_YwttieFAwERGQlMAGuhzCNcGIjYd, value2, eventHandler2);
			}
			while ((object)eventHandler != eventHandler2);
		}
		[CompilerGenerated]
		remove
		{
			EventHandler<DeviceErrorEventArgs> eventHandler = this.m_YwttieFAwERGQlMAGuhzCNcGIjYd;
			EventHandler<DeviceErrorEventArgs> eventHandler2;
			do
			{
				eventHandler2 = eventHandler;
				EventHandler<DeviceErrorEventArgs> value2 = (EventHandler<DeviceErrorEventArgs>)Remove2((Delegate)eventHandler2, (Delegate)value);
				eventHandler = Interlocked.CompareExchange(ref this.m_YwttieFAwERGQlMAGuhzCNcGIjYd, value2, eventHandler2);
			}
			while ((object)eventHandler != eventHandler2);
		}
	}

	public event EventHandler<DeviceConnectedEventArgs> DeviceConnected
	{
		[CompilerGenerated]
		add
		{
			EventHandler<DeviceConnectedEventArgs> eventHandler = this.m_bGcOivObHOIDphcjFZdCBYkCHjowA;
			EventHandler<DeviceConnectedEventArgs> eventHandler2;
			do
			{
				eventHandler2 = eventHandler;
				EventHandler<DeviceConnectedEventArgs> value2 = (EventHandler<DeviceConnectedEventArgs>)Combine2((Delegate)eventHandler2, (Delegate)value);
				eventHandler = Interlocked.CompareExchange(ref this.m_bGcOivObHOIDphcjFZdCBYkCHjowA, value2, eventHandler2);
			}
			while ((object)eventHandler != eventHandler2);
		}
		[CompilerGenerated]
		remove
		{
			EventHandler<DeviceConnectedEventArgs> eventHandler = this.m_bGcOivObHOIDphcjFZdCBYkCHjowA;
			EventHandler<DeviceConnectedEventArgs> eventHandler2;
			do
			{
				eventHandler2 = eventHandler;
				EventHandler<DeviceConnectedEventArgs> value2 = (EventHandler<DeviceConnectedEventArgs>)Remove2((Delegate)eventHandler2, (Delegate)value);
				eventHandler = Interlocked.CompareExchange(ref this.m_bGcOivObHOIDphcjFZdCBYkCHjowA, value2, eventHandler2);
			}
			while ((object)eventHandler != eventHandler2);
		}
	}

	public AnalogDiscoveryDevice(int int_0 = -1)
	{
		VGbgAMOENGFXLNmTJYnbGnUyULQo = int_0;
		SetInterval(glzJYFHFBmGTXwHkEZuOVBpsaFCP, 1000);
		SubscribeTick(glzJYFHFBmGTXwHkEZuOVBpsaFCP, (EventHandler)OnDevicePollTimerTick);
		Start2(glzJYFHFBmGTXwHkEZuOVBpsaFCP);
	}

	private bool TryOpenDevice()
	{
		if (!DwfDevice.FDwfDeviceOpen(VGbgAMOENGFXLNmTJYnbGnUyULQo, ref xGYwrEexKLlMgHNzqWghDyuxRsOJ))
		{
			return false;
		}
		DisableAnalogOut(-1);
		QueryAndMapChannelNodes();
		return true;
	}

	private void OnDevicePollTimerTick(object sender, EventArgs e)
	{
		if (!YtCNghXxnHXtGVGqzcOJhDwOcTFKA)
		{
			YtCNghXxnHXtGVGqzcOJhDwOcTFKA = TryOpenDevice();
			if (YtCNghXxnHXtGVGqzcOJhDwOcTFKA && this.m_bGcOivObHOIDphcjFZdCBYkCHjowA != null)
			{
				this.m_bGcOivObHOIDphcjFZdCBYkCHjowA(this, new DeviceConnectedEventArgs());
			}
		}
	}

	public void SetRelay(bool bool_0)
	{
		if (bool_0)
		{
			CHUVASUYyrrgVRpGtwxvrKTYylVF = 1;
		}
		else
		{
			CHUVASUYyrrgVRpGtwxvrKTYylVF = 0;
		}
		uint uint_ = (uint)CHUVASUYyrrgVRpGtwxvrKTYylVF + (uint)Pow2(2.0, (double)viQdbVBoSeoOqyoXXpSFTmOmsqRVA);
		SetDigitalOutputs(uint_);
	}

	public void SetAnalogInRange(int int_0, double double_0)
	{
		bool bool_ = false;
		try
		{
			Enter2((object)this, ref bool_);
			DwfAnalogIn.FDwfAnalogInChannelRangeSet(xGYwrEexKLlMgHNzqWghDyuxRsOJ, int_0, double_0);
		}
		finally
		{
			if (bool_)
			{
				Exit2((object)this);
			}
		}
	}

	public void SetCalibrationGain(int int_0)
	{
		viQdbVBoSeoOqyoXXpSFTmOmsqRVA = int_0;
		uint uint_ = (uint)CHUVASUYyrrgVRpGtwxvrKTYylVF + (uint)Pow2(2.0, (double)viQdbVBoSeoOqyoXXpSFTmOmsqRVA);
		SetDigitalOutputs(uint_);
	}

	public void ConfigureDigitalOutputs(uint uint_0)
	{
		DwfDigitalIo.FDwfDigitalIOReset(xGYwrEexKLlMgHNzqWghDyuxRsOJ);
		DwfDigitalIo.FDwfDigitalIOOutputEnableSet(xGYwrEexKLlMgHNzqWghDyuxRsOJ, uint_0);
	}

	public void SetDigitalOutputs(uint uint_0)
	{
		DwfDigitalIo.FDwfDigitalIOOutputSet(xGYwrEexKLlMgHNzqWghDyuxRsOJ, uint_0);
	}

	private void GetPowerSupplyStatus(out bool bool_0, out double double_0, out double double_1)
	{
		bool_0 = false;
		double_0 = 0.0;
		double_1 = 0.0;
		if (!DwfAnalogIo.FDwfAnalogIOEnableGet(xGYwrEexKLlMgHNzqWghDyuxRsOJ, ref bool_0))
		{
			ThrowDeviceError("RetrievePowerSupplyStatus");
		}
		if (!DwfAnalogIo.FDwfAnalogIOStatus(xGYwrEexKLlMgHNzqWghDyuxRsOJ))
		{
			ThrowDeviceError("RetrievePowerSupplyStatus");
		}
		if (!DwfAnalogIo.FDwfAnalogIOChannelNodeStatus(xGYwrEexKLlMgHNzqWghDyuxRsOJ, QgpOgLVDozOGTJefyWEfXGpCEKIq, iigtqqDzIteuGzjCVdffWefMXXav, ref double_0))
		{
			ThrowDeviceError("RetrievePowerSupplyStatus");
		}
		if (!DwfAnalogIo.FDwfAnalogIOChannelNodeStatus(xGYwrEexKLlMgHNzqWghDyuxRsOJ, QgpOgLVDozOGTJefyWEfXGpCEKIq, nTrZEZyLhQFUCUvRhvDvuhRcIXdM, ref double_1))
		{
			ThrowDeviceError("RetrievePowerSupplyStatus");
		}
	}

	private void ThrowDeviceError(string string_0)
	{
		StringBuilder stringBuilder = CreateStringBuilder();
		DwfDevice.FDwfGetLastErrorMsg(stringBuilder);
		if (YtCNghXxnHXtGVGqzcOJhDwOcTFKA)
		{
			YtCNghXxnHXtGVGqzcOJhDwOcTFKA = false;
			if (this.m_YwttieFAwERGQlMAGuhzCNcGIjYd != null)
			{
				this.m_YwttieFAwERGQlMAGuhzCNcGIjYd(this, new DeviceErrorEventArgs(ConcatStrings(string_0, ": ", TrimEnd2(ToString2((object)stringBuilder), new char[2] { '\r', '\n' }))));
			}
		}
		throw new AnalogDiscoveryException(ConcatStrings2("Please make sure Analog Discovery is connected ", TrimEnd2(ToString2((object)stringBuilder), new char[2] { '\r', '\n' })));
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
			Enter2((object)this, ref bool_3);
			if (!DwfAnalogIo.FDwfAnalogIOChannelNodeSet(xGYwrEexKLlMgHNzqWghDyuxRsOJ, uTzKHWjOqRdKwedbprCYVwlLYKVb, QLavxsvPpRaxgnXZJoagPJkdTHwJ, 5.0))
			{
				ThrowDeviceError("EnablePowerSupply");
			}
			DwfAnalogIo.FDwfAnalogIOChannelNodeSet(xGYwrEexKLlMgHNzqWghDyuxRsOJ, uTzKHWjOqRdKwedbprCYVwlLYKVb, QLavxsvPpRaxgnXZJoagPJkdTHwJ, ToDouble2(bool_0));
			DwfAnalogIo.FDwfAnalogIOChannelNodeSet(xGYwrEexKLlMgHNzqWghDyuxRsOJ, uTzKHWjOqRdKwedbprCYVwlLYKVb, mxselHBGTHorxgvCcDioTDzNJUitA, double_0);
			DwfAnalogIo.FDwfAnalogIOChannelNodeSet(xGYwrEexKLlMgHNzqWghDyuxRsOJ, uTzKHWjOqRdKwedbprCYVwlLYKVb, VVUBVlhqLSTRQNhUFqfJtoHcAbdOA, double_1);
			DwfAnalogIo.FDwfAnalogIOChannelNodeSet(xGYwrEexKLlMgHNzqWghDyuxRsOJ, vCAEsbHCcJHuEBIFJPHcakhjIhnMc, UuBdmpvgUCYhVsNHLqJHJzcJAVhn, ToDouble2(bool_1));
			DwfAnalogIo.FDwfAnalogIOChannelNodeSet(xGYwrEexKLlMgHNzqWghDyuxRsOJ, vCAEsbHCcJHuEBIFJPHcakhjIhnMc, QeZjCcHOmGKFQConJYxSPwUwJlwHb, double_2);
			DwfAnalogIo.FDwfAnalogIOChannelNodeSet(xGYwrEexKLlMgHNzqWghDyuxRsOJ, vCAEsbHCcJHuEBIFJPHcakhjIhnMc, PSbzzWkkqKCpobHxPcVFLQIErETJ, double_3);
			DwfAnalogIo.FDwfAnalogIOEnableSet(xGYwrEexKLlMgHNzqWghDyuxRsOJ, bool_2);
		}
		finally
		{
			if (bool_3)
			{
				Exit2((object)this);
			}
		}
	}

	public void DisablePowerSupplies()
	{
		bool bool_ = false;
		try
		{
			Enter2((object)this, ref bool_);
			if (!DwfAnalogIo.FDwfAnalogIOEnableSet(xGYwrEexKLlMgHNzqWghDyuxRsOJ, bool_0: false))
			{
				ThrowDeviceError("DisablePowerSupply");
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

	private void GetDeviceStatus(out double double_0, out double double_1, out double double_2)
	{
		bool bool_ = false;
		try
		{
			Enter2((object)this, ref bool_);
			double_0 = 0.0;
			double_1 = 0.0;
			double_2 = 0.0;
			if (!DwfAnalogIo.FDwfAnalogIOStatus(xGYwrEexKLlMgHNzqWghDyuxRsOJ))
			{
				ThrowDeviceError("RetrieveDeviceStatus");
			}
			DwfAnalogIo.FDwfAnalogIOChannelNodeStatus(xGYwrEexKLlMgHNzqWghDyuxRsOJ, CYUNQmsVjSwxqbwAROWlcmtTNmWt, mRIPBUKuelsSQHdeSmEXRPtbWJmC, ref double_0);
			DwfAnalogIo.FDwfAnalogIOChannelNodeStatus(xGYwrEexKLlMgHNzqWghDyuxRsOJ, CYUNQmsVjSwxqbwAROWlcmtTNmWt, qNKYdDofEAfDBiAmRLJCDIIaNSLcb, ref double_1);
			DwfAnalogIo.FDwfAnalogIOChannelNodeStatus(xGYwrEexKLlMgHNzqWghDyuxRsOJ, CYUNQmsVjSwxqbwAROWlcmtTNmWt, LrZialfPIlBZAYmvVVTZiUhpmAaB, ref double_2);
		}
		finally
		{
			if (bool_)
			{
				Exit2((object)this);
			}
		}
	}

	public void ConfigureAnalogIn(int int_0, double double_0, double double_1, double double_2, int int_1, int int_2, double double_3)
	{
		bool bool_ = false;
		try
		{
			Enter2((object)this, ref bool_);
			if (!DwfAnalogIn.FDwfAnalogInChannelRangeSet(xGYwrEexKLlMgHNzqWghDyuxRsOJ, int_0, double_0))
			{
				ThrowDeviceError("PrepareAcquisition");
			}
			DwfAnalogIn.FDwfAnalogInChannelOffsetSet(xGYwrEexKLlMgHNzqWghDyuxRsOJ, int_0, double_1);
			DwfAnalogIn.FDwfAnalogInFrequencySet(xGYwrEexKLlMgHNzqWghDyuxRsOJ, double_2);
			DwfAnalogIn.FDwfAnalogInBufferSizeSet(xGYwrEexKLlMgHNzqWghDyuxRsOJ, int_1);
			DwfAnalogIn.FDwfAnalogInTriggerSourceSet(xGYwrEexKLlMgHNzqWghDyuxRsOJ, DwfAnalogIn.BqacCGFugnhsnfAWQDIdYBDbLhWM.DetectorAnalogIn);
			DwfAnalogIn.FDwfAnalogInTriggerAutoTimeoutSet(xGYwrEexKLlMgHNzqWghDyuxRsOJ, 10.0);
			DwfAnalogIn.FDwfAnalogInTriggerChannelSet(xGYwrEexKLlMgHNzqWghDyuxRsOJ, int_2);
			DwfAnalogIn.FDwfAnalogInTriggerTypeSet(xGYwrEexKLlMgHNzqWghDyuxRsOJ, DwfAnalogIn.yXBeGTuEXtQVXPqraxRSlGBJuRWR.Edge);
			DwfAnalogIn.FDwfAnalogInTriggerLevelSet(xGYwrEexKLlMgHNzqWghDyuxRsOJ, double_3);
			DwfAnalogIn.FDwfAnalogInTriggerConditionSet(xGYwrEexKLlMgHNzqWghDyuxRsOJ, DwfAnalogIn.dGrGMcbIUChyGnHqBnXysMNcEdnq.RisingPositive);
			Sleep2(2000);
		}
		finally
		{
			if (bool_)
			{
				Exit2((object)this);
			}
		}
		VyqclmXwUbXGTEGAXfscdLoKBfcpA = false;
	}

	public void AbortAcquisition()
	{
		VyqclmXwUbXGTEGAXfscdLoKBfcpA = true;
	}

	public double ConfigureAnalogInFrequency(double double_0, int int_0, double double_1)
	{
		bool bool_ = false;
		try
		{
			Enter2((object)this, ref bool_);
			if (!DwfAnalogIn.FDwfAnalogInFrequencySet(xGYwrEexKLlMgHNzqWghDyuxRsOJ, double_0))
			{
				ThrowDeviceError("UpdateAcquisition");
			}
			DwfAnalogIn.FDwfAnalogInBufferSizeSet(xGYwrEexKLlMgHNzqWghDyuxRsOJ, int_0);
			double double_2 = 0.0;
			DwfAnalogIn.FDwfAnalogInFrequencyGet(xGYwrEexKLlMgHNzqWghDyuxRsOJ, ref double_2);
			DwfAnalogIn.FDwfAnalogInTriggerSourceSet(xGYwrEexKLlMgHNzqWghDyuxRsOJ, DwfAnalogIn.BqacCGFugnhsnfAWQDIdYBDbLhWM.DetectorAnalogIn);
			DwfAnalogIn.FDwfAnalogInTriggerAutoTimeoutSet(xGYwrEexKLlMgHNzqWghDyuxRsOJ, 10.0);
			DwfAnalogIn.FDwfAnalogInTriggerChannelSet(xGYwrEexKLlMgHNzqWghDyuxRsOJ, 0);
			DwfAnalogIn.FDwfAnalogInTriggerTypeSet(xGYwrEexKLlMgHNzqWghDyuxRsOJ, DwfAnalogIn.yXBeGTuEXtQVXPqraxRSlGBJuRWR.Edge);
			DwfAnalogIn.FDwfAnalogInTriggerLevelSet(xGYwrEexKLlMgHNzqWghDyuxRsOJ, double_1);
			DwfAnalogIn.FDwfAnalogInTriggerConditionSet(xGYwrEexKLlMgHNzqWghDyuxRsOJ, DwfAnalogIn.dGrGMcbIUChyGnHqBnXysMNcEdnq.RisingPositive);
			Sleep2(20);
			return double_2;
		}
		finally
		{
			if (bool_)
			{
				Exit2((object)this);
			}
		}
	}

	public List<double[]> ReadAnalogInSamples(int int_0, int int_1)
	{
		if (int_1 >= 1 && int_1 <= 2)
		{
			if (int_0 <= 0 || int_0 > 16384)
			{
				throw CreateArgumentException("bufferSize");
			}
			bool bool_ = false;
			try
			{
				Enter2((object)this, ref bool_);
				List<double[]> list = new List<double[]>();
				if (!DwfAnalogIn.FDwfAnalogInConfigure(xGYwrEexKLlMgHNzqWghDyuxRsOJ, bool_0: true, bool_1: true))
				{
					ThrowDeviceError("StartAcquisition");
				}
				DwfAnalogIn.bSQXkokPInMadItsfuafPruhaFrM bSQXkokPInMadItsfuafPruhaFrM_ = DwfAnalogIn.bSQXkokPInMadItsfuafPruhaFrM.Wait;
				do
				{
					DwfAnalogIn.FDwfAnalogInStatus(xGYwrEexKLlMgHNzqWghDyuxRsOJ, bool_0: true, ref bSQXkokPInMadItsfuafPruhaFrM_);
				}
				while ((bSQXkokPInMadItsfuafPruhaFrM_ != DwfAnalogIn.bSQXkokPInMadItsfuafPruhaFrM.Done) | VyqclmXwUbXGTEGAXfscdLoKBfcpA);
				for (int i = 0; i < int_1; i++)
				{
					double[] array = new double[int_0];
					DwfAnalogIn.FDwfAnalogInStatusData(xGYwrEexKLlMgHNzqWghDyuxRsOJ, i, array, array.Length);
					list.Add(array);
				}
				return list;
			}
			finally
			{
				if (bool_)
				{
					Exit2((object)this);
				}
			}
		}
		throw CreateArgumentException("channels");
	}

	public double ConfigureAnalogOut(int int_0, DwfAnalogOut.hoaTTbbgDOyfwwFECqiPxDhVdcax hoaTTbbgDOyfwwFECqiPxDhVdcax_0, double double_0, double double_1, double double_2)
	{
		bool bool_ = false;
		try
		{
			Enter2((object)this, ref bool_);
			if (!DwfAnalogOut.FDwfAnalogOutNodeEnableSet_1(xGYwrEexKLlMgHNzqWghDyuxRsOJ, int_0, DwfAnalogOut.zJMiUUcoSkOqtqosLtLMGARJLbOW.Carrier, bool_0: true))
			{
				ThrowDeviceError("SetAnalogOutSimple");
			}
			DwfAnalogOut.FDwfAnalogOutNodeFunctionSet(xGYwrEexKLlMgHNzqWghDyuxRsOJ, int_0, DwfAnalogOut.zJMiUUcoSkOqtqosLtLMGARJLbOW.Carrier, hoaTTbbgDOyfwwFECqiPxDhVdcax_0);
			DwfAnalogOut.FDwfAnalogOutNodeFrequencySet(xGYwrEexKLlMgHNzqWghDyuxRsOJ, int_0, DwfAnalogOut.zJMiUUcoSkOqtqosLtLMGARJLbOW.Carrier, double_0);
			DwfAnalogOut.FDwfAnalogOutNodeAmplitudeSet(xGYwrEexKLlMgHNzqWghDyuxRsOJ, int_0, DwfAnalogOut.zJMiUUcoSkOqtqosLtLMGARJLbOW.Carrier, double_1);
			DwfAnalogOut.FDwfAnalogOutNodeOffsetSet(xGYwrEexKLlMgHNzqWghDyuxRsOJ, int_0, DwfAnalogOut.zJMiUUcoSkOqtqosLtLMGARJLbOW.Carrier, double_2);
			double double_3 = 0.0;
			DwfAnalogOut.FDwfAnalogOutNodeFrequencyGet(xGYwrEexKLlMgHNzqWghDyuxRsOJ, int_0, DwfAnalogOut.zJMiUUcoSkOqtqosLtLMGARJLbOW.Carrier, ref double_3);
			return double_3;
		}
		finally
		{
			if (bool_)
			{
				Exit2((object)this);
			}
		}
	}

	public double UpdateAnalogOut(int int_0, double double_0, double double_1)
	{
		bool bool_ = false;
		try
		{
			Enter2((object)this, ref bool_);
			if (!DwfAnalogOut.FDwfAnalogOutConfigure(xGYwrEexKLlMgHNzqWghDyuxRsOJ, int_0, bool_0: false))
			{
				ThrowDeviceError("UpdateAnalogOutSimple");
			}
			DwfAnalogOut.FDwfAnalogOutNodeFrequencySet(xGYwrEexKLlMgHNzqWghDyuxRsOJ, int_0, DwfAnalogOut.zJMiUUcoSkOqtqosLtLMGARJLbOW.Carrier, double_1);
			DwfAnalogOut.FDwfAnalogOutNodeAmplitudeSet(xGYwrEexKLlMgHNzqWghDyuxRsOJ, int_0, DwfAnalogOut.zJMiUUcoSkOqtqosLtLMGARJLbOW.Carrier, double_0);
			double double_2 = 0.0;
			DwfAnalogOut.FDwfAnalogOutNodeFrequencyGet(xGYwrEexKLlMgHNzqWghDyuxRsOJ, int_0, DwfAnalogOut.zJMiUUcoSkOqtqosLtLMGARJLbOW.Carrier, ref double_2);
			DwfAnalogOut.FDwfAnalogOutConfigure(xGYwrEexKLlMgHNzqWghDyuxRsOJ, int_0, bool_0: true);
			Sleep2(20);
			return double_2;
		}
		finally
		{
			if (bool_)
			{
				Exit2((object)this);
			}
		}
	}

	public void EnableAnalogOut(int int_0)
	{
		bool bool_ = false;
		try
		{
			Enter2((object)this, ref bool_);
			if (!DwfAnalogOut.FDwfAnalogOutConfigure(xGYwrEexKLlMgHNzqWghDyuxRsOJ, int_0, bool_0: true))
			{
				ThrowDeviceError("EnableAnalogOut");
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

	public void DisableAnalogOut(int int_0)
	{
		bool bool_ = false;
		try
		{
			Enter2((object)this, ref bool_);
			if (!DwfAnalogOut.FDwfAnalogOutConfigure(xGYwrEexKLlMgHNzqWghDyuxRsOJ, int_0, bool_0: false))
			{
				ThrowDeviceError("DisableAnalogOut");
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

	public void Dispose()
	{
		DwfDevice.FDwfDeviceClose(xGYwrEexKLlMgHNzqWghDyuxRsOJ);
	}

	public List<double[]> AcquireAveragedSamples(int int_0, double double_0, int int_1, int int_2)
	{
		List<double[]> list = null;
		double[] array = null;
		list = ReadAnalogInSamples(int_1, int_0);
		array = new double[int_1];
		if (int_2 > 1)
		{
			Max2((IEnumerable<double>)list[1]);
			Min2((IEnumerable<double>)list[1]);
		}
		if (int_2 > 1)
		{
			List<List<double[]>> list2 = new List<List<double[]>>();
			list2.Add(list);
			for (int i = 1; i < int_2; i++)
			{
				ConfigureAnalogInFrequency(double_0, int_1, 0.0);
				Sleep2(20);
				list2.Add(ReadAnalogInSamples(int_1, int_0));
				Sleep2(20);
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
		if (!DwfAnalogIo.FDwfAnalogIOChannelCount(xGYwrEexKLlMgHNzqWghDyuxRsOJ, ref int_))
		{
			ThrowDeviceError("QueryAndMapChannelNodes");
		}
		for (int i = 0; i < int_; i++)
		{
			DwfAnalogIo.FDwfAnalogIOStatus(xGYwrEexKLlMgHNzqWghDyuxRsOJ);
			int int_2 = 0;
			StringBuilder stringBuilder_ = CreateStringBuilder();
			StringBuilder stringBuilder = CreateStringBuilder();
			DwfAnalogIo.FDwfAnalogIOChannelName(xGYwrEexKLlMgHNzqWghDyuxRsOJ, i, stringBuilder_, stringBuilder);
			DwfAnalogIo.FDwfAnalogIOChannelInfo(xGYwrEexKLlMgHNzqWghDyuxRsOJ, i, ref int_2);
			string string_ = ToString2((object)stringBuilder);
			if (!StringEquals(string_, "SYS"))
			{
				if (!StringEquals(string_, "USB"))
				{
					if (StringEquals(string_, "V+"))
					{
						uTzKHWjOqRdKwedbprCYVwlLYKVb = i;
					}
					else if (!StringEquals(string_, "V-"))
					{
						if (StringEquals(string_, "V+-"))
						{
							QgpOgLVDozOGTJefyWEfXGpCEKIq = i;
						}
						else if (StringEquals(string_, "Aux"))
						{
							QgpOgLVDozOGTJefyWEfXGpCEKIq = i;
						}
					}
					else
					{
						vCAEsbHCcJHuEBIFJPHcakhjIhnMc = i;
					}
				}
				else
				{
					CYUNQmsVjSwxqbwAROWlcmtTNmWt = i;
				}
			}
			else
			{
				CYUNQmsVjSwxqbwAROWlcmtTNmWt = i;
			}
			for (int j = 0; j < int_2; j++)
			{
				StringBuilder stringBuilder2 = CreateStringBuilder();
				StringBuilder stringBuilder_2 = CreateStringBuilder();
				DwfAnalogIo.FDwfAnalogIOChannelNodeName(xGYwrEexKLlMgHNzqWghDyuxRsOJ, i, j, stringBuilder2, stringBuilder_2);
				if (i != CYUNQmsVjSwxqbwAROWlcmtTNmWt)
				{
					if (i != uTzKHWjOqRdKwedbprCYVwlLYKVb)
					{
						if (i != vCAEsbHCcJHuEBIFJPHcakhjIhnMc)
						{
							if (i != QgpOgLVDozOGTJefyWEfXGpCEKIq)
							{
								continue;
							}
							if (!StringEquals(ToString2((object)stringBuilder2), "Voltage"))
							{
								if (StringEquals(ToString2((object)stringBuilder2), "Current"))
								{
									nTrZEZyLhQFUCUvRhvDvuhRcIXdM = j;
								}
							}
							else
							{
								iigtqqDzIteuGzjCVdffWefMXXav = j;
							}
						}
						else if (StringEquals(ToString2((object)stringBuilder2), "Enable"))
						{
							UuBdmpvgUCYhVsNHLqJHJzcJAVhn = j;
						}
						else if (!StringEquals(ToString2((object)stringBuilder2), "Current"))
						{
							if (StringEquals(ToString2((object)stringBuilder2), "Voltage"))
							{
								QeZjCcHOmGKFQConJYxSPwUwJlwHb = j;
							}
						}
						else
						{
							PSbzzWkkqKCpobHxPcVFLQIErETJ = j;
						}
					}
					else if (StringEquals(ToString2((object)stringBuilder2), "Enable"))
					{
						QLavxsvPpRaxgnXZJoagPJkdTHwJ = j;
					}
					else if (StringEquals(ToString2((object)stringBuilder2), "Current"))
					{
						VVUBVlhqLSTRQNhUFqfJtoHcAbdOA = j;
					}
					else if (StringEquals(ToString2((object)stringBuilder2), "Voltage"))
					{
						mxselHBGTHorxgvCcDioTDzNJUitA = j;
					}
				}
				else if (!StringEquals(ToString2((object)stringBuilder2), "Voltage"))
				{
					if (!StringEquals(ToString2((object)stringBuilder2), "Current"))
					{
						if (StringEquals(ToString2((object)stringBuilder2), "Temperature"))
						{
							LrZialfPIlBZAYmvVVTZiUhpmAaB = j;
						}
					}
					else
					{
						qNKYdDofEAfDBiAmRLJCDIIaNSLcb = j;
					}
				}
				else
				{
					mRIPBUKuelsSQHdeSmEXRPtbWJmC = j;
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

	internal static System.Windows.Forms.Timer CreateTimer()
	{
		return new System.Windows.Forms.Timer();
	}

	internal static void SetInterval(System.Windows.Forms.Timer timer_0, int int_0)
	{
		timer_0.Interval = int_0;
	}

	internal static void SubscribeTick(System.Windows.Forms.Timer timer_0, EventHandler eventHandler_0)
	{
		timer_0.Tick += eventHandler_0;
	}

	internal static void Start2(System.Windows.Forms.Timer timer_0)
	{
		timer_0.Start();
	}

	internal static double Pow2(double double_0, double double_1)
	{
		return Math.Pow(double_0, double_1);
	}

	internal static void Enter2(object object_0, ref bool bool_0)
	{
		Monitor.Enter(object_0, ref bool_0);
	}

	internal static void Exit2(object object_0)
	{
		Monitor.Exit(object_0);
	}

	internal static StringBuilder CreateStringBuilder()
	{
		return new StringBuilder();
	}

	internal static string ToString2(object object_0)
	{
		return object_0.ToString();
	}

	internal static string TrimEnd2(string string_0, char[] char_0)
	{
		return string_0.TrimEnd(char_0);
	}

	internal static string ConcatStrings(string string_0, string string_1, string string_2)
	{
		return string_0 + string_1 + string_2;
	}

	internal static string ConcatStrings2(string string_0, string string_1)
	{
		return string_0 + string_1;
	}

	internal static double ToDouble2(bool bool_0)
	{
		return Convert.ToDouble(bool_0);
	}

	internal static void Sleep2(int int_0)
	{
		Thread.Sleep(int_0);
	}

	internal static ArgumentException CreateArgumentException(string string_0)
	{
		return new ArgumentException(string_0);
	}

	internal static double Max2(IEnumerable<double> ienumerable_0)
	{
		return ienumerable_0.Max();
	}

	internal static double Min2(IEnumerable<double> ienumerable_0)
	{
		return ienumerable_0.Min();
	}

	internal static bool StringEquals(string string_0, string string_1)
	{
		return string_0 == string_1;
	}
}
