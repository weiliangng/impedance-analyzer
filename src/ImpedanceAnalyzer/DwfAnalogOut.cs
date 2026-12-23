using System.Runtime.InteropServices;

internal static class DwfAnalogOut
{
	public enum DwfAnalogOutNode
	{
		Carrier,
		FM,
		AM
	}

	public enum DwfFunction : byte
	{
		DC = 0,
		Sine = 1,
		Square = 2,
		Triangle = 3,
		RampUp = 4,
		RampDown = 5,
		Noise = 6,
		Custom = 30,
		Play = 31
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

	[DllImport("dwf.dll", SetLastError = true)]
	public static extern bool FDwfAnalogOutCount(int device, ref int channelCount);

	[DllImport("dwf.dll", SetLastError = true)]
	public static extern bool FDwfAnalogOutNodeEnableSet(int device, int channel, ref int enable);

	[DllImport("dwf.dll", EntryPoint = "FDwfAnalogOutNodeEnableSet", SetLastError = true)]
	public static extern bool FDwfAnalogOutNodeEnableSet_1(int device, int channel, DwfAnalogOutNode node, bool enable);

	[DllImport("dwf.dll", SetLastError = true)]
	public static extern bool FDwfAnalogOutNodeEnableGet(int device, int channel, DwfAnalogOutNode node, ref bool enabled);

	[DllImport("dwf.dll", SetLastError = true)]
	public static extern bool FDwfAnalogOutNodeFunctionInfo(int device, int channel, DwfAnalogOutNode node, ref int functionCount);

	[DllImport("dwf.dll", SetLastError = true)]
	public static extern bool FDwfAnalogOutNodeFunctionSet(int device, int channel, DwfAnalogOutNode node, DwfFunction function);

	[DllImport("dwf.dll", SetLastError = true)]
	public static extern bool FDwfAnalogOutNodeFunctionGet(int device, int channel, DwfAnalogOutNode node, ref DwfFunction function);

	[DllImport("dwf.dll", SetLastError = true)]
	public static extern bool FDwfAnalogOutNodeFrequencyInfo(int device, int channel, DwfAnalogOutNode node, ref double minFrequency, ref double maxFrequency);

	[DllImport("dwf.dll", SetLastError = true)]
	public static extern bool FDwfAnalogOutNodeFrequencySet(int device, int channel, DwfAnalogOutNode node, double frequency);

	[DllImport("dwf.dll", SetLastError = true)]
	public static extern bool FDwfAnalogOutNodeFrequencyGet(int device, int channel, DwfAnalogOutNode node, ref double frequency);

	[DllImport("dwf.dll", SetLastError = true)]
	public static extern bool FDwfAnalogOutNodeAmplitudeInfo(int device, int channel, DwfAnalogOutNode node, ref double minAmplitude, ref double maxAmplitude);

	[DllImport("dwf.dll", SetLastError = true)]
	public static extern bool FDwfAnalogOutNodeAmplitudeSet(int device, int channel, DwfAnalogOutNode node, double amplitude);

	[DllImport("dwf.dll", SetLastError = true)]
	public static extern bool FDwfAnalogOutNodeAmplitudeGet(int device, int channel, DwfAnalogOutNode node, ref double amplitude);

	[DllImport("dwf.dll", SetLastError = true)]
	public static extern bool FDwfAnalogOutNodeOffsetInfo(int device, int channel, DwfAnalogOutNode node, ref double minOffset, ref double maxOffset);

	[DllImport("dwf.dll", SetLastError = true)]
	public static extern bool FDwfAnalogOutNodeOffsetSet(int device, int channel, DwfAnalogOutNode node, double offset);

	[DllImport("dwf.dll", SetLastError = true)]
	public static extern bool FDwfAnalogOutNodeOffsetGet(int device, int channel, DwfAnalogOutNode node, ref double offset);

	[DllImport("dwf.dll", SetLastError = true)]
	public static extern bool FDwfAnalogOutNodeSymmetryInfo(int device, int channel, DwfAnalogOutNode node, ref double minSymmetry, ref double maxSymmetry);

	[DllImport("dwf.dll", SetLastError = true)]
	public static extern bool FDwfAnalogOutNodeSymmetrySet(int device, int channel, DwfAnalogOutNode node, double symmetry);

	[DllImport("dwf.dll", SetLastError = true)]
	public static extern bool FDwfAnalogOutNodeSymmetryGet(int device, int channel, DwfAnalogOutNode node, ref double symmetry);

	[DllImport("dwf.dll", SetLastError = true)]
	public static extern bool FDwfAnalogOutNodePhaseInfo(int device, int channel, DwfAnalogOutNode node, ref double minPhase, ref double maxPhase);

	[DllImport("dwf.dll", SetLastError = true)]
	public static extern bool FDwfAnalogOutNodePhaseSet(int device, int channel, DwfAnalogOutNode node, double phase);

	[DllImport("dwf.dll", SetLastError = true)]
	public static extern bool FDwfAnalogOutNodePhaseGet(int device, int channel, DwfAnalogOutNode node, ref double phase);

	[DllImport("dwf.dll", SetLastError = true)]
	public static extern bool FDwfAnalogOutConfigure(int device, int channel, bool start);

	[DllImport("dwf.dll", SetLastError = true)]
	public static extern bool FDwfAnalogOutMasterSet(int device, int channel, int masterChannel);

	[DllImport("dwf.dll", SetLastError = true)]
	public static extern bool FDwfAnalogOutMasterGet(int device, int channel, ref int masterChannel);

	[DllImport("dwf.dll", SetLastError = true)]
	public static extern bool FDwfAnalogOutTriggerSourceInfo(int device, int channel, ref int sourceCount);

	[DllImport("dwf.dll", SetLastError = true)]
	public static extern bool FDwfAnalogOutTriggerSourceSet(int device, int channel, DwfTriggerSource source);

	[DllImport("dwf.dll", SetLastError = true)]
	public static extern bool FDwfAnalogOutTriggerSourceGet(int device, int channel, ref DwfTriggerSource source);

	[DllImport("dwf.dll", SetLastError = true)]
	public static extern bool FDwfAnalogOutRunInfo(int device, int channel, ref double minRun, ref double maxRun);

	[DllImport("dwf.dll", SetLastError = true)]
	public static extern bool FDwfAnalogOutRunSet(int device, int channel, double runTime);

	[DllImport("dwf.dll", SetLastError = true)]
	public static extern bool FDwfAnalogOutRunGet(int device, int channel, ref double runTime);

	[DllImport("dwf.dll", SetLastError = true)]
	public static extern bool FDwfAnalogOutRunStatus(int device, int channel, ref double runStatus);
}
