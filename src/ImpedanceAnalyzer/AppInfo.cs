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
		num = (int)GetValue2("HKEY_CURRENT_USER\\Control Panel\\Desktop", "LogPixels", (object)0);
		if (num == 0)
		{
			num = ToInt322((string)GetValue2("HKEY_CURRENT_USER\\Software\\Microsoft\\Windows\\CurrentVersion\\ThemeManager", "LastLoadedDPI", (object)"96"));
		}
		return (double)(float)num / 96.0;
	}

	public static void ShowErrorDialog(string string_0, IWin32Window iwin32Window_0)
	{
		ErrorDialogForm pCZSdLkBuvAZNiNypoPUJQIzeVyP = new ErrorDialogForm();
		try
		{
			pCZSdLkBuvAZNiNypoPUJQIzeVyP.GsRDOGtnbwEhApTjhcBsChRRNIWm = string_0;
			ShowDialog2((Form)pCZSdLkBuvAZNiNypoPUJQIzeVyP, iwin32Window_0);
		}
		finally
		{
			if (pCZSdLkBuvAZNiNypoPUJQIzeVyP != null)
			{
				DisposeObject((IDisposable)pCZSdLkBuvAZNiNypoPUJQIzeVyP);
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

	internal static object GetValue2(string string_0, string string_1, object object_0)
	{
		return Registry.GetValue(string_0, string_1, object_0);
	}

	internal static int ToInt322(string string_0)
	{
		return Convert.ToInt32(string_0);
	}

	internal static DialogResult ShowDialog2(Form form_0, IWin32Window iwin32Window_0)
	{
		return form_0.ShowDialog(iwin32Window_0);
	}

	internal static void DisposeObject(IDisposable idisposable_0)
	{
		idisposable_0.Dispose();
	}
}
