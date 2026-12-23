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
			SetText((Control)YhyqoMCJmFHjZfrVdRHwovPESxwb, ConcatStrings(iFACSProddoFNcYtzjBnsBWDZiuG, "     ", hRhORXApocpQECXXtrcTrKbZyFVj));
		}

		internal static string ConcatStrings(string string_0, string string_1, string string_2)
		{
			return string_0 + string_1 + string_2;
		}

		internal static void SetText(Control control_0, string string_0)
		{
			control_0.Text = string_0;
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
		iFACSProddoFNcYtzjBnsBWDZiuG = ConcatStrings2("Status: ", string_0);
		RefreshStatusLabel();
	}

	public static void SetCalibrationText(double double_0, double double_1)
	{
		if (double.IsNaN(double_0) | double.IsNaN(double_1))
		{
			hRhORXApocpQECXXtrcTrKbZyFVj = ConcatStrings2("Cal: ", MeasurementEngine.GetCalibrationDescription());
		}
		else
		{
			hRhORXApocpQECXXtrcTrKbZyFVj = Concat2(new string[7]
			{
				"Cal: ",
				UnitFormatter.FormatValue(double_0, 3, 0, bool_0: true, "Hz", bool_1: true),
				" - ",
				UnitFormatter.FormatValue(double_1, 3, 0, bool_0: true, "Hz", bool_1: true),
				"  (",
				MeasurementEngine.GetCalibrationDescription(),
				")"
			});
		}
		RefreshStatusLabel();
	}

	internal static void RefreshStatusLabel()
	{
		if (YhyqoMCJmFHjZfrVdRHwovPESxwb != null && GetIsHandleCreated((Control)YhyqoMCJmFHjZfrVdRHwovPESxwb))
		{
			Invoke2((Control)YhyqoMCJmFHjZfrVdRHwovPESxwb, (Delegate)(Action)delegate
			{
				DEKSZBrIqyPWoiOJYIzYhdkVrSrJ.SetText((Control)YhyqoMCJmFHjZfrVdRHwovPESxwb, DEKSZBrIqyPWoiOJYIzYhdkVrSrJ.ConcatStrings(iFACSProddoFNcYtzjBnsBWDZiuG, "     ", hRhORXApocpQECXXtrcTrKbZyFVj));
			});
		}
	}

	internal static string ConcatStrings2(string string_0, string string_1)
	{
		return string_0 + string_1;
	}

	internal static string Concat2(string[] string_0)
	{
		return string.Concat(string_0);
	}

	internal static bool GetIsHandleCreated(Control control_0)
	{
		return control_0.IsHandleCreated;
	}

	internal static object Invoke2(Control control_0, Delegate delegate_0)
	{
		return control_0.Invoke(delegate_0);
	}
}
