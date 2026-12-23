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

	private System.Windows.Forms.Timer glzJYFHFBmGTXwHkEZuOVBpsaFCP = smethod_2();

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
				EventHandler<DeviceErrorEventArgs> value2 = (EventHandler<DeviceErrorEventArgs>)smethod_0((Delegate)eventHandler2, (Delegate)value);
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
				EventHandler<DeviceErrorEventArgs> value2 = (EventHandler<DeviceErrorEventArgs>)smethod_1((Delegate)eventHandler2, (Delegate)value);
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
				EventHandler<DeviceConnectedEventArgs> value2 = (EventHandler<DeviceConnectedEventArgs>)smethod_0((Delegate)eventHandler2, (Delegate)value);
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
				EventHandler<DeviceConnectedEventArgs> value2 = (EventHandler<DeviceConnectedEventArgs>)smethod_1((Delegate)eventHandler2, (Delegate)value);
				eventHandler = Interlocked.CompareExchange(ref this.m_bGcOivObHOIDphcjFZdCBYkCHjowA, value2, eventHandler2);
			}
			while ((object)eventHandler != eventHandler2);
		}
	}

	public AnalogDiscoveryDevice(int int_0 = -1)
	{
		VGbgAMOENGFXLNmTJYnbGnUyULQo = int_0;
		smethod_3(glzJYFHFBmGTXwHkEZuOVBpsaFCP, 1000);
		smethod_4(glzJYFHFBmGTXwHkEZuOVBpsaFCP, (EventHandler)LOmbOouXSpBPfQkCabciJRngeLai);
		smethod_5(glzJYFHFBmGTXwHkEZuOVBpsaFCP);
	}

	private bool BdsbVOGsUOhuKvzDpgCrdABVhNGcb()
	{
		if (!DwfDevice.FDwfDeviceOpen(VGbgAMOENGFXLNmTJYnbGnUyULQo, ref xGYwrEexKLlMgHNzqWghDyuxRsOJ))
		{
			return false;
		}
		DisableAnalogOut(-1);
		KSybODhJqzDgyNyDlOmKUIhGAPmz();
		return true;
	}

	private void LOmbOouXSpBPfQkCabciJRngeLai(object sender, EventArgs e)
	{
		if (!YtCNghXxnHXtGVGqzcOJhDwOcTFKA)
		{
			YtCNghXxnHXtGVGqzcOJhDwOcTFKA = BdsbVOGsUOhuKvzDpgCrdABVhNGcb();
			if (YtCNghXxnHXtGVGqzcOJhDwOcTFKA && this.m_bGcOivObHOIDphcjFZdCBYkCHjowA != null)
			{
				this.m_bGcOivObHOIDphcjFZdCBYkCHjowA(this, new DeviceConnectedEventArgs());
			}
		}
	}

	public void zIOIUyhoxehbTxMHwYZhbIgRbevs(bool bool_0)
	{
		if (bool_0)
		{
			CHUVASUYyrrgVRpGtwxvrKTYylVF = 1;
		}
		else
		{
			CHUVASUYyrrgVRpGtwxvrKTYylVF = 0;
		}
		uint uint_ = (uint)CHUVASUYyrrgVRpGtwxvrKTYylVF + (uint)smethod_6(2.0, (double)viQdbVBoSeoOqyoXXpSFTmOmsqRVA);
		SetDigitalOutputs(uint_);
	}

	public void SetAnalogInRange(int int_0, double double_0)
	{
		bool bool_ = false;
		try
		{
			smethod_7((object)this, ref bool_);
			DwfAnalogIn.FDwfAnalogInChannelRangeSet(xGYwrEexKLlMgHNzqWghDyuxRsOJ, int_0, double_0);
		}
		finally
		{
			if (bool_)
			{
				smethod_8((object)this);
			}
		}
	}

	public void SetCalibrationGain(int int_0)
	{
		viQdbVBoSeoOqyoXXpSFTmOmsqRVA = int_0;
		uint uint_ = (uint)CHUVASUYyrrgVRpGtwxvrKTYylVF + (uint)smethod_6(2.0, (double)viQdbVBoSeoOqyoXXpSFTmOmsqRVA);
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

	private void pwaaorKpqBEmYPghviZywtbAmpk(out bool bool_0, out double double_0, out double double_1)
	{
		bool_0 = false;
		double_0 = 0.0;
		double_1 = 0.0;
		if (!DwfAnalogIo.FDwfAnalogIOEnableGet(xGYwrEexKLlMgHNzqWghDyuxRsOJ, ref bool_0))
		{
			vlLnkHqFKfGhXGYjwOgsKdLpgVEtA("RetrievePowerSupplyStatus");
		}
		if (!DwfAnalogIo.FDwfAnalogIOStatus(xGYwrEexKLlMgHNzqWghDyuxRsOJ))
		{
			vlLnkHqFKfGhXGYjwOgsKdLpgVEtA("RetrievePowerSupplyStatus");
		}
		if (!DwfAnalogIo.FDwfAnalogIOChannelNodeStatus(xGYwrEexKLlMgHNzqWghDyuxRsOJ, QgpOgLVDozOGTJefyWEfXGpCEKIq, iigtqqDzIteuGzjCVdffWefMXXav, ref double_0))
		{
			vlLnkHqFKfGhXGYjwOgsKdLpgVEtA("RetrievePowerSupplyStatus");
		}
		if (!DwfAnalogIo.FDwfAnalogIOChannelNodeStatus(xGYwrEexKLlMgHNzqWghDyuxRsOJ, QgpOgLVDozOGTJefyWEfXGpCEKIq, nTrZEZyLhQFUCUvRhvDvuhRcIXdM, ref double_1))
		{
			vlLnkHqFKfGhXGYjwOgsKdLpgVEtA("RetrievePowerSupplyStatus");
		}
	}

	private void vlLnkHqFKfGhXGYjwOgsKdLpgVEtA(string string_0)
	{
		StringBuilder stringBuilder = smethod_9();
		DwfDevice.FDwfGetLastErrorMsg(stringBuilder);
		if (YtCNghXxnHXtGVGqzcOJhDwOcTFKA)
		{
			YtCNghXxnHXtGVGqzcOJhDwOcTFKA = false;
			if (this.m_YwttieFAwERGQlMAGuhzCNcGIjYd != null)
			{
				this.m_YwttieFAwERGQlMAGuhzCNcGIjYd(this, new DeviceErrorEventArgs(smethod_12(string_0, ": ", smethod_11(smethod_10((object)stringBuilder), new char[2] { '\r', '\n' }))));
			}
		}
		throw new AnalogDiscoveryException(smethod_13("Please make sure Analog Discovery is connected ", smethod_11(smethod_10((object)stringBuilder), new char[2] { '\r', '\n' })));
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
			smethod_7((object)this, ref bool_3);
			if (!DwfAnalogIo.FDwfAnalogIOChannelNodeSet(xGYwrEexKLlMgHNzqWghDyuxRsOJ, uTzKHWjOqRdKwedbprCYVwlLYKVb, QLavxsvPpRaxgnXZJoagPJkdTHwJ, 5.0))
			{
				vlLnkHqFKfGhXGYjwOgsKdLpgVEtA("EnablePowerSupply");
			}
			DwfAnalogIo.FDwfAnalogIOChannelNodeSet(xGYwrEexKLlMgHNzqWghDyuxRsOJ, uTzKHWjOqRdKwedbprCYVwlLYKVb, QLavxsvPpRaxgnXZJoagPJkdTHwJ, smethod_14(bool_0));
			DwfAnalogIo.FDwfAnalogIOChannelNodeSet(xGYwrEexKLlMgHNzqWghDyuxRsOJ, uTzKHWjOqRdKwedbprCYVwlLYKVb, mxselHBGTHorxgvCcDioTDzNJUitA, double_0);
			DwfAnalogIo.FDwfAnalogIOChannelNodeSet(xGYwrEexKLlMgHNzqWghDyuxRsOJ, uTzKHWjOqRdKwedbprCYVwlLYKVb, VVUBVlhqLSTRQNhUFqfJtoHcAbdOA, double_1);
			DwfAnalogIo.FDwfAnalogIOChannelNodeSet(xGYwrEexKLlMgHNzqWghDyuxRsOJ, vCAEsbHCcJHuEBIFJPHcakhjIhnMc, UuBdmpvgUCYhVsNHLqJHJzcJAVhn, smethod_14(bool_1));
			DwfAnalogIo.FDwfAnalogIOChannelNodeSet(xGYwrEexKLlMgHNzqWghDyuxRsOJ, vCAEsbHCcJHuEBIFJPHcakhjIhnMc, QeZjCcHOmGKFQConJYxSPwUwJlwHb, double_2);
			DwfAnalogIo.FDwfAnalogIOChannelNodeSet(xGYwrEexKLlMgHNzqWghDyuxRsOJ, vCAEsbHCcJHuEBIFJPHcakhjIhnMc, PSbzzWkkqKCpobHxPcVFLQIErETJ, double_3);
			DwfAnalogIo.FDwfAnalogIOEnableSet(xGYwrEexKLlMgHNzqWghDyuxRsOJ, bool_2);
		}
		finally
		{
			if (bool_3)
			{
				smethod_8((object)this);
			}
		}
	}

	public void DisablePowerSupplies()
	{
		bool bool_ = false;
		try
		{
			smethod_7((object)this, ref bool_);
			if (!DwfAnalogIo.FDwfAnalogIOEnableSet(xGYwrEexKLlMgHNzqWghDyuxRsOJ, bool_0: false))
			{
				vlLnkHqFKfGhXGYjwOgsKdLpgVEtA("DisablePowerSupply");
			}
		}
		finally
		{
			if (bool_)
			{
				smethod_8((object)this);
			}
		}
	}

	private void XShENbRYPjbQbLFduovPBqFlMfmn(out double double_0, out double double_1, out double double_2)
	{
		bool bool_ = false;
		try
		{
			smethod_7((object)this, ref bool_);
			double_0 = 0.0;
			double_1 = 0.0;
			double_2 = 0.0;
			if (!DwfAnalogIo.FDwfAnalogIOStatus(xGYwrEexKLlMgHNzqWghDyuxRsOJ))
			{
				vlLnkHqFKfGhXGYjwOgsKdLpgVEtA("RetrieveDeviceStatus");
			}
			DwfAnalogIo.FDwfAnalogIOChannelNodeStatus(xGYwrEexKLlMgHNzqWghDyuxRsOJ, CYUNQmsVjSwxqbwAROWlcmtTNmWt, mRIPBUKuelsSQHdeSmEXRPtbWJmC, ref double_0);
			DwfAnalogIo.FDwfAnalogIOChannelNodeStatus(xGYwrEexKLlMgHNzqWghDyuxRsOJ, CYUNQmsVjSwxqbwAROWlcmtTNmWt, qNKYdDofEAfDBiAmRLJCDIIaNSLcb, ref double_1);
			DwfAnalogIo.FDwfAnalogIOChannelNodeStatus(xGYwrEexKLlMgHNzqWghDyuxRsOJ, CYUNQmsVjSwxqbwAROWlcmtTNmWt, LrZialfPIlBZAYmvVVTZiUhpmAaB, ref double_2);
		}
		finally
		{
			if (bool_)
			{
				smethod_8((object)this);
			}
		}
	}

	public void ConfigureAnalogIn(int int_0, double double_0, double double_1, double double_2, int int_1, int int_2, double double_3)
	{
		bool bool_ = false;
		try
		{
			smethod_7((object)this, ref bool_);
			if (!DwfAnalogIn.FDwfAnalogInChannelRangeSet(xGYwrEexKLlMgHNzqWghDyuxRsOJ, int_0, double_0))
			{
				vlLnkHqFKfGhXGYjwOgsKdLpgVEtA("PrepareAcquisition");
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
			smethod_15(2000);
		}
		finally
		{
			if (bool_)
			{
				smethod_8((object)this);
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
			smethod_7((object)this, ref bool_);
			if (!DwfAnalogIn.FDwfAnalogInFrequencySet(xGYwrEexKLlMgHNzqWghDyuxRsOJ, double_0))
			{
				vlLnkHqFKfGhXGYjwOgsKdLpgVEtA("UpdateAcquisition");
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
			smethod_15(20);
			return double_2;
		}
		finally
		{
			if (bool_)
			{
				smethod_8((object)this);
			}
		}
	}

	public List<double[]> ReadAnalogInSamples(int int_0, int int_1)
	{
		if (int_1 >= 1 && int_1 <= 2)
		{
			if (int_0 <= 0 || int_0 > 16384)
			{
				throw smethod_16("bufferSize");
			}
			bool bool_ = false;
			try
			{
				smethod_7((object)this, ref bool_);
				List<double[]> list = new List<double[]>();
				if (!DwfAnalogIn.FDwfAnalogInConfigure(xGYwrEexKLlMgHNzqWghDyuxRsOJ, bool_0: true, bool_1: true))
				{
					vlLnkHqFKfGhXGYjwOgsKdLpgVEtA("StartAcquisition");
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
					smethod_8((object)this);
				}
			}
		}
		throw smethod_16("channels");
	}

	public double ConfigureAnalogOut(int int_0, DwfAnalogOut.hoaTTbbgDOyfwwFECqiPxDhVdcax hoaTTbbgDOyfwwFECqiPxDhVdcax_0, double double_0, double double_1, double double_2)
	{
		bool bool_ = false;
		try
		{
			smethod_7((object)this, ref bool_);
			if (!DwfAnalogOut.FDwfAnalogOutNodeEnableSet_1(xGYwrEexKLlMgHNzqWghDyuxRsOJ, int_0, DwfAnalogOut.zJMiUUcoSkOqtqosLtLMGARJLbOW.Carrier, bool_0: true))
			{
				vlLnkHqFKfGhXGYjwOgsKdLpgVEtA("SetAnalogOutSimple");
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
				smethod_8((object)this);
			}
		}
	}

	public double UpdateAnalogOut(int int_0, double double_0, double double_1)
	{
		bool bool_ = false;
		try
		{
			smethod_7((object)this, ref bool_);
			if (!DwfAnalogOut.FDwfAnalogOutConfigure(xGYwrEexKLlMgHNzqWghDyuxRsOJ, int_0, bool_0: false))
			{
				vlLnkHqFKfGhXGYjwOgsKdLpgVEtA("UpdateAnalogOutSimple");
			}
			DwfAnalogOut.FDwfAnalogOutNodeFrequencySet(xGYwrEexKLlMgHNzqWghDyuxRsOJ, int_0, DwfAnalogOut.zJMiUUcoSkOqtqosLtLMGARJLbOW.Carrier, double_1);
			DwfAnalogOut.FDwfAnalogOutNodeAmplitudeSet(xGYwrEexKLlMgHNzqWghDyuxRsOJ, int_0, DwfAnalogOut.zJMiUUcoSkOqtqosLtLMGARJLbOW.Carrier, double_0);
			double double_2 = 0.0;
			DwfAnalogOut.FDwfAnalogOutNodeFrequencyGet(xGYwrEexKLlMgHNzqWghDyuxRsOJ, int_0, DwfAnalogOut.zJMiUUcoSkOqtqosLtLMGARJLbOW.Carrier, ref double_2);
			DwfAnalogOut.FDwfAnalogOutConfigure(xGYwrEexKLlMgHNzqWghDyuxRsOJ, int_0, bool_0: true);
			smethod_15(20);
			return double_2;
		}
		finally
		{
			if (bool_)
			{
				smethod_8((object)this);
			}
		}
	}

	public void EnableAnalogOut(int int_0)
	{
		bool bool_ = false;
		try
		{
			smethod_7((object)this, ref bool_);
			if (!DwfAnalogOut.FDwfAnalogOutConfigure(xGYwrEexKLlMgHNzqWghDyuxRsOJ, int_0, bool_0: true))
			{
				vlLnkHqFKfGhXGYjwOgsKdLpgVEtA("EnableAnalogOut");
			}
		}
		finally
		{
			if (bool_)
			{
				smethod_8((object)this);
			}
		}
	}

	public void DisableAnalogOut(int int_0)
	{
		bool bool_ = false;
		try
		{
			smethod_7((object)this, ref bool_);
			if (!DwfAnalogOut.FDwfAnalogOutConfigure(xGYwrEexKLlMgHNzqWghDyuxRsOJ, int_0, bool_0: false))
			{
				vlLnkHqFKfGhXGYjwOgsKdLpgVEtA("DisableAnalogOut");
			}
		}
		finally
		{
			if (bool_)
			{
				smethod_8((object)this);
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
			smethod_17((IEnumerable<double>)list[1]);
			smethod_18((IEnumerable<double>)list[1]);
		}
		if (int_2 > 1)
		{
			List<List<double[]>> list2 = new List<List<double[]>>();
			list2.Add(list);
			for (int i = 1; i < int_2; i++)
			{
				ConfigureAnalogInFrequency(double_0, int_1, 0.0);
				smethod_15(20);
				list2.Add(ReadAnalogInSamples(int_1, int_0));
				smethod_15(20);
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

	private void KSybODhJqzDgyNyDlOmKUIhGAPmz()
	{
		int int_ = 0;
		if (!DwfAnalogIo.FDwfAnalogIOChannelCount(xGYwrEexKLlMgHNzqWghDyuxRsOJ, ref int_))
		{
			vlLnkHqFKfGhXGYjwOgsKdLpgVEtA("QueryAndMapChannelNodes");
		}
		for (int i = 0; i < int_; i++)
		{
			DwfAnalogIo.FDwfAnalogIOStatus(xGYwrEexKLlMgHNzqWghDyuxRsOJ);
			int int_2 = 0;
			StringBuilder stringBuilder_ = smethod_9();
			StringBuilder stringBuilder = smethod_9();
			DwfAnalogIo.FDwfAnalogIOChannelName(xGYwrEexKLlMgHNzqWghDyuxRsOJ, i, stringBuilder_, stringBuilder);
			DwfAnalogIo.FDwfAnalogIOChannelInfo(xGYwrEexKLlMgHNzqWghDyuxRsOJ, i, ref int_2);
			string string_ = smethod_10((object)stringBuilder);
			if (!smethod_19(string_, "SYS"))
			{
				if (!smethod_19(string_, "USB"))
				{
					if (smethod_19(string_, "V+"))
					{
						uTzKHWjOqRdKwedbprCYVwlLYKVb = i;
					}
					else if (!smethod_19(string_, "V-"))
					{
						if (smethod_19(string_, "V+-"))
						{
							QgpOgLVDozOGTJefyWEfXGpCEKIq = i;
						}
						else if (smethod_19(string_, "Aux"))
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
				StringBuilder stringBuilder2 = smethod_9();
				StringBuilder stringBuilder_2 = smethod_9();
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
							if (!smethod_19(smethod_10((object)stringBuilder2), "Voltage"))
							{
								if (smethod_19(smethod_10((object)stringBuilder2), "Current"))
								{
									nTrZEZyLhQFUCUvRhvDvuhRcIXdM = j;
								}
							}
							else
							{
								iigtqqDzIteuGzjCVdffWefMXXav = j;
							}
						}
						else if (smethod_19(smethod_10((object)stringBuilder2), "Enable"))
						{
							UuBdmpvgUCYhVsNHLqJHJzcJAVhn = j;
						}
						else if (!smethod_19(smethod_10((object)stringBuilder2), "Current"))
						{
							if (smethod_19(smethod_10((object)stringBuilder2), "Voltage"))
							{
								QeZjCcHOmGKFQConJYxSPwUwJlwHb = j;
							}
						}
						else
						{
							PSbzzWkkqKCpobHxPcVFLQIErETJ = j;
						}
					}
					else if (smethod_19(smethod_10((object)stringBuilder2), "Enable"))
					{
						QLavxsvPpRaxgnXZJoagPJkdTHwJ = j;
					}
					else if (smethod_19(smethod_10((object)stringBuilder2), "Current"))
					{
						VVUBVlhqLSTRQNhUFqfJtoHcAbdOA = j;
					}
					else if (smethod_19(smethod_10((object)stringBuilder2), "Voltage"))
					{
						mxselHBGTHorxgvCcDioTDzNJUitA = j;
					}
				}
				else if (!smethod_19(smethod_10((object)stringBuilder2), "Voltage"))
				{
					if (!smethod_19(smethod_10((object)stringBuilder2), "Current"))
					{
						if (smethod_19(smethod_10((object)stringBuilder2), "Temperature"))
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

	internal static Delegate smethod_0(Delegate delegate_0, Delegate delegate_1)
	{
		return Delegate.Combine(delegate_0, delegate_1);
	}

	internal static Delegate smethod_1(Delegate delegate_0, Delegate delegate_1)
	{
		return Delegate.Remove(delegate_0, delegate_1);
	}

	internal static System.Windows.Forms.Timer smethod_2()
	{
		return new System.Windows.Forms.Timer();
	}

	internal static void smethod_3(System.Windows.Forms.Timer timer_0, int int_0)
	{
		timer_0.Interval = int_0;
	}

	internal static void smethod_4(System.Windows.Forms.Timer timer_0, EventHandler eventHandler_0)
	{
		timer_0.Tick += eventHandler_0;
	}

	internal static void smethod_5(System.Windows.Forms.Timer timer_0)
	{
		timer_0.Start();
	}

	internal static double smethod_6(double double_0, double double_1)
	{
		return Math.Pow(double_0, double_1);
	}

	internal static void smethod_7(object object_0, ref bool bool_0)
	{
		Monitor.Enter(object_0, ref bool_0);
	}

	internal static void smethod_8(object object_0)
	{
		Monitor.Exit(object_0);
	}

	internal static StringBuilder smethod_9()
	{
		return new StringBuilder();
	}

	internal static string smethod_10(object object_0)
	{
		return object_0.ToString();
	}

	internal static string smethod_11(string string_0, char[] char_0)
	{
		return string_0.TrimEnd(char_0);
	}

	internal static string smethod_12(string string_0, string string_1, string string_2)
	{
		return string_0 + string_1 + string_2;
	}

	internal static string smethod_13(string string_0, string string_1)
	{
		return string_0 + string_1;
	}

	internal static double smethod_14(bool bool_0)
	{
		return Convert.ToDouble(bool_0);
	}

	internal static void smethod_15(int int_0)
	{
		Thread.Sleep(int_0);
	}

	internal static ArgumentException smethod_16(string string_0)
	{
		return new ArgumentException(string_0);
	}

	internal static double smethod_17(IEnumerable<double> ienumerable_0)
	{
		return ienumerable_0.Max();
	}

	internal static double smethod_18(IEnumerable<double> ienumerable_0)
	{
		return ienumerable_0.Min();
	}

	internal static bool smethod_19(string string_0, string string_1)
	{
		return string_0 == string_1;
	}
}
