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
	public static extern bool FDwfDigitalIOReset(int int_0);

	[DllImport("dwf.dll", SetLastError = true)]
	public static extern bool FDwfDigitalIOOutputEnableSet(int int_0, uint uint_0);

	[DllImport("dwf.dll", SetLastError = true)]
	public static extern bool FDwfDigitalIOOutputEnableGet(int int_0, ref uint uint_0);

	[DllImport("dwf.dll", SetLastError = true)]
	public static extern bool FDwfDigitalIOOutputSet(int int_0, uint uint_0);

	[DllImport("dwf.dll", SetLastError = true)]
	public static extern bool FDwfDigitalInReset(int int_0);

	[DllImport("dwf.dll", SetLastError = true)]
	public static extern bool FDwfDigitalInConfigure(int int_0, bool bool_0, bool bool_1);

	[DllImport("dwf.dll", SetLastError = true)]
	public static extern bool FDwfDigitalInStatus(int int_0, bool bool_0, ref DwfState aVpwQDpEmnyrxHcjlgSmthCxhJhY_0);

	[DllImport("dwf.dll", SetLastError = true)]
	public static extern bool FDwfDigitalInStatusSamplesLeft(int int_0, ref int int_1);

	[DllImport("dwf.dll", SetLastError = true)]
	public static extern bool FDwfDigitalInStatusSamplesValid(int int_0, ref int int_1);

	[DllImport("dwf.dll", SetLastError = true)]
	public static extern bool FDwfDigitalInStatusIndexWrite(int int_0, ref int int_1);

	[DllImport("dwf.dll", SetLastError = true)]
	public static extern bool FDwfDigitalInStatusAutoTriggered(int int_0, ref bool bool_0);

	[DllImport("dwf.dll", SetLastError = true)]
	public static extern bool FDwfDigitalInStatusData(int int_0, [MarshalAs(UnmanagedType.SafeArray)] ref byte[] byte_0, int int_1);

	[DllImport("dwf.dll", SetLastError = true)]
	public static extern bool FDwfDigitalInInternalClockInfo(int int_0, ref double double_0);

	[DllImport("dwf.dll", SetLastError = true)]
	public static extern bool FDwfDigitalInClockSourceInfo(int int_0, ref int int_1);

	[DllImport("dwf.dll", SetLastError = true)]
	public static extern bool FDwfDigitalInClockSourceSet(int int_0, DwfDigitalInClockSource qWcYbxVnBwacBYQtOTXGnBIiARJv_0);

	[DllImport("dwf.dll", SetLastError = true)]
	public static extern bool FDwfDigitalInClockSourceGet(int int_0, ref DwfDigitalInClockSource qWcYbxVnBwacBYQtOTXGnBIiARJv_0);

	[DllImport("dwf.dll", SetLastError = true)]
	public static extern bool FDwfDigitalInDividerInfo(int int_0, ref uint uint_0);

	[DllImport("dwf.dll", SetLastError = true)]
	public static extern bool FDwfDigitalInDividerSet(int int_0, uint uint_0);

	[DllImport("dwf.dll", SetLastError = true)]
	public static extern bool FDwfDigitalInDividerGet(int int_0, ref uint uint_0);

	[DllImport("dwf.dll", SetLastError = true)]
	public static extern bool FDwfDigitalInBitsInfo(int int_0, ref int int_1);

	[DllImport("dwf.dll", SetLastError = true)]
	public static extern bool FDwfDigitalInSampleFormatSet(int int_0, int int_1);

	[DllImport("dwf.dll", SetLastError = true)]
	public static extern bool FDwfDigitalInSampleFormatGet(int int_0, ref int int_1);

	[DllImport("dwf.dll", SetLastError = true)]
	public static extern bool FDwfDigitalOutReset(int int_0);
}
