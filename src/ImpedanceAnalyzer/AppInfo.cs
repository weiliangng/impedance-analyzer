using System;
using System.Windows.Forms;
using Microsoft.Win32;

internal static class AppInfo
{
	internal static string MQgPAoMEvnrYtmvaTpQtAyAcUdmr = "2.0";

	public static double Gain
	{
		get
		{
			if (!AppSettings.Main.UseActivePlugIn)
			{
				return 1.0;
			}
			return AppSettings.Main.Gain;
		}
	}

	public static double GetDpiScale()
	{
		int num = 0;
		num = (int)Registry.GetValue("HKEY_CURRENT_USER\\Control Panel\\Desktop", "LogPixels", ((object)0));
		if (num == 0)
		{
			num = Convert.ToInt32(((string)Registry.GetValue("HKEY_CURRENT_USER\\Software\\Microsoft\\Windows\\CurrentVersion\\ThemeManager", "LastLoadedDPI", ((object)"96"))));
		}
		return (double)(float)num / 96.0;
	}

	public static void ShowErrorDialog(string string_0, IWin32Window iwin32Window_0)
	{
		ErrorDialogForm pCZSdLkBuvAZNiNypoPUJQIzeVyP = new ErrorDialogForm();
		try
		{
			pCZSdLkBuvAZNiNypoPUJQIzeVyP.GsRDOGtnbwEhApTjhcBsChRRNIWm = string_0;
			((Form)pCZSdLkBuvAZNiNypoPUJQIzeVyP).ShowDialog(iwin32Window_0);
		}
		finally
		{
			if (pCZSdLkBuvAZNiNypoPUJQIzeVyP != null)
			{
				((IDisposable)pCZSdLkBuvAZNiNypoPUJQIzeVyP).Dispose();
			}
		}
	}

	public static string GetVersionText()
	{
		return MQgPAoMEvnrYtmvaTpQtAyAcUdmr;
	}

	public static string GetYouTubeUrl()
	{
		return "https://www.youtube.com/user/TheStuffMade";
	}
}
