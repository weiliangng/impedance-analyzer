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
	public static extern bool FDwfDigitalInReset(int device);

	[DllImport("dwf.dll", SetLastError = true)]
	public static extern bool FDwfAnalogInConfigure(int device, bool reconfigure, bool start);

	[DllImport("dwf.dll", SetLastError = true)]
	public static extern bool FDwfAnalogInStatus(int device, bool readData, ref DwfState state);

	[DllImport("dwf.dll", SetLastError = true)]
	public static extern bool FDwfAnalogInStatusSamplesLeft(int device, ref int samplesLeft);

	[DllImport("dwf.dll", SetLastError = true)]
	public static extern bool FDwfAnalogInStatusSamplesValid(int device, ref int samplesValid);

	[DllImport("dwf.dll", SetLastError = true)]
	public static extern bool FDwfAnalogInStatusIndexWrite(int device, ref int writeIndex);

	[DllImport("dwf.dll", SetLastError = true)]
	public static extern bool FDwfAnalogInStatusAutoTriggered(int device, ref bool autoTriggered);

	[DllImport("dwf.dll", SetLastError = true)]
	public static extern bool FDwfAnalogInStatusData(int device, int channel, [MarshalAs(UnmanagedType.LPArray, SizeConst = 8192)] double[] samples, int sampleCount);

	[DllImport("dwf.dll", SetLastError = true)]
	public static extern bool FDwfAnalogInStatusSample(int device, int channel, ref double sample);

	[DllImport("dwf.dll", EntryPoint = "FDwfAnalogInStatusSample", SetLastError = true)]
	public static extern bool FDwfAnalogInStatusSample_1(int device, ref int channel, ref int value1, ref int value2);

	[DllImport("dwf.dll", SetLastError = true)]
	public static extern bool FDwfAnalogInFrequencyInfo(int device, ref double minFrequency, ref double maxFrequency);

	[DllImport("dwf.dll", SetLastError = true)]
	public static extern bool FDwfAnalogInFrequencySet(int device, double frequency);

	[DllImport("dwf.dll", SetLastError = true)]
	public static extern bool FDwfAnalogInFrequencyGet(int device, ref double frequency);

	[DllImport("dwf.dll", SetLastError = true)]
	public static extern bool FDwfAnalogInBufferSizeInfo(int device, ref int minSize, ref int maxSize);

	[DllImport("dwf.dll", SetLastError = true)]
	public static extern bool FDwfAnalogInBufferSizeSet(int device, int bufferSize);

	[DllImport("dwf.dll", SetLastError = true)]
	public static extern bool FDwfAnalogInBufferSizeGet(int device, ref int bufferSize);

	[DllImport("dwf.dll", SetLastError = true)]
	public static extern bool FDwfAnalogInAcquisitionModeSet(int device, DwfAcquisitionMode mode);

	[DllImport("dwf.dll", SetLastError = true)]
	public static extern bool FDwfAnalogInChannelCount(int device, ref int channelCount);

	[DllImport("dwf.dll", SetLastError = true)]
	public static extern bool FDwfAnalogInChannelEnableSet(int device, int channel, bool enabled);

	[DllImport("dwf.dll", SetLastError = true)]
	public static extern bool FDwfAnalogInChannelRangeSet(int device, int channel, double range);

	[DllImport("dwf.dll", SetLastError = true)]
	public static extern bool FDwfAnalogInChannelOffsetSet(int device, int channel, double offset);

	[DllImport("dwf.dll", SetLastError = true)]
	public static extern bool FDwfAnalogInTriggerSourceSet(int device, DwfTriggerSource source);

	[DllImport("dwf.dll", SetLastError = true)]
	public static extern bool FDwfAnalogInTriggerAutoTimeoutSet(int device, double timeout);

	[DllImport("dwf.dll", SetLastError = true)]
	public static extern bool FDwfAnalogInTriggerTypeSet(int device, DwfTriggerType triggerType);

	[DllImport("dwf.dll", SetLastError = true)]
	public static extern bool FDwfAnalogInTriggerChannelSet(int device, int channel);

	[DllImport("dwf.dll", SetLastError = true)]
	public static extern bool FDwfAnalogInTriggerLevelSet(int device, double level);

	[DllImport("dwf.dll", SetLastError = true)]
	public static extern bool FDwfAnalogInTriggerConditionSet(int device, DwfTriggerSlope slope);
}
