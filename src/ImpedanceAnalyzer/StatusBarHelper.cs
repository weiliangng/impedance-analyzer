using System;
using System.Runtime.CompilerServices;
using System.Windows.Forms;

public static class StatusBarHelper
{
	[Serializable]
	[CompilerGenerated]
	private sealed class DEKSZBrIqyPWoiOJYIzYhdkVrSrJ
	{
		public static readonly DEKSZBrIqyPWoiOJYIzYhdkVrSrJ _003C_003E9 = new DEKSZBrIqyPWoiOJYIzYhdkVrSrJ();

		public static Action _003C_003E9__6_0;

		internal void UpdateStatusLabel()
		{
			((Control)YhyqoMCJmFHjZfrVdRHwovPESxwb).Text = (iFACSProddoFNcYtzjBnsBWDZiuG + "     " + hRhORXApocpQECXXtrcTrKbZyFVj);
		}
	}

	internal static Label YhyqoMCJmFHjZfrVdRHwovPESxwb;

	internal static string iFACSProddoFNcYtzjBnsBWDZiuG = "Status: N/A";

	internal static string hRhORXApocpQECXXtrcTrKbZyFVj = "Cal: N/A";

	public static void InitializeStatusLabel(Label label_0)
	{
		YhyqoMCJmFHjZfrVdRHwovPESxwb = label_0;
		RefreshStatusLabel();
	}

	public static void SetStatusText(string string_0)
	{
		iFACSProddoFNcYtzjBnsBWDZiuG = ("Status: " + string_0);
		RefreshStatusLabel();
	}

	public static void SetCalibrationText(double double_0, double double_1)
	{
		if (double.IsNaN(double_0) | double.IsNaN(double_1))
		{
			hRhORXApocpQECXXtrcTrKbZyFVj = ("Cal: " + MeasurementEngine.GetCalibrationDescription());
		}
		else
		{
			hRhORXApocpQECXXtrcTrKbZyFVj = string.Concat((new string[7]
			{
				"Cal: ",
				UnitFormatter.FormatValue(double_0, 3, 0, bool_0: true, "Hz", bool_1: true),
				" - ",
				UnitFormatter.FormatValue(double_1, 3, 0, bool_0: true, "Hz", bool_1: true),
				"  (",
				MeasurementEngine.GetCalibrationDescription(),
				")"
			}));
		}
		RefreshStatusLabel();
	}

	internal static void RefreshStatusLabel()
	{
		if (YhyqoMCJmFHjZfrVdRHwovPESxwb != null && ((Control)YhyqoMCJmFHjZfrVdRHwovPESxwb).IsHandleCreated)
		{
			((Control)YhyqoMCJmFHjZfrVdRHwovPESxwb).Invoke(((Delegate)(Action)delegate
			{
				((Control)YhyqoMCJmFHjZfrVdRHwovPESxwb).Text = (iFACSProddoFNcYtzjBnsBWDZiuG + "     " + hRhORXApocpQECXXtrcTrKbZyFVj);
			}));
		}
	}
}
