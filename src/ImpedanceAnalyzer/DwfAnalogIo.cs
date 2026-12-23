using System.Runtime.InteropServices;
using System.Text;

internal static class DwfAnalogIo
{
	public enum DwfAnalogIoNodeType : byte
	{
		Enable = 1,
		Voltage,
		Current,
		Power,
		Temperature
	}

	[DllImport("dwf.dll", SetLastError = true)]
	public static extern bool FDwfAnalogIOReset(int device);

	[DllImport("dwf.dll", SetLastError = true)]
	public static extern bool FDwfAnalogIOConfigure(int device);

	[DllImport("dwf.dll", SetLastError = true)]
	public static extern bool FDwfAnalogIOStatus(int device);

	[DllImport("dwf.dll", SetLastError = true)]
	public static extern bool FDwfAnalogIOEnableInfo(int device, ref bool supportsEnable, ref bool supportsDisable);

	[DllImport("dwf.dll", SetLastError = true)]
	public static extern bool FDwfAnalogIOEnableSet(int device, bool enable);

	[DllImport("dwf.dll", SetLastError = true)]
	public static extern bool FDwfAnalogIOEnableGet(int device, ref bool enabled);

	[DllImport("dwf.dll", SetLastError = true)]
	public static extern bool FDwfAnalogIOEnableStatus(int device, ref bool enabled);

	[DllImport("dwf.dll", SetLastError = true)]
	public static extern bool FDwfAnalogIOChannelCount(int device, ref int channelCount);

	[DllImport("dwf.dll", CharSet = CharSet.Auto, SetLastError = true)]
	public static extern bool FDwfAnalogIOChannelName(int device, int channel, [MarshalAs(UnmanagedType.LPStr)] StringBuilder channelName, [MarshalAs(UnmanagedType.LPStr)] StringBuilder channelLabel);

	[DllImport("dwf.dll", SetLastError = true)]
	public static extern bool FDwfAnalogIOChannelInfo(int device, int channel, ref int nodeCount);

	[DllImport("dwf.dll", CharSet = CharSet.Auto, SetLastError = true)]
	public static extern bool FDwfAnalogIOChannelNodeName(int device, int channel, int node, [MarshalAs(UnmanagedType.LPStr)] StringBuilder nodeName, [MarshalAs(UnmanagedType.LPStr)] StringBuilder nodeLabel);

	[DllImport("dwf.dll", SetLastError = true)]
	public static extern bool FDwfAnalogIOChannelNodeInfo(int device, int channel, int node, ref DwfAnalogIoNodeType nodeType);

	[DllImport("dwf.dll", SetLastError = true)]
	public static extern bool FDwfAnalogIOChannelNodeSetInfo(int device, int channel, int node, ref double minValue, ref double maxValue, ref int stepCount);

	[DllImport("dwf.dll", SetLastError = true)]
	public static extern bool FDwfAnalogIOChannelNodeSet(int device, int channel, int node, double value);

	[DllImport("dwf.dll", SetLastError = true)]
	public static extern bool FDwfAnalogIOChannelNodeGet(int device, int channel, int node, ref double value);

	[DllImport("dwf.dll", SetLastError = true)]
	public static extern bool FDwfAnalogIOChannelNodeStatus(int device, int channel, int node, ref double value);
}
