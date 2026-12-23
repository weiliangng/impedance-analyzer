using System.Runtime.InteropServices;
using System.Text;

public static class SNzdgrKgFYsBRKHtKONpIXBhrUODc
{
	public enum UkqpOIwKJuEqYkezXUfVZFmAkGiB
	{
		All,
		EExplorer,
		Discovery
	}

	public enum kZBVFrVngNLmGsCrDhfajKNbaTs
	{
		EExplorer = 1,
		Discovery
	}

	public enum OVIbHQcXmpkrrwsHrchMdqENurYUA
	{
		EExplorerC = 2,
		EExplorerE = 4,
		EExplorerF = 5,
		DiscoveryA = 1,
		DiscoveryB = 2,
		DiscoveryC = 3
	}

	public enum YDbDODmFluQljuBkObRUtlDhtUNk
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
	public static extern bool FDwfEnum(UkqpOIwKJuEqYkezXUfVZFmAkGiB ukqpOIwKJuEqYkezXUfVZFmAkGiB_0, ref int int_0);

	[DllImport("dwf.dll", CharSet = CharSet.Auto, SetLastError = true)]
	public static extern bool FDwfEnumDeviceType(int int_0, ref kZBVFrVngNLmGsCrDhfajKNbaTs kZBVFrVngNLmGsCrDhfajKNbaTs_0, ref OVIbHQcXmpkrrwsHrchMdqENurYUA ovibHQcXmpkrrwsHrchMdqENurYUA_0);

	[DllImport("dwf.dll", CharSet = CharSet.Auto, SetLastError = true)]
	public static extern bool FDwfEnumDeviceIsOpened(int int_0, ref bool bool_0);

	[DllImport("dwf.dll", CharSet = CharSet.Auto, SetLastError = true)]
	public static extern bool FDwfEnumUserName(int int_0, [MarshalAs(UnmanagedType.LPStr)] StringBuilder stringBuilder_0);

	[DllImport("dwf.dll", CharSet = CharSet.Auto, SetLastError = true)]
	public static extern bool FDwfEnumDeviceName(int int_0, [MarshalAs(UnmanagedType.LPStr)] StringBuilder stringBuilder_0);

	[DllImport("dwf.dll", CharSet = CharSet.Auto, SetLastError = true)]
	public static extern bool FDwfEnumSN(int int_0, [MarshalAs(UnmanagedType.LPStr)] StringBuilder stringBuilder_0);

	[DllImport("dwf.dll", SetLastError = true)]
	public static extern bool FDwfDeviceReset(int int_0);

	[DllImport("dwf.dll", SetLastError = true)]
	public static extern bool FDwfDeviceOpen(int int_0, ref int int_1);

	[DllImport("dwf.dll", SetLastError = true)]
	public static extern bool FDwfDeviceClose(int int_0);

	[DllImport("dwf.dll", SetLastError = true)]
	public static extern bool FDwfDeviceCloseAll();

	[DllImport("dwf.dll", CharSet = CharSet.Auto, SetLastError = true)]
	public static extern bool FDwfGetLastError(ref YDbDODmFluQljuBkObRUtlDhtUNk ydbDODmFluQljuBkObRUtlDhtUNk_0);

	[DllImport("dwf.dll", CharSet = CharSet.Auto, SetLastError = true)]
	public static extern bool FDwfGetLastErrorMsg([Out][MarshalAs(UnmanagedType.LPStr)] StringBuilder stringBuilder_0);

	[DllImport("dwf.dll", CharSet = CharSet.Auto, SetLastError = true)]
	public static extern bool FDwfGetVersion([Out][MarshalAs(UnmanagedType.LPStr)] StringBuilder stringBuilder_0);
}
