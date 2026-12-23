using System.Runtime.InteropServices;
using System.Text;

internal static class yZiDNLzBWbawlIFIkjFDxuQUtdHq
{
	public enum jeKapoKpXyfpInCMyfFAvoacwypD : byte
	{
		Enable = 1,
		Voltage,
		Current,
		Power,
		Temperature
	}

	[DllImport("dwf.dll", SetLastError = true)]
	public static extern bool FDwfAnalogIOReset(int int_0);

	[DllImport("dwf.dll", SetLastError = true)]
	public static extern bool FDwfAnalogIOConfigure(int int_0);

	[DllImport("dwf.dll", SetLastError = true)]
	public static extern bool FDwfAnalogIOStatus(int int_0);

	[DllImport("dwf.dll", SetLastError = true)]
	public static extern bool FDwfAnalogIOEnableInfo(int int_0, ref bool bool_0, ref bool bool_1);

	[DllImport("dwf.dll", SetLastError = true)]
	public static extern bool FDwfAnalogIOEnableSet(int int_0, bool bool_0);

	[DllImport("dwf.dll", SetLastError = true)]
	public static extern bool FDwfAnalogIOEnableGet(int int_0, ref bool bool_0);

	[DllImport("dwf.dll", SetLastError = true)]
	public static extern bool FDwfAnalogIOEnableStatus(int int_0, ref bool bool_0);

	[DllImport("dwf.dll", SetLastError = true)]
	public static extern bool FDwfAnalogIOChannelCount(int int_0, ref int int_1);

	[DllImport("dwf.dll", CharSet = CharSet.Auto, SetLastError = true)]
	public static extern bool FDwfAnalogIOChannelName(int int_0, int int_1, [MarshalAs(UnmanagedType.LPStr)] StringBuilder stringBuilder_0, [MarshalAs(UnmanagedType.LPStr)] StringBuilder stringBuilder_1);

	[DllImport("dwf.dll", SetLastError = true)]
	public static extern bool FDwfAnalogIOChannelInfo(int int_0, int int_1, ref int int_2);

	[DllImport("dwf.dll", CharSet = CharSet.Auto, SetLastError = true)]
	public static extern bool FDwfAnalogIOChannelNodeName(int int_0, int int_1, int int_2, [MarshalAs(UnmanagedType.LPStr)] StringBuilder stringBuilder_0, [MarshalAs(UnmanagedType.LPStr)] StringBuilder stringBuilder_1);

	[DllImport("dwf.dll", SetLastError = true)]
	public static extern bool FDwfAnalogIOChannelNodeInfo(int int_0, int int_1, int int_2, ref jeKapoKpXyfpInCMyfFAvoacwypD jeKapoKpXyfpInCMyfFAvoacwypD_0);

	[DllImport("dwf.dll", SetLastError = true)]
	public static extern bool FDwfAnalogIOChannelNodeSetInfo(int int_0, int int_1, int int_2, ref double double_0, ref double double_1, ref int int_3);

	[DllImport("dwf.dll", SetLastError = true)]
	public static extern bool FDwfAnalogIOChannelNodeSet(int int_0, int int_1, int int_2, double double_0);

	[DllImport("dwf.dll", SetLastError = true)]
	public static extern bool FDwfAnalogIOChannelNodeGet(int int_0, int int_1, int int_2, ref double double_0);

	[DllImport("dwf.dll", SetLastError = true)]
	public static extern bool FDwfAnalogIOChannelNodeStatus(int int_0, int int_1, int int_2, ref double double_0);
}
