using System.Runtime.InteropServices;

internal static class DwfDigitalIo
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

	public enum DwfDigitalInClockSource
	{
		Internal,
		External
	}

	public enum DwfDigitalInSampleMode
	{
		Simple,
		Noise
	}

	public enum DwfDigitalOutOutput
	{
		PushPull,
		OpenDrain,
		OpenSource,
		ThreeState
	}

	public enum DwfDigitalOutType
	{
		Pulse,
		Custom,
		Random
	}

	public enum DwfDigitalOutIdle
	{
		Init,
		Low,
		High,
		Zet
	}

	[DllImport("dwf.dll", SetLastError = true)]
	public static extern bool FDwfDigitalIOReset(int device);

	[DllImport("dwf.dll", SetLastError = true)]
	public static extern bool FDwfDigitalIOOutputEnableSet(int device, uint mask);

	[DllImport("dwf.dll", SetLastError = true)]
	public static extern bool FDwfDigitalIOOutputEnableGet(int device, ref uint mask);

	[DllImport("dwf.dll", SetLastError = true)]
	public static extern bool FDwfDigitalIOOutputSet(int device, uint mask);

	[DllImport("dwf.dll", SetLastError = true)]
	public static extern bool FDwfDigitalInReset(int device);

	[DllImport("dwf.dll", SetLastError = true)]
	public static extern bool FDwfDigitalInConfigure(int device, bool reconfigure, bool start);

	[DllImport("dwf.dll", SetLastError = true)]
	public static extern bool FDwfDigitalInStatus(int device, bool readData, ref DwfState state);

	[DllImport("dwf.dll", SetLastError = true)]
	public static extern bool FDwfDigitalInStatusSamplesLeft(int device, ref int samplesLeft);

	[DllImport("dwf.dll", SetLastError = true)]
	public static extern bool FDwfDigitalInStatusSamplesValid(int device, ref int samplesValid);

	[DllImport("dwf.dll", SetLastError = true)]
	public static extern bool FDwfDigitalInStatusIndexWrite(int device, ref int writeIndex);

	[DllImport("dwf.dll", SetLastError = true)]
	public static extern bool FDwfDigitalInStatusAutoTriggered(int device, ref bool autoTriggered);

	[DllImport("dwf.dll", SetLastError = true)]
	public static extern bool FDwfDigitalInStatusData(int device, [MarshalAs(UnmanagedType.SafeArray)] ref byte[] data, int sampleCount);

	[DllImport("dwf.dll", SetLastError = true)]
	public static extern bool FDwfDigitalInInternalClockInfo(int device, ref double frequency);

	[DllImport("dwf.dll", SetLastError = true)]
	public static extern bool FDwfDigitalInClockSourceInfo(int device, ref int sourceCount);

	[DllImport("dwf.dll", SetLastError = true)]
	public static extern bool FDwfDigitalInClockSourceSet(int device, DwfDigitalInClockSource source);

	[DllImport("dwf.dll", SetLastError = true)]
	public static extern bool FDwfDigitalInClockSourceGet(int device, ref DwfDigitalInClockSource source);

	[DllImport("dwf.dll", SetLastError = true)]
	public static extern bool FDwfDigitalInDividerInfo(int device, ref uint maxDivider);

	[DllImport("dwf.dll", SetLastError = true)]
	public static extern bool FDwfDigitalInDividerSet(int device, uint divider);

	[DllImport("dwf.dll", SetLastError = true)]
	public static extern bool FDwfDigitalInDividerGet(int device, ref uint divider);

	[DllImport("dwf.dll", SetLastError = true)]
	public static extern bool FDwfDigitalInBitsInfo(int device, ref int bitCount);

	[DllImport("dwf.dll", SetLastError = true)]
	public static extern bool FDwfDigitalInSampleFormatSet(int device, int format);

	[DllImport("dwf.dll", SetLastError = true)]
	public static extern bool FDwfDigitalInSampleFormatGet(int device, ref int format);

	[DllImport("dwf.dll", SetLastError = true)]
	public static extern bool FDwfDigitalOutReset(int device);
}
