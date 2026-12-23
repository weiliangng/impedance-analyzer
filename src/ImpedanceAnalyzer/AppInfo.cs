using System;
using System.Windows.Forms;
using Microsoft.Win32;

internal static class AppInfo
{
	internal static string MajorVersion = "2.0";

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
		int dpi = 0;
		dpi = (int)Registry.GetValue("HKEY_CURRENT_USER\\Control Panel\\Desktop", "LogPixels", ((object)0));
		if (dpi == 0)
		{
			dpi = Convert.ToInt32(((string)Registry.GetValue("HKEY_CURRENT_USER\\Software\\Microsoft\\Windows\\CurrentVersion\\ThemeManager", "LastLoadedDPI", ((object)"96"))));
		}
		return (double)(float)dpi / 96.0;
	}

	public static void ShowErrorDialog(string message, IWin32Window owner)
	{
		ErrorDialogForm dialog = new ErrorDialogForm();
		try
		{
			dialog.Message = message;
			((Form)dialog).ShowDialog(owner);
		}
		finally
		{
			if (dialog != null)
			{
				((IDisposable)dialog).Dispose();
			}
		}
	}

	public static string GetVersionText()
	{
		return MajorVersion;
	}

	public static string GetYouTubeUrl()
	{
		return "https://www.youtube.com/user/TheStuffMade";
	}
}
