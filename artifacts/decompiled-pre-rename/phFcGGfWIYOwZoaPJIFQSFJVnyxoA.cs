using System;
using System.Windows.Forms;
using Microsoft.Win32;

internal static class phFcGGfWIYOwZoaPJIFQSFJVnyxoA
{
	private static string MQgPAoMEvnrYtmvaTpQtAyAcUdmr = "2.0";

	public static double xEzHSqiSHNflMrJhMnzhtBUouKnoA
	{
		get
		{
			if (!jtJBXfWzAiQEVqNPCPjvvKiBDzXG.wNmPIrqxSvopfOrohGwvvIHjgXsN.aebayuQhWwXfKpQjWqHjbhmvNbNk)
			{
				return 1.0;
			}
			return jtJBXfWzAiQEVqNPCPjvvKiBDzXG.wNmPIrqxSvopfOrohGwvvIHjgXsN.xEzHSqiSHNflMrJhMnzhtBUouKnoA;
		}
	}

	public static double rGnErbaFubfLRwcAwkwCJWHCjrfFA()
	{
		int num = 0;
		num = (int)smethod_0("HKEY_CURRENT_USER\\Control Panel\\Desktop", "LogPixels", (object)0);
		if (num == 0)
		{
			num = smethod_1((string)smethod_0("HKEY_CURRENT_USER\\Software\\Microsoft\\Windows\\CurrentVersion\\ThemeManager", "LastLoadedDPI", (object)"96"));
		}
		return (double)(float)num / 96.0;
	}

	public static void IohetgvminjWrikWqDnbucFZYDYQ(string string_0, IWin32Window iwin32Window_0)
	{
		PCZSdLkBuvAZNiNypoPUJQIzeVyP pCZSdLkBuvAZNiNypoPUJQIzeVyP = new PCZSdLkBuvAZNiNypoPUJQIzeVyP();
		try
		{
			pCZSdLkBuvAZNiNypoPUJQIzeVyP.GsRDOGtnbwEhApTjhcBsChRRNIWm = string_0;
			smethod_2((Form)pCZSdLkBuvAZNiNypoPUJQIzeVyP, iwin32Window_0);
		}
		finally
		{
			if (pCZSdLkBuvAZNiNypoPUJQIzeVyP != null)
			{
				smethod_3((IDisposable)pCZSdLkBuvAZNiNypoPUJQIzeVyP);
			}
		}
	}

	public static string yDKQvfvtIZHjjDAuRINObhpJdgKU()
	{
		return MQgPAoMEvnrYtmvaTpQtAyAcUdmr;
	}

	public static string QgbDFILBpRmEKtzJgDmGqOcmIvkcA()
	{
		return "https://www.youtube.com/user/TheStuffMade";
	}

	static object smethod_0(string string_0, string string_1, object object_0)
	{
		return Registry.GetValue(string_0, string_1, object_0);
	}

	static int smethod_1(string string_0)
	{
		return Convert.ToInt32(string_0);
	}

	static DialogResult smethod_2(Form form_0, IWin32Window iwin32Window_0)
	{
		return form_0.ShowDialog(iwin32Window_0);
	}

	static void smethod_3(IDisposable idisposable_0)
	{
		idisposable_0.Dispose();
	}
}
