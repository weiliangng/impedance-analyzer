using System.Runtime.InteropServices;

internal static class DwfAnalogIn
{
	public enum DwfState : byte
	{
		Ready = 0,
		Config = 4,
		Prefill = 5,
		Armed = 1,
		Wait = 7,
		Triggered = 3,
		Running = 3,
		Done = 2
	}

	public enum DwfTriggerSource : byte
	{
		None,
		PC,
		DetectorAnalogIn,
		DetectorDigitalIn,
		AnalogIn,
		DigitalIn,
		DigitalOut,
		AnalogOut1,
		AnalogOut2,
		AnalogOut3,
		AnalogOut4,
		External1,
		External2,
		External3,
		External4
	}

	public enum DwfTriggerType
	{
		Edge,
		Pulse,
		Transition
	}

	public enum DwfTriggerSlope
	{
		RisingPositive,
		FallingNegative
	}

	public enum DwfAcquisitionMode
	{
		Single,
		ScanShift,
		ScanScreen,
		Record
	}

	[DllImport("dwf.dll", SetLastError = true)]
	public static extern bool FDwfDigitalInReset(int int_0);

	[DllImport("dwf.dll", SetLastError = true)]
	public static extern bool FDwfAnalogInConfigure(int int_0, bool bool_0, bool bool_1);

	[DllImport("dwf.dll", SetLastError = true)]
	public static extern bool FDwfAnalogInStatus(int int_0, bool bool_0, ref DwfState bSQXkokPInMadItsfuafPruhaFrM_0);

	[DllImport("dwf.dll", SetLastError = true)]
	public static extern bool FDwfAnalogInStatusSamplesLeft(int int_0, ref int int_1);

	[DllImport("dwf.dll", SetLastError = true)]
	public static extern bool FDwfAnalogInStatusSamplesValid(int int_0, ref int int_1);

	[DllImport("dwf.dll", SetLastError = true)]
	public static extern bool FDwfAnalogInStatusIndexWrite(int int_0, ref int int_1);

	[DllImport("dwf.dll", SetLastError = true)]
	public static extern bool FDwfAnalogInStatusAutoTriggered(int int_0, ref bool bool_0);

	[DllImport("dwf.dll", SetLastError = true)]
	public static extern bool FDwfAnalogInStatusData(int int_0, int int_1, [MarshalAs(UnmanagedType.LPArray, SizeConst = 8192)] double[] double_0, int int_2);

	[DllImport("dwf.dll", SetLastError = true)]
	public static extern bool FDwfAnalogInStatusSample(int int_0, int int_1, ref double double_0);

	[DllImport("dwf.dll", EntryPoint = "FDwfAnalogInStatusSample", SetLastError = true)]
	public static extern bool FDwfAnalogInStatusSample_1(int int_0, ref int int_1, ref int int_2, ref int int_3);

	[DllImport("dwf.dll", SetLastError = true)]
	public static extern bool FDwfAnalogInFrequencyInfo(int int_0, ref double double_0, ref double double_1);

	[DllImport("dwf.dll", SetLastError = true)]
	public static extern bool FDwfAnalogInFrequencySet(int int_0, double double_0);

	[DllImport("dwf.dll", SetLastError = true)]
	public static extern bool FDwfAnalogInFrequencyGet(int int_0, ref double double_0);

	[DllImport("dwf.dll", SetLastError = true)]
	public static extern bool FDwfAnalogInBufferSizeInfo(int int_0, ref int int_1, ref int int_2);

	[DllImport("dwf.dll", SetLastError = true)]
	public static extern bool FDwfAnalogInBufferSizeSet(int int_0, int int_1);

	[DllImport("dwf.dll", SetLastError = true)]
	public static extern bool FDwfAnalogInBufferSizeGet(int int_0, ref int int_1);

	[DllImport("dwf.dll", SetLastError = true)]
	public static extern bool FDwfAnalogInAcquisitionModeSet(int int_0, DwfAcquisitionMode yJUYBEisDNgixBQkWPIoEeupqbTAb_0);

	[DllImport("dwf.dll", SetLastError = true)]
	public static extern bool FDwfAnalogInChannelCount(int int_0, ref int int_1);

	[DllImport("dwf.dll", SetLastError = true)]
	public static extern bool FDwfAnalogInChannelEnableSet(int int_0, int int_1, bool bool_0);

	[DllImport("dwf.dll", SetLastError = true)]
	public static extern bool FDwfAnalogInChannelRangeSet(int int_0, int int_1, double double_0);

	[DllImport("dwf.dll", SetLastError = true)]
	public static extern bool FDwfAnalogInChannelOffsetSet(int int_0, int int_1, double double_0);

	[DllImport("dwf.dll", SetLastError = true)]
	public static extern bool FDwfAnalogInTriggerSourceSet(int int_0, DwfTriggerSource bqacCGFugnhsnfAWQDIdYBDbLhWM_0);

	[DllImport("dwf.dll", SetLastError = true)]
	public static extern bool FDwfAnalogInTriggerAutoTimeoutSet(int int_0, double double_0);

	[DllImport("dwf.dll", SetLastError = true)]
	public static extern bool FDwfAnalogInTriggerTypeSet(int int_0, DwfTriggerType yXBeGTuEXtQVXPqraxRSlGBJuRWR_0);

	[DllImport("dwf.dll", SetLastError = true)]
	public static extern bool FDwfAnalogInTriggerChannelSet(int int_0, int int_1);

	[DllImport("dwf.dll", SetLastError = true)]
	public static extern bool FDwfAnalogInTriggerLevelSet(int int_0, double double_0);

	[DllImport("dwf.dll", SetLastError = true)]
	public static extern bool FDwfAnalogInTriggerConditionSet(int int_0, DwfTriggerSlope dGrGMcbIUChyGnHqBnXysMNcEdnq_0);
}
