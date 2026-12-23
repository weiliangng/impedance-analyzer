using System.Runtime.InteropServices;
using System.Text;

public static class DwfDevice
{
	public enum DwfEnumFilter
	{
		All,
		EExplorer,
		Discovery
	}

	public enum DwfEnumDeviceType
	{
		EExplorer = 1,
		Discovery
	}

	public enum DwfEnumDevice
	{
		EExplorerC = 2,
		EExplorerE = 4,
		EExplorerF = 5,
		DiscoveryA = 1,
		DiscoveryB = 2,
		DiscoveryC = 3
	}

	public enum DwfErrorCode
	{
		NoErc = 0,
		UnknownError = 1,
		ApiLockTimeout = 2,
		AlreadyOpened = 3,
		NotSupported = 4,
		InvalidParameter0 = 16,
		InvalidParameter1 = 17,
		InvalidParameter2 = 18,
		InvalidParameter3 = 19,
		InvalidParameter4 = 20
	}

	[DllImport("dwf.dll", CharSet = CharSet.Auto, SetLastError = true)]
	public static extern bool FDwfEnum(DwfEnumFilter filter, ref int deviceCount);

	[DllImport("dwf.dll", CharSet = CharSet.Auto, SetLastError = true)]
	public static extern bool FDwfEnumDeviceType(int index, ref DwfEnumDeviceType deviceType, ref DwfEnumDevice device);

	[DllImport("dwf.dll", CharSet = CharSet.Auto, SetLastError = true)]
	public static extern bool FDwfEnumDeviceIsOpened(int index, ref bool isOpened);

	[DllImport("dwf.dll", CharSet = CharSet.Auto, SetLastError = true)]
	public static extern bool FDwfEnumUserName(int index, [MarshalAs(UnmanagedType.LPStr)] StringBuilder userName);

	[DllImport("dwf.dll", CharSet = CharSet.Auto, SetLastError = true)]
	public static extern bool FDwfEnumDeviceName(int index, [MarshalAs(UnmanagedType.LPStr)] StringBuilder deviceName);

	[DllImport("dwf.dll", CharSet = CharSet.Auto, SetLastError = true)]
	public static extern bool FDwfEnumSN(int index, [MarshalAs(UnmanagedType.LPStr)] StringBuilder serialNumber);

	[DllImport("dwf.dll", SetLastError = true)]
	public static extern bool FDwfDeviceReset(int deviceIndex);

	[DllImport("dwf.dll", SetLastError = true)]
	public static extern bool FDwfDeviceOpen(int deviceIndex, ref int deviceHandle);

	[DllImport("dwf.dll", SetLastError = true)]
	public static extern bool FDwfDeviceClose(int deviceHandle);

	[DllImport("dwf.dll", SetLastError = true)]
	public static extern bool FDwfDeviceCloseAll();

	[DllImport("dwf.dll", CharSet = CharSet.Auto, SetLastError = true)]
	public static extern bool FDwfGetLastError(ref DwfErrorCode error);

	[DllImport("dwf.dll", CharSet = CharSet.Auto, SetLastError = true)]
	public static extern bool FDwfGetLastErrorMsg([Out][MarshalAs(UnmanagedType.LPStr)] StringBuilder errorMessage);

	[DllImport("dwf.dll", CharSet = CharSet.Auto, SetLastError = true)]
	public static extern bool FDwfGetVersion([Out][MarshalAs(UnmanagedType.LPStr)] StringBuilder version);
}
