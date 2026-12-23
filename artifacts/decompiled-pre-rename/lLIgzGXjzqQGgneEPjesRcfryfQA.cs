using System.Runtime.InteropServices;

internal static class lLIgzGXjzqQGgneEPjesRcfryfQA
{
	public enum zJMiUUcoSkOqtqosLtLMGARJLbOW
	{
		Carrier,
		FM,
		AM
	}

	public enum hoaTTbbgDOyfwwFECqiPxDhVdcax : byte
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

	public enum cIhbjDBXvmqztZydrXGfYQxGSAbl : byte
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
	public static extern bool FDwfAnalogOutCount(int int_0, ref int int_1);

	[DllImport("dwf.dll", SetLastError = true)]
	public static extern bool FDwfAnalogOutNodeEnableSet(int int_0, int int_1, ref int int_2);

	[DllImport("dwf.dll", EntryPoint = "FDwfAnalogOutNodeEnableSet", SetLastError = true)]
	public static extern bool FDwfAnalogOutNodeEnableSet_1(int int_0, int int_1, zJMiUUcoSkOqtqosLtLMGARJLbOW zJMiUUcoSkOqtqosLtLMGARJLbOW_0, bool bool_0);

	[DllImport("dwf.dll", SetLastError = true)]
	public static extern bool FDwfAnalogOutNodeEnableGet(int int_0, int int_1, zJMiUUcoSkOqtqosLtLMGARJLbOW zJMiUUcoSkOqtqosLtLMGARJLbOW_0, ref bool bool_0);

	[DllImport("dwf.dll", SetLastError = true)]
	public static extern bool FDwfAnalogOutNodeFunctionInfo(int int_0, int int_1, zJMiUUcoSkOqtqosLtLMGARJLbOW zJMiUUcoSkOqtqosLtLMGARJLbOW_0, ref int int_2);

	[DllImport("dwf.dll", SetLastError = true)]
	public static extern bool FDwfAnalogOutNodeFunctionSet(int int_0, int int_1, zJMiUUcoSkOqtqosLtLMGARJLbOW zJMiUUcoSkOqtqosLtLMGARJLbOW_0, hoaTTbbgDOyfwwFECqiPxDhVdcax hoaTTbbgDOyfwwFECqiPxDhVdcax_0);

	[DllImport("dwf.dll", SetLastError = true)]
	public static extern bool FDwfAnalogOutNodeFunctionGet(int int_0, int int_1, zJMiUUcoSkOqtqosLtLMGARJLbOW zJMiUUcoSkOqtqosLtLMGARJLbOW_0, ref hoaTTbbgDOyfwwFECqiPxDhVdcax hoaTTbbgDOyfwwFECqiPxDhVdcax_0);

	[DllImport("dwf.dll", SetLastError = true)]
	public static extern bool FDwfAnalogOutNodeFrequencyInfo(int int_0, int int_1, zJMiUUcoSkOqtqosLtLMGARJLbOW zJMiUUcoSkOqtqosLtLMGARJLbOW_0, ref double double_0, ref double double_1);

	[DllImport("dwf.dll", SetLastError = true)]
	public static extern bool FDwfAnalogOutNodeFrequencySet(int int_0, int int_1, zJMiUUcoSkOqtqosLtLMGARJLbOW zJMiUUcoSkOqtqosLtLMGARJLbOW_0, double double_0);

	[DllImport("dwf.dll", SetLastError = true)]
	public static extern bool FDwfAnalogOutNodeFrequencyGet(int int_0, int int_1, zJMiUUcoSkOqtqosLtLMGARJLbOW zJMiUUcoSkOqtqosLtLMGARJLbOW_0, ref double double_0);

	[DllImport("dwf.dll", SetLastError = true)]
	public static extern bool FDwfAnalogOutNodeAmplitudeInfo(int int_0, int int_1, zJMiUUcoSkOqtqosLtLMGARJLbOW zJMiUUcoSkOqtqosLtLMGARJLbOW_0, ref double double_0, ref double double_1);

	[DllImport("dwf.dll", SetLastError = true)]
	public static extern bool FDwfAnalogOutNodeAmplitudeSet(int int_0, int int_1, zJMiUUcoSkOqtqosLtLMGARJLbOW zJMiUUcoSkOqtqosLtLMGARJLbOW_0, double double_0);

	[DllImport("dwf.dll", SetLastError = true)]
	public static extern bool FDwfAnalogOutNodeAmplitudeGet(int int_0, int int_1, zJMiUUcoSkOqtqosLtLMGARJLbOW zJMiUUcoSkOqtqosLtLMGARJLbOW_0, ref double double_0);

	[DllImport("dwf.dll", SetLastError = true)]
	public static extern bool FDwfAnalogOutNodeOffsetInfo(int int_0, int int_1, zJMiUUcoSkOqtqosLtLMGARJLbOW zJMiUUcoSkOqtqosLtLMGARJLbOW_0, ref double double_0, ref double double_1);

	[DllImport("dwf.dll", SetLastError = true)]
	public static extern bool FDwfAnalogOutNodeOffsetSet(int int_0, int int_1, zJMiUUcoSkOqtqosLtLMGARJLbOW zJMiUUcoSkOqtqosLtLMGARJLbOW_0, double double_0);

	[DllImport("dwf.dll", SetLastError = true)]
	public static extern bool FDwfAnalogOutNodeOffsetGet(int int_0, int int_1, zJMiUUcoSkOqtqosLtLMGARJLbOW zJMiUUcoSkOqtqosLtLMGARJLbOW_0, ref double double_0);

	[DllImport("dwf.dll", SetLastError = true)]
	public static extern bool FDwfAnalogOutNodeSymmetryInfo(int int_0, int int_1, zJMiUUcoSkOqtqosLtLMGARJLbOW zJMiUUcoSkOqtqosLtLMGARJLbOW_0, ref double double_0, ref double double_1);

	[DllImport("dwf.dll", SetLastError = true)]
	public static extern bool FDwfAnalogOutNodeSymmetrySet(int int_0, int int_1, zJMiUUcoSkOqtqosLtLMGARJLbOW zJMiUUcoSkOqtqosLtLMGARJLbOW_0, double double_0);

	[DllImport("dwf.dll", SetLastError = true)]
	public static extern bool FDwfAnalogOutNodeSymmetryGet(int int_0, int int_1, zJMiUUcoSkOqtqosLtLMGARJLbOW zJMiUUcoSkOqtqosLtLMGARJLbOW_0, ref double double_0);

	[DllImport("dwf.dll", SetLastError = true)]
	public static extern bool FDwfAnalogOutNodePhaseInfo(int int_0, int int_1, zJMiUUcoSkOqtqosLtLMGARJLbOW zJMiUUcoSkOqtqosLtLMGARJLbOW_0, ref double double_0, ref double double_1);

	[DllImport("dwf.dll", SetLastError = true)]
	public static extern bool FDwfAnalogOutNodePhaseSet(int int_0, int int_1, zJMiUUcoSkOqtqosLtLMGARJLbOW zJMiUUcoSkOqtqosLtLMGARJLbOW_0, double double_0);

	[DllImport("dwf.dll", SetLastError = true)]
	public static extern bool FDwfAnalogOutNodePhaseGet(int int_0, int int_1, zJMiUUcoSkOqtqosLtLMGARJLbOW zJMiUUcoSkOqtqosLtLMGARJLbOW_0, ref double double_0);

	[DllImport("dwf.dll", SetLastError = true)]
	public static extern bool FDwfAnalogOutConfigure(int int_0, int int_1, bool bool_0);

	[DllImport("dwf.dll", SetLastError = true)]
	public static extern bool FDwfAnalogOutMasterSet(int int_0, int int_1, int int_2);

	[DllImport("dwf.dll", SetLastError = true)]
	public static extern bool FDwfAnalogOutMasterGet(int int_0, int int_1, ref int int_2);

	[DllImport("dwf.dll", SetLastError = true)]
	public static extern bool FDwfAnalogOutTriggerSourceInfo(int int_0, int int_1, ref int int_2);

	[DllImport("dwf.dll", SetLastError = true)]
	public static extern bool FDwfAnalogOutTriggerSourceSet(int int_0, int int_1, cIhbjDBXvmqztZydrXGfYQxGSAbl cIhbjDBXvmqztZydrXGfYQxGSAbl_0);

	[DllImport("dwf.dll", SetLastError = true)]
	public static extern bool FDwfAnalogOutTriggerSourceGet(int int_0, int int_1, ref cIhbjDBXvmqztZydrXGfYQxGSAbl cIhbjDBXvmqztZydrXGfYQxGSAbl_0);

	[DllImport("dwf.dll", SetLastError = true)]
	public static extern bool FDwfAnalogOutRunInfo(int int_0, int int_1, ref double double_0, ref double double_1);

	[DllImport("dwf.dll", SetLastError = true)]
	public static extern bool FDwfAnalogOutRunSet(int int_0, int int_1, double double_0);

	[DllImport("dwf.dll", SetLastError = true)]
	public static extern bool FDwfAnalogOutRunGet(int int_0, int int_1, ref double double_0);

	[DllImport("dwf.dll", SetLastError = true)]
	public static extern bool FDwfAnalogOutRunStatus(int int_0, int int_1, ref double double_0);
}
